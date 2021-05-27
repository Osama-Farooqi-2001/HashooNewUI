<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemCurrentBalanceStatusReport.aspx.vb" Inherits="WebInventory_ItemCurrentBalanceStatusReport" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>

    <div class="content-header">
        <p>Item Current Balance Status Report</p>
    </div>

    <table class="tbl-content">
        <tr>
            <td class="tdCenter">Item
		                <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" runat="server" CssClass="textBoxLeft" Width="150px"></asp:TextBox>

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
                            </ContentTemplate>
                        </asp:UpdatePanel>
                <div id="AutoCompleteMyElement"></div>
                <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />

            </td>
            <td class="tdCenter">Status
					              <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                      <ContentTemplate>
                                          <asp:DropDownList ID="ddlStatus" runat="server" CssClass="select"></asp:DropDownList>
                                      </ContentTemplate>
                                  </asp:UpdatePanel>
            </td>
            <td class="tdCenter">Nature
					              <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                      <ContentTemplate>
                                          <asp:DropDownList ID="ddlNature" runat="server" CssClass="select"></asp:DropDownList>
                                      </ContentTemplate>
                                  </asp:UpdatePanel>
            </td>
            <td class="tdCenter">Warehouse
					              <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                      <ContentTemplate>
                                          <asp:DropDownList ID="ddlWarehouse" runat="server" CssClass="select"></asp:DropDownList>
                                      </ContentTemplate>
                                  </asp:UpdatePanel>
            </td>
            <td class="tdCenter">Date
					              <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                      <ContentTemplate>
                                          <asp:TextBox ID="txtBalanceDate" runat="server" CssClass="textBoxLeft" Width="80px" MaxLength="10"></asp:TextBox>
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
        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
            ImageUrl="../../Images/excel-logo.jpg" Height="21px" Width="21px" Style="position: relative; left: 15px;" AccessKey="E" />
    </table>
    <table style="float: right; margin-right: 15px;">
        <tr>
            <td>
                <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search" CssClass="button"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="gridscroll">
        <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Current_Balance_ID" runat="server" OnSorting="GridView1_Sorting" AllowPaging="false" AllowSorting="True" AutoGenerateColumns="False" ShowFooter="false">
            <Columns>
                <asp:BoundField ReadOnly="True" DataField="SNo" HeaderText="S No." />
                <asp:BoundField ReadOnly="True" DataField="Current_Balance_ID" HeaderText="Current Balance ID" />
                <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item" />
                <asp:TemplateField HeaderText="Serial No.">
                    <ItemTemplate>
                        <%#Container.DataItem("Serial_No")%>
                    </ItemTemplate>
                    <FooterTemplate>
                        <%#"Total of Page " & ViewState("currentPageNumber")%>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity">
                    <ItemTemplate>
                        <%# String.Format("{0:0.##}", Container.DataItem("Balance_Quantity"))%>
                        <%#Container.DataItem("Measurement_Type")%>
                    </ItemTemplate>
                    <FooterTemplate>
                        <%# String.Format("{0:0.##}", ViewState("sumPageQuantity"))%>
                    </FooterTemplate>
                </asp:TemplateField>

                <asp:BoundField ReadOnly="True" DataField="Status_ID" HeaderText="Status" />
                <asp:BoundField ReadOnly="True" DataField="Nature" HeaderText="Nature" />
                <asp:BoundField ReadOnly="True" DataField="Warehouse" HeaderText="Warehouse" />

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
                <asp:BoundField ReadOnly="True" DataField="Balance_Date" HeaderText="Last Balance Date" />
            </Columns>
        </asp:GridView>
    </div>
    Total Quantity:
   <asp:Label ID="lblTotalQuantity" CssClass="label" runat="server"></asp:Label>
    <div style="position: relative; top: 5px;" align="center">
        <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
        <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
        <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
        <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
        <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
        <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
        &nbsp;<asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
    </div>
</asp:Content>
