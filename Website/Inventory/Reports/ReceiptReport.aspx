<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ReceiptReport.aspx.cs" Inherits="ReceiptReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Receipt Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnReceiptID" runat="server" />
                        <asp:HiddenField ID="hdnOriginID" runat="server" />
                        <asp:HiddenField ID="hdnPOID" runat="server" />
                        <asp:HiddenField ID="hdnItemID" runat="server" />
                        <asp:HiddenField ID="hdnItemPopupSearch" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Receipt ID</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtReceiptID" runat="server"></asp:TextBox>
                        <%--<asp:AutoCompleteExtender ID="aceReceiptID" runat="server" ServiceMethod="GetReceiptIDList"
                            TargetControlID="txtReceiptID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedReceiptID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>--%>

                    </td>
                    <td class="tdRight">Receipt Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlReceiptType" runat="server">
                        </asp:DropDownList>
                    </td>


                    <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStore" runat="server">
                        </asp:DropDownList>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Origin Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Origin</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtOrigin" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceOrigin" runat="server" ServiceMethod="GetUserList"
                            TargetControlID="txtOrigin" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOriginID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>

                    <td class="tdRight">PO ID</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                        <%--<asp:AutoCompleteExtender ID="acePOID" runat="server" ServiceMethod="GetPurchaseOrderList"
                            TargetControlID="txtPOID" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedPOID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>--%>

                    </td>
                    <td class="tdRight">Item Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlRootCategoryID" Enabled="false" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                     <td></td>
                    <td>
                        <asp:Button ID="btnPopup" runat="server" Text="Search by Multiple Item / Article" OnClick="btnPopup_Click" UseSubmitBehavior="false" CausesValidation="true" />
                    </td>
                    <td class="tdRight">Item / Article</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemID" Enabled="false" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemID" runat="server" ServiceMethod="GetAllItemList"
                            TargetControlID="txtItemID" CompletionListElementID="Div4" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemListID">
                        </asp:AutoCompleteExtender>
                        <div id="Div4">
                        </div>

                    </td>
                    <td class="tdRight">Serial No.
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtserialNo" runat="server" MaxLength="10" Enabled="false" ReadOnly="false"></asp:TextBox>
                    </td>


                    <td class="tdRight">Closed
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlLastApproved" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Closed" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Closed" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>


                </tr>

                <tr>

                    <td class="tdRight">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Payment Advice Status</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlInvGenration" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Generated" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Generated" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Stock</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStock" Enabled="false" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Stock" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Stock" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">IDs Post
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlIDSPosted" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Posted" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Un-posted" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Expenditure Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpType" Enabled="false" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Delivery Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlDeliveryStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Delivery on Time" Value="Delivery on Time"></asp:ListItem>
                            <asp:ListItem Text="Time Breach" Value="Time Breach"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">MFF Post
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPost" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Posted" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Un-posted" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ErrorMessage="From Date is required." ControlToValidate="txtFromDate"></asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" OnCheckedChanged="ChkShowArticles_CheckedChanged" AutoPostBack="true" runat="server" />
                    </td>

                    <td class="tdRight">Checked By
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCheckedBy" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Checked" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Un-Checked" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                   
                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ErrorMessage="To Date is required." ControlToValidate="txtToDate"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>

                </tr>
            </table>
             <table cellpadding="0" cellspacing="0" width="100%" border="0">
                <tr>
                    <td style="width: 545px;"></td>
                    <td>
                        <div style="display: none">
                            <asp:Button ID="Cancel" runat="server" Text="Cancel" />
                        </div>

                        <div style="height: 10px;">

                            <ajaxToolkit:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panl1" BehaviorID="modalbehavior" TargetControlID="btnPopup"
                                CancelControlID="Cancel" BackgroundCssClass="Background_AZ" OkControlID="btnPopup" OnCancelScript="cancelClick();">
                            </ajaxToolkit:ModalPopupExtender>

                            <asp:Panel ID="Panl1" runat="server" CssClass="Popup_AZ">

                                <div class="Item-Dailog-content-header">
                                    <div style="width: 146px !important">
                                        <p>
                                            Item / Article Search
                                        </p>
                                    </div>
                                    <div style="display: block;">

                                        <div class="AHSearchWrapper" style="margin: -30px -2px -3px 165px; width: 600px">

                                            <asp:TextBox
                                                ID="txtSearchGlobally"
                                                runat="server"
                                                SkinID="ah-textbox-dashboard"
                                                placeholder="Search by Item / Article Name"
                                                MaxLength="100">
                                            </asp:TextBox>

                                            <asp:AutoCompleteExtender ID="aceSearchByItem" runat="server" ServiceMethod="GetTransactionByItemName"
                                                TargetControlID="txtSearchGlobally" CompletionListElementID="DivPopupSearch" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedItemIDPopup">
                                            </asp:AutoCompleteExtender>

                                            <asp:Button
                                                ID="btnPopupSearch"
                                                runat="server"
                                                SkinID="ah-btn-dashboard"
                                                Text="Search" OnClick="btnPopupSearch_Click" />

                                        </div>
                                        <div id="DivPopupSearch" style="width: 290px !important;">
                                        </div>
                                    </div>

                                    <span style="font-size: 12px; float: left; margin-top: -66px;">

                                        <asp:Label ID="lblerror2" runat="server" CssClass="error"></asp:Label>

                                    </span>

                                    <span id="ahDropDownClose">

                                        <i class="fa fa-times-circle" style="font-size: 24px; float: right; margin-top: -70px;" onclick="cancelClick();return false;" aria-hidden="true"></i>
                                    </span>

                                </div>
                                <div style="display: none">
                                    <asp:TextBox ID="txtItemsID" runat="server"></asp:TextBox>
                                </div>

                                <div class="ButtongSettings">
                                    <asp:Button ID="AddnClose" runat="server" Text="Add selected item & Close" UseSubmitBehavior="false" OnClick="AddnClose_Click" CssClass="ButtongSettings" />
                                </div>
                                <div id="DivhidenShow" runat="server" style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 11px 12px 4px 0px; padding: 0;"></div>

                                <div style="width: 895px; position: relative; margin-top: 6px">
                                    <asp:GridView ID="MultiItemsPopup" AllowPaging="False" EmptyDataText="No item is available." DataKeyNames="Item_ID" AutoGenerateColumns="false" SkinID="WithOutPaging" runat="server">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkItemID" Checked='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem,"StatusID")) %>' runat="server" onclick="OnselectedValueDisplayintextbox(this)" />
                                                    <div style="display: none;">
                                                        <table>
                                                            <asp:Label ID="ItemID" Text='<%# Eval("Item_ID")%>' runat="server"></asp:Label>
                                                        </table>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Article ID" DataField="Item_ID" ItemStyle-Width="100px" />
                                            <asp:BoundField HeaderText="Item / Article Name" DataField="Name" />
                                            <asp:BoundField HeaderText="Description" DataField="Description" />

                                        </Columns>
                                        <EmptyDataRowStyle CssClass="emptyrow" />
                                        <HeaderStyle CssClass="headerstyle2" />
                                        <FooterStyle CssClass="footerstyle"></FooterStyle>
                                        <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                        <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>

                                    </asp:GridView>
                                </div>

                            </asp:Panel>
                        </div>
                    </td>

                    <td>
                        <asp:UpdatePanel ID="UpdatePanel3509" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnLoadItems" runat="server" Visible="false" CssClass="button"
                                    Text="Add Item"></asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 652px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="90px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="140%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Receipt ID">
                            <ItemTemplate>
                                <a href='<%# "/"+DataBinder.Eval(Container.DataItem,"Link")+DataBinder.Eval(Container.DataItem,"Sent_To_UserName") + "&TransactionID="+ DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Receipt_Master_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="PurchaseReturnIDs" HeaderText="Purchase Return ID"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="MC Prepared From" HeaderText="MC Prepared From"></asp:BoundField>
                        <asp:BoundField DataField="Receipt_Type" HeaderText="Receipt Type"></asp:BoundField>
                        <asp:BoundField DataField="Payment_Advice_ID" HeaderText="Payment Advice ID"></asp:BoundField>
                        <asp:BoundField DataField="Origin" HeaderText="Origin"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Receipt_Date" HeaderText="Receipt Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Difference_Time" HeaderText="Time Difference"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Status" HeaderText="Delivery Status" DataFormatString="{0:hh:mm}"></asp:BoundField>                        
                        <asp:BoundField DataField="Prepared_BY" HeaderText="Prepared By"></asp:BoundField>
                        
                        <asp:BoundField DataField="Checked_By" HeaderText="Checked By"></asp:BoundField>
                        <asp:BoundField DataField="Checked_Date" HeaderText="Checked Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>

                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Warehouse_Name" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="Item_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="PurchaseReturnQty" HeaderText="Purchase Return Qty"></asp:BoundField>
                        <asp:BoundField DataField="Rec_Qty" HeaderText="Rec Qty"></asp:BoundField>
                        <asp:BoundField DataField="Tolerance_Quantity" HeaderText="Tolerance Qty"></asp:BoundField>
                        <asp:BoundField DataField="Total_Received_Qty" HeaderText="Total Rec Qty"></asp:BoundField>                        
                        <asp:BoundField DataField="Rejected_Qty" HeaderText="Rej Qty"></asp:BoundField>
                        <asp:BoundField DataField="Measurement_type" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Serial_No" HeaderText="Serial No."></asp:BoundField>
                        <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Total_Value" HeaderText="Total Price" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="GstTax" HeaderText="GST %"></asp:BoundField>
                        <asp:BoundField DataField="Gst_Amount" HeaderText="GST Amount"></asp:BoundField>
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks"></asp:BoundField>
                        <asp:BoundField DataField="Stock" HeaderText="Stock"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type"></asp:BoundField>
                        <asp:BoundField DataField="E_Expiry_Date" HeaderText="Expiry Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Warranty_Period" HeaderText="Warranty Period"></asp:BoundField>
                        <%--<asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>--%>
                        <asp:BoundField DataField="Last_Aproved" HeaderText="Closed"></asp:BoundField>
                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="Payment Terms" HeaderText="Payment Terms"></asp:BoundField>
                        <asp:BoundField DataField="Department_Name" HeaderText="PO Department"></asp:BoundField>
                        <asp:BoundField DataField="posted_in_gl" HeaderText="MFF Post"></asp:BoundField>
                        <asp:BoundField DataField="IDsPost" HeaderText="IDs Post"></asp:BoundField>
                        <asp:BoundField DataField="IDs Posted Date" HeaderText="IDs Posted Date"  DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="DeliveryChallanNo" HeaderText="DC No."></asp:BoundField>
                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No."></asp:BoundField>
                        <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        <%--function SelectedReceiptID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtReceiptID.ClientID%>").val(name[2].trim())
            $("#<%=hdnReceiptID.ClientID%>").val(name[2].trim())
        }--%>

        function SelectedOriginID(source, eventArgs) {

            //var name = source._element.value.split(' | ');
            var name = source._element.value;
            //source._element.value = name[0].trim();
            <%--$("#<%=txtOrigin.ClientID%>").val(name[2].trim())--%>
            $("#<%=txtOrigin.ClientID%>").val(name.trim())
            //$("#<%=hdnOriginID.ClientID%>").val(name[2].trim())
            $("#<%=hdnOriginID.ClientID%>").val(name.trim())
        }

        <%--function SelectedPOID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtPOID.ClientID%>").val(name[2].trim())
            $("#<%=hdnPOID.ClientID%>").val(name[2].trim())
        }--%>

        function SelectedItemListID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemID.ClientID%>").val(name[2].trim())
            $("#<%=hdnItemID.ClientID%>").val(name[2].trim())
        }
        function SelectedItemIDPopup(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSearchGlobally.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemPopupSearch.ClientID%>").val(name[0].trim())
        }
        function OnselectedValueDisplayintextbox(s, e) {
            var GetHideValue = $("#<%=txtItemsID.ClientID%>").val();

            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;

                if (GetHideValue != "") {

                    $("#<%=txtItemsID.ClientID%>").val(GetHideValue + "," + GetSelectedValue);

                }
                else {
                    $("#<%=txtItemsID.ClientID%>").val(GetSelectedValue);

                }
            }
            else if (s.checked == false) {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=txtItemsID.ClientID%>").val(RemoveValue);
            }
        }
        function cancelClick() {
            $find('modalbehavior').hide();
        }
    </script>
</asp:Content>
