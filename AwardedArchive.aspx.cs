using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AwardedArchivePage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard()) return;
        if (!IsPostBack)
        {
            ddlDept.DataSource = DbHelper.Query("SELECT DeptId AS DepartmentId, DeptName AS DepartmentName FROM Departments WHERE IsActive=1 ORDER BY DeptName");
            ddlDept.DataTextField = "DepartmentName"; ddlDept.DataValueField = "DepartmentId"; ddlDept.DataBind();
            ddlDept.Items.Insert(0, new ListItem("All Departments", ""));
            BindGrid();
        }
    }

    protected void Filter_Changed(object sender, EventArgs e) { gv.PageIndex = 0; BindGrid(); }
    protected void gv_PageIndexChanging(object sender, GridViewPageEventArgs e) { gv.PageIndex = e.NewPageIndex; BindGrid(); }

    void BindGrid()
    {
        List<SqlParameter> ps = new List<SqlParameter>();
        string sql =
            "SELECT t.TenderId, t.TenderNo, t.Title, t.WorkOrderNo, t.AwardedAt, d.DeptName AS DepartmentName, f.L1BidderName, f.L1Amount " +
            "FROM Tenders t JOIN Departments d ON d.DeptId=t.DepartmentId " +
            "OUTER APPLY (SELECT TOP 1 L1BidderName, L1Amount FROM FinancialBidDetails fb WHERE fb.TenderId=t.TenderId ORDER BY fb.FinId DESC) f " +
            "WHERE t.StatusCode='AWARDED' AND (@Scope IS NULL OR t.DepartmentId=@Scope) ";
        ps.Add(DbHelper.P("@Scope", DbHelper.ScopeDept));
        int dept;
        if (int.TryParse(ddlDept.SelectedValue, out dept)) { sql += "AND t.DepartmentId=@Dept "; ps.Add(DbHelper.P("@Dept", dept)); }
        string q = txtSearch.Text.Trim();
        if (q.Length > 0)
        {
            sql += "AND (t.TenderNo LIKE @q OR t.Title LIKE @q OR t.WorkOrderNo LIKE @q) ";
            ps.Add(DbHelper.P("@q", "%" + q.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%"));
        }
        sql += "ORDER BY d.DeptName, t.AwardedAt DESC";
        gv.DataSource = DbHelper.Query(sql, ps.ToArray()); gv.DataBind();
    }
}
