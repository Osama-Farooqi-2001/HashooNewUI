<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" 
    AutoEventWireup="true" CodeFile="PurchaseRequestStatusReport.aspx.cs" Inherits="PurchaseRequestStatusReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            PR Status Report
        </p>
    </div>
    <asp:UpdatePanel  runat="server">
        <ContentTemplate >
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                                <tr>
                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" ValidationGroup="Search"></asp:TextBox>
                        
                        <asp:ImageButton ID="Image" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image">
                        </ajaxToolkit:CalendarExtender>

                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" ValidationGroup="Search"></asp:TextBox>
                        
                        <asp:ImageButton ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                        </ajaxToolkit:CalendarExtender>

                    </td>
                </tr>
                <tr>
                     <td class="tdRight " style="width: 100px"> Purchase Request ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtPurchaseRequestID" runat="server"></asp:TextBox>
                    </td>
                    <td class="tdRight " style="width: 100px"> Purchase Order ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtPurchaseOrderID" runat="server"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">Item
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtItem_ID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acItem_ID" runat="server" ServiceMethod="GetItemCodeList"
                            TargetControlID="txtItem_ID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="IAmSelectedSendTo" >
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>

                    <td class="tdRight " style="width: 100px">Supplier Delivered
                    </td>
                     <td>
                         <asp:DropDownList ID="ddlDelivered" runat="server">
                             <asp:ListItem Text="All" Value="A" Selected="True" ></asp:ListItem>
                             <asp:ListItem Text="Yes" Value="Y" ></asp:ListItem>
                             <asp:ListItem Text="No" Value="N" ></asp:ListItem>
                         </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">Status 
                    </td>
                     <td>
                         <asp:DropDownList ID="ddlStatus" runat="server">
                             <asp:ListItem Text="All" Value="" Selected="True" ></asp:ListItem>
                             <asp:ListItem Text="Active" Value="A"  ></asp:ListItem>
                             <asp:ListItem Text="Cancelled" Value="C" ></asp:ListItem>
                         </asp:DropDownList>
                    </td>

                    <td class="tdRight " style="width: 100px">Technical Ass Required
                    </td>
                     <td>
                         <asp:DropDownList ID="ddlTechnicalAssessmentRequired" runat="server">
                             <asp:ListItem Text="All" Value="A" Selected="True" ></asp:ListItem>
                             <asp:ListItem Text="Yes" Value="Y" ></asp:ListItem>
                             <asp:ListItem Text="No" Value="N" ></asp:ListItem>
                         </asp:DropDownList>
                    </td>
                     <%--<td>
                         <asp:CheckBox runat="server" ID="chkTechnicalAssessmentApproval" />
                    </td>--%>
                </tr>

                <tr>
                    <td class="tdRight " style="width: 100px">Technical Ass Approved
                    </td>
                    <td>
                         <asp:DropDownList ID="ddlTechnicalAssessmentApproved" runat="server">
                             <asp:ListItem Text="All" Value="A" Selected="True" ></asp:ListItem>
                             <asp:ListItem Text="Yes" Value="Y" ></asp:ListItem>
                             <asp:ListItem Text="No" Value="N" ></asp:ListItem>
                         </asp:DropDownList>
                    </td>

                    <td class="tdRight " style="width: 100px">Item Category 
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlItemCategory" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">Approval Pending
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlApprovalPending" runat="server">
                            <asp:ListItem Text="All" Value="" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Technical Assessment Approval" Value="TA"></asp:ListItem>
                            <asp:ListItem Text="Financial Approval" Value="FN"></asp:ListItem>
                            <asp:ListItem Text="Deviation 1 Approval" Value="D1"></asp:ListItem>
                            <asp:ListItem Text="Deviation 2 Approval" Value="D2"></asp:ListItem>
                            <asp:ListItem Text="Non-Budgeted Approval" Value="NB"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight " style="width: 100px">Supplier Response
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlSupplierResponse" runat="server">
                            <asp:ListItem Text="All" Value="" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Accept" Value="A"></asp:ListItem>
                            <asp:ListItem Text="Reject" Value="R"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">Invoice Status
                    </td>
                    <td>
                         <asp:DropDownList ID="ddlInvoiceStatus" runat="server">
                             <asp:ListItem Text="All" Value="" Selected="True" ></asp:ListItem>
                             <asp:ListItem Text="Not Generated" Value="N" ></asp:ListItem>
                             <asp:ListItem Text="Generated" Value="G" ></asp:ListItem>
                             <asp:ListItem Text="Accepted" Value="A" ></asp:ListItem>
                             <asp:ListItem Text="Paid" Value="P" ></asp:ListItem>
                         </asp:DropDownList>
                    </td>
                </tr>

            </table>
            <table id="tblbutton">
                <tr>

                     <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>

