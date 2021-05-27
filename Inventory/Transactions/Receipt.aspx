<%@ Page Language="vb"
    AutoEventWireup="false"
    CodeFile="Receipt.aspx.vb"
    Inherits="WebInventory_Receipt"
    EnableViewStateMac="true"
    MasterPageFile="~/MasterPage.master"
    EnableViewState="true" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style>
        #ctl00_BodyContentPlaceHolder_TabReceipt_tabReceiptDetail_dgReceiptDetail tr:nth-child(1) td {
            font-size: 12px !important;
            font-weight: bold !important;
            text-align: center !important;
            vertical-align: middle !important;
            color: #fff !important;
            padding: 9px !important;
            height: 30px !important;
        }
    </style>
    <div class="content-header">
        <p>
            Receipt Note
        </p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
            <ContentTemplate>
                <asp:HiddenField ID="hdnROSD" runat="server"></asp:HiddenField>
                <div style="display: none">
                    <asp:TextBox ID="txtPurchaseOrder_ID" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtRec_Quantities" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtItem_IDs" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtSerial_No" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txthdnApprovalSequence" runat="server" Style="display: none;"></asp:TextBox>
                    <asp:TextBox ID="txtApprovals" runat="server" Style="display: none;"></asp:TextBox>
                </div>
                <table class="tbl-content-cms">
                    <tbody>
                        <tr>
                            <td colspan="4">
                                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:LinkButton ID="lbtnRef" runat="server" Visible="false">Print </asp:LinkButton>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <asp:HiddenField ID="hdnRoutingID" runat="server"></asp:HiddenField>

                                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:Label ID="lblReceiptID" runat="server" Text="Receipt ID"></asp:Label>
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="true"></asp:TextBox>
                            </td>

                            <td class="tdRight">Receipt Date <span class="error">*</span>
                            </td>
                            <td class="tdLeft">

                                <asp:HiddenField ID="hdnReceiptDate" runat="server" Value="" />
                                <asp:HiddenField ID="hdnReceiptTime" runat="server" Value="" />
                                <asp:TextBox ID="txtReceivingDate" runat="server" SkinID="small-textbox"
                                    MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgReceivingDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                <ajaxToolkit:CalendarExtender ID="ceReceivingDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtReceivingDate" Format="dd/MM/yyyy" PopupButtonID="imgReceivingDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RegularExpressionValidator ID="revReceiveDate" runat="server" CssClass="error"
                                    ErrorMessage="Receipt date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtReceivingDate"
                                    EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvReceiveDate" runat="server" CssClass="error" ErrorMessage="Receipt Date is required!"
                                    Display="Dynamic" ControlToValidate="txtReceivingDate" EnableClientScript="False">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                   
                            </td>

                        </tr>
                        <tr>

                            <td class="tdRight">HO / Property &nbsp </span>
                            </td>
                            <td>
                                <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                                <div style="display: none">
                                    <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                                </div>
                            </td>

                            <td class="tdRight">Document <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlDocumentID" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlDocumentID_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvDocumentID" runat="server" CssClass="error" ErrorMessage="Document is required!"
                                            Display="Dynamic" ControlToValidate="ddlDocumentID" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                        </tr>
                        <tr>

                            <td class="tdRight">

                                <asp:Label ID="lblOrgintypeID" runat="server" Visible="true" Text="Origin Type"> </asp:Label>
                            </td>
                            <td class="tdLeft">

                                <asp:DropDownList ID="ddlOriginTypeID" Enabled="false" Visible="true" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvOriginTypeID" Visible="false" ValidationGroup="Save" InitialValue="0" runat="server" CssClass="error"
                                    ErrorMessage="Origin Type is required!" Display="Dynamic" ControlToValidate="ddlOriginTypeID"
                                    EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>

                            <td class="tdRight">
                                <asp:Label ID="lbllOriginID" runat="server" Visible="true" Text="Origin"></asp:Label><span class="error"> *</span>
                            </td>

                            <td class="tdLeft">
                                <asp:HiddenField ID="hdnOriginID" runat="server" />
                                <asp:TextBox ID="txtOriginID" runat="server" AutoPostBack="true" OnTextChanged="txtOriginID_TextChanged" MaxLength="50" TabIndex="10"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvOriginID" runat="server" ControlToValidate="txtOriginID"
                                    ErrorMessage="Origin is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceOriginID" runat="server" ServiceMethod="GetOriginList"
                                    TargetControlID="txtOriginID" CompletionListElementID="Div" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedValue">
                                </asp:AutoCompleteExtender>
                                <div id="Div">
                                </div>

                            </td>

                        </tr>
                        <tr>
                            <td class="tdRight">
                                <asp:Label ID="lblStore" runat="server" Visible="true" Text="Store"></asp:Label><span class="error"> *</span>
                            </td>
                            <td class="tdLeft">

                                <asp:DropDownList ID="ddlWarehouseID" Visible="true" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvWarehouseID" Visible="false" InitialValue="0" ValidationGroup="Save" runat="server" CssClass="error" ErrorMessage="Warehouse is required!"
                                    Display="Dynamic" ControlToValidate="ddlWarehouseID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>

                            <td class="tdRight">Import Ref No.
                            </td>
                            <td class="tdLeft">

                                <asp:TextBox ID="txtIssueRef" runat="server" MaxLength="20"></asp:TextBox>

                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td></td>
                            <td class="tdRight">
                                <asp:Label ID="isClosed" runat="server" Text="Closed" Visible="false"> </asp:Label>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkIsClosed" runat="server" Enabled="false" Visible="false"></asp:CheckBox>
                            </td>
                        </tr>
                        <tr>

                            <td colspan="3">
                                <asp:TextBox ID="txtOrderForDetail" Style="width: 77.5%; height: 32px;" runat="server" TextMode="MultiLine" Enabled="false" Visible="false"></asp:TextBox>
                            </td>
                        </tr>

                    </tbody>
                </table>
                <br />

                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server"
                            CollapseControlID="pnlCollapsible_SourceDetail" ExpandControlID="pnlCollapsible_SourceDetail"
                            TargetControlID="pnlSourceDetail" ImageControlID="ImgSourceDetail" Enabled="true"
                            ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                            Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                        </ajaxToolkit:CollapsiblePanelExtender>
                        <asp:Panel ID="pnlCollapsible_SourceDetail" runat="server" CssClass="collapsible-header">
                            <p class="p" style="cursor: pointer;">
                                <asp:Image ID="ImgSourceDetail" runat="server" ImageAlign="AbsMiddle" />
                                <span style="position: relative; left: 5px;">PO Detail</span>
                                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
                            </p>
                        </asp:Panel>
                        <asp:Panel ID="pnlSourceDetail" runat="server">
                            <div style="margin-bottom: 10px; height: 180px; overflow-x: hidden">
                                <asp:GridView ID="gvReceiptSourceDetail" runat="server" ShowFooter="True" AutoGenerateColumns="false"
                                    AutoGenerateSelectButton="false" DataKeyNames="Transaction_ID" AllowPaging="false" SkinID="WithOutPaging">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkselect" runat="server" UseContextKey="True" Checked='<%# (Eval("Checked")) %>' onclick="onclickChkTrunsactionID(this)"></asp:CheckBox>

                                                <div style="display: none;">
                                                    <table>
                                                        <asp:Label ID="ID" Text='<%# Eval("Purchase_Order_ID")%>' runat="server"></asp:Label>
                                                        <asp:Label ID="lblBranch_ID" Text='<%# Eval("Branch_ID")%>' runat="server"></asp:Label>
                                                    </table>
                                                </div>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="PO ID">
                                            <ItemTemplate>
                                                <a href='<%# "../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&POID=" + DataBinder.Eval(Container.DataItem,"Purchase_Order_ID").ToString %>'
                                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Transaction_ID").ToString %>);" target="_blank">
                                                    <%# DataBinder.Eval(Container.DataItem, "Transaction_ID").ToString%>
                                                </a>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="HO / Property">
                                            <ItemTemplate>
                                                <%#Container.DataItem("Branch_Name")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <table cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                            <ContentTemplate>

                                                <asp:Button ID="btnLoadItems" runat="server" ValidationGroup="Save" Width="100px" CssClass="button" Text="Add Item"
                                                    Visible="false"></asp:Button>

                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td align="center">

                            <asp:DropDownList ID="ddlSourceType" runat="server">
                                <asp:ListItem>PO</asp:ListItem>
                            </asp:DropDownList>
                            <asp:Button ID="btnAddItem" AccessKey="I" runat="server" CssClass="Button" Text="Load Item"></asp:Button>
                        </td>
                    </tr>
                </table>

                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>

                        <ajaxToolkit:CollapsiblePanelExtender ID="cpeReceiptDetail" runat="server"
                            CollapseControlID="pnlCollapsible_ReceiptDetail" ExpandControlID="pnlCollapsible_ReceiptDetail"
                            TargetControlID="pnlReceiptDetail" ImageControlID="ImgRceiptDetail" Enabled="true"
                            ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                            Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                        </ajaxToolkit:CollapsiblePanelExtender>
                        <asp:Panel ID="pnlCollapsible_ReceiptDetail" runat="server" CssClass="collapsible-header">
                            <p class="p" style="cursor: pointer;">
                                <asp:Image ID="ImgRceiptDetail" runat="server" ImageAlign="AbsMiddle" />
                                <span style="position: relative; left: 5px;">Receipt Detail</span>
                                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px;" />
                            </p>
                        </asp:Panel>

                        <asp:Panel ID="pnlReceiptDetail" runat="server" CssClass="tbl-content-cms">
                            <div style="margin-bottom: 10px; height: 350px; overflow-y: scroll; overflow-x: hidden">
                                <asp:DataGrid ID="dgReceiptDetail" runat="server" PageSize="25" AutoGenerateColumns="False"
                                    DataKeyField="UniqueID">
                                    <Columns>
                                        <asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit" Visible="false">
                                            <ItemStyle Width="30px"></ItemStyle>
                                        </asp:EditCommandColumn>
                                        <asp:TemplateColumn>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnDel" Text="Delete" runat="server" CommandName="Delete" Visible="false"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="S.No.">
                                            <ItemTemplate>
                                                <%#Container.DataItem("SNo")%>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="PO ID">
                                            <ItemTemplate>
                                                <%#Container.DataItem("i_PO_Transaction_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Over Group Category">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCategory_Name" runat="server" Text='<%# Container.DataItem("Category_Name")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="PO_Item_Detail_ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPO_Item_Detail_ID" runat="server" Text='<%# Container.DataItem("iPO_Item_Detail_ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="PO_Transaction_ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPO_Transaction_ID" runat="server" Text='<%# Container.DataItem("i_PO_Transaction_ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Item ID">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItem_ID" runat="server" Text='<%# Container.DataItem("Item_ID")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Item Name">
                                            <ItemTemplate>
                                                <%#  Container.DataItem("Item_Name") %>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtItem" runat="server" OnTextChanged="txtitem_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" ServiceMethod="GetItemList"
                                                    TargetControlID="txtItem" CompletionInterval="0" EnableCaching="True" MinimumPrefixLength="1"
                                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                    CompletionSetCount="30" UseContextKey="True">
                                                </asp:AutoCompleteExtender>
                                                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />

                                                <asp:RequiredFieldValidator ID="rfvItem" runat="server" CssClass="error" EnableClientScript="False"
                                                    ControlToValidate="txtItem" ErrorMessage="Item is required!" EnableViewState="False"
                                                    Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Description" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                                            <ItemTemplate>
                                                <%#  Container.DataItem("Description") %>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="Add_Description" MaxLength="500" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="Edit_Description" MaxLength="500" runat="server"
                                                    Text='<%# Container.DataItem("Description")%>'></asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Serial No.">
                                            <ItemTemplate>

                                                <asp:TextBox ID="txtSerialNo" runat="server" Width="120px" Text='<%# Container.DataItem("Serial_No")%>'></asp:TextBox>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="Add_SerialNo" runat="server" Width="120px"></asp:TextBox>
                                            </FooterTemplate>
                                            <EditItemTemplate>
                                                <asp:TextBox ID="Edit_SerialNo" Width="120px" MaxLength="30" Text='<%# Container.DataItem("Serial_No") %>'
                                                    runat="server">
                                                </asp:TextBox>
                                            </EditItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Ordered Qty">
                                            <ItemTemplate>
                                                <asp:Label ID="lblOrdered_Quantity" runat="server" Text='<%# Container.DataItem("Ordered_Quantity")%>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Balance Qty">
                                            <ItemTemplate>
                                                <%# String.Format("{0:N0}", Container.DataItem("POBalanceQty"))%>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="Balance_Qty" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Received Qty">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtReceived_Qty" SkinID="small-textboxNumeric" runat="server" Width="50px" Text='<%# String.Format("{0:N0}", Container.DataItem("iReceived_Qty"))%>'></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="ftetxtReceived_Qty" runat="server" TargetControlID="txtReceived_Qty"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="Add_Received_Qty" SkinID="small-textboxNumeric" runat="server" Width="50px"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteAdd_Received_Qty" runat="server" TargetControlID="Add_Received_Qty"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </FooterTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Tolerance Qty">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txttoleranceqty" runat="server" SkinID="small-textboxNumeric" Width="50px" Text='<%# Container.DataItem("Tolerance_Qty")%>'></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="ftetoleranceqty" runat="server" TargetControlID="txttoleranceqty"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txttoleranceqty" runat="server" SkinID="small-textboxNumeric" Width="50px"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="ftetoleranceqty" runat="server" TargetControlID="txttoleranceqty"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </FooterTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="UOM">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" Text='<%# Container.DataItem("Measurement_Type")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Unit Price">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUnit_price" runat="server" Text='<%# String.Format("{0:0.##}", Container.DataItem("Unit_price"))%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Total Price">
                                            <ItemTemplate>

                                                <asp:Label ID="lblTotal_Value" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("Total_Value"))%>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateColumn>


                                        <asp:TemplateColumn HeaderText="Manufacturing Date">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtManufacturingDate" runat="server" SkinID="small-textbox"
                                                    MaxLength="10" Width="100px" Text='<%# Container.DataItem("Manufacturing_Date")%>'></asp:TextBox>
                                                <asp:Image ID="imgManufacturingDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                                <ajaxToolkit:CalendarExtender ID="ceManufacturingDate" CssClass="MyCalendar ah-calendar-fix" runat="server"
                                                    TargetControlID="txtManufacturingDate" Format="dd/MM/yyyy" PopupButtonID="imgManufacturingDate">
                                                </ajaxToolkit:CalendarExtender>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>

                                        <asp:TemplateColumn HeaderText="Expiry Date">
                                            <ItemTemplate>
                                                <div style="position: relative">
                                                    <asp:TextBox ID="txtExpiryDate" runat="server" SkinID="small-textbox"
                                                        MaxLength="10" Width="100px" Text='<%# Container.DataItem("Expiry_Date")%>'></asp:TextBox>
                                                    <asp:Image ID="imgExpiryDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                                    <ajaxToolkit:CalendarExtender ID="ceExpiryDate" CssClass="MyCalendar" runat="server"
                                                        TargetControlID="txtExpiryDate" Format="dd/MM/yyyy" PopupButtonID="imgExpiryDate">
                                                    </ajaxToolkit:CalendarExtender>
                                                </div>
                                            </ItemTemplate>

                                        </asp:TemplateColumn>


                                        <asp:TemplateColumn HeaderText="Warranty Period">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtWarrantyperiod" runat="server" CssClass="textBoxRightSmall1" SkinID="small-textboxNumeric" Width="50px" Text='<%# Container.DataItem("Warranty_Period")%>'></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteWarrantyperiod" runat="server" TargetControlID="txtWarrantyperiod"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </ItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtWarrantyperiod" runat="server" CssClass="textBoxRightSmall1" SkinID="small-textboxNumeric" Width="50px"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="fteWarrantyperiod" runat="server" TargetControlID="txtWarrantyperiod"
                                                    FilterType="Numbers">
                                                </asp:FilteredTextBoxExtender>
                                            </FooterTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn HeaderText="Is Serialized">
                                            <ItemTemplate>
                                                <asp:Label ID="lblIsSerialized" runat="server" Text='<%# Container.DataItem("Is_Serialized")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                    </Columns>
                                </asp:DataGrid>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                <ContentTemplate>
                                    <table style="margin: 0px 0px 0px 523px">
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="UpdatePanel3171" runat="server">
                                                    <ContentTemplate>
                                                        <asp:Button ID="btnCalculateTotalPrice" runat="server" CssClass="button" OnClick="btnCalculateTotalPrice_Click"
                                                            Text="Calculate Value" Width="170px" />
                                                        <asp:HiddenField ID="hdnBudgeted_Value" runat="server" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </asp:Panel>

                    </ContentTemplate>
                </asp:UpdatePanel>

                <asp:TabContainer ID="TabReceipt" runat="server" ActiveTabIndex="1" Width="100%"
                    CssClass="Tab" ScrollBars="None">

                    <asp:TabPanel runat="server" HeaderText="PO Detail" ID="tabPanelPO" Visible="false">
                        <ContentTemplate>
                            <asp:ListView ID="lvReceiptTemplate" runat="server">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" style="width: 100%;" cellspacing="0">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th></th>
                                                        <th>S.No.
                                                        </th>
                                                        <th>Item ID
                                                        </th>
                                                        <th style="width: 150px">Item Name
                                                        </th>
                                                        <th style="width: 150px">Description
                                                        </th>
                                                        <th>Serial No.
                                                        </th>
                                                        <th>Ord Qty
                                                        </th>
                                                        <th>Unit Price
                                                        </th>
                                                        <th>Tot Rec
                                                        </th>
                                                        <th>Rec Qty
                                                        </th>

                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                        <td>
                                            <asp:Button ID="btnAdd" runat="server" CommandName="AddItem" Text="Add" CommandArgument='<%# eval("Item_ID")  +","+ eval("Transaction_ID") %>'
                                                ValidationGroup="receipttemplate" />
                                            <asp:HiddenField ID="hdnFEDRate" runat="server" Value='<%# eval("FED_Rate") %>' />
                                            <asp:HiddenField ID="hdnTaxRate" runat="server" Value='<%# eval("Tax_Rate") %>' />
                                            <asp:HiddenField ID="hdnUnitPrice" runat="server" Value='<%# eval("Unit_Price") %>' />
                                            <asp:HiddenField ID="hdnItem_ID" runat="server" Value='<%# eval("Item_ID") %>' />
                                        </td>
                                        <td>
                                            <%#Eval("SNo")%>
                                        </td>
                                        <td>
                                            <%#Eval("Item_ID")%>
                                        </td>
                                        <td>
                                            <%#Eval("Name")%>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtDesc" runat="server" MaxLength="500" Text='<%# eval("Item_Description") %>'></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSerialNo" MaxLength="50" runat="server" Text=""></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblOrderedQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Ordered_Quantity"))%>'></asp:Label>
                                        </td>

                                        <td>
                                            <asp:Label ID="lblUnitPrice" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Unit_Price"))%>'></asp:Label>
                                        </td>

                                        <td>
                                            <asp:Label ID="lblReceiveCount" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Receive_Count"))%>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtReceiveQuantity" SkinID="small-textboxNumeric" Width="50px" MaxLength="10"
                                                runat="server" Text="0"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="fteRecQuantity" runat="server" TargetControlID="txtReceiveQuantity"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" ControlToValidate="txtReceiveQuantity"
                                                ErrorMessage="Quantity is required!" Text="*" Display="Dynamic" ValidationGroup="receipttemplate"></asp:RequiredFieldValidator>
                                        </td>
                                        <td>
                                            <asp:Label ID="Transaction_ID" Visible="false" runat="server" Text='<%# Eval("Transaction_ID")%>'></asp:Label>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel runat="server" Visible="False" HeaderText="Costing" ID="tabPanelFinancialSummary">
                        <ContentTemplate>

                            <asp:ListView ID="lvFinancialSummary" Visible="False" runat="server" DataKeyNames="ID">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" class="tablestyle" cellspacing="0"
                                                    width="100%">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th style="width: 60px">Item ID
                                                        </th>
                                                        <th style="width: 200px">Item Name
                                                        </th>
                                                        <th style="width: 120px">Description
                                                        </th>
                                                        <th>Rec Qty
                                                        </th>
                                                        <th>Unit Price
                                                        </th>
                                                        <th>Total Value
                                                        </th>
                                                        <th>GST %
                                                        </th>
                                                        <th>FED %
                                                        </th>
                                                        <th>Handling Charges
                                                        </th>
                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnAdd" runat="server" CommandName="AddItem" Text="Update" />
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                        <td>
                                            <%#Eval("Item_ID")%>
                                        </td>
                                        <td>
                                            <%#Eval("Name")%>
                                        </td>
                                        <td>
                                            <%#Eval("Description")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblReceiveQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Receive_Quantity"))%>'></asp:Label>
                                            <asp:Label ID="lblMeasurementType" runat="server" Text='<%# Eval("Measurement_Type")%>'></asp:Label>
                                        </td>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtUnitPrice" SkinID="small-textboxNumeric" runat="server" Text='<%# String.Format("{0:#.##}",Eval("Unit_Price"))%>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtUnitPrice" runat="server"
                                                TargetControlID="txtUnitPrice" FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTotalValue" SkinID="small-textboxNumeric" runat="server" Text='<%# String.Format("{0:#.##}",Eval("Total_Value"))%>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5txtTotalValue" runat="server"
                                                TargetControlID="txtTotalValue" FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTaxRate" SkinID="small-textboxNumeric" runat="server" Text='<%# String.Format("{0:#.##}",Eval("Tax_Rate"))%>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtTaxRate"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFedRate" SkinID="small-textboxNumeric" runat="server" Text='<%# String.Format("{0:#.##}",Eval("Fed_Rate"))%>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtFedRate"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txthandlingCharges" SkinID="small-textboxNumeric" runat="server"
                                                Text='<%# String.Format("{0:#.##}",Eval("Handling_Charges"))%>'></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txthandlingCharges"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyItemTemplate>
                                    There is no Item in the Receipt list
                                </EmptyItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel runat="server" ID="tabExpenseDetail" HeaderText="Other Expenses" Visible="false">
                        <ContentTemplate>

                            <center>
                                <asp:ListView ID="lvExpenseType" runat="server" Visible="False" InsertItemPosition="LastItem">
                                    <LayoutTemplate>
                                        <table id="Table2" runat="server" border="0" width="500px">
                                            <tr id="Tr1" runat="server">
                                                <td id="Td1" runat="server">
                                                    <table id="itemPlaceholderContainer" runat="server" class="tablestyle" cellspacing="0"
                                                        width="100%">
                                                        <tr id="Tr2" runat="server" class="Header-Class">
                                                            <th></th>
                                                            <th style="width: 200px">Expense Type
                                                            </th>

                                                            <th>Amount
                                                            </th>
                                                            <th>Remarks
                                                            </th>
                                                        </tr>
                                                        <tr id="itemPlaceholder" runat="server">
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </LayoutTemplate>
                                    <ItemTemplate>
                                        <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                            <td>
                                                <div style="width: 90px">
                                                    <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="Edit" CommandArgument='<%# eval("Receipt_Expense_Detail_ID") %>' />
                                                    <asp:Button ID="btnDelete" runat="server" CommandName="Delete" Text="Delete" CommandArgument='<%# eval("Receipt_Expense_Detail_ID") %>' />
                                                </div>
                                            </td>
                                            <td>
                                                <%#Eval("Expense_Type_Name")%>
                                            </td>

                                            <td>
                                                <asp:Label ID="lblExpenseAmount" runat="server" Text='<%#String.Format("{0:N2}", Eval("Expense_Amount"))%>'></asp:Label>
                                            </td>

                                            <td>
                                                <asp:Label ID="lblRemarks" runat="server" Text='<%#String.Format("{0:N2}", Eval("Remarks"))%>'></asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <tr class="selectedrowstyle">
                                            <td style="width: 200px">
                                                <asp:Button ID="UpdateButton" runat="server" CommandName="Update" CommandArgument='<%#  Eval("Receipt_Expense_Detail_ID") %>'
                                                    Text="Update" />
                                                <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" CausesValidation="false"
                                                    Text="Cancel" />
                                            </td>
                                            <td>
                                                <asp:DropDownList SkinID="WithOutJquery" runat="server" ID="ddlExpenseType"
                                                    DataValueField="Expense_Type_ID" DataTextField="Expense_Type_Name" DataSource='<%# fillddlExpenseType()%>'
                                                    SelectedValue='<%# Eval("Expense_Type_ID") %>' />
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txtExpenseAmount" SkinID="small-textboxNumeric" runat="server"
                                                    Text='<%# string.Format("{0:F2}",Eval("Expense_Amount")) %>'></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtExpenseAmount" runat="server"
                                                    TargetControlID="txtExpenseAmount" FilterType="Custom" ValidChars=".0123456789" />
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtRemarksEdit" runat="server"
                                                    Text='<%# Eval("Remarks") %>'></asp:TextBox>
                                            </td>
                                        </tr>
                                    </EditItemTemplate>
                                    <InsertItemTemplate>
                                        <tr valign="middle" class="footerstyle">

                                            <td>
                                                <asp:DropDownList AppendDataBoundItems="true" SkinID="WithOutJquery"
                                                    OnInit="ddlExpenseType_Init" runat="server" ID="ddlExpenseType" DataValueField="Expense_Type_ID"
                                                    DataTextField="Expense_Type_Name">
                                                    <asp:ListItem Text="-- Select --" Value=""></asp:ListItem>
                                                </asp:DropDownList>
                                            </td>

                                            <td>
                                                <asp:TextBox ID="txtExpenseAmount" runat="server" SkinID="small-textboxNumeric"
                                                    Text="0.00"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtExpenseAmount" runat="server"
                                                    TargetControlID="txtExpenseAmount" FilterType="Custom" ValidChars=".0123456789" />
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtRemarks" runat="server" Text=""></asp:TextBox>
                                            </td>
                                        </tr>
                                    </InsertItemTemplate>
                                </asp:ListView>
                            </center>
                        </ContentTemplate>
                    </asp:TabPanel>
                </asp:TabContainer>
                <br />
                <asp:UpdatePanel ID="updpnlCompute" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnAvgUnitPrice" AccessKey="A" Visible="false" runat="server" CssClass="Button" Text="Average Price"
                            align="left"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>


                <div id="trNetAmountdetails" runat="server" visible="false">
                    Total Value:<asp:TextBox ID="txtTotalValue" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="95px" />&nbsp;
                            GST Amount:<asp:TextBox ID="txtTotalTax" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="95px" />&nbsp;
                            FED Amount:<asp:TextBox ID="txtTotalFed" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="95px" />&nbsp;
                            Handling Charges:<asp:TextBox ID="txtTotalHandlingCharges" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="95px" />&nbsp;
                            <br />
                    <br />
                    Total Amount:<asp:TextBox ID="txtTotalAmount" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="95px" />&nbsp;
						Advance %:<asp:TextBox ID="txtAdvanceRate" Width="40px" CssClass="textBoxRight" runat="server" Text="0"></asp:TextBox>
                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtAdvanceRate" FilterType="Custom" ValidChars=".1234567890" />

                    Advance:<asp:TextBox ID="txtAdvance" runat="server" Text="0" CssClass="textBoxRight" Width="75px"></asp:TextBox>&nbsp;
						Total Expense:<asp:TextBox ID="txtExpense" runat="server" Text="0" ReadOnly="true" CssClass="textBoxRight" Width="75px"></asp:TextBox>&nbsp;
                    
                </div>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div style="float: left; margin-left: 35px;">
                            <asp:RadioButton ID="rdbFullQtyReceived" Text="Full Quantity Received"
                                runat="server" GroupName="A" Enabled="False" Visible="false" />
                            <asp:RadioButton ID="rdbPartialQtyReceived" Text="Partial Quantity Received"
                                runat="server" GroupName="A" Enabled="False" Visible="false" />
                        </div>
                        <div style="float: right; margin-right: 187px;">
                            <asp:TextBox ID="txtNetAmount" runat="server" Text="0" Visible="False" ReadOnly="true"
                                SkinID="small-textboxNumeric"></asp:TextBox>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div id="Div1" runat="server">
                    <asp:CollapsiblePanelExtender ID="cepAttachmentDetail" runat="server"
                        CollapseControlID="pnlCollapsible_AttachmentDetailsHeader"
                        Collapsed="True"
                        CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_AttachmentDetailsHeader"
                        ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="AttachmentImg"
                        TargetControlID="pnlCollapsible_AttachmentDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetailsHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="AttachmentImg" runat="server" ImageAlign="AbsMiddle" />
                            Attachment
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetails" runat="server" CssClass="tbl-content-cms">
                        <asp:UpdatePanel ID="asdf" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True"
                                    DataKeyNames="Receipt_Attachment_Detail_ID" AutoGenerateColumns="False" CssClass="Marginsetting">
                                    <Columns>
                                        <asp:TemplateField>
                                            <FooterTemplate>
                                                <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="gvAttachmentDetail"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnAttachmentDel" runat="server" CausesValidation="false" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID">
                                            <ItemTemplate>
                                                <%#Container.DataItem("Receipt_Attachment_Detail_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment Type">
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" runat="server" DataValueField="AMR_Attachment_Type_ID"
                                                    DataTextField="AMR_Attachment_Type_Name" DataSource='<%#fillddlDCAttachmentType()%>' />
                                                <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("AMR_Attachment_Type_Name")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment">
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuAttachmentAdd" runat="server" Width="250px" />
                                                <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hlAttachmentView" runat="server" NavigateUrl='<%#"../ReceiptAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment")%>'
                                                    Target="_blank">View</asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Attachment Ref No.">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Container.DataItem("Attachment_Ref_No") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("Attachment_Ref_No")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="gvAttachmentDetail" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>
                <br />
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_Signatories"
                    ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
                    ImageControlID="pnlCollapsible_Signatories_Image1" Enabled="true" ExpandDirection="Vertical"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer; margin-left: -3px;">
                        <asp:Image ID="pnlCollapsible_Signatories_Image1" runat="server" ImageAlign="AbsMiddle" />
                        Approval
                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlSignatories" runat="server">
                    <table class="tbl-content-cms">
                        <tr>
                            <td class="tdRight" style="width: 155px;">Prepared By
                            </td>
                            <td class="tdLeft">

                                <asp:TextBox ID="txtPreparedBy" runat="server" CssClass="textBoxLeft" MaxLength="30"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server"
                                    CssClass="error" ErrorMessage="Prepared By is required!" Display="Dynamic" ControlToValidate="txtPreparedBy"
                                    EnableClientScript="False">*</asp:RequiredFieldValidator>

                                <asp:TextBox ID="txtPreparedDate" runat="server" CssClass="textBoxLeft" MaxLength="10"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revPreparedDate"
                                    runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy!"
                                    Display="Dynamic" ControlToValidate="txtPreparedDate" EnableClientScript="False"
                                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                        ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
                                        Display="Dynamic" ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <asp:TextBox ID="txtGivenBy" runat="server" CssClass="textBoxLeft"
                            MaxLength="30" ReadOnly="True"></asp:TextBox>

                        <asp:TextBox ID="txtGivenDate" runat="server" CssClass="textBoxLeft"
                            MaxLength="10" ReadOnly="True"></asp:TextBox>
                        <asp:CheckBox ID="chkGivenByApproved" runat="server" Text="Accepted"></asp:CheckBox>

                        <tr>
                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblCheckedby" runat="server" Visible="false"> </asp:Label>
                                <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtCheckedBy" runat="server" CssClass="textBoxLeft" MaxLength="30" ReadOnly="True" Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtCheckedDate" runat="server" CssClass="textBoxLeft" MaxLength="10" ReadOnly="True" Visible="false"></asp:TextBox>
                                &nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chkCheckedByApproved" runat="server" Text="Approved" Enabled="false" Visible="false"></asp:CheckBox>
                            </td>
                        </tr>

                        <tr>
                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblApprovedBy2" runat="server" Visible="False"></asp:Label>
                            </td>

                            <td class="tdLeft">
                                <asp:TextBox ID="txtApprove2By" runat="server" CssClass="textBoxLeft" MaxLength="30" ReadOnly="True" Visible="false"></asp:TextBox>
                                <asp:TextBox ID="txtApprove2Date" runat="server" CssClass="textBoxLeft" MaxLength="10" ReadOnly="True" Visible="false"></asp:TextBox>
                                &nbsp;&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chkApprove2ByApproved" runat="server" Text="Approved" Visible="false"></asp:CheckBox>

                            </td>
                        </tr>

                        <tr>
                            <td class="tdRight">
                                <asp:Label ID="lblApprovedBy3" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlApproved3By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtApprove3Date" runat="server" Visible="False"></asp:TextBox>

                                        <asp:DropDownList ID="ddlIsddlApproval3" runat="server" onchange="SelectedApprovalSequence('Approval3')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                            <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <%--                        <tr>
                            <td class="tdRight" style="width: 155px;">Send to
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                                    <ContentTemplate>

                                        <asp:TextBox ID="txtSendTo" runat="server" AutoPostBack="False"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="aceAB" TargetControlID="txtSendTo" ServiceMethod="GetEmployeeList"
                                            CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionSetCount="1000" OnClientItemSelected="IAmSelectedSendTo" runat="server"
                                            UseContextKey="True">
                                        </asp:AutoCompleteExtender>
                                        <div id="AutoCompleteMyElement2">
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>--%>
                        <%--                        <tr>
                            <td class="tdRight">Justification
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSendingReason" runat="server" CssClass="textBoxLeft" Width="588px"
                                            TextMode="MultiLine" Rows="1" ReadOnly="True"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>--%>
                        <tr>
                            <td class="tdRight" style="width: 250px">Comment / Justification
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSendingReasonEdit" runat="server" CssClass="textBoxLeft" Width="588px"
                                            TextMode="MultiLine" Rows="1"> </asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdCenter" colspan="2">
                                <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                                    <ContentTemplate>
                                        <asp:ValidationSummary ID="vsReceipt" runat="server" CssClass="error" Width="473px"
                                            ShowMessageBox="True"></asp:ValidationSummary>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr>
                            <td colspan="20" align="center">

                                <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="Save" CausesValidation="true" EnableViewState="false" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnApprove" runat="server" Visible="false" OnClientClick="SelectedApprovalSequence('Approve')" CssClass="button" CausesValidation="true" EnableViewState="false" ValidationGroup="Save" Text="Approve" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnSentBack" runat="server" Visible="false" OnClientClick="SelectedApprovalSequence('Send Back To Initiator')" CausesValidation="true" EnableViewState="false" CssClass="button" ValidationGroup="Save" Text="Send Back To Initiator" OnClick="btnSave_Click"></asp:Button>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                    </table>
                </asp:Panel>
                <br />
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals"
                    ExpandControlID="pnlCollapsible_Approvals" TargetControlID="pnlApprovals" ImageControlID="pnlCollapsible_Approvals_Image1"
                    Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Approvals" Visible="true" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="pnlCollapsible_Approvals_Image1" runat="server" ImageAlign="AbsMiddle" />
                        Routing
                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlApprovals" runat="server">
                    <table class="tbl-content-cms1">
                        <asp:GridView ID="gvForwardSummary" Width="100%" runat="server" AutoGenerateSelectButton="false"
                            AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                <asp:BoundField DataField="Routing_Sent_To" HeaderText="Sent To"></asp:BoundField>
                                <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Sent_Date"
                                    HeaderText="Sent Date"></asp:BoundField>
                                <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </table>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
    <script language="javascript" type="text/javascript">
        function NavigatePage() {
            window.location.href = 'javascript:history.go(-1)';
        }
        function NewPage() {
            var queryString;
            queryString = window.location.toString() + "/phforminprocess.jsp?PHFRef=" + document.forms["frmReceipt"].item["ddlPHFRef"]
            window.open(queryString, '', 'left=215,top=190,height=500,width=400,resizable=no,scrollbars');
        }


        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_TabReceipt_tabReceiptDetail_dgReceiptDetail_ctl02_hdnItemCode').value = eventArgs.get_value();
        }
        function ServiceSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_hdnServiceCode').value = eventArgs.get_value();
        }

    </script>
    <script type="text/javascript">
        function IAmSelectedSendTo(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>

    <script type="text/javascript">
        function IAmSelectedSourceRefNo(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>


    <script type="text/javascript">

        function IAmSelectedPO(source, eventArgs) {
            var name = source._element.value;
        }

        function SelectedApprovalSequence(selected) {

            $("#<%=txtApprovals.ClientID%>").val(selected);
        }

        function onclickChkTrunsactionID(s, e) {

            var Transaction_ID = $("#<%=txtPurchaseOrder_ID.ClientID%>").val();


            var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;

            if (s.checked == true) {

                if (Transaction_ID) {

                    $("#<%=txtPurchaseOrder_ID.ClientID%>").val(Transaction_ID + "," + GetSelectedValue);

                }

                else {
                    $("#<%=txtPurchaseOrder_ID.ClientID%>").val(GetSelectedValue)


                }
            }
            else {

                var RemoveTransaction_ID = Transaction_ID.replace(GetSelectedValue, '');
                $("#<%=txtPurchaseOrder_ID.ClientID%>").val(RemoveTransaction_ID)


            }

        }

        function SelectedValue(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnOriginID.ClientID%>');
            DepCode.value = evalue;
            var name = source._element.value.split(' | ');
            DepCode.value = name[0].trim();
            source._element.value = name[1].trim();
        }

    </script>
</asp:Content>
