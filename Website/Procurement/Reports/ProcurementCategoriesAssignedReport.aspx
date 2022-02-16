<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ProcurementCategoriesAssignedReport.aspx.cs" Inherits="Procurement_Reports_ProcurementCategoriesAssignedReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Procurement Categories Assigned Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Major Group
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlMajorGroup" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Employee Name</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlEmployee" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">PR Type</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPRType" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" OnClick="btnSearch_Click" runat="server" Text="View" />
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
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Property" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Employee ID" HeaderText="Employee ID"></asp:BoundField>
                        <asp:BoundField DataField="Employee Name" HeaderText="Employee Name"></asp:BoundField>
                        <asp:BoundField DataField="PR Type" HeaderText="PR Type"></asp:BoundField>
                        <asp:BoundField DataField="Overgroup" HeaderText="Overgroup"></asp:BoundField>
                        <asp:BoundField DataField="Major Group" HeaderText="Major Group"></asp:BoundField>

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
