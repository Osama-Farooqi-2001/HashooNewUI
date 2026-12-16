<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupArticleWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupArticleWorkflow" %>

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
            flex: 1 1 180px;
            max-width: 280px;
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

        .wf-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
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
                <h4 class="hashoo-page-title">Article Workflow Setup</h4>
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

                        <asp:HiddenField ID="hdnArticleWorkflow_Id" runat="server" />
                        <asp:HiddenField ID="hdnEmployee_Code" ClientIDMode="Static" runat="server" />
                        <asp:HiddenField ID="hdnEmployeeSearch_Code" ClientIDMode="Static" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"
                                    EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="-1"
                                    ErrorMessage="Property is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtsrEmployeeCode.ClientID %>">Employee Name <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtsrEmployeeCode" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceEmployee" runat="server" ServiceMethod="GetEmpployeesList"
                                    TargetControlID="txtsrEmployeeCode" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                                </asp:AutoCompleteExtender>
                                <div id="Div3">
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlOverGroupCategory.ClientID %>">Over Group Category <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlOverGroupCategory" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfeCategory" runat="server" ControlToValidate="ddlOverGroupCategory" InitialValue="-1"
                                    ErrorMessage="Over Group Category is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlApprovalSequence.ClientID %>">Approval Sequence <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlApprovalSequence" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="-1"
                                    ErrorMessage="Approval Sequence is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <%-- Is HOD kept commented as in original
                        <asp:CheckBox ID="chkbx_IsHod" runat="server" />
                        --%>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Last Approved</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsLastApproved" runat="server" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Head Office Authority</label>
                                <div class="wf-switch">
                                    <asp:UpdatePanel ID="updpnl_HOAuthority" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Editable</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsEditable" runat="server" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsActive" Checked="true" runat="server" />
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
                                <label class="hashoo-form-label" for="<%= ddlSearchProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchProperty" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= txtSearchEmployeeName.ClientID %>">Employee Name</label>
                                <asp:TextBox ID="txtSearchEmployeeName" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceEmployeeName" runat="server" ServiceMethod="GetEmpployeesSearchList"
                                    TargetControlID="txtSearchEmployeeName" CompletionListElementID="Div4" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCodeSearch">
                                </asp:AutoCompleteExtender>
                                <div id="Div4">
                                </div>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlOverGroupSearch.ClientID %>">Over Group Category</label>
                                <asp:DropDownList ID="ddlOverGroupSearch" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_Active" runat="server" Checked="true"></asp:CheckBox>
                                </div>
                            </div>
                            <div>
                                <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" ValidationGroup="Search" CssClass="hashoo-btn hashoo-btn-primary" Text="View"></asp:Button>
                            </div>
                        </div>

                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView SkinID="WithOutPaging" ID="gv_ArticleWorkflow" DataKeyNames="Approval_Workflow_ID"
                                OnSelectedIndexChanged="gv_ArticleWorkflow_SelectedIndexChanged" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="Approval_Workflow_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                                    <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                                    <asp:BoundField DataField="Category_ID" HeaderText="Category ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Category_Name" HeaderText="Over Group Category" />
                                    <asp:BoundField DataField="Sequence" HeaderText="Approval Sequence" />
                                    <asp:BoundField DataField="Last_Approved" HeaderText="Last Approved" />
                                    <asp:BoundField DataField="HOAuthority" HeaderText="HO Authority" />
                                    <asp:BoundField DataField="Editable" HeaderText="Editable" />
                                    <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Active" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">

        function SelectedEmployeeCode(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var EmpCode = document.getElementById('<% = hdnEmployee_Code.ClientID%>');
            EmpCode.value = evalue;

            var name = source._element.value;
            source._element.value = name.trim();
        }

        function SelectedEmployeeCodeSearch(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var EmpCode = document.getElementById('<% = hdnEmployeeSearch_Code.ClientID%>');
            EmpCode.value = evalue;

            var name = source._element.value;
            source._element.value = name.trim();
        }

    </script>

</asp:Content>