<%--                    <td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>--%>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal" >
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                        <asp:BoundField DataField="PR_Type" HeaderText="PR Type"></asp:BoundField>
                         <asp:TemplateField HeaderText="PR ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID="+ Eval("PR_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PR_ID")%>);"
                                    target="_parent"> <%#Eval("PR_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PR_DATE" HeaderText="PR Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Item_Name" HeaderText="Item"></asp:BoundField>
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity"></asp:BoundField>
                        <asp:BoundField DataField="PR_Amount" HeaderText="PR Amount" DataFormatString="{0:###,###}"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="CRC_Code" HeaderText="CRC Code"  ></asp:BoundField>
                        <asp:BoundField DataField="Budget_CRC" HeaderText="Budget CRC"  ></asp:BoundField>
                        <asp:BoundField DataField="Department_Name" HeaderText="Department" ></asp:BoundField>
                        <asp:BoundField DataField="Is_Budgeted" HeaderText="Is Budgeted"  ></asp:BoundField>
                        <asp:BoundField DataField="Is_TechnicalAssessment" HeaderText="Tech Ass Required"  ></asp:BoundField>
                        <asp:BoundField DataField="Purpose" HeaderText="Purpose" ></asp:BoundField>                        
                        <asp:BoundField DataField="Status" HeaderText="Status" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_EMPID" HeaderText="Order For Employee ID" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_EMPName" HeaderText="Order For Employee Name" ></asp:BoundField>
                        <asp:BoundField DataField="Order_For_Detail" HeaderText="Order For Detail" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_BranchCode" HeaderText="Order For Branch Code" ></asp:BoundField>
                        <asp:BoundField DataField="Order For CRC Code" HeaderText="Order For CRC Code" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_Branch_Name" HeaderText="Order For Branch Name" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_Address" HeaderText="Order For Address" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_PhoneNo" HeaderText="Order For Phone No." ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_MobileNo" HeaderText="Order For Mobile No." ></asp:BoundField>
                        <asp:BoundField DataField="DeliverTo_EMPName" HeaderText="Deliver To Employee Name" ></asp:BoundField>
                        <asp:BoundField DataField="DeliverTo_BranchCode" HeaderText="Deliver To Branch Code" ></asp:BoundField>
                        <asp:BoundField DataField="DeliverTo_Address" HeaderText="Deliver To Address" ></asp:BoundField>
                        <asp:BoundField DataField="DeliverTo_PhoneNo" HeaderText="Deliver To Phone No." ></asp:BoundField>
                        <asp:BoundField DataField="DeliverTo_MobileNo" HeaderText="Deliver To Mobile No." ></asp:BoundField>
                        <asp:BoundField DataField="Initiator_EMP_ID" HeaderText="Initiator Employee ID" ></asp:BoundField>
                        <asp:BoundField DataField="Initiator_EMP_Name" HeaderText="Initiator Employee Name" ></asp:BoundField>
                        <asp:BoundField DataField="Initiator_Designation" HeaderText="Initiator Designation" ></asp:BoundField>
                        <asp:BoundField DataField="Initiator_BranchCode" HeaderText="Initiator Branch Code" ></asp:BoundField>
                        <asp:BoundField DataField="TechnicalAssessment_Approval_EmpName" HeaderText="Technical Assessment Approval" ></asp:BoundField>
                        <asp:BoundField DataField="TechnicalAssessmentApproval_Date" HeaderText="Technical Assessment Approval Date" ></asp:BoundField>
                        <asp:BoundField DataField="TechnicalAssessmentApproval_Delay" HeaderText="Time to Technical Assessment Approval" ></asp:BoundField>
                        <asp:BoundField DataField="IsTechnicalAssessmentApprovalMarked" HeaderText="Technical Assessment Approver Marked"></asp:BoundField>
                        <asp:BoundField DataField="Technical_Assessment_BranchCode" HeaderText="Technical Assessment Branch Code" ></asp:BoundField>
                        <asp:BoundField DataField="Technical_Assessment_Address" HeaderText="Technical Assessment Address" ></asp:BoundField>
                        <asp:BoundField DataField="Technical_Assessment_ContactNo" HeaderText="Technical Assessment Contact No." ></asp:BoundField>
                        <asp:BoundField DataField="Verfier_Name" HeaderText="Verfier Name" ></asp:BoundField>
                        <asp:BoundField DataField="Verifier_Designation" HeaderText="Verifier Designation" ></asp:BoundField>
                        <asp:BoundField DataField="Verfier_Date" HeaderText="Verfier Date" ></asp:BoundField>
                        <asp:BoundField DataField="Financial_Approval_EmpName" HeaderText="Financial Approver" ></asp:BoundField>
                        <asp:BoundField DataField="Financial_Approval_Date" HeaderText="Financial Approval Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="FinancialApproval_Delay" HeaderText="Time to Financial Approval"></asp:BoundField>
                        <asp:BoundField DataField="FinancialApprovalMarked" HeaderText="Financial Approver Marked"></asp:BoundField>
                        <asp:BoundField DataField="Deviation1_Approval_EmpName" HeaderText="Deviation1 Approval" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation1Approval_Date" HeaderText="Deviation1 Approval Date" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation1Approval_Delay" HeaderText="Time to Deviation 1 Approval" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation1ApprovalMarked" HeaderText="Deviation1 Approver Marked"></asp:BoundField>
                        <asp:BoundField DataField="Deviation2_Approval_EmpName" HeaderText="Deviation2 Approval" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation2Approval_Date" HeaderText="Deviation2 Approval Date" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation2Approval_Delay" HeaderText="Time to Deviation 2 Approval" ></asp:BoundField>
                        <asp:BoundField DataField="Deviation2ApprovalMarked" HeaderText="Deviation2 Approver Marked"></asp:BoundField>
                        <asp:BoundField DataField="NonBudgeted_Approval_EmpName" HeaderText="Non-Budgeted Approval" ></asp:BoundField>
                        <asp:BoundField DataField="NonBudgetedApproval_Date" HeaderText="Non-Budgeted Approval Date" ></asp:BoundField>
                        <asp:BoundField DataField="NonBudgetedApproval_Delay" HeaderText="Time to Non-Budgeted Approval" ></asp:BoundField>
                        <asp:BoundField DataField="IsNonBudgetedApprovalMarked" HeaderText="Non-Budgeted Approver Marked"></asp:BoundField>
                         <asp:TemplateField HeaderText="PO ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID="+ Eval("PO_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PO_ID")%>);"
                                    target="_parent"> <%#Eval("PO_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PO_DATE" HeaderText="PO Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="PO_Delivery_Date" HeaderText="PO Delivery Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_TAT" HeaderText="Delivery TAT" ></asp:BoundField>                        
                        <asp:BoundField DataField="Time_To_Delivery" HeaderText="Time To Delivery" ></asp:BoundField>                        
                        <asp:BoundField DataField="PO_AMOUNT" HeaderText="PO Amount" DataFormatString="{0:###,###}"></asp:BoundField>
                        <asp:BoundField DataField="Send_To_Supplier" HeaderText="Sent To Supplier" ></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Accept/Reject" HeaderText="Supplier Response" ></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Accept/Reject_Date" HeaderText="Supplier Response Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Delivered_Date" HeaderText="Supplier Delivered Date"  DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                         <asp:TemplateField HeaderText="Receipt ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "Inventory/Transactions/Receipt.aspx?TransactionID="+ Eval("RECEIPT_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "RECEIPT_ID")%>);"
                                    target="_parent"> <%#Eval("RECEIPT_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="RECEIPT_DATE" HeaderText="Receipt Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Time_To_Mark_Receipt" HeaderText="Time To Mark Receipt" ></asp:BoundField>
                        <asp:TemplateField HeaderText="Invoice ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a style="font-size: 11px" href='<%# "Invoicing/Transaction/SalesTaxInvoice.aspx?OperationMode=Edit&SalesTaxInvoiceTransactionID="+ Eval("SALES_TAX_INVOICE_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "SALES_TAX_INVOICE_ID")%>);"
                                    target="_parent"><%#Eval("SALES_TAX_INVOICE_ID") %>  </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SALES_TAX_INVOICE_DATE" HeaderText="Invoice Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="Total_Sale_Amount" HeaderText="Gross Amount" DataFormatString="{0:###,###}"></asp:BoundField>
                        <asp:BoundField DataField="taxs_WH_Amount" HeaderText="WH Tax" DataFormatString="{0:###,###}" ></asp:BoundField>
                        <asp:TemplateField HeaderText="Net Payable" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                 <%#String.Format("{0:N}", Convert.ToDecimal(Eval("Total_Sale_Amount") == DBNull.Value ? 0 : Eval("Total_Sale_Amount") ) + Convert.ToDecimal(Eval("taxs_WH_Amount") == DBNull.Value ? 0 : Eval("taxs_WH_Amount")))%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Payment_Processed" HeaderText="Payment Processed" ></asp:BoundField>
                        <asp:BoundField DataField="Payment_Processed_EmpName" HeaderText="Payment Processed Employee" ></asp:BoundField>
                        <asp:BoundField DataField="InvoiceAccepted" HeaderText="Invoice Accepted"  ></asp:BoundField>
                        <asp:BoundField DataField="InvoiceAcceptedDate" HeaderText="Invoice Accepted Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="Time_to_Accept_Invoice" HeaderText="Time to Accept Invoice"></asp:BoundField>
                        <asp:BoundField DataField="Last_Sent_To" HeaderText="Last Sent To" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
			            <asp:BoundField DataField="Last_Sent_Date" HeaderText="Last Sent Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="Sent_Comments" HeaderText="Comments" ></asp:BoundField>
                        <asp:TemplateField HeaderText="PO Issued" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# Eval("PO_ID").ToString() == string.Empty  ? "No" : "Yes"  %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Receipt Marked" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# Eval("RECEIPT_ID").ToString() == string.Empty ? "No" : "Yes" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField HeaderText="OFAMS" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# Eval("Issue_ID").ToString() == string.Empty  ? "No" : "Yes" %>
                            </ItemTemplate>
                        </asp:TemplateField>
<%--                        <asp:TemplateField HeaderText="Payment Processed" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# Eval("Approved2_By_ID").ToString() == string.Empty ? "No" : "Yes" %>
                            </ItemTemplate>
                        </asp:TemplateField>--%>                        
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
    <script type="text/jscript">
        function IAmSelectedSendTo(source, eventArgs) {
            //            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
            //source._element.value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
        }
    </script>
</asp:Content>


