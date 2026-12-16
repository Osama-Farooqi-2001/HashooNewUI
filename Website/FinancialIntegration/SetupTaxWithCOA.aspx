<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupTaxWithCOA.aspx.cs" Inherits="FinancialIntegration_SetupTaxWithCOA" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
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
                <h4 class="hashoo-page-title">Setup Tax Mapping with COA</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Company</label>
                                <div class="hashoo-form-control" style="background: #e9ecef;">
                                    <asp:Label ID="txtCompany" runat="server"></asp:Label>
                                </div>
                                <asp:Label ID="txtCompanyid" Visible="false" runat="server"></asp:Label>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlproperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtName.ClientID %>">Tax Name <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RFVName" runat="server" ControlToValidate="txtName" ErrorMessage="Tax Name is required." Text="Tax Name is required." ValidationGroup="Save" CssClass="hashoo-text-danger"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCode.ClientID %>">COA Code</label>
                                <asp:TextBox ID="txtCode" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtRate.ClientID %>">Tax % <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtRate" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftbRate" runat="server" ValidChars="1234567890." TargetControlID="txtRate"></asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="RFVRate" runat="server" ControlToValidate="txtName" ErrorMessage="TaxRate is required." Text="Tax % is required." ValidationGroup="Save" CssClass="hashoo-text-danger"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTitle.ClientID %>">COA Title</label>
                                <asp:TextBox ID="txtTitle" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkactive" Checked="true" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                                    <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-table-wrapper wf-grid-wrap">
                    <asp:UpdatePanel ID="upgrid" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvTax" runat="server" Width="100%" AutoGenerateColumns="false"
                                OnSelectedIndexChanged="gvTax_SelectedIndexChanged" SkinID="WithOutPaging"
                                DataKeyNames="Tax_Mapping_ID,Branch_ID" EnableTheming="false"
                                CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:CommandField SelectText="Select" ShowSelectButton="true" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                                    <asp:BoundField DataField="Tax_Name" HeaderText="Tax Name" />
                                    <asp:BoundField DataField="Tax_Rate" HeaderText="Tax %" />
                                    <asp:BoundField DataField="Tax_COA_Code" HeaderText="COA Code" />
                                    <asp:BoundField DataField="Tax_COA_Title" HeaderText="COA Title" />
                                    <asp:BoundField DataField="prepareddate" HeaderText="Prepared Date" />
                                    <asp:BoundField DataField="PREPAREDBY" HeaderText="Prepared By" />
                                    <asp:BoundField DataField="modifiedBY" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modifieddate" HeaderText="Modified Date" />
                                    <asp:BoundField DataField="Is_Active" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
