<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemLedgerReportAllPrint.aspx.vb" Inherits="ItemLedgerReportAllPrint" %>

<html>
	<HEAD id="HEAD1" runat="server">
	<title>..:: Enterprise Applications System ::..	</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
       <style type="text/css">
            body
            {
            	font-family: Segoe UI;
            }
            .padding th
            {
            	padding: 3px;
            	padding-left: 6px;
            	padding-right: 6px;
            	border-bottom:1px Solid #000000 !important;
            	border-top: 1px Solid #000000;
            	margin-bottom:10px;
            }
        </style>
    <script type="text/javascript" src="../../crystalreportviewers13/js/crviewer/crv.js"></script>
    <link href="../../crystalreportviewers13/css/default.css" rel="stylesheet" />
	</HEAD>
	<body class="body">
		<FORM id="frmItemCurrentBalanceStatusReportAll" method="post" runat="server">
		 <ajaxToolkit:ToolkitScriptManager runat="Server" ID="ToolkitScriptManager1" >
         <Scripts>
        <%--<asp:ScriptReference Path="~/scripts/jquery-1.5.1.min.js" />--%>        
    </Scripts>
        </ajaxToolkit:ToolkitScriptManager>
			<table id="Table1" cellSpacing="0" cellPadding="4" border="0">
				<tr>
					<td class="tdCenter">
<%--						<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
                            <ProgressTemplate >
                               <div class="UpdateProgress1"  id="Div1" >
                                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>--%>
						<asp:UpdatePanel ID="Ajaxpanel1" runat="server"><ContentTemplate>
                            <asp:label id="lblerror" runat="server" CssClass="error"></asp:label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                     </td>
				</tr>
			</table>
            <CR:CrystalReportViewer ID="CRVReport"  runat="server" AutoDataBind="true" ToolPanelView = "None" />
     	</FORM>
	</body>
</html>
