<%@ Page Title="Master Data" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="MasterData.aspx.cs" Inherits="MasterDataPage" %>
<asp:Content ID="mainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading">
        <span class="eyebrow">Administration</span>
        <h2><asp:Literal ID="litTitle" runat="server" /></h2>
        <p class="hint"><asp:Literal ID="litDescription" runat="server" /></p>
    </div>
    <asp:Literal ID="litNotice" runat="server" />
    <div class="master-data-toolbar">
        <asp:Button ID="btnNew" runat="server" Text="Add new" ToolTip="Add a new record" CssClass="btn master-icon-button master-add" OnClick="btnNew_Click" />
    </div>
    <asp:Panel ID="pnlEditor" runat="server" CssClass="card master-data-editor" Visible="false">
        <h3><asp:Literal ID="litEditorTitle" runat="server" /></h3>
        <asp:HiddenField ID="hfRecordKey" runat="server" />
        <div class="form-grid">
            <asp:Panel ID="pnlNameField" runat="server" CssClass="form-field">
                <asp:Label ID="lblName" runat="server" CssClass="lbl" AssociatedControlID="txtName" />
                <asp:TextBox ID="txtName" runat="server" CssClass="in" MaxLength="150" />
            </asp:Panel>
            <asp:Panel ID="pnlCodeField" runat="server" CssClass="form-field">
                <asp:Label ID="lblCode" runat="server" CssClass="lbl" AssociatedControlID="txtCode" />
                <asp:TextBox ID="txtCode" runat="server" CssClass="in" MaxLength="40" />
            </asp:Panel>
            <asp:Panel ID="pnlMobileField" runat="server" CssClass="form-field">
                <asp:Label ID="lblMobile" runat="server" CssClass="lbl" AssociatedControlID="txtMobile" Text="Mobile number" />
                <asp:TextBox ID="txtMobile" runat="server" CssClass="in" MaxLength="10" TextMode="Phone" />
            </asp:Panel>
            <asp:Panel ID="pnlRoleField" runat="server" CssClass="form-field">
                <asp:Label ID="lblRole" runat="server" CssClass="lbl" AssociatedControlID="ddlRole" Text="Role" />
                <asp:DropDownList ID="ddlRole" runat="server" CssClass="in" />
            </asp:Panel>
            <asp:Panel ID="pnlDepartmentField" runat="server" CssClass="form-field">
                <asp:Label ID="lblDepartment" runat="server" CssClass="lbl" AssociatedControlID="ddlDepartment" Text="Department" />
                <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="in" />
            </asp:Panel>
            <asp:Panel ID="pnlDesignationField" runat="server" CssClass="form-field">
                <asp:Label ID="lblDesignation" runat="server" CssClass="lbl" AssociatedControlID="ddlDesignation" Text="Designation" />
                <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="in" />
            </asp:Panel>
            <asp:Panel ID="pnlActiveField" runat="server" CssClass="form-field form-field-full">
                <asp:CheckBox ID="chkActive" runat="server" Text="Active (available for new assignments)" />
            </asp:Panel>
            <div class="form-actions">
                <asp:Button ID="btnSave" runat="server" Text="Save" ToolTip="Save record" CssClass="btn master-icon-button master-save" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" ToolTip="Cancel editing" CssClass="btn sec master-icon-button master-cancel" CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>
    </asp:Panel>
    <div class="audit-table-wrap">
        <asp:GridView ID="gvMasterData" runat="server" CssClass="audit-table master-table" AutoGenerateColumns="false"
            DataKeyNames="RecordKey" AllowPaging="true" PageSize="10" GridLines="None"
            OnPageIndexChanging="gvMasterData_PageIndexChanging" OnRowCommand="gvMasterData_RowCommand"
            EmptyDataText="No records are available for this view yet.">
            <Columns>
                <asp:BoundField DataField="Serial" HeaderText="S.No." />
                <asp:BoundField DataField="Name" HeaderText="Name" />
                <asp:BoundField DataField="Code" HeaderText="Code" />
                <asp:BoundField DataField="Mobile" HeaderText="Mobile" />
                <asp:BoundField DataField="Role" HeaderText="Role" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="Designation" HeaderText="Designation" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:BoundField DataField="Usage" HeaderText="Usage" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEditRow" runat="server" CssClass="master-row-action master-icon-action"
                            ToolTip="Edit record" CommandName="EditRecord" CommandArgument='<%# Eval("RecordKey") %>'>
                            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="m14 5 5 5M4 20l4.5-1 10-10a2.1 2.1 0 0 0-3-3l-10 10z" /><path d="M13 20h7" /></svg>
                            <span class="sr-only">Edit</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnDeactivateRow" runat="server" CssClass="master-row-action master-icon-action danger"
                            ToolTip="Deactivate record" CommandName="DeactivateRecord" CommandArgument='<%# Eval("RecordKey") %>'
                            OnClientClick="return confirm('Deactivate this record? Existing tenders and user assignments will keep their saved references.');">
                            <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="12" r="9" /><path d="M8 12h8" /></svg>
                            <span class="sr-only">Deactivate</span>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerSettings Mode="NumericFirstLast" FirstPageText="First" LastPageText="Last" />
            <PagerStyle CssClass="grid-pager" />
        </asp:GridView>
    </div>
</asp:Content>
