using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class ApplicantDashboardPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ApplicantId"] == null)
        {
            Response.Redirect("~/ApplicantLogin.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (Session["BidFlash"] != null)
        {
            litMessage.Text = "<div class='alert ok'>" + HttpUtility.HtmlEncode(Convert.ToString(Session["BidFlash"])) + "</div>";
            Session.Remove("BidFlash");
        }
        if (IsPostBack) return;

        DataTable tenders = DbHelper.Query(
            "SELECT t.TenderId,t.TenderNo,t.Title,t.EstimatedCost,t.BidCloseDate,d.DeptName AS DepartmentName " +
            "FROM dbo.Tenders t JOIN dbo.Departments d ON d.DeptId=t.DepartmentId " +
            "WHERE t.PublishDate<=GETDATE() AND CAST(t.BidCloseDate AS date)>=CAST(GETDATE() AS date) AND t.StatusCode<>'AWARDED' ORDER BY t.BidCloseDate,t.TenderId");
        StringBuilder open = new StringBuilder();
        open.Append("<div class='public-table-wrap'><table class='public-tender-table'><thead><tr><th>S.No.</th><th>Tender No.</th><th>Title / Department</th><th>Estimated value</th><th>Deadline</th><th>Actions</th></tr></thead><tbody>");
        int serial = 0;
        foreach (DataRow row in tenders.Rows)
        {
            serial++;
            int id = Convert.ToInt32(row["TenderId"]);
            open.Append("<tr><td>").Append(serial).Append("</td><td><strong>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["TenderNo"]))).Append("</strong></td><td><b>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["Title"]))).Append("</b><span>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["DepartmentName"]))).Append("</span></td><td>&#8377;")
                .Append(Convert.ToDecimal(row["EstimatedCost"]).ToString("N2")).Append("</td><td>")
                .Append(Convert.ToDateTime(row["BidCloseDate"]).ToString("dd MMM yyyy")).Append("</td><td>")
                .Append("<a class='icon-action' title='View tender' aria-label='View tender' href='TenderDetails.aspx?id=").Append(id)
                .Append("'><svg viewBox='0 0 24 24' aria-hidden='true'><path d='M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z'/><circle cx='12' cy='12' r='3'/></svg></a> ")
                .Append("<a class='apply-link' href='SubmitBid.aspx?tenderId=").Append(id).Append("'>Apply</a></td></tr>");
        }
        if (serial == 0) open.Append("<tr><td colspan='6'>No tenders are currently accepting bids.</td></tr>");
        litOpenTenders.Text = open.Append("</tbody></table></div>").ToString();

        DataTable bids = DbHelper.Query(
            "SELECT b.BidId,t.TenderNo,t.Title,b.BidAmount,b.Status,b.SubmittedAt " +
            "FROM dbo.TenderBids b JOIN dbo.Tenders t ON t.TenderId=b.TenderId " +
            "WHERE b.ApplicantId=@id ORDER BY b.SubmittedAt DESC",
            DbHelper.P("@id", Session["ApplicantId"]));
        StringBuilder mine = new StringBuilder("<div class='public-table-wrap'><table class='public-tender-table'><thead><tr><th>S.No.</th><th>Bid reference</th><th>Tender</th><th>Bid amount</th><th>Status</th><th>Submitted</th></tr></thead><tbody>");
        serial = 0;
        foreach (DataRow row in bids.Rows)
        {
            serial++;
            mine.Append("<tr><td>").Append(serial).Append("</td><td><strong>SMC-BID-")
                .Append(Convert.ToInt64(row["BidId"]).ToString("D6")).Append("</strong></td><td>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["TenderNo"]))).Append(" &middot; ")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["Title"]))).Append("</td><td>&#8377;")
                .Append(Convert.ToDecimal(row["BidAmount"]).ToString("N2")).Append("</td><td>")
                .Append(HttpUtility.HtmlEncode(Convert.ToString(row["Status"]))).Append("</td><td>")
                .Append(Convert.ToDateTime(row["SubmittedAt"]).ToString("dd MMM yyyy HH:mm")).Append("</td></tr>");
        }
        if (serial == 0) mine.Append("<tr><td colspan='6'>You have not submitted any bids yet.</td></tr>");
        litMyBids.Text = mine.Append("</tbody></table></div>").ToString();
    }
}
