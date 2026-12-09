<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="DashboardPage" %>
<asp:Content ID="h" ContentPlaceHolderID="HeadContent" runat="server"><meta http-equiv="refresh" content="120" /></asp:Content>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2>Dashboard</h2>
<asp:Literal ID="litKpi" runat="server" />
<div class="card" id="queue">
  <asp:HiddenField ID="hfDashboardFilter" runat="server" />
  <asp:Literal ID="litQueueFilter" runat="server" />
  <div class="filters">
    <asp:DropDownList ID="ddlDept" runat="server" CssClass="in" AutoPostBack="true" />
    <asp:TextBox ID="txtSearch" runat="server" CssClass="in" placeholder="Search Tender No / Title" />
    <asp:CheckBox ID="chkMine" runat="server" Text=" My Pending Actions Only" AutoPostBack="true" OnCheckedChanged="chkMine_CheckedChanged" />
    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="btn" />
  </div>
  <h3>Active Queue &mdash; Department-wise</h3>
  <asp:Literal ID="litEmpty" runat="server" />
  <asp:Repeater ID="rptDept" runat="server" OnItemDataBound="rptDept_ItemDataBound">
    <ItemTemplate>
      <div class="dept"><%#: Eval("DepartmentName") %></div>
      <asp:Repeater ID="rptTenders" runat="server">
        <HeaderTemplate><div class="table-scroll responsive-table"><table class="grid"><tr><th>S.No.</th><th>Tender No</th><th>Title</th><th>Stage</th><th>Est. Cost (&#8377;)</th><th>Pre-Bid</th><th>NIT Date</th><th>Compliance</th><th></th></tr></HeaderTemplate>
        <ItemTemplate>
          <tr>
            <td data-label="S.No."><%# Container.ItemIndex + 1 %></td>
            <td data-label="Tender No"><%#: Eval("TenderNo") %></td>
            <td data-label="Title"><%#: Eval("Title") %></td>
            <td data-label="Stage"><span class="badge <%# DbHelper.BadgeClass((string)Eval("StatusCode")) %>"><%#: DbHelper.StatusLabel((string)Eval("StatusCode")) %></span></td>
            <td data-label="Est. Cost (&#8377;)" style="text-align:right"><%# string.Format("{0:N2}", Eval("EstimatedCost")) %></td>
            <td data-label="Pre-Bid"><%# Convert.ToBoolean(Eval("IsPreBidRequired")) ? "Yes" : "No" %></td>
            <td data-label="NIT Date"><%# Eval("PublishDate") == DBNull.Value ? "&mdash;" : Convert.ToDateTime(Eval("PublishDate")).ToString("dd-MMM-yyyy") %></td>
            <td data-label="Compliance"><%# Convert.ToInt32(Eval("Sec73")) == 1 ? "<span class='flag'>Sec 73 &gt; &#8377;25L</span>" : "" %><%# Convert.ToInt32(Eval("Asd")) == 1 ? "<span class='flag'>ASD Required</span>" : "" %></td>
            <td class="tender-actions" data-label="Actions">
              <a class="icon-action table-action" href="TenderAction.aspx?id=<%# Eval("TenderId") %>"
                 aria-label='<%# DbHelper.IsMyAction((string)Eval("StatusCode")) ? "Take action on tender" : "Inspect tender" %>'
                 title='<%# DbHelper.IsMyAction((string)Eval("StatusCode")) ? "Take action" : "Inspect" %>'>
                <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M14 4h6v6M20 4 11 13"></path><path d="M18 13v6a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h6"></path></svg>
                <span class="sr-only"><%# DbHelper.IsMyAction((string)Eval("StatusCode")) ? "Take Action" : "Inspect" %></span>
              </a>
            </td>
          </tr>
        </ItemTemplate>
        <FooterTemplate></table></div></FooterTemplate>
      </asp:Repeater>
    </ItemTemplate>
  </asp:Repeater>
</div>
</asp:Content>
