<%@ Page Language="vb" AutoEventWireup="false" Codefile="ItemTransactionHistoryReport.aspx.vb" Inherits="ItemTransactionHistoryReport" MasterPageFile="~/MasterPage.master"  %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">


        <div class="content-header">
                <p>Item Transaction History Report</p>
        </div>
  

  <table class="tbl-content"> 

        <tr>
            <td colspan="4">  
             <asp:UpdatePanel ID="UpdatePanel1" runat="server">	<ContentTemplate>	
                <asp:Label ID="lblerror" runat="server" CssClass="Error"></asp:Label>
            </ContentTemplate></asp:UpdatePanel> 
            </td>
            </tr> 

            	<tr>
								<td class="tdRight">Transaction</td>
								<td class="tdLeft" >
								<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
								<asp:dropdownlist id="ddlTransaction" runat="server" CssClass="select" AutoPostBack="True"></asp:dropdownlist>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
								<td class="tdRight">Item</td>
								<td class="tdLeft" >
							<asp:UpdatePanel id="UpdatePanel31" runat="server">
                        <contenttemplate>
                        <asp:TextBox id="txtItem" runat="server" CssClass="textBoxLeft" Width="150px" ></asp:TextBox> 
                            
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
    							<td class="tdRight">From Date</td>
											<td class="tdLeft">
											<asp:UpdatePanel ID="Ajaxpanel11" runat="server"><ContentTemplate>
											<asp:textbox id="txtFromDate" runat="server" CssClass="textBoxLeft" Width="100px" MaxLength="10"></asp:textbox>
											<asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                                            <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtFromDate" Format ="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                                            </ContentTemplate></asp:UpdatePanel> 
								</td>
                            </tr>
                            <tr>
								<td class="tdRight">Trans Type</td>
								<td class="tdLeft" >
								<asp:UpdatePanel ID="Ajaxpanel3" runat="server"><ContentTemplate>
								<asp:dropdownlist id="ddlFormID" Enabled="false" runat="server" CssClass="select"></asp:dropdownlist>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
								<td class="tdRight">Serial No.</td>
								<td class="tdLeft" >
											<asp:UpdatePanel ID="Ajaxpanel9" runat="server"><ContentTemplate>
											<asp:textbox id="txtSerialNo" runat="server" CssClass="textBoxLeft" Width="100px" MaxLength="30"></asp:textbox>
											</ContentTemplate></asp:UpdatePanel> 
								</td>
								<td class="tdRight"  >
											To Date
								</td>
								<td class="tdLeft">
											<asp:UpdatePanel ID="Ajaxpanel13" runat="server"><ContentTemplate>
											<asp:textbox id="txtToDate" runat="server" CssClass="textBoxLeft" Width="100px" MaxLength="10"></asp:textbox>
											<asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" Width="20" Height="20" />
                                            <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtToDate" Format ="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                                           </ContentTemplate> </asp:UpdatePanel> 
							   </td>
                        	</tr>
                      
                            <tr>
   											<td class="tdRight">Warehouse</td> 
											<td class="tdLeft">
											<asp:UpdatePanel ID="Ajaxpanel23" runat="server"><ContentTemplate>
											<asp:dropdownlist id="ddlWarehouse" runat="server" CssClass="select"></asp:dropdownlist>
											</ContentTemplate></asp:UpdatePanel> 
											</td>
   											
                            
                            </tr>
                        	<tr>
								<%--<td class="tdRight">PHF ID </td> 

		                   <td class="tdLeft" >
    								<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
                                    <asp:TextBox ID="txtPHFRef" runat="server" CssClass="textBoxLeft" Width="120px"></asp:TextBox>
							</ContentTemplate></asp:UpdatePanel> 
								</td>
								<td class="tdRight" >MRR ID</td>
								<td class="tdLeft" colSpan="1">
								<asp:UpdatePanel ID="Ajaxpanel5" runat="server"><ContentTemplate>
                                    <asp:TextBox ID="txtMRRRef" runat="server" CssClass="textBoxLeft" Width="120px"></asp:TextBox>
								</ContentTemplate></asp:UpdatePanel> 
								</td>--%>
									<td class="tdRight">
									<asp:UpdatePanel ID="Ajaxpanel18" runat="server"><ContentTemplate>
											<asp:button id="btnView" accessKey="S" runat="server" CssClass="button" Text="Search"></asp:button>
    								</ContentTemplate>	</asp:UpdatePanel> 
										</td>
								<td class="tdLeft" >
                                    <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" 
                                        ImageUrl="~/App_Themes/Main/img/excel2.jpg" Width="80" Height="23" AccessKey="E" Style="display:inline;float:right;"  />

                                 </td>
							</tr>



  </table>
  
    
    <table id="Table1" cellSpacing="0" cellPadding="0" width="100%" border="0">
        <tr>
        <td> 
                  <asp:UpdatePanel ID="Ajaxpanel19" runat="server" ><ContentTemplate>
                    <asp:GridView  ID="GridView1" EmptyDataText="No Data Found!" runat="server" OnSorting="GridView1_Sorting" Width="100%"  AllowPaging="false" AllowSorting="True" AutoGenerateColumns="False" >
                  			<Columns>
								<asp:TemplateField HeaderText="Rec Trans ID">
									<ItemTemplate>
										<a href="../transactions/receipt.aspx?TransactionID=<%#Container.DataItem(0)%>&FormID=<%#Container.DataItem(3)%>"  target="_blank" >
											<!-- <%#Container.DataItem(0)%> 0 is Column Index of Receipt Trans, due to problem in Design Mode, if use Column Name-->
											<%# Container.DataItem(0) %>
										</a>
									</ItemTemplate>
								</asp:TemplateField>
								<asp:TemplateField HeaderText="Iss Trans ID">
									<ItemTemplate>
										<a href="../transactions/issue.aspx?TransactionID=<%#Container.DataItem(1)%>&FormID=<%#Container.DataItem(3)%>"  target="_blank" >
											<!-- <%#Container.DataItem(1)%> 1 is Column Index of Issue Trans, due to problem in Design Mode, if use Column Name-->
											<%# Container.DataItem(1) %>
										</a>
									</ItemTemplate>
								</asp:TemplateField>
								
                        <asp:BoundField ReadOnly=True DataField="Date" HeaderText="Date"/>
                        <asp:BoundField ReadOnly=True DataField="Document" HeaderText="Trans Name"/>
                        <asp:BoundField ReadOnly=True DataField="ID" HeaderText="Particular"/>
                        <asp:BoundField ReadOnly=True DataField="From_Site_Name" HeaderText="Site"/>
                        <asp:BoundField ReadOnly=True  DataField="Item_Name" HeaderText="Item"/>
                        <asp:BoundField ReadOnly=True DataField="Serial_No" HeaderText="Serial No."/>
                        <asp:BoundField ReadOnly=True DataField="Rec_Quantity" HeaderText="Rec Qty" HtmlEncode="False" DataFormatString="{0:0.##}"/>
                        <asp:BoundField ReadOnly=True DataField="Iss_Quantity" HeaderText="Iss Qty" HtmlEncode="False" DataFormatString="{0:0.##}"/>
					</Columns>
                   </asp:GridView>
                </ContentTemplate> </asp:UpdatePanel> 
             </div>
               </td>
               </tr>
                     	<tr>
				    <td align="center" style="height: 24px">
				    <asp:UpdatePanel ID="Ajaxpanel36" runat="server"><ContentTemplate>
				    <asp:button ID="btnFirst" runat="server" Text="First" cssclass="button" CommandName="First" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnPrevious" runat="server" Text="Previous" cssclass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnNext" runat="server" Text="Next" cssclass="button" CommandName="Next" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnLast" runat="server" Text="Last" cssclass="button" CommandName="Last" OnCommand="ChangePage" Visible="False"/>
	               </ContentTemplate>	</asp:UpdatePanel> 
				    </td>
				</tr>
				<tr>
				    <td align="center">
                        <asp:UpdatePanel ID="Ajaxpanel37" runat="server"><ContentTemplate>
                        <asp:label ID="lblPageText1" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:label>
                        <asp:label ID="lblCurrentPage" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent"></asp:label>&nbsp;<asp:label ID="lblPageText2" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:label>
                        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                       </ContentTemplate> </asp:UpdatePanel> 
<%--                        <asp:UpdatePanel ID="Ajaxpanel38" runat="server"><ContentTemplate>
                            
                       </ContentTemplate> </asp:UpdatePanel> --%>
                        </td>
				</tr>
		
               
			</table>
</asp:Content>
