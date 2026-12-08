using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterDataPage : Page
{
    static readonly string[] StaffRoles = { "JE", "KAKSH", "SAMITY", "AUDIT" };

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        if (!DbHelper.Guard("JE")) return;
        if (CurrentView() == "users") BindUserEditorLists();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        ConfigureView();
        if (!IsPostBack) BindSelectedView();
    }

    string CurrentView()
    {
        return (Request.QueryString["view"] ?? "Departments").Trim().ToLowerInvariant();
    }

    void ConfigureView()
    {
        string view = CurrentView();
        bool editable = view != "roles";
        string title;
        string description;
        switch (view)
        {
            case "designation":
                title = "Designation";
                description = "Manage designations available to staff users. Deactivation preserves existing user records.";
                break;
            case "departments":
                title = "Departments";
                description = "Manage departments. Deactivation preserves existing tender and user references.";
                break;
            case "users":
                title = "Users";
                description = "Manage staff accounts and fixed portal role assignments. Deactivation blocks future sign-in.";
                break;
            case "roles":
                title = "Roles";
                description = "Built-in portal roles and their current staff assignments. Role definitions are read-only.";
                editable = false;
                break;
            case "tendercategory":
                title = "Tender Category";
                description = "Manage categories available when creating tenders. Deactivation preserves historical tender values.";
                break;
            case "tendermethod":
                title = "Tender Method";
                description = "Manage methods available when creating tenders. Deactivation preserves historical tender values.";
                break;
            default:
                litTitle.Text = "Master Data";
                litDescription.Text = "";
                litNotice.Text = "<div class=\"alert err\">Choose a valid master data view from the navigation.</div>";
                gvMasterData.Visible = false;
                btnNew.Visible = false;
                pnlEditor.Visible = false;
                return;
        }

        litTitle.Text = title;
        litDescription.Text = description;
        gvMasterData.Visible = true;
        btnNew.Visible = editable;
        pnlNameField.Visible = true;
        pnlCodeField.Visible = view == "departments" || view == "tendercategory" || view == "tendermethod";
        pnlMobileField.Visible = view == "users";
        pnlRoleField.Visible = view == "users";
        pnlDepartmentField.Visible = view == "users";
        pnlDesignationField.Visible = view == "users";
        pnlActiveField.Visible = editable;
        lblName.Text = view == "users" ? "Full name" :
            view == "designation" ? "Designation" :
            view == "departments" ? "Department name" :
            view == "tendercategory" ? "Category name" :
            view == "tendermethod" ? "Method name" : "Role";
        lblCode.Text = view == "departments" ? "Department code" :
            view == "tendercategory" ? "Category code" : "Method code";
        gvMasterData.Columns[2].Visible = pnlCodeField.Visible;
        gvMasterData.Columns[3].Visible = view == "users";
        gvMasterData.Columns[4].Visible = view == "users" || view == "roles";
        gvMasterData.Columns[5].Visible = view == "users";
        gvMasterData.Columns[6].Visible = view == "users";
        gvMasterData.Columns[7].Visible = view != "roles";
        gvMasterData.Columns[8].Visible = view == "departments" || view == "designation" ||
            view == "roles" || view == "tendercategory" || view == "tendermethod";
        gvMasterData.Columns[8].HeaderText = view == "designation" || view == "roles" ? "Users" : "Tenders";
        gvMasterData.Columns[9].Visible = editable;
    }

    void BindUserEditorLists()
    {
        ddlRole.Items.Clear();
        ddlRole.Items.Add(new ListItem("-- Select role --", ""));
        foreach (string role in StaffRoles)
            ddlRole.Items.Add(new ListItem(DbHelper.RoleName(role), role));

        ddlDepartment.Items.Clear();
        ddlDepartment.Items.Add(new ListItem("-- No department --", ""));
        DataTable departments = DbHelper.Query(
            "SELECT DeptId, DeptName, IsActive FROM dbo.Departments ORDER BY DeptName");
        foreach (DataRow row in departments.Rows)
        {
            bool active = Convert.ToBoolean(row["IsActive"]);
            string name = Convert.ToString(row["DeptName"]);
            ddlDepartment.Items.Add(new ListItem(name + (active ? "" : " (inactive)"), Convert.ToString(row["DeptId"])));
        }

        ddlDesignation.Items.Clear();
        ddlDesignation.Items.Add(new ListItem("-- No designation --", ""));
        DataTable designations = DbHelper.Query(
            "SELECT DesignationName, IsActive FROM dbo.Designations ORDER BY DesignationName");
        foreach (DataRow row in designations.Rows)
        {
            bool active = Convert.ToBoolean(row["IsActive"]);
            string name = Convert.ToString(row["DesignationName"]);
            ddlDesignation.Items.Add(new ListItem(name + (active ? "" : " (inactive)"), name));
        }
    }

    void BindSelectedView()
    {
        DataTable data;
        switch (CurrentView())
        {
            case "designation":
                data = DbHelper.Query(
                    "SELECT CAST(d.DesignationId AS VARCHAR(20)) AS RecordKey, " +
                    "ROW_NUMBER() OVER (ORDER BY d.DesignationName) AS Serial, d.DesignationName AS Name, " +
                    "'' AS Code, '' AS Mobile, '' AS Role, '' AS Department, '' AS Designation, " +
                    "CASE WHEN d.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                    "(SELECT COUNT(*) FROM dbo.Users u WHERE u.Designation=d.DesignationName) AS Usage " +
                    "FROM dbo.Designations d ORDER BY d.DesignationName");
                break;
            case "departments":
                data = DbHelper.Query(
                    "SELECT CAST(d.DeptId AS VARCHAR(20)) AS RecordKey, " +
                    "ROW_NUMBER() OVER (ORDER BY d.DeptName) AS Serial, d.DeptName AS Name, " +
                    "ISNULL(d.DeptCode,'') AS Code, '' AS Mobile, '' AS Role, '' AS Department, '' AS Designation, " +
                    "CASE WHEN d.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                    "(SELECT COUNT(*) FROM dbo.Tenders t WHERE t.DepartmentId=d.DeptId) AS Usage " +
                    "FROM dbo.Departments d ORDER BY d.DeptName");
                break;
            case "users":
                data = DbHelper.Query(
                    "SELECT CAST(u.UserId AS VARCHAR(20)) AS RecordKey, " +
                    "ROW_NUMBER() OVER (ORDER BY u.FullName,u.UserId) AS Serial, u.FullName AS Name, " +
                    "'' AS Code, u.MobileNo AS Mobile, u.RoleCode AS Role, ISNULL(d.DeptName,'') AS Department, " +
                    "ISNULL(u.Designation,'') AS Designation, CASE WHEN u.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                    "0 AS Usage FROM dbo.Users u LEFT JOIN dbo.Departments d ON d.DeptId=u.DepartmentId " +
                    "ORDER BY u.FullName,u.UserId");
                break;
            case "roles":
                data = DbHelper.Query(
                    "SELECT r.RoleCode AS RecordKey, ROW_NUMBER() OVER (ORDER BY r.RoleCode) AS Serial, " +
                    "r.RoleCode AS Name, '' AS Code, '' AS Mobile, r.RoleCode AS Role, '' AS Department, '' AS Designation, " +
                    "'Built-in' AS Status, COUNT(u.UserId) AS Usage FROM " +
                    "(SELECT 'JE' AS RoleCode UNION ALL SELECT 'KAKSH' UNION ALL SELECT 'SAMITY' UNION ALL SELECT 'AUDIT') r " +
                    "LEFT JOIN dbo.Users u ON u.RoleCode=r.RoleCode GROUP BY r.RoleCode ORDER BY r.RoleCode");
                break;
            case "tendercategory":
                data = DbHelper.Query(
                    "SELECT c.CategoryCode AS RecordKey, ROW_NUMBER() OVER (ORDER BY c.SortOrder,c.CategoryName) AS Serial, " +
                    "c.CategoryName AS Name, c.CategoryCode AS Code, '' AS Mobile, '' AS Role, '' AS Department, '' AS Designation, " +
                    "CASE WHEN c.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                    "(SELECT COUNT(*) FROM dbo.Tenders t WHERE t.TenderCategory=c.CategoryCode) AS Usage " +
                    "FROM dbo.TenderCategories c ORDER BY c.SortOrder,c.CategoryName");
                break;
            default:
                data = DbHelper.Query(
                    "SELECT m.MethodCode AS RecordKey, ROW_NUMBER() OVER (ORDER BY m.SortOrder,m.MethodName) AS Serial, " +
                    "m.MethodName AS Name, m.MethodCode AS Code, '' AS Mobile, '' AS Role, '' AS Department, '' AS Designation, " +
                    "CASE WHEN m.IsActive=1 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                    "(SELECT COUNT(*) FROM dbo.Tenders t WHERE t.TenderMethod=m.MethodCode) AS Usage " +
                    "FROM dbo.TenderMethods m ORDER BY m.SortOrder,m.MethodName");
                break;
        }
        gvMasterData.DataSource = data;
        gvMasterData.DataBind();
    }

    protected void gvMasterData_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        gvMasterData.PageIndex = e.NewPageIndex;
        BindSelectedView();
    }

    protected void gvMasterData_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        if (e.CommandName == "EditRecord")
        {
            LoadRecord(Convert.ToString(e.CommandArgument));
            return;
        }
        if (e.CommandName != "DeactivateRecord") return;
        DeactivateRecord(Convert.ToString(e.CommandArgument));
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        ClearEditor();
        pnlEditor.Visible = true;
        litEditorTitle.Text = "Add " + HttpUtility.HtmlEncode(EntityName(CurrentView()));
        ConfigureCodeInput(false);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        ClearEditor();
        pnlEditor.Visible = false;
        litNotice.Text = "";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        string error;
        try
        {
            if (!TrySave(out error))
            {
                Notice(error, false);
                pnlEditor.Visible = true;
                return;
            }
            ClearEditor();
            pnlEditor.Visible = false;
            gvMasterData.PageIndex = 0;
            Notice(EntityName(CurrentView()) + " saved.", true);
            BindSelectedView();
        }
        catch (SqlException ex)
        {
            DbHelper.LogError(ex, Request.RawUrl, DbHelper.UserId);
            Notice(ex.Number == 2601 || ex.Number == 2627
                ? "A record with the same code, name, or mobile number already exists."
                : "The record could not be saved because of a database error. Check the application error log.", false);
            pnlEditor.Visible = true;
        }
    }

    bool TrySave(out string error)
    {
        error = "";
        string view = CurrentView();
        string key = (hfRecordKey.Value ?? "").Trim();
        bool editing = key.Length > 0;
        string name = (txtName.Text ?? "").Trim();
        if (name.Length == 0) { error = "Enter a name."; return false; }

        switch (view)
        {
            case "departments":
                if (name.Length > 150) { error = "Department name must be 150 characters or fewer."; return false; }
                return SaveDepartment(key, name, NormalizeCode(txtCode.Text), out error);
            case "designation":
                if (name.Length > 100) { error = "Designation must be 100 characters or fewer."; return false; }
                return SaveDesignation(key, name, out error);
            case "users":
                return SaveUser(key, name, out error);
            case "tendercategory":
                if (name.Length > 80) { error = "Category name must be 80 characters or fewer."; return false; }
                return SaveTenderOption("dbo.TenderCategories", "CategoryCode", key, name, NormalizeCode(txtCode.Text), editing, out error);
            case "tendermethod":
                if (name.Length > 80) { error = "Method name must be 80 characters or fewer."; return false; }
                return SaveTenderOption("dbo.TenderMethods", "MethodCode", key, name, NormalizeCode(txtCode.Text), editing, out error);
            default:
                error = "This view is read-only.";
                return false;
        }
    }

    bool SaveDepartment(string key, string name, string code, out string error)
    {
        error = "";
        if (name.Length > 150 || code.Length == 0 || code.Length > 30 ||
            !Regex.IsMatch(code, "^[A-Z0-9_-]+$"))
        {
            error = "Enter a department name and a code of up to 30 letters, numbers, underscores, or hyphens.";
            return false;
        }
        if (key.Length == 0)
        {
            DbHelper.Exec(
                "INSERT dbo.Departments(DeptName,DeptCode,SortOrder,IsActive,CreatedAt) " +
                "VALUES(@Name,@Code,ISNULL((SELECT MAX(SortOrder)+1 FROM dbo.Departments),1),@Active,GETDATE())",
                DbHelper.P("@Name", name), DbHelper.P("@Code", code), DbHelper.P("@Active", chkActive.Checked));
            return true;
        }
        int id;
        if (!int.TryParse(key, out id) || id < 1) { error = "Invalid department."; return false; }
        return DbHelper.Exec("UPDATE dbo.Departments SET DeptName=@Name,DeptCode=@Code,IsActive=@Active WHERE DeptId=@Id",
            DbHelper.P("@Name", name), DbHelper.P("@Code", code), DbHelper.P("@Active", chkActive.Checked), DbHelper.P("@Id", id)) == 1
            || MissingRecord(out error, "Department");
    }

    bool SaveDesignation(string key, string name, out string error)
    {
        error = "";
        if (name.Length == 0 || name.Length > 100) { error = "Designation must be 100 characters or fewer."; return false; }
        if (key.Length == 0)
        {
            DbHelper.Exec("INSERT dbo.Designations(DesignationName,IsActive) VALUES(@Name,@Active)",
                DbHelper.P("@Name", name), DbHelper.P("@Active", chkActive.Checked));
            return true;
        }

        int id;
        if (!int.TryParse(key, out id) || id < 1) { error = "Invalid designation."; return false; }
        using (SqlConnection connection = DbHelper.Open())
        using (SqlTransaction transaction = connection.BeginTransaction())
        {
            try
            {
                object oldValue = DbHelper.Scalar(connection, transaction,
                    "SELECT DesignationName FROM dbo.Designations WHERE DesignationId=@Id", DbHelper.P("@Id", id));
                if (oldValue == null || oldValue == DBNull.Value) { error = "This designation no longer exists."; return false; }
                string oldName = Convert.ToString(oldValue);
                if (DbHelper.Exec(connection, transaction,
                    "UPDATE dbo.Designations SET DesignationName=@Name,IsActive=@Active WHERE DesignationId=@Id",
                    DbHelper.P("@Name", name), DbHelper.P("@Active", chkActive.Checked), DbHelper.P("@Id", id)) != 1)
                {
                    error = "This designation no longer exists.";
                    return false;
                }
                DbHelper.Exec(connection, transaction, "UPDATE dbo.Users SET Designation=@Name WHERE Designation=@OldName",
                    DbHelper.P("@Name", name), DbHelper.P("@OldName", oldName));
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }

    bool SaveTenderOption(string table, string codeColumn, string key, string name, string code, bool editing, out string error)
    {
        error = "";
        if (!editing && (code.Length == 0 || code.Length > 40 || !Regex.IsMatch(code, "^[A-Z0-9_]+$")))
        {
            error = "Enter a code of up to 40 uppercase letters, numbers, or underscores.";
            return false;
        }
        if (editing)
        {
            return DbHelper.Exec(
                "UPDATE " + table + " SET " + (table == "dbo.TenderCategories" ? "CategoryName" : "MethodName") +
                "=@Name,IsActive=@Active WHERE " + codeColumn + "=@Code",
                DbHelper.P("@Name", name), DbHelper.P("@Active", chkActive.Checked), DbHelper.P("@Code", key)) == 1
                || MissingRecord(out error, EntityName(CurrentView()));
        }
        string nameColumn = table == "dbo.TenderCategories" ? "CategoryName" : "MethodName";
        DbHelper.Exec(
            "INSERT " + table + "(" + codeColumn + "," + nameColumn + ",SortOrder,IsActive) " +
            "VALUES(@Code,@Name,ISNULL((SELECT MAX(SortOrder)+1 FROM " + table + "),1),@Active)",
            DbHelper.P("@Code", code), DbHelper.P("@Name", name), DbHelper.P("@Active", chkActive.Checked));
        return true;
    }

    bool SaveUser(string key, string name, out string error)
    {
        error = "";
        if (name.Length > 120) { error = "Full name must be 120 characters or fewer."; return false; }
        string mobile = (txtMobile.Text ?? "").Trim();
        if (!Regex.IsMatch(mobile, "^[0-9]{10}$")) { error = "Enter a 10-digit mobile number."; return false; }
        string role = ddlRole.SelectedValue;
        if (Array.IndexOf(StaffRoles, role) < 0) { error = "Select a valid staff role."; return false; }
        int id = 0;
        if (key.Length > 0 && (!int.TryParse(key, out id) || id < 1)) { error = "Invalid user."; return false; }
        bool editing = id > 0;
        if (editing && id == DbHelper.UserId)
        {
            DataTable current = DbHelper.Query("SELECT RoleCode FROM dbo.Users WHERE UserId=@Id", DbHelper.P("@Id", id));
            if (current.Rows.Count == 0 || Convert.ToString(current.Rows[0]["RoleCode"]) != role || !chkActive.Checked)
            {
                error = "You cannot change your own role or deactivate your own account.";
                return false;
            }
        }

        object departmentId = null;
        if (!string.IsNullOrEmpty(ddlDepartment.SelectedValue))
        {
            int department;
            if (!int.TryParse(ddlDepartment.SelectedValue, out department) || department < 1)
            { error = "Select a valid department."; return false; }
            int available = Convert.ToInt32(DbHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.Departments WHERE DeptId=@Department AND " +
                "(IsActive=1 OR (@UserId IS NOT NULL AND DeptId=(SELECT DepartmentId FROM dbo.Users WHERE UserId=@UserId)))",
                DbHelper.P("@Department", department), DbHelper.P("@UserId", editing ? (object)id : null)));
            if (available == 0) { error = "Select an active department."; return false; }
            departmentId = department;
        }
        if (role == "JE" && departmentId == null)
        { error = "A Junior Engineer must be assigned to a department."; return false; }

        string designation = ddlDesignation.SelectedValue;
        if (!string.IsNullOrEmpty(designation))
        {
            int available = Convert.ToInt32(DbHelper.Scalar(
                "SELECT COUNT(*) FROM dbo.Designations WHERE DesignationName=@Designation AND " +
                "(IsActive=1 OR (@UserId IS NOT NULL AND DesignationName=(SELECT Designation FROM dbo.Users WHERE UserId=@UserId)))",
                DbHelper.P("@Designation", designation), DbHelper.P("@UserId", editing ? (object)id : null)));
            if (available == 0) { error = "Select an active designation."; return false; }
        }

        if (editing)
        {
            return DbHelper.Exec(
                "UPDATE dbo.Users SET FullName=@Name,MobileNo=@Mobile,RoleCode=@Role,DepartmentId=@Department," +
                "Designation=@Designation,IsActive=@Active WHERE UserId=@Id",
                DbHelper.P("@Name", name), DbHelper.P("@Mobile", mobile), DbHelper.P("@Role", role),
                DbHelper.P("@Department", departmentId), DbHelper.P("@Designation", string.IsNullOrEmpty(designation) ? null : designation),
                DbHelper.P("@Active", chkActive.Checked), DbHelper.P("@Id", id)) == 1
                || MissingRecord(out error, "User");
        }
        DbHelper.Exec(
            "INSERT dbo.Users(FullName,MobileNo,RoleCode,DepartmentId,Designation,IsActive) " +
            "VALUES(@Name,@Mobile,@Role,@Department,@Designation,@Active)",
            DbHelper.P("@Name", name), DbHelper.P("@Mobile", mobile), DbHelper.P("@Role", role),
            DbHelper.P("@Department", departmentId), DbHelper.P("@Designation", string.IsNullOrEmpty(designation) ? null : designation),
            DbHelper.P("@Active", chkActive.Checked));
        return true;
    }

    bool MissingRecord(out string error, string entity)
    {
        error = entity + " no longer exists. Refresh and try again.";
        return false;
    }

    void LoadRecord(string key)
    {
        string view = CurrentView();
        DataTable rows;
        switch (view)
        {
            case "departments":
                rows = DbHelper.Query("SELECT DeptName AS Name,DeptCode AS Code,IsActive FROM dbo.Departments WHERE DeptId=@Id", DbHelper.P("@Id", key));
                break;
            case "designation":
                rows = DbHelper.Query("SELECT DesignationName AS Name,IsActive FROM dbo.Designations WHERE DesignationId=@Id", DbHelper.P("@Id", key));
                break;
            case "users":
                rows = DbHelper.Query("SELECT FullName AS Name,MobileNo AS Mobile,RoleCode AS Role,DepartmentId,Designation,IsActive FROM dbo.Users WHERE UserId=@Id", DbHelper.P("@Id", key));
                break;
            case "tendercategory":
                rows = DbHelper.Query("SELECT CategoryName AS Name,CategoryCode AS Code,IsActive FROM dbo.TenderCategories WHERE CategoryCode=@Code", DbHelper.P("@Code", key));
                break;
            case "tendermethod":
                rows = DbHelper.Query("SELECT MethodName AS Name,MethodCode AS Code,IsActive FROM dbo.TenderMethods WHERE MethodCode=@Code", DbHelper.P("@Code", key));
                break;
            default:
                return;
        }
        if (rows.Rows.Count == 0) { Notice("That record no longer exists.", false); BindSelectedView(); return; }
        DataRow row = rows.Rows[0];
        hfRecordKey.Value = key;
        txtName.Text = Convert.ToString(row["Name"]);
        txtCode.Text = row.Table.Columns.Contains("Code") && row["Code"] != DBNull.Value ? Convert.ToString(row["Code"]) : "";
        txtMobile.Text = row.Table.Columns.Contains("Mobile") && row["Mobile"] != DBNull.Value ? Convert.ToString(row["Mobile"]) : "";
        chkActive.Checked = Convert.ToBoolean(row["IsActive"]);
        if (view == "users")
        {
            SelectValue(ddlRole, Convert.ToString(row["Role"]));
            SelectValue(ddlDepartment, row["DepartmentId"] == DBNull.Value ? "" : Convert.ToString(row["DepartmentId"]));
            SelectValue(ddlDesignation, row["Designation"] == DBNull.Value ? "" : Convert.ToString(row["Designation"]));
        }
        pnlEditor.Visible = true;
        litEditorTitle.Text = "Edit " + HttpUtility.HtmlEncode(EntityName(view));
        ConfigureCodeInput(true);
    }

    void ConfigureCodeInput(bool editing)
    {
        txtCode.Enabled = !(editing && (CurrentView() == "tendercategory" || CurrentView() == "tendermethod"));
    }

    static void SelectValue(DropDownList list, string value)
    {
        ListItem item = list.Items.FindByValue(value);
        if (item != null) list.SelectedValue = value;
    }

    void DeactivateRecord(string key)
    {
        string view = CurrentView();
        try
        {
            int changed;
            switch (view)
            {
                case "departments":
                    changed = DbHelper.Exec("UPDATE dbo.Departments SET IsActive=0 WHERE DeptId=@Id", DbHelper.P("@Id", key));
                    break;
                case "designation":
                    changed = DbHelper.Exec("UPDATE dbo.Designations SET IsActive=0 WHERE DesignationId=@Id", DbHelper.P("@Id", key));
                    break;
                case "users":
                    int userId;
                    if (!int.TryParse(key, out userId) || userId < 1) { Notice("Invalid user.", false); return; }
                    if (userId == DbHelper.UserId) { Notice("You cannot deactivate your own account.", false); return; }
                    changed = DbHelper.Exec("UPDATE dbo.Users SET IsActive=0 WHERE UserId=@Id", DbHelper.P("@Id", userId));
                    break;
                case "tendercategory":
                    changed = DbHelper.Exec("UPDATE dbo.TenderCategories SET IsActive=0 WHERE CategoryCode=@Code", DbHelper.P("@Code", key));
                    break;
                case "tendermethod":
                    changed = DbHelper.Exec("UPDATE dbo.TenderMethods SET IsActive=0 WHERE MethodCode=@Code", DbHelper.P("@Code", key));
                    break;
                default:
                    Notice("This view is read-only.", false);
                    return;
            }
            Notice(changed == 1 ? EntityName(view) + " deactivated." : "That record no longer exists.", changed == 1);
            BindSelectedView();
        }
        catch (SqlException ex)
        {
            DbHelper.LogError(ex, Request.RawUrl, DbHelper.UserId);
            Notice("The record could not be deactivated because of a database error. Check the application error log.", false);
        }
    }

    void ClearEditor()
    {
        hfRecordKey.Value = "";
        txtName.Text = "";
        txtCode.Text = "";
        txtMobile.Text = "";
        chkActive.Checked = true;
        if (ddlRole.Items.Count > 0) ddlRole.SelectedIndex = 0;
        if (ddlDepartment.Items.Count > 0) ddlDepartment.SelectedIndex = 0;
        if (ddlDesignation.Items.Count > 0) ddlDesignation.SelectedIndex = 0;
        litEditorTitle.Text = "";
    }

    static string NormalizeCode(string input)
    {
        return (input ?? "").Trim().ToUpperInvariant();
    }

    static string EntityName(string view)
    {
        switch (view)
        {
            case "designation": return "designation";
            case "departments": return "department";
            case "users": return "user";
            case "tendercategory": return "tender category";
            case "tendermethod": return "tender method";
            default: return "record";
        }
    }

    void Notice(string text, bool success)
    {
        litNotice.Text = "<div class=\"alert " + (success ? "ok" : "err") + "\">" +
            HttpUtility.HtmlEncode(text) + "</div>";
    }
}
