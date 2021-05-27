<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PurchaseOrderReport.aspx.vb"
    Inherits="PurchaseOrderReport" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>.::: Procure-To-Pay :::.
        <%=Session("UserName")%></title>
     <script type="text/javascript" src="../../crystalreportviewers13/js/crviewer/crv.js"></script>
    <link href="../../crystalreportviewers13/css/default.css" rel="stylesheet" />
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
        <%--<CR:CrystalReportViewer ID="CRVPOReport" runat="server" AutoDataBind="true" />--%>
     

            <CR:CrystalReportViewer ID="CRVPOReport" runat="server" AutoDataBind="True"  GroupTreeImagesFolderUrl=""
            Height="1202px" ToolbarImagesFolderUrl="" ToolPanelWidth="200px" Width="1104px" />

    </div>
    </form>
</body>
</html>
