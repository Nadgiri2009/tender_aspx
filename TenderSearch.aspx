<%@ Page Title="Search Tenders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="TenderSearch.aspx.cs" Inherits="TenderSearchPage" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading">
        <span class="eyebrow">Tender directory</span>
        <h2>Search tenders</h2>
        <p class="hint">Search by tender number, title, department, or workflow status.</p>
    </div>
    <div class="card tender-search-page">
        <div class="tender-search-form">
            <asp:TextBox ID="txtQuery" runat="server" CssClass="in" MaxLength="100"
                placeholder="Enter at least 2 characters" />
            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" />
        </div>
        <asp:Literal ID="litSearchMessage" runat="server" />
        <asp:Literal ID="litResults" runat="server" />
    </div>
</asp:Content>
