<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="DashboardPage" %>
<asp:Content ID="h" ContentPlaceHolderID="HeadContent" runat="server"><meta http-equiv="refresh" content="120" /></asp:Content>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2>Dashboard</h2>
<asp:Literal ID="litKpi" runat="server" />
<div class="card">
  <div class="filters">
    <asp:DropDownList ID="ddlDept" runat="server" CssClass="in" AutoPostBack="true" />
    <asp:TextBox ID="txtSearch" runat="server" CssClass="in" placeholder="Search Tender No / Title" />
    <asp:CheckBox ID="chkMine" runat="server" Text=" My Pending Actions Only" AutoPostBack="true" />
    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn" />
  </div>
  <h3>Active Queue &mdash; Department-wise</h3>
  <asp:Literal ID="litEmpty" runat="server" />
  <asp:Repeater ID="rptDept" runat="server" OnItemDataBound="rptDept_ItemDataBound">
    <ItemTemplate>
      <div class="dept"><%#: Eval("DepartmentName") %></div>
      <asp:Repeater ID="rptTenders" runat="server">
        <HeaderTemplate><table class="grid"><tr><th>S.No.</th><th>Tender No</th><th>Title</th><th>Stage</th><th>Est. Cost (&#8377;)</th><th>Pre-Bid</th><th>NIT Date</th><th>Compliance</th><th></th></tr></HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td><%# Container.ItemIndex + 1 %></td>
            <td><%#: Eval("TenderNo") %></td>
            <td><%#: Eval("Title") %></td>
            <td><span class="badge <%# DbHelper.BadgeClass((string)Eval("StatusCode")) %>"><%#: DbHelper.StatusLabel((string)Eval("StatusCode")) %></span></td>
            <td style="text-align:right"><%# string.Format("{0:N2}", Eval("EstimatedCost")) %></td>
            <td><%# Convert.ToBoolean(Eval("IsPreBidRequired")) ? "Yes" : "No" %></td>
            <td><%# Eval("PublishDate") == DBNull.Value ? "&mdash;" : Convert.ToDateTime(Eval("PublishDate")).ToString("dd-MMM-yyyy") %></td>
            <td><%# Convert.ToInt32(Eval("Sec73")) == 1 ? "<span class='flag'>Sec 73 &gt; &#8377;25L</span>" : "" %><%# Convert.ToInt32(Eval("Asd")) == 1 ? "<span class='flag'>ASD Required</span>" : "" %></td>
            <td><a class="lnk" href="TenderAction.aspx?id=<%# Eval("TenderId") %>"><%# DbHelper.IsMyAction((string)Eval("StatusCode")) ? "Take Action" : "Inspect" %></a></td>
          </tr>
        </ItemTemplate>
        <FooterTemplate></table></FooterTemplate>
      </asp:Repeater>
    </ItemTemplate>
  </asp:Repeater>
</div>
</asp:Content>
