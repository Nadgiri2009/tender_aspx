<%@ Application Language="C#" %>
<script runat="server">
    void Application_Error(object sender, EventArgs e)
    {
        try
        {
            Exception ex = Server.GetLastError();
            if (ex is HttpUnhandledException && ex.InnerException != null) ex = ex.InnerException;
            int? uid = null;
            try { if (Context.Session != null && Context.Session["UserId"] != null) uid = (int)Context.Session["UserId"]; } catch { }
            DbHelper.LogError(ex, Request.RawUrl, uid);
        }
        catch { }
    }
</script>
