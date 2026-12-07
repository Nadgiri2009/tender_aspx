<%@ Page Title="My Bids" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="ApplicantDashboard.aspx.cs" Inherits="ApplicantDashboardPage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h1>My bidder dashboard</h1>
<p class="hint">Browse open tenders and track your submitted bids.</p>
<asp:Literal ID="litMessage" runat="server" />
<div class="card"><h2>Open tenders</h2><asp:Literal ID="litOpenTenders" runat="server" /></div>
<div class="card"><h2>My submissions</h2><asp:Literal ID="litMyBids" runat="server" /></div>
</asp:Content>
