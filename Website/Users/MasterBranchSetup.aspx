<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterBranchSetup.aspx.vb" MasterPageFile="~/MasterPage.master" Inherits="MasterBranchSetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder,
        html body form .hashoo-card textarea.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
        }

        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container {
            display: none !important;
        }

        html body form .hashoo-card select.hashoo-form-control {
            display: block !important;
            width: 100% !important;
            appearance: auto !important;
            -webkit-appearance: menulist !important;
            -moz-appearance: menulist !important;
        }

        html body form .hashoo-card input.branch-numeric-input,
        html body form .hashoo-card input.branch-numeric-input.textBoxRight,
        html body form .hashoo-card input.branch-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .branch-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .branch-switch input[type="checkbox"] {
            width: 42px !important;
            height: 22px !important;
            appearance: none !important;
            -webkit-appearance: none !important;
            background: #ced4da;
            border-radius: 999px;
            position: relative;
            cursor: pointer;
            transition: background 0.35s ease;
            outline: none;
            margin: 0;
            flex-shrink: 0;
        }

        .branch-switch input[type="checkbox"]::after {
            content: "";
            position: absolute;
            top: 2px;
            left: 2px;
            width: 18px;
            height: 18px;
            border-radius: 50%;
            background: #fff;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.25);
            transition: transform 0.35s ease;
        }

        .branch-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .branch-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .branch-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
        }

        .branch-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .branch-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .branch-search-row .branch-search-field {
            flex: 1 1 220px;
            max-width: 360px;
        }

        .branch-grid-wrap,
        html body form .hashoo-table-wrapper.branch-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: visible !important;
            max-height: none !important;
            box-sizing: border-box !important;
        }

        html body form table.branch-grid,
        html body form table.hashoo-table.branch-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.branch-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 6px !important;
            border: none !important;
            white-space: nowrap !important;
        }

        html body form table.branch-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }

        html body form table.branch-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.branch-grid th.hiddencol,
        html body form table.branch-grid td.hiddencol {
            display: none !important;
        }

        .branch-unused-fields {
            display: none !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Property</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <%-- Property ID is auto-generated; keep for code-behind only --%>
                        <asp:TextBox ID="txtBranchID" runat="server" Visible="false" MaxLength="5" ReadOnly="True"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revBranchID" runat="server" CssClass="hashoo-validation-error"
                            ControlToValidate="txtBranchID" ErrorMessage="Only Numeric values allowed."
                            EnableClientScript="False" ValidationExpression="\d+" Display="Dynamic" Enabled="false">*</asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvBranchID" runat="server" CssClass="hashoo-validation-error"
                            ControlToValidate="txtBranchID" ErrorMessage="Branch ID is required"
                            EnableClientScript="False" Display="Dynamic" Enabled="false">*</asp:RequiredFieldValidator>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtBranchName.ClientID %>">
                                    Property Name <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtBranchName" runat="server" MaxLength="150"
                                    CssClass="hashoo-form-control" placeholder="Enter property name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvBranchName" runat="server" ControlToValidate="txtBranchName"
                                    ErrorMessage="Property Name is required." CssClass="hashoo-validation-error"
                                    EnableClientScript="False" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlRootBranch.ClientID %>">Root Property Name</label>
                                <asp:DropDownList ID="ddlRootBranch" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="branch-unused-fields" aria-hidden="true">
                            <asp:Label ID="lblCompany" runat="server">Company: </asp:Label>
                            <asp:DropDownList ID="ddlCompany" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="ddlCompany"
                                ErrorMessage="Company Name is required." CssClass="hashoo-validation-error"
                                EnableClientScript="False"></asp:RequiredFieldValidator>
                            <asp:DropDownList ID="ddlCompanySearch" runat="server" EnableTheming="false"
                                CssClass="hashoo-form-control">
                            </asp:DropDownList>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtBranchCode" runat="server" CssClass="hashoo-form-control" MaxLength="20"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlBranchType.ClientID %>">
                                    Property Type <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:DropDownList ID="ddlBranchType" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                    <asp:ListItem>Property</asp:ListItem>
                                    <asp:ListItem>Head Office</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvBranchType" runat="server" ControlToValidate="ddlBranchType"
                                    ErrorMessage="Branch Type is required." CssClass="hashoo-validation-error"
                                    EnableClientScript="False" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAccountCode.ClientID %>">COA Code</label>
                                <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtAccountCode" runat="server" CssClass="hashoo-form-control"
                                            MaxLength="20" placeholder="Enter COA code"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtContactPerson1.ClientID %>">
                                    Contact Person 1 (Employee) <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtContactPerson1" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Search employee"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceContactPerson1" runat="server" ServiceMethod="GetEmpList"
                                    OnClientItemSelected="IAmSelectedContactPerson1"
                                    TargetControlID="txtContactPerson1" CompletionListElementID="Div2" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false">
                                </asp:AutoCompleteExtender>
                                <div id="Div2"></div>
                                <asp:HiddenField ID="hdnContactPerson1" runat="server" Value="" />
                                <asp:RequiredFieldValidator ID="rfvContactPerson1" runat="server" ControlToValidate="txtContactPerson1"
                                    ErrorMessage="Contact Person 1 is required." CssClass="hashoo-validation-error"
                                    EnableClientScript="False" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtContactPerson2.ClientID %>">Contact Person 2 (Employee)</label>
                                <asp:TextBox ID="txtContactPerson2" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Search employee"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceContactPerson2" runat="server" ServiceMethod="GetEmpList"
                                    OnClientItemSelected="IAmSelectedContactPerson2"
                                    TargetControlID="txtContactPerson2" CompletionListElementID="Div1" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false">
                                </asp:AutoCompleteExtender>
                                <div id="Div1"></div>
                                <asp:HiddenField ID="hdnContactPerson2" runat="server" Value="" />
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress1.ClientID %>">Address 1</label>
                                <asp:TextBox ID="txtAddress1" runat="server" CssClass="hashoo-form-control"
                                    MaxLength="50" placeholder="Enter address 1"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress2.ClientID %>">Address 2</label>
                                <asp:TextBox ID="txtAddress2" runat="server" CssClass="hashoo-form-control"
                                    MaxLength="50" placeholder="Enter address 2"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlCity.ClientID %>">
                                    City <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:DropDownList ID="ddlCity" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity"
                                    ErrorMessage="City Name is required." CssClass="hashoo-validation-error"
                                    EnableClientScript="False" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtPhoneNo.ClientID %>">Phone No.</label>
                                <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPhoneNo" runat="server" CssClass="hashoo-form-control branch-numeric-input"
                                            MaxLength="15" placeholder="Enter phone number"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhoneNo"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMobileNo.ClientID %>">Mobile No.</label>
                                <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMobileNo" runat="server" CssClass="hashoo-form-control branch-numeric-input"
                                            MaxLength="15" placeholder="Enter mobile number"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteMobile" runat="server" TargetControlID="txtMobileNo"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFaxNo.ClientID %>">Fax No.</label>
                                <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtFaxNo" runat="server" CssClass="hashoo-form-control branch-numeric-input"
                                            MaxLength="15" placeholder="Enter fax number"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteFax" runat="server" TargetControlID="txtFaxNo"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtPostalCode.ClientID %>">Postal Code</label>
                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPostalCode" runat="server" CssClass="hashoo-form-control branch-numeric-input"
                                            MaxLength="10" placeholder="Enter postal code"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftePostal" runat="server" TargetControlID="txtPostalCode"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmail.ClientID %>">Email</label>
                                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="hashoo-form-control"
                                            MaxLength="50" placeholder="Enter email"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtURL.ClientID %>">URL</label>
                                <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtURL" runat="server" CssClass="hashoo-form-control"
                                            MaxLength="50" placeholder="Enter URL"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">&nbsp;</label>
                                <div class="branch-switch">
                                    <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <label for="<%= chkIsActive.ClientID %>">Active</label>
                                </div>
                            </div>
                        </div>

                        <div class="branch-actions hashoo-mb-3">
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save"
                                CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"
                                CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="branch-search-row hashoo-mb-4">
                            <div class="branch-search-field">
                                <label class="hashoo-form-label" for="<%= txtFindBranchName.ClientID %>">
                                    <asp:Label ID="lblPropertyName" runat="server" Text="Property Name"></asp:Label>
                                </label>
                                <asp:TextBox ID="txtFindBranchName" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Search property name"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View"
                                CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                        </div>

                        <div class="hashoo-table-wrapper branch-grid-wrap">
                            <asp:GridView ID="GridView1" runat="server" DataKeyNames="Branch_ID"
                                AutoGenerateSelectButton="true" AutoGenerateColumns="false" Width="100%"
                                EnableTheming="false" CssClass="hashoo-table table table-hover branch-grid"
                                GridLines="None" EmptyDataText="No Data Found!">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField HeaderText="Property ID" DataField="Branch_ID" />
                                    <asp:BoundField HeaderText="Property Name" DataField="Branch_Name" />
                                    <asp:BoundField HeaderText="Company ID" DataField="Company_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Company Name" DataField="Company_Name" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Root Property ID" DataField="Root_Branch_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Property Type" DataField="Branch_Type" />
                                    <asp:BoundField HeaderText="Contact Person ID1" DataField="Contact_Person_ID1" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Contact Person 1" DataField="CPName1" />
                                    <asp:BoundField HeaderText="Contact Person ID2" DataField="Contact_Person_ID2" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Contact Person 2" DataField="CPName2" />
                                    <asp:BoundField HeaderText="Address 1" DataField="Address1" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="Address 2" DataField="Address2" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="City ID" DataField="City_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="City" DataField="City_Name" />
                                    <asp:BoundField HeaderText="Phone No." DataField="Phone_No" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="Fax No." DataField="Fax_No" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="Postal Code" DataField="Postal_Code" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="Email" DataField="Email" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="URL" DataField="URL" NullDisplayText=" " />
                                    <asp:BoundField HeaderText="COA ID" DataField="COA_ID" NullDisplayText=" " ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField HeaderText="Active" DataField="IsActive" />
                                    <asp:BoundField HeaderText="Branch Code" DataField="Branch_Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">
        function IAmSelectedContactPerson2(source, eventArgs) {
            var i = source._element.value.split('|');
            $("[id$=hdnContactPerson2]").val(i[1]);
            $("[id$=txtContactPerson2]").val(i[0]);
        }
        function IAmSelectedContactPerson1(source, eventArgs) {
            var i = source._element.value.split('|');
            $("[id$=hdnContactPerson1]").val(i[1]);
            $("[id$=txtContactPerson1]").val(i[0]);
        }
    </script>
</asp:Content>
