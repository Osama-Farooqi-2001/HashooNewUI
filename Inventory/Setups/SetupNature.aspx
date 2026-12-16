<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeFile="SetupNature.aspx.vb" Inherits="WebInventory_SetupNature" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtNature" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Nature Setup</p>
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
                    <td class="tdRight">Nature ID <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtNatureID" runat="server" SkinID="small-textbox" ReadOnly="true" MaxLength="5"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revNatureID" runat="server" CssClass="error" ControlToValidate="txtNatureID"
                                     ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvNatureID" runat="server" CssClass="error" ControlToValidate="txtNatureID"
                                     ErrorMessage="Nature ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Nature Name <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtNatureName" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvNatureName" runat="server" ErrorMessage="Nature Name is required." CssClass="error"
                                     ControlToValidate="txtNatureName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsSetupNature" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <asp:GridView SkinID="WithOutPaging" ID="GridView1" DataKeyNames="Nature_id" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                <Columns>
                    <asp:BoundField DataField="Nature_id" HeaderText="ID" />
                    <asp:BoundField DataField="Nature" HeaderText="Nature" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
