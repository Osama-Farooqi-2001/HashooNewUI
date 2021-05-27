<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" Codefile="SetupGroup.aspx.vb" Inherits="WebInventory_SetupGroup"  %> 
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
					<asp:label id="lblerror" runat="server" CssClass="error"></asp:label>
					</ContentTemplate></asp:UpdatePanel> 
					</td>
				</tr>
				<tr>
					<td>
						<table class="Table" id="tblSetupGroup" cellSpacing="1" cellPadding="1" width="45%" align="center"
							border="0">
							<tr>
								<td class="tdHeader" colSpan="2">Master Group Setup</td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 174px">Group ID</td>
								<td class="tdLeft">
								<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
								<asp:textbox id="txtGroupID" runat="server" CssClass="textBoxLeft" Width="80px" MaxLength="5"></asp:textbox><asp:regularexpressionvalidator id="revGroupID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtGroupID"
										 ErrorMessage="Only Numeric values allowed." ValidationExpression="\d+">*</asp:regularexpressionvalidator><asp:requiredfieldvalidator id="rfvGroupID" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtGroupID"
										 ErrorMessage="Group ID is required">*</asp:requiredfieldvalidator>
										</ContentTemplate></asp:UpdatePanel> 
										</td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 174px">Group Name</td>
								<td class="tdleft">
								<asp:UpdatePanel ID="Ajaxpanel3" runat="server"><ContentTemplate>
								<asp:textbox id="txtGroupName" runat="server" CssClass="textBoxLeft" Width="200px" MaxLength="30"></asp:textbox><asp:requiredfieldvalidator id="rfvGroupName" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtGroupName"
										 ErrorMessage="Docuemnt Name is required">*</asp:requiredfieldvalidator>
										</ContentTemplate></asp:UpdatePanel> 
										</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="2">
								<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
								<asp:validationsummary id="vsSetupGroup" runat="server" CssClass="error" ShowMessageBox="True"></asp:validationsummary>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="2"><br>
                                <asp:UpdatePanel ID="Ajaxpanel5" runat="server"><ContentTemplate>
									<asp:button id="btnSave" accessKey="S" runat="server" CssClass="Button" Text="Save"></asp:button>
<%--									<asp:button id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="Search"></asp:button>
--%>									<asp:button id="btnReset" accessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:button>
									</ContentTemplate></asp:UpdatePanel> 
									</td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td  align="center"><br />
					<div class="scroll">
                    <asp:UpdatePanel ID="Ajaxpanel6" runat="server"><ContentTemplate>
						<asp:datagrid id="dgGroupDetail" runat="server" Width="100%" DataKeyField="ID" 
							AllowSorting="True" ShowFooter="True"
							AutoGenerateColumns="False">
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
								<asp:TemplateColumn HeaderText="Form">
									<ItemTemplate>
										<%#  Container.DataItem("FormName") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Add_Form" DataValueField="Form_ID" DataTextField="Name" DataSource='<%#fillddlFormID()%>'/>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Edit_Form" DataValueField="Form_ID" DataTextField="Name" DataSource='<%#fillddlFormID()%>' SelectedValue=<%# Container.DataItem("Form_ID")%>/>
									</EditItemTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="Group Type">
									<ItemTemplate>
										<%#  Container.DataItem("GroupTypeName") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Add_Group_Type" DataValueField="Group_Type_ID" DataTextField="Name" DataSource='<%#fillddlGroupTypeID()%>'/>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Edit_Group_Type" DataValueField="Group_Type_ID" DataTextField="Name" DataSource='<%#fillddlGroupTypeID()%>' SelectedValue=<%# Container.DataItem("Group_Type_ID")%> />
									</EditItemTemplate>
								</asp:TemplateColumn>
							</Columns>
							<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>
                            <AlternatingItemStyle BackColor="#DCDCDC" />
						</asp:datagrid>
						</ContentTemplate></asp:UpdatePanel> 
						</div>
					
						</td>
				</tr>
				<tr>
					<td class="tdCenter"><br />
					<div class="scroll">
					<asp:UpdatePanel ID="Ajaxpanel7" runat="server"><ContentTemplate>
						<asp:datagrid id="dgAssignUserGroup" runat="server" CssClass="tdleft" Width="100%" DataKeyField="User_ID"
							AllowSorting="True" PageSize="25" ShowFooter="True"
							AutoGenerateColumns="False">
							<Columns>
								<asp:EditCommandColumn UpdateText="Update" CancelText="Cancel" EditText="Edit">
									<ItemStyle Width="30px"></ItemStyle>
								</asp:EditCommandColumn>
								<asp:TemplateColumn>
									<ItemTemplate>
										<asp:LinkButton  id="btnDelUserGroup" Text="Delete" Runat="server" CommandName="Delete"></asp:LinkButton>
									</ItemTemplate>
									<FooterTemplate>
										<asp:LinkButton  id="btnAddUserGroup" Text="Add" Runat="server" CommandName="Insert"></asp:LinkButton>
									</FooterTemplate>
								</asp:TemplateColumn>
								<asp:TemplateColumn HeaderText="User ID">
									<ItemTemplate>
										<%#  Container.DataItem("User_ID") %>
									</ItemTemplate>
									<FooterTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Add_User_ID" DataValueField="User_ID" DataTextField="User_ID" DataSource='<%#fillddlUserID()%>'/>
									</FooterTemplate>
									<EditItemTemplate>
										<asp:DropDownList CssClass="select" runat="server" id="Edit_User_ID" DataValueField="User_ID" DataTextField="User_ID" DataSource='<%#fillddlUserID()%>' SelectedValue=<%# Container.DataItem("User_ID")%> />
									</EditItemTemplate>
								</asp:TemplateColumn>
							</Columns>
							<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>
                            <AlternatingItemStyle BackColor="#DCDCDC" />
						</asp:datagrid>
						</ContentTemplate></asp:UpdatePanel> 
						</div>
				
						</td>
				</tr>
				<tr>
					<td class="tdCenter"><br />
						<div class="scroll">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server"><ContentTemplate>
                      <asp:GridView SkinID="subgrid"  ID="GridView1" GridLines="None" DataKeyNames="ID" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server" OnSorting="GridView1_Sorting" Width="100%" AllowPaging="false" AllowSorting=True >
                       <Columns>
                            <asp:boundfield HeaderText="Group ID" DataField="ID"/>
                            <asp:BoundField HeaderText="Group Name" datafield="Name"/>
                       </Columns>
                       </asp:GridView>
                        
                   </ContentTemplate></asp:UpdatePanel> 
                   </div>
                   </td>
				</tr>
			</table>
</asp:Content>