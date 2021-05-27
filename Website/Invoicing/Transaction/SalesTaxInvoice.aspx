<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true"
    CodeFile="SalesTaxInvoice.aspx.vb" Inherits="SalesTaxInvoice" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <%--<p>Sales Tax Invoice</p>--%>
        <p>Payment Advice</p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <table style="width: 100%; position: relative; top: -20px;">
            <%--Changes by Owais--%>
            <tr>
                <td class="req-msg" colspan="10" align="right">
                    <span>Fields marked with * are mandatory</span>
                </td>
            </tr>
        </table>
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
                <td class="tdRight" style="width: 15%">Payment Advice ID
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
                <td class="tdRight">HO / Property
                </td>
                <td>
                    <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                    <div style="display: none">
                        <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                    </div>
                </td>
                <%--<td style="width: 15%;" class="tdRight">Invoice Date <span class="error">*</span>
                </td>--%>
            </tr>
            <tr>
                <td class="tdRight">Department
                </td>
                <td class="tdLeft">
                    <asp:Label ID="lblDepartment" runat="server"> </asp:Label>
                    <div style="display: none">
                        <asp:Label ID="lblDepartmentID" runat="server"> </asp:Label>
                    </div>
                </td>
                <td style="width: 15%;" class="tdRight">Payment Advice Date <span class="error">*</span>
                </td>
                <td style="width: 35%;" class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTransactionDate" runat="server" SkinID="small-textbox" ReadOnly="False"
                                MaxLength="10"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revTransactionDate" runat="server" CssClass="error"
                                ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                ErrorMessage="Transaction Date is required as dd/mm/yyyy!" EnableViewState="False"
                                Display="Dynamic" ControlToValidate="txtTransactionDate" ValidationGroup="MasterSave">*</asp:RegularExpressionValidator>
                            <asp:RequiredFieldValidator ID="rfvTransactionDate" runat="server" CssClass="error"
                                ErrorMessage="Date is required!" EnableViewState="False" Display="Dynamic" ControlToValidate="txtTransactionDate"
                                ValidationGroup="MasterSave">*</asp:RequiredFieldValidator>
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
                            <asp:DropDownList ID="ddlCustomer" runat="server" AutoPostBack="True">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvCustomer" runat="server" CssClass="error" ErrorMessage="Customer is required!"
                                EnableViewState="False" Display="Dynamic" ControlToValidate="ddlCustomer" ValidationGroup="MasterSave">*</asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Contact Person
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtContactPerson" runat="server" Enabled="False"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Address
                </td>
                <td class="tdLeft" style="width: 35%">
                    <asp:UpdatePanel ID="UpdatePanel2400" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtAddress" runat="server" Rows="2" TextMode="MultiLine" Enabled="False"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Contact No.
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel24001" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtContactNo" runat="server" Enabled="False"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Sales Tax No.
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSalesTaxNo" runat="server" Enabled="false" ReadOnly="true"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">NTN
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtNTNNo" runat="server" ReadOnly="true" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight" style="display: none">CRC
                </td>
                <td class="tdLeft" style="display: none">
                    <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtCRC" runat="server" ReadOnly="true"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">Received Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="txtDeliveryDate" runat="server" MaxLength="10"></asp:Label>
                            <%--  <asp:FilteredTextBoxExtender ID="ftb0DeliveryDate" runat="server" TargetControlID="txtDeliveryDate" ValidChars="1234567890/"></asp:FilteredTextBoxExtender>
                            <asp:Image ID="imgDeliveryDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                            <asp:CalendarExtender ID="ceDeliveryDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtDeliveryDate" Format="dd/MM/yyyy" PopupButtonID="imgDeliveryDate" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight" style="display: none">Ordered For
                </td>
                <td class="tdLeft" style="display: none">
                    <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtOrderedFor" runat="server" ReadOnly="true"></asp:TextBox>
                            <asp:HiddenField ID="hdnOrderedFor" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr>
                <td class="tdRight">Received By
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="txtPOReceviedBy" runat="server"></asp:Label>
                            <asp:HiddenField ID="hdnPOReceviedBy" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Payment Due Date
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel39" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPaymentDueDate" runat="server" SkinID="small-textbox" ReadOnly="true"
                                MaxLength="10"></asp:TextBox>
                            <%--  <asp:FilteredTextBoxExtender ID="ftb0DeliveryDate" runat="server" TargetControlID="txtDeliveryDate" ValidChars="1234567890/"></asp:FilteredTextBoxExtender>
                            <asp:Image ID="imgDeliveryDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                            <asp:CalendarExtender ID="ceDeliveryDate" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtDeliveryDate" Format="dd/MM/yyyy" PopupButtonID="imgDeliveryDate" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td class="tdRight">
                    <asp:Label ID="Label1" runat="server" CssClass="ThemeStandardFont">Receipt ID </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:LinkButton ID="lbtnReceiptID" CssClass="label" Text="abcd" runat="server"
                        OnClick="lbtnReceiptID_Click"></asp:LinkButton>
                </td>
                <td class="tdRight">
                    <asp:Label ID="lblVendorInvoiceNo" runat="server" CssClass="ThemeStandardFont" Visible="false">Invoice No. <span class="error"> *</span> </asp:Label>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                        <ContentTemplate>
                            <asp:TextBox Visible="false" ID="txtVendorInvoiceNo" runat="server" ReadOnly="True"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvVendorInvoiceNo" runat="server" ValidationGroup="MasterSave" CssClass="error" Enabled="True" ControlToValidate="txtVendorInvoiceNo" Display="Dynamic" ErrorMessage="Invoice No. is required.">
                            </asp:RequiredFieldValidator>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>

                <td class="tdRight">
                    <asp:Label ID="lblStatus" runat="server" CssClass="ThemeStandardFont"> Status</asp:Label>
                </td>

                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlStatus" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStatus" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                EnableViewState="False" Display="Dynamic" ControlToValidate="ddlStatus">*</asp:RequiredFieldValidator>
                            <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

                <td class="tdRight">Invoice Date<span class="error"> *</span>
                </td>
                <td class="tdLeft">

                    <asp:TextBox ID="txtInVoiceDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                    <asp:Image ID="imgInvoiceDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                        TargetControlID="txtInVoiceDate" Format="dd/MM/yyyy" PopupButtonID="imgInvoiceDate">
                    </ajaxToolkit:CalendarExtender>
                    <asp:RequiredFieldValidator ID="rfvtxtInvoiceDate" runat="server" CssClass="error" ValidationGroup="MasterSave" Enabled="True" ControlToValidate="txtInVoiceDate" Display="Dynamic" ErrorMessage="Invoice Date is required.">
                    </asp:RequiredFieldValidator>
                </td>

            </tr>

            <tr>

                <td class="tdRight"></td>

                <td class="tdLeft"></td>

                <td class="tdRight">Delivery Challan No.
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtDeliveryChallanNo" runat="server" ReadOnly="true"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>

            </tr>
            <%--<td class="tdRight">Comment
                </td>--%>
            <tr>
                <td class="tdLeft" colspan="3">
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtComment" runat="server" Width="700px" Visible="false"></asp:TextBox>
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
                                    EnableViewState="False" ValidationGroup="MasterSave">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revPaymentDueDuration" runat="server" CssClass="error"
                                    ErrorMessage="Only numeric value is allowed in Due Days!" Display="Dynamic" ControlToValidate="txtPaymentDueDuration"
                                    EnableViewState="False" ValidationExpression="^[-+]?\d+(\.\d+)?$" ValidationGroup="MasterSave">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </td>
            </tr>
        </table>
        <%--</div>--%>
        <div style="position: relative; width: auto; left: 0px;">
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
                                <%--<ItemTemplate>
                                    <asp:LinkButton ID="btnSalesTaxInvoiceSourceDetailDel" Text="Delete" runat="server"
                                        CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>--%>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Sales_Tax_Invoice_Source_Detail_ID")%>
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
                                    <asp:LinkButton ID="lbtnSourceRef" CssClass="label" runat="server" Text='<%#Container.DataItem("Source_Ref_ID")%>'
                                        OnClick="lbtnSourceRef_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="RN ID" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnReceiptID" CssClass="label" runat="server" Text='<%#Container.DataItem("Receipt_ID")%>'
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
                <%--                <asp:CommandField ShowEditButton="True"></asp:CommandField>
                --%>
                <asp:TemplateField HeaderText="ID">
                    <ItemTemplate>
                        <%#Container.DataItem("Sales_Tax_Invoice_Attachment_Detail_ID")%>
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
                        <%--<asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../SalesTaxInvoiceAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment")%>'
                            Target="_blank">View</asp:HyperLink>--%>
                        <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL\PAAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL\PAAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click"
                            Target="_blank">View</asp:LinkButton>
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
        </asp:GridView>
        <br />

        <div id="dvCpeExtender1" runat="server">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemdetail" runat="server" CollapseControlID="pnAddtionalHeaderItemDetail"
                ExpandControlID="pnAddtionalHeaderItemDetail" TargetControlID="pnAdditional1ItemDetail"
                ImageControlID="imgAdditional1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnAddtionalHeaderItemDetail" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAdditional1" runat="server" ImageAlign="AbsMiddle" />
                    Item/Article Detail
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditional1ItemDetail" runat="server">
                <table>
                    <tr>
                        <td class="tdLeft"><%--style="width: 20%"--%>
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnLoadItems" runat="server" Text="Load Item and Services" Visible="false"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5"><%-- align="center"  style="width: 100%"--%>
                            <%--<div class="scroll">--%>
                            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvSalesTaxInvoiceItemDetail" runat="server" SkinID="WithOutPaging" Width="100%" ShowFooter="false"
                                        DataKeyNames="Sales_Tax_Invoice_Item_Detail_ID" AutoGenerateSelectButton="false"
                                        AutoGenerateColumns="false" OnRowCommand="gvSalesTaxInvoiceItemDetail_RowCommand">
                                        <Columns>
                                            <asp:TemplateField>
                                                <%--<FooterTemplate>
                                                        <asp:LinkButton ID="btnSalesTaxInvoiceItemDetailAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:CheckBox ID="chkDeleteSalesTaxInvoiceItemDetail" runat="server" />--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>

                                            <asp:TemplateField HeaderText="Item ID">
                                                <ItemTemplate>
                                                    <%# Container.DataItem("Item_ID")  %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="Item Name">--%>
                                            <asp:TemplateField HeaderText="Item/Article"><%--Changes by Owais--%>
                                                <%-- <FooterTemplate>
                                                        <asp:TextBox ID="txtitem" runat="server" ValidationGroup="items" AutoPostBack="True"
                                                            OnTextChanged="txtitem_TextChanged"></asp:TextBox>
                                                        <asp:AutoCompleteExtender ID="ace" TargetControlID="txtitem" ServiceMethod="GetItemList"
                                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                            CompletionSetCount="30" OnClientItemSelected="IAmSelected" runat="server" />
                                                        <asp:HiddenField ID="hdnItemCode" runat="server" />
                                                        <div id="AutoCompleteMyElement">
                                                        </div>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%#Container.DataItem("Item_Name")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <%--<FooterTemplate>
                                                        <asp:TextBox ID="txtDescriptionAdd" runat="server"></asp:TextBox>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescriptionEdit" runat="server" Text='<%#Container.DataItem("Description")%>'></asp:Label>
                                                    <%--<%#Container.DataItem("Description")%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Serial No.">
                                                <ItemTemplate>
                                                    <%#Container.DataItem("Serial_No")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            
                                            
                                            <asp:TemplateField HeaderText="Quantity">
                                                <%--   <FooterTemplate>
                                                        <asp:TextBox ID="txtItemQuantityAdd" runat="server" ValidationGroup="items" Text="0"
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbtxtItemQuantityAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtItemQuantityAdd" />
                                                        <asp:Label ID="lblMeasurementUnit" runat="server" Text="" />
                                                        <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            CssClass="error" ControlToValidate="txtItemQuantityAdd" Display="Dynamic" ErrorMessage="Quantity is required!">*</asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="cvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            ControlToValidate="txtItemQuantityAdd" Operator="GreaterThan" Display="Dynamic"
                                                            Type="Integer" ValueToCompare="0" ErrorMessage="Minimum quantity should be greater than 0"
                                                            Text="*" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Quantity")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbItemQuantityEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtQuantityEdit" />--%>
                                                    <asp:Label ID="lblQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "Quantity"))%>'></asp:Label>

                                                    <%#Container.DataItem("Measurement_Type")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Purchase Return Qty">
                                                <ItemTemplate>
                                                    <%#Container.DataItem("PR_Qty")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Unit Price">
                                                <%-- <FooterTemplate>
                                                        <asp:TextBox ID="txtUnitAmountAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountAdd" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtUnitAmountEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Unit_Amount")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountEdit" />--%>
                                                    <asp:Label ID="lblUnitAmountEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Unit_Amount"))%>'></asp:Label>
                                                    <%--<%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Unit_Amount"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Price">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "Total_Amount"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="GST %">
                                                <%--   <FooterTemplate>
                                                        <asp:TextBox ID="txtGSTPercentageAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbGSTPercentageAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtGSTPercentageAdd" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtGSTPercentageEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"GST_Percentage")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbGSTPercentageEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtGSTPercentageEdit" />--%>
                                                    <%--<asp:Label ID="lblGSTPercentageEdit" runat="server" Text='<%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "GST_Percentage"))%>'></asp:Label>--%>
                                                    <%--<asp:TextBox ID="txtGSTPercentageEdit" runat="server" SkinID="small-textboxNumeric" Width="100px" Text='<%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "GST_Percentage"))%>'></asp:TextBox>--%>

                                                    <asp:DropDownList ID="ddlgsttax" runat="server" AppendDataBoundItems="true"
                                                        DataSource='<%#fillddlGst()%>' DataTextField="GstTax" DataValueField="GstTax" SelectedValue='<%# Bind("GstTax")%>'>
                                                        <asp:ListItem Value="0.00" Text="N/A"></asp:ListItem>
                                                    </asp:DropDownList>

                                                    <%--<asp:FilteredTextBoxExtender ID="ftbGSTPercentage" runat="server" TargetControlID="txtGSTPercentageEdit" FilterType="Custom" ValidChars="1234567890."></asp:FilteredTextBoxExtender>--%>
                                                    <%--<%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "GST_Percentage"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="GST Amount">
                                                <ItemTemplate>

                                                    <%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "GST_Amount")).ToString()%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="MSC %">
                                                 <footertemplate>
                                                        <asp:textbox id="txtadditionaltaxpercentageadd" runat="server" text="0" skinid="small-textboxnumeric"></asp:textbox>
                                                        <asp:filteredtextboxextender id="ftbadditionaltaxpercentageadd" runat="server" validchars="0123456789."
                                                            targetcontrolid="txtadditionaltaxpercentageadd" />
                                                    </footertemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lbladditionaltaxpercentageedit" runat="server" Text='<%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "additional_tax_percentage"))%>'></asp:Label>
                                                    <asp:Label ID="lbladditionaltaxpercentageedit" runat="server" Text='<%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "MSC_Percentage"))%>'></asp:Label>
                                                                                                           <asp:textbox id="txtadditionaltaxpercentageedit" runat="server" text='<%# string.format("{0:###,##0.##}",databinder.eval(container.dataitem,"additional_tax_percentage")) %>'
                                                            skinid="small-textboxnumeric"></asp:textbox>
                                                        <asp:filteredtextboxextender id="ftbadditionaltaxpercentageedit" runat="server" validchars="0123456789."
                                                            targetcontrolid="txtadditionaltaxpercentageedit" />
                                                    <%# string.format("{0:###,##0.##}", databinder.eval(container.dataitem, "additional_tax_percentage"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="MSC Amount">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.00}", Math.Round(DataBinder.Eval(Container.DataItem, "additional_tax_amount")))%>
                                                    <%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "MSC_Amount"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <%--<asp:TemplateField HeaderText="Total Value">--%>
                                            <asp:TemplateField HeaderText="Total Amount (Incl GST)">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.00}", DataBinder.Eval(Container.DataItem, "Total_Amount_Including_Tax"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <%--</div>--%>
                        </td>
                    </tr>
                    <tr>
                        <td align="center"><%--colspan="3"--%>
                            <asp:UpdatePanel ID="UpdatePanel50035" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnDeleteSalesTaxInvoiceItemDetail" runat="server" Visible="false" Text="Delete Item"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft" style="width: 20%">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="tdLeft" style="width: 20%">
                            <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="BtnLoadService" runat="server" Visible="false" Text="Load Service"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5"><%--align="center" style="width: 100%"--%>
                            <%--<div class="scroll">--%>
                            <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvSalesTaxInvoiceServicesDetail" runat="server" Width="100%" ShowFooter="false"
                                        DataKeyNames="Sales_Tax_Invoice_Service_Detail_ID" AutoGenerateSelectButton="false"
                                        AutoGenerateColumns="false">

                                        <Columns>
                                            <asp:TemplateField>
                                                <%--<FooterTemplate>
                                                        <asp:LinkButton ID="btnSalesTaxInvoiceServiceDetailAdd" Text="Add" runat="server"
                                                            CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkDeleteSalesTaxInvoiceServiceDetail" runat="server" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>

                                            <asp:TemplateField HeaderText="Service">
                                                <%--  <FooterTemplate>
                                                        <%--<asp:TextBox ID="txtitem" runat="server" ValidationGroup="items" AutoPostBack="True" OnTextChanged="txtitem_TextChanged"></asp:TextBox>-->
                                                        <asp:DropDownList ID="ddlService" runat="server" SkinID="WithOutJquery">
                                                        </asp:DropDownList>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%#Container.DataItem("Service_Name")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description">
                                                <%--<FooterTemplate>
                                                        <asp:TextBox ID="txtDescriptionAdd" runat="server"></asp:TextBox>
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtDescriptionEdit" runat="server" Text='<%# Container.DataItem("Description")%>'></asp:TextBox>--%>
                                                    <asp:Label ID="lblDescriptionEdit" runat="server" Text=' <%# Container.DataItem("Description")%>'></asp:Label>
                                                    <%-- <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Description"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Quantity">
                                                <%--<FooterTemplate>
                                                        <asp:TextBox ID="txtItemQuantityAdd" runat="server" ValidationGroup="items" Text="0"
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbtxtItemQuantityAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtItemQuantityAdd" />
                                                        <asp:Label ID="lblMeasurementUnit" runat="server" Text="" />
                                                        <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            CssClass="error" ControlToValidate="txtItemQuantityAdd" Display="Dynamic" ErrorMessage="Quantity is required!">*</asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="cvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            ControlToValidate="txtItemQuantityAdd" Operator="GreaterThan" Display="Dynamic"
                                                            Type="Integer" ValueToCompare="0" ErrorMessage="Minimum quantity should be greater than 0"
                                                            Text="*" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Quantity")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbItemQuantityEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtQuantityEdit" />--%>
                                                    <asp:Label ID="lblQuantityEdit" runat="server" Text=' <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Quantity"))%>'></asp:Label>
                                                    <%--  <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Quantity"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="One Time Charges">
                                                <%--<FooterTemplate>
                                                        <asp:TextBox ID="txtItemQuantityAdd" runat="server" ValidationGroup="items" Text="0"
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbtxtItemQuantityAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtItemQuantityAdd" />
                                                        <asp:Label ID="lblMeasurementUnit" runat="server" Text="" />
                                                        <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            CssClass="error" ControlToValidate="txtItemQuantityAdd" Display="Dynamic" ErrorMessage="Quantity is required!">*</asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="cvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            ControlToValidate="txtItemQuantityAdd" Operator="GreaterThan" Display="Dynamic"
                                                            Type="Integer" ValueToCompare="0" ErrorMessage="Minimum quantity should be greater than 0"
                                                            Text="*" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Quantity")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbItemQuantityEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtQuantityEdit" />--%>
                                                    <asp:Label ID="lblOneTimeChargesEdit" runat="server" Text=' <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "One_Time_Charges"))%>'></asp:Label>
                                                    <%--  <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Quantity"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <%--  <asp:TemplateField HeaderText="Start Date">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtStartDateAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                        <asp:ImageButton ID="imgStartDateAdd" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                                        <asp:CalendarExtender ID="ceStartDateAdd" CssClass="MyCalendar" runat="server" TargetControlID="txtStartDateAdd"
                                                            Format="dd/MM/yyyy" PopupButtonID="imgStartDateAdd" />
                                                        <asp:FilteredTextBoxExtender ID="ftbStartDateAdd" runat="server" ValidChars="0123456789/"
                                                            TargetControlID="txtStartDateAdd" />
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%# String.Format("{0:dd/MM/yyyy}",DataBinder.Eval(Container.DataItem,"Start_Date")) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="End Date">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtEndDateAdd" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                        <asp:ImageButton ID="imgEndDateAdd" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                                        <asp:CalendarExtender ID="ceEndDateAdd" runat="server" PopupButtonID="imgEndDateAdd"
                                                            Format="dd/MM/yyyy" TargetControlID="txtEndDateAdd">
                                                        </asp:CalendarExtender>
                                                        <asp:FilteredTextBoxExtender ID="ftbEndDateAdd" runat="server" ValidChars="0123456789/"
                                                            TargetControlID="txtEndDateAdd" />
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%# String.Format("{0:dd/MM/yyyy}",DataBinder.Eval(Container.DataItem,"End_Date")) %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Unit Price">
                                                <%--   <FooterTemplate>
                                                        <asp:TextBox ID="txtUnitAmountAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountAdd" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtUnitAmountEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Unit_Price")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountEdit" />--%>
                                                    <asp:Label ID="lblUnitAmountEdit" runat="server" Text=' <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Unit_Price"))%>'></asp:Label>
                                                    <%--<%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Unit_Price"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Amount">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Total_Amount"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Tax %">
                                                <%--                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtGSTPercentageAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbGSTPercentageAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtGSTPercentageAdd" />
                                                    </FooterTemplate>--%>
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtGSTPercentageEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Tax_Rate")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbGSTPercentageEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtGSTPercentageEdit" />--%>
                                                    <asp:Label ID="lblGSTPercentageEdit" runat="server" Text='  <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Tax_Rate"))%>'></asp:Label>
                                                    <%--<%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Tax_Rate"))%>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Tax Amount">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "GST_Amount"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <%--<asp:TemplateField HeaderText="Add Tax %">
                                                    <%--<FooterTemplate>
                                                        <asp:TextBox ID="txtAdditionalTaxPercentageAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbAdditionalTaxPercentageAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtAdditionalTaxPercentageAdd" />
                                                    </FooterTemplate>--%
                                                    <ItemTemplate>
                                                            <asp:TextBox ID="txtAdditionalTaxPercentageEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Additional_Tax_Percentage")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbAdditionalTaxPercentageEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtAdditionalTaxPercentageEdit" />
                                                       <%-- <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Additional_Tax_Percentage"))%>--%
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Add Tax Amount">
                                                    <ItemTemplate>
                                                        <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Additional_Tax_Amount"))%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="Total Amount (Incl Tax)">
                                                <ItemTemplate>
                                                    <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Total_Amount_Including_Tax"))%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <%--</div>--%>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">
                            <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnDeleteSalesTaxInvoiceServiceDetail" Visible="false" runat="server" Text="Delete Service"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <%--<td class="tdRight" style="width: 248px">Gross Value</td>--%>
                        <td class="tdRight" style="width: 248px">Total Price excluding GST </td>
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
                        <td class="tdRight">GST Amount </td>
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
                        <td class="tdRight">Total Amount including GST </td>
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
                                    <asp:TextBox ID="txtNetPayableValue" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight" style="width: 248px">PO Total Amount </td>
                        <td class="tdLeft" style="width: 161px">
                            <asp:UpdatePanel ID="UpdatePanel42" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPOTotalAmount" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight" style="width: 248px">Other Payment Advice Amount </td>
                        <td class="tdLeft" style="width: 161px">
                            <asp:UpdatePanel ID="UpdatePanel43" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPreviousPATotalAmount" runat="server" SkinID="small-textboxNumeric" Enabled="false">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight" colspan="3">
                            <asp:UpdatePanel ID="UpdatePanel5555" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnCalculateTotalSaleAmount" runat="server" CausesValidation="false" Width="120px" Visible="true" Text="Calculate Amount"></asp:Button>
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
                Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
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
                        <%--<td class="tdRight">
                        Prepared Date
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                            <ContentTemplate>
                             
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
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
                        <%--<td class="tdRight">
                        Modified Date:
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                            <ContentTemplate>
                                
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
                    </tr>
                    <tr style="display: none">
                        <td class="tdRight">
                            <asp:Label ID="lblStatusChangedBy" Visible="false" Text="Status Changed By" runat="server"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel38" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStatusChangedBy" runat="server" EnableTheming="false" Visible="false" CssClass="DropDown" Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtStatusChangedDate" Visible="false" runat="server"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblApprovedBy1" runat="server" Text="Supplier Acknowledgement" Visible="False"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlApproved1By" runat="server" EnableTheming="false" Visible="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtApproved1Date" runat="server" Visible="false"></asp:TextBox>
                                    <asp:CheckBox ID="chkApproved1" Text="Accept & Pay" Visible="false" runat="server" />
                                    <asp:Label ID="lblStatusApproved1" runat="server" Visible="false"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight" style="display: none">ITSM #
                        </td>
                        <td class="tdLeft" style="display: none">
                            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtITSMNo" runat="server"></asp:TextBox>
                                    <asp:HiddenField ID="hdnTechnicalAssessment" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight">
                        Approved Date:
                    </td>
                    <td class="tdLeft" style="width: 204px">
                        <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                            <ContentTemplate>
                                
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
                        <%--    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                            <ContentTemplate>
                                
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblApprovedBy2" Text="Approval 2" runat="server" Visible="False"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlApproved2By" runat="server" EnableTheming="false" Visible="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtApproved2Date" runat="server" Visible="false"></asp:TextBox>
                                    <asp:CheckBox ID="chkApproved2" Text="Release Payment" Visible="false" runat="server" />
                                    <asp:Label ID="lblStatusApproved2" runat="server" Visible="false"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight">
                        Approved Date:
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                            <ContentTemplate>
                            
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                            <ContentTemplate>
                         
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblApprovedBy3" Text="Approval 3" runat="server" Visible="False"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlApproved3By" runat="server" Enabled="false" Visible="false" EnableTheming="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtApproved3Date" Enabled="false" runat="server" Visible="false"></asp:TextBox>
                                    <asp:Label ID="lblStatusApproved3" runat="server" Visible="false"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight">
                        Approved Date:
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                            <ContentTemplate>
                            
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                            <ContentTemplate>
                         
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>--%>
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
                        <%--<td class="tdRight">
                        Received Date Customer
                    </td>
                    <td class="tdLeft">
                        
                    </td>--%>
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
                        <td class="tdCenter" colspan="2" align="center">
                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                <ContentTemplate>
                                    <br />
                                    <asp:Button ID="btnSubmit" runat="server" Visible="false" CssClass="button" Text="Approve"></asp:Button>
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
                    <%--<tr>
                        <td class="tdRight">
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
                    </tr>--%>
                    <tr>
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel338" runat="server">
                                <ContentTemplate>
                                    <asp:ValidationSummary ID="vsError" CssClass="error" runat="server" ShowMessageBox="True" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <%--<tr>
                        <td class="tdCenter" colspan="2" align="center">
                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                <ContentTemplate>
                                    <br />
                                    <asp:Button ID="btnSubmit" runat="server" Visible="false" CssClass="button" Text="Approve"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>--%>
                    <tr>
                        <td class="tdCenter" colspan="2" align="center">
                            <asp:UpdatePanel ID="asdf" runat="server">
                                <ContentTemplate>
                                    <br />
                                    <%--<asp:Button ID="Btnpdf" runat="server" CausesValidation="false" Visible="true" CssClass="button" Text="Resend Invoice to Supplier" OnClick="Btnpdf_Click"></asp:Button>--%>
                                    <asp:Button ID="Btnpdf" runat="server" CausesValidation="false" Visible="false" CssClass="button" Text="Resend Payment Advice to Supplier" OnClick="Btnpdf_Click"></asp:Button>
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
        function IAmSelectedSendTo(source, eventArgs) {


            //ctl00_BodyContentPlaceHolder_txtCOAName
            //document.getElementById('ctl00_BodyContentPlaceHolder_txtPreSalesBy').value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>
</asp:Content>


