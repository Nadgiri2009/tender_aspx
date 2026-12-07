<%@ Page Title="Login" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="LoginPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<section class="login-shell">
    <div class="login-intro">
        <span class="eyebrow">Secure Portal Access</span>
        <h1>Welcome to the Tender Management Portal</h1>
        <p>Sign in with a registered mobile number and one-time password to access role-based tender workflows.</p>
        <div class="login-roles">
            <span>JE</span><span>Kaksh</span><span>Samity</span><span>Audit</span>
        </div>
    </div>
    <div class="center card login-card">
        <h2>Portal Login</h2>
        <asp:Literal ID="litMsg" runat="server" />
        <asp:Panel ID="pnlMobile" runat="server" DefaultButton="btnSend">
            <label class="lbl">Registered Mobile Number</label>
            <asp:TextBox ID="txtMobile" runat="server" MaxLength="10" CssClass="in" TextMode="Phone" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMobile" ErrorMessage="Mobile number is required." CssClass="err" Display="Dynamic" ValidationGroup="send" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMobile" ValidationExpression="^[6-9]\d{9}$" ErrorMessage="Enter a valid 10-digit mobile number." CssClass="err" Display="Dynamic" ValidationGroup="send" />
            <asp:Button ID="btnSend" runat="server" Text="Send OTP" CssClass="btn login-submit" ValidationGroup="send" OnClick="btnSend_Click" />
        </asp:Panel>
        <asp:Panel ID="pnlOtp" runat="server" Visible="false" DefaultButton="btnVerify">
            <p class="hint">OTP sent to <b><asp:Literal ID="litMobile" runat="server" /></b>. Valid for a few minutes; 3 attempts allowed.</p>
            <label class="lbl">6-digit OTP</label>
            <asp:TextBox ID="txtOtp" runat="server" MaxLength="6" CssClass="in" autocomplete="off" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtOtp" ErrorMessage="OTP is required." CssClass="err" Display="Dynamic" ValidationGroup="verify" />
            <asp:RegularExpressionValidator runat="server" ControlToValidate="txtOtp" ValidationExpression="^\d{6}$" ErrorMessage="OTP must be 6 digits." CssClass="err" Display="Dynamic" ValidationGroup="verify" />
            <asp:Button ID="btnVerify" runat="server" Text="Verify &amp; Login" CssClass="btn login-submit" ValidationGroup="verify" OnClick="btnVerify_Click" />
            <asp:Button ID="btnBack" runat="server" Text="Change Number" CssClass="btn sec" CausesValidation="false" OnClick="btnBack_Click" />
        </asp:Panel>
        <asp:Literal ID="litDemoCredentials" runat="server" />
    </div>
</section>
</asp:Content>
