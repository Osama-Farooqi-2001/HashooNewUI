<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SalesTaxInvoiceReportParam.aspx.vb" Inherits="SalesTaxInvoiceReportParam"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
<center> 

      <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
    <table width ="90%">
        <TR>
			<TD class="tdCenter" >
					<asp:label id="lblError" runat="server" CssClass="error"></asp:label>
			</TD>
		</TR>
    </table>
    <table class="TableHeader" width ="70%">
    <tr>
                    <td style="text-align:center"  class="tdHeader" >
                        Sales Tax Invoice Report
                    </td>                
    </tr>
    </table>
    <table class="Table" width ="70%">
        <tr>
         <td  class="tdRight" >From Transaction ID</td>
                <td class="tdLeft">
                    <asp:UpdatePanel id="UpdatePanel1" runat="server">
                      <contenttemplate>
                         <asp:TextBox id="txtFromTransactionID" runat="server" Width="100px" CssClass="textBoxLeft" ></asp:TextBox> 
                      </contenttemplate>
                    </asp:UpdatePanel>
                </td>
            <td class ="tdRight">To Transaction ID</td>
            <td class ="tdLeft" >
             <asp:UpdatePanel id="UpdatePanel2" runat="server">
                <contenttemplate>
                     <asp:TextBox id="txtToTransactionID" runat="server" Width="100px" CssClass="textBoxLeft" ></asp:TextBox> 
                  </contenttemplate>
             </asp:UpdatePanel>
            </td>
    </tr>
    <tr>
            <td class ="tdRight">Invoice Note</td>
            <td class ="tdLeft" colspan="3">
             <asp:UpdatePanel id="UpdatePanel211" runat="server">
                <contenttemplate>
                <asp:TextBox id="txtInvoiceNote" runat="server" Width="480px" CssClass="textBoxLeft" TextMode="MultiLine"></asp:TextBox> 
                </contenttemplate>
             </asp:UpdatePanel>
            </td>
        </tr>
        <tr><td><br /></td></tr>
        <tr>
			<TD class="tdCenter" colspan="4">
                <asp:UpdatePanel id="UpdatePanel5" runat="server">
                    <contenttemplate>
                        <asp:button id="btnView" runat="server" CssClass="button" Text="View Report" ></asp:button> 
                    </contenttemplate>
                </asp:UpdatePanel>
            </TD> 
        </tr>
    </table>
  </center>
</asp:Content>

