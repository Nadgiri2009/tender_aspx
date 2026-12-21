<%@ Page Title="Create Tender" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="CreateTender.aspx.cs" Inherits="CreateTenderPage" %>
<asp:Content ID="mapHead" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
    <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
</asp:Content>
<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
<h2>Create Tender</h2>
<div class="steps"><asp:Literal ID="litSteps" runat="server" /></div>
<asp:Literal ID="litMsg" runat="server" />
<div class="card">
<asp:MultiView ID="mv" runat="server" ActiveViewIndex="0">

  <asp:View ID="v1" runat="server">
    <h3>Step 1 &mdash; Basic Information</h3>
    <div class="form-grid">
      <div class="form-field form-field-wide">
        <label class="lbl" for="<%= txtTitle.ClientID %>">Project title <span class="req">*</span> <span class="hint">(max 100 characters) &mdash; <span id="cnt">0</span>/100</span></label>
        <asp:TextBox ID="txtTitle" runat="server" MaxLength="100" CssClass="in" onkeyup="document.getElementById('cnt').innerText=this.value.length;" />
        <span class="validation-error" id="errTitle" role="alert"></span>
      </div>
      <div class="form-field form-field-full">
        <label class="lbl" for="<%= txtDesc.ClientID %>">Project description <span class="req">*</span></label>
        <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine" Rows="3" CssClass="in" />
        <span class="validation-error" id="errDesc" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= ddlDept.ClientID %>">Department <span class="req">*</span></label>
        <asp:DropDownList ID="ddlDept" runat="server" CssClass="in" />
        <span class="validation-error" id="errDept" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= ddlWorkType.ClientID %>">Project work type / GIS category <span class="req">*</span></label>
        <asp:DropDownList ID="ddlWorkType" runat="server" CssClass="in" />
        <span class="validation-error" id="errWorkType" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= ddlFinancialYear.ClientID %>">Budgeting financial year <span class="req">*</span></label>
        <asp:DropDownList ID="ddlFinancialYear" runat="server" CssClass="in" />
        <span class="validation-error" id="errFinancialYear" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= txtCost.ClientID %>">Estimated tender value (&#8377;) <span class="req">*</span></label>
        <asp:TextBox ID="txtCost" runat="server" CssClass="in" TextMode="Number" step="0.01" min="0.01" />
        <span class="validation-error" id="errCost" role="alert"></span>
      </div>
      <div class="form-field form-field-wide">
        <label class="lbl" for="<%= txtConditions.ClientID %>">Additional conditions</label>
        <asp:TextBox ID="txtConditions" runat="server" TextMode="MultiLine" Rows="2" CssClass="in" />
        <span class="validation-error" id="errConditions" role="alert"></span>
      </div>
      <div class="form-field form-field-wide">
        <label class="lbl" for="<%= txtTerms.ClientID %>">Terms &amp; conditions <span class="req">*</span></label>
        <asp:TextBox ID="txtTerms" runat="server" TextMode="MultiLine" Rows="3" CssClass="in" />
        <span class="validation-error" id="errTerms" role="alert"></span>
      </div>
      <div class="form-field form-field-wide">
        <label class="lbl" for="<%= fuGeneralDocuments.ClientID %>">Supporting documents <span class="hint">(PDF or DOCX, up to 10 MB each)</span></label>
        <div class="document-upload-row">
          <asp:FileUpload ID="fuGeneralDocuments" runat="server" CssClass="document-file-input" AllowMultiple="true" accept=".pdf,.docx" />
          <asp:LinkButton ID="btnAddGeneralDocuments" runat="server" CssClass="icon-button icon-button-primary" OnClientClick="return validateGeneralDocumentUpload();" OnClick="btnAddGeneralDocuments_Click" title="Add documents" aria-label="Add documents">
            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 5v14M5 12h14" /></svg>
            <span>Add documents</span>
          </asp:LinkButton>
        </div>
        <span class="validation-error" id="errGeneralDocuments" role="alert"></span>
      </div>
      <div class="form-field form-field-full">
        <asp:Repeater ID="rptGeneralDocuments" runat="server" OnItemCommand="rptGeneralDocuments_ItemCommand">
          <HeaderTemplate>
            <div class="public-table-wrap responsive-table">
              <table class="public-tender-table">
                <thead><tr><th>Sr. No.</th><th>Document Name</th><th>File Type</th><th>Upload Date</th><th>Actions</th></tr></thead>
                <tbody>
          </HeaderTemplate>
          <ItemTemplate>
            <tr>
              <td data-label="Sr. No."><%# Container.ItemIndex + 1 %></td>
              <td data-label="Document Name"><%#: Eval("Original") %></td>
              <td data-label="File Type"><%#: Eval("FileType") %></td>
              <td data-label="Upload Date"><%# Eval("UploadDate") %></td>
              <td data-label="Actions">
                <div class="document-actions">
                  <a class="icon-button icon-button-neutral" target="_blank" href="PendingDoc.ashx?id=<%# Eval("Id") %>&amp;mode=preview" title="Preview document" aria-label="Preview document">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M2.5 12s3.5-6 9.5-6 9.5 6 9.5 6-3.5 6-9.5 6-9.5-6-9.5-6z" /><circle cx="12" cy="12" r="3" /></svg>
                  </a>
                  <a class="icon-button icon-button-neutral" href="PendingDoc.ashx?id=<%# Eval("Id") %>&amp;mode=download" title="Download document" aria-label="Download document">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 3v12m0 0 5-5m-5 5-5-5M5 21h14" /></svg>
                  </a>
                  <asp:FileUpload ID="fuReplaceGeneralDocument" runat="server" CssClass="document-replace-input" accept=".pdf,.docx" />
                  <asp:LinkButton ID="btnReplaceGeneralDocument" runat="server" CssClass="icon-button icon-button-primary" CommandName="Replace" CommandArgument='<%# Eval("Id") %>' OnClientClick="return validateGeneralDocumentReplace(this);" title="Replace document" aria-label="Replace document">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M20 11a8 8 0 1 1-2.34-5.66L20 7" /><path d="M20 3v4h-4" /></svg>
                  </asp:LinkButton>
                  <asp:LinkButton ID="btnDeleteGeneralDocument" runat="server" CssClass="icon-button icon-button-danger" CommandName="Delete" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('Delete this uploaded document?');" title="Delete document" aria-label="Delete document">
                    <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 6h18M8 6V3h8v3M19 6l-1 15H6L5 6M10 10v7M14 10v7" /></svg>
                  </asp:LinkButton>
                </div>
              </td>
            </tr>
          </ItemTemplate>
          <FooterTemplate></tbody></table></div></FooterTemplate>
        </asp:Repeater>
      </div>
      <div class="form-field">
        <span class="lbl">Pre-bid meeting required</span>
        <asp:RadioButtonList ID="rblPreBid" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Yes" Value="1" /><asp:ListItem Text="No" Value="0" />
        </asp:RadioButtonList>
        <span class="validation-error" id="errPreBid" role="alert"></span>
      </div>
      <div class="form-actions"><asp:Button ID="btnNext1" runat="server" Text="Next &raquo;" CssClass="btn" OnClientClick="return validateTenderStep(1);" OnClick="btnNext1_Click" /></div>
    </div>
  </asp:View>

  <asp:View ID="v2" runat="server">
    <h3>Step 2 &mdash; Verification &amp; Approval</h3>
    <p class="hint">Select the approvals already obtained and provide the budget and technical sanction details.</p>
    <div class="approval-grid">
      <asp:CheckBox ID="chkAdministration" runat="server" Text="Administration" CssClass="approval-check" />
      <asp:CheckBox ID="chkTechnicalSanction" runat="server" Text="Technical Sanction" CssClass="approval-check" />
      <asp:CheckBox ID="chkGeneralBody" runat="server" Text="General Body" CssClass="approval-check" />
      <asp:CheckBox ID="chkDpdc" runat="server" Text="DPDC" CssClass="approval-check" />
    </div>
    <h4>Budget &amp; Technical Sanction Details</h4>
    <div class="form-grid">
      <div class="form-field form-field-wide">
        <label class="lbl" for="<%= txtBudgetInformation.ClientID %>">Budget head / budget information <span class="req">*</span></label>
        <asp:TextBox ID="txtBudgetInformation" runat="server" CssClass="in" MaxLength="300" />
        <span class="validation-error" id="errBudgetInformation" role="alert"></span>
      </div>
      <asp:TextBox ID="txtBudget" runat="server" Visible="false" />
      <div class="form-field">
        <label class="lbl" for="<%= txtTsAa.ClientID %>">Technical sanction number <span class="req">*</span></label>
        <asp:TextBox ID="txtTsAa" runat="server" MaxLength="100" CssClass="in" />
        <span class="validation-error" id="errTsAa" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= txtTechnicalAuthority.ClientID %>">Sanctioning authority <span class="req">*</span></label>
        <asp:TextBox ID="txtTechnicalAuthority" runat="server" MaxLength="150" CssClass="in" />
        <span class="validation-error" id="errAuthority" role="alert"></span>
      </div>
      <div class="form-field">
        <label class="lbl" for="<%= txtSanctionDate.ClientID %>">Technical Sanction date <span class="req">*</span></label>
        <asp:TextBox ID="txtSanctionDate" runat="server" TextMode="Date" CssClass="in" />
        <span class="validation-error" id="errSanctionDate" role="alert"></span>
      </div>
      <div class="form-actions">
        <asp:Button ID="btnBack2" runat="server" Text="&laquo; Back" CssClass="btn sec" OnClick="btnBack2_Click" />
        <asp:Button ID="btnNext2" runat="server" Text="Next &raquo;" CssClass="btn" OnClientClick="return validateTenderStep(2);" OnClick="btnNext2_Click" />
      </div>
    </div>
  </asp:View>

  <asp:View ID="v3" runat="server">
    <h3>Step 3 &mdash; GIS Map</h3>
    <p class="hint">Choose two or three points, then click the map to place each point. The selected coordinates are retained and a clear route preview line is drawn. Actual infrastructure geometry will be highlighted only when a GIS geometry source is available.</p>
    <div class="form-grid">
    <div class="form-field form-field-full">
    <label class="lbl">Route points</label>
    <asp:RadioButtonList ID="rblPointCount" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="PointCount_Changed">
      <asp:ListItem Text="2 points" Value="2" Selected="True" /><asp:ListItem Text="3 points" Value="3" />
    </asp:RadioButtonList>
    </div>
    <div class="form-field form-field-full">
    <label class="lbl" for="mapPointChoice">Select point to place</label>
    <select id="mapPointChoice" class="in"><option value="1">Point 1</option><option value="2">Point 2</option><option value="3">Point 3</option></select>
    <div id="tenderMap" class="location-map" aria-label="Select tender work location on map"></div>
    <div id="gisFeatureStatus" class="hint gis-feature-status" role="status" aria-live="polite">Click a building, house, road, or water line to identify its real map geometry.</div>
    </div>
    <div class="gis-grid">
      <div class="form-field"><label class="lbl" for="<%= txtSLat.ClientID %>">Point 1 latitude</label><asp:TextBox ID="txtSLat" runat="server" CssClass="in" /><span class="validation-error" id="errSLat" role="alert"></span></div>
      <div class="form-field"><label class="lbl" for="<%= txtSLng.ClientID %>">Point 1 longitude</label><asp:TextBox ID="txtSLng" runat="server" CssClass="in" /><span class="validation-error" id="errSLng" role="alert"></span></div>
      <div class="form-field"><label class="lbl" for="<%= txtELat.ClientID %>">Point 2 latitude</label><asp:TextBox ID="txtELat" runat="server" CssClass="in" /><span class="validation-error" id="errELat" role="alert"></span></div>
      <div class="form-field"><label class="lbl" for="<%= txtELng.ClientID %>">Point 2 longitude</label><asp:TextBox ID="txtELng" runat="server" CssClass="in" /><span class="validation-error" id="errELng" role="alert"></span></div>
      <asp:Panel ID="pnlThirdPoint" runat="server" CssClass="gis-grid gis-third">
        <div class="form-field"><label class="lbl" for="<%= txtThirdLat.ClientID %>">Point 3 latitude</label><asp:TextBox ID="txtThirdLat" runat="server" CssClass="in" /><span class="validation-error" id="errThirdLat" role="alert"></span></div>
        <div class="form-field"><label class="lbl" for="<%= txtThirdLng.ClientID %>">Point 3 longitude</label><asp:TextBox ID="txtThirdLng" runat="server" CssClass="in" /><span class="validation-error" id="errThirdLng" role="alert"></span></div>
      </asp:Panel>
    </div>
    <div class="form-field form-field-wide">
    <label class="lbl" for="<%= txtLocationName.ClientID %>">Location name / site address <span class="req">*</span></label>
    <asp:TextBox ID="txtLocationName" runat="server" CssClass="in" MaxLength="250" />
    <span class="validation-error" id="errLocationName" role="alert"></span>
    </div>
    <asp:HiddenField ID="hfPointCount" runat="server" Value="2" />
    <asp:HiddenField ID="hfGisFeatureType" runat="server" />
    <asp:HiddenField ID="hfGisFeatureId" runat="server" />
    <asp:HiddenField ID="hfGisGeometryJson" runat="server" />
    <div class="form-actions"><asp:Button ID="btnBack3" runat="server" Text="&laquo; Back" CssClass="btn sec" OnClick="btnBack3_Click" />
         <asp:Button ID="btnNext3" runat="server" Text="Review &raquo;" CssClass="btn" OnClientClick="return validateTenderStep(3);" OnClick="btnNext3_Click" /></div>
    </div>
  </asp:View>

  <asp:View ID="v4" runat="server">
    <h3>Step 4 &mdash; Review &amp; Submit</h3>
    <h3 style="margin-top:14px">Step 1 &mdash; Basic Information <asp:Button ID="btnE1" runat="server" Text="Edit" CssClass="btn sec" OnClick="btnE1_Click" /></h3>
    <asp:Literal ID="litS1" runat="server" />
    <h3 style="margin-top:14px">Step 2 &mdash; Verification &amp; Approval <asp:Button ID="btnE2" runat="server" Text="Edit" CssClass="btn sec" OnClick="btnE2_Click" /></h3>
    <asp:Literal ID="litS2" runat="server" />
    <h3 style="margin-top:14px">Step 3 &mdash; GIS &amp; Location <asp:Button ID="btnE3" runat="server" Text="Edit" CssClass="btn sec" OnClick="btnE3_Click" /></h3>
    <asp:Literal ID="litS3" runat="server" />
    <h3 style="margin-top:14px">Supporting Documents</h3>
    <asp:Literal ID="litDocsReview" runat="server" />
    <p class="hint">Allowed: .pdf, .xlsx, .xls, .doc, .docx &mdash; max 10 MB each. BOQ and TS/AA Approval are required.</p>
    <span class="validation-error" id="docValidationError" role="alert"></span>
    <asp:Repeater ID="rptDocs" runat="server" OnItemCommand="rptDocs_ItemCommand">
      <HeaderTemplate><div class="public-table-wrap responsive-table"><table class="public-tender-table"><thead><tr><th>S.No.</th><th>Document</th><th>Select file</th><th>Action</th><th>Status</th></tr></thead><tbody></HeaderTemplate>
      <ItemTemplate>
        <tr>
          <td data-label="S.No."><%# Container.ItemIndex + 1 %></td>
          <td data-label="Document"><b><%#: Eval("Label") %></b> <%# (bool)Eval("Required") ? "<span class='req'>*</span>" : "<span class='hint'>(optional)</span>" %></td>
          <td data-label="Select file"><asp:FileUpload ID="fu" runat="server" accept=".pdf,.xlsx,.xls,.doc,.docx" /></td>
          <td data-label="Action"><asp:Button ID="btnUp" runat="server" Text="Upload" CssClass="btn sec" OnClientClick="return validateDocumentUpload(this);" CommandName="Upload" CommandArgument='<%# Eval("Code") %>' /></td>
          <td data-label="Status"><span class="doc-status"><%# Eval("StatusHtml") %></span><span class="validation-error doc-inline-error" role="alert"></span></td>
        </tr>
      </ItemTemplate>
      <FooterTemplate></tbody></table></div></FooterTemplate>
    </asp:Repeater>
    <div class="form-actions"><asp:Button ID="btnSubmit" runat="server" Text="Submit to Nividha Kaksh" CssClass="btn ok" OnClientClick="return validateTenderSubmission();" OnClick="btnSubmit_Click" /></div>
  </asp:View>

