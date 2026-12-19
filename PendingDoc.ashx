<%@ WebHandler Language="C#" Class="PendingDoc" %>
using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.SessionState;

public class PendingDoc : IHttpHandler, IReadOnlySessionState
{
    public bool IsReusable { get { return false; } }

    public void ProcessRequest(HttpContext ctx)
    {
        if (ctx.Session == null || ctx.Session["UserId"] == null)
        {
            ctx.Response.StatusCode = 401;
            ctx.Response.Write("Login required.");
            return;
        }
        if (DbHelper.Role != "JE")
        {
            ctx.Response.StatusCode = 403;
            ctx.Response.Write("Forbidden.");
            return;
        }

        string id = ctx.Request.QueryString["id"];
        DataTable pending = ctx.Session["PendingDocs"] as DataTable;
        if (string.IsNullOrEmpty(id) || pending == null)
        {
            ctx.Response.StatusCode = 404;
            return;
        }
        DataRow[] rows = pending.Select("Id='" + id.Replace("'", "''") + "'");
        if (rows.Length == 0)
        {
            ctx.Response.StatusCode = 404;
            return;
        }

        string stored = Path.GetFileName(Convert.ToString(rows[0]["Stored"]));
        string path = Path.Combine(DbHelper.UploadRoot(), stored);
        if (!File.Exists(path))
        {
            ctx.Response.StatusCode = 404;
            ctx.Response.Write("File missing.");
            return;
        }

        string original = Convert.ToString(rows[0]["Original"]);
        string contentType = Convert.ToString(rows[0]["ContentType"]);
        if (ctx.Request.QueryString["mode"] == "preview" && Path.GetExtension(original).ToLowerInvariant() == ".pdf")
        {
            ctx.Response.Clear();
            ctx.Response.ContentType = "application/pdf";
            ctx.Response.AddHeader("Content-Disposition", "inline; filename=\"" + original.Replace("\"", "") + "\"");
            ctx.Response.AddHeader("X-Content-Type-Options", "nosniff");
            ctx.Response.TransmitFile(path);
            ctx.Response.End();
            return;
        }

        ctx.Response.Clear();
        ctx.Response.ContentType = string.IsNullOrEmpty(contentType) ? "application/octet-stream" : contentType;
        ctx.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + original.Replace("\"", "") + "\"");
        ctx.Response.AddHeader("X-Content-Type-Options", "nosniff");
        ctx.Response.Cache.SetCacheability(HttpCacheability.NoCache);
        ctx.Response.TransmitFile(path);
        ctx.Response.End();
    }
}
