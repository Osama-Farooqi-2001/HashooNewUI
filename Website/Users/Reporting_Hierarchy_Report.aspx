<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Reporting_Hierarchy_Report.aspx.cs" Inherits="Users_Reporting_Hierarchy_Report" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
    <div class="content-header">
        <p>
            Reporting Hierarchy Report for Admin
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
                    <td class="tdRight  " style="width: 100px">Employee Name</td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:DropDownList ID="ddlEmployee" runat="server"></asp:DropDownList>
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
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
                        <asp:BoundField DataField="user_ID" HeaderText="User ID" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="F_Code" HeaderText="Functional Code" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Designation" HeaderText="Functional Title" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Group_Level" HeaderText="Level" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Email" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No." NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Root_Employee_ID" HeaderText="Supervisor Employee ID" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Supervisor_ID" HeaderText="Supervisor ID" NullDisplayText=" "></asp:BoundField>
                        <asp:BoundField DataField="Supervisor_Name" HeaderText="Supervisor Name" NullDisplayText=" "></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

