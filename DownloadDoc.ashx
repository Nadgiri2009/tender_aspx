<%@ WebHandler Language="C#" Class="DownloadDoc" %>
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.SessionState;

public class DownloadDoc : IHttpHandler, IReadOnlySessionState
{
    public bool IsReusable { get { return false; } }

    public void ProcessRequest(HttpContext ctx)
    {
        if (ctx.Session == null || ctx.Session["UserId"] == null) { ctx.Response.StatusCode = 401; ctx.Response.Write("Login required."); return; }
        if (Array.IndexOf(new string[] { "JE", "KAKSH", "SAMITY", "AUDIT" }, DbHelper.Role) < 0) { ctx.Response.StatusCode = 403; ctx.Response.Write("Forbidden."); return; }
        int docId; if (!int.TryParse(ctx.Request.QueryString["docId"], out docId)) { ctx.Response.StatusCode = 400; return; }

        DataTable dt = DbHelper.Query(
            "SELECT d.StoredFileName, d.OriginalFileName FROM TenderDocuments d JOIN Tenders t ON t.TenderId=d.TenderId " +
            "WHERE d.DocId=@d AND (@Scope IS NULL OR t.DepartmentId=@Scope)", DbHelper.P("@d", docId), DbHelper.P("@Scope", DbHelper.ScopeDept));
        if (dt.Rows.Count == 0) { ctx.Response.StatusCode = 404; ctx.Response.Write("Not found."); return; }

        string stored = Path.GetFileName((string)dt.Rows[0]["StoredFileName"]);   // GUID name; strip any path
        string path = Path.Combine(DbHelper.UploadRoot(), stored);
        if (!File.Exists(path)) { ctx.Response.StatusCode = 404; ctx.Response.Write("File missing on server."); return; }

        string orig = (string)dt.Rows[0]["OriginalFileName"];
        string ascii = System.Text.RegularExpressions.Regex.Replace(orig, "[^A-Za-z0-9._-]", "_");
        ctx.Response.Clear();
        ctx.Response.ContentType = "application/octet-stream";
        ctx.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + ascii + "\"; filename*=UTF-8''" + Uri.EscapeDataString(orig));
        ctx.Response.AddHeader("X-Content-Type-Options", "nosniff");
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.Response.TransmitFile(path);
        ctx.Response.End();
    }
}
