<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CapexReportParams.aspx.cs" Inherits="CapexReportParams" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
    <div class="content-header">
        <p>
            Capex Report
        </p>
    </div>
    <asp:UpdatePanel   ID="UpdatePanel1"     runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                     <td class="tdRight " style="width: 100px"> Purchase Request ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtPurchaseRequestID" runat="server"></asp:TextBox>
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td>

                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

