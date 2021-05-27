<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CashMemorandumInvoiceList.aspx.cs" Inherits="CashMemorandumInvoiceList" %>

<%--Theme="InvoicingMain"--%>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <%--<p>
            Sales Tax Invoice List
        </p>--%>
        <p>
            Cash Memorandum Invoice List
        </p>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <div class="tbl-content" id="dvSearchList" runat="server">
        <table class="tbl-content-cms" style="position: relative; top: -9px;">
            <%--style="width: 100%; position: relative; top: 22px;"--%>
            <tr>
                <td colspan="4" class="tdCenter"></td>
            </tr>
            <tr>
                <td class="tdRight" style="width: 81px">Status
                </td>
                <td class="tdLeft" style="width: 343px">
                    <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="All"></asp:ListItem>
                                <asp:ListItem Text="Pending Your Action" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Pending Next Level Action"></asp:ListItem>
                                <asp:ListItem Text="Paid"></asp:ListItem>
                                <asp:ListItem Text="Cancelled"></asp:ListItem>
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td class="tdRight">Cash Memo Invoice ID
                </td>
                <td class="tdLeft">
                    <asp:UpdatePanel ID="UpdatePanel125" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtCashMemoInvTransactionID" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="acCashMemoInvTransactionID" runat="server"
                                ServiceMethod="GetTransactionIDS" TargetControlID="txtCashMemoInvTransactionID"
                                CompletionListElementID="dvtrans"
                                CompletionInterval="0" EnableCaching="True"
                                MinimumPrefixLength="1" FirstRowSelected="true"
                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass"
                                CompletionListCssClass="CompletionListCssClass"
                                OnClientItemSelected="SelectedTransaction"
                                CompletionSetCount="30"
                                UseContextKey="True">
                            </asp:AutoCompleteExtender>
                            <div id="dvtrans"></div>
                            <asp:HiddenField ID="hdnCashMemoInvTransactionID" runat="server" Value="" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                                <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch" runat="server" CollapseControlID="pnCpeAdvanceSearchHeader"
                                    ExpandControlID="pnCpeAdvanceSearchHeader" TargetControlID="pnCpeAdvanceSearch"
                                    ImageControlID="imgSource" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                    Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                                </ajaxToolkit:CollapsiblePanelExtender>
                                <asp:Panel ID="pnCpeAdvanceSearchHeader" runat="server" CssClass="collapsible-header">
                                    <p class="p" style="cursor: pointer;">
                                        <asp:Image ID="imgSource" runat="server" ImageAlign="AbsMiddle" />
                                        Advance Search
                            <%-- <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative;
                                        top: 10px; width: 99.7%;" />
                                </p>--%>
                                </asp:Panel>
                    <asp:Panel ID="pnCpeAdvanceSearch" runat="server">
                        <table id="tblAdvanceSearch" align="center" style="width: 100%" class="tbl-content-cms">
                            <tr>
                                <td class="tdRight">PO ID
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSourceRefID" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acSourceRefID" runat="server"
                                                ServiceMethod="GetTransactionIDS" TargetControlID="txtSourceRefID"
                                                CompletionListElementID="dvPO"
                                                CompletionInterval="0" EnableCaching="True"
                                                MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass"
                                                CompletionListCssClass="CompletionListCssClass"
                                                OnClientItemSelected="SelectedTransaction"
                                                CompletionSetCount="30"
                                                UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="dvPO"></div>
                                            <asp:HiddenField ID="hdnSourceRefID" runat="server" Value="" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="tdRight">Item
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acItem" runat="server"
                                                ServiceMethod="GetTransactionIDS" TargetControlID="txtItem"
                                                CompletionListElementID="dvItem"
                                                CompletionInterval="0" EnableCaching="True"
                                                MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass"
                                                CompletionListCssClass="CompletionListCssClass"
                                                OnClientItemSelected="SelectedTransaction"
                                                CompletionSetCount="30"
                                                UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="dvItem"></div>
                                            <asp:HiddenField ID="hdnItem" runat="server" Value="" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="tdRight">From Date
                                </td>
                                <td class="tdLeft">
                                    <table>
                                        <tr>

                                            <td>
                                                <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                <asp:ImageButton ID="Image2" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                            </td>
                                            <td>
                                                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" CssClass="MyCalendar" runat="server"
                                                    TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image2">
                                                </ajaxToolkit:CalendarExtender>
                                            </td>

                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Supplier
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel121" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acSupplier" runat="server"
                                                ServiceMethod="GetTransactionIDS" TargetControlID="txtSupplier"
                                                CompletionListElementID="dvSupplier"
                                                CompletionInterval="0" EnableCaching="True"
                                                MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass"
                                                CompletionListCssClass="CompletionListCssClass"
                                                OnClientItemSelected="SelectedTransaction"
                                                CompletionSetCount="30"
                                                UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="dvSupplier"></div>
                                            <asp:HiddenField ID="hdnSupplier" runat="server" Value="" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="tdRight">Records / Page
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtPageSize" runat="server" SkinID="small-textboxNumeric" Text="20"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender runat="server" ID="fteps" TargetControlID="txtPageSize"
                                                ValidChars="1234567890">
                                            </asp:FilteredTextBoxExtender>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td class="tdRight">To Date
                                </td>
                                <td class="tdLeft">
                                    <table>
                                        <tr>

                                            <td>
                                                <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                                <asp:ImageButton ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20"
                                                    Height="20" />
                                            </td>
                                            <td>
                                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                                    TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                                                </ajaxToolkit:CalendarExtender>
                                            </td>

                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <br />
    </div>
    <table cellpadding="0" cellspacing="0" width="100%">
        <%--style="float: left; margin-right: 15px; margin-top: 14px;" --%>
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" CssClass="button" Text="Search"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnCreate" OnClick="btnCreate_Click" runat="server" CssClass="button" Visible="false" Text="Create"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <div class="gridscroll" style="width: 100%">
        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal" SkinID="WithOutPaging">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr. No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Memo Invoice ID">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtnInvoiceTransactionID" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Cash_Memo_Invoice_ID")%>' CommandArgument='<%# "CashMemoInvoiceID=" + DataBinder.Eval(Container.DataItem, "Cash_Memo_ID").ToString() + "&" + "SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_User").ToString()%>' OnCommand="lbtnInvoiceTransactionID_Command">
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="Supplier" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Prepared_Date"
                            HeaderText="Prepared Date"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Send_Date"
                            HeaderText="Sent Date"></asp:BoundField>
                        <asp:BoundField DataField="Status_Name" HeaderText="Status"></asp:BoundField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../reports/CashMemorandumInvoiceReport.aspx?CashMemoInvoiceID="+ DataBinder.Eval(Container.DataItem,"Cash_Memo_ID") %>'
                                    runat="server" Target="_parent">Print</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
        <asp:UpdatePanel ID="UpdatePanel177" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnFirst" runat="server" Text="<<" CssClass="button" CommandName="First"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="<" CssClass="button" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text=">" CssClass="button" CommandName="Next"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text=">>" CssClass="button" CommandName="Last"
                    OnCommand="ChangePage" Visible="False" />
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        <asp:UpdatePanel ID="UpdatePanel178" runat="server">
            <ContentTemplate>
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <script type="text/javascript">
        function GetItem(link, Id) {
            var row = link.parentNode.parentNode;
            row.style.cssText = 'background-color:#C0C0C0 !important';
        }
    </script>
</asp:Content>
