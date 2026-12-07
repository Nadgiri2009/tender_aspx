<%@ Page Title="Awarded Archive" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AwardedArchive.aspx.cs" Inherits="AwardedArchivePage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2>Awarded Tenders Archive</h2>
<div class="card">
  <div class="filters">
    <asp:DropDownList ID="ddlDept" runat="server" CssClass="in" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
    <asp:TextBox ID="txtSearch" runat="server" CssClass="in" placeholder="Search Tender No / Title / Work Order No" />
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="Filter_Changed" />
  </div>
  <div class="table-scroll">
    <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" CssClass="grid" GridLines="None" AllowPaging="true" PageSize="25"
        OnPageIndexChanging="gv_PageIndexChanging" EmptyDataText="No awarded tenders found.">
      <Columns>
      <asp:TemplateField HeaderText="S.No."><ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate></asp:TemplateField>
      <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
      <asp:BoundField DataField="TenderNo" HeaderText="Tender No" />
      <asp:BoundField DataField="Title" HeaderText="Title" />
      <asp:BoundField DataField="WorkOrderNo" HeaderText="Work Order No" />
      <asp:BoundField DataField="L1BidderName" HeaderText="Contractor (L1)" />
      <asp:BoundField DataField="L1Amount" HeaderText="L1 Amount (&#8377;)" DataFormatString="{0:N2}" />
      <asp:BoundField DataField="AwardedAt" HeaderText="Awarded On" DataFormatString="{0:dd-MMM-yyyy}" />
      <asp:TemplateField HeaderText="Actions">
        <ItemTemplate>
          <a class="icon-action table-action" href="TenderAction.aspx?id=<%# Eval("TenderId") %>" aria-label="Inspect tender" title="Inspect">
            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M14 4h6v6M20 4 11 13"></path><path d="M18 13v6a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h6"></path></svg>
            <span class="sr-only">Inspect tender</span>
          </a>
          <asp:Literal runat="server" Visible='<%# DbHelper.Role == "JE" || DbHelper.Role == "AUDIT" %>'
             Text='<%# "<a class=\"icon-action table-action\" target=\"_blank\" rel=\"noopener\" aria-label=\"Open Work Order and Tender Agreement PDF\" title=\"Work Order and Tender Agreement PDF\" href=\"WorkOrderPdf.aspx?id=" + Eval("TenderId") + "\"><svg viewBox=\"0 0 24 24\" aria-hidden=\"true\"><path d=\"M6 3h8l4 4v14H6z\"></path><path d=\"M14 3v5h5M8 13h8M8 17h8\"></path></svg><span class=\"sr-only\">Work Order and Tender Agreement PDF</span></a>" %>' />
        </ItemTemplate>
      </asp:TemplateField>
      </Columns>
    </asp:GridView>
  </div>
</div>
</asp:Content>
