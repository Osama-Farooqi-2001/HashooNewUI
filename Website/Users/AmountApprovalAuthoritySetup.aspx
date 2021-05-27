<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AmountApprovalAuthoritySetup.aspx.vb" MasterPageFile ="../MasterPage.master" Inherits="AmountApprovalAuthoritySetup"  %>
<asp:Content ContentPlaceHolderID="head" runat="server">
<style>
    .HideColumn
    {
    	display:none;
    }
    
</style>
</asp:Content>
<asp:Content ContentPlaceHolderID ="bodyContentPlaceHolder" runat="server" >
   
   <div class="content-header">
        <p>Amount Approval Authority Setup</p>
    </div>
        
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with <span class="error">*</span> are mandatory</span>
            </td>
        </tr>
    </table>

    <table class="tbl-content" border="0">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                    <ContentTemplate>
                        <asp:label id="lblError" runat="server" CssClass="error"></asp:label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr>
        <td class="tdRight" width="40%"></td> 
            <td class="tdLeft" width="60%">
                <asp:UpdatePanel id="UpdatePanel1" runat="server">
                    <contenttemplate>
                        <asp:TextBox id="txtAmountApprovalAuthorityID" Visible ="false" runat="server" Width="50px" CssClass="textBoxRight" ReadOnly="True"></asp:TextBox> 
                    </contenttemplate>
                </asp:UpdatePanel>
             </td>
        </tr>

        <tr>
				<td class="tdRight" width="40%" >Transaction<span class="error">*</span></td>
				<td class="tdLeft" width="60%" >
              			<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
                        <asp:DropDownList ID="ddlForm" runat="server" SkinID="Inventory" />
						<asp:requiredfieldvalidator id="rfvForm" runat="server" CssClass="error" ControlToValidate="ddlForm" InitialValue="0"
								Display="Dynamic" ErrorMessage="Form ID is required" EnableClientScript="False">*</asp:requiredfieldvalidator>
						</ContentTemplate></asp:UpdatePanel> 
				</td>
	 	</tr>
         <tr>
            <td class="tdRight" width="40%" >Approval<span class="error">*</span></td>
            <td class="tdLeft" width="60%" >
             	<asp:UpdatePanel ID="Ajaxpanel3" runat="server"><ContentTemplate>
                        <asp:DropDownList ID="ddlApproval" runat="server"  />
						<asp:requiredfieldvalidator id="rfvApprval" runat="server" CssClass="error" ControlToValidate="ddlApproval" InitialValue="0"
								Display="Dynamic" ErrorMessage="Approval ID is required" EnableClientScript="False">*</asp:requiredfieldvalidator>
               </ContentTemplate> 
               </asp:UpdatePanel> 
            </td>
        </tr>
         <tr>
            <td class="tdRight" width="40%" >Employee<span class="error">*</span></td>
            <td class="tdLeft" width="60%" >
             	<asp:UpdatePanel ID="Ajaxpanel21" runat="server"><ContentTemplate>
                        <asp:DropDownList ID="ddlUser" runat="server"  SkinID="Inventory" />
						<asp:requiredfieldvalidator id="rfvUser" runat="server" CssClass="error" ControlToValidate="ddlUser" InitialValue="0"
								Display="Dynamic" ErrorMessage="User ID is required" EnableClientScript="False">*</asp:requiredfieldvalidator>
                </ContentTemplate></asp:UpdatePanel> 
            </td>
        </tr> 
         <tr>
            <td class="tdRight" width="40%" >Amount<span class="error">*</span></td>
            <td class="tdLeft" width="60%" >
             	<asp:UpdatePanel ID="Ajaxpanel22" runat="server">
                <ContentTemplate>
                    <asp:TextBox ID="txtAmount" runat="server" Text='0' SkinID="small-textboxNumeric"></asp:TextBox>
                    <asp:FilteredTextBoxExtender id="ftbAmount" runat="server" ValidChars="0123456789." FilterMode="ValidChars" TargetControlID="txtAmount" />
                    <asp:RequiredFieldValidator ID="rfvAmount" runat="server" EnableViewState="False"
                        CssClass="error" ControlToValidate="txtAmount"
                        Display="Dynamic" ErrorMessage="Amount is required!" >*</asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revAmount" runat="server" CssClass="error"
                        ErrorMessage="Only numeric value is allowed in Amount!" Display="Dynamic"
                        ControlToValidate="txtAmount"  
                        ValidationExpression="^[-+]?\d+(\.\d+)?$">*</asp:RegularExpressionValidator> 
                    <asp:CompareValidator ID="cmpAmount" runat="server" ControlToValidate="txtAmount"
                        Operator="GreaterThan" Display="Dynamic" Type="Double" ValueToCompare="0" ErrorMessage="Amount should be greater than 0"
                        Text="*" />
                </ContentTemplate> 
                </asp:UpdatePanel> 
            </td>
        </tr> 

       <tr>
            <td class="tdCenter" colspan="4">
                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary id="vs" runat="server" CssClass="error" ShowMessageBox="True"></asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    
   </table>

    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td class="tdCenter" colSpan="2" align="center">
                <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                    <ContentTemplate>
    				    <asp:button id="btnSave" accessKey="S" runat="server" Text="Save"></asp:button>
                        &nbsp;
					    <asp:button id="btnReset" accessKey="R" runat="server" Text="Reset"></asp:button>
				    </ContentTemplate>
                </asp:UpdatePanel> 
			</td>
      
        </tr>

      </table>

         <div class="clear">
    </div>
    <br />

      <div class="gridscroll">

      <asp:UpdatePanel id="UpdatePanel61" runat="server">
            <contenttemplate> 

            <asp:GridView ID="gvAmountApproval" SkinID="WithOutPaging" runat="server" DataKeyNames="Amount_Approval_Authority_ID" AutoGenerateColumns="False" AutoGenerateSelectbutton="True" EmptyDataText="No Data Found!">
                    <Columns>
                            <asp:boundfield HeaderText="ID" DataField="Amount_Approval_Authority_ID"/>
                            <asp:BoundField HeaderText="Form ID" datafield="Form_ID" ItemStyle-CssClass="HideColumn" HeaderStyle-CssClass="HideColumn"/>
                            <asp:BoundField HeaderText="Transaction" datafield="Form_Name"/>
                            <asp:BoundField HeaderText="Approval" datafield="Approval_ID"/>
                            <asp:BoundField HeaderText="User ID" datafield="User_ID" NullDisplayText=" "  ItemStyle-CssClass="HideColumn" HeaderStyle-CssClass="HideColumn"/>
                            <asp:BoundField HeaderText="Employee" DataField="User_Name" />
                            <asp:BoundField HeaderText="Amount" datafield="Amount" NullDisplayText=" " DataFormatString="{0:N}" />
                            <asp:BoundField HeaderText="Prepared By" DataField="Prepared_By_ID" />
                            <asp:BoundField HeaderText="Prepared Date" DataField="Prepared_Date" DataFormatString="{0:dd/M/yyyy}" />
                    </Columns>
                </asp:GridView>

            </contenttemplate> 
      </asp:UpdatePanel>
     </div> 
   
   <%--<table width="100%">
        <tr>
			<td class="tdCenter" >
			<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
