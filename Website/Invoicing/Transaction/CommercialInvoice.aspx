<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="CommercialInvoice.aspx.vb" Inherits="CommercialInvoice" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Commercial Invoice</p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <asp:UpdatePanel ID="UpdtCommercialInvoice" runat="server">
            <ContentTemplate>
                <table id="ErrorLine" style="width: 100%; position: relative; top: 0px;">
                    <tr style="position: relative; top: -11px;">
                        <%--  <td align="left" colspan="10">
                        <div id="dvMaster" runat="server" visible="false">
                            <asp:Image ID="imgMaster" runat="server" ImageAlign="AbsMiddle" />
                 
                        </div>
                    </td>--%>
                        <td class="req-msg" colspan="10" align="right">
                            <i>Fields marked with <span class="error">*</span> are mandatory</i>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <div id="divMaster">
            <table id="tblPrepare" runat="server" align="center" class="tbl-content" style="top: 0px">
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel1305" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 15%">
                        Commercial Invoice ID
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
                    <td style="width: 15%;" class="tdRight">
                        Invoice Date <span class="error">*</span>
                    </td>
                    <td style="width: 35%;" class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                <asp:Image ID="imgTransactionDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                <asp:CalendarExtender ID="ceTransactionDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtTransactionDate" Format="dd/MM/yyyy" PopupButtonID="imgTransactionDate" />
                                <asp:RegularExpressionValidator ID="revTransactionDate" runat="server" CssClass="error"
                                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                    ErrorMessage="Transaction Date is required as dd/mm/yyyy!" EnableViewState="False"
                                    Display="Dynamic" ControlToValidate="txtTransactionDate">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvTransactionDate" runat="server" CssClass="error"
                                    ErrorMessage="Transaction Date is required!" EnableViewState="False" Display="Dynamic"
                                    ControlToValidate="txtTransactionDate">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Customer <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCustomer" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCustomer" runat="server" CssClass="error" Enabled="False"
                                    ControlToValidate="ddlCustomer" Display="Dynamic" ErrorMessage="Customer is required!"
                                    ValidationGroup="MasterSave">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">
                        Contact Person
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtContactPerson" runat="server" Enabled="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Address
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2400" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress" runat="server" Rows="2" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Contact No.
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel24001" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtContactNo" runat="server" Enabled="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">
                        Payment Due Days<span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel350000" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPaymentDueDuration" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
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
                </tr>
                <tr>
                    <%-- <td class="tdRight" >Currency</td>   
       <td class="tdLeft">
        <asp:UpdatePanel id="UpdatePanel856000222" runat="server">
            <contenttemplate>
               <asp:DropDownList id="ddlCurrency" runat="server"></asp:DropDownList>
               <asp:RequiredFieldValidator id="rfvCurrency" runat="server" CssClass="error" ErrorMessage="Currency is required!" EnableViewState="False" Display="Dynamic" ControlToValidate="ddlCurrency">*</asp:RequiredFieldValidator> 
            </contenttemplate>
        </asp:UpdatePanel>          
       </td>--%>
                    <td class="tdRight">
                        Status
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvStatus" runat="server" CssClass="error" ErrorMessage="Status is required!"
                                    EnableViewState="False" Display="Dynamic" ControlToValidate="ddlStatus">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        Comment
                    </td>
                    <td class="tdLeft" colspan="3">
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtComment" runat="server" Width="700px" Rows="1"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </div>
        <div style="position: relative; width: auto; left: 0px;">
            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                <ContentTemplate>
                    <asp:GridView ID="gvCommercialInvoiceSourceDetail" runat="server" Width="100%" OnRowDeleting="gvCommercialInvoiceSourceDetail_RowDeleting"
                        OnRowCommand="gvCommercialInvoiceSourceDetail_RowCommand" ShowFooter="True" DataKeyNames="Commercial_Invoice_Source_Detail_ID"
                        AutoGenerateSelectButton="false" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnCommercialInvoiceSourceDetailAdd" Text="Add" runat="server"
                                        CommandName="Add"></asp:LinkButton>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnCommercialInvoiceSourceDetailDel" Text="Delete" runat="server"
                                        CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <%#Container.DataItem("Commercial_Invoice_Source_Detail_ID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Source Ref Type">
<FooterTemplate>
              <asp:DropDownList CssClass="smallselect" runat="server" id="ddlCISourceRefTypeAdd" DataValueField="Invoice_Source_Ref_Type_ID" DataTextField="Invoice_Source_Ref_Type_Name" DataSource='<%#fillddlInvoiceSourceRefType()%>' />
              <asp:requiredfieldvalidator id="rfvCISourceRefTypeAdd" runat="server" EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="ddlCISourceRefTypeAdd" Display="Dynamic" ErrorMessage="CI Source Ref Type is required!" Enabled="False">*</asp:requiredfieldvalidator>
