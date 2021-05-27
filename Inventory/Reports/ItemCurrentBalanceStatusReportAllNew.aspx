<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReportAllNew.aspx.vb" Inherits="ItemCurrentBalanceStatusReportAllNew" %>


<asp:Content ID="Content5" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" language="javascript">
        function SummaryChecked() {
            var chkSummaryOnly = document.getElementById('<%=chkSummaryOnly.ClientID%>');

        }
        function SerialNoChecked() {
            var chkShowSerialNo = document.getElementById('<%=chkShowSerialNo.ClientID%>');

        }
    </script>
</asp:Content>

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
								<td class="tdHeader" colSpan="8">Item Stock Report</td>
							</tr>
                            <tr>
								<td class="tdRight">Status </td>
                                <td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel3" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlStatus" runat="server" CssClass="select" width="100px"></asp:dropdownlist>
    								</ContentTemplate></asp:UpdatePanel> 
								</td>
								<td class="tdRight">Nature </td>
                                <td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel4" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlNature" runat="server" CssClass="select" width="100px"></asp:dropdownlist>
								  </ContentTemplate>	</asp:UpdatePanel> 
							    </td>
								<td class="tdRight">Warehouse</td>
								<td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel5" runat="server">	<ContentTemplate>	    
									<asp:dropdownlist id="ddlWarehouse" runat="server" CssClass="select" width="100px"></asp:dropdownlist>
								</ContentTemplate></asp:UpdatePanel> 
									</td>
								<td class="tdRight">Date</td>
								<td class="tdLeft">
					              <asp:UpdatePanel ID="Ajaxpanel11" runat="server">	<ContentTemplate>	    
    								<asp:textbox id="txtBalanceDate" runat="server" CssClass="textBoxLeft" width="100px" MaxLength="10"></asp:textbox>
                               		<asp:Image ID="imgBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtBalanceDate" Format ="dd/MM/yyyy" PopupButtonID="imgBalanceDate"></ajaxToolkit:CalendarExtender>
								</ContentTemplate></asp:UpdatePanel> 
								</td>

<%--								<td class="tdCenter">Rec. Trans
					              <asp:UpdatePanel ID="Ajaxpanel6" runat="server">		    
								      <asp:TextBox ID="txtTransactionID" runat="server" CssClass="textBoxRight" Width="102px"></asp:TextBox>
									</asp:UpdatePanel> 
								</td>
--%>
                            </tr>
							<tr >
								<td class="tdRight" valign="top" >Item</td>
								<td class="tdLeft" valign="top" >
			                        <asp:UpdatePanel id="UpdatePanel31" runat="server">
                                    <contenttemplate>
                                    <asp:TextBox id="txtItem" runat="server" CssClass="textBoxLeft" width="150px" ></asp:TextBox> 
                            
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
                      </contenttemplate> 
                </asp:UpdatePanel> 
                <div id="AutoCompleteMyElement" ></div>
                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />	
									</td>
								<td class="tdRight"  valign="top" >Category</td>
                                <td class="tdLeft" colspan="0"  valign="top" > 
                                    <asp:UpdatePanel ID="Ajaxpanel12" runat="server"><ContentTemplate>
                                    <asp:dropdownlist CssClass="select" id="ddlRootCategoryID" runat="server" width="200px">
                                    <%--<asp:ListItem Text="< None >" Value="0"></asp:ListItem>--%>
                                    </asp:dropdownlist>
                                    </ContentTemplate></asp:UpdatePanel> 
                                </td>
                               <%-- <td class="tdRight">Priority</td>
								<td class="tdleft">
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server"><ContentTemplate>
                                        <asp:dropdownlist id="ddlPriority" runat="server" CssClass="select" >
                                        </asp:dropdownlist>
                                    </ContentTemplate></asp:UpdatePanel>
                                </td>--%>
                                <td class="tdRight">Unit Price</td>
                                
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel23650" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlUnitPriceExpression" runat="server" CssClass="select">
                                    <asp:ListItem Text="All" Value=""></asp:ListItem>
                                    <asp:ListItem Text="=" Value="="></asp:ListItem>
                                    <asp:ListItem Text=">" Value=">"></asp:ListItem>
                                    <asp:ListItem Text="<" Value="<"></asp:ListItem>
                                     <asp:ListItem Text =">=" value=">=" ></asp:ListItem>
                            <asp:ListItem Text ="<=" value="<=" ></asp:ListItem>
                            <asp:ListItem Text ="<>" value="<>" ></asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox ID="txtUnitPrice" runat="server" Width="50px" CssClass="textBoxRight"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

						</tr>
                            <tr>
                                <td></td>
                                <td></td>
                                <td class="tdLeft" colspan="4" valign="top" >
                                    <asp:CheckBox ID="chkSummaryOnly" runat="server" Text="Show Summary Only" onClick="SummaryChecked();" />
                                    <asp:CheckBox ID="chkShowSerialNo" runat="server" Text="Show Serial No" onClick="SerialNoChecked();" />
                                    <asp:CheckBox ID="chkNonZeroQuantity" runat="server" Text="Show Non-Zero Balance Only" />
                                </td>
                                            <td class="tdLeft" valign="top" >
                                                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="../../Images/excel-logo.jpg"
                                                    Height="21px" Width="21px" AccessKey="E" Visible="false" />
                                            </td>
                                <td class="tdRight" valign="top" >
                                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                                    <ContentTemplate>
                                                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text=" Search " CssClass="button" target="_blank" />&nbsp;&nbsp;&nbsp;
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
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
               <%--<tr>
                 <td align="center">
                    <asp:UpdatePanel ID="Ajaxpanel9" runat="server"><ContentTemplate>
                   Total Quantity: <asp:Label ID="lblTotalQuantity" CssClass="label" runat="server" ></asp:Label>
                  </ContentTemplate> </asp:UpdatePanel> 
                 </td>
               </tr>--%>
               	
				
			</table>
</asp:Content>

