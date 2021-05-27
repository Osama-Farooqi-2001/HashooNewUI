<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupAdmin.aspx.cs" Inherits="Users_SetupAdmin" EnableEventValidation="false" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        table {
            width: 100%;
        }

        #txtInsertQuery {
            width: 100%;
            height: 250px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager runat="Server" ID="tsmMain"></asp:ToolkitScriptManager>
        <asp:UpdatePanel runat="server" ID="ASDF">
            <ContentTemplate>
                <table>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtInsertQuery" TextMode="MultiLine" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblCount" runat="server"></asp:Label>
                            <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="button" Text="Fetch" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button AccessKey="I" ID="btnInsert" runat="server" CssClass="button" Text="Insert" OnClick="btnInsert_Click"></asp:Button>
                            <asp:Button AccessKey="U" ID="btnUpdate" runat="server" CssClass="button" Text="Update" OnClick="btnUpdate_Click"></asp:Button>
                            <asp:Button AccessKey="D" ID="btndelete" runat="server" CssClass="button" Text="Delete" OnClick="btndelete_Click"></asp:Button>
                            <asp:Button AccessKey="R" ID="btnReset" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblerror" CssClass="error" runat="server"></asp:Label>
                <asp:GridView ID="gvDisplayQueryResult" SkinID="WithOutPaging1" runat="server" CssClass="Grid-view" GridLines="None" EnableViewState="true"  CellPadding="4" ForeColor="#333333">
                    <AlternatingRowStyle BackColor="White" />
                    <EditRowStyle BackColor="#2461BF" />
                    <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#EFF3FB" />
                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                </asp:GridView>
            </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
        </asp:UpdatePanel>
    </form>
</body>
</html>
