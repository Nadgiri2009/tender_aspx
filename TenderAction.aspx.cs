using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TenderActionPage : Page
{
    int _id; DataRow _t; string _status;

    // ================= load =================
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!DbHelper.Guard()) return;
        if (!int.TryParse(Request.QueryString["id"], out _id) || !LoadTender()) { Response.Redirect("~/Dashboard.aspx", false); Context.ApplicationInstance.CompleteRequest(); return; }
        DbHelper.Exec("UPDATE TenderShortfalls SET Status='EXPIRED' WHERE TenderId=@id AND Status='OPEN' AND ExpiryDate<GETDATE()", DbHelper.P("@id", _id));
        SetPanels();
        BindInfo();
        if (!IsPostBack)
        {
            if (Session["Flash"] != null) { litMsg.Text = (string)Session["Flash"]; Session.Remove("Flash"); }
            Prefill();
        }
    }

    bool LoadTender()
    {
        DataTable dt = DbHelper.Query(
            "SELECT t.*, d.DeptName AS DepartmentName, u.FullName AS CreatorName FROM Tenders t JOIN Departments d ON d.DeptId=t.DepartmentId " +
            "LEFT JOIN Users u ON u.UserId=t.CreatedBy WHERE t.TenderId=@id AND (@Scope IS NULL OR t.DepartmentId=@Scope)",
            DbHelper.P("@id", _id), DbHelper.P("@Scope", DbHelper.ScopeDept));
        if (dt.Rows.Count == 0) return false;
        _t = dt.Rows[0]; _status = (string)_t["StatusCode"]; return true;
    }

    bool Ready(string role)
    {
        if (!DbHelper.Guard(role)) return false;
        return _t != null;
    }

    void ShowErr(string m)
    {
        if (m == "BOQ documents must be attached to the tender.")
        {
            pnlBoqUpload.Visible = true;
            litMsg.Text = "<div class=\"alert err\">" + HttpUtility.HtmlEncode(m) +
                " <a href=\"#boq-upload\">Go to the BOQ upload field</a>.</div>";
            ClientScript.RegisterStartupScript(GetType(), "focusBoqUpload",
                "window.location.hash='boq-upload';setTimeout(function(){var f=document.getElementById('" + fuBoq.ClientID + "');if(f)f.focus();},0);", true);
            return;
        }
        litMsg.Text = "<div class=\"alert err\">" + HttpUtility.HtmlEncode(m) + "</div>";
    }
    void Done(string m)
    {
        Session["Flash"] = "<div class=\"alert ok\">" + HttpUtility.HtmlEncode(m) + "</div>";
        Response.Redirect("~/TenderAction.aspx?id=" + _id, false); Context.ApplicationInstance.CompleteRequest();
    }
    static bool ParseDt(string s, out DateTime d)
    {
        return DateTime.TryParseExact((s ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
    }
    static bool Dec(string s, out decimal v) { return decimal.TryParse((s ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out v); }
    static string Fmt(object o) { return o == DBNull.Value || o == null ? "\u2014" : Convert.ToDateTime(o).ToString("dd-MMM-yyyy HH:mm"); }
    static string FmtDate(object o) { return o == DBNull.Value || o == null ? "\u2014" : Convert.ToDateTime(o).ToString("dd-MMM-yyyy"); }

    // ================= panels =================
    void SetPanels()
    {
        string role = DbHelper.Role; bool je = role == "JE", kk = role == "KAKSH";
        pnlDates.Visible = kk && _status == "PENDING_DATES_NIT";
        pnlPreBid.Visible = Convert.ToBoolean(_t["IsPreBidRequired"]);
        pnlJeVerify.Visible = je && _status == "JE_TECH_VERIFICATION";
        pnlScrutiny.Visible = kk && _status == "KAKSH_SCRUTINY";
        pnlShortfall.Visible = kk && _status == "SHORTFALL_ACTIVE";
        pnlSamity.Visible = role == "SAMITY" && _status == "SAMITY_FIN_APPROVAL";
        pnlJeFin.Visible = je && _status == "JE_FIN_ENTRY";
        pnlAudit.Visible = role == "AUDIT" && _status == "CHIEF_AUDIT_APPROVAL";
        pnlWo.Visible = je && _status == "READY_FOR_WO";
        pnlBoqUpload.Visible = pnlWo.Visible &&
            Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM TenderDocuments WHERE TenderId=@id AND DocCategory='BOQ'", DbHelper.P("@id", _id))) == 0;
        pnlExtension.Visible = kk && !_t.IsNull("PublishDate") &&
            (_status == "JE_TECH_VERIFICATION" || _status == "KAKSH_SCRUTINY" || _status == "SHORTFALL_ACTIVE" || _status == "SAMITY_FIN_APPROVAL");
        pnlAwarded.Visible = _status == "AWARDED" && (je || role == "AUDIT");
        bool any = pnlDates.Visible || pnlJeVerify.Visible || pnlScrutiny.Visible || pnlShortfall.Visible || pnlSamity.Visible || pnlJeFin.Visible || pnlAudit.Visible || pnlWo.Visible;
        litWaiting.Text = any || _status == "AWARDED" ? "" :
            "<div class=\"alert info\">No action is pending for your role. Current stage: <b>" + HttpUtility.HtmlEncode(DbHelper.StatusLabel(_status)) + "</b>.</div>";
    }

    void Prefill()
    {
        if (pnlJeFin.Visible)
        {
            DataTable f = DbHelper.Query("SELECT TOP 1 * FROM FinancialBidDetails WHERE TenderId=@id ORDER BY FinId DESC", DbHelper.P("@id", _id));
            if (f.Rows.Count > 0)
            {
                DataRow r = f.Rows[0];
                txtL1Name.Text = (string)r["L1BidderName"]; txtL1Amt.Text = Convert.ToDecimal(r["L1Amount"]).ToString("0.00", CultureInfo.InvariantCulture);
                if (!r.IsNull("L2BidderName")) txtL2Name.Text = (string)r["L2BidderName"];
                if (!r.IsNull("L2Amount")) txtL2Amt.Text = Convert.ToDecimal(r["L2Amount"]).ToString("0.00", CultureInfo.InvariantCulture);
                if (!r.IsNull("L3Amount")) txtL3Amt.Text = Convert.ToDecimal(r["L3Amount"]).ToString("0.00", CultureInfo.InvariantCulture);
                ShowVariance();
            }
        }
    }

    // ================= display =================
    static void R(StringBuilder sb, string k, string v) { sb.Append("<tr><th>").Append(HttpUtility.HtmlEncode(k)).Append("</th><td>").Append(HttpUtility.HtmlEncode(v)).Append("</td></tr>"); }
    static void RH(StringBuilder sb, string k, string html) { sb.Append("<tr><th>").Append(HttpUtility.HtmlEncode(k)).Append("</th><td>").Append(html).Append("</td></tr>"); }
    static string Map(object lat, object lng) { return HttpUtility.HtmlEncode(Convert.ToString(lat, CultureInfo.InvariantCulture) + ", " + Convert.ToString(lng, CultureInfo.InvariantCulture)); }

    void BindInfo()
    {
        decimal cost = Convert.ToDecimal(_t["EstimatedCost"]);
        litTitle.Text = HttpUtility.HtmlEncode((string)_t["TenderNo"]) + " &mdash; " + HttpUtility.HtmlEncode((string)_t["Title"]) +
            " <span class=\"badge " + DbHelper.BadgeClass(_status) + "\">" + HttpUtility.HtmlEncode(DbHelper.StatusLabel(_status)) + "</span>";

        StringBuilder m = new StringBuilder("<table class=\"kv\">");
        R(m, "Department", (string)_t["DepartmentName"]); R(m, "Work Type", (string)_t["WorkType"]);
        RH(m, "Description", HttpUtility.HtmlEncode(Convert.ToString(_t["Description"])).Replace("\n", "<br/>"));
        R(m, "Estimated Cost (INR)", cost.ToString("N2")); R(m, "TS / AA Number", (string)_t["TsAaNumber"]); R(m, "Budget Head", (string)_t["BudgetHead"]);
        R(m, "Pre-Bid Required", Convert.ToBoolean(_t["IsPreBidRequired"]) ? "Yes" : "No");
        RH(m, "Additional Conditions & Terms", HttpUtility.HtmlEncode(Convert.ToString(_t["AdditionalTerms"])).Replace("\n", "<br/>"));
        if (!_t.IsNull("StartLat"))
        {
            RH(m, "GIS From (Lat, Lng)", Map(_t["StartLat"], _t["StartLng"]) + " <a class=\"lnk\" target=\"_blank\" rel=\"noopener\" href=\"https://www.openstreetmap.org/?mlat=" +
                Convert.ToString(_t["StartLat"], CultureInfo.InvariantCulture) + "&amp;mlon=" + Convert.ToString(_t["StartLng"], CultureInfo.InvariantCulture) + "\">map</a>");
            RH(m, "GIS To (Lat, Lng)", Map(_t["EndLat"], _t["EndLng"]) + " <a class=\"lnk\" target=\"_blank\" rel=\"noopener\" href=\"https://www.openstreetmap.org/?mlat=" +
                Convert.ToString(_t["EndLat"], CultureInfo.InvariantCulture) + "&amp;mlon=" + Convert.ToString(_t["EndLng"], CultureInfo.InvariantCulture) + "\">map</a>");
        }
        R(m, "MahaTenders Ref No", _t.IsNull("MahaTendersRefNo") ? "\u2014" : (string)_t["MahaTendersRefNo"]);
        R(m, "Publish Date", FmtDate(_t["PublishDate"])); R(m, "Pre-Bid Date", FmtDate(_t["PreBidDate"])); R(m, "Bid Close Date", FmtDate(_t["BidCloseDate"]));
        R(m, "Technical Bid Open Date", FmtDate(_t["TechBidOpenDate"])); R(m, "Extension Date", FmtDate(_t["ExtensionDate"]));
        R(m, "Created By", Convert.ToString(_t["CreatorName"]) + " on " + Fmt(_t["CreatedAt"]));
        if (_status == "AWARDED")
        {
            R(m, "Work Order No", Convert.ToString(_t["WorkOrderNo"])); R(m, "Tender Agreement", Convert.ToString(_t["PbgDetails"])); R(m, "Awarded At", Fmt(_t["AwardedAt"]));
        }
        litMeta.Text = m.Append("</table>").ToString();

        // ---- vigilance alerts ----
        StringBuilder a = new StringBuilder();
        if (cost > 2500000m) a.Append("<div class=\"alert warn\"><b>Section 73 alert:</b> Estimated cost (INR " + cost.ToString("N2") + ") exceeds the INR 25 Lakh threshold. Compliance review required.</div>");
        DataTable fin = DbHelper.Query("SELECT TOP 1 * FROM FinancialBidDetails WHERE TenderId=@id ORDER BY FinId DESC", DbHelper.P("@id", _id));
        if (fin.Rows.Count > 0 && Convert.ToBoolean(fin.Rows[0]["AsdRequired"]))
            a.Append("<div class=\"alert err\"><b>Abnormally Low Bid:</b> L1 is " + Convert.ToDecimal(fin.Rows[0]["VariancePercent"]).ToString("N2") + "% against the estimate (below -10%). Additional Security Deposit (ASD) is required.</div>");
        DataTable split = DbHelper.Query(
            "SELECT TOP 5 TenderNo, Title, CreatedAt FROM Tenders WHERE DepartmentId=@d AND BudgetHead=@b AND TenderId<>@id AND ABS(DATEDIFF(DAY, CreatedAt, @ct))<=60 ORDER BY CreatedAt DESC",
            DbHelper.P("@d", _t["DepartmentId"]), DbHelper.P("@b", _t["BudgetHead"]), DbHelper.P("@id", _id), DbHelper.P("@ct", _t["CreatedAt"]));
        if (split.Rows.Count > 0)
        {
            a.Append("<div class=\"alert warn\"><b>Work-Splitting alert:</b> other tender(s) in the same Department and Budget Head were created within 60 days: ");
            foreach (DataRow r in split.Rows) a.Append(HttpUtility.HtmlEncode((string)r["TenderNo"]) + " (" + HttpUtility.HtmlEncode((string)r["Title"]) + "); ");
            a.Append("</div>");
        }
        litAlerts.Text = a.ToString();

        // ---- shortfall / financial summaries ----
        StringBuilder x = new StringBuilder();
        DataTable sf = DbHelper.Query("SELECT TOP 1 * FROM TenderShortfalls WHERE TenderId=@id ORDER BY ShortfallId DESC", DbHelper.P("@id", _id));
        if (sf.Rows.Count > 0)
        {
            DataRow s = sf.Rows[0]; StringBuilder sb = new StringBuilder("<table class=\"kv\">");
            R(sb, "Status", (string)s["Status"]); RH(sb, "Missing Documents", HttpUtility.HtmlEncode((string)s["MissingDocsList"]).Replace("\n", "<br/>"));
            R(sb, "Duration (days)", s["DurationDays"].ToString()); R(sb, "Expiry", Fmt(s["ExpiryDate"]));
            R(sb, "Reminder Sent", Convert.ToInt32(s["ReminderSentCount"]) >= 1 ? "Yes, " + Fmt(s["ReminderSentAt"]) : "No");
            R(sb, "Remarks", Convert.ToString(s["Remarks"]));
            litShortfall.Text = sb.Append("</table>").ToString();
            btnReminder.Enabled = (string)s["Status"] == "OPEN" && Convert.ToInt32(s["ReminderSentCount"]) < 1;
            x.Append("<div class=\"card\"><h3>Latest Shortfall</h3>" + sb.ToString() + "</div>");
            if (pnlShortfall.Visible) x.Clear();   // already shown inside the action panel
        }
        else litShortfall.Text = "";
        if (fin.Rows.Count > 0)
        {
            DataRow f = fin.Rows[0]; StringBuilder sb = new StringBuilder("<table class=\"kv\">");
            R(sb, "L1 Bidder", (string)f["L1BidderName"]); R(sb, "L1 Amount (INR)", Convert.ToDecimal(f["L1Amount"]).ToString("N2"));
            R(sb, "L2 Bidder / Amount", Convert.ToString(f["L2BidderName"]) + (f.IsNull("L2Amount") ? "" : " / " + Convert.ToDecimal(f["L2Amount"]).ToString("N2")));
            R(sb, "L3 Amount", f.IsNull("L3Amount") ? "\u2014" : Convert.ToDecimal(f["L3Amount"]).ToString("N2"));
            R(sb, "Variance vs Estimate", Convert.ToDecimal(f["VariancePercent"]).ToString("N2") + "%"); R(sb, "ASD Required", Convert.ToBoolean(f["AsdRequired"]) ? "Yes" : "No");
            R(sb, "Remarks", Convert.ToString(f["Remarks"])); R(sb, "Entered At", Fmt(f["EnteredAt"]));
            x.Append("<div class=\"card\"><h3>Financial Bid Opening Details</h3>" + sb.Append("</table>").ToString() + "</div>");
        }
        litExtra.Text = x.ToString();

        DataTable docs = DbHelper.Query(
            "SELECT d.DocId, d.DocCategory, d.OriginalFileName, d.FileSizeBytes, d.UploadedAt, d.Sha256Hash, u.FullName AS UploaderName " +
            "FROM TenderDocuments d LEFT JOIN Users u ON u.UserId=d.UploadedBy WHERE d.TenderId=@id ORDER BY d.DocId", DbHelper.P("@id", _id));
        rptDocs.DataSource = docs; rptDocs.DataBind();
        litNoDocs.Text = docs.Rows.Count == 0 ? "<div class=\"hint\">No documents uploaded.</div>" : "";
        rptAudit.DataSource = DbHelper.Query(
            "SELECT a.LoggedAt, a.ActionTitle, a.FromStatus, a.ToStatus, a.Remarks, a.IpAddress, a.DocumentHash, a.ActorRole, ISNULL(u.FullName,'User #'+CAST(a.ActorUserId AS VARCHAR(10))) AS ActorName " +
            "FROM AuditTrailLogs a LEFT JOIN Users u ON u.UserId=a.ActorUserId WHERE a.TenderId=@id ORDER BY a.LogId", DbHelper.P("@id", _id));
        rptAudit.DataBind();
    }

    // ================= generic transactional transition =================
    /// <summary>Role-checked, stage-checked (optimistic) status change + audit row in ONE SqlTransaction.</summary>
    bool Transition(string from, string role, string to, string title, string remarks, string docHash, Action<SqlConnection, SqlTransaction> extra)
    {
        if (DbHelper.Role != role) { Response.Redirect("~/AccessDenied.aspx", false); Context.ApplicationInstance.CompleteRequest(); return false; }
        using (SqlConnection con = DbHelper.Open())
        using (SqlTransaction tx = con.BeginTransaction())
        {
            try
            {
                if (extra != null) extra(con, tx);
                int n = DbHelper.Exec(con, tx, "UPDATE Tenders SET StatusCode=@to, UpdatedAt=GETDATE() WHERE TenderId=@id AND StatusCode=@from",
                    DbHelper.P("@to", to), DbHelper.P("@id", _id), DbHelper.P("@from", from));
                if (n != 1) throw new InvalidOperationException("This tender is no longer at the expected stage. Please reload.");
                DbHelper.LogAudit(con, tx, _id, from, to, title, remarks, docHash);
                tx.Commit();
                return true;
            }
            catch (InvalidOperationException ioe) { try { tx.Rollback(); } catch { } ShowErr(ioe.Message); return false; }
            catch (Exception ex)
            {
                try { tx.Rollback(); } catch { }
                DbHelper.LogError(ex, Request.RawUrl, DbHelper.UserId);
                ShowErr("The action could not be completed. The error has been logged."); return false;
            }
        }
    }

    bool Stage(string expected)
    {
        if (_status == expected) return true;
        ShowErr("This action is not available at the current stage."); return false;
    }

    // Reads an optional upload; returns false (after showing the error) if rejected.
    bool Up(FileUpload fu, string[] exts, out UpFile f)
    {
        string err; f = DbHelper.Save(fu, exts, out err);
        if (err != null) { ShowErr(err); return false; }
        return true;
    }
    static string H(UpFile f) { return f == null ? null : f.Sha; }

    // ================= KAKSH: dates & NIT =================
    protected void btnPublish_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH") || !Stage("PENDING_DATES_NIT")) return;
        DateTime pub, close, open, pre = DateTime.MinValue;
        if (!ParseDt(txtPublish.Text, out pub) || !ParseDt(txtClose.Text, out close) || !ParseDt(txtOpen.Text, out open)) { ShowErr("Publish, Bid Close and Technical Bid Open dates are required."); return; }
        bool preReq = Convert.ToBoolean(_t["IsPreBidRequired"]);
        if (preReq && !ParseDt(txtPreBid.Text, out pre)) { ShowErr("Pre-Bid Meeting Date is required for this tender."); return; }
        if (!(pub < close)) { ShowErr("Bid Close Date must be after the Publish Date."); return; }
        if (open < close) { ShowErr("Technical Bid Open Date must not be before the Bid Close Date."); return; }
        if (preReq && (pre < pub || pre > close)) { ShowErr("Pre-Bid Date must fall between the Publish Date and the Bid Close Date."); return; }
        string maha = txtMaha.Text.Trim(); if (maha.Length > 100) { ShowErr("MahaTenders reference is too long."); return; }
        UpFile up; if (!Up(fuNit, DbHelper.DocExts, out up)) return;
        string rem = txtDatesRemarks.Text.Trim();
        if (Transition("PENDING_DATES_NIT", "KAKSH", "JE_TECH_VERIFICATION", "NIT Published with Important Dates",
            "Publish " + pub.ToString("dd-MMM-yyyy") + ", Close " + close.ToString("dd-MMM-yyyy") + ", Tech Open " + open.ToString("dd-MMM-yyyy") + (rem.Length > 0 ? ". " + rem : ""),
            H(up), (c, tx) =>
            {
                DbHelper.Exec(c, tx, "UPDATE Tenders SET MahaTendersRefNo=@m, PublishDate=@p, PreBidDate=@pb, BidCloseDate=@c, TechBidOpenDate=@o WHERE TenderId=@id",
                    DbHelper.P("@m", maha.Length == 0 ? null : maha), DbHelper.P("@p", pub), DbHelper.P("@pb", preReq ? (object)pre : null),
                    DbHelper.P("@c", close), DbHelper.P("@o", open), DbHelper.P("@id", _id));
                if (up != null) DbHelper.InsertDoc(c, tx, _id, "NIT", up);
            })) Done("NIT published and forwarded to JE for technical verification.");
    }

    // ================= JE: tech verification =================
    protected void btnVerify_Click(object s, EventArgs e)
    {
        if (!Ready("JE") || !Stage("JE_TECH_VERIFICATION")) return;
        StringBuilder chk = new StringBuilder();
        foreach (ListItem li in cblChecklist.Items) { if (!li.Selected) { ShowErr("Every checklist item must be confirmed."); return; } chk.Append(li.Text).Append("; "); }
        string rem = txtVerifyRemarks.Text.Trim(); if (rem.Length == 0) { ShowErr("Remarks are required."); return; }
        UpFile up; if (!Up(fuScrutiny, DbHelper.DocExts, out up)) return;
        if (Transition("JE_TECH_VERIFICATION", "JE", "KAKSH_SCRUTINY", "Primary Technical Documents Verified by JE", rem + " | Checklist confirmed: " + chk, H(up),
            (c, tx) => { if (up != null) DbHelper.InsertDoc(c, tx, _id, "TECH_SCRUTINY", up); }))
            Done("Verification submitted to Nividha Kaksh.");
    }

    // ================= KAKSH: scrutiny / shortfall =================
    protected void btnApproveScrutiny_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH") || !Stage("KAKSH_SCRUTINY")) return;
        string rem = txtScrutRemarks.Text.Trim(); if (rem.Length == 0) { ShowErr("Remarks are required to approve."); return; }
        if (Transition("KAKSH_SCRUTINY", "KAKSH", "SAMITY_FIN_APPROVAL", "Technical Scrutiny Approved", rem, null, null)) Done("Forwarded to Samity for financial bid opening approval.");
    }

    protected void btnShortfall_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH") || !Stage("KAKSH_SCRUTINY")) return;
        string missing = txtMissing.Text.Trim(); int days;
        if (missing.Length == 0) { ShowErr("The missing documents list is required."); return; }
        if (!int.TryParse(txtDays.Text.Trim(), out days) || days < 3 || days > 365) { ShowErr("Shortfall duration must be between 3 and 365 days."); return; }
        if (Transition("KAKSH_SCRUTINY", "KAKSH", "SHORTFALL_ACTIVE", "Shortfall Generated", "Duration " + days + " day(s). Missing: " + missing, null,
            (c, tx) => DbHelper.Exec(c, tx,
                "INSERT INTO TenderShortfalls (TenderId,MissingDocsList,DurationDays,ExpiryDate,CreatedBy) VALUES (@id,@m,@d,DATEADD(DAY,@d,GETDATE()),@u)",
                DbHelper.P("@id", _id), DbHelper.P("@m", missing), DbHelper.P("@d", days), DbHelper.P("@u", DbHelper.UserId))))
            Done("Shortfall generated.");
    }

    const string LatestSf = "(SELECT MAX(ShortfallId) FROM TenderShortfalls WHERE TenderId=@id)";

    protected void btnReminder_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH") || !Stage("SHORTFALL_ACTIVE")) return;
        if (Transition("SHORTFALL_ACTIVE", "KAKSH", "SHORTFALL_ACTIVE", "Shortfall Reminder Sent", "One-time reminder recorded.", null,
            (c, tx) =>
            {
                int n = DbHelper.Exec(c, tx, "UPDATE TenderShortfalls SET ReminderSentCount=1, ReminderSentAt=GETDATE() WHERE ShortfallId=" + LatestSf +
                    " AND Status='OPEN' AND ReminderSentCount=0", DbHelper.P("@id", _id));
                if (n != 1) throw new InvalidOperationException("Reminder already sent, or the shortfall is no longer open.");
            })) Done("Shortfall reminder recorded. No further reminder is possible for this shortfall.");
    }

    protected void btnResolve_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH") || !Stage("SHORTFALL_ACTIVE")) return;
        string rem = txtResolve.Text.Trim(); if (rem.Length == 0) { ShowErr("Resolution remarks are required."); return; }
        UpFile up; if (!Up(fuShortResp, DbHelper.DocExts, out up)) return;
        if (Transition("SHORTFALL_ACTIVE", "KAKSH", "SAMITY_FIN_APPROVAL", "Shortfall Resolved & Forwarded", rem, H(up),
            (c, tx) =>
            {
                int n = DbHelper.Exec(c, tx, "UPDATE TenderShortfalls SET Status='RESOLVED', Remarks=@r WHERE ShortfallId=" + LatestSf + " AND Status IN ('OPEN','EXPIRED')",
                    DbHelper.P("@id", _id), DbHelper.P("@r", rem));
                if (n != 1) throw new InvalidOperationException("No open shortfall found to resolve.");
                if (up != null) DbHelper.InsertDoc(c, tx, _id, "SHORTFALL_RESP", up);
            })) Done("Shortfall resolved and forwarded to Samity.");
    }

    // ================= SAMITY =================
    protected void btnSamityApprove_Click(object s, EventArgs e)
    {
        if (!Ready("SAMITY") || !Stage("SAMITY_FIN_APPROVAL")) return;
        string rem = txtSamityRemarks.Text.Trim();
        if (Transition("SAMITY_FIN_APPROVAL", "SAMITY", "JE_FIN_ENTRY", "Financial Bid Opening Approved (Envelope 2 unlocked)", rem.Length == 0 ? null : rem, null, null))
            Done("Financial bid opening approved. JE can now enter financial bid details.");
    }
    protected void btnSamityReturn_Click(object s, EventArgs e)
    {
        if (!Ready("SAMITY") || !Stage("SAMITY_FIN_APPROVAL")) return;
        string rem = txtSamityRemarks.Text.Trim(); if (rem.Length == 0) { ShowErr("Return remarks are mandatory."); return; }
        if (Transition("SAMITY_FIN_APPROVAL", "SAMITY", "KAKSH_SCRUTINY", "Returned for Clarification", rem, null, null)) Done("Returned to Nividha Kaksh for clarification.");
    }

    // ================= JE: financial entry =================
    void ShowVariance()
    {
        decimal l1; litVariance.Text = "";
        if (!Dec(txtL1Amt.Text, out l1) || l1 <= 0) return;
        decimal est = Convert.ToDecimal(_t["EstimatedCost"]);
        decimal v = Math.Round((l1 - est) / est * 100m, 2);
        litVariance.Text = "<div class=\"alert " + (v < -10m ? "err" : "info") + "\">Variance vs estimate: <b>" + v.ToString("N2") + "%</b>" +
            (v < -10m ? " &mdash; Abnormally Low Bid: <b>ASD Required</b>" : "") + "</div>";
    }
    protected void txtL1Amt_Changed(object s, EventArgs e) { ShowVariance(); }

    protected void btnFin_Click(object s, EventArgs e)
    {
        if (!Ready("JE") || !Stage("JE_FIN_ENTRY")) return;
        string l1n = txtL1Name.Text.Trim(), l2n = txtL2Name.Text.Trim(); decimal l1, l2 = 0, l3 = 0;
        if (l1n.Length == 0) { ShowErr("L1 bidder name is required."); return; }
        if (!Dec(txtL1Amt.Text, out l1) || l1 <= 0) { ShowErr("A valid L1 amount is required."); return; }
        bool has2 = txtL2Amt.Text.Trim().Length > 0, has3 = txtL3Amt.Text.Trim().Length > 0;
        if (has2 && (!Dec(txtL2Amt.Text, out l2) || l2 <= 0)) { ShowErr("L2 amount is invalid."); return; }
        if (has3 && (!Dec(txtL3Amt.Text, out l3) || l3 <= 0)) { ShowErr("L3 amount is invalid."); return; }
        if (has2 && l2n.Length == 0) { ShowErr("L2 bidder name is required when L2 amount is given."); return; }
        if (has2 && l2 < l1) { ShowErr("L2 amount cannot be lower than L1."); return; }
        if (has3 && has2 && l3 < l2) { ShowErr("L3 amount cannot be lower than L2."); return; }
        decimal est = Convert.ToDecimal(_t["EstimatedCost"]);
        decimal variance = Math.Round((l1 - est) / est * 100m, 2);
        if (Math.Abs(variance) >= 10000m) { ShowErr("L1 amount is implausible compared to the estimate. Please re-check."); return; }
        bool asd = variance < -10m;

        UpFile up; if (!Up(fuComp, DbHelper.PdfOnly, out up)) return;
        object prior = DbHelper.Scalar("SELECT TOP 1 ComparativeDocId FROM FinancialBidDetails WHERE TenderId=@id ORDER BY FinId DESC", DbHelper.P("@id", _id));
        if (up == null && (prior == null || prior == DBNull.Value)) { ShowErr("The MahaTenders Comparative Chart (PDF) is mandatory."); return; }
        string rem = txtFinRemarks.Text.Trim();
        if (Transition("JE_FIN_ENTRY", "JE", "CHIEF_AUDIT_APPROVAL", "Financial Bid Opening Details Entered",
            "L1 " + l1n + " @ " + l1.ToString("N2") + "; variance " + variance.ToString("N2") + "%; ASD " + (asd ? "required" : "not required") + (rem.Length > 0 ? ". " + rem : ""), H(up),
            (c, tx) =>
            {
                int docId = up != null ? DbHelper.InsertDoc(c, tx, _id, "COMPARATIVE_CHART", up) : Convert.ToInt32(prior);
                DbHelper.Exec(c, tx,
                    "INSERT INTO FinancialBidDetails (TenderId,L1BidderName,L1Amount,L2BidderName,L2Amount,L3Amount,VariancePercent,AsdRequired,ComparativeDocId,Remarks,EnteredBy) " +
                    "VALUES (@id,@n1,@a1,@n2,@a2,@a3,@v,@asd,@doc,@r,@u)",
                    DbHelper.P("@id", _id), DbHelper.P("@n1", l1n), DbHelper.PDec("@a1", l1, 18, 2), DbHelper.P("@n2", l2n.Length == 0 ? null : l2n),
                    DbHelper.PDec("@a2", has2 ? (object)l2 : null, 18, 2), DbHelper.PDec("@a3", has3 ? (object)l3 : null, 18, 2),
                    DbHelper.PDec("@v", variance, 6, 2), DbHelper.P("@asd", asd), DbHelper.P("@doc", docId), DbHelper.P("@r", rem.Length == 0 ? null : rem), DbHelper.P("@u", DbHelper.UserId));
            })) Done("Financial bid details submitted to Chief Audit.");
    }

    // ================= AUDIT =================
    protected void btnAuditOk_Click(object s, EventArgs e) { AuditAct(true); }
    protected void btnAuditObj_Click(object s, EventArgs e) { AuditAct(false); }
    void AuditAct(bool approve)
    {
        if (!Ready("AUDIT") || !Stage("CHIEF_AUDIT_APPROVAL")) return;
        string rem = txtAuditRemarks.Text.Trim(); if (rem.Length == 0) { ShowErr(approve ? "Audit concurrence remarks are required." : "Objection remarks are mandatory."); return; }
        UpFile up; if (!Up(fuAudit, DbHelper.DocExts, out up)) return;
        if (Transition("CHIEF_AUDIT_APPROVAL", "AUDIT", approve ? "READY_FOR_WO" : "JE_FIN_ENTRY",
            approve ? "Pre-Audit Granted & Final Approval" : "Audit Objection Raised", rem, H(up),
            (c, tx) => { if (up != null) DbHelper.InsertDoc(c, tx, _id, "AUDIT_NOTE", up); }))
            Done(approve ? "Pre-audit granted. Tender is ready for Work Order." : "Objection raised. Returned to JE for correction.");
    }

    // ================= JE: work order / award =================
    protected void btnAward_Click(object s, EventArgs e)
    {
        if (!Ready("JE") || !Stage("READY_FOR_WO")) return;
        if (!chkWo.Checked || !chkAgr.Checked) { ShowErr("Work Order and Tender Agreement must both be confirmed."); return; }
        string agreementDetails = txtPbg.Text.Trim(), wo = txtWoNo.Text.Trim();
        if (agreementDetails.Length == 0 || agreementDetails.Length > 200) { ShowErr("Tender Agreement details are required (max 200 characters)."); return; }
        if (wo.Length == 0 || wo.Length > 60) { ShowErr("Work Order number is required (max 60 characters)."); return; }
        if (Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM TenderDocuments WHERE TenderId=@id AND DocCategory='BOQ'", DbHelper.P("@id", _id))) == 0) { ShowErr("BOQ documents must be attached to the tender."); return; }
        UpFile w, a; if (!Up(fuWo, DbHelper.DocExts, out w)) return; if (!Up(fuAgr, DbHelper.DocExts, out a)) return;
        if (Transition("READY_FOR_WO", "JE", "AWARDED", "Work Order & Agreement Completed - Tender Awarded", "Work Order No" + wo + ". Tender Agreement: " + agreementDetails, H(w) ?? H(a),
            (c, tx) =>
            {
                DbHelper.Exec(c, tx, "UPDATE Tenders SET PbgDetails=@p, WorkOrderDone=1, TenderAgreementDone=1, WorkOrderNo=@w, AwardedAt=GETDATE() WHERE TenderId=@id",
                    DbHelper.P("@p", agreementDetails), DbHelper.P("@w", wo), DbHelper.P("@id", _id));
                if (w != null) DbHelper.InsertDoc(c, tx, _id, "WORK_ORDER", w);
                if (a != null) DbHelper.InsertDoc(c, tx, _id, "AGREEMENT", a);
            })) Done("Tender awarded. You can now generate the Work Order & Tender Agreement (PDF).");
    }

    protected void btnUploadBoq_Click(object s, EventArgs e)
    {
        if (!Ready("JE") || !Stage("READY_FOR_WO")) return;
        if (Convert.ToInt32(DbHelper.Scalar("SELECT COUNT(*) FROM TenderDocuments WHERE TenderId=@id AND DocCategory='BOQ'", DbHelper.P("@id", _id))) > 0)
        {
            ShowErr("A BOQ document is already attached. Reload this tender to see its documents.");
            return;
        }
        UpFile up;
        if (!Up(fuBoq, DbHelper.DocExts, out up)) return;
        if (up == null) { ShowErr("Select the BOQ file to upload."); return; }
        if (Transition("READY_FOR_WO", "JE", "READY_FOR_WO", "BOQ Document Attached", "Required BOQ document uploaded.", H(up),
            (c, tx) => DbHelper.InsertDoc(c, tx, _id, "BOQ", up)))
            Done("BOQ document attached to this tender.");
    }

    // ================= KAKSH: extension / corrigendum =================
    protected void btnExtend_Click(object s, EventArgs e)
    {
        if (!Ready("KAKSH")) return;
        if (!pnlExtension.Visible) { ShowErr("Extension is not available at the current stage."); return; }
        DateTime ext; if (!ParseDt(txtExt.Text, out ext)) { ShowErr("A valid extension date is required."); return; }
        DateTime baseDt = !_t.IsNull("ExtensionDate") ? (DateTime)_t["ExtensionDate"] : (DateTime)_t["BidCloseDate"];
        if (ext.Date <= baseDt.Date) { ShowErr("The extension date must be later than the current deadline (" + baseDt.ToString("dd-MMM-yyyy") + ")."); return; }
        string rem = txtExtRemarks.Text.Trim(); if (rem.Length == 0) { ShowErr("Reason / remarks are required."); return; }
        UpFile up; if (!Up(fuCorr, DbHelper.DocExts, out up)) return;
        if (Transition(_status, "KAKSH", _status, "Bid Date Extension / Corrigendum", "New date " + ext.ToString("dd-MMM-yyyy") + ". " + rem, H(up),
            (c, tx) =>
            {
                DbHelper.Exec(c, tx, "UPDATE Tenders SET ExtensionDate=@e WHERE TenderId=@id", DbHelper.P("@e", ext), DbHelper.P("@id", _id));
                if (up != null) DbHelper.InsertDoc(c, tx, _id, "CORRIGENDUM", up);
            })) Done("Extension recorded.");
    }
}