</asp:MultiView>
</div>
<script type="text/javascript">
(function () {
    function element(id) { return document.getElementById(id); }
    function report(id, errorId, message) {
        var control = element(id);
        var error = element(errorId);
        if (!control || !error) return true;
        var valid = message === "";
        error.textContent = message;
        control.classList.toggle("field-invalid", !valid);
        control.setAttribute("aria-invalid", valid ? "false" : "true");
        return valid;
    }
    function requiredText(id, errorId, message, extraCheck) {
        var control = element(id);
        if (!control) return true;
        var valid = control.value.trim().length > 0;
        if (valid && extraCheck) valid = extraCheck(control.value.trim());
        return report(id, errorId, valid ? "" : message);
    }
    function requiredSelect(id, errorId, message) {
        var control = element(id);
        if (!control) return true;
        return report(id, errorId, control.value ? "" : message);
    }
    function selectedRadio(name) {
        return document.querySelector('input[name="' + name + '"]:checked');
    }
    function numberFrom(id) {
        var control = element(id);
        if (!control || control.value.trim() === "") return NaN;
        return Number(control.value.replace(/,/g, ""));
    }
    function checkCoordinate(id, errorId, label, min, max) {
        var control = element(id);
        if (!control) return true;
        var value = numberFrom(id);
        var message = "";
        if (control.value.trim() === "") message = label + " is required. Select it on the map or enter a coordinate.";
        else if (!isFinite(value) || value < min || value > max) message = label + " must be between " + min + " and " + max + ".";
        return report(id, errorId, message);
    }
    function validateStepOne() {
        var ok = true;
        ok = requiredText("<%= txtTitle.ClientID %>", "errTitle", "Project title is required and must be 100 characters or fewer.", function (value) { return value.length <= 100; }) && ok;
        ok = requiredText("<%= txtDesc.ClientID %>", "errDesc", "Project description is required.") && ok;
        ok = requiredSelect("<%= ddlDept.ClientID %>", "errDept", "Select a department.") && ok;
        ok = requiredSelect("<%= ddlWorkType.ClientID %>", "errWorkType", "Select a work type.") && ok;
        ok = requiredSelect("<%= ddlFinancialYear.ClientID %>", "errFinancialYear", "Select a budgeting financial year.") && ok;
        var cost = element("<%= txtCost.ClientID %>");
        if (cost) {
            var rawCost = cost.value.trim();
            var validCost = /^(?:\d+|\d{1,3}(?:,\d{3})+)(?:\.\d{1,2})?$/.test(rawCost);
            var parsedCost = validCost ? Number(rawCost.replace(/,/g, "")) : NaN;
            validCost = validCost && parsedCost > 0 && parsedCost <= 9999999999999;
            ok = report("<%= txtCost.ClientID %>", "errCost", validCost ? "" : "Enter an amount greater than 0, with no more than 2 decimal places.") && ok;
        }
        ok = requiredText("<%= txtTerms.ClientID %>", "errTerms", "Terms and conditions are required.") && ok;
        return ok;
    }
    function validateStepTwo() {
        var ok = true;
        ok = requiredText("<%= txtBudgetInformation.ClientID %>", "errBudgetInformation", "Budget information is required.") && ok;
        ok = requiredText("<%= txtTsAa.ClientID %>", "errTsAa", "Technical sanction number is required.") && ok;
        ok = requiredText("<%= txtTechnicalAuthority.ClientID %>", "errAuthority", "Sanctioning authority is required.") && ok;
        ok = requiredText("<%= txtSanctionDate.ClientID %>", "errSanctionDate", "Enter a valid Technical Sanction date.", function (value) {
            if (!/^\d{4}-\d{2}-\d{2}$/.test(value)) return false;
            var date = new Date(value + "T00:00:00Z");
            return !isNaN(date.getTime()) && date.toISOString().slice(0, 10) === value;
        }) && ok;
        return ok;
    }
    function validateStepThree() {
        var ok = true;
        var lat1 = numberFrom("<%= txtSLat.ClientID %>");
        var lng1 = numberFrom("<%= txtSLng.ClientID %>");
        var lat2 = numberFrom("<%= txtELat.ClientID %>");
        var lng2 = numberFrom("<%= txtELng.ClientID %>");
        ok = checkCoordinate("<%= txtSLat.ClientID %>", "errSLat", "Point 1 latitude", 17.4, 18.2) && ok;
        ok = checkCoordinate("<%= txtSLng.ClientID %>", "errSLng", "Point 1 longitude", 75.5, 76.3) && ok;
        ok = checkCoordinate("<%= txtELat.ClientID %>", "errELat", "Point 2 latitude", 17.4, 18.2) && ok;
        ok = checkCoordinate("<%= txtELng.ClientID %>", "errELng", "Point 2 longitude", 75.5, 76.3) && ok;
        if (isFinite(lat1) && isFinite(lng1) && lat1 === lat2 && lng1 === lng2) {
            report("<%= txtELat.ClientID %>", "errELat", "Points 1 and 2 must be different.");
            ok = false;
        }
        var pointCount = selectedRadio("<%= rblPointCount.UniqueID %>");
        if (pointCount && pointCount.value === "3") {
            var lat3 = numberFrom("<%= txtThirdLat.ClientID %>");
            var lng3 = numberFrom("<%= txtThirdLng.ClientID %>");
            ok = checkCoordinate("<%= txtThirdLat.ClientID %>", "errThirdLat", "Point 3 latitude", 17.4, 18.2) && ok;
            ok = checkCoordinate("<%= txtThirdLng.ClientID %>", "errThirdLng", "Point 3 longitude", 75.5, 76.3) && ok;
            if (isFinite(lat3) && isFinite(lng3) && ((lat3 === lat1 && lng3 === lng1) || (lat3 === lat2 && lng3 === lng2))) {
                report("<%= txtThirdLat.ClientID %>", "errThirdLat", "Point 3 must be different from points 1 and 2.");
                ok = false;
            }
        }
        ok = requiredText("<%= txtLocationName.ClientID %>", "errLocationName", "Location name or site address is required.") && ok;
        return ok;
    }
    window.validateTenderStep = function (step) {
        if (step === 1) return validateStepOne();
        if (step === 2) return validateStepTwo();
        if (step === 3) return validateStepThree();
        return false;
    };
    window.validateGeneralDocumentUpload = function () {
        var fileInput = element("<%= fuGeneralDocuments.ClientID %>");
        var error = element("errGeneralDocuments");
        if (!fileInput || !error) return true;
        var files = fileInput.files;
        if (!files || files.length === 0) {
            error.textContent = "Choose at least one PDF or DOCX document.";
            return false;
        }
        for (var i = 0; i < files.length; i++) {
            if (!/\.(pdf|docx)$/i.test(files[i].name)) {
                error.textContent = "Only PDF and DOCX files are allowed.";
                return false;
            }
            if (files[i].size > 10485760) {
                error.textContent = "Each document must be 10 MB or smaller.";
                return false;
            }
            if (files[i].size === 0) {
                error.textContent = "Empty files are not allowed.";
                return false;
            }
        }
        error.textContent = "";
        return true;
    };
    window.validateGeneralDocumentReplace = function (button) {
        var row = button.closest("tr");
        var fileInput = row ? row.querySelector('input[type="file"]') : null;
        if (!fileInput || !fileInput.files || fileInput.files.length === 0) {
            alert("Choose a PDF or DOCX file to replace this document.");
            return false;
        }
        var file = fileInput.files[0];
        if (!/\.(pdf|docx)$/i.test(file.name)) { alert("Only PDF and DOCX files are allowed."); return false; }
        if (file.size > 10485760) { alert("The replacement document must be 10 MB or smaller."); return false; }
        return confirm("Replace this uploaded document?");
    };
    window.validateDocumentUpload = function (button) {
        var row = button.closest("tr");
        var file = row ? row.querySelector('input[type="file"]') : null;
        var error = row ? row.querySelector(".doc-inline-error") : null;
        if (!file || !error) return false;
        var selected = file.files && file.files.length ? file.files[0] : null;
        var allowed = /\.(pdf|xlsx?|docx?)$/i.test(file.value);
        var message = !selected ? "Choose a document to upload." :
            (!allowed ? "Choose a PDF, Excel, or Word document." :
                (selected.size > 10485760 ? "The document must be 10 MB or smaller." : ""));
        error.textContent = message;
        return message === "";
    };
    window.validateTenderSubmission = function () {
        var rows = document.querySelectorAll("#docValidationError + .public-table-wrap .public-tender-table tr");
        var generalError = element("docValidationError");
        if (generalError) generalError.textContent = "";
        var missing = false;
        for (var i = 0; i < rows.length; i++) {
            if (!rows[i].querySelector(".req")) continue;
            var status = rows[i].querySelector(".doc-status");
            var error = rows[i].querySelector(".doc-inline-error");
            var notUploaded = status && status.textContent.indexOf("Not uploaded") >= 0;
            if (error) error.textContent = notUploaded ? "This required document must be uploaded before submitting." : "";
            missing = missing || !!notUploaded;
        }
        if (missing && generalError) generalError.textContent = "Upload all required supporting documents before submitting.";
        return !missing;
    };
})();
</script>
<script type="text/javascript">
(function () {
    var mapElement = document.getElementById("tenderMap");
    if (typeof L === "undefined" || !mapElement) return;
    var map = L.map(mapElement).setView([17.6599, 75.9064], 12);
    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 19, attribution: "&copy; OpenStreetMap contributors"
    }).addTo(map);
    var markers = {};
    var selectedRoute = null;
    var featureLayer = null;
    var featureLookupTimer = null;
    var featureStatus = document.getElementById("gisFeatureStatus");
    var pointChoice = document.getElementById("mapPointChoice");
    var fields = {
        1: ["<%= txtSLat.ClientID %>", "<%= txtSLng.ClientID %>"],
        2: ["<%= txtELat.ClientID %>", "<%= txtELng.ClientID %>"],
        3: ["<%= txtThirdLat.ClientID %>", "<%= txtThirdLng.ClientID %>"]
    };
    function setFeatureStatus(message) {
        if (featureStatus) featureStatus.textContent = message;
    }
    function clearSelectedFeature() {
        if (featureLayer) {
            map.removeLayer(featureLayer);
            featureLayer = null;
        }
        var typeField = document.getElementById("<%= hfGisFeatureType.ClientID %>");
        var idField = document.getElementById("<%= hfGisFeatureId.ClientID %>");
        var geometryField = document.getElementById("<%= hfGisGeometryJson.ClientID %>");
        if (typeField) typeField.value = "";
        if (idField) idField.value = "";
        if (geometryField) geometryField.value = "";
    }
    function compactGeometryJson(geometry) {
        try { return JSON.stringify(geometry); }
        catch (error) { return ""; }
    }
    function renderFeature(element) {
        if (!element || !element.type) return false;
        var latLngs = [];
        if (element.geometry) {
            element.geometry.forEach(function (node) {
                if (typeof node.lat === "number" && typeof node.lon === "number") latLngs.push([node.lat, node.lon]);
            });
        }
        if (latLngs.length < 2) return false;

        if (featureLayer) map.removeLayer(featureLayer);
        var tags = element.tags || {};
        var isArea = latLngs.length >= 4 &&
            latLngs[0][0] === latLngs[latLngs.length - 1][0] &&
            latLngs[0][1] === latLngs[latLngs.length - 1][1];
        var featureType = tags.building ? "Building" :
            tags.highway ? "Road" :
            tags.waterway ? "Water Line" :
            tags.man_made ? "Infrastructure" : "GIS Feature";

        if (isArea) {
            featureLayer = L.polygon(latLngs, {
                color: "#70256B",
                weight: 5,
                opacity: 1,
                fillColor: "#D95D97",
                fillOpacity: 0.28
            }).addTo(map);
        } else {
            featureLayer = L.polyline(latLngs, {
                color: "#70256B",
                weight: 7,
                opacity: 1,
                lineCap: "round",
                lineJoin: "round"
            }).addTo(map);
        }
        featureLayer.bindPopup(featureType);
        featureLayer.openPopup();
        map.fitBounds(featureLayer.getBounds(), { padding: [30, 30], maxZoom: 19 });

        var typeField = document.getElementById("<%= hfGisFeatureType.ClientID %>");
        var idField = document.getElementById("<%= hfGisFeatureId.ClientID %>");
        var geometryField = document.getElementById("<%= hfGisGeometryJson.ClientID %>");
        if (typeField) typeField.value = featureType;
        if (idField) idField.value = String(element.type || "") + "/" + String(element.id || "");
        if (geometryField) geometryField.value = compactGeometryJson(latLngs);
        setFeatureStatus(featureType + " selected. " + latLngs.length + " real map points loaded.");
        return true;
    }
    function lookupRealFeature(lat, lng) {
        if (featureLookupTimer) clearTimeout(featureLookupTimer);
        setFeatureStatus("Matching the selected location to real map geometry...");
        var query = "[out:json][timeout:20];(" +
            "way(around:35," + lat + "," + lng + ")[building];" +
            "way(around:35," + lat + "," + lng + ")[highway];" +
            "way(around:35," + lat + "," + lng + ")[waterway];" +
            "way(around:35," + lat + "," + lng + ")[man_made];" +
            "relation(around:35," + lat + "," + lng + ")[building];" +
            ");out geom;";
        featureLookupTimer = setTimeout(function () {
            fetch("https://overpass-api.de/api/interpreter", {
                method: "POST",
                headers: { "Content-Type": "application/x-www-form-urlencoded;charset=UTF-8" },
                body: "data=" + encodeURIComponent(query)
            }).then(function (response) {
                if (!response.ok) throw new Error("GIS lookup failed");
                return response.json();
            }).then(function (data) {
                var elements = data.elements || [];
                if (elements.length === 0) {
                    clearSelectedFeature();
                    setFeatureStatus("No building, road, water line, or mapped infrastructure was found near this point.");
                    return;
                }
                function featureDistance(element) {
                    if (!element.geometry) return Number.MAX_VALUE;
                    var nearest = Number.MAX_VALUE;
                    element.geometry.forEach(function (node) {
                        if (typeof node.lat !== "number" || typeof node.lon !== "number") return;
                        var latDifference = node.lat - lat;
                        var lngDifference = node.lon - lng;
                        var distance = latDifference * latDifference + lngDifference * lngDifference;
                        if (distance < nearest) nearest = distance;
                    });
                    return nearest;
                }
                elements.sort(function (a, b) { return featureDistance(a) - featureDistance(b); });
                for (var i = 0; i < elements.length; i++) {
                    if (renderFeature(elements[i])) return;
                }
                clearSelectedFeature();
                setFeatureStatus("Mapped geometry was unavailable for this location.");
            }).catch(function () {
                clearSelectedFeature();
                setFeatureStatus("The real-time GIS geometry service could not be reached. Coordinate points remain selected.");
            });
        }, 350);
    }
    function updateMarkers() {
        var coordinates = [];
        var pointCoordinates = {};
        Object.keys(fields).forEach(function (key) {
            var latField = document.getElementById(fields[key][0]);
            var lngField = document.getElementById(fields[key][1]);
            if (!latField || !lngField) return;
            var lat = parseFloat(latField.value);
            var lng = parseFloat(lngField.value);
            if (!isNaN(lat) && !isNaN(lng)) {
                var location = [lat, lng];
                if (markers[key]) markers[key].setLatLng(location);
                else markers[key] = L.marker(location).addTo(map).bindPopup("Point " + key);
                coordinates.push(location);
                pointCoordinates[key] = location;
            } else if (markers[key]) {
                map.removeLayer(markers[key]);
                delete markers[key];
            }
        });
        if (selectedRoute) {
            map.removeLayer(selectedRoute);
            selectedRoute = null;
        }
        var pointCount = document.getElementById("<%= hfPointCount.ClientID %>");
        var useThreePoints = pointCount && pointCount.value === "3";
        if (!useThreePoints && markers["3"]) {
            map.removeLayer(markers["3"]);
            delete markers["3"];
            delete pointCoordinates["3"];
        }
        if (useThreePoints && pointCoordinates["1"] && pointCoordinates["2"] && pointCoordinates["3"]) {
            var closedPolygon = [pointCoordinates["1"], pointCoordinates["2"], pointCoordinates["3"], pointCoordinates["1"]];
            selectedRoute = L.polygon(closedPolygon, {
                color: "#d95d97",
                weight: 7,
                opacity: 0.95,
                fillColor: "#d95d97",
                fillOpacity: 0.18,
                lineCap: "round",
                lineJoin: "round"
            }).addTo(map);
            selectedRoute.bindPopup("Selected 3-point GIS shape");
            map.fitBounds(selectedRoute.getBounds(), { padding: [28, 28], maxZoom: 17 });
        } else if (!useThreePoints && pointCoordinates["1"] && pointCoordinates["2"]) {
            var openRoute = [pointCoordinates["1"], pointCoordinates["2"]];
            selectedRoute = L.polyline(openRoute, {
                color: "#d95d97",
                weight: 7,
                opacity: 0.95,
                lineCap: "round",
                lineJoin: "round"
            }).addTo(map);
            selectedRoute.bindPopup("Selected GIS route preview");
            map.fitBounds(selectedRoute.getBounds(), { padding: [28, 28], maxZoom: 17 });
        }
    }
    map.on("click", function (event) {
        var key = pointChoice.value;
        if (key === "3" && document.getElementById("<%= hfPointCount.ClientID %>").value !== "3") return;
        document.getElementById(fields[key][0]).value = event.latlng.lat.toFixed(6);
        document.getElementById(fields[key][1]).value = event.latlng.lng.toFixed(6);
        updateMarkers();
        lookupRealFeature(event.latlng.lat, event.latlng.lng);
        if (markers[key]) markers[key].openPopup();
    });
    Object.keys(fields).forEach(function (key) {
        fields[key].forEach(function (fieldId) {
            var field = document.getElementById(fieldId);
            if (field) field.addEventListener("change", function () {
                updateMarkers();
                var latField = document.getElementById(fields[key][0]);
                var lngField = document.getElementById(fields[key][1]);
                if (latField && lngField) {
                    var lat = parseFloat(latField.value);
                    var lng = parseFloat(lngField.value);
                    if (!isNaN(lat) && !isNaN(lng)) lookupRealFeature(lat, lng);
                }
            });
        });
    });
    updateMarkers();
    window.setTimeout(function () { map.invalidateSize(); }, 250);
})();
</script>
</asp:Content>
