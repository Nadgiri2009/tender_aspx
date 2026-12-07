<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="PublicHomePage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<section class="hero">
    <div class="hero-copy">
        <span class="eyebrow">Solapur Municipal Corporation</span>
        <h1>Transparent tender governance, from notice to award.</h1>
        <p>Track active procurement, published tenders, work values and awarded projects through one public information dashboard.</p>
        <div class="hero-actions">
            <a class="btn hero-primary" href="#public-dashboard">View Public Dashboard</a>
            <a class="btn sec" href="~/Login.aspx" runat="server">Portal Login</a>
        </div>
    </div>
</section>

<section id="public-dashboard" class="public-section">
    <div class="section-heading">
        <div>
            <span class="eyebrow">Live overview</span>
            <h2>Public Dashboard</h2>
        </div>
        <asp:Literal ID="litUpdated" runat="server" />
    </div>
    <asp:Literal ID="litPublicStats" runat="server" />
    <asp:Literal ID="litNotice" runat="server" />
    <asp:Literal ID="litTenderTable" runat="server" />
</section>

<section class="process-section">
    <span class="eyebrow">Procurement lifecycle</span>
    <h2>One accountable workflow</h2>
    <div class="process-grid">
        <div><b>01</b><h3>Publish</h3><p>Notice, tender documents and estimated cost are made available.</p></div>
        <div><b>02</b><h3>Verify</h3><p>Technical and Kaksh stages review compliance and documentation.</p></div>
        <div><b>03</b><h3>Approve</h3><p>Financial, Samity and audit approvals complete oversight.</p></div>
        <div><b>04</b><h3>Award</h3><p>Work orders and tender agreements move to the public archive.</p></div>
    </div>
</section>
</asp:Content>
