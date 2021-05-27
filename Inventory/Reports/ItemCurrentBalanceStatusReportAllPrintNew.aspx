<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReportAllPrintNew.aspx.vb" Inherits="ItemCurrentBalanceStatusReportAllPrintNew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">



<html>
	<HEAD id="HEAD1" runat="server">
	<title>..:: Enterprise Applications System ::..	</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
        <style type="text/css">
            body
            {
            	font-family: Segoe UI;
            }
            .padding th
            {
            	padding: 0px 3px 0px 3px;
            	border: 1px Solid;
            }
        </style>
        
	</HEAD>
	<body class="body">
		<FORM id="frmItemCurrentBalanceStatusReportAll" method="post" runat="server">
		 <ajaxToolkit:ToolkitScriptManager runat="Server" ID="ToolkitScriptManager1" >
         <Scripts>
        <asp:ScriptReference Path="~/scripts/jquery-1.5.1.min.js" />        
    </Scripts>
        </ajaxToolkit:ToolkitScriptManager>
			<table id="Table1" cellSpacing="0" cellPadding="4" border="0">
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
                        <table width="100%">
                            <tr>
                                <td class="tdLeft" style="height: 26px">
                                    <asp:Image runat="server" ID="imgLogo1" Style="width: 176px; height: 96px" Height="96"
                                        ImageUrl="" Width="176" border="0" name="imgLogo1" />
                                </td>
                                <td align="left">
                                    <h3>
                                        <asp:Label ID="lblCompany" runat="server" Font-Size="XX-Large" Visible="false"></asp:Label></h3>
                                </td>
                                <td class="tdRight" style="height: 26px">
                                    <asp:Image runat="server" ID="imgLogo2" Style="width: 136px; height: 46px" Height="46"
                                        ImageUrl="" Width="136" border="0" name="imgLogo2" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <b>Stock List as on <asp:Label ID="lblBalanceDate" runat="server" /></b>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3">
                                    <table style="font-size:11px" cellspacing="5" width="100%">
                                        <tr>
                                            <td align="left" style="width:90px">Category:</td><td style="width:180px" align="left"><b><asp:label ID="lblCategory" runat="server" Text="" /></b></td>
                                            <td align="left" style="width:90px">Warehouse:</td><td  align="left"><b><asp:label ID="lblWarehouse" runat="server" Text="" /></b></td></tr>
                                            <tr>
                                            <td align="left" style="width:90px">Items:</td><td align="left" ><b><asp:label ID="lblItems" runat="server" Text="" /></b></td>
                                            <td align="left" style="width:90px">Nature:</td><td align="left" ><b><asp:label ID="lblNature" runat="server" Text="" /></b></td>
                                            </tr>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
					</td>
				</tr>
				<tr>
					<td class="tdCenter">
					  <asp:GridView  ID="GridView1" EmptyDataText="No Data Found!" 
                            DataKeyNames="Item_Id" runat="server" AutoGenerateColumns="False" 
                            ShowFooter="True" BackColor="White" BorderColor="#999999" BorderStyle="None" 
                            BorderWidth="1px" CellPadding="3"
                            GridLines="None">
                          <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField ReadOnly=True DataField="Item_Id" HeaderText="Item Code"/>
                        <asp:BoundField ReadOnly=True DataField="Item_Name" HeaderText="Item Description"/>
                        <asp:BoundField ReadOnly=True DataField="Serial_No" HeaderText="Serial No"/>
                        <asp:BoundField ReadOnly=True DataField="Measurement_Type" HeaderText="Unit"/>
                       <%-- <asp:BoundField ReadOnly=True DataField="Item_Location" HeaderText="Location"/>--%>
                        
<%--                        <asp:TemplateField HeaderText="Serial No.">
                            <ItemTemplate>
								<%#Container.DataItem("Serial_No")%>
							</ItemTemplate>
                            <FooterTemplate>
                            <%# "Total "%>
                            </FooterTemplate>
                        </asp:TemplateField>
