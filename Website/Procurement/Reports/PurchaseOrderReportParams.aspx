<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeFile="PurchaseOrderReportParams.aspx.vb" Inherits="PurchaseOrderReportParams"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
<center> 
         <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
     
    <table class="Table" id="Table2" cellSpacing="1" cellPadding="1" width="70%" align="center" border="0">
        <tr>
            <td colspan="2" class="tdCenter">
                <asp:UpdatePanel id="UpdatePanel333" runat="server">
                    <contenttemplate>
            			<asp:label id="lblerror" runat="server" CssClass="error" ></asp:label>
                    </contenttemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
         <tr>
             <td colspan="4"  style="text-align:center" class="tdHeader" >
                 Purchase Order Report
             </td>         
        </tr>  
        <tr>
         <td class="tdRight" >PO Transaction ID</td>
          <td class="tdLeft" >
              <asp:UpdatePanel id="UpdatePanel1" runat="server">
                  <contenttemplate>
                        <asp:TextBox id="txtTransactionID" runat="server" Width="150px" CssClass="textBoxLeft"></asp:TextBox> 
                        <asp:RequiredFieldValidator id="rfvTransactionID" runat="server" CssClass="error" ErrorMessage="Transaction ID is required!" Display="Dynamic" ControlToValidate="txtTransactionID" enabled="True">*</asp:RequiredFieldValidator> 
                  </contenttemplate>
              </asp:UpdatePanel>
          </td> 
        </tr>
          <tr>  
              <td class="tdCenter" colspan="2">  
                  <asp:UpdatePanel id="UpdatePanel338" runat="server">
                      <contenttemplate>
                          <asp:ValidationSummary ID="vsError" CssClass="error" runat="server" ShowMessageBox="True" /> 
                     </contenttemplate>
                  </asp:UpdatePanel>
              </td>
           </tr>
        <tr>
         <td class="tdRight" ></td>
          <td class="tdLeft" >
              <asp:UpdatePanel id="UpdatePanel2" runat="server">
                  <contenttemplate>
                        <asp:Button id="btnView" runat="server" CssClass="button" Text="View Report"></asp:Button> 
                  </contenttemplate>
              </asp:UpdatePanel>
          </td> 
        </tr>
    </table>
 </center>
 </asp:Content>