<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PR_ApprovalHierarchy.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Procurement_Setups_PR_ApprovalHierarchy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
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

        html body form .hashoo-card input.wf-numeric-input {
            text-align: left !important;
            direction: ltr !important;
        }

        .wf-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .wf-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .wf-search-row .wf-search-field {
            flex: 1 1 140px;
            max-width: 220px;
        }

        .wf-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .wf-switch input[type="checkbox"] {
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

        .wf-switch input[type="checkbox"]::after {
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

        .wf-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .wf-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .PnlDesignBranches {
            max-height: 220px;
            overflow-y: auto;
            background: #fff;
            border: 1px solid #ced4da;
            padding: 8px;
        }

        .wf-radio-list,
        html body form .hashoo-card .wf-radio-list {
            display: block !important;
            min-height: 38px !important;
            line-height: 38px !important;
        }

        .wf-radio-list table {
            width: auto !important;
            border: none !important;
            margin: 0 !important;
        }

        .wf-radio-list table.wf-radio-table,
        .wf-radio-list table {
            width: auto !important;
            border-collapse: separate !important;
            border-spacing: 0 0 !important;
        }

        .wf-radio-list table td {
            border: none !important;
            padding: 0 28px 0 0 !important;
            white-space: nowrap !important;
            vertical-align: middle !important;
        }

        .wf-radio-list table td:last-child {
            padding-right: 0 !important;
        }

        html body form .hashoo-card .wf-radio-list input[type="radio"],
        .wf-radio-list input[type="radio"] {
            display: inline-block !important;
            width: auto !important;
            margin: 0 6px 0 0 !important;
            vertical-align: middle !important;
            position: relative !important;
            float: none !important;
        }

        html body form .hashoo-card .wf-radio-list label,
        .wf-radio-list label {
            display: inline-block !important;
            width: auto !important;
            margin: 0 24px 0 0 !important;
            padding: 0 !important;
            font-weight: 700 !important;
            font-size: 14px !important;
            color: #212529 !important;
            vertical-align: middle !important;
            float: none !important;
            white-space: nowrap !important;
            line-height: normal !important;
        }

        html body form .hashoo-card .wf-radio-list label:last-of-type,
        .wf-radio-list label:last-of-type {
            margin-right: 0 !important;
        }

        html body form .hashoo-card .wf-radio-list label::before,
        html body form .hashoo-card .wf-radio-list label::after {
            content: none !important;
            display: none !important;
        }

        .wf-grid-wrap,
        html body form .hashoo-table-wrapper.wf-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.wf-grid,
        html body form table.hashoo-table.wf-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.wf-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.wf-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.wf-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Purchase Request Workflow Setup</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="Upd" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblerror" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <asp:HiddenField ID="hdnPRApprovalId_Code" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtValueFrom.ClientID %>">Value From <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtValueFrom" runat="server" SkinID="small-textboxNumeric" CssClass="hashoo-form-control wf-numeric-input"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvValueFrom" runat="server" ControlToValidate="txtValueFrom"
                                    ErrorMessage="Value From is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="rfeValueFrom" runat="server" TargetControlID="txtValueFrom"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="reqtxtValueFrom" Text="(Required)" InitialValue="none" ControlToValidate="txtValueFrom" runat="server" />
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtValueTo.ClientID %>">Value To <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtValueTo" runat="server" SkinID="small-textboxNumeric" CssClass="hashoo-form-control wf-numeric-input"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvValueto" runat="server" ControlToValidate="txtValueTo"
                                    ErrorMessage="Value To is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="rf3evalueto" runat="server" TargetControlID="txtValueTo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="reqtxtValueTo" Text="(Required)" InitialValue="none" ControlToValidate="txtValueTo" runat="server" />
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Head Office Authority</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Catalogue Type</label>
                                <div class="wf-radio-list">
                                    <asp:RadioButtonList ID="rblCatalogNonCatalogue" RepeatLayout="Table" RepeatDirection="Horizontal" RepeatColumns="2" runat="server" CssClass="wf-radio-table">
                                        <asp:ListItem Text="Catalogue" Value="1" Selected="True" />
                                        <asp:ListItem Text="Non-Catalogue" Value="0" />
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"
                                    EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                    ErrorMessage="Property is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlPRType.ClientID %>">PR Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlPRType" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPRType" runat="server" ControlToValidate="ddlPRType" InitialValue="0"
                                    ErrorMessage="PR Type is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtBranchType.ClientID %>">Property Type</label>
                                <asp:TextBox ID="txtBranchType" ReadOnly="true" runat="server" CssClass="hashoo-form-control readonly"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlExpenditureType.ClientID %>">Expenditure Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlExpenditureType" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvExpenditureType" runat="server" ControlToValidate="ddlExpenditureType" InitialValue="0"
                                    ErrorMessage="Expenditure Type is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlFunctionalCode.ClientID %>">Designation</label>
                                <asp:DropDownList ID="ddlFunctionalCode" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlApprovalSequence.ClientID %>">Approval Sequence <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlApprovalSequence" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                    <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                    <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="0"
                                    ErrorMessage="Approval Sequence is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCategories_Search.ClientID %>">Major Group Category</label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtCategories_Search" runat="server" CssClass="hashoo-form-control" Height="100px" TextMode="MultiLine"></asp:TextBox>
                                        <asp:TextBox ID="txtCategoriesHidden" runat="server" CssClass="hashoo-form-control" Visible="false"></asp:TextBox>
                                        <asp:Panel ID="pnlCategories_Search" runat="server" CssClass="PnlDesignBranches">
                                            <asp:CheckBoxList ID="cblCategories_Search" runat="server" DataTextField="Category_Name" DataValueField="Category_ID" AutoPostBack="true" OnTextChanged="cblCategories_Search_TextChanged" onclick="OnclickCategoriesSearch(this)">
                                            </asp:CheckBoxList>
                                        </asp:Panel>
                                        <asp:PopupControlExtender ID="pceCategories_Search" runat="server" TargetControlID="txtCategories_Search"
                                            PopupControlID="pnlCategories_Search" Position="Bottom">
                                        </asp:PopupControlExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">HOD</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsHod" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Last Approved</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsLastApproved" runat="server" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Budgeted</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsBudgeted" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Editable</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_Editable" runat="server" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsActive" runat="server" Checked="true" />
                                </div>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSave" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="Save" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnReset" runat="server" CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="wf-search-row hashoo-mb-3">
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchExpenditureType.ClientID %>">Expenditure Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchExpenditureType" runat="server" SkinID="WithOutJquery" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchProperty" runat="server" SkinID="WithOutJquery" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchPOType.ClientID %>">PR Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchPOType" runat="server" SkinID="WithOutJquery" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label">Catalogue</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chckbx_Catalogue" runat="server" Checked="true"></asp:CheckBox>
                                </div>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label">Budgeted</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chckbx_Budgeted" runat="server" Checked="true"></asp:CheckBox>
                                </div>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_Active" runat="server" Checked="true"></asp:CheckBox>
                                </div>
                            </div>
                            <div>
                                <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" CssClass="hashoo-btn hashoo-btn-primary" Text="View"></asp:Button>
                            </div>
                        </div>

                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView SkinID="WithOutPaging" ID="gv_PRApprovalHierarchy" DataKeyNames="PRApproval_Id"
                                OnSelectedIndexChanged="gv_PRApprovalHierarchy_SelectedIndexChanged" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="PRApproval_Id" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                                    <asp:BoundField DataField="Value_From" HeaderText="Value From" />
                                    <asp:BoundField DataField="Value_To" HeaderText="Value To" />
                                    <asp:BoundField DataField="Expenditure_Type_ID" HeaderText="Value To" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type" />
                                    <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="AMR_Type_ID" HeaderText="AMR Type ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="AMR_Type_Name" HeaderText="PR Type" />
                                    <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                                    <asp:BoundField DataField="Functional_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                    <asp:BoundField DataField="IsHod" HeaderText="Is HOD" />
                                    <asp:BoundField DataField="IsLastApproved" HeaderText="Last Approved" />
                                    <asp:BoundField DataField="IsCatalogue" HeaderText="Catalogue" />
                                    <asp:BoundField DataField="IsBudgeted" HeaderText="Budgeted" />
                                    <asp:BoundField DataField="IsHOAuthority" HeaderText="Head Office Authority" />
                                    <asp:BoundField DataField="Is_Editable" HeaderText="Is Editable" />
                                    <asp:BoundField DataField="Category_Name" HeaderText="Major Group Category" />
                                    <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Is_Active" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/jscript">

        function OnclickCategoriesSearch(s, e) {

            var checked_checkboxes = $("[id*=cblCategories_Search] input:checked");
            var PropertyName = "";
            checked_checkboxes.each(function () {

                var text = $(this).closest("td").find("label").html();
                PropertyName += text + ',';

            });
            $("#<%=txtCategories_Search.ClientID%>").val(PropertyName)

            return false;

        }

    </script>
</asp:Content>
