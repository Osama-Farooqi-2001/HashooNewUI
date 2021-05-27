<%@ Page Language="vb" AutoEventWireup="false" Codefile="DeliveryNote.aspx.vb" Inherits="WebInventory_DeliveryNote" %>
<!DOCTYPE HTML PUBLIC "-//W3C//Dtd HTML 4.0 Transitional//EN">
<html>
	<HEAD runat="server">
	<title>..:: Enterprise Applications System ::..	</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body class="body" vLink="#0000ff" aLink="#0000ff" >
		<FORM id="frmIssue" method="post" runat="server">
		 <ajaxToolkit:ToolkitScriptManager runat="Server" ID="ToolkitScriptManager1" >
         <Scripts>
        <asp:ScriptReference Path="~/scripts/jquery-1.5.1.min.js" />        
    </Scripts>
        </ajaxToolkit:ToolkitScriptManager>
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
                            </ContentTemplate>
                        </asp:UpdatePanel>
                     </td>
				</tr>
		
				<tr>
					<td class="tdcenter">
						<table class="Table" id="Table2" cellSpacing="1" cellPadding="1" width="100%" align="center" border="0"
							border="0">
							<TBODY>
								<tr>
								<td colspan="4">
								<table width="100%">
								<tr>
									<td class="tdLeft" style="HEIGHT: 26px" colSpan="2"><asp:image runat="server" id="imgLogo1" style="WIDTH: 176px; HEIGHT: 96px" height="96"  ImageUrl="" width="176" border="0" name="imgLogo1" />
									</td>
									<td align="center"><h3><asp:Label ID="lblCompany" runat="server"></asp:Label></h3>
									<h6><u>Delivery Note</u></h6>
									</td>
									<td class="tdRight" style="HEIGHT: 26px" colSpan="2"><BR/>
										<br />
										<asp:image runat="server" id="imgLogo2" style="WIDTH: 136px; HEIGHT: 46px" height="46"  ImageUrl="" width="136" border="0" name="imgLogo2" /></td>
								</tr>
								</table>
								</td>
								</tr>
								<%--<tr>
									<td align="center" colSpan="4" valign="top">
									
									</td>
								</tr>--%>
                                <tr><td><br /><br /></td></tr>
								<asp:UpdatePanel ID="Ajaxpanel4" runat="server"><ContentTemplate>
								<tr>
									<td class="tdRight" style="WIDTH: 184px" vAlign="top">Origin:</td>
									<td class="tdLeft" style="WIDTH: 290px" vAlign="top" width="290"><asp:label id="lblOriginName" runat="server" CssClass="tdleft" Font-Bold="True"></asp:label>&nbsp;<BR>
										<asp:label id="lblOriginAddress" runat="server" CssClass="tdleft"></asp:label></td>
									<td class="tdRight" style="WIDTH: 118px" vAlign="top">Deliver To:</td>
									<td class="tdLeft" vAlign="top" width="35%"><asp:label id="lblDeliverName" runat="server" CssClass="tdleft" Font-Bold="True"></asp:label><BR>
										<asp:label id="lblDeliverAddress" runat="server" CssClass="tdleft"></asp:label></td>
								</tr>
								<tr><td><br /></td></tr>
								<tr>
									<td class="tdRight" style="WIDTH: 184px">Issue Ref. No.:
									</td>
									<td class="tdLeft" style="WIDTH: 290px" width="290">
									    <asp:label id="lblIssueRef" runat="server" CssClass="tdright"></asp:label>
									</td>
									<td class="tdRight" style="WIDTH: 118px">Issue Date:
									</td>
									<td class="tdLeft" width="35%">
    									<asp:label id="lblIssueDate" runat="server" CssClass="tdright"></asp:label>
    								</td>
								</tr>
								<tr>
									<td class="tdLeft" colSpan="4"><FONT size="1"><BR>
										</FONT>Please acknowledge the receipt of following items in perfect working 
										condition.</td>
								</tr>
								</ContentTemplate></asp:UpdatePanel>
							</TBODY>
						</table>
					</td>
				</tr>
				<tr>
					<td class="tdCenter"><br>
    				<asp:UpdatePanel ID="Ajaxpanel2" runat="server"><ContentTemplate>
					  <asp:GridView  ID="GridView1" GridLines=Both AutoGenerateColumns=false runat="server" Width="100%"  >
                        <Columns> 
                        <asp:BoundField DataField="SNo" HeaderText="S. No."/>
                        <asp:BoundField DataField="Item" HeaderText="Item"/>
                        <asp:BoundField DataField="Serial No." HeaderText="Serial No."/>

						<asp:TemplateField HeaderText="Quantity">
									<ItemTemplate>
										<%# String.Format("{0:0.##}",Container.DataItem("Quantity"))%>
										<%# Container.DataItem("Measurement_Type")%>
									</ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Site" HeaderText="Site"/>
                        <asp:BoundField DataField="Link" HeaderText="Link"/>
				    </Columns>
                </asp:GridView>
            	
            	</ContentTemplate></asp:UpdatePanel> 				
					</td>
				</tr>
				<tr>
					<td class="tdcenter"><br /><br /><br /> 
						<table class="Table" id="table3" cellSpacing="1" cellPadding="1" width="98%" align="center"
							border="0">
							<tr>
								<td class="tdRight" style="WIDTH: 122px"></td>
								<td class="tdLeft" style="WIDTH: 288px">&nbsp;&nbsp; Received by</td>
								<td class="tdLeft">&nbsp;&nbsp; Delivered by</td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 122px; HEIGHT: 31px" vAlign="bottom">Name</td>
                                <td class="tdLeft" style="WIDTH: 288px; HEIGHT: 30px">&nbsp;<FONT size="5">____________</FONT></td>
								<td style="HEIGHT: 31px"><FONT size="5">____________</FONT></td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 122px; HEIGHT: 30px" vAlign="bottom">Designation</td>
								<td class="tdLeft" style="WIDTH: 288px; HEIGHT: 30px">&nbsp;<FONT size="5">____________</FONT></td>
								<td style="HEIGHT: 30px"><FONT size="5">____________</FONT></td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 122px; HEIGHT: 30px" vAlign="bottom">Signature</td>
								<td class="tdLeft" style="WIDTH: 288px; HEIGHT: 30px">&nbsp;<FONT size="5">____________</FONT></td>
								<td style="HEIGHT: 30px"><FONT size="5">____________</FONT></td>
							</tr>
							<tr>
								<td class="tdRight" style="WIDTH: 122px" vAlign="bottom">Date</td>
								<td class="tdLeft" style="WIDTH: 288px; HEIGHT: 30px">&nbsp;<FONT size="5">____________</FONT></td>
								<td style="HEIGHT: 30px"><FONT size="5">____________</FONT></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td class="tdcenter"><br />
						<asp:UpdatePanel ID="Ajaxpanel3" runat="server">
						<ContentTemplate>
						<asp:button id="btnPrint" runat="server" Text="Print"></asp:button>
						<asp:button id="btnClose" runat="server" Text="Close"></asp:button>
						</ContentTemplate>
						</asp:UpdatePanel> 
					</td>
				</tr>
				<tr>
				<td align="center">
				<asp:Label ID="lblFooter" runat="server"  Font-Size="X-Small"></asp:Label>
				</td>
				</tr>
			</table>
     	</FORM>
	</body>
</html>
