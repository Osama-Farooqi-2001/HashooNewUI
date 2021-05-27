<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemledgerReport.aspx.vb" Inherits="ItemledgerReport" %>


<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
    <table id="Table1" cellspacing="0" cellPadding="0" width="100%" border="0">
				<tr>
					<td class="tdcenter">
					<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
</asp:UpdateProgress>
	              <asp:UpdatePanel ID="Ajaxpanel1" runat="server"><ContentTemplate>		    
					<asp:label id="lblerror" runat="server" CssClass="error"></asp:label>
                 </ContentTemplate>  </asp:UpdatePanel> 
					</td>
				</tr>
				<tr>
					<td  align="center">
					<div class="bigscroll">
						<table class="Table" id="tblItemStatus" cellSpacing="1" cellPadding="1" width="100%" align="center"
							border="0">
							<tr>
								<td class="tdHeader" colSpan="8">Items Ledger Report</td>
							</tr>
                            <tr>
								<td class="tdRight">Status </td>
                                <td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel3" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlStatus" runat="server" CssClass="select" width="100px"></asp:dropdownlist>
                                    <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate = "ddlStatus" InitialValue="">*</asp:RequiredFieldValidator>
    								</ContentTemplate></asp:UpdatePanel> 
                                    
								</td>
								<td class="tdRight">Nature </td>
                                <td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel4" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlNature" runat="server" CssClass="select" width="100px"></asp:dropdownlist>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate = "ddlNature" InitialValue="">*</asp:RequiredFieldValidator>
								  </ContentTemplate>	
                                  </asp:UpdatePanel> 
							    </td>
								<td class="tdRight">Warehouse</td>
								<td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel5" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlWarehouse" runat="server" CssClass="select" width="162px"></asp:dropdownlist>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate = "ddlWarehouse" InitialValue="">*</asp:RequiredFieldValidator>
								</ContentTemplate></asp:UpdatePanel> 
									</td>
								<td class="tdRight">From Date</td>
								<td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel11" runat="server">	<ContentTemplate>	    
    								<asp:textbox id="txtFromDate" runat="server" CssClass="textBoxLeft" width="100px" MaxLength="10"></asp:textbox>
                               		<asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtFromDate" Format ="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
                            </tr>
							<tr >
								<td class="tdRight">Item </td>
								<td class="tdLeft" colspan="3">
			                        <asp:UpdatePanel id="UpdatePanel31" runat="server">
                                    <contenttemplate>
                                    <asp:TextBox id="txtItem" runat="server" CssClass="textBoxLeft" width="360px" ></asp:TextBox> 
                                        <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" 
                                            ServiceMethod="GetItemList" TargetControlID="txtItem"  
                                             CompletionListElementID="AutoCompleteMyElement"
                                            CompletionInterval="0" EnableCaching="True" 
                                            MinimumPrefixLength="1" FirstRowSelected="true"  
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                              CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionSetCount="30"
                                            UseContextKey="True">
                                        </asp:AutoCompleteExtender>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtItem">*</asp:RequiredFieldValidator>
                                    </contenttemplate> 
                                    </asp:UpdatePanel> 
                                    <div id="AutoCompleteMyElement" ></div>
                                    <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />	
                                    
								</td>
                                <td></td>
                                <td></td>
								<td class="tdRight">To Date</td>
								<td class="tdLeft">
					              <asp:UpdatePanel ID="udpToDate" runat="server">	<ContentTemplate>	    
    								<asp:textbox id="txtToDate" runat="server" CssClass="textBoxLeft" width="100px" MaxLength="10"></asp:textbox>
                               		<asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server" TargetControlID ="txtToDate" Format ="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
						        </tr>
                        
                                <tr>
                                    <td></td> 
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                   <%-- <td></td>--%>
                                  <%--  <td></td>--%>



                                    <td></td>
                                  <td></td>
                                <%--  <td></td>--%>

                                  <td>

                                  <table>

                                  <tr>

                                  
                                      <td class="tdLeft">
                                            <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="../../Images/excel-logo.jpg"
                                                Height="21px" Width="21px" AccessKey="E" Visible="false" />
                                   </td>
                                  
                                    <td class="tdright" style="padding-right: 50px" >
                                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                            <ContentTemplate>
                                                <asp:Button ID="btnView" AccessKey="V" runat="server" Text=" Search " CssClass="button" target="_blank" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                   
                                  
                                  </tr>
                                  
                                  </table>

                                  
                                  
                                  </td>
                                  
                                   
                                </tr>
						</table>
						</div>
					</td>
				</tr>
				<tr>
                <td class="tdLeft" > 
                <br /> 
                <div class="bigscroll">
                 <asp:UpdatePanel ID="Ajaxpanel8" runat="server" >
                  <ContentTemplate>
                  </ContentTemplate> </asp:UpdatePanel> 
                 </div>
               </td>
               </tr>
			</table>
</asp:Content>
