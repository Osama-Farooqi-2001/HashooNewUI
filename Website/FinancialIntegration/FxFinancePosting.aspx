<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FxFinancePosting.aspx.cs" Inherits="FinancialIntegration_FxFinancePosting" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Post JVs
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
        </tr>
    </table>
    <table class="tbl-content">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Company:
            </td>

            <td>
                <asp:Label ID="txtCompany" runat="server"> </asp:Label>
                <asp:Label ID="txtCompanyid" Visible="false" runat="server"> </asp:Label>
                <asp:TextBox ID="PropertyId" Visible="false" runat="server" />
            </td>

            <td class="tdRight">Property 
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server">
                        </asp:DropDownList>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdLeft">
                <asp:Button ID="btnPostFxFinance" runat="server" Text="Post JVs" OnClick="btnPostFxFinance_Click" />
            </td>

<%--            <td class="tdLeft">
                <asp:Button ID="btnUnPostFXFinance" runat="server" Text="Un-Post JVs" Visible="false" OnClick="btnUnPostFXFinance_Click" />
            </td>--%>
        </tr>

    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
        </tr>
    </table>
    <div class="clear">
    </div>
</asp:Content>
