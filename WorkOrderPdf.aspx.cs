using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class WorkOrderPdfPage : Page
{
    static string E(object o) { return HttpUtility.HtmlEncode(Convert.ToString(o)); }
    static string Row(string k, string html) { return "<tr><th>" + HttpUtility.HtmlEncode(k) + "</th><td>" + html + "</td></tr>"; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "AUDIT")) return;
        int id; if (!int.TryParse(Request.QueryString["id"], out id)) { Response.Redirect("~/AwardedArchive.aspx", false); return; }
        bool sampleRequested = Request.QueryString["sample"] == "1";
        DataTable t = DbHelper.Query(
            "SELECT t.*, d.DeptName AS DepartmentName FROM Tenders t JOIN Departments d ON d.DeptId=t.DepartmentId " +
            "WHERE t.TenderId=@id AND (t.StatusCode='AWARDED' OR (@Sample=1 AND t.StatusCode='READY_FOR_WO')) AND (@Scope IS NULL OR t.DepartmentId=@Scope)",
            DbHelper.P("@id", id), DbHelper.P("@Sample", sampleRequested), DbHelper.P("@Scope", DbHelper.ScopeDept));
        if (t.Rows.Count == 0) { Response.Redirect("~/AwardedArchive.aspx", false); return; }
        DataRow r = t.Rows[0];
        bool samplePreview = sampleRequested && Convert.ToString(r["StatusCode"]) == "READY_FOR_WO";

        DataTable f = DbHelper.Query("SELECT TOP 1 L1BidderName, L1Amount, VariancePercent, AsdRequired FROM FinancialBidDetails WHERE TenderId=@id ORDER BY FinId DESC", DbHelper.P("@id", id));
        object audit = DbHelper.Scalar("SELECT TOP 1 LoggedAt FROM AuditTrailLogs WHERE TenderId=@id AND ToStatus='READY_FOR_WO' ORDER BY LogId DESC", DbHelper.P("@id", id));
        DataTable docs = DbHelper.Query("SELECT DocCategory, OriginalFileName, Sha256Hash FROM TenderDocuments WHERE TenderId=@id AND DocCategory IN ('WORK_ORDER','AGREEMENT','BOQ','COMPARATIVE_CHART') ORDER BY DocId", DbHelper.P("@id", id));

        string l1n = f.Rows.Count > 0 ? (string)f.Rows[0]["L1BidderName"] : "";
        decimal l1a = f.Rows.Count > 0 ? Convert.ToDecimal(f.Rows[0]["L1Amount"]) : 0m;
        string auditTs = audit == null || audit == DBNull.Value ? "" : Convert.ToDateTime(audit).ToString("dd-MMM-yyyy HH:mm:ss");
        string awarded = samplePreview ? "Not awarded - sample preview only" : Convert.ToDateTime(r["AwardedAt"]).ToString("dd-MMM-yyyy HH:mm:ss");

        string recordHash = null;
        if (!samplePreview)
        {
            string canon = string.Join("|", new string[] { (string)r["TenderNo"], Convert.ToString(r["WorkOrderNo"]), (string)r["TsAaNumber"], l1n, l1a.ToString("0.00"), auditTs, awarded });
            recordHash = DbHelper.Sha256(canon);
        }

        StringBuilder sb = new StringBuilder();
        string logoUrl = HttpUtility.HtmlAttributeEncode(ResolveUrl("~/SMC.png"));
        sb.Append("<div class='hd'><img class='hd-logo' src='").Append(logoUrl)
            .Append("' alt='Solapur Municipal Corporation emblem' /><h1>SOLAPUR MUNICIPAL CORPORATION</h1><h2>Work Order &amp; Tender Agreement</h2></div>");
        if (samplePreview)
            sb.Append("<div class='sample-banner'>SAMPLE - DEMONSTRATION ONLY - NOT VALID FOR EXECUTION</div>");
        sb.Append("<table>");
        sb.Append(Row("Work Order No", samplePreview ? "SAMPLE - NOT ISSUED" : E(r["WorkOrderNo"]))); sb.Append(Row("Date of Award", E(awarded)));
        sb.Append(Row("Tender No", E(r["TenderNo"]))); sb.Append(Row("MahaTenders Ref No", E(r["MahaTendersRefNo"])));
        sb.Append(Row("Department", E(r["DepartmentName"]))); sb.Append(Row("Name of Work", E(r["Title"])));
        sb.Append(Row("TS / AA Number", E(r["TsAaNumber"]))); sb.Append(Row("Budget Head", E(r["BudgetHead"])));
        sb.Append(Row("Estimated Cost (INR)", Convert.ToDecimal(r["EstimatedCost"]).ToString("N2")));
        sb.Append(Row("Contractor (L1)", samplePreview ? "SAMPLE CONTRACTOR - NOT A REAL BIDDER" : E(l1n)));
        sb.Append(Row("Accepted Amount (INR)", samplePreview ? "Sample only - amount not finalized" : l1a.ToString("N2")));
        if (!samplePreview && f.Rows.Count > 0)
            sb.Append(Row("Variance vs Estimate", Convert.ToDecimal(f.Rows[0]["VariancePercent"]).ToString("N2") + "%" + (Convert.ToBoolean(f.Rows[0]["AsdRequired"]) ? " (ASD required)" : "")));
        sb.Append(Row("PBG / Security Deposit", samplePreview ? "Sample placeholder - not verified" : E(r["PbgDetails"])));
        sb.Append(Row("Chief Audit Approval Timestamp", E(auditTs)));
        sb.Append("</table>");
        if (samplePreview)
        {
            sb.Append("<h3>Sample Tender Agreement Terms</h3><p style='font-size:13px'>The contractor shall complete the approved scope within the period specified in the final agreement, comply with applicable specifications and safety requirements, and submit invoices with supporting records. Payment, security, and completion conditions must be finalized and approved before execution.</p>");
            sb.Append("<div class='sample-banner'>This preview uses placeholder contractor, amount, and work-order details. It is not an award, contract, or instruction to commence work.</div>");
            sb.Append("<div class='sig'><div>Sample Contractor<br/>No signature - sample only</div><div>Authorized Officer<br/>No approval - sample only</div></div>");
        }
        else
        {
            sb.Append("<h3>Terms</h3><p style='font-size:13px'>" + E(r["AdditionalTerms"]).Replace("\n", "<br/>") + "</p>");
            sb.Append("<h3>Record Integrity</h3><table><tr><th>SHA-256 (award record)</th><td class='hash'>" + recordHash + "</td></tr>");
            foreach (DataRow d in docs.Rows)
                sb.Append("<tr><th>" + E(d["DocCategory"]) + "</th><td>" + E(d["OriginalFileName"]) + "<div class='hash'>" + E(d["Sha256Hash"]) + "</div></td></tr>");
            sb.Append("</table>");
            sb.Append("<div class='sig'><div>Contractor<br/>" + E(l1n) + "</div><div>Junior Engineer<br/>Solapur Municipal Corporation</div></div>");
            sb.Append("<div class='sig' style='margin-top:50px'><div>Executive Engineer<br/>Solapur Municipal Corporation</div><div>Chief Audit Officer<br/>Solapur Municipal Corporation</div></div>");
        }
        litBody.Text = sb.ToString();
    }
}
