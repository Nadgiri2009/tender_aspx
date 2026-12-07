<%@ Page Title="Bidder Registration" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ApplicantRegister.aspx.cs" Inherits="ApplicantRegisterPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<section class="account-shell account-shell-center">
    <div><span class="eyebrow">Supplier access</span><h1>Create a bidder account</h1><p>Register your organization to submit and track bids for open Solapur Municipal Corporation tenders.</p></div>
    <div class="card account-card">
        <asp:Literal ID="litMessage" runat="server" />
        <label class="lbl">Your full name</label><asp:TextBox ID="txtName" runat="server" CssClass="in" MaxLength="120" />
        <label class="lbl">Organization / firm name</label><asp:TextBox ID="txtOrganization" runat="server" CssClass="in" MaxLength="180" />
        <label class="lbl">Mobile number</label><asp:TextBox ID="txtMobile" runat="server" CssClass="in" MaxLength="10" />
        <label class="lbl">Email</label><asp:TextBox ID="txtEmail" runat="server" CssClass="in" MaxLength="254" TextMode="Email" />
        <label class="lbl">Password</label><asp:TextBox ID="txtPassword" runat="server" CssClass="in" TextMode="Password" />
        <label class="lbl">Confirm password</label><asp:TextBox ID="txtConfirm" runat="server" CssClass="in" TextMode="Password" />
        <div class="account-action"><asp:Button ID="btnRegister" runat="server" Text="Create bidder account" CssClass="btn account-submit" OnClick="btnRegister_Click" /></div>
        <p class="hint">Already registered? <asp:HyperLink ID="lnkLogin" runat="server" Text="Sign in" /></p>
    </div>
</section>
</asp:Content>
