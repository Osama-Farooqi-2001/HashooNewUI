<%@ Page Language="C#" CodeFile="CashMemorandumInvoiceReport.aspx.cs" Inherits="CashMemorandumInvoiceReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>.::: Procure-To-Pay :::.
        <%=Session["UserName"]%></title>
    <script type="text/javascript" src="../../crystalreportviewers13/js/crviewer/crv.js"></script>
    <link href="../../crystalreportviewers13/css/default.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </ajaxToolkit:ToolkitScriptManager>

            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                <ProgressTemplate>
                    <div class="UpdateProgress1" id="Div1">
                        <asp:Image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />
                        Processing...
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>

            <table width="95%">
                <tr>
                    <td colspan="2" class="tdCenter">
                        <asp:UpdatePanel ID="UpdatePanel333" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <CR:CrystalReportViewer ID="CRVReport" runat="server" AutoDataBind="True" Height="1202px" ToolPanelWidth="200px" Width="1104px" />
        </div>
    </form>
</body>
</html>
