using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

public partial class ApplicantRegisterPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        int tenderId;
        lnkLogin.NavigateUrl = int.TryParse(Request.QueryString["tenderId"], out tenderId) && tenderId > 0
            ? "ApplicantLogin.aspx?tenderId=" + tenderId
            : "ApplicantLogin.aspx";
    }

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string organization = txtOrganization.Text.Trim();
        string mobile = txtMobile.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string password = txtPassword.Text;
        if (name.Length == 0 || organization.Length == 0 || !Regex.IsMatch(mobile, @"^[6-9]\d{9}$") ||
            !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || password.Length < 12 || password.Length > 128 ||
            password != txtConfirm.Text)
        {
            Message("Enter valid details, use a 12-character minimum password, and ensure both passwords match.", false);
            return;
        }

        DataTable duplicate = DbHelper.Query(
            "SELECT TOP 1 1 FROM dbo.ApplicantAccounts WHERE MobileNo=@m OR Email=@e",
            DbHelper.P("@m", mobile), DbHelper.P("@e", email));
        if (duplicate.Rows.Count != 0)
        {
            Message("An account already uses that mobile number or email.", false);
            return;
        }

        byte[] salt = ApplicantAuth.CreateSalt();
        byte[] hash = ApplicantAuth.Hash(password, salt);
        try
        {
            DbHelper.Exec(
                "INSERT dbo.ApplicantAccounts(FullName,OrganizationName,MobileNo,Email,PasswordSalt,PasswordHash) VALUES(@n,@o,@m,@e,@s,@h)",
                DbHelper.P("@n", name), DbHelper.P("@o", organization), DbHelper.P("@m", mobile),
                DbHelper.P("@e", email), DbHelper.P("@s", salt), DbHelper.P("@h", hash));
            int tenderId;
            string next = int.TryParse(Request.QueryString["tenderId"], out tenderId) && tenderId > 0
                ? "ApplicantLogin.aspx?tenderId=" + tenderId
                : "ApplicantLogin.aspx";
            Response.Redirect(next, false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            DbHelper.LogError(ex, Request.RawUrl, null);
            Message("Could not create the account. The email or mobile may already be registered.", false);
        }
    }

    void Message(string text, bool ok)
    {
        litMessage.Text = "<div class='alert " + (ok ? "ok" : "err") + "'>" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
