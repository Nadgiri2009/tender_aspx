using System;
using System.Web;
using System.Web.UI;

public partial class SiteMaster : MasterPage
{
    protected void Page_Init(object sender, EventArgs e)
    {
        // Anti-CSRF: bind view state to the session (make the session id stable first)
        if (Session != null) { Session["_init"] = 1; Page.ViewStateUserKey = Session.SessionID; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        bool logged = Session != null && Session["UserId"] != null;
        bool applicant = Session != null && Session["ApplicantId"] != null;
        bool homePage = string.Equals(Request.AppRelativeCurrentExecutionFilePath, "~/Default.aspx", StringComparison.OrdinalIgnoreCase);
        bool staffLayout = logged && !homePage;
        pnlPublicHeader.Visible = !staffLayout;
        pnlStaffHeader.Visible = staffLayout;
        pnlSidebar.Visible = staffLayout;
        pnlAppLayout.CssClass = staffLayout ? "app-layout" : "app-layout no-sidebar";
        pnlStaffNav.Visible = staffLayout;
        pnlMasterDataNav.Visible = staffLayout && DbHelper.Role == "JE";
        pnlAuditReportNav.Visible = staffLayout && DbHelper.Role != "JE" &&
            (DbHelper.Role == "KAKSH" || DbHelper.Role == "SAMITY" || DbHelper.Role == "AUDIT");
        pnlApplicantNav.Visible = applicant;
        pnlLoggedTopNav.Visible = logged && homePage;
        lnkBidderRegister.Visible = !applicant;
        lnkBidderLogin.Visible = !applicant;
        lnkPortalLogin.Visible = !logged && !applicant;
        lnkStaffLogout.Visible = staffLayout;
        pnlUser.Visible = staffLayout;
        if (logged)
        {
            string user = DbHelper.FullName + " | " + DbHelper.RoleName(DbHelper.Role) + " | " + Convert.ToString(Session["MobileNo"]);
            litUser.Text = HttpUtility.HtmlEncode(user);
            litPublicUser.Text = HttpUtility.HtmlEncode(user);
            lnkCreate.Visible = staffLayout && DbHelper.Role == "JE";
            lnkCreatePublic.Visible = homePage && DbHelper.Role == "JE";
            lnkStaffSearch.Visible = homePage && (DbHelper.Role == "JE" || DbHelper.Role == "KAKSH" ||
                DbHelper.Role == "SAMITY" || DbHelper.Role == "AUDIT");
        }
        if (applicant)
            litApplicant.Text = "<span class='userbadge'>" + HttpUtility.HtmlEncode(Convert.ToString(Session["ApplicantName"])) + "</span>";
    }
}
