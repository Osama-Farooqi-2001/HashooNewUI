<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MasterSupplierSetupReport.aspx.cs" Inherits="Users_MasterSupplierSetupReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Supplier Report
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
                    <td class="tdRight  " style="width: 100px">Supplier Name</td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtSupplierName" runat="server"></asp:TextBox>
                        <div id="Div1">
                        </div>
                    </td>
                    <td class="tdRight " style="width: 100px"></td>
                    <td class="tdRight" style="width: 350px">
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                    <tr >
                    <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <%--<td style="float: right; margin-left: 2px">--%>
                    <td   >
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
                    <%--<td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>--%>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
                        <%--<asp:BoundField DataField="Supplier_Code" HeaderText="Supplier Code"></asp:BoundField>--%>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name"></asp:BoundField>
                        <asp:BoundField DataField="Contact_Person" HeaderText="Contact Person"></asp:BoundField>
<%--                        <asp:BoundField DataField="Backup_Contact" HeaderText="Backup Contact"></asp:BoundField>--%>
                        <asp:BoundField DataField="Designation" HeaderText="Designation"></asp:BoundField>
                        <asp:BoundField DataField="CNIC_No" HeaderText="CNIC"></asp:BoundField>
                        <asp:BoundField DataField="Address1" HeaderText="Address1"></asp:BoundField>
                        <asp:BoundField DataField="Address2" HeaderText="Address2"></asp:BoundField>
                        <asp:BoundField DataField="City_Name" HeaderText="City"></asp:BoundField>
                        <asp:BoundField DataField="Mobile_No" HeaderText="Mobile No."></asp:BoundField>
                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No."></asp:BoundField>
                        <asp:BoundField DataField="Fax_No" HeaderText="Fax No."></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Email"></asp:BoundField>
<%--                        <asp:BoundField DataField="Postal_Code" HeaderText="Postal Code"></asp:BoundField>--%>
                        <asp:BoundField DataField="Vendor_Category_Name" HeaderText="Supplier Category"></asp:BoundField>
                        <asp:BoundField DataField="Vendor_Type_Name" HeaderText="Supplier Type"></asp:BoundField>
                        <asp:BoundField DataField="Registration_Status_Name" HeaderText="Registration Status"></asp:BoundField>
                        <asp:BoundField DataField="NTN" HeaderText="NTN"></asp:BoundField>
                        <asp:BoundField DataField="Sales_Tax_No" HeaderText="Sales Tax No."></asp:BoundField>
                        <%--<asp:BoundField DataField="URL" HeaderText="URL"></asp:BoundField>--%>

<%--                        <asp:BoundField DataField="Tax_Exempt_Certificate_No" HeaderText="Tax Exempt Certificate No"></asp:BoundField>
                        <asp:BoundField DataField="Tax_Exempt_Expiry_Date" HeaderText="Tax Exempt Expiry Date"></asp:BoundField>
                        <asp:BoundField DataField="Tax_Exempt" HeaderText="Tax Exempt"></asp:BoundField>--%>
                        <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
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

    