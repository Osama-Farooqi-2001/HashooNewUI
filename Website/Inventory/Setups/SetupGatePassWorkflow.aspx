<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupGatePassWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupGatePassWorkflow" %>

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
                <h4 class="hashoo-page-title">Gate Pass Workflow Setup</h4>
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

                        <asp:HiddenField ID="hdnGatePassWorkflow_Id" runat="server" />

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"
                                    EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                    ErrorMessage="Property is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlFunctionalCode.ClientID %>">Designation</label>
                                <asp:DropDownList ID="ddlFunctionalCode" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlApprovalSequence.ClientID %>">Approval Sequence <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlApprovalSequence" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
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
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="-1"
                                    ErrorMessage="Approval Sequence is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Is HOD</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsHod" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlIssueType.ClientID %>">Issue Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlIssueType" runat="server" AutoPostBack="True" Enabled="true" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                    <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                    <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlIssueType" runat="server" ControlToValidate="ddlIssueType" InitialValue="-1"
                                    ErrorMessage="Issue Type is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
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
                                <label class="hashoo-form-label" for="<%= ddlReturnType.ClientID %>">Return Type <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlReturnType" runat="server" AutoPostBack="True" Enabled="true" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvReturnType" runat="server" ControlToValidate="ddlReturnType" InitialValue="-1"
                                    ErrorMessage="Return Type is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_IsActive" Checked="true" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Is First Approve User</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbxIsFirstApprovedUser" Checked="false" runat="server" />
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
                                <label class="hashoo-form-label" for="<%= ddlSearchIssueType.ClientID %>">Issue Type</label>
                                <asp:DropDownList ID="ddlSearchIssueType" runat="server" AutoPostBack="True" Enabled="true" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                    <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                    <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlSearchReturnType.ClientID %>">Return Type</label>
                                <asp:DropDownList ID="ddlSearchReturnType" runat="server" AutoPostBack="True" Enabled="true" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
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
                            <asp:GridView SkinID="WithOutPaging" ID="gv_GatePassWorkflow" DataKeyNames="GatePass_Workflow_ID"
                                OnSelectedIndexChanged="gv_GatePassWorkflow_SelectedIndexChanged" AutoGenerateColumns="false"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="GatePass_Workflow_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                                    <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                                    <asp:BoundField DataField="F_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                    <asp:BoundField DataField="HOD" HeaderText="HOD" />
                                    <asp:BoundField DataField="Last_Approved" HeaderText="Last Approved" />
                                    <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Active" HeaderText="Active" />
                                    <asp:BoundField DataField="Is_Returnable" HeaderText="Is Returnable" />
                                    <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type" />
                                    <asp:BoundField DataField="IsFirstApproved" HeaderText="Is First Approved" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