</FooterTemplate>
<ItemTemplate>
      				 <%#Container.DataItem("Invoice_Source_Ref_Type_Name")%> 
</ItemTemplate>
</asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Issue ID/Sales Order ID">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtSourceRefIDAdd" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSourceRefIDAdd" runat="server" EnableViewState="False"
                                        CssClass="error" EnableClientScript="False" ControlToValidate="txtSourceRefIDAdd"
                                        Display="Dynamic" ErrorMessage="Source Ref ID is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnSourceRef" CssClass="label" runat="server" Text='<%#Container.DataItem("Source_Ref_ID")%>'
                                        OnClick="lbtnSourceRef_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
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
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative;
                        top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditional1ItemDetail" runat="server">
                <table style="width: 100%">
                    <tr>
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel5399000" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnLoadItems" runat="server" Text="Load Item"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2" style="width: 100%">
                            <div class="scroll" style="width: 100%">
                                <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvCommercialInvoiceItemDetail" runat="server" Width="100%" ShowFooter="True"
                                            DataKeyNames="Commercial_Invoice_Item_Detail_ID" AutoGenerateSelectButton="false"
                                            AutoGenerateColumns="false">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <FooterTemplate>
                                                        <asp:LinkButton ID="btnCommercialInvoiceItemDetailAdd" Text="Add" runat="server"
                                                            CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkDeleteCommercialInvoiceItemDetail" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                                                <asp:TemplateField HeaderText="Item ID">
                                                    <ItemTemplate>
                                                        <%# Container.DataItem("Item_ID")  %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Item Name">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtitem" runat="server" AutoPostBack="True" OnTextChanged="txtitem_TextChanged"></asp:TextBox>
                                                        <asp:AutoCompleteExtender ID="ace" TargetControlID="txtitem" ServiceMethod="GetItemList"
                                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                            CompletionSetCount="30" OnClientItemSelected="IAmSelected" runat="server" />
                                                        <asp:HiddenField ID="hdnItemCode" runat="server" />
                                                        <div id="AutoCompleteMyElement">
                                                        </div>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%#Container.DataItem("Item_Name")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtDescriptionAdd" runat="server"></asp:TextBox>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDescriptionEdit" runat="server" Text='<%# Container.DataItem("Description")%>'></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Quantity">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtItemQuantityAdd" runat="server" ValidationGroup="items" Text="0"
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbItemQuantityAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtItemQuantityAdd" />
                                                        <asp:Label ID="lblMeasurementUnit" runat="server" Text="" />
                                                        <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            CssClass="error" ControlToValidate="txtItemQuantityAdd" Display="Dynamic" ErrorMessage="Quantity is required!">*</asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="revItemQuantityAdd" ValidationGroup="items" runat="server"
                                                            ControlToValidate="txtItemQuantityAdd" Operator="GreaterThan" Display="Dynamic"
                                                            Type="Integer" ValueToCompare="0" ErrorMessage="Minimum quantity should be greater than 0"
                                                            Text="*" />
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Quantity")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbQuantityEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtQuantityEdit" />
                                                        <%#Container.DataItem("Measurement_Type")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Unit Price">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtUnitAmountAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountAdd" />
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtUnitAmountEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Unit_Amount")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountEdit" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total Amount">
                                                    <ItemTemplate>
                                                        <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Total_Amount"))%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:UpdatePanel ID="UpdatePanel50035" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnDeleteCommercialInvoiceItemDetail" runat="server" Text="Delete Item">
                                    </asp:Button>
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
                                    <asp:Button ID="BtnLoadService" runat="server" Text="Load Service"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="5" style="width: 100%">
                            <div class="scroll">
                                <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvCommercialInvoiceServicesDetail" runat="server" Width="118%"
                                            ShowFooter="false" DataKeyNames="Commercial_Invoice_Service_Detail_ID" AutoGenerateSelectButton="false"
                                            AutoGenerateColumns="false">
                                            <%--OnRowCommand="gvSalesTaxInvoiceItemDetail_RowCommand"--%>
                                            <Columns>
                                                <asp:TemplateField>
                                                    <FooterTemplate>
                                                        <asp:LinkButton ID="btnSalesTaxInvoiceServiceDetailAdd" Text="Add" runat="server"
                                                            CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkDeleteCommercialInvoiceServiceDetail" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                                                <%--<asp:TemplateField HeaderText="Site">
                                                    <FooterTemplate>
                                                        <%--<asp:TextBox ID="txtitem" runat="server" ValidationGroup="items" AutoPostBack="True" OnTextChanged="txtitem_TextChanged"></asp:TextBox>
                                                        <asp:DropDownList ID="ddlSite" runat="server" SkinID="WithOutJquery">
                                                        </asp:DropDownList>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%#Container.DataItem("Site_Name")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                                <asp:TemplateField HeaderText="Service">
                                                    <FooterTemplate>
                                                        <%--<asp:TextBox ID="txtitem" runat="server" ValidationGroup="items" AutoPostBack="True" OnTextChanged="txtitem_TextChanged"></asp:TextBox>--%>
                                                        <asp:DropDownList ID="ddlService" runat="server" SkinID="WithOutJquery">
                                                        </asp:DropDownList>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <%#Container.DataItem("Service_Name")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Quantity">
                                                    <FooterTemplate>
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
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtQuantityEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Quantity")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbItemQuantityEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtQuantityEdit" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtDescriptionAdd" runat="server"></asp:TextBox>
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDescriptionEdit" runat="server" Text='<%# Container.DataItem("Description")%>'></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Start Date">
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
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Unit Price">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtUnitAmountAdd" runat="server" Text="0" SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountAdd" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountAdd" />
                                                    </FooterTemplate>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtUnitAmountEdit" runat="server" Text='<%# String.Format("{0:###,##0.##}",DataBinder.Eval(Container.DataItem,"Unit_Price")) %>'
                                                            SkinID="small-textboxNumeric"></asp:TextBox>
                                                        <asp:FilteredTextBoxExtender ID="ftbUnitAmountEdit" runat="server" ValidChars="0123456789."
                                                            TargetControlID="txtUnitAmountEdit" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total Amount">
                                                    <ItemTemplate>
                                                        <%# String.Format("{0:###,##0.##}", DataBinder.Eval(Container.DataItem, "Total_Amount"))%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="3">
                            <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnDeleteCommercialInvoiceServiceDetail" runat="server" Text="Delete Service">
                                    </asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table style="width: 100%">
                    <tr>
                        <td class="tdRight" style="width: 28%">
                            <asp:UpdatePanel ID="UpdatePanel5555" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnCalculateTotalAmount" runat="server" Width="120px" Text="Calculate Amount">
                                    </asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight" style="width: 15%">
                            Currency
                        </td>
                        <td class="tdRight" style="width: 7%">
                            <asp:UpdatePanel ID="UpdatePanel85600022211" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlCurrency" SkinID="WithOutJquery" runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvCurrency" runat="server" CssClass="error" ErrorMessage="Currency is required!"
                                        EnableViewState="False" Display="Dynamic" ControlToValidate="ddlCurrency">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight" style="width: 6%">
                            Total Amount
                        </td>
                        <td class="tdLeft" style="width: 25%">
                            <asp:UpdatePanel ID="UpdatePanel6666" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTotalAmount" runat="server" SkinID="small-textboxNumeric" ReadOnly="True">0</asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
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
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative;
                        top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditionalSignatories" runat="server">
                <table class="tbl-content-cms" width="100%">
                    <%--<table>--%>
                    <tr>
                        <td class="tdRight" style="width: 159px">
                            Prepared By
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlPreparedBy" EnableTheming="false" CssClass="DropDown" Style="width: 200px !important"
                                        runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" EnableViewState="False"
                                        Display="Dynamic" ErrorMessage="Prepared By is required!" ControlToValidate="ddlPreparedBy">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtPreparedDate" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error"
                                        ErrorMessage="Prepared date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtPreparedDate"
                                        EnableViewState="False">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight" >Prepared Date:</td>
              <td  >
                  <asp:UpdatePanel id="UpdatePanel13" runat="server">
                      <contenttemplate>
                        
                     </contenttemplate>
                  </asp:UpdatePanel>
               </td>--%>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            Modified By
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
                        <%--                <td class="tdRight">Modified Date:</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel37" runat="server">
                        <contenttemplate>
                            
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>                
                <td class="tdLeft" ></td>                                
                        --%>
                    </tr>
                    <%--<tr>
                <td class="tdRight" >Status Changed By:</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel38" runat="server">
                        <contenttemplate>
                            <asp:DropDownList id="ddlStatusChangedBy" runat="server" EnableTheming="false" CssClass="DropDown" style="width: 200px !important"></asp:DropDownList>
                            <asp:textbox id="txtStatusChangedDate" runat="server" ></asp:textbox>
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Status Changed Date:</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel39" runat="server">
                        <contenttemplate>
                            
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>                
                <td class="tdLeft" ></td>  
         </tr>--%>
                    <tr>
                        <td class="tdRight">
                            Approved1 By
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlApproved1By" runat="server" EnableTheming="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtApproved1Date" runat="server"></asp:TextBox>
                                    <asp:CheckBox ID="chkApproved1" Text=" Approved" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight" >Approved Date:</td>
                <td  class="tdLeft" style="width: 204px" >
                    <asp:UpdatePanel id="UpdatePanel18" runat="server">
                        <contenttemplate>
                            
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel19" runat="server">
                        <contenttemplate>
                           
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>--%>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            Approved2 By
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlApproved2By" runat="server" EnableTheming="false" CssClass="DropDown"
                                        Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtApproved2Date" runat="server"></asp:TextBox>
                                    <asp:CheckBox ID="chkApproved2" Text=" Approved" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight" >Approved Date:</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel26" runat="server">
                        <contenttemplate>
                            
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel27" runat="server">
                        <contenttemplate>
                          
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>--%>
                    </tr>
                    <%--        <tr>
                <td class="tdRight">Received By Recovery</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel2511" runat="server">
                        <contenttemplate>
                            <asp:DropDownList id="ddlReceivedBy" runat="server" EnableTheming="false" CssClass="DropDown" style="width: 200px !important"></asp:DropDownList> 
                            <asp:textbox id="txtReceivedDate" runat="server"></asp:textbox>
                            <asp:CheckBox Id="chkReceived" Text =" Approved" runat="server"   />
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
                    --%>
                    <%--<td class="tdRight" >Received Date:</td>
                <td  class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel2611" runat="server">
                        <contenttemplate>
                            
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel2711" runat="server">
                        <contenttemplate>
                          
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>--%>
                    <%--            </tr>
                    --%>
                    <tr>
                        <td class="tdRight">
                            Received By Customer
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel25111" runat="server">
                                <ContentTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtReceivedByCustomer" runat="server" EnableTheming="false" CssClass="textbox-large"
                                                    Style="width: 187px !important"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtReceivedDateCustomer" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Image ID="imgReceivedDateCustomer" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                            </td>
                                            <td>
                                                <asp:RegularExpressionValidator ID="revReceivedDateCustomer" runat="server" ControlToValidate="txtReceivedDateCustomer"
                                                    CssClass="error" Display="Dynamic" EnableViewState="False" ErrorMessage="Received Date is required as dd/mm/yyyy!"
                                                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                                <ajaxToolkit:CalendarExtender ID="ceReceivedDateCustomer" CssClass="MyCalendar" runat="server"
                                                    TargetControlID="txtReceivedDateCustomer" Format="dd/MM/yyyy" PopupButtonID="imgReceivedDateCustomer">
                                                </ajaxToolkit:CalendarExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td class="tdRight" >Received Date Customer:</td>
                <td class="tdLeft">
                    
                </td>--%>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div id="dvCpeExtender3" runat="server" visible="true">
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeRouting" runat="server" CollapseControlID="pnAddtionalHeaderRouting"
                ExpandControlID="pnAddtionalHeaderRouting" TargetControlID="pnAdditionalRouting"
                ImageControlID="imgAdditional" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnAddtionalHeaderRouting" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAdditional" runat="server" ImageAlign="AbsMiddle" />
                    Routing
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative;
                        top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnAdditionalRouting" runat="server">
                <table class="tbl-content-cms">
                    <tr>
                        <td class="tdRight" style="width: 159px">
                            Send To
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSendTo" runat="server"></asp:TextBox>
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
                            Sending Reason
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
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSubmit" runat="server" CssClass="button" Text="Save " OnClick="btnSubmit_Click">
                                    </asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table style="margin-top: 5px; width: 100%;">
                    <tr>
                        <td align="center" width="100%">
                            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvForwardSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                        SkinID="WithOutPaging" AutoGenerateColumns="false" ShowFooter="false">
                                        <Columns>
                                            <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                            <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                            <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Sent_Date"
                                                HeaderText="Sent Date"></asp:BoundField>
                                            <asp:BoundField DataField="Sent_Comments" HeaderText="Sending Reason"></asp:BoundField>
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
    <br />
    <script type="text/javascript">

        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_gvCommercialInvoiceItemDetail_ctl03_hdnItemCode').value = eventArgs.get_value();

        }
    </script>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .select
        {
        }
        .style1
        {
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
