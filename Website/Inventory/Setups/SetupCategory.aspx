<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupCategory.aspx.vb" Inherits="WebInventory_SetupCategory" %>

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

        .cat-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .cat-view-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
            margin-bottom: 1rem;
        }

        .cat-view-row .cat-view-field {
            flex: 1 1 240px;
            max-width: 420px;
        }

        .cat-grid-wrap,
        html body form .hashoo-table-wrapper.cat-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.cat-grid,
        html body form table.hashoo-table.cat-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.cat-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.cat-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 8px 6px !important;
            color: #212529 !important;
        }

        html body form table.cat-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.cat-grid input[type="text"] {
            width: 100% !important;
            max-width: 220px !important;
            padding: 6px 8px !important;
            border: 1px solid #ced4da !important;
            border-radius: 4px !important;
            box-sizing: border-box !important;
        }

        .cat-unused-fields {
            display: none !important;
        }

        .cat-collapsible-header {
            cursor: pointer;
            padding: 10px 0;
            font-weight: 600;
            color: #212529;
            display: flex;
            align-items: center;
            gap: 8px;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Category</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtSetupCategory" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlRootCategoryID.ClientID %>">Parent Category</label>
                                <asp:DropDownList ID="ddlRootCategoryID" runat="server" AutoPostBack="true"
                                    EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:Button ID="btnFilter" runat="server" Text="Filter" Visible="false"
                                    CssClass="hashoo-btn hashoo-btn-secondary" />
                            </div>
                        </div>

                        <div class="cat-unused-fields" aria-hidden="true">
                            <asp:TextBox ID="txtCategoryID" SkinID="small-textboxNumeric" runat="server" ReadOnly="true"
                                Visible="false"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revCategoryID" runat="server" CssClass="hashoo-validation-error"
                                ValidationExpression="\d+" ErrorMessage="Only Numeric values allowed." ControlToValidate="txtCategoryID"
                                EnableClientScript="False">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvCategoryID" runat="server" CssClass="hashoo-validation-error"
                                ErrorMessage="Category ID is required." ControlToValidate="txtCategoryID"
                                EnableClientScript="False">*</asp:RequiredFieldValidator>
                            <asp:TextBox ID="txtCategoryName" runat="server" Visible="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCategoryName" runat="server" CssClass="hashoo-validation-error"
                                ErrorMessage="Category Name is required." ControlToValidate="txtCategoryName"
                                EnableClientScript="False">*</asp:RequiredFieldValidator>
                            <%--<asp:TextBox ID="txtCategoryCode" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCategoryCode" FilterType="Numbers" />--%>
                            <asp:TextBox ID="txtCOAID" runat="server" Visible="false"></asp:TextBox>
                        </div>

                        <asp:ValidationSummary ID="vsSetupCategory" runat="server" CssClass="hashoo-validation-error"
                            ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>

                        <div class="hashoo-table-wrapper cat-grid-wrap hashoo-mb-4">
                            <asp:GridView ID="gvRows" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                OnRowCommand="gvRows_RowCommand" EnableTheming="false" Width="100%"
                                CssClass="hashoo-table table table-hover cat-grid" GridLines="None"
                                EmptyDataText="No Data Found!">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <FooterStyle BackColor="#F8F9FA" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField>
                                        <FooterTemplate>
                                            <asp:Button ID="btn" runat="server" Text="Add" CommandName="Add"
                                                CssClass="hashoo-btn hashoo-btn-primary" />
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCategoryID" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_ID").ToString()), String.Empty, Eval("Category_ID")) %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblCategoryIDFooter" runat="server" Visible="false"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblID" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Action").ToString()), String.Empty, Eval("Action")) %>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:Label ID="lblIDFooter" runat="server"></asp:Label>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Category Code">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCategoryCode" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_Code").ToString()), String.Empty, Eval("Category_Code")) %>' ReadOnly="true"></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtCategoryCodeFooter" runat="server" ReadOnly="true"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Category Name">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCategoryName" runat="server" Text='<%# If(String.IsNullOrEmpty(Eval("Category_Name").ToString()), String.Empty, Eval("Category_Name")) %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtCategoryNameFooter" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="COA Inventory Code">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOAID" runat="server" Text='<%#If(String.IsNullOrEmpty(Eval("COA_ID").ToString()), String.Empty, Eval("COA_ID")) %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtCOAIDFooter" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="COA Expense Code">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCOAEXPENSEID" runat="server" Text='<%#If(String.IsNullOrEmpty(Eval("COAEXPENSE_ID").ToString()), String.Empty, Eval("COAEXPENSE_ID")) %>'></asp:TextBox>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtCOAEXPENSEIDFooter" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="cat-actions">
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save"
                                CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"
                                CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <div class="cat-unused-fields" aria-hidden="true">
            <asp:Button ID="btnExport" Visible="false" runat="server" Text="Export"></asp:Button>
            <asp:Button ID="btnImport" Visible="false" runat="server" Text="Import"></asp:Button>
            <asp:FileUpload ID="fuCategory" runat="server" Visible="false" />
            <asp:HyperLink ID="HyperLink1" Visible="false" NavigateUrl="../InventoryCategoryDocs/ExcelFormat.xlsx"
                Style="width: 25px; height: auto;" runat="server">Import Excel Template</asp:HyperLink>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories"
                            ExpandControlID="pnlCollapsible_signatories" TargetControlID="pnlSignatories"
                            ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical"
                            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                        </ajaxToolkit:CollapsiblePanelExtender>

                        <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="cat-collapsible-header">
                            <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                            <span>View</span>
                        </asp:Panel>

                        <asp:Panel ID="pnlSignatories" runat="server">
                            <div class="cat-view-row">
                                <div class="cat-view-field">
                                    <label class="hashoo-form-label" for="<%= FirstLevelCategory.ClientID %>">Category</label>
                                    <asp:DropDownList ID="FirstLevelCategory" runat="server" AutoPostBack="true"
                                        EnableTheming="false" CssClass="hashoo-form-control">
                                    </asp:DropDownList>
                                </div>
                                <asp:Button ID="btnView" AccessKey="F" runat="server" Text="View" OnClick="btnView_Click"
                                    CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            </div>

                            <div class="hashoo-table-wrapper cat-grid-wrap">
                                <asp:GridView ID="GridView1" DataKeyNames="Category_ID" AutoGenerateColumns="False"
                                    EmptyDataText="No Data Found!" runat="server" EnableTheming="false" Width="100%"
                                    CssClass="hashoo-table table table-hover cat-grid" GridLines="None">
                                    <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Left" />
                                    <Columns>
                                        <asp:BoundField DataField="Category_ID" HeaderText="ID" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="Category_Code" HeaderText="Category Code" ItemStyle-HorizontalAlign="Center" />
                                        <asp:TemplateField HeaderText="Category Name">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="spaces" Width='<%#cstr((Eval("Depth")-1)*50)%>' Text=""></asp:Label><div
                                                    style="border-left: solid 1px #326597; display: inline;">
                                                    &nbsp;</div>
                                                <asp:Label ID="lblCategoryName" runat="server" Text='<%# Eval("Category_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:BoundField DataField="Depth" HeaderText="Level" />--%>
                                        <asp:BoundField DataField="COA_ID" HeaderText="COA Inventory Code" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="COA_Expense_ID" HeaderText="COA Expense Code" ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>
