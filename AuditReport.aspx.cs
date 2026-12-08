using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class AuditReportPage : Page
{
    bool _exporting;

    protected override void Render(System.Web.UI.HtmlTextWriter writer)
    {
        if (!_exporting) base.Render(writer);
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT")) return;
        if (!IsPostBack)
        {
            txtFrom.Text = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            BindReport();
        }
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT")) return;
        BindReport();
    }

    protected void btnExportExcel_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT")) return;
        DataTable data;
        if (!TryLoadReport(out data)) return;

        StringBuilder csv = new StringBuilder();
        string[] columns = { "LoggedAt", "TenderNo", "TenderType", "ActionTitle", "FromStatus", "ToStatus", "ActorName", "ActorRole", "Remarks" };
        string[] headers = { "Date / Time", "Tender No.", "Tender type", "Action", "From", "To", "User", "Role", "Remarks" };
        AppendCsvRow(csv, headers);
        foreach (DataRow row in data.Rows)
        {
            string[] values = new string[columns.Length];
            for (int i = 0; i < columns.Length; i++)
            {
                object value = row[columns[i]];
                values[i] = value == DBNull.Value ? "" :
                    (columns[i] == "LoggedAt" ? Convert.ToDateTime(value).ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture) : Convert.ToString(value));
            }
            AppendCsvRow(csv, values);
        }

        Response.Clear();
        Response.ContentType = "text/csv";
        Response.ContentEncoding = Encoding.UTF8;
        Response.AddHeader("Content-Disposition", "attachment; filename=SMC-Audit-Report.csv");
        Response.Write("\uFEFF");
        Response.Write(csv.ToString());
        _exporting = true;
        Context.ApplicationInstance.CompleteRequest();
    }

    void BindReport()
    {
        DataTable data;
        if (!TryLoadReport(out data))
        {
            gvAudit.DataSource = null;
            gvAudit.DataBind();
            return;
        }
        gvAudit.DataSource = data;
        gvAudit.DataBind();
    }

    bool TryLoadReport(out DataTable data)
    {
        data = null;
        litFromError.Text = "";
        litToError.Text = "";
        litReportMessage.Text = "";
        DateTime from, to;
        bool hasFrom = DateTime.TryParseExact(txtFrom.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out from);
        bool hasTo = DateTime.TryParseExact(txtTo.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out to);
        if (txtFrom.Text.Trim().Length > 0 && !hasFrom)
            litFromError.Text = "<span class=\"validation-error\">Enter a valid start date.</span>";
        if (txtTo.Text.Trim().Length > 0 && !hasTo)
            litToError.Text = "<span class=\"validation-error\">Enter a valid end date.</span>";
        if (litFromError.Text.Length > 0 || litToError.Text.Length > 0) return false;
        if (hasFrom && hasTo && from.Date > to.Date)
        {
            litToError.Text = "<span class=\"validation-error\">End date must be on or after the start date.</span>";
            return false;
        }

        data = DbHelper.Query(
            "SELECT a.LoggedAt, t.TenderNo, " +
            "CASE WHEN t.BidCloseDate IS NULL THEN 'Unscheduled' " +
            "WHEN t.StatusCode='AWARDED' OR CAST(t.BidCloseDate AS date)<CAST(GETDATE() AS date) THEN 'Closed' ELSE 'Open' END AS TenderType, " +
            "a.ActionTitle, a.FromStatus, a.ToStatus, " +
            "ISNULL(u.FullName, 'Unknown') AS ActorName, a.ActorRole, a.Remarks " +
            "FROM dbo.AuditTrailLogs a " +
            "JOIN dbo.Tenders t ON t.TenderId=a.TenderId " +
            "LEFT JOIN dbo.Users u ON u.UserId=a.ActorUserId " +
            "WHERE (@FromDate IS NULL OR a.LoggedAt>=@FromDate) " +
            "AND (@ToDate IS NULL OR a.LoggedAt<DATEADD(day,1,@ToDate)) " +
            "AND (@TenderType='' OR CASE WHEN t.BidCloseDate IS NULL THEN 'Unscheduled' " +
            "WHEN t.StatusCode='AWARDED' OR CAST(t.BidCloseDate AS date)<CAST(GETDATE() AS date) THEN 'Closed' ELSE 'Open' END=@TenderType) " +
            "ORDER BY a.LoggedAt DESC, a.LogId DESC",
            DbHelper.P("@FromDate", hasFrom ? (object)from.Date : null),
            DbHelper.P("@ToDate", hasTo ? (object)to.Date : null),
            DbHelper.P("@TenderType", ddlTenderType.SelectedValue ?? ""));
        if (data.Rows.Count == 0)
            litReportMessage.Text = "<div class=\"alert info\">No audit records match the selected date range.</div>";
        return true;
    }

    static void AppendCsvRow(StringBuilder output, string[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) output.Append(',');
            string value = values[i] ?? "";
            int first = 0;
            while (first < value.Length && char.IsWhiteSpace(value[first])) first++;
            if (first < value.Length && "=+-@".IndexOf(value[first]) >= 0) value = "'" + value;
            output.Append('"').Append(value.Replace("\"", "\"\"")).Append('"');
        }
        output.Append("\r\n");
    }
}
