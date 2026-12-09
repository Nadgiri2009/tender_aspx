<%@ Page Title="Tender" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="TenderAction.aspx.cs" Inherits="TenderActionPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2><asp:Literal ID="litTitle" runat="server" /></h2>
<asp:Literal ID="litMsg" runat="server" />
<asp:Literal ID="litAlerts" runat="server" />
<div class="card"><h3>Tender Details</h3><asp:Literal ID="litMeta" runat="server" /></div>
<asp:Literal ID="litExtra" runat="server" />

<%-- ===== Role-gated action panels ===== --%>
<asp:Literal ID="litWaiting" runat="server" />

<asp:Panel ID="pnlDates" runat="server" Visible="false" CssClass="card action">
  <h3>Enter Important Dates &amp; Publish NIT (Nividha Kaksh)</h3>
  <label class="lbl">MahaTenders Reference No</label><asp:TextBox ID="txtMaha" runat="server" MaxLength="100" CssClass="in" />
  <label class="lbl">Publish Date <span class="req">*</span></label><asp:TextBox ID="txtPublish" runat="server" TextMode="Date" CssClass="in" />
  <asp:Panel ID="pnlPreBid" runat="server"><label class="lbl">Pre-Bid Meeting Date <span class="req">*</span></label><asp:TextBox ID="txtPreBid" runat="server" TextMode="Date" CssClass="in" /></asp:Panel>
  <label class="lbl">Bid Close Date <span class="req">*</span></label><asp:TextBox ID="txtClose" runat="server" TextMode="Date" CssClass="in" />
  <label class="lbl">Technical Bid Open Date <span class="req">*</span></label><asp:TextBox ID="txtOpen" runat="server" TextMode="Date" CssClass="in" />
  <label class="lbl">NIT Document (optional)</label><asp:FileUpload ID="fuNit" runat="server" />
  <label class="lbl">Remarks</label><asp:TextBox ID="txtDatesRemarks" runat="server" TextMode="MultiLine" Rows="2" />
  <div><asp:Button ID="btnPublish" runat="server" Text="Publish NIT &amp; Forward to JE" CssClass="btn ok" OnClick="btnPublish_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlJeVerify" runat="server" Visible="false" CssClass="card action">
  <h3>Primary Technical Documents Verification (JE)</h3>
  <asp:CheckBoxList ID="cblChecklist" runat="server">
    <asp:ListItem Text="BOQ verified against estimate" />
    <asp:ListItem Text="TS / AA approval verified" />
    <asp:ListItem Text="NIT and important dates verified" />
    <asp:ListItem Text="Eligibility / technical documents verified" />
  </asp:CheckBoxList>
  <label class="lbl">Remarks <span class="req">*</span></label><asp:TextBox ID="txtVerifyRemarks" runat="server" TextMode="MultiLine" Rows="3" />
  <label class="lbl">Scrutiny Sheet (optional)</label><asp:FileUpload ID="fuScrutiny" runat="server" />
  <div><asp:Button ID="btnVerify" runat="server" Text="Submit Verification to Kaksh" CssClass="btn ok" OnClick="btnVerify_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlScrutiny" runat="server" Visible="false" CssClass="card action">
  <h3>Technical Scrutiny (Nividha Kaksh)</h3>
  <label class="lbl">Approval Remarks (required to approve)</label><asp:TextBox ID="txtScrutRemarks" runat="server" TextMode="MultiLine" Rows="2" />
  <div><asp:Button ID="btnApproveScrutiny" runat="server" Text="Approve &amp; Forward to Samity" CssClass="btn ok" OnClick="btnApproveScrutiny_Click" /></div>
  <hr />
  <h3>Or Generate Shortfall</h3>
  <label class="lbl">Missing Documents List <span class="req">*</span></label><asp:TextBox ID="txtMissing" runat="server" TextMode="MultiLine" Rows="3" />
  <label class="lbl">Duration (days, minimum 3) <span class="req">*</span></label><asp:TextBox ID="txtDays" runat="server" CssClass="in" Text="3" />
  <div><asp:Button ID="btnShortfall" runat="server" Text="Generate Shortfall" CssClass="btn danger" OnClick="btnShortfall_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlShortfall" runat="server" Visible="false" CssClass="card action">
  <h3>Active Shortfall (Nividha Kaksh)</h3>
  <asp:Literal ID="litShortfall" runat="server" />
  <div><asp:Button ID="btnReminder" runat="server" Text="Send Shortfall Reminder (one-time)" CssClass="btn sec" OnClick="btnReminder_Click" /></div>
  <hr />
  <label class="lbl">Resolution Remarks <span class="req">*</span></label><asp:TextBox ID="txtResolve" runat="server" TextMode="MultiLine" Rows="2" />
  <label class="lbl">Bidder Response Document (optional)</label><asp:FileUpload ID="fuShortResp" runat="server" />
  <div><asp:Button ID="btnResolve" runat="server" Text="Resolve Shortfall &amp; Forward to Samity" CssClass="btn ok" OnClick="btnResolve_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlSamity" runat="server" Visible="false" CssClass="card action">
  <h3>Financial Bid Opening Approval (Samity)</h3>
  <label class="lbl">Remarks (mandatory for return)</label><asp:TextBox ID="txtSamityRemarks" runat="server" TextMode="MultiLine" Rows="3" />
  <div><asp:Button ID="btnSamityApprove" runat="server" Text="Approve Financial Bid Opening" CssClass="btn ok" OnClick="btnSamityApprove_Click" />
       <asp:Button ID="btnSamityReturn" runat="server" Text="Return for Clarification" CssClass="btn danger" OnClick="btnSamityReturn_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlJeFin" runat="server" Visible="false" CssClass="card action">
  <h3>Financial Bid Opening Details (JE)</h3>
  <label class="lbl">L1 Bidder Name <span class="req">*</span></label><asp:TextBox ID="txtL1Name" runat="server" MaxLength="200" CssClass="in" />
  <label class="lbl">L1 Amount (&#8377;) <span class="req">*</span></label><asp:TextBox ID="txtL1Amt" runat="server" CssClass="in" AutoPostBack="true" OnTextChanged="txtL1Amt_Changed" />
  <asp:Literal ID="litVariance" runat="server" />
  <label class="lbl">L2 Bidder Name</label><asp:TextBox ID="txtL2Name" runat="server" MaxLength="200" CssClass="in" />
  <label class="lbl">L2 Amount (&#8377;)</label><asp:TextBox ID="txtL2Amt" runat="server" CssClass="in" />
  <label class="lbl">L3 Amount (&#8377;)</label><asp:TextBox ID="txtL3Amt" runat="server" CssClass="in" />
  <label class="lbl">MahaTenders Comparative Chart (PDF) <span class="req">*</span></label><asp:FileUpload ID="fuComp" runat="server" />
  <div class="hint">If you are re-entering after an audit objection and do not choose a file, the previously uploaded chart is reused.</div>
  <label class="lbl">Remarks</label><asp:TextBox ID="txtFinRemarks" runat="server" TextMode="MultiLine" Rows="2" />
  <div><asp:Button ID="btnFin" runat="server" Text="Submit to Chief Audit" CssClass="btn ok" OnClick="btnFin_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlAudit" runat="server" Visible="false" CssClass="card action">
  <h3>Pre-Audit &amp; Final Approval (Chief Audit)</h3>
  <label class="lbl">Remarks <span class="req">*</span></label><asp:TextBox ID="txtAuditRemarks" runat="server" TextMode="MultiLine" Rows="3" />
  <label class="lbl">Audit Note (optional)</label><asp:FileUpload ID="fuAudit" runat="server" />
  <div><asp:Button ID="btnAuditOk" runat="server" Text="Grant Pre-Audit &amp; Final Approval" CssClass="btn ok" OnClick="btnAuditOk_Click" />
       <asp:Button ID="btnAuditObj" runat="server" Text="Raise Audit Objection" CssClass="btn danger" OnClick="btnAuditObj_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlBoqUpload" runat="server" Visible="false" CssClass="card action boq-upload">
  <div id="boq-upload"></div>
  <h3>Attach the Required BOQ</h3>
  <p class="hint">A BOQ document is required before this tender can be awarded. Attach it here to this tender; no new tender will be created.</p>
  <label class="lbl">BOQ Document <span class="req">*</span></label><asp:FileUpload ID="fuBoq" runat="server" accept=".pdf,.doc,.docx,.xls,.xlsx,.csv,.jpg,.jpeg,.png" />
  <div><asp:Button ID="btnUploadBoq" runat="server" Text="Upload BOQ to This Tender" CssClass="btn ok" OnClick="btnUploadBoq_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlWo" runat="server" Visible="false" CssClass="card action">
  <h3>Work Order &amp; Agreement Completion (JE)</h3>
  <a class="btn sec" target="_blank" rel="noopener" href="WorkOrderPdf.aspx?id=<%: Request.QueryString["id"] %>&amp;sample=1" style="display:inline-block;text-decoration:none">Preview Sample Work Order &amp; Agreement</a>
  <p class="hint">Demonstration preview only; it is not an issued work order or a valid agreement.</p>
  <label class="lbl">Tender Agreement <span class="req">*</span></label><asp:TextBox ID="txtPbg" runat="server" MaxLength="200" CssClass="in" />
  <asp:CheckBox ID="chkWo" runat="server" Text="Tender Agreement" /><br />
  <label class="lbl">Work Order No<span class="req">*</span></label><asp:TextBox ID="txtWoNo" runat="server" MaxLength="60" CssClass="in" />
  <asp:CheckBox ID="chkAgr" runat="server" Text=" Work Order No" /><br />
  <label class="lbl">Work Order Document (optional)</label><asp:FileUpload ID="fuWo" runat="server" />
  <label class="lbl">Agreement Document (optional)</label><asp:FileUpload ID="fuAgr" runat="server" />
  <div><asp:Button ID="btnAward" runat="server" Text="Mark WO &amp; Agreement Done &amp; Award" CssClass="btn ok" OnClick="btnAward_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlExtension" runat="server" Visible="false" CssClass="card action">
  <h3>Date Extension / Corrigendum (Nividha Kaksh)</h3>
  <label class="lbl">New Extension Date <span class="req">*</span></label><asp:TextBox ID="txtExt" runat="server" TextMode="Date" CssClass="in" />
  <label class="lbl">Reason / Remarks <span class="req">*</span></label><asp:TextBox ID="txtExtRemarks" runat="server" TextMode="MultiLine" Rows="2" />
  <label class="lbl">Corrigendum Document (optional)</label><asp:FileUpload ID="fuCorr" runat="server" />
  <div><asp:Button ID="btnExtend" runat="server" Text="Record Extension" CssClass="btn sec" OnClick="btnExtend_Click" /></div>
</asp:Panel>

<asp:Panel ID="pnlAwarded" runat="server" Visible="false" CssClass="card">
  <a class="btn" target="_blank" href="WorkOrderPdf.aspx?id=<%: Request.QueryString["id"] %>" style="display:inline-block;text-decoration:none">Work Order &amp; Tender Agreement (PDF)</a>
</asp:Panel>

<div class="card"><h3>Documents</h3>
<asp:Repeater ID="rptDocs" runat="server">
  <HeaderTemplate><div class="table-scroll responsive-table"><table class="grid"><tr><th>S.No.</th><th>Category</th><th>File</th><th>Size</th><th>Uploaded By</th><th>Uploaded At</th><th>SHA-256</th><th></th></tr></HeaderTemplate>
  <ItemTemplate><tr><td data-label="S.No."><%# Container.ItemIndex + 1 %></td><td data-label="Category"><%#: Eval("DocCategory") %></td><td data-label="File"><%#: Eval("OriginalFileName") %></td><td data-label="Size"><%# Convert.ToInt64(Eval("FileSizeBytes")) / 1024 %> KB</td>
    <td data-label="Uploaded By"><%#: Eval("UploaderName") %></td><td data-label="Uploaded At"><%# Convert.ToDateTime(Eval("UploadedAt")).ToString("dd-MMM-yyyy HH:mm") %></td><td data-label="SHA-256"><%#: DbHelper.Short(Eval("Sha256Hash")) %></td>
    <td data-label="Actions"><a class="lnk" href="DownloadDoc.ashx?docId=<%# Eval("DocId") %>">Download</a></td></tr></ItemTemplate>
  <FooterTemplate></table></div></FooterTemplate>
</asp:Repeater>
<asp:Literal ID="litNoDocs" runat="server" /></div>

<div class="card"><h3>Immutable Audit Trail</h3>
<asp:Repeater ID="rptAudit" runat="server">
  <HeaderTemplate><div class="table-scroll responsive-table"><table class="grid"><tr><th>S.No.</th><th>When</th><th>Action</th><th>Stage</th><th>By</th><th>Remarks</th><th>IP</th><th>Doc Hash</th></tr></HeaderTemplate>
  <ItemTemplate><tr><td data-label="S.No."><%# Container.ItemIndex + 1 %></td><td data-label="When"><%# Convert.ToDateTime(Eval("LoggedAt")).ToString("dd-MMM-yyyy HH:mm") %></td><td data-label="Action"><%#: Eval("ActionTitle") %></td>
    <td data-label="Stage"><%#: Eval("FromStatus") == DBNull.Value ? "—" : DbHelper.StatusLabel((string)Eval("FromStatus")) %> &rarr; <%#: DbHelper.StatusLabel((string)Eval("ToStatus")) %></td>
    <td data-label="By"><%#: Eval("ActorName") %> (<%#: Eval("ActorRole") %>)</td><td data-label="Remarks"><%#: Eval("Remarks") %></td><td data-label="IP"><%#: Eval("IpAddress") %></td><td data-label="Doc Hash"><%#: DbHelper.Short(Eval("DocumentHash")) %></td></tr></ItemTemplate>
  <FooterTemplate></table></div></FooterTemplate>
</asp:Repeater></div>
<p><a class="lnk" href="Dashboard.aspx">&laquo; Back to Dashboard</a></p>
</asp:Content>
