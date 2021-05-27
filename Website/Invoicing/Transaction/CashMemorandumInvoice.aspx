<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CashMemorandumInvoice.aspx.cs" Inherits="CashMemorandumInvoice" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <%--<p>Sales Tax Invoice</p>--%>
        <p>Cash Memorandum Invoice</p>
    </div>


    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

    <div class="tbl-content" style="padding: 0px;">
        <table class="tbl-content-cms">

            <%-- <div id="divMaster">
            <table id="tblPrepare" runat="server" align="center" class="tbl-content" style="top: 0px">--%>
            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel1305" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hdnRoutingID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hdnRoutingSentTo" runat="server"></asp:HiddenField>

                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <%--<td class="tdRight" style="width: 15%">Sales Tax Invoice ID
                </td>--%>
                <td class="tdRight" style="width: 15%">Cash Memo Invoice ID
                </td>
                <td class="tdLeft" style="width: 35%">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="True"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                Enabled="False" ControlToValidate="txtTransactionID" Display="Dynamic" ErrorMessage="Transaction ID is required!">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <%--<td style="width: 15%;" class="tdRight">Invoice Date <span class="error">*</span>
                </td>--%>
                <td style="width: 15%;" class="tdRight">Cash Memo Date <span class="error">*</span>
                </td>
                <td style="width: 35%;" class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTransactionDate" runat="server" SkinID="small-textbox" ReadOnly="true"
                                MaxLength="10"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revTransactionDate" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                ErrorMessage="Transaction Date is required as dd/mm/yyyy!" EnableViewState="False"
                                Display="Dynamic" ControlToValidate="txtTransactionDate" >*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvTransactionDate" runat="server" CssClass="error"
                                ErrorMessage="Date is required!" EnableViewState="False" Display="Dynamic" ControlToValidate="txtTransactionDate"
                                >*</asp:RequiredFieldValidator>
                            <%--<asp:Image ID="imgTransactionDate" runat="server"  ImageUrl="~/App_Themes/Main/img/calender.png" />
                            <asp:CalendarExtender ID="ceTransactionDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtTransactionDate" Format="dd/MM/yyyy" PopupButtonID="imgTransactionDate" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Supplier  <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSupplier" runat="server" OnTextChanged="txtSupplier_TextChanged" AutoPostBack="True">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvsupplier" runat="server" CssClass="error" ErrorMessage="Supplier is required."
                                EnableViewState="False" Display="Dynamic" ControlToValidate="txtSupplier">*</asp:RequiredFieldValidator>
                            <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetSuppliers"
                                TargetControlID="txtSupplier" CompletionListElementID="Div" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplier">
                            </asp:AutoCompleteExtender>
                            <div id="Div">
                            </div>
                            <asp:HiddenField ID="hdnSupplier" runat="server"></asp:HiddenField>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">PO ID <span class="error">*</span>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPOID" runat="server" AutoPostBack="True">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvPOID" runat="server" CssClass="error" ErrorMessage="Customer is required."
                                EnableViewState="False" Display="Dynamic" ControlToValidate="txtPOID" >*</asp:RequiredFieldValidator>
                            <asp:AutoCompleteExtender ID="acePOID" runat="server" ServiceMethod="GetPOS"
                                TargetControlID="txtPOID" CompletionListElementID="Div2" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedPO">
                            </asp:AutoCompleteExtender>
                            <div id="Div2">
                            </div>
                            <asp:HiddenField ID="hdnPOID" runat="server"></asp:HiddenField>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">HO/Property
                </td>
                <td>
                    <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                    <div style="display: none">
                        <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                    </div>
                </td>
                <td class="tdRight">Department
                </td>
                <td class="tdLeft">
                    <asp:Label ID="lblDepartment" runat="server"> </asp:Label>
                    <div style="display: none">
                        <asp:Label ID="lblDepartmentID" runat="server"> </asp:Label>
                    </div>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Ref No.
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel24001" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtRefNo" runat="server"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">
                    <asp:Label ID="lblStatus" runat="server" CssClass="ThemeStandardFont"> Status <span class="error">*</span> </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                                <asp:ListItem Text="In Active" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                EnableViewState="False" Display="Dynamic" ControlToValidate="ddlStatus">*</asp:RequiredFieldValidator>
                            <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="display:none">
                <td class="tdRight">Comment
                </td>
                <td class="tdLeft" colspan="3">
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtComment" runat="server" Width="700px"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr>
                <td>
                    <%-- <td class="tdRight">
                        Payment Due Days <span class="error">*</span>
                    </td>--%>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel350000" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPaymentDueDuration" runat="server" Text="0" Visible="false" SkinID="small-textboxNumeric"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftbPaymentDueDuration" TargetControlID="txtPaymentDueDuration"
                                    runat="server" ValidChars="123456789.0">
                                </asp:FilteredTextBoxExtender>
                                <asp:RequiredFieldValidator ID="rfvPaymentDueDuration" runat="server" CssClass="error"
                                    ErrorMessage="Due Days are required!" Display="Dynamic" ControlToValidate="txtPaymentDueDuration"
                                    EnableViewState="False" >*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revPaymentDueDuration" runat="server" CssClass="error"
                                    ErrorMessage="Only numeric value is allowed in Due Days!" Display="Dynamic" ControlToValidate="txtPaymentDueDuration"
                                    EnableViewState="False" ValidationExpression="^[-+]?\d+(\.\d+)?$">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </td>
            </tr>
        </table>
        <%--</div>--%>
        <%--<div style="position: relative; width: auto; left: 0px;">
            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvSalesTaxInvoiceSourceDetail" runat="server" ShowFooter="True"
                        OnRowDeleting="gvSalesTaxInvoiceSourceDetail_RowDeleting" OnRowCommand="gvSalesTaxInvoiceSourceDetail_RowCommand"
                        DataKeyNames="Sales_Tax_Invoice_Source_Detail_ID" AutoGenerateSelectButton="false"
                        AutoGenerateColumns="false" Width="100%">
                        <Columns>
                            <asp:TemplateField>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnSalesTaxInvoiceSourceDetailAdd" Text="Add" runat="server"
                                        CommandName="Add"></asp:LinkButton>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Eval("Sales_Tax_Invoice_Source_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="PO ID">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtSourceRefIDAdd" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSourceRefIDAdd" runat="server" EnableViewState="False"
                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtSourceRefIDAdd"
                                        Display="Dynamic" ErrorMessage="Issue ID is required!" Enabled="False" ValidationGroup="source">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSourceRef" CssClass="label" runat="server" Text='<%#Eval("Source_Ref_ID")%>'
                                        OnClick="lbtnSourceRef_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RN ID">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnReceiptID" CssClass="label" runat="server" Text='<%#Eval("Receipt_ID")%>'
                                        OnClick="lbtnReceiptID_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <br />
        <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="true"
            DataKeyNames="Sales_Tax_Invoice_Attachment_Detail_ID" AutoGenerateColumns="false" AutoGenerateSelectButton="false">
            <Columns>
                
                <asp:TemplateField HeaderText="ID">
                    <ItemTemplate>
                        <%#Eval("Sales_Tax_Invoice_Attachment_Detail_ID")%>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Attachment">
                    <FooterTemplate>
                        <asp:FileUpload ID="fuAttachmentAdd" runat="server" CssClass="textBoxLeftSmall" Width="250px" />
                        <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                            CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                            Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../SalesTaxInvoiceAttachment/" + Eval("Attachment")%>'
                            Target="_blank">View</asp:HyperLink>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>

                <asp:TemplateField>
                    <FooterTemplate>
                        <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                    </FooterTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="btnAttachmentDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>--%>
        <br />
        <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td align="center">
                    <asp:Button ID="btnAddItem" AccessKey="I" runat="server" CssClass="Button" OnClick="btnAddItem_Click" Text="Load Item"></asp:Button>
                </td>
            </tr>
        </table>

        <div id="dvCpeExtender1" runat="server">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemdetail" runat="server" CollapseControlID="pnAddtionalHeaderItemDetail"
                ExpandControlID="pnAddtionalHeaderItemDetail" TargetControlID="pnAdditional1ItemDetail"
                ImageControlID="imgAdditional1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnAddtionalHeaderItemDetail" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAdditional1" runat="server" ImageAlign="AbsMiddle" />
                    Item Detail
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditional1ItemDetail" runat="server">
                <table width="100%">
                    <tr>
                        <td colspan="5"><%-- align="center"  style="width: 100%"--%>
                            <%--<div class="scroll">--%>
                            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvSalesTaxInvoiceItemDetail" runat="server" Width="100%" ShowFooter="false"
                                        AutoGenerateSelectButton="false"
                                        AutoGenerateColumns="false" OnRowCommand="gvSalesTaxInvoiceItemDetail_RowCommand">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item ID">
                                                <ItemTemplate>
                                                    <%# Eval("Item_ID")  %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item Name">
                                                <ItemTemplate>
                                                    <%#Eval("Item_Name")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescriptionEdit" runat="server" Text='<%#Eval("Description")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Quantity">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# Eval("Quantity", "{0:F2}")%>' SkinID="small-textboxNumeric"></asp:TextBox>
                                                    <%#Eval("Measurement_Type")%>
                                                    <asp:FilteredTextBoxExtender ID="ftbQuantityEdit" runat="server" ValidChars="0123456789."
                                                        TargetControlID="txtQuantityEdit" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Unit Price">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtUnitAmountEdit" runat="server" Text='<%# Eval("Unit_Amount", "{0:F2}")%>' SkinID="small-textboxNumeric"></asp:TextBox>
                                                    <asp:FilteredTextBoxExtender ID="ftbUnitAmountEdit" runat="server" ValidChars="0123456789."
                                                        TargetControlID="txtUnitAmountEdit" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Amount">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "Total_Amount"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <%--</div>--%>
                        </td>
                    </tr>
                    <%--<tr>
                        <td class="tdLeft" style="width: 20%">
                            <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="BtnLoadService" runat="server"  Text="Load Service"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>--%>
                </table>
                <table style="width: 100%; display:none">
                    <tr>
                        <%--<td class="tdRight" style="width: 248px">Gross Value</td>--%>
                        <td class="tdRight" style="width: 248px">Value Excluding Sales Tax </td>
                        <td class="tdLeft" style="width: 161px">
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtGrossValue" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <%--<td class="tdRight">Total Sales Tax</td>--%>
                        <td class="tdRight">Sales Tax </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTotSaleTax" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>
                    </tr>
                    <tr>
                        <%--<td class="tdRight">Total Sales Tax</td>--%>
                        <td class="tdRight">Value including Sales Tax </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTaxIncAmount" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>
                    </tr>
                    <tr style="display: none">
                        <%--<td class="tdRight">Total Other Tax</td>--%>
                        <td class="tdRight">MSC Amount</td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel666" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtOtherTax" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>
                    </tr>
                    <tr style="display: none">
                        <%--<td class="tdRight">Total Amount</td>--%>
                        <td class="tdRight">Amount (after MSC deduction)</td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel6666" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTotalAmount" runat="server" SkinID="small-textboxNumeric" ReadOnly="True">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Currency
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel13052" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlCurrency" SkinID="WithOutJquery" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Sale Tax Withhold Amount
                        </td>

                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSTax_Wth_Holding_Amonunt" runat="server" SkinID="small-textboxNumeric" ReadOnly="True">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Sales Tax Withhold %
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSTax_Wth_Holding_Tax" runat="server" SkinID="small-textboxNumeric">0</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbSTax_Wth_Holding_Tax" runat="server" TargetControlID="txtSTax_Wth_Holding_Tax" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>
                        <td class="tdRight">Income Tax Withhold Amount
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtWhtHoldingAmount" runat="server" SkinID="small-textboxNumeric" ReadOnly="True">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Income Tax Withhold %
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtWhtHoldingTax" runat="server" SkinID="small-textboxNumeric">0</asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbWhtHoldingTax" runat="server" TargetControlID="txtWhtHoldingTax" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <%--<td class="tdRight">Net Payable Value (After WH Tax)
                        </td>--%>
                        <td class="tdRight">Net Payable
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtNetPayableValue" runat="server" SkinID="small-textboxNumeric" ReadOnly="True">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" colspan="3"></td>
                    </tr>

                </table>
                <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanel5555" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnCalculateTotalSaleAmount" runat="server" CausesValidation="false" Width="120px" Visible="true" OnClick="btnCalculateTotalSaleAmount_Click" Text="Calculate Amount"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div id="dvCpeCost" visible="false" runat="server">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpePO" runat="server" CollapseControlID="pnlCollapsible_PO"
                ExpandControlID="pnlCollapsible_PO" TargetControlID="pnlPO" ImageControlID="imgPo"
                Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnlCollapsible_PO" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgPo" runat="server" ImageAlign="AbsMiddle" />
                    Payment Detail
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlPO" runat="server" CssClass="tbl-content-cms">
                <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvPaymentTermsDetail" runat="server"
                            EmptyDataText="No Payment Term Found!" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" Width="100%" CssClass="tdCenter" SkinID="WithOutPaging">
                            <Columns>
                                <asp:BoundField DataField="Payment_Term_Name" HeaderText="Payment Term Name" />
                                <asp:BoundField DataField="Payment_Due_Date" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Payment Due Date" />
                                <asp:BoundField DataField="Payment_Due_Days" HeaderText="Payment Due Days" />
                                <asp:BoundField DataField="Payment_Percentage" HeaderText="Payment Percentage" />


                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>
        </div>


        <div id="dvCpeExtender5" runat="server">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnAddtionalHeaderSignatories1"
                ExpandControlID="pnAddtionalHeaderSignatories1" TargetControlID="pnAdditionalSignatories"
                ImageControlID="imgAdditional4" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnAddtionalHeaderSignatories1" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAdditional4" runat="server" ImageAlign="AbsMiddle" />
                    Approval
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditionalSignatories" runat="server">
                <table class="tbl-content-cms" width="100%">

                    <tr>
                        <td class="tdRight" style="width: 234px">Prepared By
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlPreparedBy" EnableTheming="false" CssClass="DropDown" Style="width: 200px !important"
                                        runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" EnableViewState="False"
                                        CssClass="error" Display="Dynamic" ErrorMessage="Prepared By is required!" ControlToValidate="ddlPreparedBy">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtPreparedDate" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error"
                                        ErrorMessage="Prepared date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtPreparedDate"
                                        EnableViewState="False">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td class="tdRight">Modified By
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlModifiedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtModifiedDate" runat="server"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <%--<td class="tdRight">Received By Supplier
                        </td>--%>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel25111" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtReceivedByCustomer" runat="server" Visible="false" Style="width: 187px !important"></asp:TextBox>
                                    <asp:TextBox ID="txtReceivedDateCustomer" SkinID="small-textbox" Visible="false" runat="server"></asp:TextBox>
                                    <asp:Image ID="imgReceivedDateCustomer" runat="server" Visible="false" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                    <asp:RegularExpressionValidator ID="revReceivedDateCustomer" runat="server" ControlToValidate="txtReceivedDateCustomer"
                                        CssClass="error" Display="Dynamic" EnableViewState="False" ErrorMessage="Received Date is required as dd/mm/yyyy!"
                                        ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                    <ajaxToolkit:CalendarExtender ID="ceReceivedDateCustomer" CssClass="MyCalendar" runat="server" Enabled="false"
                                        TargetControlID="txtReceivedDateCustomer" Format="dd/MM/yyyy" PopupButtonID="imgReceivedDateCustomer">
                                    </ajaxToolkit:CalendarExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div id="dvCpeExtender3" runat="server">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeRouting" runat="server" CollapseControlID="pnAddtionalHeaderRouting"
                ExpandControlID="pnAddtionalHeaderRouting" TargetControlID="pnAdditionalRouting"
                ImageControlID="imgAdditional" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnAddtionalHeaderRouting" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAdditional" runat="server" ImageAlign="AbsMiddle" />
                    Routing
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditionalRouting" runat="server">
                <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td class="tdRight" style="width: 232px">
                            <asp:Label ID="lblSendTo" runat="server" ForeColor="Black" Visible="false">Send To</asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSendTo" runat="server" Visible="false"></asp:TextBox>
                                    <asp:AutoCompleteExtender ID="aceAB" TargetControlID="txtSendTo" ServiceMethod="GetEmployee"
                                        CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0" EnableCaching="True"
                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="1000"
                                        OnClientItemSelected="IAmSelectedSendTo" runat="server" UseContextKey="True">
                                    </asp:AutoCompleteExtender>
                                    <div id="AutoCompleteMyElement2">
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            <%--Comment--%>
                            <asp:Label ID="lblsendcomments" runat="server" CssClass="ThemeStandardFont" Text="Comment "></asp:Label>
                            &nbsp;&nbsp;
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSendingReason" runat="server" TextMode="MultiLine" Width="600px"
                                        Rows="1"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel338" runat="server">
                                <ContentTemplate>
                                    <asp:ValidationSummary ID="vsError" CssClass="error" runat="server" ShowMessageBox="True" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdCenter" colspan="2" align="center">
                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                <ContentTemplate>
                                    <br />
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="button" OnClick="btnSubmit_Click" Text="Save"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                </table>
                <table style="margin-top: 5px; width: 100%;">
                    <tr>
                        <td align="center" width="100%">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvForwardSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                        AlternatingRowStyle-HorizontalAlign="justify" Font-Size="11px" Font-Names="Verdana"
                                        GridLines="None" ForeColor="#333333" CellPadding="4" AutoGenerateColumns="false"
                                        ShowFooter="false">
                                        <Columns>
                                            <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                            <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                            <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Sent_Date"
                                                HeaderText="Sent Date"></asp:BoundField>
                                            <asp:BoundField DataField="Sent_Comments" HeaderText="Comments"></asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <br />
    </div>
    <div class="clear">
    </div>



    <script type="text/javascript">

        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_gvSalesTaxInvoiceItemDetail_ctl03_hdnItemCode').value = eventArgs.get_value();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .select {
        }

        .style1 {
            width: 50%;
        }
    </style>
    <script type="text/javascript">
        function SelectedSupplier(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var Supplier = document.getElementById('<%= hdnSupplier.ClientID%>');
            Supplier.value = evalue;
            var name = source._element.value.split(' | ');
            source._element.value = name[1].trim();
        }

        function empty(source, eventArgs) {
            console.log("check empty");
        }

        function SelectedPO(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var PO = document.getElementById('<%= hdnPOID.ClientID%>');
            PO.value = evalue;
            var name = source._element.value.split(' | ');
            source._element.value = name[1].trim();
        }

        function IAmSelectedSendTo(source, eventArgs) {


            //ctl00_BodyContentPlaceHolder_txtCOAName
            //document.getElementById('ctl00_BodyContentPlaceHolder_txtPreSalesBy').value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>
</asp:Content>