</asp:UpdateProgress>
					<asp:UpdatePanel ID="Ajaxpanel1" runat="server"><ContentTemplate>
					
					</ContentTemplate></asp:UpdatePanel> 
			</td>
		</tr>
        <tr>
           <td>
            <table align="center" width="70%" class="TableHeader" >
              <tr>
                    <td style="text-align:center"  class="tdHeader" >
                        <span style="font-size: 10pt">Amount Approval Authority Setup</span>
                    </td>                
               </tr>
            </table>       
         
         <table align="center" width="70%" class="Table" >
        <tr>
            <td class="tdRight" width="40%">ID</td> 
            <td class="tdLeft" width="60%">
                <asp:UpdatePanel id="UpdatePanel12" runat="server">
                    <contenttemplate>
                
                 </contenttemplate>
                </asp:UpdatePanel>
             </td>
        </tr>
			
        <tr>
			
        </tr>
        </table>
       </td> 
      </tr> 
       <tr>
            <td>  
            </td> 
       </tr>
      </table>

        <table align="center" width="60%" class="Table">
     	<tr>
            <td class="tdCenter" colspan=2> <br />
                     <div class="bigscroll">
              <asp:UpdatePanel ID="Ajaxpanel17" runat="server"><ContentTemplate>
    	        
			</ContentTemplate></asp:UpdatePanel> 
			   </div>
            </td>
        </tr>
    </table>
--%>
    </asp:Content>
 