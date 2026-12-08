<%@ Page Title="Audit Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AuditReport.aspx.cs" Inherits="AuditReportPage" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading">
        <span class="eyebrow">Administration</span>
        <h2>Audit Report</h2>
        <p class="hint">Review tender actions recorded in the append-only audit trail.</p>
    </div>
    <div class="card noprint">
        <div class="audit-actions">
            <div class="form-field">
                <label class="lbl" for="<%= txtFrom.ClientID %>">From date</label>
                <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="in" />
                <asp:Literal ID="litFromError" runat="server" />
            </div>
            <div class="form-field">
                <label class="lbl" for="<%= txtTo.ClientID %>">To date</label>
                <asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="in" />
                <asp:Literal ID="litToError" runat="server" />
            </div>
            <div class="form-field">
                <label class="lbl" for="<%= ddlTenderType.ClientID %>">Tender type</label>
                <asp:DropDownList ID="ddlTenderType" runat="server" CssClass="in">
                    <asp:ListItem Text="All types" Value="" />
                    <asp:ListItem Text="Open" Value="Open" />
                    <asp:ListItem Text="Closed" Value="Closed" />
                    <asp:ListItem Text="Unscheduled" Value="Unscheduled" />
                </asp:DropDownList>
            </div>
            <div class="form-field">
                <asp:Button ID="btnFilter" runat="server" Text="Apply filters" CssClass="btn" OnClick="btnFilter_Click" />
            </div>
            <div class="form-field">
                <asp:Button ID="btnExportExcel" runat="server" Text="Export to Excel" CssClass="btn sec" OnClick="btnExportExcel_Click" />
                <asp:Button ID="btnExportPdf" runat="server" Text="Export to PDF" CssClass="btn sec" OnClientClick="window.print(); return false;" />
            </div>
        </div>
    </div>
    <h3 class="report-print-title">SMC Tender Management Portal — Audit Report</h3>
    <asp:Literal ID="litReportMessage" runat="server" />
    <div class="audit-table-wrap">
        <asp:GridView ID="gvAudit" runat="server" CssClass="audit-table" AutoGenerateColumns="false" GridLines="None"
            EmptyDataText="">
            <Columns>
                <asp:BoundField DataField="LoggedAt" HeaderText="Date / Time" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                <asp:BoundField DataField="TenderNo" HeaderText="Tender No." />
                <asp:BoundField DataField="TenderType" HeaderText="Tender type" />
                <asp:BoundField DataField="ActionTitle" HeaderText="Action" />
                <asp:BoundField DataField="FromStatus" HeaderText="From" />
                <asp:BoundField DataField="ToStatus" HeaderText="To" />
                <asp:BoundField DataField="ActorName" HeaderText="User" />
                <asp:BoundField DataField="ActorRole" HeaderText="Role" />
                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
