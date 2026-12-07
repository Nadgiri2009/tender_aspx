using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI.WebControls;

public class UpFile
{
    public string Original; public string Stored; public string ContentType; public long Size; public string Sha;
}

/// <summary>Single shared helper: connections, hashing, audit trail, error log, session/role access, upload handling. (C# 5 compatible)</summary>
public static class DbHelper
{
    public const long MaxUploadBytes = 10L * 1024 * 1024;
    public static readonly string[] DocExts = new string[] { ".pdf", ".xlsx", ".xls", ".doc", ".docx" };
    public static readonly string[] PdfOnly = new string[] { ".pdf" };

    // ---------- connection / query ----------
    public static string ConnStr { get { return ConfigurationManager.ConnectionStrings["SmcTenderDb"].ConnectionString; } }
    public static SqlConnection Open() { SqlConnection c = new SqlConnection(ConnStr); c.Open(); return c; }

    public static SqlParameter P(string name, object v) { return new SqlParameter(name, v == null ? DBNull.Value : v); }
    public static SqlParameter PDec(string name, object v, byte precision, byte scale)
    {
        SqlParameter p = new SqlParameter(name, SqlDbType.Decimal); p.Precision = precision; p.Scale = scale;
        p.Value = v == null ? DBNull.Value : v; return p;
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection c = Open())
        using (SqlCommand cmd = new SqlCommand(sql, c))
        {
            if (ps != null) cmd.Parameters.AddRange(ps);
            DataTable dt = new DataTable();
            using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dt); }
            return dt;
        }
    }
    public static object Scalar(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection c = Open())
        using (SqlCommand cmd = new SqlCommand(sql, c)) { if (ps != null) cmd.Parameters.AddRange(ps); return cmd.ExecuteScalar(); }
    }
    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (SqlConnection c = Open())
        using (SqlCommand cmd = new SqlCommand(sql, c)) { if (ps != null) cmd.Parameters.AddRange(ps); return cmd.ExecuteNonQuery(); }
    }
    public static int Exec(SqlConnection c, SqlTransaction tx, string sql, params SqlParameter[] ps)
    {
        using (SqlCommand cmd = new SqlCommand(sql, c, tx)) { if (ps != null) cmd.Parameters.AddRange(ps); return cmd.ExecuteNonQuery(); }
    }
    public static object Scalar(SqlConnection c, SqlTransaction tx, string sql, params SqlParameter[] ps)
    {
        using (SqlCommand cmd = new SqlCommand(sql, c, tx)) { if (ps != null) cmd.Parameters.AddRange(ps); return cmd.ExecuteScalar(); }
    }

    // ---------- hashing / misc ----------
    public static string Sha256(string s) { return Sha256(Encoding.UTF8.GetBytes(s)); }
    public static string Sha256(byte[] b)
    {
        using (SHA256 h = SHA256.Create())
        {
            byte[] r = h.ComputeHash(b); StringBuilder sb = new StringBuilder(64);
            for (int i = 0; i < r.Length; i++) sb.Append(r[i].ToString("x2"));
            return sb.ToString();
        }
    }
    public static string ClientIp()
    {
        try { string ip = HttpContext.Current.Request.UserHostAddress; return ip == null ? null : (ip.Length > 45 ? ip.Substring(0, 45) : ip); }
        catch { return null; }
    }
    public static string Short(object hash) { string h = hash as string; return string.IsNullOrEmpty(h) ? "\u2014" : h.Substring(0, Math.Min(12, h.Length)) + "\u2026"; }
    public static string Trunc(string s, int n) { if (s == null) return null; return s.Length <= n ? s : s.Substring(0, n); }

    // ---------- session / RBAC ----------
    public static int UserId { get { object o = HttpContext.Current.Session["UserId"]; return o == null ? 0 : (int)o; } }
    public static string Role { get { object o = HttpContext.Current.Session["RoleCode"]; return o == null ? "" : (string)o; } }
    public static string FullName { get { object o = HttpContext.Current.Session["FullName"]; return o == null ? "" : (string)o; } }
    /// <summary>A JE bound to a department only sees that department's tenders; everyone else sees all (DBNull = no scope).</summary>
    public static object ScopeDept
    {
        get
        {
            object d = HttpContext.Current.Session["DepartmentId"];
            if (Role == "JE" && d != null) return d;
            return DBNull.Value;
        }
    }

    /// <summary>Returns false (and queues a redirect) if not logged in or role not allowed. Callers must return when false.</summary>
    public static bool Guard(params string[] roles)
    {
        HttpContext ctx = HttpContext.Current;
        if (ctx.Session == null || ctx.Session["UserId"] == null)
        {
            FormsAuthentication.SignOut();
            ctx.Response.Redirect("~/Login.aspx", false); ctx.ApplicationInstance.CompleteRequest(); return false;
        }
        if (roles != null && roles.Length > 0 && Array.IndexOf(roles, Role) < 0)
        {
            ctx.Response.Redirect("~/AccessDenied.aspx", false); ctx.ApplicationInstance.CompleteRequest(); return false;
        }
        return true;
    }

    public static string RoleName(string code)
    {
        switch (code)
        {
            case "JE": return "Junior Engineer (JE)";
            case "KAKSH": return "Nividha Kaksh";
            case "SAMITY": return "Samity";
            case "AUDIT": return "Chief Audit";
            default: return code;
        }
    }

    // ---------- workflow vocabulary ----------
    public static string StatusLabel(string code)
    {
        switch (code)
        {
            case "PENDING_DATES_NIT": return "Pending Dates & NIT";
            case "JE_TECH_VERIFICATION": return "JE Tech Verification";
            case "KAKSH_SCRUTINY": return "Kaksh Scrutiny";
            case "SHORTFALL_ACTIVE": return "Shortfall Active";
            case "SAMITY_FIN_APPROVAL": return "Samity Financial Approval";
            case "JE_FIN_ENTRY": return "JE Financial Entry";
            case "CHIEF_AUDIT_APPROVAL": return "Chief Audit Approval";
            case "READY_FOR_WO": return "Ready for Work Order";
            case "AWARDED": return "Awarded";
            default: return code;
        }
    }
    public static string BadgeClass(string code)
    {
        switch (code)
        {
            case "SHORTFALL_ACTIVE": return "b-warn";
            case "CHIEF_AUDIT_APPROVAL": return "b-audit";
            case "READY_FOR_WO": case "AWARDED": return "b-ok";
            default: return "b-info";
        }
    }
    public static string[] StatusesForRole(string role)
    {
        switch (role)
        {
            case "JE": return new string[] { "JE_TECH_VERIFICATION", "JE_FIN_ENTRY", "READY_FOR_WO" };
            case "KAKSH": return new string[] { "PENDING_DATES_NIT", "KAKSH_SCRUTINY", "SHORTFALL_ACTIVE" };
            case "SAMITY": return new string[] { "SAMITY_FIN_APPROVAL" };
            case "AUDIT": return new string[] { "CHIEF_AUDIT_APPROVAL" };
            default: return new string[] { };
        }
    }
    public static bool IsMyAction(string status) { return Array.IndexOf(StatusesForRole(Role), status) >= 0; }

    public static string InClause(List<SqlParameter> ps, string prefix, string[] vals)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < vals.Length; i++)
        {
            string n = "@" + prefix + i; ps.Add(new SqlParameter(n, vals[i]));
            if (i > 0) sb.Append(","); sb.Append(n);
        }
        return sb.Length == 0 ? "''" : sb.ToString();
    }

    // ---------- audit / error logging ----------
    public static void LogAudit(SqlConnection c, SqlTransaction tx, int tenderId, string from, string to, string title, string remarks, string docHash)
    {
        Exec(c, tx,
            "INSERT INTO AuditTrailLogs (TenderId,FromStatus,ToStatus,ActionTitle,Remarks,ActorUserId,ActorRole,IpAddress,DocumentHash) " +
            "VALUES (@t,@f,@to,@a,@r,@u,@role,@ip,@h)",
            P("@t", tenderId), P("@f", from), P("@to", to), P("@a", Trunc(title, 150)), P("@r", remarks),
            P("@u", UserId), P("@role", Role), P("@ip", ClientIp()), P("@h", docHash));
    }

    public static void LogError(Exception ex, string url, int? userId)
    {
        try
        {
            if (ex == null) return;
            Exec("INSERT INTO ErrorLogs (PageUrl,UserId,Message,StackTrace) VALUES (@p,@u,@m,@s)",
                P("@p", Trunc(url, 300)), P("@u", userId.HasValue ? (object)userId.Value : null), P("@m", ex.Message), P("@s", ex.ToString()));
        }
        catch { }
    }

    // ---------- uploads ----------
    public static string UploadRoot()
    {
        string p = ConfigurationManager.AppSettings["UploadRootPath"];
        if (string.IsNullOrEmpty(p)) p = "~/App_Data/Uploads";
        if (p.StartsWith("~")) p = HttpContext.Current.Server.MapPath(p);
        if (!Directory.Exists(p)) Directory.CreateDirectory(p);
        return p;
    }

    /// <summary>Null + err==null: nothing selected. Null + err!=null: rejected. Otherwise saved (GUID name) with SHA-256.</summary>
    public static UpFile Save(FileUpload fu, string[] exts, out string err)
    {
        err = null;
        if (fu == null || !fu.HasFile) return null;
        string name = Path.GetFileName(fu.PostedFile.FileName);
        string ext = Path.GetExtension(name).ToLowerInvariant();
        if (Array.IndexOf(exts, ext) < 0) { err = "Invalid file type '" + ext + "'. Allowed: " + string.Join(", ", exts) + "."; return null; }
        if (fu.PostedFile.ContentLength <= 0) { err = "The selected file is empty."; return null; }
        if (fu.PostedFile.ContentLength > MaxUploadBytes) { err = "File exceeds the 10 MB limit."; return null; }
        byte[] buf = fu.FileBytes;
        if (ext == ".pdf" && !(buf.Length > 4 && buf[0] == 0x25 && buf[1] == 0x50 && buf[2] == 0x44 && buf[3] == 0x46))
        { err = "The file is not a valid PDF."; return null; }
        string stored = Guid.NewGuid().ToString("N") + ext;
        File.WriteAllBytes(Path.Combine(UploadRoot(), stored), buf);
        UpFile u = new UpFile();
        u.Original = Trunc(name, 255); u.Stored = stored; u.ContentType = Trunc(fu.PostedFile.ContentType, 100);
        u.Size = buf.Length; u.Sha = Sha256(buf);
        return u;
    }

    public static int InsertDoc(SqlConnection c, SqlTransaction tx, int tenderId, string category, UpFile f)
    {
        object id = Scalar(c, tx,
            "INSERT INTO TenderDocuments (TenderId,DocCategory,OriginalFileName,StoredFileName,ContentType,FileSizeBytes,Sha256Hash,UploadedBy) " +
            "VALUES (@t,@c,@o,@s,@ct,@sz,@h,@u); SELECT CAST(SCOPE_IDENTITY() AS INT);",
            P("@t", tenderId), P("@c", category), P("@o", f.Original), P("@s", f.Stored), P("@ct", f.ContentType),
            P("@sz", f.Size), P("@h", f.Sha), P("@u", UserId));
        return (int)id;
    }
}
