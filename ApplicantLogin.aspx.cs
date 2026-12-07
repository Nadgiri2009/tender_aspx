using System;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;

public partial class ApplicantLoginPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int tenderId;
        lnkRegister.NavigateUrl = int.TryParse(Request.QueryString["tenderId"], out tenderId) && tenderId > 0
            ? "ApplicantRegister.aspx?tenderId=" + tenderId
            : "ApplicantRegister.aspx";
        if (!IsPostBack && Session["ApplicantId"] != null)
        {
            string target = int.TryParse(Request.QueryString["tenderId"], out tenderId) && tenderId > 0
                ? "SubmitBid.aspx?tenderId=" + tenderId
                : "ApplicantDashboard.aspx";
            Response.Redirect(target, false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        DataTable dt = DbHelper.Query(
            "SELECT ApplicantId,FullName,PasswordSalt,PasswordHash,IsActive,FailedLoginCount,LockoutUntil " +
            "FROM dbo.ApplicantAccounts WHERE MobileNo=@m OR Email=@e",
            DbHelper.P("@m", login), DbHelper.P("@e", login.ToLowerInvariant()));
        if (dt.Rows.Count != 1)
        {
            Message("Invalid sign-in details.", false);
            return;
        }

        DataRow account = dt.Rows[0];
        if (!Convert.ToBoolean(account["IsActive"]) ||
            (account["LockoutUntil"] != DBNull.Value && Convert.ToDateTime(account["LockoutUntil"]) > DateTime.Now))
        {
            Message("This account is temporarily unavailable. Try again later or contact support.", false);
            return;
        }

        bool valid = ApplicantAuth.Verify(txtPassword.Text, (byte[])account["PasswordSalt"], (byte[])account["PasswordHash"]);
        if (!valid)
        {
            DbHelper.Exec(
                "UPDATE dbo.ApplicantAccounts SET FailedLoginCount=FailedLoginCount+1," +
                "LockoutUntil=CASE WHEN FailedLoginCount+1>=5 THEN DATEADD(MINUTE,15,GETDATE()) ELSE LockoutUntil END " +
                "WHERE ApplicantId=@id",
                DbHelper.P("@id", account["ApplicantId"]));
            Message("Invalid sign-in details.", false);
            return;
        }

        DbHelper.Exec("UPDATE dbo.ApplicantAccounts SET FailedLoginCount=0,LockoutUntil=NULL WHERE ApplicantId=@id",
            DbHelper.P("@id", account["ApplicantId"]));
        Session.Clear();
        Session["ApplicantId"] = Convert.ToInt32(account["ApplicantId"]);
        Session["ApplicantName"] = Convert.ToString(account["FullName"]);
        FormsAuthentication.SignOut();
        int tenderId;
        string target = int.TryParse(Request.QueryString["tenderId"], out tenderId) && tenderId > 0
            ? "SubmitBid.aspx?tenderId=" + tenderId
            : "ApplicantDashboard.aspx";
        Response.Redirect(target, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    void Message(string text, bool ok)
    {
        litMessage.Text = "<div class='alert " + (ok ? "ok" : "err") + "'>" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
