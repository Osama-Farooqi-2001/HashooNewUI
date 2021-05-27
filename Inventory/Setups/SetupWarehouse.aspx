<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" CodeFile="SetupWarehouse.aspx.vb" Inherits="WebInventory_SetupWarehouse" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtWarehouse" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Master Warehouse Setup</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td class="tdRight">Warehouse ID</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtWarehouseID" runat="server" SkinID="small-textbox" MaxLength="5"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revWarehouseID" runat="server" CssClass="error" ControlToValidate="txtWarehouseID"
                                    ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvWarehouseID" runat="server" CssClass="error" ControlToValidate="txtWarehouseID"
                                    ErrorMessage="Warehouse ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Warehouse Name</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtWarehouseName" runat="server" MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator ID="rfvWarehouseName" runat="server" ErrorMessage="Warehouse Name is required."
                                    CssClass="error" ControlToValidate="txtWarehouseName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Address1</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress1" runat="server" MaxLength="35"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAddress1" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="Warehouse Address is required."
                                    ControlToValidate="txtAddress1">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Address2</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress2" runat="server" MaxLength="35"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Address3</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAddress3" runat="server" MaxLength="35"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Phone No.</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPhone" runat="server" MaxLength="30"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Fax No.</td>
                    <td class="tdleft">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFax" runat="server" MaxLength="30"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupWarehouse" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save"></asp:Button>
                        <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">Warehouse Name</td>
                    <td>
                        <asp:TextBox ID="txtFind" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="200px"></asp:TextBox>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="Find" OnClick="btnFind_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="ID" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Warehouse_Name" HeaderText="Warehouse Name" />
                        <asp:BoundField DataField="Address1" HeaderText="Address1" />
                        <asp:BoundField DataField="Address2" HeaderText="Address2" />
                        <asp:BoundField DataField="Address3" HeaderText="Address3" />
                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No" />
                        <asp:BoundField DataField="Fax_No" HeaderText="Fax No" />
                    </Columns>
                </asp:GridView>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
