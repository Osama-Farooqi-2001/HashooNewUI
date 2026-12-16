<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupMeasurment.aspx.vb" Inherits="Inventory_Setups_SetupMeasurment" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder {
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

        html body form .hashoo-card input.uom-numeric-input,
        html body form .hashoo-card input.uom-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .uom-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .uom-grid-wrap,
        html body form .hashoo-table-wrapper.uom-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.uom-grid,
        html body form table.hashoo-table.uom-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.uom-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.uom-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.uom-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Units of Measurement</h4>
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

                        <%-- ID is auto-generated; keep for code-behind only --%>
                        <asp:TextBox ID="txtMeasurmentTypeID" SkinID="small-textboxNumeric" runat="server" Visible="false" ReadOnly="true"></asp:TextBox>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible="false"><ContentTemplate></ContentTemplate></asp:UpdatePanel>
                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMeasurmentName.ClientID %>">
                                    Measurement Type <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="AjaxPanelCode" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMeasurmentName" runat="server" CssClass="hashoo-form-control"
                                            placeholder="Enter measurement type"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvMeasurmentName" runat="server"
                                            ErrorMessage="Measurment Name is required!" Display="Dynamic"
                                            CssClass="hashoo-validation-error" ControlToValidate="txtMeasurmentName"
                                            EnableClientScript="false" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtOrderName.ClientID %>">Order Name</label>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtOrderName" runat="server" CssClass="hashoo-form-control"
                                            placeholder="Enter order name"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlBaseUnits.ClientID %>">Base Unit</label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlBaseUnits" runat="server" EnableTheming="false"
                                            CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCOQ.ClientID %>">Consists Of Qty</label>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtCOQ" SkinID="small-textboxNumeric" runat="server"
                                            CssClass="hashoo-form-control uom-numeric-input" placeholder="Enter quantity"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftbCOQ" runat="server" TargetControlID="txtCOQ"
                                            ValidChars=".1234567890"></asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="uom-actions">
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save"
                                CssClass="hashoo-btn hashoo-btn-primary" Text="Save"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server"
                                CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper uom-grid-wrap">
                            <asp:GridView ID="gvMeasurment" GridLines="None" DataKeyNames="Measurment_Type_ID"
                                AutoGenerateColumns="False" AutoGenerateSelectButton="True"
                                EmptyDataText="No Data Found!" runat="server" Width="100%" EnableTheming="false"
                                CssClass="hashoo-table table table-hover uom-grid">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Measurment_Type_ID" HeaderText="ID" />
                                    <asp:BoundField DataField="Measurment_Type_Name" HeaderText="Measurement Type" />
                                    <asp:BoundField DataField="Order_Name" HeaderText="Order Name" />
                                    <asp:BoundField DataField="Base_Unit" HeaderText="Base Unit ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Base_Unit_Name" HeaderText="Base Unit" />
                                    <asp:BoundField DataField="Consists_of_Qty" HeaderText="Consists Of Qty" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
