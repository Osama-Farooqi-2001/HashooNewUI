<%@ Page Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="SetupMeasurment.aspx.vb" Inherits="Inventory_Setups_SetupMeasurment" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Measurment Setup</p>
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
                    <td class="tdHeader" colspan="2"></td>
                </tr>

                <tr>
                    <td class="tdRight">Measurment Type ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMeasurmentTypeID" runat="server" ReadOnly="true" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Measurment Type Name</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="AjaxPanelCode" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMeasurmentName" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvMeasurmentName" runat="server" ErrorMessage="Measurment Name is required!" CssClass="error"
                                     ControlToValidate="txtMeasurmentName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

            </table>
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView SkinID="WithOutPaging" ID="gvMeasurment" GridLines="None"
                    DataKeyNames="Measurment_Type_ID" AutoGenerateColumns="False"
                    AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                    <Columns>
                        <asp:BoundField DataField="Measurment_Type_ID" HeaderText="ID" />
                        <asp:BoundField DataField="Measurment_Type_Name" HeaderText="Measurment Type Name" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
