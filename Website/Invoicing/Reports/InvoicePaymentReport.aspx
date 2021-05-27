<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="InvoicePaymentReport.aspx.cs" Inherits="InvoicePaymentReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Payment Report</p>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="tbl-content">
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" TargetControlID="txtFromDate" PopupButtonID="imgFromDate"
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                    <td class="tdRight">
                        To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceToDate" TargetControlID="txtToDate" PopupButtonID="imgToDate"
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    
                     <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnView" runat="server" Text="Veiw" OnClick="btnView_Click" />
                    </td>
                    <td   >
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" SkinID="WithOutPaging" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Number" HeaderText="Invoice Number"></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Date" HeaderText="Invoice Date"  DataFormatString="{0:dd/MM/yyyy}"> </asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name">
                        </asp:BoundField>
                        <asp:BoundField DataField="Account_Number" HeaderText="Account Number"></asp:BoundField>
                        <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID"></asp:BoundField>
                          <asp:BoundField DataField="Transaction_Date" HeaderText="Transaction Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                          <asp:BoundField DataField="Expense_Budget_ID" HeaderText="Expense Budget ID"></asp:BoundField>
                          <asp:BoundField DataField="CRC_Code" HeaderText="CRC Code"></asp:BoundField>
                        <asp:BoundField DataField="SL_Code" HeaderText="SL Code"></asp:BoundField>

                        <%--<asp:BoundField DataField="Wth_Holding_Tax" HeaderText="Wth_Holding_Tax" DataFormatString="{0:###,###.##}" ></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="STax_Wth_Hold" HeaderText="STax_Wth_Hold" DataFormatString="{0:###,###.##}" ></asp:BoundField>--%>
                        <asp:BoundField DataField="Gross_Value" HeaderText="Gross Value" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                        <asp:BoundField DataField="SalesTax" HeaderText="Sales Tax" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                        <asp:BoundField DataField="Total_Amount" HeaderText="Total Amount" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                        <asp:BoundField DataField="SaletaxWthamount" HeaderText="Sale tax Wth amount" DataFormatString="{0:###,##0.##}" ></asp:BoundField>
                        <asp:BoundField DataField="incomeWHHoldingAmount" HeaderText="Income WH Holding Amount" DataFormatString="{0:###,##0.##}" ></asp:BoundField>
                        <asp:BoundField DataField="NetAmount" HeaderText="Net Amount" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                
                        
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
