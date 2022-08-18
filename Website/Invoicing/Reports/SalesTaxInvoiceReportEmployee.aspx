<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SalesTaxInvoiceReportEmployee.aspx.vb" Inherits="Invoicing_Reports_SalesTaxInvoiceReportEmployee" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>
            Payment Advice Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:HiddenField ID="hdnSentTo" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight" style="width: 115px">Payment Advice ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtSalesTaxTransactionID" runat="server"></asp:TextBox>
                    </td>
                    <td class="tdRight ">PO ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    
                    <td class="tdRight ">Receipt ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtReceiptID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight" style="width: 65px;">Item Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlItemGroup" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                    <td class="tdRight">Item / Article</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemID" runat="server"></asp:TextBox>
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
                    <td class="tdRight " style="width: 100px">Supplier
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acSupplier" runat="server" ServiceMethod="GetUserList"
                            TargetControlID="txtSupplier" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplier">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>
                    <td class="tdRight" style="width: 95px;">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight" style="width: 110px;">Payment Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlLastApproved" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Paid" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Unpaid" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">From Due Date 
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDueDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgFromDueDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDueDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDueDate">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDueDate" runat="server" ControlToValidate="txtFromDueDate">*</asp:RequiredFieldValidator>--%>
                    </td>


                    <td class="tdRight" style="width: 95px;">Store
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStore" runat="server">
                        </asp:DropDownList>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">To Date <span class="error">* </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">To Due Date 
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDueDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgToDueDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtDueDate" Format="dd/MM/yyyy" PopupButtonID="imgToDueDate">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvToDueDate" runat="server" ControlToValidate="txtDueDate">*</asp:RequiredFieldValidator>--%>
                    </td>

                    <td class="tdRight">Invoice No. </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtInvoiceNo" runat="server"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Last Sent To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSentTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSentTo" runat="server" ServiceMethod="GetSentToList"
                            TargetControlID="txtSentTo" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSentToID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>
                    </td>

                    <td></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" /></td>

                </tr>
            </table>

            <table id="tblbutton">
                <%--<tr>
                    <td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>--%>
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <%--<td style="float: right; margin-left: 2px">--%>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>

                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSendSupplierRep" AccessKey="S" Enabled="false" Visible="false" runat="server" Text="Email Reports To Suppliers" OnClick="btnSendSupplierRep_Click" />
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                        <asp:TemplateField HeaderText="Payment Advice ID">
                            <ItemTemplate>
                                <a href='<%# "/Invoicing/Transaction/SalesTaxInvoice.aspx?OperationMode=Edit&SalesTaxInvoiceID=" & DataBinder.Eval(Container.DataItem, "Sales_Tax_Invoice_ID") & "&SentTo=" & DataBinder.Eval(Container.DataItem, "Sent_To_User")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Sales_Tax_Invoice_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Recipt_ID" HeaderText="Receipt ID" />
                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID" />
                        <asp:BoundField DataField="Transaction_Date" HeaderText="Payment Advice Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="InvoiceNo" HeaderText="Invoice No." />
                        <asp:BoundField DataField="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Payment_Due_Date" HeaderText="Payment Due Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="Warehouse_Name" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="PreparedBy" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Item_Name" HeaderText="Item / Article"></asp:BoundField>
                        
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="PR_Qty" HeaderText="Purchase Return Qty" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Unit_Amount" HeaderText="Unit Price" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" HeaderText="Total Price" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="GST_Percentage" HeaderText="GST %" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Gst_Amount" HeaderText="GST Amount" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Paid" HeaderText="Paid"></asp:BoundField>
                        <asp:BoundField DataField="Paid_Date" HeaderText="Approval 2 / Payment Date"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To_User" HeaderText="Last Sent To"></asp:BoundField>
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
                <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                    Visible="False" />
                <br />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function SelectedSentToID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSentTo.ClientID%>").val(name[1].trim())
            $("#<%=hdnSentTo.ClientID%>").val(name[0].trim())
        }
        function SelectedItemListID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemID.ClientID%>").val(name[2].trim())
        }

        function SelectedSupplier(source, eventArgs) {
            var name = eventArgs._value
            $("#<%=txtSupplier.ClientID%>").val(name.trim())
        }
    </script>

</asp:Content>

