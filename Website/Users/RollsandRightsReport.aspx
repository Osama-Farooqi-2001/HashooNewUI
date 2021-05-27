<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RollsandRightsReport.aspx.cs" Inherits="Users_RollsandRightsReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
     <div class="content-header">
        <p>
            Role and Rights Report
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
                    <td class="tdLeft">Role &nbsp;
                        <asp:DropDownList ID="ddlRollsandRightsList" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" OnClick="btnSearch_Click" Text="Search" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left:15px;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />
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
                        <asp:BoundField DataField="SNO" HeaderStyle-Width="31px" HeaderText="S. No."></asp:BoundField>
                        <asp:BoundField DataField="fORM_nAME" HeaderText="Form Name"></asp:BoundField>
                        <asp:BoundField DataField="ROLE_ID" HeaderText="Role ID"></asp:BoundField>
                        <asp:BoundField DataField="Role_Name" HeaderText="Role Name"></asp:BoundField>
                        <asp:BoundField DataField="Can_View" HeaderText="View"></asp:BoundField>
                        <asp:BoundField DataField="Can_Edit" HeaderText="Edit"></asp:BoundField>
                        <asp:BoundField DataField="Can_Prepare_By" HeaderText="Prepare By"></asp:BoundField>
                        <asp:BoundField DataField="Can_Change_Status_By" HeaderText="Change Status"></asp:BoundField>
                        <asp:BoundField DataField="Can_Check_By" HeaderText="Check By"></asp:BoundField>
                        <asp:BoundField DataField="Can_Approve1_By" HeaderText="Approve By 1"></asp:BoundField>
                        <asp:BoundField DataField="Can_Approve2_By" HeaderText="Approve By 2"></asp:BoundField>
                        <asp:BoundField DataField="Can_Approve3_By" HeaderText="Approve By 3"></asp:BoundField>
                        <asp:BoundField DataField="Can_Approve4_By" HeaderText="Approve By 4"></asp:BoundField>
                        <asp:BoundField DataField="Can_Approve5_By" HeaderText="Approve By 5"></asp:BoundField>
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Created By"></asp:BoundField>
                        <asp:BoundField DataField="Created_Date" HeaderText="Created By Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By"></asp:BoundField>
                        <asp:BoundField DataField="Modified_dATE" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="ISaCTIVE" HeaderText="Is Active"></asp:BoundField>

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

