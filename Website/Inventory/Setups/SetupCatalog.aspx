<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SetupCatalog.aspx.cs" Inherits="SetupCatalog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <style type="text/css">
        .hideGridColumn {
            display: none;
        }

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

        html body form .hashoo-card input.catalog-numeric-input,
        html body form .hashoo-card input.catalog-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .catalog-date-wrap {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .catalog-date-wrap .hashoo-form-control {
            flex: 1 1 auto;
        }

        .catalog-cal-icon {
            cursor: pointer;
            flex-shrink: 0;
        }

        .catalog-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .catalog-switch input[type="checkbox"] {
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

        .catalog-switch input[type="checkbox"]::after {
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

        .catalog-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .catalog-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .catalog-switch label {
            margin: 0 !important;
            font-weight: 600;
            color: #212529;
            cursor: pointer;
        }

        .catalog-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .catalog-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .catalog-search-row .catalog-search-field {
            flex: 1 1 220px;
            max-width: 360px;
        }

        .catalog-collapsible-header {
            cursor: pointer;
            padding: 10px 0;
            font-weight: 600;
            color: #212529;
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .catalog-grid-wrap,
        html body form .hashoo-table-wrapper.catalog-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.catalog-grid,
        html body form table.hashoo-table.catalog-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.catalog-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.catalog-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 8px 6px !important;
            color: #212529 !important;
        }

        html body form table.catalog-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.catalog-grid input[type="text"],
        html body form table.catalog-grid textarea,
        html body form table.catalog-grid select {
            width: 100% !important;
            max-width: 220px !important;
            padding: 6px 8px !important;
            border: 1px solid #ced4da !important;
            border-radius: 4px !important;
            box-sizing: border-box !important;
        }

        .PnlDesignBranches {
            max-height: 220px;
            overflow-y: auto;
            background: #fff;
            border: 1px solid #ced4da;
            padding: 8px;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Item Catalogue</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <%-- ID is auto-generated; keep for code-behind only --%>
                <asp:TextBox ID="txtCatalogID" runat="server" SkinID="small-textboxNumeric" MaxLength="5"
                    ReadOnly="True" Visible="false"></asp:TextBox>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" Visible="false"><ContentTemplate></ContentTemplate></asp:UpdatePanel>
                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtBranch.ClientID %>">
                            Property <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtBranch" runat="server" CssClass="hashoo-form-control"
                                    Height="100px" TextMode="MultiLine" Rows="3"
                                    placeholder="Select property"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtBranch"
                                    ErrorMessage="Property is required." CssClass="hashoo-validation-error" Display="Dynamic"
                                    EnableClientScript="true"></asp:RequiredFieldValidator>
                                <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                    <asp:CheckBoxList ID="cblBranch" runat="server" DataTextField="Branch_Name"
                                        DataValueField="Branch_ID" AutoPostBack="true" OnTextChanged="cblBranch_TextChanged">
                                    </asp:CheckBoxList>
                                </asp:Panel>
                                <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtBranch"
                                    PopupControlID="PnlCust" Position="Bottom">
                                </asp:PopupControlExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtCatalogTitle.ClientID %>">
                            Catalogue Title <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCatalogTitle" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter catalogue title"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCatalogTitle" ControlToValidate="txtCatalogTitle"
                                    ValidationGroup="Save1" ErrorMessage="Catalogue Title is required." runat="server"
                                    CssClass="hashoo-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtQuotationID.ClientID %>">
                            Quotation Ref. <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtQuotationID" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter quotation ref."></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvQuotationID" ControlToValidate="txtQuotationID"
                                    ValidationGroup="Save1" ErrorMessage="Quotation Ref is required." Display="Dynamic"
                                    runat="server" CssClass="hashoo-validation-error"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= EffectiveDate.ClientID %>">
                            Effective Date <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <div class="catalog-date-wrap">
                                    <asp:TextBox ID="EffectiveDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                        ReadOnly="false" CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                    <asp:Image ID="Image2" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png"
                                        CssClass="catalog-cal-icon" />
                                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                        TargetControlID="EffectiveDate" Format="dd/MM/yyyy" PopupButtonID="Image2">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="EffectiveDate"
                                    ErrorMessage="Effective Date is required." CssClass="hashoo-validation-error"
                                    Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= ValidityTextBox.ClientID %>">
                            Validity Date <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <div class="catalog-date-wrap">
                                    <asp:TextBox ID="ValidityTextBox" runat="server" MaxLength="10" SkinID="small-textbox"
                                        ReadOnly="false" CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png"
                                        CssClass="catalog-cal-icon" />
                                    <ajaxToolkit:CalendarExtender ID="ValidityCalender" CssClass="MyCalendar" runat="server"
                                        TargetControlID="ValidityTextBox" Format="dd/MM/yyyy" PopupButtonID="Image1">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ValidityTextBox"
                                    ErrorMessage="Validity Date is required." CssClass="hashoo-validation-error"
                                    Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= ddlSupplier.ClientID %>">
                            Supplier <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSupplier" runat="server" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvSupplier" ControlToValidate="ddlSupplier" ValidationGroup="Save1"
                                    ErrorMessage="Supplier is required." InitialValue="" runat="server"
                                    CssClass="hashoo-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
                                <%-- <asp:RequiredFieldValidator ID="rfvBankShortName" runat="server" ControlToValidate="txtBankShortName" ErrorMessage="Short Name is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label">&nbsp;</label>
                        <div class="catalog-switch">
                            <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <label for="<%= chkIsActive.ClientID %>">Active</label>
                        </div>
                    </div>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-12">
                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblComments" Text="Comment" runat="server" Visible="true"
                                    CssClass="hashoo-form-label" style="display:block;"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtComments" runat="server" Visible="true" CssClass="hashoo-form-control"
                                    TextMode="MultiLine" Rows="2" placeholder="Enter comment"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                    <ContentTemplate>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <h5 class="hashoo-card-title hashoo-mb-3" style="font-size: 1.1rem;">Catalogue Items</h5>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <div class="hashoo-table-wrapper catalog-grid-wrap">
                            <asp:GridView ID="gvCatalogItemDetail" runat="server" Width="100%"
                                AutoGenerateSelectButton="false" AutoGenerateColumns="false"
                                DataKeyNames="Catalog_Item_Detail_ID" ShowFooter="True" AllowPaging="false"
                                EnableTheming="false" CssClass="hashoo-table table table-hover catalog-grid" GridLines="None"
                                OnRowCommand="gvCatalogItemDetail_RowCommand"
                                OnRowDeleting="gvCatalogItemDetail_RowDeleting"
                                OnRowCancelingEdit="gvCatalogItemDetail_RowCancelingEdit"
                                OnRowEditing="gvCatalogItemDetail_RowEditing"
                                OnRowUpdating="gvCatalogItemDetail_RowUpdating">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <FooterStyle BackColor="#F8F9FA" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:CommandField ShowEditButton="True"></asp:CommandField>
                                    <asp:TemplateField>
                                        <FooterTemplate>
                                            <asp:LinkButton ID="btnAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDel" runat="server" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item / Article Name">
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtitem" runat="server" AutoPostBack="true"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtitem" ServiceMethod="GetItemList"
                                                CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                                MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                                CompletionSetCount="30" OnClientItemSelected="IAmSelectedItemDetail" runat="server"
                                                UseContextKey="True" />
                                            <asp:RequiredFieldValidator ID="rfvItemAdd" runat="server" CssClass="hashoo-validation-error" EnableClientScript="True"
                                                ControlToValidate="txtitem" Display="Dynamic" ErrorMessage="Item is required!"
                                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                            <div id="AutoCompleteMyElement">
                                            </div>
                                            <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <%#Eval("Item_Name")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Description">
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtDescription" ClientIDMode="Static" MaxLength="2000" TextMode="MultiLine"
                                                Rows="1" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Description" runat="server" Width="200px" Style="word-wrap: normal; word-break: break-all;" Text='<%#Eval("Description")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Unit Price">
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtUnitPrice" SkinID="small-textboxNumeric" runat="server" CssClass="catalog-numeric-input"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" ValidChars="0123456789."
                                                FilterMode="ValidChars" TargetControlID="txtUnitPrice" />
                                            <asp:RequiredFieldValidator ID="rfvUnitAdd" runat="server" CssClass="hashoo-validation-error" EnableClientScript="False"
                                                ControlToValidate="txtUnitPrice" Display="Dynamic" ErrorMessage="Unit Price is required!"
                                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <itemtemplate>
                                        <%#String.Format("{0:N}", Eval("Unit_Price"))%>
                         </itemtemplate>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Delivery Lead Time (Days)">
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtDays" SkinID="small-textboxNumeric" MaxLength="3" runat="server" CssClass="catalog-numeric-input"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                                FilterMode="ValidChars" TargetControlID="txtDays" />
                                            <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="hashoo-validation-error" EnableClientScript="False"
                                                ControlToValidate="txtDays" Display="Dynamic" ErrorMessage="Days is required!"
                                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="edittxtDays" SkinID="small-textboxNumeric" MaxLength="3" runat="server" Text='<%#String.Format("{0:###}", Eval("Days"))%>' CssClass="catalog-numeric-input"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                                FilterMode="ValidChars" TargetControlID="edittxtDays" />
                                            <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="hashoo-validation-error" EnableClientScript="False"
                                                ControlToValidate="edittxtDays" Display="Dynamic" ErrorMessage="Days is required!"
                                                EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <itemtemplate>
                                        <%#String.Format("{0:###}", Eval("Days"))%>
                         </itemtemplate>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Deactivation Reason">
                                        <FooterTemplate>
                                            <asp:TextBox ID="DeactivationReason" Checked="true" runat="server"></asp:TextBox>
                                        </FooterTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="DeactivationReasons" runat="server" Text='<%#Eval("DEACTIVATIONREASON")%>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <itemtemplate>
                                    <%#Eval("DEACTIVATIONREASON")%>
                                </itemtemplate>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Active">
                                        <FooterTemplate>
                                            <asp:CheckBox ID="ItemIsActive" Checked="true" SkinID="small-textboxNumeric" MaxLength="3" runat="server" OnCheckedChanged="ItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                        </FooterTemplate>
                                        <EditItemTemplate>
                                            <asp:CheckBox ID="chkItemIsActive" CommandName="Edit" Checked="true" MaxLength="3" runat="server" OnCheckedChanged="chkItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <itemtemplate>
                                        <%#Eval("ItemIsActive")%>
                         </itemtemplate>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div id="Div1">
                    <asp:CollapsiblePanelExtender ID="cepAttachmentDetail" runat="server"
                        CollapseControlID="pnlCollapsible_AttachmentDetailsHeader"
                        Collapsed="True"
                        CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_AttachmentDetailsHeader"
                        ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="AttachmentImg"
                        TargetControlID="pnlCollapsible_AttachmentDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetailsHeader" runat="server" CssClass="catalog-collapsible-header">
                        <asp:Image ID="AttachmentImg" runat="server" ImageAlign="AbsMiddle" />
                        <span>Attachment</span>
                    </asp:Panel>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetails" runat="server">
                        <asp:UpdatePanel ID="asdf" runat="server">
                            <ContentTemplate>
                                <div class="hashoo-table-wrapper catalog-grid-wrap">
                                    <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True"
                                        AllowPaging="false" AutoGenerateColumns="False" EnableTheming="false"
                                        CssClass="hashoo-table table table-hover catalog-grid" GridLines="None"
                                        DataKeyNames="CAT_Attachment_Detail_ID" OnRowDeleting="gvAttachmentDetail_OnRowDeleting"
                                        OnRowCommand="gvAttachmentDetail_RowCommand">
                                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                        <FooterStyle BackColor="#F8F9FA" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <FooterTemplate>
                                                    <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="Attachment"></asp:LinkButton>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnAttachmentDel" CausesValidation="false" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ID">
                                                <ItemTemplate>
                                                    <%#Eval("CAT_Attachment_Detail_ID")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Attachment Type">
                                                <FooterTemplate>
                                                    <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" EnableTheming="false" ValidationGroup="Attachment"
                                                        DataValueField="CAT_Attachment_Type_ID" DataTextField="CAT_Attachment_Type_Name"
                                                        DataSource='<%#fillddlAMRAttachmentType()%>' runat="server" CssClass="hashoo-form-control" />
                                                    <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                        CssClass="hashoo-validation-error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                        Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%# Eval("CAT_Attachment_Type_Name") %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Attachment">
                                                <FooterTemplate>
                                                    <asp:FileUpload ID="fuAttachmentAdd" runat="server" ValidationGroup="Attachment" Width="250px" />
                                                    <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                        CssClass="hashoo-validation-error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                        Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../CatalogAttachment/"+Eval("Attachment")%>'
                                                        Target="_blank">View</asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                            <asp:TemplateField HeaderText="Description">
                                                <EditItemTemplate>
                                                    <asp:TextBox ID="txtAttachmentRefNoEdit" ValidationGroup="Attachment" runat="server" Text='<%# Eval("Attachment_Ref_No") %>'></asp:TextBox>
                                                </EditItemTemplate>
                                                <FooterTemplate>
                                                    <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server" ValidationGroup="Attachment"></asp:TextBox>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <%#Eval("Attachment_Ref_No")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="gvAttachmentDetail" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>

                <div class="catalog-actions hashoo-mt-3">
                    <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save1" Text="Save"
                        CssClass="hashoo-btn hashoo-btn-primary" OnClick="btnSave_Click"></asp:Button>
                    <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset" OnClick="btnReset_Click"
                        CausesValidation="false" CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                </div>
            </div>
        </div>

        <div id="dvCpeTaxTypeSetup" runat="server" class="hashoo-card">
            <div class="hashoo-card-body">
                <asp:Panel ID="pnCpeTaxTypeSetup" runat="server">
                    <div class="catalog-search-row hashoo-mb-4">
                        <div class="catalog-search-field">
                            <label class="hashoo-form-label" for="<%= txtCatalogTitleSearch.ClientID %>">Catalogue Title</label>
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtCatalogTitleSearch" runat="server" CssClass="hashoo-form-control"
                                        placeholder="Search catalogue title"></asp:TextBox>
                                    <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="View" OnClick="btnFind_Click"
                                        CausesValidation="false" CssClass="hashoo-btn hashoo-btn-primary" style="margin-top:10px;"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>

                    <div class="hashoo-table-wrapper catalog-grid-wrap">
                        <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvCatalog" runat="server" AllowPaging="false" DataKeyNames="Catalog_ID"
                                    AutoGenerateColumns="False" AutoGenerateSelectButton="true" EmptyDataText="No Data Found!"
                                    OnSelectedIndexChanged="gvCatalog_SelectedIndexChanged" OnRowDataBound="gvCatalog_RowDataBound"
                                    EnableTheming="false" CssClass="hashoo-table table table-hover catalog-grid" GridLines="None" Width="100%">
                                    <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                    <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                    <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                    <Columns>
                                        <asp:BoundField HeaderText="ID" DataField="Catalog_ID" />
                                        <asp:BoundField HeaderText="Property" DataField="PropertyName" />
                                        <asp:BoundField HeaderText="Catalogue Title" DataField="Catalog_Title" HtmlEncode="false" />
                                        <asp:BoundField HeaderText="Quotation Ref." DataField="Quotation_ID" HtmlEncode="false" />
                                        <asp:BoundField HeaderText="Supplier ID" DataField="Supplier_ID" />
                                        <asp:BoundField HeaderText="Supplier" DataField="Supplier_Name" HtmlEncode="false" />
                                        <asp:BoundField HeaderText="Effective Date" DataField="Effective_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField HeaderText="Validity Date" DataField="Validity_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField HeaderText="Comment" DataField="Comments" />
                                        <asp:BoundField HeaderText="Active" DataField="IsActive" />
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>

    <script language="javascript" type="text/javascript">

        function IAmSelected(source, eventArgs) {
            //ctl00_BodyContentPlaceHolder_txtCOAName
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }

        function IAmSelectedItemDetail(source, eventArgs) {
            //            source._element.value = name[1].trim();
            //source._element.value = source._element.value
            //source._element.value = source._element.value.substring(0, source._element.value.indexOf('--', 0) - 1);
            //source._element.value = source._element.value.substring(source._element.value.indexOf('--', 0) + 3);

            var evalue = eventArgs.get_value();
            var name = source._element.value.split('  ---  ');
            source._element.value = name[1].trim();
            $("#txtDescription").val(name[2].trim());
        }

        <%--   function onclick1(s, e) {
                    var checked_checkboxes = $("[id*=cblBranch] input:checked");
                    var PropertyName = "";
                    checked_checkboxes.each(function () {
                         
                        var text = $(this).closest("td").find("label").html();
                        PropertyName += text + ',';
                         
                    });
                    $("#<%=txtBranch.ClientID%>").val(PropertyName)
                   
                    return false;

                    
                }--%>
    </script>

</asp:Content>
