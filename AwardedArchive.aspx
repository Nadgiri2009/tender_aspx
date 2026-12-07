<%@ Page Title="Awarded Archive" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AwardedArchive.aspx.cs" Inherits="AwardedArchivePage" %>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2>Awarded Tenders Archive</h2>
<div class="card">
  <div class="filters">
    <asp:DropDownList ID="ddlDept" runat="server" CssClass="in" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
    <asp:TextBox ID="txtSearch" runat="server" CssClass="in" placeholder="Search Tender No / Title / Work Order No" />
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="Filter_Changed" />
  </div>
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
          <a class="lnk" href="TenderAction.aspx?id=<%# Eval("TenderId") %>">Inspect</a>
          <asp:Literal runat="server" Visible='<%# DbHelper.Role == "JE" || DbHelper.Role == "AUDIT" %>'
             Text='<%# " | <a class=\"lnk\" target=\"_blank\" href=\"WorkOrderPdf.aspx?id=" + Eval("TenderId") + "\">Work Order &amp; Tender Agreement (PDF)</a>" %>' />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>
</div>
</asp:Content>
