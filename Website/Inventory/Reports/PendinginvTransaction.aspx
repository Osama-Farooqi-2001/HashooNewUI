<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PendinginvTransaction.aspx.cs" Inherits="Inventory_Reports_PendinginvTransaction" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Pending Inventory Report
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

                    <td class="tdRight">Transaction Type
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTransactionType" runat="server">
                                    <asp:ListItem Text="Receipt" Value="163"></asp:ListItem>
                                    <asp:ListItem Text="Issue Request" Value="159"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>


            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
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
                    ShowFooter="False" AutoGenerateColumns="false" GridLines="None">
                    <EmptyDataRowStyle CssClass="emptyrow" />

                    <Columns>
                         <asp:BoundField DataField="Branch_Name"></asp:BoundField>
                        <asp:BoundField DataField="Transaction_ID"></asp:BoundField>
                       
                        <asp:BoundField DataField="T_Date"></asp:BoundField>
                        <asp:BoundField DataField="Require_Type"></asp:BoundField>
                        <asp:BoundField DataField="Required_for"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date"></asp:BoundField>
                        <asp:BoundField DataField="Store"></asp:BoundField>
                    </Columns>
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

     
    </script>
</asp:Content>
