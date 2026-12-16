<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReportAll.aspx.vb" Inherits="Inventory_Reports_ItemCurrentBalanceStatusReportAll" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtItemCurrentBalanceReportAll" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Item Current Balance Status Report</p>
            </div>
            <table class="tbl-content">

                <tr>
                    <td class="tdRight">Status </td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Nature </td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlNature" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Warehouse</td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Date</td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtBalanceDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                <asp:Image ID="imgBalanceDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtBalanceDate" Format="dd/MM/yyyy" PopupButtonID="imgBalanceDate"></ajaxToolkit:CalendarExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <%--								<td class="tdCenter">Rec. Trans
					              <asp:UpdatePanel ID="Ajaxpanel6" runat="server">		    
								      <asp:TextBox ID="txtTransactionID" runat="server" CssClass="textBoxRight" Width="102px"></asp:TextBox>
									</asp:UpdatePanel> 
								</td>
                    --%>
                </tr>
                <tr>
                    <td class="tdRight">Item</td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                    ServiceMethod="GetItemList" TargetControlID="txtItem"
                                    CompletionListElementID="AutoCompleteMyElement"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement"></div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                    </td>
                    <td class="tdRight">Category</td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlRootCategoryID" runat="server">
                                    <%--<asp:ListItem Text="< None >" Value="0"></asp:ListItem>--%>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td></td>
                    <td style="position: relative; left: 150px;" colspan="2">
                        <asp:CheckBox ID="chkSummaryOnly" runat="server" Text="Show Summary Only" /><br />
                        <asp:CheckBox ID="chkNonZeroQuantity" runat="server" Text="Show Non-Zero Balance Only" />
                    </td>
                </tr>
            </table>
            
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text=" Search " CssClass="button"></asp:Button>

                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                Width="80" Height="23" AccessKey="E" Style="display:inline;float:right;" />

                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" EmptyDataText="No Data Found!" DataKeyNames="Current_Balance_ID" runat="server" AllowPaging="false" AllowSorting="false" AutoGenerateColumns="False" ShowFooter="true">
                    <Columns>
                        <asp:BoundField ReadOnly="True" DataField="SNo" HeaderText="S No." ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Current_Balance_ID" HeaderText="CB ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_Id" HeaderText="Item ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Serial No." ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%#Container.DataItem("Serial_No")%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# "Total "%>
                            </FooterTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Quantity" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}",Container.DataItem("Balance_Quantity"))%>
                                <%#Container.DataItem("Measurement_Type")%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# "Qty:" & String.Format("{0:N2}", ViewState("sumPageQuantity"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Unit Price" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Unit_Price"))%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Price" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", String.Format("{0:0.##}", Container.DataItem("Balance_Quantity")) * String.Format("{0:0.##}", Container.DataItem("Unit_Price")))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# "Price:" & String.Format("{0:N2}", ViewState("sumTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>

                        <asp:BoundField ReadOnly="True" DataField="Status_ID" HeaderText="Status" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Nature" HeaderText="Nature" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Warehouse" HeaderText="Warehouse" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Source Trans">
                            <ItemTemplate>
                                <a href='<%# iif(Container.DataItem("Transaction_ID").tostring.StartsWith("ISS"),string.concat("../transactions/issue.aspx?TransactionID=",Container.DataItem("Transaction_ID")),string.concat("../transactions/receipt.aspx?TransactionID=",Container.DataItem("Transaction_ID"))) %>' target="_blank">
                                    <%# Container.DataItem("Transaction_ID") %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField ReadOnly=True DataField="Origin_Type" HeaderText="Origin Type"/>
                        <asp:BoundField ReadOnly=True DataField="Origin_ID" HeaderText="Origin ID"/>--%>

                        <%--		    			<asp:TemplateField  HeaderText="Iss Trans">
							<ItemTemplate>
								<a href="issue.aspx?TransactionID=<%#Container.DataItem("Issue_Transaction")%>&FormID="  target="_blank" >
										<%#Container.DataItem("Issue_Transaction")%>
			    				</a>
							</ItemTemplate>
						</asp:TemplateField>		
                        --%>
                        <asp:BoundField ReadOnly="True" DataField="Balance_Date" HeaderText="Last Balance Date" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                    </Columns>
                </asp:GridView>
                <asp:GridView ID="GridViewSummary" SkinID="WithOutPaging" EmptyDataText="No Data Found!" DataKeyNames="Category_ID" runat="server" AllowPaging="false" AllowSorting="false" AutoGenerateColumns="False" ShowFooter="true">
                    <Columns>
                        <asp:BoundField ReadOnly="True" DataField="Category_ID" HeaderText="ID" />
                        <asp:BoundField ReadOnly="True" DataField="Category_Code" HeaderText="Category Code" />
                        <asp:BoundField ReadOnly="True" DataField="Category_Name" HeaderText="Category Name" />
                        <asp:TemplateField HeaderText="Total Price">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Total"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%#  String.Format("{0:N2}", ViewState("sumCatTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
