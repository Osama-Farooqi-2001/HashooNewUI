<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="../MasterPage.master" CodeFile="SetupOtherService.aspx.vb" Inherits="SetupOtherService"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
    <center> 
      <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
			<td class="tdCenter">
					<asp:label id="lblError" runat="server" CssClass="error"></asp:label>
			</td>
		</tr>
        <tr>
           <td class="tdCenter" >
            <table align="center" width="50%" class="TableHeader" >
              <tr>
                    <td style="text-align:center"  class="tdHeader" >
                        Master Other Service Setup</td>                
               </tr>
            </table>       
         <table align="center" width="50%" class="Table" >
         <tr>
            <td class="tdRight" width="40%">Other Service ID</td> 
            <td class="tdLeft" width="60%">
                <asp:UpdatePanel id="UpdatePanel12" runat="server">
                    <contenttemplate>
                        <asp:TextBox id="txtOtherServiceID" runat="server" Width="50px" CssClass="textBoxRight" ReadOnly="True"></asp:TextBox> 
                        <asp:RequiredFieldValidator id="rfvOtherServiceID" runat="server" CssClass="error" EnableClientScript="False" Display="Dynamic" ErrorMessage="Other Service ID is required!" ControlToValidate="txtOtherServiceID">*</asp:RequiredFieldValidator> 
                        <asp:regularexpressionvalidator id="revOtherServiceID" runat="server" CssClass="error" EnableClientScript="False" Display="Dynamic" ErrorMessage="Only Numeric values allowed!" ControlToValidate="txtOtherServiceID" ValidationExpression="\d+">*</asp:regularexpressionvalidator> 
                    </contenttemplate>
                </asp:UpdatePanel>
             </td>
        </tr>
        <tr>
            <td class="tdRight" width="40%">Other Service Name</td>
            <td class="tdLeft" width="60%">
                <asp:UpdatePanel id="UpdatePanel1" runat="server">
                    <contenttemplate>
                          <asp:TextBox ID="txtOtherServiceName" runat="server"  Width="250px" CssClass="textBoxLeft"></asp:TextBox>
                          <asp:RequiredFieldValidator id="rfvOtherServiceName" runat="server" ControlToValidate="txtOtherServiceName" ErrorMessage="Other Service Name is required!" CssClass="error" Display="Dynamic" EnableClientScript="False" >*</asp:RequiredFieldValidator>
                    </contenttemplate>
                </asp:UpdatePanel>
             </td>
        </tr>
        <tr>
			<td class="tdCenter" colSpan="20" align="center">
			    <asp:ValidationSummary id="vs" runat="server" CssClass="error" ShowMessageBox="True"></asp:ValidationSummary>
                &nbsp;
                <asp:UpdatePanel id="UpdatePanel5" runat="server" style="display:inline;">
                    <contenttemplate>
                        <asp:button accessKey="S" id="btnSave" runat="server" CssClass="button" Text="Save" ></asp:button> 
                    </contenttemplate>
                </asp:UpdatePanel>
                &nbsp;
                <asp:UpdatePanel id="UpdatePanel66" runat="server" style="display:inline;">
                    <contenttemplate>
                		<asp:button id="btnReset" accessKey="R" runat="server" CssClass="button" Text="Reset"></asp:button>
                    </contenttemplate>
                </asp:UpdatePanel>
			</td>            
		</tr>         
        
      </table>
      <br />
        <table align="center" width="100%" class="Table2">
          <tr>
            <td  align="center" colspan=2>
            <div class="bigscrolldata">
                <asp:UpdatePanel id="UpdatePanel6" runat="server">
                    <contenttemplate>
<asp:GridView id="gv" SkinID="subgrid" runat="server" Width="50%" DataKeyNames="Other_Service_ID" AutoGenerateColumns="False" AutoGenerateSelectbutton="True" EmptyDataText="No Data Found!" >
<Columns>
<asp:BoundField DataField="Other_Service_ID" HeaderText="Other Service ID"></asp:BoundField>
<asp:BoundField DataField="Other_Service_Name" HeaderText="Other Service Name"></asp:BoundField>
</Columns>
</asp:GridView> 
</contenttemplate>
</asp:UpdatePanel>
</div>
         </td>
        </tr>
    </table>
      </table>
  </center>
</asp:Content>