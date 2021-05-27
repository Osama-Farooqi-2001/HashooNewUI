<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemTransactionHistoryReportAll.aspx.vb" Inherits="WebInventory_ItemHistoryReportAll" MasterPageFile="~/Inventory/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtItemTransactionHistory" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Item Transaction History Report</p>
            </div>
            <asp:Label ID="lblerror" runat="server" CssClass="Error"></asp:Label>
            <table class="tbl-content">
                <tr>
                    <td class="tdRight">Transaction</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlTransaction" runat="server" AutoPostBack="True"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Category</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlRootCategoryID" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Trans Type</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlFormID" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                    <td class="tdRight">Item</td>
                    <td class="tdLeft">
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
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Particular & Sites</td>
                    <td class="tdLeft" colspan="3">
                        <table style="width: 460px">
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlOriginType" runat="server" CssClass="select" AutoPostBack="True"></asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlOriginID" runat="server" CssClass="select" Width="200px" AutoPostBack="True"></asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="ddlSite" runat="server" CssClass="select" Width="100px"></asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="ddlLink" runat="server" CssClass="select" Width="100px"></asp:DropDownList></td>
                            </tr>
                        </table>
                    </td>

                    <%--											<td class="tdRight">
											<asp:UpdatePanel ID="Ajaxpanel17" runat="server"><ContentTemplate>
											</ContentTemplate></asp:UpdatePanel> 
											</td>
											<td class="tdLeft">
											<asp:UpdatePanel ID="Ajaxpanel22" runat="server"><ContentTemplate>
											</ContentTemplate></asp:UpdatePanel> 
											</td>
                    --%>
                </tr>
                <tr>
                    <td class="tdRight">Warehouse</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Purpose</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel24" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPurpose" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Serial No.</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSerialNo" runat="server" SkinID="small-textbox" MaxLength="30"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                </tr>
                <tr>
                    <td class="tdRight">PHF ID </td>
                    <%--								<asp:label id="lblPHFRef" runat="server" CssClass="label" Width="48px" BackColor="Transparent">PHF ID</asp:label></td>
                    --%>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPHFRef" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">MRR ID</td>
                    <td class="tdLeft" colspan="1">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMRRRef" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

            </table>

            <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                ImageUrl="../../Images/excel-logo.jpg" Style="position: relative; left: 15px;" Height="21px" Width="21px" AccessKey="E" />
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnView" AccessKey="S" runat="server" Text="Search"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" runat="server" OnSorting="GridView1_Sorting" SkinID="WithOutPaging" AllowPaging="false" AllowSorting="True" AutoGenerateColumns="False" ShowFooter="True">
                    <Columns>
                        <asp:TemplateField HeaderText="Rec Trans ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <a href="../transactions/receipt.aspx?TransactionID=<%#Container.DataItem(0)%>&FormID=<%#Container.DataItem(3)%>" target="_blank">
                                    <!-- <%#Container.DataItem(0)%> 0 is Column Index of Receipt Trans, due to problem in Design Mode, if use Column Name-->
                                    <%# Container.DataItem(0) %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Trans ID" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <a href="../transactions/issue.aspx?TransactionID=<%#Container.DataItem(1)%>&FormID=<%#Container.DataItem(3)%>" target="_blank">
                                    <!-- <%#Container.DataItem(1)%> 1 is Column Index of Issue Trans, due to problem in Design Mode, if use Column Name-->
                                    <%# Container.DataItem(1) %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField ReadOnly="True" DataField="Date" HeaderText="Date" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Document" HeaderText="Trans Name" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="ID" HeaderText="Particular" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="From_Site_Name" HeaderText="Site" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Serial_No" HeaderText="Serial No." ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Rec_Quantity" HeaderText="Rec Qty" HtmlEncode="False" DataFormatString="{0:0.##}" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Iss_Quantity" HeaderText="Iss Qty" HtmlEncode="False" DataFormatString="{0:0.##}" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Unit_Price" HeaderText="Unit Price" HtmlEncode="False" DataFormatString="{0:N2}" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Total" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Total_Price"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState("sumTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div style="position: relative; top: 5px;">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent"></asp:Label>
                &nbsp;<asp:Label ID="lblPageText2" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
