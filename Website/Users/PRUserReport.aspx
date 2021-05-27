<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PRUserReport.aspx.cs" Inherits="Users_PRUserReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Purchase Request User Report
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
                    <td class="tdLeft" style="width: 533px;" colspan="1">PR ID &nbsp;
                        <asp:TextBox ID="txtPR_ID" runat="server">
                        </asp:TextBox>
                    </td>
                    <td class="tdLeft">
                        Approval Status &nbsp;
                        <asp:DropDownList ID="ddlApprovalStatus" runat="server">
                            <asp:ListItem Value="0" Text="Initiated"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Approved"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Disapprove"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdLeft">
                        Budgeted &nbsp;
                        <asp:DropDownList ID="ddlBudgeted" runat="server">
                            <asp:ListItem Value="A" Text="All"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
<%--                    <td align="center">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" OnClick="btnSearch_Click" Text="Search" />

                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80" Height="23" Style="display: inline; float: right;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />

                    </td>--%>
                    <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <%--<td style="float: right; margin-left: 2px">--%>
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
                        <asp:BoundField DataField="PR_ID" HeaderText="PR ID"></asp:BoundField>
                        <asp:BoundField DataField="PR_Date" HeaderText="PR Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="CRC" HeaderText="PR CRC"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" HeaderText="PR Total Price"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Is_Budgeted" HeaderText="Budgeted"></asp:BoundField>
                        <asp:BoundField DataField="Approved1_By_ID" HeaderText="Approved By 1"></asp:BoundField>
                        <asp:BoundField DataField="Approved2_By_ID" HeaderText="Approved By 2"></asp:BoundField>
                        <asp:BoundField DataField="Approved3_By_ID" HeaderText="Approved By 3"></asp:BoundField>
                        <asp:BoundField DataField="Approved4_By_ID" HeaderText="Approved By 4"></asp:BoundField>
                        <asp:BoundField DataField="Approved5_By_ID" HeaderText="Approved By 5"></asp:BoundField>
                        <asp:BoundField DataField="Status_ID" HeaderText="Status"></asp:BoundField>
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

