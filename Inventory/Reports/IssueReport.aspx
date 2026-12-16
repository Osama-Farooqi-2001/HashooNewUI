<%@ Page Language="VB" AutoEventWireup="false" CodeFile="IssueReport.aspx.vb" Inherits="Inventory_Reports_IssueReport" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
     <title>.::: Procure-To-Pay :::. <%=Session("UserName")%></title>
    <script type="text/javascript" src="../../crystalreportviewers13/js/crviewer/crv.js"></script>
    
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
         <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
     
       <table width ="95%">
        <tr>
            <td colspan="2" class="tdCenter">
                <asp:UpdatePanel id="UpdatePanel333" runat="server">
                    <contenttemplate>
            			<asp:label id="lblerror" runat="server" CssClass="error" ></asp:label>
                    </contenttemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        </table>
        
        <CR:CrystalReportViewer ID="CRVReport" runat="server" AutoDataBind="true" />
    </div>
    </form>
</body>
</html>
