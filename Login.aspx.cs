using System;
using System.Configuration;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;

public partial class LoginPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack && Session["UserId"] != null && Request.IsAuthenticated) Response.Redirect("~/Dashboard.aspx");
        litDemoCredentials.Text = "";
    }

    void Msg(string text, bool ok) { litMsg.Text = "<div class=\"alert " + (ok ? "ok" : "err") + "\">" + HttpUtility.HtmlEncode(text) + "</div>"; }

    static string HashOtp(string mobile, string otp)
    {
        return DbHelper.Sha256(mobile + ":" + otp + ":" + ConfigurationManager.AppSettings["OtpPepper"]);
    }

    static bool IsDemoOtpEnabled()
    {
        bool enabled;
        return bool.TryParse(ConfigurationManager.AppSettings["DemoOtpEnabled"], out enabled) && enabled;
    }

    static string DemoOtp()
    {
        string otp = ConfigurationManager.AppSettings["DemoOtp"];
        return Regex.IsMatch(otp ?? "", @"^\d{6}$") ? otp : "123456";
    }

    static bool IsDemoLogin(string mobile)
    {
        if (!IsDemoOtpEnabled()) return false;
        return mobile == "9876543210" || mobile == "9876543211" || mobile == "9876543212" || mobile == "9876543213";
    }

    static string GenerateOtp()
    {
        byte[] b = new byte[4]; uint v;
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            do { rng.GetBytes(b); v = BitConverter.ToUInt32(b, 0); } while (v >= 4294000000u); // unbiased
        }
        return (v % 1000000u).ToString("D6");
    }

    static void SendSmsOtp(string mobileNo, string otp)
    {
        string url = ConfigurationManager.AppSettings["SmsGatewayUrl"];
        string key = ConfigurationManager.AppSettings["SmsApiKey"];
        string tpl = ConfigurationManager.AppSettings["SmsMessageTemplate"];
        if (string.IsNullOrWhiteSpace(url)) throw new InvalidOperationException("SMS gateway is not configured in Web.config.");
        string msg = (tpl ?? "Your OTP is {otp}").Replace("{otp}", otp);
        url = url.Replace("{mobile}", Uri.EscapeDataString(mobileNo)).Replace("{otp}", Uri.EscapeDataString(otp))
                 .Replace("{message}", Uri.EscapeDataString(msg)).Replace("{apikey}", Uri.EscapeDataString(key ?? ""));
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;
        HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
        req.Method = "GET"; req.Timeout = 15000;
        using (HttpWebResponse r = (HttpWebResponse)req.GetResponse())
        {
            if ((int)r.StatusCode >= 300) throw new InvalidOperationException("SMS gateway returned " + (int)r.StatusCode);
        }
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string mobile = txtMobile.Text.Trim();
        if (!Regex.IsMatch(mobile, @"^[6-9]\d{9}$")) { Msg("Enter a valid 10-digit mobile number.", false); return; }
        try
        {
            bool demoLogin = IsDemoLogin(mobile);
            if (!demoLogin)
            {
                DataTable u = DbHelper.Query("SELECT UserId FROM Users WHERE MobileNo=@m AND IsActive=1", DbHelper.P("@m", mobile));
                if (u.Rows.Count == 0) { Msg("Mobile number is not registered or inactive.", false); return; }
            }

            object last = DbHelper.Scalar("SELECT TOP 1 DATEDIFF(SECOND, CreatedAt, GETDATE()) FROM OtpLogs WHERE MobileNo=@m ORDER BY OtpId DESC", DbHelper.P("@m", mobile));
            if (last != null && last != DBNull.Value && Convert.ToInt32(last) < 60)
            { Msg("Please wait " + (60 - Convert.ToInt32(last)) + " seconds before requesting another OTP.", false); return; }

            int mins; if (!int.TryParse(ConfigurationManager.AppSettings["OtpExpiryMinutes"], out mins) || mins < 1) mins = 5;
            string otp = demoLogin ? DemoOtp() : GenerateOtp();
            DbHelper.Exec("UPDATE OtpLogs SET IsUsed=1 WHERE MobileNo=@m AND IsUsed=0", DbHelper.P("@m", mobile));
            object otpId = DbHelper.Scalar(
                "INSERT INTO OtpLogs (MobileNo,OtpHash,ExpiresAt,RequestIp) VALUES (@m,@h,DATEADD(MINUTE,@e,GETDATE()),@ip); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                DbHelper.P("@m", mobile), DbHelper.P("@h", HashOtp(mobile, otp)), DbHelper.P("@e", mins), DbHelper.P("@ip", DbHelper.ClientIp()));
            try
            {
                if (!demoLogin) SendSmsOtp(mobile, otp);
            }
            catch (Exception smsEx)
            {
                DbHelper.Exec("UPDATE OtpLogs SET IsUsed=1 WHERE OtpId=@i", DbHelper.P("@i", otpId));
                DbHelper.LogError(smsEx, Request.RawUrl, null);
                Msg("Could not send the OTP right now. Please contact the system administrator.", false); return;
            }
            ViewState["Mobile"] = mobile; litMobile.Text = HttpUtility.HtmlEncode(mobile);
            pnlMobile.Visible = false; pnlOtp.Visible = true; txtOtp.Text = "";
        }
        catch (Exception ex) { DbHelper.LogError(ex, Request.RawUrl, null); Msg("Unexpected error. Please try again.", false); }
    }

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid) return;
        string mobile = ViewState["Mobile"] as string;
        if (string.IsNullOrEmpty(mobile)) { pnlMobile.Visible = true; pnlOtp.Visible = false; return; }
        litMobile.Text = HttpUtility.HtmlEncode(mobile);
        try
        {
            DataTable o = DbHelper.Query(
                "SELECT TOP 1 OtpId, OtpHash, AttemptCount, CASE WHEN GETDATE() > ExpiresAt THEN 1 ELSE 0 END AS Expired " +
                "FROM OtpLogs WHERE MobileNo=@m AND IsUsed=0 ORDER BY OtpId DESC", DbHelper.P("@m", mobile));
            if (o.Rows.Count == 0) { Msg("No active OTP. Please request a new one.", false); Reset(); return; }
            DataRow r = o.Rows[0]; object id = r["OtpId"];
            if (Convert.ToInt32(r["Expired"]) == 1) { DbHelper.Exec("UPDATE OtpLogs SET IsUsed=1 WHERE OtpId=@i", DbHelper.P("@i", id)); Msg("OTP has expired. Please request a new one.", false); Reset(); return; }
            if (Convert.ToInt32(r["AttemptCount"]) >= 3) { DbHelper.Exec("UPDATE OtpLogs SET IsUsed=1 WHERE OtpId=@i", DbHelper.P("@i", id)); Msg("Too many wrong attempts. Please request a new OTP.", false); Reset(); return; }

            string hash = HashOtp(mobile, txtOtp.Text.Trim());
            if (!string.Equals(hash, (string)r["OtpHash"], StringComparison.OrdinalIgnoreCase))
            {
                DbHelper.Exec("UPDATE OtpLogs SET AttemptCount=AttemptCount+1 WHERE OtpId=@i", DbHelper.P("@i", id));
                Msg("Incorrect OTP.", false); return;
            }
            // atomic consume: guards against reuse/race
            int n = DbHelper.Exec("UPDATE OtpLogs SET IsUsed=1 WHERE OtpId=@i AND IsUsed=0", DbHelper.P("@i", id));
            if (n != 1) { Msg("OTP already used. Request a new one.", false); Reset(); return; }

            DataTable u = DbHelper.Query("SELECT UserId, FullName, MobileNo, RoleCode, DepartmentId FROM Users WHERE MobileNo=@m AND IsActive=1", DbHelper.P("@m", mobile));
            if (u.Rows.Count == 0 && !IsDemoLogin(mobile)) { Msg("Mobile number is not registered or inactive.", false); Reset(); return; }

            string role;
            string fullName;
            int uid;
            object departmentId = null;
            if (u.Rows.Count > 0)
            {
                DataRow usr = u.Rows[0];
                role = Convert.ToString(usr["RoleCode"]);
                fullName = Convert.ToString(usr["FullName"]);
                uid = Convert.ToInt32(usr["UserId"]);
                if (usr["DepartmentId"] != DBNull.Value) departmentId = Convert.ToInt32(usr["DepartmentId"]);
            }
            else
            {
                switch (mobile)
                {
                    case "9876543210": role = "JE"; fullName = "Demo Junior Engineer"; uid = 91010; departmentId = 1; break;
                    case "9876543211": role = "KAKSH"; fullName = "Demo Kaksh Officer"; uid = 91011; break;
                    case "9876543212": role = "SAMITY"; fullName = "Demo Samity Officer"; uid = 91012; break;
                    default: role = "AUDIT"; fullName = "Demo Chief Audit Officer"; uid = 91013; break;
                }
            }
            if (Array.IndexOf(new string[] { "JE", "KAKSH", "SAMITY", "AUDIT" }, role) < 0) { Msg("Your account has no valid portal role.", false); Reset(); return; }

            Session.Clear();
            Session["UserId"] = uid; Session["FullName"] = fullName;
            Session["MobileNo"] = mobile; Session["RoleCode"] = role;
            if (departmentId != null) Session["DepartmentId"] = Convert.ToInt32(departmentId);
            FormsAuthentication.SetAuthCookie(uid.ToString(), false);
            Response.Redirect("~/Dashboard.aspx", false); Context.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex) { DbHelper.LogError(ex, Request.RawUrl, null); Msg("Unexpected error. Please try again.", false); }
    }

    protected void btnBack_Click(object sender, EventArgs e) { Reset(); }
    void Reset() { pnlMobile.Visible = true; pnlOtp.Visible = false; ViewState["Mobile"] = null; txtOtp.Text = ""; }
}
