<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" 
    AutoEventWireup="true" CodeFile="OrderForDetailHistoryReport.aspx.cs" Inherits="OrderForDetailHistoryReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Order For Employee History Report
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
                    <td class="tdRight" style="width: 180px;">Order For Employee <span class="error">*</span> </td>
                    <td class="tdLeft" style="width:450px">
                        <asp:TextBox ID="txtOrderFor" runat="server" CssClass="textbox-large" ValidationGroup="Search"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acorderFor" runat="server" ServiceMethod="GetOrderForEmployees"
                            TargetControlID="txtOrderFor" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="IAmSelectedSendTo" >
                        </asp:AutoCompleteExtender>
                        <asp:RequiredFieldValidator ID="rfvOrderFor" runat="server" EnableViewState="False" Display="Dynamic" ErrorMessage="Order for employee is mandatory" ValidationGroup="OrderFor" ControlToValidate="txtOrderFor" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <div id="Div1">
                        </div>
                    </td>
                </tr>
                
            </table>
            <table id="tblbutton">
                <tr>

                     <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" ValidationGroup="OrderFor" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" ToolTip="Excel" ValidationGroup="OrderFor" OnClick="btnExcel_Click" />
                    </td>

                    <%--<td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" ToolTip="Excel" />
                    </td>--%>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal" >
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                         <asp:TemplateField HeaderText="PR ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "/Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID="+ Eval("PR_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PR_ID")%>);"
                                    target="_parent"> <%#Eval("PR_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="PO ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID="+ Eval("PO_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PO_ID")%>);"
                                    target="_parent"> <%#Eval("PO_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PR_DATE" HeaderText="PR Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Item_Name" HeaderText="Item"></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_EMPID" HeaderText="Order For Employee ID" ></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_EMPName" HeaderText="Order For Employee Name" ></asp:BoundField>
                        <asp:BoundField DataField="Financial_Approval_EmpName" HeaderText="Financial Approver" ></asp:BoundField>
                        <asp:BoundField DataField="PO_Generated" HeaderText="PO Generated" ></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Status" HeaderText="Delivered" ></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Generated" HeaderText="Invoice Generated" ></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Paid" HeaderText="Invoice Paid" ></asp:BoundField>
                        <%--    <asp:TemplateField HeaderText="Payment Processed" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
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
               <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous" OnCommand="ChangePage"
                    Visible="False" />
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