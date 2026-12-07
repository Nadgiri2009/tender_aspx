using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class DashboardPage : Page
{
    DataTable _tenders;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard()) return;
        if (!IsPostBack)
        {
            BindDepts();
            string filter = Request.QueryString["filter"];
            if (filter == "pending" || filter == "active" || filter == "value" || filter == "shortfalls" || filter == "compliance")
                hfDashboardFilter.Value = filter;
            chkMine.Checked = hfDashboardFilter.Value == "pending";
        }
        ShowQueueFilter();
        BindKpis();
        BindQueue();
    }

    void BindDepts()
    {
        DataTable d = DbHelper.Query("SELECT DeptId AS DepartmentId, DeptName AS DepartmentName FROM Departments WHERE IsActive=1 ORDER BY DeptName");
        ddlDept.DataSource = d; ddlDept.DataTextField = "DepartmentName"; ddlDept.DataValueField = "DepartmentId"; ddlDept.DataBind();
        ddlDept.Items.Insert(0, new ListItem("All Departments", ""));
    }

    const string FinApply = "OUTER APPLY (SELECT TOP 1 AsdRequired FROM FinancialBidDetails fb WHERE fb.TenderId=t.TenderId ORDER BY fb.FinId DESC) f ";

    void BindKpis()
    {
        List<SqlParameter> ps = new List<SqlParameter>();
        string mine = DbHelper.InClause(ps, "r", DbHelper.StatusesForRole(DbHelper.Role));
        ps.Add(DbHelper.P("@Scope", DbHelper.ScopeDept));
        DataTable k = DbHelper.Query(
            "SELECT COUNT(*) AS Active, ISNULL(SUM(t.EstimatedCost),0) AS Val, " +
            "ISNULL(SUM(CASE WHEN t.EstimatedCost>2500000 THEN 1 ELSE 0 END),0) AS Sec73, " +
            "ISNULL(SUM(CASE WHEN ISNULL(f.AsdRequired,0)=1 THEN 1 ELSE 0 END),0) AS Asd, " +
            "ISNULL(SUM(CASE WHEN t.StatusCode IN (" + mine + ") THEN 1 ELSE 0 END),0) AS Pending " +
            "FROM Tenders t " + FinApply + "WHERE t.StatusCode<>'AWARDED' AND (@Scope IS NULL OR t.DepartmentId=@Scope)", ps.ToArray());
        object sf = DbHelper.Scalar(
            "SELECT COUNT(*) FROM TenderShortfalls s JOIN Tenders t ON t.TenderId=s.TenderId WHERE s.Status='OPEN' AND t.StatusCode<>'AWARDED' AND (@Scope IS NULL OR t.DepartmentId=@Scope)",
            DbHelper.P("@Scope", DbHelper.ScopeDept));
        DataRow r = k.Rows[0];
        decimal lakhs = Convert.ToDecimal(r["Val"]) / 100000m;
        litKpi.Text = "<div class='kpis'>" +
            Kpi("pending", Convert.ToString(r["Pending"]), "Pending My Action", "View tenders waiting for your role", "kpi-pending") +
            Kpi("active", Convert.ToString(r["Active"]), "Active Tenders", "View all active tenders", "kpi-active") +
            Kpi("value", "&#8377; " + lakhs.ToString("N2") + " L", "Estimated Value", "View active tenders and their estimated value", "kpi-value") +
            Kpi("shortfalls", Convert.ToString(sf), "Open Shortfalls", "View tenders with an open shortfall", "kpi-shortfalls") +
            Kpi("compliance", Convert.ToString(r["Sec73"]) + " / " + Convert.ToString(r["Asd"]), "Compliance Alerts", "View Section 73 and ASD alerts", "kpi-compliance") + "</div>";
    }

    static string Kpi(string filter, string value, string label, string description, string style)
    {
        return "<a class='kpi " + style + "' href='Dashboard.aspx?filter=" + filter + "#queue' title='" +
            HttpUtility.HtmlAttributeEncode(description) + "'>" +
            "<span class='kpi-icon' aria-hidden='true'><svg viewBox='0 0 24 24'><path d='M4 19V5m0 14h16M8 15l3-4 3 2 5-7'></path></svg></span>" +
            "<b>" + value + "</b><span class='kpi-label'>" + HttpUtility.HtmlEncode(label) + "</span>" +
            "<small>" + HttpUtility.HtmlEncode(description) + "</small></a>";
    }

    string FilterLabel(string filter)
    {
        switch (filter)
        {
            case "pending": return "Pending My Action";
            case "active": return "Active Tenders";
            case "value": return "Estimated Value";
            case "shortfalls": return "Open Shortfalls";
            case "compliance": return "Compliance Alerts";
            default: return null;
        }
    }

    void ShowQueueFilter()
    {
        string label = FilterLabel(hfDashboardFilter.Value);
        litQueueFilter.Text = label == null ? "" :
            "<div class='queue-filter'>Showing: <b>" + HttpUtility.HtmlEncode(label) +
            "</b><a href='Dashboard.aspx#queue'>Clear filter</a></div>";
    }

    protected void chkMine_CheckedChanged(object sender, EventArgs e)
    {
        hfDashboardFilter.Value = chkMine.Checked ? "pending" : "";
        ShowQueueFilter();
        BindQueue();
    }

    void BindQueue()
    {
        List<SqlParameter> ps = new List<SqlParameter>();
        string sql =
            "SELECT t.TenderId, t.TenderNo, t.Title, t.StatusCode, t.EstimatedCost, t.IsPreBidRequired, t.PublishDate, t.DepartmentId, d.DeptName AS DepartmentName, " +
            "CASE WHEN t.EstimatedCost>2500000 THEN 1 ELSE 0 END AS Sec73, ISNULL(f.AsdRequired,0) AS Asd " +
            "FROM Tenders t JOIN Departments d ON d.DeptId=t.DepartmentId " + FinApply +
            "WHERE t.StatusCode<>'AWARDED' AND (@Scope IS NULL OR t.DepartmentId=@Scope) ";
        ps.Add(DbHelper.P("@Scope", DbHelper.ScopeDept));
        int dept;
        if (int.TryParse(ddlDept.SelectedValue, out dept)) { sql += "AND t.DepartmentId=@Dept "; ps.Add(DbHelper.P("@Dept", dept)); }
        string q = txtSearch.Text.Trim();
        if (q.Length > 0)
        {
            sql += "AND (t.TenderNo LIKE @q OR t.Title LIKE @q) ";
            ps.Add(DbHelper.P("@q", "%" + q.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%"));
        }
        if (chkMine.Checked) sql += "AND t.StatusCode IN (" + DbHelper.InClause(ps, "m", DbHelper.StatusesForRole(DbHelper.Role)) + ") ";
        else if (hfDashboardFilter.Value == "shortfalls")
            sql += "AND EXISTS (SELECT 1 FROM TenderShortfalls s WHERE s.TenderId=t.TenderId AND s.Status='OPEN') ";
        else if (hfDashboardFilter.Value == "compliance")
            sql += "AND (t.EstimatedCost>2500000 OR ISNULL(f.AsdRequired,0)=1) ";
        sql += "ORDER BY d.DeptName, t.CreatedAt DESC";
        _tenders = DbHelper.Query(sql, ps.ToArray());

        DataView dv = new DataView(_tenders);
        DataTable depts = dv.ToTable(true, "DepartmentId", "DepartmentName");
        rptDept.DataSource = depts; rptDept.DataBind();
        litEmpty.Text = depts.Rows.Count == 0 ? "<div class='alert info'>No tenders match the current filters.</div>" : "";
    }

    protected void rptDept_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
        DataRowView drv = (DataRowView)e.Item.DataItem;
        Repeater inner = (Repeater)e.Item.FindControl("rptTenders");
        DataView v = new DataView(_tenders);
        v.RowFilter = "DepartmentId=" + Convert.ToInt32(drv["DepartmentId"]);
        inner.DataSource = v; inner.DataBind();
    }
}
