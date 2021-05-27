<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EmployeeReport.aspx.cs" Inherits="EmployeeReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Employee Report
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
                    <td class="tdRight " style="width: 100px">Property
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight " style="width: 100px">Employee ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtEmployeeID" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbEmployeeID" runat="server" TargetControlID="txtEmployeeID" ValidChars="1234567890"></asp:FilteredTextBoxExtender>
                    </td>

                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtCRCCode" runat="server" Visible="false"></asp:TextBox>

                        <%--    <asp:AutoCompleteExtender ID="aceCRCCode" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtCRCCode" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>--%>

                        <div id="Div1">
                        </div>
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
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
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                        <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID"></asp:BoundField>
                        <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                        <asp:BoundField DataField="Full_Name" HeaderText="Full Name"></asp:BoundField>
                        <%--<asp:BoundField DataField="First_Name" HeaderText="First Name" Visible="false"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Middle_Name" HeaderText="Middle Name" Visible="false"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Last_Name" HeaderText="Last Name" Visible="false"></asp:BoundField>--%>
                        <asp:BoundField DataField="Father_Name" HeaderText="Father Name"></asp:BoundField>
                        <asp:BoundField DataField="Address1" HeaderText="Address" HeaderStyle-Width="90px"></asp:BoundField>
                        <asp:BoundField DataField="City" HeaderText="City"></asp:BoundField>
                        <%--<asp:BoundField DataField="Address2" HeaderText="Address 2"></asp:BoundField>--%>
                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No."></asp:BoundField>
                        <asp:BoundField DataField="Mobile_No" HeaderText="Mobile No."></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Email"></asp:BoundField>
                        <%--<asp:BoundField DataField="CRC_Code" HeaderText="CRC" Visible="false"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Branch_Code" HeaderText="Branch Code" Visible="false"></asp:BoundField>--%>
                        <asp:BoundField DataField="Designation" HeaderText="Designation"></asp:BoundField>
                        <%--<asp:BoundField DataField="Group_Level" HeaderText="Functional Level" Visible="false"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Grade" HeaderText="Grade" Visible="false"></asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Root_Employee_ID" HeaderText="Supervisor ID"></asp:BoundField>--%>
                        <asp:BoundField DataField="Supervisor_Name" HeaderText="Supervisor Name"></asp:BoundField>
                        <asp:BoundField DataField="Supervisor_User_ID" HeaderText="Supervisor User ID"></asp:BoundField>
                        <asp:BoundField DataField="Role_Name" HeaderText="Role"></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                        <asp:BoundField DataField="Last_Modified" HeaderText="Last Modified"></asp:BoundField>
                        <asp:BoundField DataField="Modified_On" HeaderText="Modified On" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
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

