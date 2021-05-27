<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="RFQActivityLogReport.aspx.cs" Inherits="RFQ_Reports_RFQActivityLogReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
           RFQ Activity Log Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnPreparedBy" runat="server" />
                        <asp:HiddenField ID="hdnItems" runat="server" />
                        <asp:HiddenField ID="hdnSentTo" runat="server" />
                        <asp:HiddenField ID="hdnSupplier" runat="server" />
                    </td>
                </tr>
                <tr>
                    
                                      
                    
                    <td class="tdRight">RFQ ID <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtRFQID" runat="server" ValidationGroup="ItemTransHistory"></asp:TextBox>
                               
                                <asp:RequiredFieldValidator ID="rfvPHFRef" runat="server" CssClass="error" ErrorMessage="RFQ ID is required!" ValidationGroup="ItemTransHistory"
                                    ControlToValidate="txtRFQID" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        
                       
                    </td>
               
        
                     
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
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

                      <%--  <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"POSentTo") +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:BoundField DataField="RFQ_ID" HeaderText="RFQ ID"></asp:BoundField>
                        <asp:BoundField DataField="User_ID" HeaderText="UserID"></asp:BoundField>
                        <asp:BoundField DataField="ActivityType_Name" HeaderText="Activity Type"></asp:BoundField>
                        <asp:BoundField DataField="Activity_Date" HeaderText="Activity Date" DataFormatString="{0:dd/MM/yyyy  hh:mm:tt}" ></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Sent_Date" HeaderText="Send Date" DataFormatString="{0:dd/MM/yyyy  hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Sent_Comments" HeaderText="Comments"></asp:BoundField>
                      
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
               <%--  <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                                        <asp:Button ID="btnFirst" runat="server" Text="<<" CssClass="button" CommandName="First"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnPrevious" runat="server" Text="<" CssClass="button" CommandName="Previous"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnNext" runat="server" Text=">" CssClass="button" CommandName="Next"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnLast" runat="server" Text=">>" CssClass="button" CommandName="Last"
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
                                    </div>--%>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

   
    </script>
</asp:Content>

