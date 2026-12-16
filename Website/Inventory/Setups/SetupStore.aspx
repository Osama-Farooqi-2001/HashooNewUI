<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupStore.aspx.cs" Inherits="Inventory_Setups_Setup_Store" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="server">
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

        html body form .hashoo-card input.store-numeric-input,
        html body form .hashoo-card input.store-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .store-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .store-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .store-search-row .store-search-field {
            flex: 1 1 220px;
            max-width: 360px;
        }

        .store-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .store-switch input[type="checkbox"] {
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

        .store-switch input[type="checkbox"]::after {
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

        .store-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .store-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .store-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
        }

        .store-grid-wrap,
        html body form .hashoo-table-wrapper.store-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.store-grid,
        html body form table.hashoo-table.store-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.store-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.store-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.store-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        .PnlDesignCategory {
            max-height: 220px;
            overflow-y: auto;
            background: #fff;
            border: 1px solid #ced4da;
            padding: 8px;
        }

        .store-unused-fields {
            display: none !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Store</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtWarehouse" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="store-unused-fields" aria-hidden="true">
                            <asp:TextBox ID="txtCategoryValues" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <%-- ID is auto-generated; keep for code-behind only --%>
                        <asp:TextBox ID="txtWarehouseID" SkinID="small-textboxNumeric" ReadOnly="true"
                            runat="server" MaxLength="5" Visible="false"></asp:TextBox>
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server" Visible="false"><ContentTemplate></ContentTemplate></asp:UpdatePanel>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCategory1.ClientID %>">
                                    Over Group Category <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtCategory1" runat="server" CssClass="hashoo-form-control"
                                            TextMode="MultiLine" Rows="2" Height="50px" placeholder="Select category"></asp:TextBox>
                                        <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignCategory">
                                            <asp:CheckBoxList ID="cblCategoryList" runat="server" DataTextField="Category_Name"
                                                DataValueField="Category_ID" AutoPostBack="true"
                                                OnTextChanged="cblCategoryList_TextChanged">
                                            </asp:CheckBoxList>
                                        </asp:Panel>
                                        <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCategory1"
                                            PopupControlID="PnlCust" Position="Bottom">
                                        </asp:PopupControlExtender>
                                        <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="txtCategory1"
                                            ValidationGroup="Save" ErrorMessage="Over Group Category is required."
                                            CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">
                                    Property <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlProperty" runat="server" EnableTheming="false"
                                            CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty"
                                            InitialValue="0" ErrorMessage="Property is required." CssClass="hashoo-validation-error"
                                            Display="Dynamic" EnableClientScript="false" ValidationGroup="Save">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtWarehouseName.ClientID %>">
                                    Store Name <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtWarehouseName" runat="server" MaxLength="100"
                                            CssClass="hashoo-form-control" placeholder="Enter store name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" ControlToValidate="txtWarehouseName"
                                            ValidationGroup="Save" ErrorMessage="Store Name is required."
                                            CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress1.ClientID %>">
                                    Address1 <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtAddress1" runat="server" MaxLength="35"
                                            CssClass="hashoo-form-control" placeholder="Enter address 1"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress1"
                                            ValidationGroup="Save" ErrorMessage="Address 1 is required."
                                            CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress2.ClientID %>">Address2</label>
                                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtAddress2" runat="server" MaxLength="35"
                                            CssClass="hashoo-form-control" placeholder="Enter address 2"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress3.ClientID %>">Address3</label>
                                <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtAddress3" runat="server" MaxLength="35"
                                            CssClass="hashoo-form-control" placeholder="Enter address 3"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtPhone.ClientID %>">Phone No.</label>
                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPhone" runat="server" MaxLength="30"
                                            CssClass="hashoo-form-control store-numeric-input" placeholder="Enter phone number"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhone"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFax.ClientID %>">Fax No.</label>
                                <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtFax" runat="server" MaxLength="30"
                                            CssClass="hashoo-form-control store-numeric-input" placeholder="Enter fax number"></asp:TextBox>
                                        <asp:FilteredTextBoxExtender ID="fteFax" runat="server" TargetControlID="txtFax"
                                            FilterType="Numbers">
                                        </asp:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">&nbsp;</label>
                                <div class="store-switch">
                                    <asp:CheckBox ID="chkbx_IsActive" runat="server" Checked="true" />
                                    <label for="<%= chkbx_IsActive.ClientID %>">Active</label>
                                </div>
                            </div>
                        </div>

                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupWarehouse" runat="server" CssClass="hashoo-validation-error"
                                    ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <div class="store-actions hashoo-mb-3">
                            <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save"
                                OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click"
                                CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="store-search-row hashoo-mb-4">
                            <div class="store-search-field">
                                <label class="hashoo-form-label" for="<%= txtFind.ClientID %>">Store Name</label>
                                <asp:TextBox ID="txtFind" runat="server" CssClass="hashoo-form-control" MaxLength="50"
                                    placeholder="Search store name"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View" OnClick="btnFind_Click"
                                CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                        </div>

                        <div class="hashoo-table-wrapper store-grid-wrap">
                            <asp:GridView ID="GridView1" DataKeyNames="ID"
                                OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
                                AutoGenerateColumns="false" AutoGenerateSelectButton="True"
                                EmptyDataText="No Data Found!" runat="server" Width="100%"
                                EnableTheming="false" CssClass="hashoo-table table table-hover store-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Warehouse_Name" HeaderText="Store Name" HtmlEncode="false" />
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" HtmlEncode="false" />
                                    <asp:BoundField DataField="Address1" HeaderText="Address1" HtmlEncode="false" />
                                    <asp:BoundField DataField="Address2" HeaderText="Address2" HtmlEncode="false" />
                                    <asp:BoundField DataField="Address3" HeaderText="Address3" HtmlEncode="false" />
                                    <asp:BoundField DataField="Phone_No" HeaderText="Phone No." />
                                    <asp:BoundField DataField="Fax_No" HeaderText="Fax No." />
                                    <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Make_Id" HeaderText="Created By" />
                                    <asp:BoundField DataField="Make_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Edit_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Edit_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="IsActive" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
