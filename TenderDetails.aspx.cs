using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class TenderDetailsPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int id;
        if (!int.TryParse(Request.QueryString["id"], out id) || id < 1)
        {
            Response.Redirect("~/Default.aspx#public-dashboard", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        DataTable data = DbHelper.Query(
            "SELECT t.TenderId,t.TenderNo,t.Title,COALESCE(w.WorkTypeName,t.WorkType) AS WorkTypeName,t.Description,t.EstimatedCost,t.TenderMethod,t.TenderCategory," +
            "t.FinancialYear,t.AdditionalConditions,t.TermsAndConditions,t.PublishDate,t.PreBidDate,t.BidCloseDate,t.TechBidOpenDate,t.ExtensionDate,t.MahaTendersRefNo," +
            "t.StatusCode,t.IsPreBidRequired,d.DeptName AS DepartmentName,t.LocationName,t.GisPointCount,t.StartLat,t.StartLng,t.EndLat,t.EndLng,t.ThirdLat,t.ThirdLng," +
            "t.AdministrationApproved,t.TechnicalSanctionApproved,t.GeneralBodyApproved,t.DpdcApproved,t.BudgetInformation,t.BudgetHead,t.TsAaNumber,t.TechnicalAuthority,t.SanctionDate " +
            "FROM dbo.Tenders t JOIN dbo.Departments d ON d.DeptId=t.DepartmentId LEFT JOIN dbo.WorkTypes w ON w.WorkTypeCode=t.WorkType WHERE t.TenderId=@id",
            DbHelper.P("@id", id));
        if (data.Rows.Count == 0)
        {
            litTender.Text = "<div class='alert info'>Tender not found.</div>";
            return;
        }

        DataRow row = data.Rows[0];
        DateTime close;
        bool hasClose = row["BidCloseDate"] != DBNull.Value;
        close = hasClose ? Convert.ToDateTime(row["BidCloseDate"]) : DateTime.MinValue;
        bool open = hasClose && close.Date >= DateTime.Today &&
            !string.Equals(Convert.ToString(row["StatusCode"]), "AWARDED", StringComparison.OrdinalIgnoreCase);
        bool applicant = Session["ApplicantId"] != null;
        int tenderId = Convert.ToInt32(row["TenderId"]);
        string applyUrl = applicant ? "SubmitBid.aspx?tenderId=" + tenderId :
            "ApplicantLogin.aspx?tenderId=" + tenderId;

        StringBuilder sb = new StringBuilder();
        sb.Append("<section class='tender-detail card'><a class='back-link' href='Default.aspx#public-dashboard'>&larr; All tenders</a>");
        sb.Append("<div class='tender-detail-head'><div><span class='eyebrow'>Tender notice</span><h1>")
            .Append(HttpUtility.HtmlEncode(Convert.ToString(row["Title"]))).Append("</h1><p>")
            .Append(HttpUtility.HtmlEncode(Convert.ToString(row["TenderNo"]))).Append(" &middot; ")
            .Append(HttpUtility.HtmlEncode(Convert.ToString(row["DepartmentName"]))).Append("</p></div>");
        if (open) sb.Append("<a class='btn' href='").Append(applyUrl).Append("'>")
            .Append(applicant ? "Submit a bid" : "Register / sign in to apply").Append("</a>");
        else sb.Append("<span class='closed-label'>Bidding closed</span>");
        sb.Append("</div><div class='detail-grid'>");
        AddDetail(sb, "Estimated value", "&#8377;" + Convert.ToDecimal(row["EstimatedCost"]).ToString("N2", CultureInfo.InvariantCulture), true);
        AddDetail(sb, "Department", Convert.ToString(row["DepartmentName"]));
        AddDetail(sb, "Work type", Value(row, "WorkTypeName"));
        AddDetail(sb, "Tender method", Value(row, "TenderMethod"));
        AddDetail(sb, "Category", Value(row, "TenderCategory"));
        AddDetail(sb, "Financial year", Value(row, "FinancialYear"));
        AddDetail(sb, "Pre-bid meeting required", Convert.ToBoolean(row["IsPreBidRequired"]) ? "Yes" : "No");
        AddDetail(sb, "Published", DateValue(row, "PublishDate"));
        AddDetail(sb, "Pre-bid meeting", DateValue(row, "PreBidDate"));
        AddDetail(sb, "Bid submission deadline", DateValue(row, "BidCloseDate"));
        AddDetail(sb, "Technical bid opening", DateValue(row, "TechBidOpenDate"));
        AddDetail(sb, "Extension date", DateValue(row, "ExtensionDate"));
        AddDetail(sb, "MahaTenders reference", Value(row, "MahaTendersRefNo"));
        AddDetail(sb, "Location", Value(row, "LocationName"));
        AddDetail(sb, "GIS route points", row.IsNull("GisPointCount") ? "\u2014" : Convert.ToString(row["GisPointCount"]));
        AddDetail(sb, "Point 1 (Lat, Lng)", Coordinates(row, "StartLat", "StartLng"));
        AddDetail(sb, "Point 2 (Lat, Lng)", Coordinates(row, "EndLat", "EndLng"));
        if (!row.IsNull("ThirdLat") && !row.IsNull("ThirdLng"))
            AddDetail(sb, "Point 3 (Lat, Lng)", Coordinates(row, "ThirdLat", "ThirdLng"));
        AddDetail(sb, "Administration", ApprovalValue(row, "AdministrationApproved"));
        AddDetail(sb, "Technical sanction", ApprovalValue(row, "TechnicalSanctionApproved"));
        AddDetail(sb, "General body", ApprovalValue(row, "GeneralBodyApproved"));
        AddDetail(sb, "DPDC", ApprovalValue(row, "DpdcApproved"));
        AddDetail(sb, "Budget information", Value(row, "BudgetInformation"));
        AddDetail(sb, "Budget head", Value(row, "BudgetHead"));
        AddDetail(sb, "Technical sanction number", Value(row, "TsAaNumber"));
        AddDetail(sb, "Sanctioning authority", Value(row, "TechnicalAuthority"));
        AddDetail(sb, "Technical Sanction date", DateOnlyValue(row, "SanctionDate"));
        AddDetail(sb, "Status", DbHelper.StatusLabel(Convert.ToString(row["StatusCode"])));
        sb.Append("</div>");
        AddText(sb, "Project description", Value(row, "Description"));
        AddText(sb, "Additional conditions", Value(row, "AdditionalConditions"));
        AddText(sb, "Terms and conditions", Value(row, "TermsAndConditions"));
        sb.Append("</section>");
        litTender.Text = sb.ToString();
    }

    static string Value(DataRow row, string column)
    {
        return row[column] == DBNull.Value ? "\u2014" : Convert.ToString(row[column]);
    }

    static string DateValue(DataRow row, string column)
    {
        return row[column] == DBNull.Value ? "\u2014" : Convert.ToDateTime(row[column]).ToString("dd MMM yyyy, hh:mm tt");
    }

    static string DateOnlyValue(DataRow row, string column)
    {
        return row[column] == DBNull.Value ? "\u2014" : Convert.ToDateTime(row[column]).ToString("dd MMM yyyy");
    }

    static string Coordinates(DataRow row, string latitudeColumn, string longitudeColumn)
    {
        if (row.IsNull(latitudeColumn) || row.IsNull(longitudeColumn)) return "\u2014";
        return Convert.ToDecimal(row[latitudeColumn]).ToString("0.000000", CultureInfo.InvariantCulture) + ", " +
            Convert.ToDecimal(row[longitudeColumn]).ToString("0.000000", CultureInfo.InvariantCulture);
    }

    static string ApprovalValue(DataRow row, string column)
    {
        return Convert.ToBoolean(row[column]) ? "Approved" : "Pending";
    }

    static void AddDetail(StringBuilder sb, string label, string value)
    {
        AddDetail(sb, label, HttpUtility.HtmlEncode(value), false);
    }

    static void AddDetail(StringBuilder sb, string label, string value, bool rawHtml)
    {
        sb.Append("<div><span>").Append(HttpUtility.HtmlEncode(label)).Append("</span><strong>")
            .Append(rawHtml ? value : HttpUtility.HtmlEncode(value)).Append("</strong></div>");
    }

    static void AddText(StringBuilder sb, string title, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text == "\u2014") return;
        sb.Append("<section class='tender-detail-copy'><h2>").Append(HttpUtility.HtmlEncode(title))
            .Append("</h2><p>").Append(HttpUtility.HtmlEncode(text).Replace("\r\n", "<br/>").Replace("\n", "<br/>"))
            .Append("</p></section>");
    }
}
