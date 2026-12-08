using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Text;

public partial class PublicHomePage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        int active = 0;
        int awarded = 0;
        decimal value = 0m;
        int departments = 0;

        try
        {
            object activeValue = DbHelper.Scalar("SELECT COUNT(*) FROM dbo.Tenders WHERE StatusCode <> 'AWARDED'");
            object awardedValue = DbHelper.Scalar("SELECT COUNT(*) FROM dbo.Tenders WHERE StatusCode = 'AWARDED'");
            object activeCost = DbHelper.Scalar("SELECT ISNULL(SUM(EstimatedCost),0) FROM dbo.Tenders WHERE StatusCode <> 'AWARDED'");
            object departmentCount = DbHelper.Scalar("SELECT COUNT(*) FROM dbo.Departments");
            active = Convert.ToInt32(activeValue);
            awarded = Convert.ToInt32(awardedValue);
            value = Convert.ToDecimal(activeCost);
            departments = Convert.ToInt32(departmentCount);
        }
        catch
        {
            litNotice.Text = "<div class='alert info'>Public tender data will appear after the SMC database schema is initialized.</div>";
        }

        decimal crore = value / 10000000m;
        litPublicStats.Text =
            "<div class='public-kpis'>" +
            "<article><span>Active tenders</span><strong>" + active + "</strong><small>Currently in process</small></article>" +
            "<article><span>Active estimated value</span><strong>&#8377;" + crore.ToString("N2") + " Cr</strong><small>Public procurement value</small></article>" +
            "<article><span>Awarded projects</span><strong>" + awarded + "</strong><small>Published work awards</small></article>" +
            "<article><span>Departments</span><strong>" + departments + "</strong><small>Participating divisions</small></article>" +
            "</div>";
        litUpdated.Text = "<span class='last-updated'>Last viewed " + DateTime.Now.ToString("dd MMM yyyy, hh:mm tt") + "</span>";
        BindPublicTenders();
    }

    void BindPublicTenders()
    {
        try
        {
            DataTable tenders = DbHelper.Query(
                "SELECT TOP 10 t.TenderId,t.TenderNo,t.Title,t.StatusCode,t.EstimatedCost,t.PublishDate,t.PreBidDate,t.BidCloseDate,d.DeptName AS DepartmentName " +
                "FROM dbo.Tenders t JOIN dbo.Departments d ON d.DeptId=t.DepartmentId " +
                "ORDER BY t.CreatedAt DESC");

            if (tenders.Rows.Count == 0)
            {
                litTenderTable.Text = "<div class='public-table-empty'>No tenders are published yet.</div>";
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<div class='public-tender-heading'><div><span class='eyebrow'>Tender notices</span><h3>Latest tenders</h3></div></div>");
            sb.Append("<div class='public-table-wrap'><table class='public-tender-table'><thead><tr>");
            sb.Append("<th>S.No.</th><th>Tender No.</th><th>Title / Department</th><th>Published</th><th>Pre-bid</th><th>Bid close</th><th>Estimated cost</th><th>Status</th><th>Actions</th>");
            sb.Append("</tr></thead><tbody>");
            int serial = 0;
            foreach (DataRow row in tenders.Rows)
            {
                serial++;
                DateTime? published = row["PublishDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["PublishDate"]);
                DateTime? preBid = row["PreBidDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["PreBidDate"]);
                DateTime? bidClose = row["BidCloseDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["BidCloseDate"]);
                string status = DbHelper.StatusLabel(Convert.ToString(row["StatusCode"]));
                int tenderId = Convert.ToInt32(row["TenderId"]);
                bool open = bidClose.HasValue && bidClose.Value.Date >= DateTime.Today &&
                    !string.Equals(Convert.ToString(row["StatusCode"]), "AWARDED", StringComparison.OrdinalIgnoreCase);
                string viewUrl = "TenderDetails.aspx?id=" + tenderId;
                string applyUrl = Session["ApplicantId"] != null
                    ? "SubmitBid.aspx?tenderId=" + tenderId
                    : "ApplicantLogin.aspx?tenderId=" + tenderId;
                sb.Append("<tr>");
                sb.Append("<td>" + serial + "</td>");
                sb.Append("<td><strong>" + HttpUtility.HtmlEncode(Convert.ToString(row["TenderNo"])) + "</strong></td>");
                sb.Append("<td><b>" + HttpUtility.HtmlEncode(Convert.ToString(row["Title"])) + "</b><span>" + HttpUtility.HtmlEncode(Convert.ToString(row["DepartmentName"])) + "</span></td>");
                sb.Append("<td>" + (published.HasValue ? published.Value.ToString("dd MMM yyyy") : "-") + "</td>");
                sb.Append("<td>" + (preBid.HasValue ? preBid.Value.ToString("dd MMM yyyy") : "-") + "</td>");
                sb.Append("<td>" + (bidClose.HasValue ? bidClose.Value.ToString("dd MMM yyyy") : "-") + "</td>");
                sb.Append("<td><strong>&#8377;" + Convert.ToDecimal(row["EstimatedCost"]).ToString("N2") + "</strong></td>");
                sb.Append("<td><span class='public-status'>" + HttpUtility.HtmlEncode(status) + "</span></td>");
                sb.Append("<td class='tender-actions'><a class='icon-action' href='" + viewUrl + "' aria-label='View tender details' title='View tender details'>" +
                    "<svg viewBox='0 0 24 24' aria-hidden='true'><path d='M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z'/><circle cx='12' cy='12' r='3'/></svg></a>");
                if (open)
                    sb.Append("<a class='apply-link' href='" + applyUrl + "'>Apply</a>");
                else
                    sb.Append("<span class='closed-label'>Closed</span>");
                sb.Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table></div>");
            litTenderTable.Text = sb.ToString();
        }
        catch
        {
            litTenderTable.Text = "<div class='public-table-empty'>Tender records will appear after the database schema is initialized.</div>";
        }
    }
}
