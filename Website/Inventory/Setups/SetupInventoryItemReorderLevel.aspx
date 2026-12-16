<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupInventoryItemReorderLevel.aspx.cs" Inherits="SetupInventoryItemReorderLevel" %>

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

        .irl-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .irl-collapsible-header {
            cursor: pointer;
            padding: 10px 0;
            font-weight: 600;
            color: #212529;
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .irl-grid-scroll {
            max-height: 500px;
            overflow-y: auto;
        }

        .irl-grid-wrap,
        html body form .hashoo-table-wrapper.irl-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.irl-grid,
        html body form table.hashoo-table.irl-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.irl-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.irl-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 8px 6px !important;
            color: #212529 !important;
        }

        html body form table.irl-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.irl-grid input[type="text"] {
            width: 100% !important;
            max-width: 120px !important;
            padding: 6px 8px !important;
            border: 1px solid #ced4da !important;
            border-radius: 4px !important;
            box-sizing: border-box !important;
            text-align: left !important;
        }

        .irl-unused-fields {
            display: none !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Item Stock Level Setup</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblerror" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" runat="server" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" Enabled="true" EnableTheming="false" CssClass="hashoo-form-control"> </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvProperty" runat="server" CssClass="hashoo-validation-error" InitialValue="-1" ValidationGroup="Save" ErrorMessage="Property is required." ControlToValidate="ddlProperty" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= ddlItemGroup.ClientID %>">
                            Item Group <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlItemGroup" OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged"
                                    AutoPostBack="true" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvItemGroup" runat="server" InitialValue="-1"
                                    CssClass="hashoo-validation-error" ValidationGroup="Save"
                                    ErrorMessage="Item Group  is required." ControlToValidate="ddlItemGroup"
                                    Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="irl-unused-fields" aria-hidden="true">
                    <label class="hashoo-form-label">Status</label>
                    <asp:DropDownList ID="ddlStatus" Visible="false" runat="server" EnableTheming="false"
                        CssClass="hashoo-form-control">
                        <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                        <asp:ListItem Text="InActive" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="irl-actions hashoo-mb-3">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" ValidationGroup="Save"
                                CssClass="hashoo-btn hashoo-btn-primary" Text="View"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemDetails" runat="server"
                    CollapseControlID="pnlCollapsible_ItemDetails"
                    ExpandControlID="pnlCollapsible_ItemDetails" TargetControlID="pnlItemDetails"
                    ImageControlID="pnlCollapsible_ItemDetails_Image1" Enabled="true" ExpandDirection="Vertical"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>

                <asp:Panel ID="pnlCollapsible_ItemDetails" runat="server" CssClass="irl-collapsible-header">
                    <asp:Image ID="pnlCollapsible_ItemDetails_Image1" runat="server" ImageAlign="AbsMiddle" />
                    <span>Item/Article Detail</span>
                </asp:Panel>

                <asp:Panel ID="pnlItemDetails" runat="server">
                    <div class="hashoo-table-wrapper irl-grid-wrap hashoo-mb-4">
                        <asp:UpdatePanel ID="udp1233" runat="server">
                            <ContentTemplate>
                                <div class="irl-grid-scroll">
                                    <asp:GridView ID="gvItemDetail" runat="server" Width="100%" AutoGenerateColumns="false"
                                        EnableTheming="false" CssClass="hashoo-table table table-hover irl-grid"
                                        GridLines="None" EmptyDataText="No Data Found!">
                                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.No.">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSerialNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item/Article Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemName" runat="server" Text='<%#Eval("Item_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="UoM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUoM" runat="server" Text='<%#Eval("Measurement_Type")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Minimum Level">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtMinimuLevel" runat="server" Text='<%# Eval(String.Format("{0:0.##}","Minimum_Level")) %>' SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvMinimuLevel" ValidationGroup="Save" runat="server"
                                                        ControlToValidate="txtMinimuLevel" CssClass="hashoo-validation-error"
                                                        ErrorMessage="Minimum Level is required!">*</asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtMinimuLevel" runat="server" TargetControlID="txtMinimuLevel"
                                                        FilterType="Custom" ValidChars=".0123456789" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Reorder Level">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtReorderLevel" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Reorder_Level"))%>' SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvReorderLevel" ValidationGroup="Save" runat="server"
                                                        ControlToValidate="txtReorderLevel" CssClass="hashoo-validation-error"
                                                        ErrorMessage="Reorder Level is required!">*</asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="fteReorderLevel" runat="server" TargetControlID="txtReorderLevel"
                                                        FilterType="Custom" ValidChars=".0123456789" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Maximum Level">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtMaximumLevel" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Maximum_Level"))%>' SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvMaximumLevel" ValidationGroup="Save" runat="server"
                                                        ControlToValidate="txtMaximumLevel" CssClass="hashoo-validation-error"
                                                        ErrorMessage="Minimum Level is required!">*</asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtMaximumLevel" runat="server" TargetControlID="txtMaximumLevel"
                                                        FilterType="Custom" ValidChars=".0123456789" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <div class="irl-actions">
                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" OnClick="btnSave_Click"
                                    ValidationGroup="Save" Visible="false" CssClass="hashoo-btn hashoo-btn-primary"
                                    Text="   Save   "></asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
