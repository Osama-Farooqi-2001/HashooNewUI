<%@ Page Language="VB" AutoEventWireup="false" CodeFile="SalesTaxInvoiceReport.aspx.vb" Inherits="SalesTaxInvoiceReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>.::: Procure-To-Pay :::.
        <%=Session("UserName")%></title>
    <script type="text/javascript" src="../../crystalreportviewers13/js/crviewer/crv.js"></script>
    <%--<link href="../../crystalreportviewers13/css/default.css" rel="stylesheet" />--%>
    <%--    <link href="/aspnet_client/System_Web/2_0_50727/CrystalReportWebFormViewer3/css/default.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="~/JVCSS/globCss.css" />--%>
                <%--            <ajaxToolkit:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </ajaxToolkit:ToolkitScriptManager>--%>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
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
            <CR:CrystalReportViewer ID="CRVReport" runat="server" AutoDataBind="True" GroupTreeImagesFolderUrl=""
                Height="1202px" ToolbarImagesFolderUrl="" ToolPanelWidth="200px" Width="1104px" />

            <%--<CR:CrystalReportViewer ID="CRVReport" runat="server" AutoDataBind="true"
            HasCrystalLogo="False"
            EnableDatabaseLogonPrompt="False" EnableParameterPrompt="False"
            GroupTreeImagesFolderUrl="/aspnet_client/system_web/2_0_50727/CrystalReportWebFormViewer3/images/tree/"
            ToolbarImagesFolderUrl="/aspnet_client/system_web/2_0_50727/CrystalReportWebFormViewer3/images/toolbar/" />--%>
        </div>
    </form>
</body>
</html>
