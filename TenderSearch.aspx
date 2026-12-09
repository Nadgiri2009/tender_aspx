<%@ Page Title="All Tenders" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="TenderSearch.aspx.cs" Inherits="TenderSearchPage" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading">
        <span class="eyebrow">Tender directory</span>
        <h2>All Tenders</h2>
        <p class="hint">Browse the complete tender register. Visibility does not change your workflow permissions.</p>
    </div>
    <div class="card tender-search-page">
        <div class="tender-filter-grid">
            <div class="tender-filter-field tender-filter-query">
                <asp:Label ID="lblQuery" runat="server" AssociatedControlID="txtQuery" Text="Search tenders" />
            <asp:TextBox ID="txtQuery" runat="server" CssClass="in" MaxLength="100"
                    placeholder="Tender number or name" />
            </div>
            <div class="tender-filter-field">
                <asp:Label ID="lblDepartment" runat="server" AssociatedControlID="ddlDepartment" Text="Department" />
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="in" />
            </div>
            <div class="tender-filter-field">
                <asp:Label ID="lblStatus" runat="server" AssociatedControlID="ddlStatus" Text="Status" />
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="in" />
            </div>
            <div class="tender-filter-field">
                <asp:Label ID="lblCategory" runat="server" AssociatedControlID="ddlCategory" Text="Tender category" />
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="in" />
            </div>
            <div class="tender-filter-field">
                <asp:Label ID="lblMethod" runat="server" AssociatedControlID="ddlMethod" Text="Tender method" />
                <asp:DropDownList ID="ddlMethod" runat="server" CssClass="in" />
            </div>
            <div class="tender-filter-actions">
                <asp:Button ID="btnSearch" runat="server" Text="Apply filters" CssClass="btn" OnClick="btnSearch_Click" />
                <a class="tender-filter-clear" href="TenderSearch.aspx">Clear</a>
            </div>
        </div>
        <asp:Literal ID="litSearchMessage" runat="server" />
        <div class="tender-grid-summary">
            <asp:Literal ID="litResultCount" runat="server" />
        </div>
        <div class="tender-grid-wrap">
            <asp:GridView ID="gvTenders" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                AllowSorting="true" PageSize="10" CssClass="tender-grid" GridLines="None"
                EmptyDataText="No tenders match the current filters."
                OnPageIndexChanging="gvTenders_PageIndexChanging" OnSorting="gvTenders_Sorting">
                <Columns>
                    <asp:TemplateField HeaderText="S.No.">
                        <ItemTemplate><%# gvTenders.PageIndex * gvTenders.PageSize + Container.DataItemIndex + 1 %></ItemTemplate>
                        <ItemStyle CssClass="tender-grid-serial" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="TenderNo" HeaderText="Tender no." SortExpression="TenderNo" />
                    <asp:BoundField DataField="Title" HeaderText="Tender name" SortExpression="Title" />
                    <asp:BoundField DataField="DepartmentName" HeaderText="Department" SortExpression="DepartmentName" />
                    <asp:BoundField DataField="CategoryName" HeaderText="Category" SortExpression="CategoryName" />
                    <asp:BoundField DataField="MethodName" HeaderText="Method" SortExpression="MethodName" />
                    <asp:TemplateField HeaderText="Tender amount" SortExpression="EstimatedCost">
                        <ItemTemplate><%#: FormatAmount(Eval("EstimatedCost")) %></ItemTemplate>
                        <ItemStyle CssClass="tender-grid-amount" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Published" SortExpression="PublishDate">
                        <ItemTemplate><%#: FormatDate(Eval("PublishDate")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Submission deadline" SortExpression="BidCloseDate">
                        <ItemTemplate><%#: FormatDate(Eval("BidCloseDate")) %></ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="StatusCode">
                        <ItemTemplate>
                            <span class="badge <%# StatusBadgeClass(Eval("StatusCode")) %>"><%#: StatusText(Eval("StatusCode")) %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <a class="icon-action" href='<%# TenderDetailsUrl(Eval("TenderId")) %>'
                                aria-label="View tender details" title="View tender details">
                                <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z" /><circle cx="12" cy="12" r="3" /></svg>
                            </a>
                        </ItemTemplate>
                        <ItemStyle CssClass="tender-grid-actions" />
                    </asp:TemplateField>
                </Columns>
                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" LastPageText="Last" PageButtonCount="5" />
                <PagerStyle CssClass="tender-grid-pager" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>
