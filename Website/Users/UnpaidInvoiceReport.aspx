<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UnpaidInvoiceReport.aspx.cs" Inherits="Users_UnpaidInvoiceReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Unpaid Payment Advice Report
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

                    <td class="tdRight">Property <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight" style="width: 100px">PR ID</td>
                    <td class="tdLeft" style="width: 350px" colspan="2">
                        <asp:TextBox ID="txtPRID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acePRID" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtPRID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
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
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No." Visible="false"></asp:BoundField>
                        <asp:BoundField DataField="Branch Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Invoice ID" HeaderText="Payment Advice ID"></asp:BoundField>
                        <asp:BoundField DataFormatString="{0:dd/MM/yyyy}" DataField="Invoice Date" HeaderText="Payment Advice Date"></asp:BoundField>
                        <asp:BoundField DataField="Purchase Request ID" HeaderText="PR ID"></asp:BoundField>
                        <asp:BoundField DataFormatString="{0:dd/MM/yyyy}" DataField="Purchase Request Date" HeaderText="PR Date"></asp:BoundField>
                        <asp:BoundField DataField="Purchase Order ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataFormatString="{0:dd/MM/yyyy}" DataField="Purchase Order Date" HeaderText="PO Date"></asp:BoundField>
                        <asp:BoundField DataField="Item Name" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Total Amount" HeaderText="Total Amount" DataFormatString="{0:###,##0}"></asp:BoundField>                        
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

