<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" Codefile="SetupGroupType.aspx.vb" Inherits="WebInventory_SetupGroupType" %>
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
				</ContentTemplate>	</asp:UpdatePanel> 
					</td>
				</tr>
				<tr>
					<td>
						<table class="Table" id="tblSetupGroupType" cellSpacing="1" cellPadding="1" width="45%"
							align="center" border="0">
							<tr>
								<td class="tdHeader" colSpan="2">Master Group Type Setup</td>
							</tr>
							<tr>
								<td class="tdRight">Group Type ID</td>
								<td class="tdLeft">
								<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
								<asp:textbox id="txtGroupTypeID" runat="server" CssClass="textBoxRight" MaxLength="5" Width="80px"></asp:textbox><asp:regularexpressionvalidator id="revGroupTypeID" runat="server" CssClass="error" ValidationExpression="\d+" ErrorMessage="Only Numeric values allowed."
										 ControlToValidate="txtGroupTypeID" EnableClientScript="False">*</asp:regularexpressionvalidator><asp:requiredfieldvalidator id="rfvGroupTypeID" runat="server" CssClass="error" ErrorMessage="Group Type ID is required"
										 ControlToValidate="txtGroupTypeID" EnableClientScript="False">*</asp:requiredfieldvalidator>
										</ContentTemplate></asp:UpdatePanel> 
										</td>
							</tr>
							<tr>
								<td class="tdRight">Group Type Name</td>
								<td class="tdleft">
								<asp:UpdatePanel ID="Ajaxpanel3" runat="server"><ContentTemplate>
								<asp:textbox id="txtGroupTypeName" runat="server" CssClass="textBoxLeft" MaxLength="30" Width="200px"></asp:textbox><asp:requiredfieldvalidator id="rfvGroupTypeName" runat="server" CssClass="error" ErrorMessage="Name is required"
										 ControlToValidate="txtGroupTypeName" EnableClientScript="False">*</asp:requiredfieldvalidator>
										</ContentTemplate></asp:UpdatePanel> 
										</td>
							</tr>
							<tr>
								<td class="tdRight">Type</td>
								<td class="tdleft">
                                <asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
									<asp:DropDownList id="ddlType" runat="server"></asp:DropDownList><asp:requiredfieldvalidator id="rfvType" runat="server" CssClass="error" ErrorMessage="Type is required" 
										ControlToValidate="ddlType" EnableClientScript="False">*</asp:requiredfieldvalidator>
									</ContentTemplate>	</asp:UpdatePanel> 
										</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="2">
								<asp:UpdatePanel ID="Ajaxpanel5" runat="server"><ContentTemplate>
								<asp:validationsummary id="vsSetupGroupType" runat="server" CssClass="error" ShowMessageBox="True"></asp:validationsummary>
								</ContentTemplate></asp:UpdatePanel> 
								</td>
							</tr>
							<tr>
								<td class="tdCenter" colSpan="2"><br>
                                <asp:UpdatePanel ID="Ajaxpanel6" runat="server"><ContentTemplate>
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
					<td class="tdCenter"><br>
						<br />
						<div class="scroll">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server"><ContentTemplate>
                      <asp:GridView  SkinID="subgrid" ID="GridView1" GridLines=None DataKeyNames="Group_Type_id" AutoGenerateColumns="true" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server" OnSorting="GridView1_Sorting" Width="100%" AllowPaging="false" AllowSorting=True >
                </asp:GridView>
		</ContentTemplate></asp:UpdatePanel>
		</div> 
						</td>
				</tr>
			</table>
</asp:Content>