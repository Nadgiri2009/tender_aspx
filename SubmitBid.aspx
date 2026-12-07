<%@ Page Title="Submit Bid" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="SubmitBid.aspx.cs" Inherits="SubmitBidPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h1>Submit a bid</h1>
<asp:Literal ID="litTender" runat="server" />
<div class="card account-card bid-form">
    <asp:Literal ID="litMessage" runat="server" />
    <label class="lbl">Technical proposal <span class="req">*</span></label>
    <asp:TextBox ID="txtTechnical" runat="server" CssClass="in" TextMode="MultiLine" Rows="6" MaxLength="12000" />
    <p class="hint">Describe your proposed approach, capability and delivery plan. Do not include pricing in this section.</p>
    <label class="lbl">Financial bid amount (INR) <span class="req">*</span></label>
    <asp:TextBox ID="txtBidAmount" runat="server" CssClass="in" MaxLength="20" />
    <label class="lbl">Technical proposal document (PDF) <span class="req">*</span></label>
    <asp:FileUpload ID="fuTechnical" runat="server" />
    <label class="lbl">Financial proposal document (PDF) <span class="req">*</span></label>
    <asp:FileUpload ID="fuFinancial" runat="server" />
    <p class="hint">PDF only, maximum 10 MB per document. A bidder may submit one bid per tender. Submitted bids cannot be edited.</p>
    <asp:CheckBox ID="chkConfirm" runat="server" Text=" I confirm this bid is accurate and submitted before the tender deadline." />
    <div><asp:Button ID="btnSubmit" runat="server" Text="Submit final bid" CssClass="btn ok" OnClick="btnSubmit_Click" /></div>
</div>
</asp:Content>
