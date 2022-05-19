<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="POReceivingBalanceReport.aspx.cs" Inherits="Inventory_Reports_POReceivingBalanceReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            PO Receiving Balance Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnItemID" runat="server" />
                        <asp:HiddenField ID="hdnSupplierID" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">PO ID </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfvPOID" runat="server" ControlToValidate="txtPOID" ErrorMessage="PO ID is required."></asp:RequiredFieldValidator>--%>
                    </td>
                    <td class="tdRight">Supplier</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplier" AutoPostBack="true" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetAllSupplierList"
                            TargetControlID="txtSupplier" CompletionListElementID="DivSupplier" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierListID">
                        </asp:AutoCompleteExtender>
                        <div id="DivSupplier">
                        </div>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">From Date </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                    </td>
                    <td class="tdRight">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Item / Article Name</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemID" AutoPostBack="true" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemID" runat="server" ServiceMethod="GetAllItemList"
                            TargetControlID="txtItemID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemListID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">To Date </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                    </td>

                    <td class="tdRight">Group/Category</td>
                    <td class="tdLeft" colspan="0" valign="middle">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlRootCategoryID" runat="server">                                    
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                    <td></td>
                    <td></td>
                </tr>
            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" OnClick="btnSearch_Click" runat="server" Text="View" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="Property" HeaderText="Property"></asp:BoundField>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "PO_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="PO_Date" HeaderText="PO Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Items" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Full_Name" HeaderText="Received By"></asp:BoundField>
                        <asp:BoundField DataField="POqty" HeaderText="PO Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="ReceivingQty" HeaderText="Received Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="PurchaseReturnQty" HeaderText="Purchase Return Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Total_Receivingqty" HeaderText="Total Received Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Receipt_Date" HeaderText="Receiving Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="PO_BalanaceQty" HeaderText="PO Balance Quantity" DataFormatString="{0:N2}"></asp:BoundField>                        
                        <asp:BoundField DataField="Pending Action" HeaderText="Pending Action"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
                <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                    <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last"
                        OnCommand="ChangePage" Visible="False" />
                    <br />
                    <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"> Page </asp:Label>
                    <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"></asp:Label>
                    <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"> of </asp:Label>
                    <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                        BorderColor="Transparent"></asp:Label>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function SelectedItemListID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            $("#<%=hdnItemID.ClientID%>").val(name[0].trim());
            $("#<%=txtItemID.ClientID%>").val(name[1].trim());
        }

        function SelectedSupplierListID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            $("#<%=hdnSupplierID.ClientID%>").val(name[0].trim());
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim());
        }

    </script>
</asp:Content>
