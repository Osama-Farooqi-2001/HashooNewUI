<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ItemBalanceHistoryReport.aspx.vb" Inherits="WebInventory_ItemBalanceHistoryReport" MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtItemBalanceHistoryReport" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Item Balance History Report</p>
            </div>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <table class="tbl-content">
                <tr>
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
                    <td class="tdRight">Status</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Nature</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlNature" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Warehouse</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>

                                <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtFromDate"
                                    ErrorMessage="From Date is required.">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">To Date</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>

                                <asp:RequiredFieldValidator ID="rfvToDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtToDate"
                                    ErrorMessage="To Date is required.">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCentre" colspan="8">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsIssue" runat="server" CssClass="error" ShowSummary="false" Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>

            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search"></asp:Button>

                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                Width="80" Height="23" AccessKey="E" Style="display:inline;float:right;" />

                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" ShowFooter="true" SkinID="WithOutPaging" DataKeyNames="Current_Balance_ID" runat="server" OnSorting="GridView1_Sorting" Width="100%" AllowPaging="false" AllowSorting="True" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField ReadOnly="True" DataField="SNo" HeaderText="S No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Current_Balance_ID" HeaderText="CB ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Balance_Date" HeaderText="Date" DataFormatString="{0:dd/MM/yy}" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_ID" HeaderText="Item ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_Name" HeaderText="Item Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Serial No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%#Container.DataItem("Serial_No")%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%#"Total of Page " & ViewState("currentPageNumber")%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Rec Qty" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Receive_Quantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumRecPageQuantity"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Rec Unit Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Rec_Unit_Price"))%>
                            </ItemTemplate>
                            <%--                            <FooterTemplate>
	                            <%# String.Format("{0:0.##}", ViewState("sumRecPageUnitPrice"))%>
                            </FooterTemplate>
                            --%>                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Rec Tot Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", IIf(IsDBNull(Container.DataItem("Rec_Unit_Price")), 0, Container.DataItem("Rec_Unit_Price")) * IIf(IsDBNull(Container.DataItem("Receive_Quantity")), 0, Container.DataItem("Receive_Quantity")))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumRecPageTotPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Qty" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Issue_Quantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumIssPageQuantity"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Unit Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Iss_Unit_Price"))%>
                            </ItemTemplate>
                            <%--                            <FooterTemplate>
	                            <%# String.Format("{0:0.##}", ViewState("sumIssPageUnitPrice"))%>
                            </FooterTemplate>
                            --%>                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Tot Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", IIf(IsDBNull(Container.DataItem("Iss_Unit_Price")), 0, Container.DataItem("Iss_Unit_Price")) * IIf(IsDBNull(Container.DataItem("Issue_Quantity")), 0, Container.DataItem("Issue_Quantity")))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumIssPageTotPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CB Qty" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Balance_Quantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumCBPageQuantity"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CB Unit Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("CB_Unit_Price"))%>
                            </ItemTemplate>
                            <%--                            <FooterTemplate>
	                            <%# String.Format("{0:0.##}", ViewState("sumCBPageUnitPrice"))%>
                            </FooterTemplate>
                            --%>                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CB Tot Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", IIf(IsDBNull(Container.DataItem("CB_Unit_Price")), 0, Container.DataItem("CB_Unit_Price")) * IIf(IsDBNull(Container.DataItem("Balance_Quantity")), 0, Container.DataItem("Balance_Quantity")))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:0.##}", ViewState("sumCBPageTotPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ReadOnly="True" DataField="Warehouse" HeaderText="Warehouse" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:TemplateField HeaderText="Rec Trans" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a href="../Transactions/receipt.aspx?TransactionID=<%#Container.DataItem("Receive_Transaction")%>&FormID=0" target="_blank">
                                    <%# Container.DataItem("Receive_Transaction") %>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Iss Trans" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a href="../Transactions/issue.aspx?TransactionID=<%#Container.DataItem("Issue_Transaction")%>&FormID=0" target="_blank">
                                    <%#Container.DataItem("Issue_Transaction")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ReadOnly="True" DataField="Nature" HeaderText="Nature" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Status_ID" HeaderText="Status" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                    </Columns>
                </asp:GridView>
            </div>
            <div style="position: relative; top: 5px; margin:0 auto;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label><asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                &nbsp;<asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label><asp:Label ID="lbltotalPages" runat="server" CssClass="label" Font-Size="X-Small" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
            <table style="position: relative; left: 15px;">
                <tr>
                    <td>Total Receive Quantity:</td>
                    <td>
                        <asp:Label ID="lblRecTotalQuantity" CssClass="label" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>Total Issue Quantity:</td>
                    <td>
                        <asp:Label ID="lblIssTotalQuantity" CssClass="label" runat="server"></asp:Label></td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
