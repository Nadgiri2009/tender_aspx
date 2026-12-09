using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TenderSearchPage : Page
{
    static readonly string[] SortableColumns = new string[]
    {
        "TenderNo", "Title", "DepartmentName", "CategoryName", "MethodName",
        "EstimatedCost", "PublishDate", "BidCloseDate", "StatusCode"
    };

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!CanBrowse()) return;
        if (!IsPostBack)
        {
            BindFilterOptions();
            if (Request.QueryString["q"] != null)
                txtQuery.Text = Request.QueryString["q"];
            BindResults();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (!CanBrowse()) return;
        gvTenders.PageIndex = 0;
        BindResults();
    }

    protected void gvTenders_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        if (!CanBrowse()) return;
        gvTenders.PageIndex = e.NewPageIndex;
        BindResults();
    }

    protected void gvTenders_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (!CanBrowse()) return;
        if (Array.IndexOf(SortableColumns, e.SortExpression) < 0)
        {
            Message("That column cannot be sorted.", false);
            return;
        }

        string currentSort = Convert.ToString(ViewState["SortExpression"]);
        string currentDirection = Convert.ToString(ViewState["SortDirection"]);
        ViewState["SortDirection"] = currentSort == e.SortExpression && currentDirection == "ASC" ? "DESC" : "ASC";
        ViewState["SortExpression"] = e.SortExpression;
        gvTenders.PageIndex = 0;
        BindResults();
    }

    bool CanBrowse()
    {
        if (Session != null && Session["ApplicantId"] != null)
            return true;
        return DbHelper.Guard("JE", "KAKSH", "SAMITY", "AUDIT");
    }

    void BindFilterOptions()
    {
        ddlDepartment.Items.Add(new ListItem("All departments", ""));
        DataTable departments = DbHelper.Query("SELECT DeptId,DeptName FROM dbo.Departments ORDER BY DeptName");
        foreach (DataRow row in departments.Rows)
            ddlDepartment.Items.Add(new ListItem(Convert.ToString(row["DeptName"]), Convert.ToString(row["DeptId"])));

        ddlStatus.Items.Add(new ListItem("All statuses", ""));
        DataTable statuses = DbHelper.Query(
            "SELECT DISTINCT StatusCode FROM dbo.Tenders WHERE StatusCode IS NOT NULL ORDER BY StatusCode");
        foreach (DataRow row in statuses.Rows)
        {
            string code = Convert.ToString(row["StatusCode"]);
            ddlStatus.Items.Add(new ListItem(DbHelper.StatusLabel(code), code));
        }

        ddlCategory.Items.Add(new ListItem("All categories", ""));
        foreach (TenderMasterOption option in TenderMasterOptions.GetCategories(true))
            ddlCategory.Items.Add(new ListItem(option.Name, option.Code));

        ddlMethod.Items.Add(new ListItem("All methods", ""));
        foreach (TenderMasterOption option in TenderMasterOptions.GetMethods(true))
            ddlMethod.Items.Add(new ListItem(option.Name, option.Code));
    }

    void BindResults()
    {
        string query = (txtQuery.Text ?? "").Trim();
        litSearchMessage.Text = "";
        litResultCount.Text = "";
        if (query.Length > 100)
        {
            Message("Search text must be 100 characters or fewer.", false);
            return;
        }

        List<SqlParameter> parameters = new List<SqlParameter>();
        System.Text.StringBuilder sql = new System.Text.StringBuilder(
            "SELECT t.TenderId,t.TenderNo,t.Title,t.DepartmentId,ISNULL(d.DeptName,'') AS DepartmentName," +
            "t.TenderCategory,ISNULL(c.CategoryName,t.TenderCategory) AS CategoryName," +
            "t.TenderMethod,ISNULL(m.MethodName,t.TenderMethod) AS MethodName," +
            "t.EstimatedCost,t.PublishDate,t.BidCloseDate,t.StatusCode,t.CreatedAt " +
            "FROM dbo.Tenders t " +
            "LEFT JOIN dbo.Departments d ON d.DeptId=t.DepartmentId " +
            "LEFT JOIN dbo.TenderCategories c ON c.CategoryCode=t.TenderCategory " +
            "LEFT JOIN dbo.TenderMethods m ON m.MethodCode=t.TenderMethod WHERE 1=1 ");

        if (query.Length > 0)
        {
            sql.Append("AND (CHARINDEX(@Query,ISNULL(t.TenderNo,''))>0 OR CHARINDEX(@Query,ISNULL(t.Title,''))>0 OR " +
                "CHARINDEX(@Query,ISNULL(d.DeptName,''))>0 OR CHARINDEX(@Query,ISNULL(t.StatusCode,''))>0) ");
            parameters.Add(DbHelper.P("@Query", query));
        }

        if (ddlDepartment.SelectedValue.Length > 0)
        {
            int departmentId;
            if (!int.TryParse(ddlDepartment.SelectedValue, out departmentId))
            {
                Message("Choose a valid department.", false);
                return;
            }
            sql.Append("AND t.DepartmentId=@DepartmentId ");
            parameters.Add(DbHelper.P("@DepartmentId", departmentId));
        }

        AddFilter(sql, parameters, "t.StatusCode", "@StatusCode", ddlStatus.SelectedValue);
        AddFilter(sql, parameters, "t.TenderCategory", "@Category", ddlCategory.SelectedValue);
        AddFilter(sql, parameters, "t.TenderMethod", "@Method", ddlMethod.SelectedValue);
        sql.Append("ORDER BY t.CreatedAt DESC,t.TenderId DESC");

        DataTable results = DbHelper.Query(sql.ToString(), parameters.ToArray());
        DataView view = results.DefaultView;
        string sortExpression = Convert.ToString(ViewState["SortExpression"]);
        string sortDirection = Convert.ToString(ViewState["SortDirection"]);
        if (Array.IndexOf(SortableColumns, sortExpression) >= 0 &&
            (sortDirection == "ASC" || sortDirection == "DESC"))
            view.Sort = "[" + sortExpression + "] " + sortDirection;

        litResultCount.Text = HttpUtility.HtmlEncode(
            "Showing " + results.Rows.Count.ToString(CultureInfo.InvariantCulture) + " tender" +
            (results.Rows.Count == 1 ? "" : "s"));
        gvTenders.DataSource = view;
        gvTenders.DataBind();
    }

    static void AddFilter(System.Text.StringBuilder sql, IList<SqlParameter> parameters,
        string column, string parameterName, string value)
    {
        if (string.IsNullOrEmpty(value)) return;
        sql.Append("AND ").Append(column).Append("=").Append(parameterName).Append(" ");
        parameters.Add(DbHelper.P(parameterName, value));
    }

    protected string FormatAmount(object value)
    {
        if (value == null || value == DBNull.Value) return "\u2014";
        return "\u20B9" + Convert.ToDecimal(value).ToString("N2", CultureInfo.InvariantCulture);
    }

    protected string FormatDate(object value)
    {
        if (value == null || value == DBNull.Value) return "\u2014";
        return Convert.ToDateTime(value).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
    }

    protected string StatusText(object value)
    {
        return DbHelper.StatusLabel(Convert.ToString(value));
    }

    protected string StatusBadgeClass(object value)
    {
        return DbHelper.BadgeClass(Convert.ToString(value));
    }

    protected string TenderDetailsUrl(object tenderId)
    {
        return ResolveUrl("~/TenderDetails.aspx?id=" + HttpUtility.UrlEncode(Convert.ToString(tenderId)));
    }

    void Message(string text, bool information)
    {
        litSearchMessage.Text = "<div class=\"alert " + (information ? "info" : "err") + "\">" +
            HttpUtility.HtmlEncode(text) + "</div>";
    }
}