--%> 
                       <asp:TemplateField HeaderText="Qty." ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
								<%# String.Format("{0:0.00}",Container.DataItem("Balance_Quantity"))%>
							</ItemTemplate>
                            <FooterTemplate>
	                            <%# String.Format("{0:N2}", ViewState("SumBalQty"))%>
                            </FooterTemplate>

                    <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                     <%--  <asp:TemplateField HeaderText="Avg. Price" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right">
                            <ItemTemplate>
								<%# String.Format("{0:N2}", Container.DataItem("Unit_Price"))%>
							</ItemTemplate>

                    <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>--%>
                    <%--   <asp:TemplateField HeaderText="Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
								<%# String.Format("{0:N2}", String.Format("{0:0.##}", Container.DataItem("Balance_Quantity")) * String.Format("{0:0.####}", Container.DataItem("Unit_Price")))%>
							</ItemTemplate>
                            <FooterTemplate>
	                            <%# String.Format("{0:N2}", ViewState("sumTotalPrice"))%>
                            </FooterTemplate>
                      
                    <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>--%>
                        <%--<asp:BoundField ReadOnly=True DataField="Status" HeaderText="Status" ItemStyle-HorizontalAlign="Center"/>--%>
                        <asp:BoundField ReadOnly=True DataField="Nature" HeaderText="Nature" ItemStyle-HorizontalAlign="Center"/>
                        <asp:BoundField ReadOnly=True DataField="Warehouse" HeaderText="Warehouse" ItemStyle-HorizontalAlign="Center"/>
					</Columns>
                          <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                          <HeaderStyle BackColor="#B5CDE6" Font-Bold="True" ForeColor="Black" 
                              Height="40px" BorderStyle="Solid" BorderWidth="1px" Font-Size="13px" CssClass="padding" />
                          <RowStyle BackColor="#EEEEEE" ForeColor="Black"  Font-Size="12px" />
                          <FooterStyle Font-Size="12px" BorderStyle="Solid" BorderWidth="1px" />
                          <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                          <SortedAscendingCellStyle BackColor="#F1F1F1" />
                          <SortedAscendingHeaderStyle BackColor="#0000A9" />
                          <SortedDescendingCellStyle BackColor="#CAC9C9" />
                          <SortedDescendingHeaderStyle BackColor="#000065" />
                   </asp:GridView>
            	    <%--  <asp:GridView  ID="GridViewSummary" EmptyDataText="No Data Found!" 
                            DataKeyNames="Category_ID" runat="server" AutoGenerateColumns="False" 
                            ShowFooter="True" BackColor="White" BorderColor="#999999" BorderStyle="None" 
                            BorderWidth="1px" CellPadding="3" GridLines="None">
                          <AlternatingRowStyle BackColor="White" />
                    <Columns>
                        <asp:BoundField ReadOnly=True DataField="Category_ID" HeaderText="ID"/>
                        <asp:BoundField ReadOnly=True DataField="Category_Code" HeaderText="Category Code"/>
                        <asp:BoundField ReadOnly=True DataField="Category_Name" HeaderText="Category Name"/>
                       <asp:TemplateField HeaderText="Total Value" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
								<asp:Label ID="lblTotal" runat="server">
                                 <%# String.Format("{0:N2}", Container.DataItem("Total"))%>
                                 </asp:Label>
							</ItemTemplate>
                            <FooterTemplate>
	                            <%#  String.Format("{0:N2}", ViewState("sumCatTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
					</Columns>
                          <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                          <HeaderStyle BackColor="#B5CDE6" Font-Bold="True" ForeColor="Black" 
                              Height="40px" BorderStyle="Solid" BorderWidth="1px" Font-Size="13px" CssClass="padding" />
                          <RowStyle BackColor="#EEEEEE" ForeColor="Black"  Font-Size="12px" />
                          <FooterStyle Font-Size="12px"  BorderStyle="Solid" BorderWidth="1px" />
                          <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                          <SortedAscendingCellStyle BackColor="#F1F1F1" />
                          <SortedAscendingHeaderStyle BackColor="#0000A9" />
                          <SortedDescendingCellStyle BackColor="#CAC9C9" />
                          <SortedDescendingHeaderStyle BackColor="#000065" />
                   </asp:GridView>--%>
					</td>
				</tr>
				<tr>
					<td class="tdLeft" align="center">
                      <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="../../Images/excel-logo.jpg"
                            Height="21px" Width="21px" AccessKey="E" />
                    	<asp:button id="btnPrint" runat="server" Text="Print"></asp:button>
						<asp:button id="btnClose" runat="server" Text="Close"></asp:button>
                    </td>
				</tr>
				<tr>
				<td align="center">
				    <asp:Label ID="lblFooter" runat="server"  Font-Size="X-Small" Visible="false"></asp:Label>
				</td>
				</tr>
			</table>
     	</FORM>
	</body>
</html>
