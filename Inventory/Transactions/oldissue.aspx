<%@ Page Title="" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="oldissue.aspx.vb" Inherits="Inventory_Transactions_oldissue"  %>
<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
<table id="Table1" cellSpacing="0" cellPadding="0" align="center" width="97%" border="0">
				<tr>
					<td class="tdCenter">
    				<asp:updatepanel ID="Ajaxpanel1" runat="server">		<ContentTemplate>
                        <asp:label id="lblerror" runat="server" CssClass="error"></asp:label>
                       </ContentTemplate> </asp:updatepanel> 
                        </td>
				</tr>
				<tr>
					<td  align="center">
					<div class="bigscroll">
						<table class="Table" id="Table2" cellSpacing="1" cellPadding="1" width="100%" align="center"
							border="0">
							<tbody>
								<tr>
									<td class="tdHeader" colSpan="4">Issue Note for Old Transaction</td>
								</tr>
								<tr>
									<td class="tdRight">Document</td>
									<td class="tdLeft" colSpan="3">
				    				<asp:updatepanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlDocumentID" runat="server" CssClass="select" AutoPostBack="True"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvDocumentID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlDocumentID"
											 ErrorMessage="Document ID is required">*</asp:requiredfieldvalidator>
											</ContentTemplate></asp:updatepanel> 
											</td>
								</tr>
								<tr>
									<td class="tdRight">Transaction ID</td>
									<td class="tdLeft">
			    				<asp:updatepanel ID="Ajaxpanel3" runat="server"><ContentTemplate>		
									<asp:textbox id="txtTransactionID" runat="server" CssClass="textBoxRight" Width="145px" MaxLength="20"></asp:textbox><asp:requiredfieldvalidator id="rfvTransactionID" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="txtTransactionID"  ErrorMessage="Transaction ID is required">*</asp:requiredfieldvalidator><asp:regularexpressionvalidator id="revTransactionID" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="txtTransactionID"  ErrorMessage="Only Numeric values allowed in Transaction ID." ValidationExpression="\d+">*</asp:regularexpressionvalidator>
										</ContentTemplate>	</asp:updatepanel> 
											</td>
									<td class="tdRight">Issue&nbsp;Date</td>
									<td class="tdLeft"><asp:textbox id="txtIssueDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"></asp:textbox><asp:regularexpressionvalidator id="revIssueDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtIssueDate"
											 ErrorMessage="Issue date is required as dd/mm/yyyy" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:regularexpressionvalidator><asp:requiredfieldvalidator id="rfvIssueDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtIssueDate"
											 ErrorMessage="Issue Date is required.">*</asp:requiredfieldvalidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
								</tr>
								<tr>
									<td class="tdRight">MRR Ref.
									</td>
									<td class="tdLeft">
				    				<asp:updatepanel ID="Ajaxpanel4" runat="server">	<ContentTemplate>	
				                            <asp:TextBox ID="txtMRRRef" runat="server" AutoPostBack="True" CssClass="textBoxRight" MaxLength="20" Width="145px"></asp:TextBox>
                                            <asp:Label ID="lblMRRRefNote" runat="server" CssClass="label" Text="Enter 0 if not applicable."></asp:Label>
			        						<asp:requiredfieldvalidator id="rfvMRRRef" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtMRRRef"
		    								 ErrorMessage="MRR Ref. is required">*</asp:requiredfieldvalidator>
        							</ContentTemplate></asp:updatepanel> 
									</td>
									<td class="tdRight">Receipt Ref.
									</td>
									<td class="tdLeft">
				    				<asp:updatepanel ID="Ajaxpanel5" runat="server"><ContentTemplate>		
		                                <asp:TextBox ID="txtReceiptRef" runat="server" CssClass="textBoxRight" MaxLength="20" Width="145px"></asp:TextBox>
                                        <asp:Label ID="lblReceiptRefNote" runat="server" CssClass="label" Text="Enter 0 if not applicable."></asp:Label>
	    								<asp:requiredfieldvalidator id="rfvReceiptRef" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtReceiptRef"
										 ErrorMessage="Receipt Ref. is required">*</asp:requiredfieldvalidator>
                            </ContentTemplate></asp:updatepanel> 
									</td>
								</tr>
								<tr>
									<td class="tdRight">Issue To</td>
									<td class="tdLeft">
					    			<asp:updatepanel ID="Ajaxpanel6" runat="server">	<ContentTemplate>	
									<asp:dropdownlist id="ddlIssueTypeID" runat="server" CssClass="select" AutoPostBack="True"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvIssueTypeID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlIssueTypeID"
											 ErrorMessage="Issue To is required.">*</asp:requiredfieldvalidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    </ContentTemplate></asp:updatepanel> 
									</td>
									<td class="tdRight">Issue&nbsp;ID</td>
									<td class="tdLeft">
									<asp:updatepanel ID="Ajaxpanel7" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlIssueID" runat="server" CssClass="select" Width="200px" AutoPostBack="True"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvIssueID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlIssueID"
											 ErrorMessage="Issue ID is required.">*</asp:requiredfieldvalidator>
											</ContentTemplate></asp:updatepanel> 
											</td>
								</tr>
								<tr>
									<td class="tdRight">PHF Ref.
									</td>
									<td class="tdLeft">
									<asp:updatepanel ID="Ajaxpanel8" runat="server"><ContentTemplate>
	                                      <asp:TextBox ID="txtPHFRef" runat="server" CssClass="textBoxRight" MaxLength="10" Width="69px"></asp:TextBox>
                                          <asp:Label ID="lblPHFRefNote" runat="server" CssClass="label" Text="Enter 0 if not applicable."></asp:Label>
            							  <asp:requiredfieldvalidator id="rfvPHFRef" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtPHFRef"
										   ErrorMessage="PHF Ref. is required">*</asp:requiredfieldvalidator>
									</ContentTemplate></asp:updatepanel> 
									</td>
									<td class="tdRight">
										Warehouse</td>
									<td class="tdLeft">
									<asp:updatepanel ID="Ajaxpanel9" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlWarehouseID" runat="server" CssClass="select" Width="200px"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvWarehouseID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlWarehouseID"
											 ErrorMessage="Warehouse ID is required.">*</asp:requiredfieldvalidator>
											</ContentTemplate></asp:updatepanel> 
											</td>
								</tr>
								<tr>
									<td class="tdRight">Purpose
									</td>
									<td class="tdLeft">
									<asp:updatepanel ID="Ajaxpanel10" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlPurposeID" runat="server" CssClass="select" Width="200px"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvPurposeID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlPurposeID"
											 ErrorMessage="Purpose is required">*</asp:requiredfieldvalidator>
											</ContentTemplate></asp:updatepanel> 
											</td>
									<td class="tdRight">Service</td>
									<td class="tdLeft">
									<asp:updatepanel ID="Ajaxpanel11" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlServiceID" runat="server" CssClass="select" Width="200px"></asp:dropdownlist><asp:requiredfieldvalidator id="rfvServiceID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="ddlServiceID"
											 ErrorMessage="Service is required.">*</asp:requiredfieldvalidator>
											</ContentTemplate></asp:updatepanel> 
											</td>
								</tr>
							</TBODY>
						</table>
						</div>
					</td>
				</tr>
				<tr>
					<td class="tdCenter" colSpan="4">
					<asp:updatepanel ID="Ajaxpanel12" runat="server"><ContentTemplate>
					<asp:button id="btnAddItem" accessKey="I" runat="server" CssClass="Button" Text="Add Item"></asp:button>
					</ContentTemplate></asp:updatepanel> 
					</td>
				</tr>
				<tr>
					<td class="tdCenter"><br />
                     <asp:updatepanel ID="Ajaxpanel13" runat="server"><ContentTemplate>
                     <div class="bigscroll">
						<asp:datagrid id="dgIssueDetail" runat="server" Width="99%" PageSize="25" ShowFooter="True" AutoGenerateColumns="False" DataKeyField="UniqueID">
							<Columns>
								<asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit">
									<ItemStyle Width="30px"></ItemStyle>
								</asp:EditCommandColumn>
								<asp:TemplateColumn>
									<ItemTemplate>
										<asp:LinkButton  id="btnDel" Text="Delete" Runat="server" CommandName="Delete"></asp:LinkButton>
									</ItemTemplate>
									<FooterTemplate>
										<asp:LinkButton  id="btnAdd" Text="Add" Runat="server" CommandName="Insert"></asp:LinkButton>
									</FooterTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Item">
									<ItemTemplate>
										<%#  Container.DataItem("Item Name") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_Item" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemID()%>' Width="300px"/>
										<asp:requiredfieldvalidator id="rfvItem" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Item"
											 ErrorMessage="Item is required." EnableViewState="False" Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_Item" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemID()%>' SelectedValue=<%# Container.DataItem("Item_ID")%>  Width="300px"/>
										<asp:requiredfieldvalidator id="rfvItemEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_Item"
											 ErrorMessage="Item is required" Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Serial No">
									<ItemTemplate>
										<%#  Container.DataItem("Serial_No") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:textbox id="Add_SerialNo" MaxLength="30" Width="110px" runat="server" CssClass="textBoxLeftSmall"></asp:textbox>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:textbox id="Edit_SerialNo" MaxLength="30" Text='<%# Container.DataItem("Serial_No") %>' Width="110px" runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Quantity">
									<ItemTemplate>
										<%#  Container.DataItem("Quantity") %>
										<%#  Container.DataItem("Measurement_Type") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:textbox id="Add_Quantity" Width="40px" MaxLength="6" runat="server" CssClass="textBoxRightSmall"></asp:textbox>
										<asp:requiredfieldvalidator id="rfvQuantity" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Quantity"
											 ErrorMessage="Quantity is required." Enabled="False">*</asp:requiredfieldvalidator>
										<asp:regularexpressionvalidator id="revQuantity" runat="server" CssClass="error" ErrorMessage="Quantity must be greater than 0."
											 ControlToValidate="Add_Quantity" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:textbox id="Edit_Quantity" MaxLength="6" Text='<%# Container.DataItem("Quantity") %>' Width="40px" runat="server" CssClass="textBoxRightSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvQuantityEdit" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Edit_Quantity"  ErrorMessage="Quantity is required." Enabled="False">*</asp:requiredfieldvalidator>
										<asp:regularexpressionvalidator id="revQuantityEdit" runat="server" CssClass="error" ErrorMessage="Quantity must be greater than 0."
											 ControlToValidate="Edit_Quantity" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Type">
									<ItemTemplate>
										<%#Container.DataItem("Type")%>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_Type" DataValueField="Type_ID" DataTextField="Type" DataSource='<%#fillddlItemType()%>'/>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_Type" DataValueField="Type_ID" DataTextField="Type" DataSource='<%#fillddlItemType()%>' SelectedValue=<%# Container.DataItem("Type_ID")%> />
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Nature">
									<ItemTemplate>
										<%#  Container.DataItem("Nature") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_Nature" DataValueField="Nature_ID" DataTextField="Nature" DataSource='<%#fillddlNatureID()%>'/>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_Nature" DataValueField="Nature_ID" DataTextField="Nature" DataSource='<%#fillddlNatureID()%>' SelectedValue=<%# Container.DataItem("Nature_ID")%> />
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Status">
									<ItemTemplate>
										<%#  Container.DataItem("Status") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_Status" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemStatus()%>' />
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_Status" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlItemStatus()%>' SelectedValue=<%# Container.DataItem("Status_ID")%> />
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Site">
									<ItemTemplate>
										<%#  Container.DataItem("From_Site") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_FromSite" DataValueField="Site_ID" DataTextField="Site_Name" DataSource='<%#fillddlSite("From_Site_ID")%>'/>
										<asp:requiredfieldvalidator id="rfvFromSite" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_FromSite"
											 ErrorMessage="Site is required." EnableViewState="False" Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_FromSite" DataValueField="Site_ID" DataTextField="Site_Name" DataSource='<%#fillddlSite("From_Site_ID")%>' SelectedValue=<%# Container.DataItem("From_Site_ID")%> />
										<asp:requiredfieldvalidator id="rfvFromSiteEdit" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Edit_FromSite"  ErrorMessage="Site is required." EnableViewState="False"
											Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Link">
									<ItemTemplate>
										<%#  Container.DataItem("To_Site") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Add_ToSite" DataValueField="Site_ID" DataTextField="Site_Name" DataSource='<%#fillddlSite("To_Site_ID")%>'/>
										<asp:requiredfieldvalidator id="rfvToSite" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_ToSite"
											 ErrorMessage="Link is required." EnableViewState="False" Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="smallselect" runat="server" id="Edit_ToSite" DataValueField="Site_ID" DataTextField="Site_Name" DataSource='<%#fillddlSite("To_Site_ID")%>' SelectedValue=<%# Container.DataItem("To_Site_ID")%>/>
										<asp:requiredfieldvalidator id="rfvToSiteEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_ToSite"
											 ErrorMessage="Link is required." EnableViewState="False" Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
								</asp:TemplateColumn>
							</Columns>
						</asp:datagrid>
						</div>
						</ContentTemplate></asp:updatepanel> 
						</td>
				</tr>
				<tr>
					<td  align="center"><br>
						<table class="Table" id="table3" cellSpacing="1" cellPadding="1" width="70%" align="center"
							border="0">
							<tr>
								<td class="tdHeader" colSpan="4">Signatories</td>
							</tr>
							<tr>
								<td class="tdRight" >Prepared By</td>
								<td class="tdLeft" ><asp:textbox id="txtPreparedBy" runat="server" CssClass="textBoxLeft" Width="165px" MaxLength="30"></asp:textbox><asp:requiredfieldvalidator id="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required."
										 ControlToValidate="txtPreparedBy" EnableClientScript="False">*</asp:requiredfieldvalidator></td>
								<td class="tdRight" >Prepared Date</td>
								<td class="tdLeft"><asp:textbox id="txtPreparedDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"></asp:textbox><asp:regularexpressionvalidator id="revPreparedDate" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy"
										 ControlToValidate="txtPreparedDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:regularexpressionvalidator><asp:requiredfieldvalidator id="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
										 ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:requiredfieldvalidator></td>
							</tr>
							<tr>
								<td class="tdRight">Received By</td>
								<td class="tdLeft" ><asp:textbox id="txtReceivedBy" runat="server" CssClass="textBoxLeft" Width="165px" MaxLength="30"
										ReadOnly="True"></asp:textbox></td>
								<td class="tdRight" >Received Date</td>
								<td class="tdLeft"><asp:textbox id="txtReceivedDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"
										ReadOnly="True"></asp:textbox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
									<asp:checkbox id="chkReceivedByApproved" runat="server" Text="Approved"></asp:checkbox></td>
							</tr>
							<tr>
								<td class="tdRight" >Checked By</td>
								<td class="tdLeft" ><asp:textbox id="txtCheckedBy" runat="server" CssClass="textBoxLeft" Width="165px" MaxLength="30"
										ReadOnly="True"></asp:textbox></td>
								<td class="tdRight" >Checked Date</td>
								<td class="tdLeft"><asp:textbox id="txtCheckedDate" runat="server" CssClass="textBoxLeft" Width="88px" MaxLength="10"
										ReadOnly="True"></asp:textbox>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
									<asp:checkbox id="chkCheckedByApproved" runat="server" Text="Approved"></asp:checkbox></td>
							</tr>
						</table>
						</td>
				<tr>
					<td class="tdcenter"></td>
				</tr>
				<tr>
					<td class="tdcenter"><br>
						<table class="Table" id="table4" cellSpacing="1" cellPadding="1" width="70%" align="center"
							border="0">
							<tr>
								<td class="tdRight" style="WIDTH: 227px; HEIGHT: 11px">Send to</td>
								<td class="tdLeft" style="HEIGHT: 11px">
								<asp:updatepanel ID="Ajaxpanel14" runat="server"><ContentTemplate>
								<asp:dropdownlist id="ddlSendTo" runat="server" CssClass="select"></asp:dropdownlist>
									<asp:requiredfieldvalidator id="rfvSendTo" runat="server" CssClass="error" ErrorMessage="Send To is required."
										 ControlToValidate="ddlSendTo" EnableClientScript="False">*</asp:requiredfieldvalidator>
										</contenttemplate></asp:updatepanel> 
										</td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 227px; HEIGHT: 11px">Sending Reason</td>
								<td class="tdLeft" style="HEIGHT: 11px"><asp:textbox id="txtSendingReason" runat="server" CssClass="textBoxLeft" Width="500px" TextMode="MultiLine"
										Height="48px"></asp:textbox></td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="4">
								<asp:updatepanel ID="Ajaxpanel15" runat="server"><ContentTemplate>
								<asp:validationsummary id="vsIssue" runat="server" CssClass="error" Width="473px" ShowMessageBox="True"></asp:validationsummary>
								</contenttemplate></asp:updatepanel> 
								</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="4"><br>
                                <asp:updatepanel ID="Ajaxpanel16" runat="server"><ContentTemplate>
									<asp:button id="btnSave" accessKey="S" runat="server" CssClass="Button" Text="Save"></asp:button>&nbsp;<asp:button 
                                        id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="Search" 
                                        Visible="False"></asp:button>&nbsp;<asp:button id="btnReset" runat="server" CssClass="Button" Text="Reset"></asp:button>&nbsp;
									<asp:button id="btnBack" runat="server" CssClass="Button" Text="Back" 
                                        Visible="False"></asp:button>
									</contenttemplate></asp:updatepanel> 
									</td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
</asp:Content>

