<%@ Page Language="vb" AutoEventWireup="false"  MasterPageFile="~/MasterPage.master" Codefile="SetupSite.aspx.vb" Inherits="WebInventory_SetupSite"  %>
<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">
<table id="Table1" cellSpacing="0" cellPadding="0" width="100%" border="0">
				<tr>
					<td class="tdCenter">
					<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
</asp:UpdateProgress>
					<asp:UpdatePanel ID="Ajaxpanel1" runat="server"><ContentTemplate>
					<asp:label id="lblError" runat="server" CssClass="error"></asp:label>
				</ContentTemplate>	</asp:UpdatePanel> 
					</td>
				</tr>
				<tr>
					<td  align="center">
					
						<table class="Table" id="tblSetupSite" cellSpacing="0" cellPadding="0" width="40%" align="center"
							border="0">
								<tr>
								<td  colSpan="2">
									  <div class="content-header" style="text-align:left"><span >Setup Site Master</span>
                                       </div><br />
                                 </td>
							</tr>
							<tr>
								<td class="tdRight" >Main Type</td>
								<td class="tdLeft" style="padding-bottom:1px; padding-right:1px">
                                    	<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
									<asp:dropdownlist id="ddlMainType" Width="300px" runat="server" CssClass="select" AutoPostBack="True"></asp:dropdownlist>
                                    <asp:requiredfieldvalidator id="rfvMainType" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="Main Type is required"
										Display="Dynamic" ControlToValidate="ddlMainType">*</asp:requiredfieldvalidator>
									</ContentTemplate></asp:UpdatePanel> 
								</td>

							</tr>
							<tr>
								<td class="tdRight" >Main ID</td>
								<td class="tdLeft" style="padding-bottom:1px; padding-right:1px">
								<asp:UpdatePanel ID="Ajaxpanel3" runat="server"><ContentTemplate>
								    <asp:dropdownlist id="ddlMainID"  Width="300px" runat="server" CssClass="select" ></asp:dropdownlist>
								   
                              </ContentTemplate>  </asp:UpdatePanel> 
								</td>
                                </tr>
                                <tr>
                                <td></td>
                                <td >
                                 <asp:Label id="lblCustomerHint" runat="server" ForeColor="Blue">Please enter site name formally and avoid abbreviation.</asp:Label>
                                </td>
							</tr>

							<tr>
								<td class="tdCenter" colSpan="2">
									<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
									<asp:validationsummary id="vsSetupSite" runat="server" CssClass="error" ShowMessageBox="True"></asp:validationsummary>
								</ContentTemplate>	</asp:UpdatePanel>
                                    &nbsp; 
								</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="2" style="padding-bottom:2px;">
                                	<asp:UpdatePanel ID="Ajaxpanel5" runat="server"><ContentTemplate>
									<asp:button id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="View Sites"></asp:button>&nbsp;<asp:button id="btnSave" runat="server" CssClass="button" Text=" Reset " accessKey="S"></asp:button>
								</ContentTemplate>	</asp:UpdatePanel> 
								</td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td class="tdCenter"><br />
					</td>
				</tr>
				<tr>
					<td class="tdCenter"><br />
					<table class="Table2" id="table2" width="100%"
							align="center" border="0">
			    <tr>
                <td  align="center"> 
                <br /> 
               <div class="bigscrolldata">
            	<asp:UpdatePanel ID="Ajaxpanel6" runat="server"><ContentTemplate>
                    <asp:GridView  ID="GridView1" DataKeyNames="Site_ID" runat="server" OnSorting="GridView1_Sorting" Width="100%" AllowPaging="False" AllowSorting="True"  AutoGenerateColumns="False" ShowFooter="True">
                        <Columns>
                        <asp:TemplateField>
                        		<FooterTemplate>
									<asp:LinkButton Width="5" id="btnAdd" Text="Add" Runat="server" CommandName="Insert" ></asp:LinkButton>
								</FooterTemplate>
                        </asp:TemplateField>
                        	<asp:CommandField ShowEditButton="True"   /> 
								
                        <asp:TemplateField  HeaderText="Site Name">
									<ItemTemplate>
										<%#  Container.DataItem("Site_Name") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:textbox id="Add_Site" MaxLength="100" runat="server" CssClass="textBoxLeftSmall"></asp:textbox>
										<asp:requiredfieldvalidator id="rfvSite" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Site"
											Display="Dynamic" ErrorMessage="Site name is required." Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>

									<EditItemTemplate>
										<asp:textbox id="Edit_Site" MaxLength="100" Text='<%# Container.DataItem("Site_Name") %>' runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvSiteEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_Site"
											Display="Dynamic" ErrorMessage="Site name is required." Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
									
						</asp:TemplateField> 
						<asp:TemplateField HeaderText="Contact Person">
									<ItemTemplate>
										<%#  Container.DataItem("Contact_Person") %>
									</ItemTemplate>
								    <FooterTemplate>
										<asp:textbox id="Add_Contact_Person" MaxLength="50" runat="server" CssClass="textBoxLeftSmall"></asp:textbox>
										<asp:requiredfieldvalidator id="rfvContactPerson" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Add_Contact_Person" Display="Dynamic" ErrorMessage="Contact Person is required." Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:textbox id="Edit_Contact_Person" MaxLength="50" Text='<%# Container.DataItem("Contact_Person") %>' runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvContactPersonEdit" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Edit_Contact_Person" Display="Dynamic" ErrorMessage="Contact Person is required." Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
						</asp:TemplateField>
                        <asp:TemplateField HeaderText="Phone No."> 
									<ItemTemplate>
										<%#  Container.DataItem("Phone_No") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:textbox id="Add_Phone_No" MaxLength="30" runat="server" CssClass="textBoxLeftSmall"></asp:textbox>
										<asp:requiredfieldvalidator id="rfvPhoneNo" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Phone_No"
											Display="Dynamic" ErrorMessage="Phone No. is required." Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:textbox id="Edit_Phone_No" MaxLength="30" Text='<%# Container.DataItem("Phone_No") %>' runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvPhoneNoEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_Phone_No"
											Display="Dynamic" ErrorMessage="Phone No. is required." Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
	        		    </asp:TemplateField>						
						<asp:TemplateField HeaderText="Address1"> 
									<ItemTemplate>
										<%#  Container.DataItem("Address1") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:textbox id="Add_Address1" MaxLength="100" runat="server" CssClass="textBoxLeftSmall"></asp:textbox>
										<asp:requiredfieldvalidator id="rfvAddress1" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_Address1"
											Display="Dynamic" ErrorMessage="Address1 is required." Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
					
									<EditItemTemplate>
										<asp:textbox id="Edit_Address1" MaxLength="100" Text='<%# Container.DataItem("Address1") %>' runat="server" CssClass="textBoxLeftSmall">
										</asp:textbox>
										<asp:requiredfieldvalidator id="rfvAddress1Edit" runat="server" CssClass="error" EnableClientScript="False"
											ControlToValidate="Edit_Address1" Display="Dynamic" ErrorMessage="Address1 is required." Enabled="false">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
						</asp:TemplateField>
						<asp:TemplateField HeaderText="City"> 
									<ItemTemplate>
										<%#  Container.DataItem("City_Name") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList runat="server" CssClass="smallselect" id="Add_City" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlCityID()%>'/>
										<asp:requiredfieldvalidator id="rfvCity" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Add_City"
											Display="Dynamic" ErrorMessage="City is required" Enabled="False">*</asp:requiredfieldvalidator>
									</FooterTemplate>
						
									<EditItemTemplate>
										<asp:DropDownList runat="server" CssClass="smallselect" id="Edit_City" DataValueField="ID" DataTextField="Name" DataSource='<%#fillddlCityID()%>' SelectedValue=<%# Container.DataItem("City_ID")%>/>
										<asp:requiredfieldvalidator id="rfvCityEdit" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="Edit_City"
											Display="Dynamic" ErrorMessage="City is required" Enabled="False">*</asp:requiredfieldvalidator>
									</EditItemTemplate>
			    	    		</asp:TemplateField>
				    		</Columns>
                        </asp:GridView>
                   </ContentTemplate>   </asp:UpdatePanel> 
                 </div>
                    </td></tr>
                   </table> 
	              </td>
				</tr>
			</table>
</asp:Content>
