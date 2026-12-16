<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReceiptWorkflowSetup.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="ReceiptWorkflowSetup" %>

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
                <h4 class="hashoo-page-title">Inventory Workflow Setup</h4>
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

                        <asp:HiddenField ID="hdnReceiptWorkflowId_Code" runat="server" />
                        <asp:HiddenField ID="hdnEmployee_Code" ClientIDMode="Static" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlFormID.ClientID %>">Transaction <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlFormID" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Issue Request" Value="159"></asp:ListItem>
                                    <asp:ListItem Text="Receipt Note" Value="163"></asp:ListItem>
                                    <asp:ListItem Text="Issue Note" Value="161"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvFormID" runat="server" ControlToValidate="ddlFormID" InitialValue="0"
                                    ErrorMessage="Transaction is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                                <asp:RequiredFieldValidator ID="reqtxtValueTo" Text="(Required)" InitialValue="none" ControlToValidate="ddlFormID" runat="server" />
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"
                                    EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                    ErrorMessage="Property is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlStore.ClientID %>">Store <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlStore" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvStore" runat="server" ControlToValidate="ddlStore" InitialValue="0"
                                    ErrorMessage="Store is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtBranchType.ClientID %>">Property Type</label>
                                <asp:TextBox ID="txtBranchType" ReadOnly="true" runat="server" CssClass="hashoo-form-control readonly"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmployeeId.ClientID %>">Employee ID</label>
                                <asp:TextBox ID="txtEmployeeId" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceEmployee" runat="server" ServiceMethod="GetEmpployeesList"
                                    TargetControlID="txtEmployeeId" CompletionListElementID="Div2" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                                </asp:AutoCompleteExtender>
                                <div id="Div2">
                                </div>
                                <asp:RequiredFieldValidator ID="rfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeId" ValidationGroup="Save"
                                    ErrorMessage="Employee is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="true">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlApprovalSequence.ClientID %>">Approval Sequence <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlApprovalSequence" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="0"
                                    ErrorMessage="Approval Sequence is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Is HOD</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsHod" runat="server" AutoPostBack="true" OnCheckedChanged="chkbx_IsHod_CheckedChanged" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Last Approved</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsLastApproved" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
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
                                <label class="hashoo-form-label" for="<%= ddlSearchFormID.ClientID %>">Transaction <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchFormID" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="--Select--" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Issue Request" Value="159"></asp:ListItem>
                                    <asp:ListItem Text="Receipt Note" Value="163"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchProperty" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchProperty_SelectedIndexChanged"
                                    runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchStore.ClientID %>">Store <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlSearchStore" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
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
                            <asp:GridView SkinID="WithOutPaging" ID="gv_ReceiptWorkflowHierarchy" DataKeyNames="RE_Approval_ID"
                                OnSelectedIndexChanged="gv_ReceiptWorkflowHierarchy_SelectedIndexChanged" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <%--1 To 12 Columns Chunked in 3--%>
                                    <asp:BoundField DataField="RE_Approval_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Form_Id" HeaderText="Form_Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Form_Name" HeaderText="Transaction" />
                                    <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                                    <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Store_ID" HeaderText="Store ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Store_Name" HeaderText="Store" />
                                    <asp:BoundField DataField="Functional_Code" HeaderText="Employee ID" HtmlEncode="false" />
                                    <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                                    <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                                    <asp:BoundField DataField="IsHod" HeaderText="Is HOD" />
                                    <asp:BoundField DataField="IsLastApproved" HeaderText="Last Approved" />
                                    <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Is_Active" HeaderText="Active" />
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

            var name = source._element.value.split('|');
            source._element.value = name[0].trim();

        }
    </script>

</asp:Content>
