using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SubmitBidPage : Page
{
    int _tenderId;
    DataRow _tender;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ApplicantId"] == null)
        {
            int loginTenderId;
            string next = int.TryParse(Request.QueryString["tenderId"], out loginTenderId) && loginTenderId > 0
                ? "~/ApplicantLogin.aspx?tenderId=" + loginTenderId
                : "~/ApplicantLogin.aspx";
            Response.Redirect(next, false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        if (!int.TryParse(Request.QueryString["tenderId"], out _tenderId) || _tenderId < 1)
        {
            Response.Redirect("~/Default.aspx#public-dashboard", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }

        DataTable data = DbHelper.Query(
            "SELECT t.TenderId,t.TenderNo,t.Title,t.EstimatedCost,t.BidCloseDate,t.StatusCode " +
            "FROM dbo.Tenders t WHERE t.TenderId=@id",
            DbHelper.P("@id", _tenderId));
        if (data.Rows.Count == 0)
        {
            litTender.Text = "<div class='alert info'>Tender not found.</div>";
            btnSubmit.Enabled = false;
            return;
        }
        _tender = data.Rows[0];
        DateTime deadline = _tender["BidCloseDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(_tender["BidCloseDate"]);
        if (deadline.Date < DateTime.Today || Convert.ToString(_tender["StatusCode"]) == "AWARDED")
        {
            litTender.Text = "<div class='alert warn'>This tender is no longer accepting bids.</div>";
            btnSubmit.Enabled = false;
            return;
        }

        object existing = DbHelper.Scalar(
            "SELECT COUNT(*) FROM dbo.TenderBids WHERE TenderId=@t AND ApplicantId=@a",
            DbHelper.P("@t", _tenderId), DbHelper.P("@a", Session["ApplicantId"]));
        if (Convert.ToInt32(existing) > 0)
        {
            litTender.Text = "<div class='alert info'>Your bid for this tender has already been submitted. View its status in <a href='ApplicantDashboard.aspx'>My Bids</a>.</div>";
            btnSubmit.Enabled = false;
            return;
        }

        litTender.Text = "<div class='card tender-summary'><span class='eyebrow'>" +
            HttpUtility.HtmlEncode(Convert.ToString(_tender["TenderNo"])) + "</span><h2>" +
            HttpUtility.HtmlEncode(Convert.ToString(_tender["Title"])) + "</h2><p>Estimated value: <strong>&#8377;" +
            Convert.ToDecimal(_tender["EstimatedCost"]).ToString("N2", CultureInfo.InvariantCulture) +
            "</strong> &middot; Submission deadline: <strong>" + deadline.ToString("dd MMM yyyy") + "</strong></p></div>";
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (Session["ApplicantId"] == null || _tender == null) return;
        decimal amount;
        if (!decimal.TryParse(txtBidAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) || amount <= 0 ||
            string.IsNullOrWhiteSpace(txtTechnical.Text) || !chkConfirm.Checked)
        {
            Message("Enter a valid bid amount and technical proposal, and confirm the declaration.", false);
            return;
        }
        string validationError = ValidatePdf(fuTechnical, "technical proposal");
        if (validationError == null) validationError = ValidatePdf(fuFinancial, "financial proposal");
        if (validationError != null)
        {
            Message(validationError, false);
            return;
        }

        string error;
        UpFile technical = DbHelper.Save(fuTechnical, DbHelper.PdfOnly, out error);
        if (error != null || technical == null) { Message(error ?? "Choose a technical proposal PDF.", false); return; }
        UpFile financial = DbHelper.Save(fuFinancial, DbHelper.PdfOnly, out error);
        if (error != null || financial == null) { Message(error ?? "Choose a financial proposal PDF.", false); return; }

        using (SqlConnection connection = DbHelper.Open())
        using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
        {
            try
            {
                object deadline = DbHelper.Scalar(connection, transaction,
                    "SELECT CASE WHEN PublishDate<=GETDATE() AND CAST(BidCloseDate AS date)>=CAST(GETDATE() AS date) AND StatusCode<>'AWARDED' THEN 1 ELSE 0 END " +
                    "FROM dbo.Tenders WITH (UPDLOCK,HOLDLOCK) WHERE TenderId=@t",
                    DbHelper.P("@t", _tenderId));
                if (deadline == null || Convert.ToInt32(deadline) != 1)
                    throw new InvalidOperationException("The tender deadline has passed.");

                long bidId = Convert.ToInt64(DbHelper.Scalar(connection, transaction,
                    "INSERT dbo.TenderBids(TenderId,ApplicantId,BidAmount,TechnicalProposal) " +
                    "VALUES(@t,@a,@amount,@proposal); SELECT CAST(SCOPE_IDENTITY() AS BIGINT);",
                    DbHelper.P("@t", _tenderId), DbHelper.P("@a", Session["ApplicantId"]),
                    DbHelper.PDec("@amount", amount, 18, 2), DbHelper.P("@proposal", txtTechnical.Text.Trim())));
                InsertBidDocument(connection, transaction, bidId, "TECHNICAL", technical);
                InsertBidDocument(connection, transaction, bidId, "FINANCIAL", financial);
                transaction.Commit();
                Session["BidFlash"] = "Your bid has been submitted. Reference: SMC-BID-" + bidId.ToString("D6");
                Response.Redirect("~/ApplicantDashboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                try { transaction.Rollback(); } catch (SqlException) { }
                DbHelper.LogError(ex, Request.RawUrl, Convert.ToInt32(Session["ApplicantId"]));
                Message("The bid could not be submitted. Check that you have not already applied, then try again.", false);
            }
            catch (InvalidOperationException ex)
            {
                try { transaction.Rollback(); } catch (SqlException) { }
                Message(ex.Message, false);
                btnSubmit.Enabled = false;
            }
        }
    }

    static string ValidatePdf(FileUpload upload, string label)
    {
        if (upload == null || !upload.HasFile) return "Choose the " + label + " PDF.";
        if (!string.Equals(Path.GetExtension(upload.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            return "The " + label + " must be a PDF.";
        if (upload.PostedFile.ContentLength <= 0 || upload.PostedFile.ContentLength > DbHelper.MaxUploadBytes)
            return "The " + label + " must be between 1 byte and 10 MB.";
        return null;
    }

    static void InsertBidDocument(SqlConnection connection, SqlTransaction transaction, long bidId, string type, UpFile file)
    {
        DbHelper.Exec(connection, transaction,
            "INSERT dbo.TenderBidDocuments(BidId,DocumentType,OriginalFileName,StoredFileName,ContentType,FileSizeBytes,Sha256Hash) " +
            "VALUES(@bid,@type,@original,@stored,@content,@size,@hash)",
            DbHelper.P("@bid", bidId), DbHelper.P("@type", type), DbHelper.P("@original", file.Original),
            DbHelper.P("@stored", file.Stored), DbHelper.P("@content", file.ContentType),
            DbHelper.P("@size", file.Size), DbHelper.P("@hash", file.Sha));
    }

    void Message(string text, bool ok)
    {
        litMessage.Text = "<div class='alert " + (ok ? "ok" : "err") + "'>" + HttpUtility.HtmlEncode(text) + "</div>";
    }
}
