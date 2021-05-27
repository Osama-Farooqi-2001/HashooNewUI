<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReportAllPrintNew.aspx.vb"
    Inherits="ItemCurrentBalanceStatusReportAllPrintNew" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head id="HEAD1" runat="server">
     <title>.::: Procure-To-Pay :::. </title>
    <meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
    <meta content="Visual Basic .NET 7.1" name="CODE_LANGUAGE">
    <meta content="JavaScript" name="vs_defaultClientScript">
    <meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
    <link href="~/App_Themes/Main/CSS/new-gui.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        body {
            font-family: Segoe UI;
        }

        .padding th {
            padding: 0px 3px 0px 3px;
            border: 1px Solid;
        }
    </style>
</head>
<body class="body">
    <form id="frmItemCurrentBalanceStatusReportAll" method="post" runat="server">
    <ajaxToolkit:ToolkitScriptManager runat="Server" ID="ToolkitScriptManager1">
        <Scripts>
            <asp:ScriptReference Path="~/scripts/jquery-1.5.1.min.js" />
        </Scripts>
    </ajaxToolkit:ToolkitScriptManager>
    <table id="Table1" cellspacing="0" cellpadding="4" border="0">
        <tr>
            <td class="tdCenter">
                <%--<asp:UpdateProgress ID="UpdateProgress1"  runat="server">
                            <ProgressTemplate >
                               <div class="UpdateProgress1"  id="Div1" >
                                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>--%>
                <%--						<asp:UpdatePanel ID="Ajaxpanel1" runat="server"><ContentTemplate>
                --%>
                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                <%--                            </ContentTemplate>
                        </asp:UpdatePanel>
                --%>
            </td>
        </tr>
        <tr>
            <td class="tdcenter">
                <table width="100%">
                    <tr>
                        <td class="tdLeft">
                            <%--<asp:Image runat="server" ID="imgLogo1" 
                                ImageUrl="~/App_Themes/Main/img/logo.png" Width="100" Height="50" border="0" name="imgLogo1" />--%>
                            <asp:Image runat="server" ID="imgLogo1" CssClass="AHlogoImg" 
                                 name="imgLogo1" />
                        </td>
                        <td align="left">
                            <h3>
                                <asp:Label ID="lblCompany" runat="server" Font-Size="XX-Large" Visible="false"></asp:Label></h3>
                        </td>
                        <td class="tdRight" style="height: 26px">
                            <asp:Image runat="server" ID="imgLogo2" Style="width: 136px; height: 46px" 
                                Height="46" Width="136" border="0" name="imgLogo2" Visible="false" />
                        </td>
                    </tr>
                    <tr>
                        <br />
                        <td colspan="3">
                            <br />
                            <br />
                            <b>
                                <h1>
                                    Stock in Hand Report as on
                                    <asp:Label ID="lblBalanceDate" runat="server" Style="font-size: 21px" /></h1>
                            </b>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <table style="font-size: 11px" cellspacing="5" width="100%">
                                <tr>
                                    <td align="left" style="width: 90px">
                                        Property:
                                    </td>
                                    <td style="width: 180px" align="left">
                                        <b>
                                            <asp:Label ID="lblProperty" runat="server" Text="" /></b>
                                    </td>
                                    <td align="left" style="width: 90px">
                                        Category:
                                    </td>
                                    <td style="width: 180px" align="left">
                                        <b>
                                            <asp:Label ID="lblCategory" runat="server" Text="" /></b>
                                    </td>
                                    <td align="left" style="width: 90px">
                                        Item:
                                    </td>
                                    <td align="left">
                                        <b>
                                            <asp:Label ID="lblItems" runat="server" Text="" /></b>
                                    </td>
                                    
                                </tr>
                                <tr>
                                    
                                    <td align="left" style="width: 90px">
                                        Store:
                                    </td>
                                    <td style="width: 180px" align="left">
                                        <b>
                                            <asp:Label ID="lblWarehouse" runat="server" Text="" /></b>
                                    </td>
                                    
                                    <td align="left" style="width: 90px; display:none">
                                        Status:
                                    </td>
                                    <td style="width: 180px; display:none" align="left">
                                        <b>
                                            <asp:Label ID="lblStatus" runat="server" Text="" /></b>
                                    </td>

                                    <td align="left" style="width: 90px; display:none"">
                                        Nature:
                                    </td>
                                    <td align="left" style="display:none">
                                        <b>
                                            <asp:Label ID="lblNature" runat="server" Text="" /></b>
                                    </td>
                                    <td align="left" style="width: 90px">
                                        Stock:
                                    </td>
                                    <td style="width: 180px" align="left">
                                        <b>
                                            <asp:Label ID="lblStock" runat="server" Text="" /></b>
                                    </td>
                                    <td align="left" style="width: 90px">
                                        Expenditure Type:
                                    </td>
                                    <td style="width: 180px" align="left">
                                        <b>
                                            <asp:Label ID="lblExpType" runat="server" Text="" /></b>
                                    </td>                                    
                                </tr>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <table border="0">
        <tr>
            <td class="tdCenter" colspan="3">
                <div class="gridscroll">
                    <%--<asp:GridView  ID="GridView1" EmptyDataText="No Data Found!" 
                            DataKeyNames="Item_Id" runat="server" AutoGenerateColumns="False" 
                            ShowFooter="True" BackColor="White" BorderColor="#999999" BorderStyle="None" 
                            BorderWidth="1px" CellPadding="3"
                            GridLines="None">
                          <AlternatingRowStyle BackColor="White" />--%>
                    <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Item_Id"
                        runat="server" AutoGenerateColumns="False" ShowFooter="True" Width="800px" SkinID="WithOutPaging">
                        <Columns>
                            <asp:BoundField ReadOnly="True" DataField="Item_Group" HeaderText="Item Group" />
                            <asp:BoundField ReadOnly="True" DataField="Item_Id" HeaderText="Article ID" />
                            <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item/Article Name" />
                            <asp:BoundField ReadOnly="True" DataField="Serial_No" HeaderText="Serial No." />
                            <asp:TemplateField HeaderText="Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right"
                                FooterStyle-HorizontalAlign="Right">
                                <ItemTemplate>
                                    <%# String.Format("{0:0.00}",Container.DataItem("Balance_Quantity"))%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%# String.Format("{0:N2}", ViewState("SumBalQty"))%>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Right"></FooterStyle>
                                <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                            </asp:TemplateField>
                            <asp:BoundField ReadOnly="True" DataField="Measurement_Type" HeaderText="UoM" />
                            <asp:BoundField ReadOnly="True" DataField="Warehouse" HeaderText="Store" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="Stock_Item" HeaderText="Stock Item" />
                            <asp:BoundField DataField="Exp_Type" HeaderText="Expenditure Type" />
                            <asp:BoundField ReadOnly="True" DataField="Item_Nature" HeaderText="Nature" Visible="false" />
                            <asp:BoundField ReadOnly="True" DataField="Status_ID" HeaderText="Status" Visible="false" ItemStyle-HorizontalAlign="Center" >
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField ReadOnly="True" DataFormatString="{0:##0.##}" DataField="Unit_Price" HeaderText="Unit Price" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" ></ItemStyle>
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Total Amount" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# String.Format("{0:0.00}",Container.DataItem("Total_Price"))%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <%# String.Format("{0:N2}", ViewState("SumQty"))%>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Center"></FooterStyle>
                                <ItemStyle HorizontalAlign="Center" Wrap="False"></ItemStyle>
                             </asp:TemplateField>
