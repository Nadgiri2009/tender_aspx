using System;
using System.Web.Security;
public partial class LogoutPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session.Clear(); Session.Abandon(); FormsAuthentication.SignOut();
        Response.Redirect("~/Login.aspx");
    }
}
