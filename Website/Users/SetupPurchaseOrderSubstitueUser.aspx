<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupPurchaseOrderSubstitueUser.aspx.cs" Inherits="Users_SetupPurchaseOrderSubstitueUser" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
    <div class="content-header">
        <p>
            Purchase Order Substitute User
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight  " style="width: 100px">User ID <span class="error"> *</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtUserID" runat="server" MaxLength="50" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID"
                            ErrorMessage="User ID is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>   

                    <td class="tdRight  " style="width: 100px">PO ID <span class="error"> *</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtTransactionID" MaxLength="50" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" ControlToValidate="txtTransactionID"
                            ErrorMessage="Transaction ID is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td style="text-align: center">
                        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