<%--                            <asp:BoundField ReadOnly="True" DataFormatString="{0:##0.##}" DataField="Total_Price" HeaderText="Total Price" ItemStyle-HorizontalAlign="Center">
                                <ItemStyle HorizontalAlign="Center" ></ItemStyle>
                            </asp:BoundField>--%>
                            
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
                            <%--<asp:BoundField ReadOnly=True DataField="Nature" HeaderText="Nature" ItemStyle-HorizontalAlign="Center"/>--%>
                        </Columns>
                        <%--<FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                          <HeaderStyle BackColor="#B5CDE6" Font-Bold="True" ForeColor="Black" 
                              Height="40px" BorderStyle="Solid" BorderWidth="1px" Font-Size="13px" CssClass="padding" />
                          <RowStyle BackColor="#EEEEEE" ForeColor="Black"  Font-Size="12px" />
                          <FooterStyle Font-Size="12px" BorderStyle="Solid" BorderWidth="1px" />
                          <SelectedRowStyle BackColor="#008A8C" Font-Bold="True" ForeColor="White" />
                          <SortedAscendingCellStyle BackColor="#F1F1F1" />
                          <SortedAscendingHeaderStyle BackColor="#0000A9" />
                          <SortedDescendingCellStyle BackColor="#CAC9C9" />
                          <SortedDescendingHeaderStyle BackColor="#000065" />--%>
                    </asp:GridView>
                </div>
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
            <%--<td>
                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" Style="display: inline-block;" Width="80" Height="23"
                    ImageUrl="~/App_Themes/Main/img/excel2.jpg" AccessKey="E" />
            </td>--%>
            <td>
<%--                <asp:ImageButton ID="btnPDF" runat="server" ImageUrl="~/App_Themes/Main/img/pdf.png"
                    Style="width: 25px; height: auto;" ToolTip="PDF" />
--%>            </td>
            <td align="center" style="width: 723px">
                <asp:Button ID="btnPrint" runat="server" Text="Print"></asp:Button>
                <asp:Button ID="btnClose" runat="server" Text="Close"></asp:Button>
                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" Style="display: inline-block; vertical-align:middle" Width="80" Height="23"
                    ImageUrl="~/App_Themes/Main/img/excel2.jpg" AccessKey="E" />
            </td>
        </tr>
        <tr>
            <td align="center" colspan="3">
                <asp:Label ID="lblFooter" runat="server" Font-Size="X-Small" Visible="false"></asp:Label>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
