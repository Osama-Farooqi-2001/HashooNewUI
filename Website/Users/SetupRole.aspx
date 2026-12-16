<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupRole.aspx.vb" Inherits="SetupRole" %>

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
            flex: 1 1 220px;
            max-width: 360px;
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
                <h4 class="hashoo-page-title">Setup Role</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div style="display: none;">
                            <asp:TextBox ID="txtRoleID" Visible="false" runat="server" SkinID="small-textbox" ReadOnly="True" CssClass="hashoo-form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvRoleID" runat="server" CssClass="hashoo-text-danger" EnableClientScript="False" ErrorMessage="ID is required!" ControlToValidate="txtRoleID">*</asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revRoleID" runat="server" CssClass="hashoo-text-danger" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!" ControlToValidate="txtRoleID" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtRoleName.ClientID %>">Role <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtRoleName" runat="server" MaxLength="75" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txtRoleName" ErrorMessage="Role is required!" CssClass="hashoo-text-danger" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDescription.ClientID %>">Description <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtDescription" runat="server" MaxLength="100" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDescription" runat="server" CssClass="hashoo-text-danger" EnableClientScript="False" ErrorMessage="Description is required!" ControlToValidate="txtDescription">*</asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlModule.ClientID %>">Module <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlModule" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvModule" runat="server" CssClass="hashoo-text-danger" EnableClientScript="False" ErrorMessage="Module is required!" ControlToValidate="ddlModule">*</asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkIsActive" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="wf-search-row hashoo-mb-3">
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlModuleView.ClientID %>">Module</label>
                                <asp:DropDownList ID="ddlModuleView" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div>
                                <asp:Button ID="btnView" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="View" />
                            </div>
                        </div>

                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView ID="gvRole" SkinID="WithOutPaging" runat="server" DataKeyNames="Role_ID" AutoGenerateColumns="False"
                                EmptyDataText="No Data Found!" EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Select" CausesValidation="false"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Role_ID" HeaderText="Role ID"></asp:BoundField>
                                    <asp:BoundField DataField="Role_Name" HeaderText="Role"></asp:BoundField>
                                    <asp:BoundField DataField="Description" NullDisplayText=" " HeaderText="Description"></asp:BoundField>
                                    <asp:BoundField DataField="Module_ID" HeaderText="Module ID"></asp:BoundField>
                                    <asp:BoundField DataField="Module_Name" HeaderText="Module"></asp:BoundField>
                                    <asp:BoundField DataField="Created_By_ID" HeaderText="Created By"></asp:BoundField>
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date"></asp:BoundField>
                                    <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
