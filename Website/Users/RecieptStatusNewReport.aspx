<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RecieptStatusNewReport.aspx.cs" Inherits="Users_RecieptStatusNewReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
  
    <div class="content-header">
        <p>
            Receipt Status Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdLeft" style="width: 533px;" colspan="1">Receipt Marked &nbsp;
                        <asp:DropDownList ID="ddlRecieptMarked" runat="server">
                             <asp:ListItem Text="Yes" Value="Y" ></asp:ListItem>
                             <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                         </asp:DropDownList>
                        <%--<asp:CheckBox runat="server" ID="chkReciept" />--%>
                    </td>
                    <td class="tdLeft" style="width: 533px;" colspan="1">Invoice Generated &nbsp;
                        <asp:DropDownList ID="ddlInvoiceGenerated" runat="server">
                             <asp:ListItem Text="Yes" Value="Y" ></asp:ListItem>
                             <asp:ListItem Text="No" Value="N" Selected="True"></asp:ListItem>
                         </asp:DropDownList>
                        <%--<asp:CheckBox runat="server" ID="chkInvoice" />--%>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td   >
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                        <%--<asp:BoundField DataField="PR_ID" HeaderText="PR ID"></asp:BoundField>--%>
                     <%--   <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR_ID">
                            <ItemTemplate>
                                <a href='<%# "../procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"Sent_To") +"&AMRID="+ DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Administrative_Material_Requisition_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "PR_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="PR ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "../Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID="+ Eval("PR_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "PR_ID")%>);"
                                    target="_parent"> <%#Eval("PR_ID") %>  </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PO ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a style="font-size: 11px" href='<%# "../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID="+ Eval("Transaction_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                    target="_parent"><%#Eval("Transaction_ID") %>  </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:BoundField DataField="Transaction_ID" HeaderText="PO ID"></asp:BoundField>--%>
                        <asp:BoundField DataField="Initiator_Name" HeaderText="Initiator Name"></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Initiator Email"></asp:BoundField>
                        <asp:BoundField DataField="Dept" HeaderText="Initiator Dept"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Code" HeaderText="Branch Code"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Delivered_Date" HeaderText="Supplier Delivered Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reciept_Marked" HeaderText="Receipt Marked"></asp:BoundField>
                        <asp:BoundField DataField="Receipt Marked Date" HeaderText="Receipt Marked Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reciept_Delay" HeaderText="Receipt Delay (Days)"></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Approved" HeaderText="Invoice Accepted"></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Acceptance_Date" HeaderText="Invoice Acceptance Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Invoice_Acceptance_Delay" HeaderText="Invoice Accept Delay (Days)"></asp:BoundField>
                        <asp:BoundField DataField="Financial_Approver_Name" HeaderText="Financial Approver Name"></asp:BoundField>
                        <asp:BoundField DataField="Next_Level_EmployeeID" HeaderText="Next Level Employee ID"></asp:BoundField>
                        <asp:BoundField DataField="Next_Level_Email" HeaderText="Next Level Email"></asp:BoundField>
                        <asp:BoundField DataField="Next_Level_UserID" HeaderText="Next Level User ID"></asp:BoundField>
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
</asp:Content>


