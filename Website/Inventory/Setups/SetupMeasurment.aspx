<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupMeasurment.aspx.vb" Inherits="Inventory_Setups_SetupMeasurment" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Setup Units of Measurement</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td class="tdHeader" colspan="4"></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="padding-left: 47px">ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMeasurmentTypeID" SkinID="small-textboxNumeric" runat="server" ReadOnly="true"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Measurement Type <span class="error">*</span> </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="AjaxPanelCode" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMeasurmentName" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvMeasurmentName" runat="server" ErrorMessage="Measurment Name is required!" Display="Dynamic" CssClass="error"
                                    ControlToValidate="txtMeasurmentName" EnableClientScript="false" ValidationGroup="Save"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">Order Name </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtOrderName" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" style="padding-left: 47px">Base Unit</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlBaseUnits" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight" style="padding-left: 47px">Consists Of Qty</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCOQ" SkinID="small-textboxNumeric" runat="server"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftbCOQ" runat="server" TargetControlID="txtCOQ" ValidChars=".1234567890"></asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

            </table>
            <table style="float: right; margin-right: 685px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" CssClass="Button" Text="Save"></asp:Button>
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
                        <asp:BoundField DataField="Measurment_Type_Name" HeaderText="Measurement Type" />
                        <asp:BoundField DataField="Order_Name" HeaderText="Order Name" />
                        <asp:BoundField DataField="Base_Unit" HeaderText="Base Unit ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField DataField="Base_Unit_Name" HeaderText="Base Unit" />
                        <asp:BoundField DataField="Consists_of_Qty" HeaderText="Consists Of Qty" />

                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
