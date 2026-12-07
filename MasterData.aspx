<%@ Page Title="Master Data" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="MasterData.aspx.cs" Inherits="MasterDataPage" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading">
        <span class="eyebrow">Administration</span>
        <h2><asp:Literal ID="litTitle" runat="server" /></h2>
        <p class="hint"><asp:Literal ID="litDescription" runat="server" /></p>
    </div>
    <div class="card">
        <asp:Literal ID="litNotice" runat="server" />
        <div class="audit-table-wrap">
            <asp:GridView ID="gvMasterData" runat="server" CssClass="audit-table master-table" AutoGenerateColumns="true"
                GridLines="None" EmptyDataText="" />
        </div>
        <asp:Literal ID="litEmpty" runat="server" />
    </div>
</asp:Content>
