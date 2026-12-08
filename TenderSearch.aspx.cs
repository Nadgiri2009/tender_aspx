using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class TenderSearchPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT")) return;
        if (!IsPostBack && Request.QueryString["q"] != null)
        {
            txtQuery.Text = Request.QueryString["q"];
            BindResults();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT")) return;
        BindResults();
    }

    void BindResults()
    {
        string query = (txtQuery.Text ?? "").Trim();
        litSearchMessage.Text = "";
        litResults.Text = "";
        if (query.Length < 2)
        {
            Message("Enter at least 2 characters to search.", false);
            return;
        }
        if (query.Length > 100)
        {
            Message("Search text must be 100 characters or fewer.", false);
            return;
        }

        DataTable results = DbHelper.Query(
            "SELECT TOP 100 t.TenderId,t.TenderNo,t.Title,ISNULL(d.DeptName,'') AS DepartmentName,t.StatusCode," +
            "CASE WHEN t.BidCloseDate IS NULL THEN 'Unscheduled' " +
            "WHEN t.StatusCode='AWARDED' OR CAST(t.BidCloseDate AS date)<CAST(GETDATE() AS date) THEN 'Closed' ELSE 'Open' END AS TenderType," +
            "t.BidCloseDate FROM dbo.Tenders t LEFT JOIN dbo.Departments d ON d.DeptId=t.DepartmentId " +
            "WHERE (@Scope IS NULL OR t.DepartmentId=@Scope) AND (" +
            "CHARINDEX(@Query,t.TenderNo)>0 OR CHARINDEX(@Query,t.Title)>0 OR " +
            "CHARINDEX(@Query,ISNULL(d.DeptName,''))>0 OR CHARINDEX(@Query,t.StatusCode)>0 OR " +
            "CHARINDEX(@Query,CASE t.StatusCode " +
            "WHEN 'PENDING_DATES_NIT' THEN 'Pending Dates & NIT' " +
            "WHEN 'JE_TECH_VERIFICATION' THEN 'JE Tech Verification' " +
            "WHEN 'KAKSH_SCRUTINY' THEN 'Kaksh Scrutiny' " +
            "WHEN 'SHORTFALL_ACTIVE' THEN 'Shortfall Active' " +
            "WHEN 'SAMITY_FIN_APPROVAL' THEN 'Samity Financial Approval' " +
            "WHEN 'JE_FIN_ENTRY' THEN 'JE Financial Entry' " +
            "WHEN 'CHIEF_AUDIT_APPROVAL' THEN 'Chief Audit Approval' " +
            "WHEN 'READY_FOR_WO' THEN 'Ready for Work Order' " +
            "WHEN 'AWARDED' THEN 'Awarded' ELSE t.StatusCode END)>0) " +
            "ORDER BY t.CreatedAt DESC,t.TenderId DESC",
            DbHelper.P("@Scope", DbHelper.ScopeDept), DbHelper.P("@Query", query));

        if (results.Rows.Count == 0)
        {
            Message("No tenders match that search within your access scope.", true);
            return;
        }

        StringBuilder html = new StringBuilder();
        html.Append("<div class=\"tender-search-results\"><p class=\"hint\">Showing ")
            .Append(results.Rows.Count == 100 ? "the first 100 matches." : results.Rows.Count + " match" + (results.Rows.Count == 1 ? "." : "es."))
            .Append("</p>");
        foreach (DataRow row in results.Rows)
        {
            string tenderId = Convert.ToString(row["TenderId"]);
            string tenderUrl = ResolveUrl("~/TenderDetails.aspx?id=") + HttpUtility.UrlEncode(tenderId);
            string closeDate = row["BidCloseDate"] == DBNull.Value
                ? "Not scheduled"
                : Convert.ToDateTime(row["BidCloseDate"]).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

            html.Append("<article class=\"tender-search-result\"><div><span class=\"eyebrow\">")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["TenderNo"])))
                .Append("</span><h3><a href=\"").Append(HttpUtility.HtmlAttributeEncode(tenderUrl)).Append("\">")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["Title"]))).Append("</a></h3><p>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["DepartmentName"]))).Append("</p></div><div class=\"tender-search-meta\"><span class=\"badge\">")
                .Append(HttpUtility.HtmlEncode(DbHelper.StatusLabel(Convert.ToString(row["StatusCode"]))))
                .Append("</span><span class=\"badge\">").Append(HttpUtility.HtmlEncode(Convert.ToString(row["TenderType"])))
                .Append("</span><small>Bid closes: ").Append(HttpUtility.HtmlEncode(closeDate)).Append("</small></div></article>");
        }
        html.Append("</div>");
        litResults.Text = html.ToString();
    }

    void Message(string text, bool information)
    {
        litSearchMessage.Text = "<div class=\"alert " + (information ? "info" : "err") + "\">" +
            HttpUtility.HtmlEncode(text) + "</div>";
    }
}
