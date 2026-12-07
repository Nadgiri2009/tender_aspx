using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;

public partial class MasterDataPage : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        if (!IsPostBack) BindSelectedView();
    }

    void BindSelectedView()
    {
        string view = (Request.QueryString["view"] ?? "Departments").Trim();
        string title;
        string description;
        string sql;
        IEnumerable<TenderMasterOption> options = null;
        string optionColumn = null;
        string optionTitle = null;
        switch (view.ToLowerInvariant())
        {
            case "designation":
                title = "Designation";
                description = "Distinct staff designations currently assigned to users.";
                sql = "SELECT ROW_NUMBER() OVER (ORDER BY Designation) AS [S.No.], Designation, COUNT(*) AS [Users] " +
                    "FROM dbo.Users WHERE NULLIF(LTRIM(RTRIM(Designation)), '') IS NOT NULL GROUP BY Designation ORDER BY Designation";
                break;
            case "departments":
                title = "Departments";
                description = "Departments configured in the tender management database.";
                sql = "SELECT ROW_NUMBER() OVER (ORDER BY DeptName) AS [S.No.], DeptId AS [Department ID], DeptName AS [Department], " +
                    "DeptCode AS [Code], CASE WHEN IsActive=1 THEN 'Active' ELSE 'Inactive' END AS [Status] " +
                    "FROM dbo.Departments ORDER BY DeptName";
                break;
            case "users":
                title = "Users";
                description = "Internal portal users and their current role and department assignments.";
                sql = "SELECT u.UserId AS [User ID], u.FullName AS [Name], u.MobileNo AS [Mobile], u.RoleCode AS [Role], " +
                    "ISNULL(d.DeptName, '—') AS [Department], ISNULL(u.Designation, '—') AS [Designation], " +
                    "CASE WHEN u.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS [Status] " +
                    "FROM dbo.Users u LEFT JOIN dbo.Departments d ON d.DeptId=u.DepartmentId ORDER BY u.FullName";
                break;
            case "roles":
                title = "Roles";
                description = "Role codes currently assigned to internal portal users.";
                sql = "SELECT ROW_NUMBER() OVER (ORDER BY RoleCode) AS [S.No.], RoleCode AS [Role], COUNT(*) AS [Users] " +
                    "FROM dbo.Users WHERE NULLIF(LTRIM(RTRIM(RoleCode)), '') IS NOT NULL GROUP BY RoleCode ORDER BY RoleCode";
                break;
            case "tendercategory":
                title = "Tender Category";
                description = "Categories available when creating tenders, with the number of tenders using each category.";
                options = TenderMasterOptions.Categories;
                optionColumn = "TenderCategory";
                optionTitle = "Category";
                sql = null;
                break;
            case "tendermethod":
                title = "Tender Method";
                description = "Methods available when creating tenders, with the number of tenders using each method.";
                options = TenderMasterOptions.Methods;
                optionColumn = "TenderMethod";
                optionTitle = "Method";
                sql = null;
                break;
            default:
                title = "Master Data";
                description = "";
                litNotice.Text = "<div class=\"alert err\">Choose a valid master data view from the navigation.</div>";
                gvMasterData.Visible = false;
                return;
        }

        litTitle.Text = title;
        litDescription.Text = description;
        DataTable data = options == null ? DbHelper.Query(sql) : BuildOptionUsage(options, optionColumn, optionTitle);
        gvMasterData.DataSource = data;
        gvMasterData.DataBind();
        litEmpty.Text = data.Rows.Count == 0 ? "<div class=\"alert info\">No records are available for this view yet.</div>" : "";
    }

    static DataTable BuildOptionUsage(IEnumerable<TenderMasterOption> options, string columnName, string optionTitle)
    {
        DataTable usage = DbHelper.Query(
            "SELECT " + columnName + " AS OptionCode, COUNT(*) AS TenderCount " +
            "FROM dbo.Tenders WHERE NULLIF(LTRIM(RTRIM(" + columnName + ")), '') IS NOT NULL " +
            "GROUP BY " + columnName + " ORDER BY " + columnName);
        Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in usage.Rows)
            counts[Convert.ToString(row["OptionCode"]).Trim()] = Convert.ToInt32(row["TenderCount"]);

        DataTable data = new DataTable();
        data.Columns.Add("S.No.", typeof(int));
        data.Columns.Add(optionTitle, typeof(string));
        data.Columns.Add("Tenders", typeof(int));
        HashSet<string> configuredCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int serial = 0;
        foreach (TenderMasterOption option in options)
        {
            int count;
            counts.TryGetValue(option.Code, out count);
            data.Rows.Add(++serial, option.Name, count);
            configuredCodes.Add(option.Code);
        }
        foreach (KeyValuePair<string, int> count in counts)
        {
            if (!configuredCodes.Contains(count.Key))
                data.Rows.Add(++serial, count.Key, count.Value);
        }
        return data;
    }
}
