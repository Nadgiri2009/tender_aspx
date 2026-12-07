using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CreateTenderPage : Page
{
    // Required-upload rows (UI structure only; documents themselves are stored in SQL Server)
    static readonly string[,] DocRows = new string[,] { { "BOQ", "Bill of Quantities (BOQ)", "1" }, { "TS_AA", "TS / AA Approval", "1" }, { "ESTIMATE", "Estimate", "0" } };

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        if (!IsPostBack) Session.Remove("PendingDocs");
        BindDocRows();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        if (!IsPostBack)
        {
            ddlDept.DataSource = DbHelper.Query("SELECT DeptId AS DepartmentId, DeptName AS DepartmentName FROM Departments WHERE IsActive=1 ORDER BY DeptName");
            ddlDept.DataTextField = "DepartmentName"; ddlDept.DataValueField = "DepartmentId"; ddlDept.DataBind();
            ddlDept.Items.Insert(0, new ListItem("-- Select --", ""));
            ddlWorkType.DataSource = DbHelper.Query("SELECT WorkTypeCode, WorkTypeName FROM WorkTypes WHERE IsActive=1 ORDER BY SortOrder, WorkTypeName");
            ddlWorkType.DataTextField = "WorkTypeName"; ddlWorkType.DataValueField = "WorkTypeCode"; ddlWorkType.DataBind();
            ddlWorkType.Items.Insert(0, new ListItem("-- Select --", ""));
            ddlTenderMethod.Items.Add(new ListItem("-- Select --", ""));
            ddlTenderMethod.Items.Add(new ListItem("Open e-Tender", "OPEN_E_TENDER"));
            ddlTenderMethod.Items.Add(new ListItem("Limited Tender", "LIMITED"));
            ddlTenderMethod.Items.Add(new ListItem("Single Tender", "SINGLE"));
            ddlTenderMethod.Items.Add(new ListItem("Request for Quotation", "RFQ"));
            ddlTenderCategory.Items.Add(new ListItem("-- Select --", ""));
            ddlTenderCategory.Items.Add(new ListItem("Works", "WORKS"));
            ddlTenderCategory.Items.Add(new ListItem("Goods", "GOODS"));
            ddlTenderCategory.Items.Add(new ListItem("Services", "SERVICES"));
            ddlTenderCategory.Items.Add(new ListItem("Consultancy", "CONSULTANCY"));
            ddlFinancialYear.Items.Add(new ListItem("-- Select --", ""));
            int currentYear = DateTime.Now.Month >= 4 ? DateTime.Now.Year : DateTime.Now.Year - 1;
            for (int year = currentYear - 1; year <= currentYear + 3; year++)
                ddlFinancialYear.Items.Add(new ListItem(year + "-" + (year + 1), year + "-" + (year + 1)));
            object sd = Session["DepartmentId"];
            if (sd != null && ddlDept.Items.FindByValue(sd.ToString()) != null) ddlDept.SelectedValue = sd.ToString();
        }
        pnlThirdPoint.Visible = rblPointCount.SelectedValue == "3";
        hfPointCount.Value = rblPointCount.SelectedValue == "3" ? "3" : "2";
        UpdateSteps();
    }

    // ---------- helpers ----------
    void ShowErr(string m) { litMsg.Text = "<div class=\"alert err\">" + HttpUtility.HtmlEncode(m) + "</div>"; }
    void ShowErrs(System.Collections.Generic.List<string> l)
    {
        StringBuilder sb = new StringBuilder("<div class=\"alert err\"><b>Please correct the following:</b><ul>");
        foreach (string s in l) sb.Append("<li>").Append(HttpUtility.HtmlEncode(s)).Append("</li>");
        litMsg.Text = sb.Append("</ul></div>").ToString();
    }
    void Go(int i) { litMsg.Text = ""; mv.ActiveViewIndex = i; UpdateSteps(); }
    void UpdateSteps()
    {
        string[] n = { "1. Basic Information", "2. Verification & Approval", "3. GIS Map", "4. Review & Submit" };
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < n.Length; i++) sb.Append("<span class=\"" + (i == mv.ActiveViewIndex ? "on" : "") + "\">" + HttpUtility.HtmlEncode(n[i]) + "</span>");
        litSteps.Text = sb.ToString();
    }

    static bool Dec(string s, out decimal v) { return decimal.TryParse((s ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out v); }

    protected void PointCount_Changed(object sender, EventArgs e)
    {
        hfPointCount.Value = rblPointCount.SelectedValue == "3" ? "3" : "2";
        pnlThirdPoint.Visible = hfPointCount.Value == "3";
    }

    // ---------- validation ----------
    bool Validate1(System.Collections.Generic.List<string> errs)
    {
        int before = errs.Count;
        string t = txtTitle.Text.Trim();
        if (t.Length == 0) errs.Add("Project title is required."); else if (t.Length > 100) errs.Add("Project title must be 100 characters or fewer.");
        if (txtDesc.Text.Trim().Length == 0) errs.Add("Project description is required.");
        int dept; if (!int.TryParse(ddlDept.SelectedValue, out dept) ||
            Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM Departments WHERE DeptId=@d AND IsActive=1", DbHelper.P("@d", dept))) == 0) errs.Add("Select a department.");
        if (string.IsNullOrEmpty(ddlTenderMethod.SelectedValue)) errs.Add("Select a tender method.");
        if (string.IsNullOrEmpty(ddlTenderCategory.SelectedValue)) errs.Add("Select a tender category.");
        if (string.IsNullOrEmpty(ddlFinancialYear.SelectedValue)) errs.Add("Select a budgeting financial year.");
        if (string.IsNullOrEmpty(ddlWorkType.SelectedValue) ||
            Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM WorkTypes WHERE WorkTypeCode=@c AND IsActive=1", DbHelper.P("@c", ddlWorkType.SelectedValue))) == 0) errs.Add("Select a work type.");
        decimal cost; if (!Dec(txtCost.Text, out cost) || cost <= 0 || cost > 9999999999999m) errs.Add("Estimated cost must be a positive amount.");
        if (txtTerms.Text.Trim().Length == 0) errs.Add("Terms and conditions are required.");
        if (rblPreBid.SelectedValue == "") errs.Add("Select whether a Pre-Bid meeting is required.");
        return errs.Count == before;
    }

    bool Validate2(System.Collections.Generic.List<string> errs)
    {
        int before = errs.Count;
        if (txtBudgetInformation.Text.Trim().Length == 0) errs.Add("Budget information is required.");
        if (txtBudget.Text.Trim().Length == 0) errs.Add("Budget head is required.");
        if (txtTsAa.Text.Trim().Length == 0) errs.Add("Technical sanction number is required.");
        if (txtTechnicalAuthority.Text.Trim().Length == 0) errs.Add("Sanctioning authority is required.");
        DateTime sanctionDate;
        if (!DateTime.TryParseExact(txtSanctionDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out sanctionDate))
            errs.Add("Enter a valid technical sanction date.");
        return errs.Count == before;
    }

    bool ValidateGis(System.Collections.Generic.List<string> errs)
    {
        int before = errs.Count;
        decimal a = 0m, b = 0m, c = 0m, d = 0m, e = 0m, f = 0m;
        if (!Dec(txtSLat.Text, out a) || !Dec(txtSLng.Text, out b) || !Dec(txtELat.Text, out c) || !Dec(txtELng.Text, out d))
            errs.Add("Select both required points on the GIS map.");
        else
        {
            if (a < 17.4m || a > 18.2m || c < 17.4m || c > 18.2m) errs.Add("Point 1 and 2 latitude must be within Solapur bounds (17.4 to 18.2).");
            if (b < 75.5m || b > 76.3m || d < 75.5m || d > 76.3m) errs.Add("Point 1 and 2 longitude must be within Solapur bounds (75.5 to 76.3).");
            if (a == c && b == d) errs.Add("Points 1 and 2 must be different.");
        }
        if (rblPointCount.SelectedValue == "3")
        {
            if (!Dec(txtThirdLat.Text, out e) || !Dec(txtThirdLng.Text, out f))
                errs.Add("Select point 3 on the GIS map.");
            else if (e < 17.4m || e > 18.2m || f < 75.5m || f > 76.3m)
                errs.Add("Point 3 must be within Solapur bounds (Lat 17.4 to 18.2, Lng 75.5 to 76.3).");
            else if (e == a && f == b || e == c && f == d)
                errs.Add("Point 3 must be different from points 1 and 2.");
        }
        if (txtLocationName.Text.Trim().Length == 0) errs.Add("Location name / site address is required.");
        return errs.Count == before;
    }

    DataTable Pending()
    {
        DataTable dt = Session["PendingDocs"] as DataTable;
        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("Category"); dt.Columns.Add("Original"); dt.Columns.Add("Stored"); dt.Columns.Add("ContentType");
            dt.Columns.Add("Size", typeof(long)); dt.Columns.Add("Sha");
            Session["PendingDocs"] = dt;
        }
        return dt;
    }

    bool Validate3(System.Collections.Generic.List<string> errs)
    {
        int before = errs.Count; DataTable p = Pending();
        for (int i = 0; i < DocRows.GetLength(0); i++)
            if (DocRows[i, 2] == "1" && p.Select("Category='" + DocRows[i, 0] + "'").Length == 0)
                errs.Add(DocRows[i, 1] + " must be uploaded.");
        return errs.Count == before;
    }

    // ---------- navigation ----------
    protected void btnNext1_Click(object s, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        var errs = new System.Collections.Generic.List<string>();
        if (!Validate1(errs)) { ShowErrs(errs); return; }
        Go(1);
    }
    protected void btnBack2_Click(object s, EventArgs e) { Go(0); }
    protected void btnNext2_Click(object s, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        var errs = new System.Collections.Generic.List<string>();
        if (!Validate2(errs)) { ShowErrs(errs); return; }
        Go(2);
    }
    protected void btnBack3_Click(object s, EventArgs e) { Go(1); }
    protected void btnNext3_Click(object s, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        var errs = new System.Collections.Generic.List<string>();
        if (!ValidateGis(errs)) { ShowErrs(errs); return; }
        BuildReview(); BindDocRows(); Go(3);
    }
    protected void btnE1_Click(object s, EventArgs e) { Go(0); }
    protected void btnE2_Click(object s, EventArgs e) { Go(1); }
    protected void btnE3_Click(object s, EventArgs e) { Go(2); }

    // ---------- uploads ----------
    void BindDocRows()
    {
        DataTable t = new DataTable();
        t.Columns.Add("Code"); t.Columns.Add("Label"); t.Columns.Add("Required", typeof(bool)); t.Columns.Add("StatusHtml");
        DataTable p = Pending();
        for (int i = 0; i < DocRows.GetLength(0); i++)
        {
            DataRow[] f = p.Select("Category='" + DocRows[i, 0] + "'");
            string st = f.Length == 0 ? "<span class='hint'>Not uploaded</span>"
                : "<span class='badge b-ok'>Uploaded</span> " + HttpUtility.HtmlEncode((string)f[0]["Original"]) + " <span class='hint'>SHA-256 " + DbHelper.Short(f[0]["Sha"]) + "</span>";
            t.Rows.Add(DocRows[i, 0], DocRows[i, 1], DocRows[i, 2] == "1", st);
        }
        rptDocs.DataSource = t; rptDocs.DataBind();
    }

    protected void rptDocs_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        if (e.CommandName != "Upload") return;
        string cat = Convert.ToString(e.CommandArgument);
        bool known = false; for (int i = 0; i < DocRows.GetLength(0); i++) if (DocRows[i, 0] == cat) known = true;
        if (!known) return;
        FileUpload fu = (FileUpload)e.Item.FindControl("fu");
        string err; UpFile up = DbHelper.Save(fu, DbHelper.DocExts, out err);
        if (err != null) { ShowErr(err); return; }
        if (up == null) { ShowErr("Choose a file first."); return; }
        DataTable p = Pending();
        foreach (DataRow old in p.Select("Category='" + cat + "'")) p.Rows.Remove(old);
        p.Rows.Add(cat, up.Original, up.Stored, up.ContentType, up.Size, up.Sha);
        litMsg.Text = "<div class=\"alert ok\">Uploaded: " + HttpUtility.HtmlEncode(up.Original) + "</div>";
        BuildReview();
        BindDocRows();
    }

    // ---------- review ----------
    static string Kv(string k, string v) { return "<tr><th>" + HttpUtility.HtmlEncode(k) + "</th><td>" + HttpUtility.HtmlEncode(v) + "</td></tr>"; }
    static string KvH(string k, string html) { return "<tr><th>" + HttpUtility.HtmlEncode(k) + "</th><td>" + html + "</td></tr>"; }

    void BuildReview()
    {
        decimal cost; Dec(txtCost.Text, out cost);
        litS1.Text = "<table class='kv'>" + Kv("Project title", txtTitle.Text.Trim()) + KvH("Project description", HttpUtility.HtmlEncode(txtDesc.Text).Replace("\n", "<br/>")) +
            Kv("Department", ddlDept.SelectedItem.Text) + Kv("Tender method", ddlTenderMethod.SelectedItem.Text) +
            Kv("Tender category", ddlTenderCategory.SelectedItem.Text) + Kv("Project work type", ddlWorkType.SelectedItem.Text) +
            Kv("Financial year", ddlFinancialYear.SelectedValue) + Kv("Estimated tender value (INR)", cost.ToString("N2", CultureInfo.InvariantCulture)) +
            KvH("Additional conditions", HttpUtility.HtmlEncode(txtConditions.Text).Replace("\n", "<br/>")) +
            KvH("Terms and conditions", HttpUtility.HtmlEncode(txtTerms.Text).Replace("\n", "<br/>")) +
            Kv("Pre-bid meeting required", rblPreBid.SelectedValue == "1" ? "Yes" : "No") + "</table>";
        litS2.Text = "<table class='kv'>" + Kv("Administration", chkAdministration.Checked ? "Approved" : "Pending") +
            Kv("Technical Sanction", chkTechnicalSanction.Checked ? "Approved" : "Pending") +
            Kv("General Body", chkGeneralBody.Checked ? "Approved" : "Pending") +
            Kv("DPDC", chkDpdc.Checked ? "Approved" : "Pending") +
            Kv("Budget information", txtBudgetInformation.Text.Trim()) + Kv("Budget head", txtBudget.Text.Trim()) +
            Kv("Technical sanction number", txtTsAa.Text.Trim()) + Kv("Sanctioning authority", txtTechnicalAuthority.Text.Trim()) +
            Kv("Sanction date", txtSanctionDate.Text.Trim()) + "</table>";
        StringBuilder gis = new StringBuilder("<table class='kv'>");
        gis.Append(Kv("Route points", rblPointCount.SelectedValue))
            .Append(Kv("Point 1 (Lat, Lng)", txtSLat.Text.Trim() + ", " + txtSLng.Text.Trim()))
            .Append(Kv("Point 2 (Lat, Lng)", txtELat.Text.Trim() + ", " + txtELng.Text.Trim()));
        if (rblPointCount.SelectedValue == "3") gis.Append(Kv("Point 3 (Lat, Lng)", txtThirdLat.Text.Trim() + ", " + txtThirdLng.Text.Trim()));
        gis.Append(Kv("Location / site address", txtLocationName.Text.Trim())).Append("</table>");
        litS3.Text = gis.ToString();
        StringBuilder d = new StringBuilder("<div class='public-table-wrap'><table class='public-tender-table'><thead><tr><th>S.No.</th><th>Document</th><th>File</th><th>Size</th><th>SHA-256</th></tr></thead><tbody>");
        int serial = 0;
        foreach (DataRow r in Pending().Rows)
        {
            serial++;
            d.Append("<tr><td>").Append(serial).Append("</td><td>").Append(HttpUtility.HtmlEncode((string)r["Category"])).Append("</td><td>").Append(HttpUtility.HtmlEncode((string)r["Original"])).Append("</td><td>")
                .Append(((long)r["Size"] / 1024)).Append(" KB</td><td>")
                .Append(DbHelper.Short(r["Sha"])).Append("</td></tr>");
        }
        litDocsReview.Text = d.Append("</tbody></table></div>").ToString();
    }

    // ---------- submit ----------
    protected void btnSubmit_Click(object s, EventArgs e)
    {
        if (!DbHelper.Guard("JE")) return;
        var errs = new System.Collections.Generic.List<string>();
        if (!Validate1(errs)) { Go(0); ShowErrs(errs); return; }
        if (!Validate2(errs)) { Go(1); ShowErrs(errs); return; }
        if (!ValidateGis(errs)) { Go(2); ShowErrs(errs); return; }
        if (!Validate3(errs)) { Go(3); ShowErrs(errs); BindDocRows(); return; }

        decimal cost; Dec(txtCost.Text, out cost);
        decimal a, b, c, d, thirdLat = 0m, thirdLng = 0m;
        Dec(txtSLat.Text, out a); Dec(txtSLng.Text, out b); Dec(txtELat.Text, out c); Dec(txtELng.Text, out d);
        object thirdLatValue = null, thirdLngValue = null;
        if (rblPointCount.SelectedValue == "3") { Dec(txtThirdLat.Text, out thirdLat); Dec(txtThirdLng.Text, out thirdLng); thirdLatValue = thirdLat; thirdLngValue = thirdLng; }
        string terms = txtTerms.Text.Trim(); string conditions = txtConditions.Text.Trim(); string desc = txtDesc.Text.Trim();
        DateTime sanctionDate; DateTime.TryParseExact(txtSanctionDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out sanctionDate);

        using (SqlConnection con = DbHelper.Open())
        using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                int next = Convert.ToInt32(DbHelper.Scalar(con, tx, "SELECT ISNULL(MAX(TenderId),0)+1 FROM Tenders WITH (UPDLOCK, HOLDLOCK)"));
                DateTime now = DateTime.Now; int y = now.Month >= 4 ? now.Year : now.Year - 1;
                string tenderNo = "SMC/TND/" + y + "-" + ((y + 1) % 100).ToString("D2") + "/" + next.ToString("D5");

                int tid = Convert.ToInt32(DbHelper.Scalar(con, tx,
                    "INSERT INTO Tenders (TenderNo,DepartmentId,WorkType,Title,Description,EstimatedCost,TsAaNumber,BudgetHead,IsPreBidRequired,AdditionalTerms," +
                    "TenderMethod,TenderCategory,FinancialYear,AdditionalConditions,TermsAndConditions,AdministrationApproved,TechnicalSanctionApproved,GeneralBodyApproved,DpdcApproved," +
                    "BudgetInformation,TechnicalAuthority,SanctionDate,GisPointCount,ThirdLat,ThirdLng,LocationName," +
                    "StartLat,StartLng,EndLat,EndLng,StatusCode,CreatedBy) " +
                    "VALUES (@no,@d,@w,@t,@ds,@c,@ts,@bh,@pb,@at,@method,@category,@fy,@conditions,@terms,@admin,@technical,@general,@dpdc," +
                    "@budgetInfo,@authority,@sanctionDate,@pointCount,@thirdLat,@thirdLng,@location,@sla,@slg,@ela,@elg,'PENDING_DATES_NIT',@u); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.P("@no", tenderNo), DbHelper.P("@d", int.Parse(ddlDept.SelectedValue)), DbHelper.P("@w", ddlWorkType.SelectedValue),
                    DbHelper.P("@t", txtTitle.Text.Trim()), DbHelper.P("@ds", desc.Length == 0 ? null : desc), DbHelper.PDec("@c", cost, 18, 2),
                    DbHelper.P("@ts", DbHelper.Trunc(txtTsAa.Text.Trim(), 100)), DbHelper.P("@bh", DbHelper.Trunc(txtBudget.Text.Trim(), 100)),
                    DbHelper.P("@pb", rblPreBid.SelectedValue == "1"), DbHelper.P("@at", conditions.Length == 0 ? null : conditions),
                    DbHelper.P("@method", ddlTenderMethod.SelectedValue), DbHelper.P("@category", ddlTenderCategory.SelectedValue),
                    DbHelper.P("@fy", ddlFinancialYear.SelectedValue), DbHelper.P("@conditions", conditions.Length == 0 ? null : conditions),
                    DbHelper.P("@terms", terms), DbHelper.P("@admin", chkAdministration.Checked),
                    DbHelper.P("@technical", chkTechnicalSanction.Checked), DbHelper.P("@general", chkGeneralBody.Checked), DbHelper.P("@dpdc", chkDpdc.Checked),
                    DbHelper.P("@budgetInfo", txtBudgetInformation.Text.Trim()), DbHelper.P("@authority", txtTechnicalAuthority.Text.Trim()),
                    DbHelper.P("@sanctionDate", sanctionDate), DbHelper.P("@pointCount", Convert.ToByte(rblPointCount.SelectedValue)),
                    DbHelper.PDec("@thirdLat", thirdLatValue, 9, 6), DbHelper.PDec("@thirdLng", thirdLngValue, 9, 6),
                    DbHelper.P("@location", txtLocationName.Text.Trim()),
                    DbHelper.PDec("@sla", a, 9, 6), DbHelper.PDec("@slg", b, 9, 6), DbHelper.PDec("@ela", c, 9, 6), DbHelper.PDec("@elg", d, 9, 6),
                    DbHelper.P("@u", DbHelper.UserId)));

                foreach (DataRow r in Pending().Rows)
                {
                    UpFile f = new UpFile(); f.Original = (string)r["Original"]; f.Stored = (string)r["Stored"]; f.ContentType = (string)r["ContentType"];
                    f.Size = (long)r["Size"]; f.Sha = (string)r["Sha"];
                    DbHelper.InsertDoc(con, tx, tid, (string)r["Category"], f);
                }
                DbHelper.LogAudit(con, tx, tid, null, "PENDING_DATES_NIT", "Tender Created & Submitted to Nividha Kaksh",
                    "Tender " + tenderNo + " created by JE with " + Pending().Rows.Count + " document(s).", null);
                tx.Commit();
                Session.Remove("PendingDocs");
                Session["Flash"] = "<div class=\"alert ok\">Tender " + HttpUtility.HtmlEncode(tenderNo) + " submitted to Nividha Kaksh.</div>";
                Response.Redirect("~/TenderAction.aspx?id=" + tid, false); Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                try { tx.Rollback(); } catch { }
                DbHelper.LogError(ex, Request.RawUrl, DbHelper.UserId);
                ShowErr("Could not submit the tender. The error has been logged; please try again.");
                btnSubmit.Enabled = true;
            }
        }
    }
}
