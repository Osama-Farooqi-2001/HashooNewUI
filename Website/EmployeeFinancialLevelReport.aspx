<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeFinancialLevelReport.aspx.cs" Inherits="EmployeeReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
           Employee Financial Power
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
            </table>
            <table id="tblbutton">
                <tr>
                    <%--<td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>--%>
                     <td  class="tdRight" style="width:560px" >
                        <%--<asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />--%>
                    </td>
                    <td >
<%--                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />--%>

                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />

                         
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="false" SkinID="WithOutPaging" GridLines="Horizontal" >

                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No." />
                        <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" />
                        <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                        <asp:BoundField DataField="Designation" HeaderText="Designation" />
                        <asp:BoundField DataField="Financial_Head" HeaderText="Financial Head" />
                        <asp:BoundField DataField="Group_Level" HeaderText="Level" />
                        <asp:BoundField DataField="Limit_Amount" DataFormatString="{0:###,##0.###}" HeaderText="Limit Amount" />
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

