<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="SupplierVersionDetailReport.aspx.cs" Inherits="SupplierVersionDetailReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Supplier Version Detail Report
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

                    <td class="tdRight">Transaction ID<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplierId" Enabled="false" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBPOID" runat="server" ControlToValidate="txtSupplierId" CssClass="error" EnableClientScript="True" ErrorMessage="Supplier Id is Required.">
                        </asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 720px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">

                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found."
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Versioning" HeaderText="Version"></asp:BoundField>
                        <asp:BoundField DataField="Transaction Id" HeaderText="Transaction Id"></asp:BoundField>
                        <asp:BoundField DataField="Jaggaer Code" HeaderText="Jaggaer Code"></asp:BoundField>

                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name"></asp:BoundField>
                        <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Code" HeaderText="Supplier Code"></asp:BoundField>

                        <asp:BoundField DataField="Distributor Name" HeaderText="Distributor Name"></asp:BoundField>
                        <asp:BoundField DataField="Distributor City" HeaderText="Distributor City"></asp:BoundField>
                        <asp:BoundField DataField="Contact_Person" HeaderText="Contact Person"></asp:BoundField>

                        <asp:BoundField DataField="Designation" HeaderText="Designation"></asp:BoundField>
                        <asp:BoundField DataField="CNIC_No" HeaderText="CNIC"></asp:BoundField>
                        <asp:BoundField DataField="Address1" HeaderText="Address1"></asp:BoundField>

                        <asp:BoundField DataField="Address2" HeaderText="Address2"></asp:BoundField>
                        <asp:BoundField DataField="City_Name" HeaderText="City"></asp:BoundField>
                        <asp:BoundField DataField="Mobile_No" HeaderText="Mobile No."></asp:BoundField>

                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No."></asp:BoundField>
                        <asp:BoundField DataField="Fax_No" HeaderText="Fax No."></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Primary Email"></asp:BoundField>

                        <asp:BoundField DataField="Secondary Email" HeaderText="Secondary Email"></asp:BoundField>
                        <asp:BoundField DataField="Vendor_Category_Name" HeaderText="Supplier Category"></asp:BoundField>
                        <asp:BoundField DataField="Vendor_Type_Name" HeaderText="Supplier Type"></asp:BoundField>

                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Registration_Status_Name" HeaderText="Registration Status"></asp:BoundField>

                        <asp:BoundField DataField="NTN" HeaderText="NTR No."></asp:BoundField>
                        <asp:BoundField DataField="Sales_Tax_No" HeaderText="Sales Tax No."></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Status"></asp:BoundField>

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
