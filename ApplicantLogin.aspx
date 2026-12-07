<%@ Page Title="Bidder Sign In" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ApplicantLogin.aspx.cs" Inherits="ApplicantLoginPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<section class="account-shell account-shell-center">
    <div><span class="eyebrow">Bidder portal</span><h1>Sign in to your account</h1><p>Continue your tender applications and review submitted bids.</p></div>
    <div class="card account-card">
        <asp:Literal ID="litMessage" runat="server" />
        <label class="lbl">Mobile number or email</label><asp:TextBox ID="txtLogin" runat="server" CssClass="in" MaxLength="254" />
        <label class="lbl">Password</label><asp:TextBox ID="txtPassword" runat="server" CssClass="in" TextMode="Password" />
        <div class="account-action"><asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn account-submit" OnClick="btnLogin_Click" /></div>
        <p class="hint">New bidder? <asp:HyperLink ID="lnkRegister" runat="server" Text="Create an account" /></p>
    </div>
</section>
</asp:Content>
