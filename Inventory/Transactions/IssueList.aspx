<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="IssueList.aspx.vb" Inherits="Inventory_Transactions_IssueList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtIssueList" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Issue List
                </p>
            </div>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 132px">Status
                    </td>
                    <td class="tdLeft" style="width: 240px">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Issue ID
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionID" runat="server"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <ajaxToolkit:CollapsiblePanelExtender ID="cpeAdvanceSearch" runat="server" CollapseControlID="pnlCollapsible_AdvanceSearch"
                            ExpandControlID="pnlCollapsible_AdvanceSearch" TargetControlID="pnlAdvanceSearch"
                            ImageControlID="imgAdvanceSearch" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                        </ajaxToolkit:CollapsiblePanelExtender>
                        <asp:Panel ID="pnlCollapsible_AdvanceSearch" runat="server" CssClass="collapsible-header">
                            <p class="p" style="cursor: pointer;">
                                <asp:Image ID="imgAdvanceSearch" runat="server" ImageAlign="AbsMiddle" />
                                Advance Search
                            </p>
                        </asp:Panel>
                        <asp:Panel ID="pnlAdvanceSearch" runat="server">
                            <table class="tbl-content-cms" style="padding-bottom: -10px !important">
                                <tr>
                                    <td class="tdRight" style="width: 115px">Trans Name
                                    </td>
                                    <td class="tdLeft" style="width: 350px">
                                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlFormID" SkinID="WithOutJquery" runat="server">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="tdRight">From Date
                                    </td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                                <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate"
                                                    Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                                                </asp:CalendarExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">Store
                                    </td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlWarehouseID" runat="server" SkinID="WithOutJquery">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="tdRight">To Date
                                    </td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtToDate" runat="server" MaxLength="10"
                                                    SkinID="small-textbox"></asp:TextBox>
                                                <asp:Image ID="imgToDate" runat="server"
                                                    ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                                <asp:CalendarExtender ID="ceToDate" runat="server" CssClass="MyCalendar"
                                                    Format="dd/MM/yyyy" PopupButtonID="imgToDate" TargetControlID="txtToDate">
                                                </asp:CalendarExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="tdRight">IR ID
                                    </td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div id="AutoCompleteMyElement">
                                        </div>
                                    </td>

                                    <tr>
                                        <td class="tdRight">Prepared By
                                        </td>
                                        <td class="tdLeft">
                                            <asp:TextBox ID="txtPreparedBy" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetPreparedBy"
                                                TargetControlID="txtPreparedBy" CompletionListElementID="acePreparedByDiv" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True" OnClientItemSelected="SelectedEmployeeID">
                                            </asp:AutoCompleteExtender>
                                            <asp:HiddenField ClientIDMode="Static" ID="hdnPreparedBy" runat="server"></asp:HiddenField>
                                            <div id="acePreparedByDiv">
                                            </div>
                                        </td>
                                        <td class="tdRight">Item/Article Name
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <%--<asp:TextBox ID="txtProjectioncode" runat="server" Text="" CssClass="textBoxLeft"
                            Width="100px"></asp:TextBox>--%>
                                                    <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                                            <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                                                CompletionInterval="0" CompletionListCssClass="CompletionListCssClass"
                                                                CompletionListElementID="AutoCompleteMyElement2"
                                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionSetCount="30"
                                                                EnableCaching="True" FirstRowSelected="true" MinimumPrefixLength="1"
                                                                ServiceMethod="GetItemList" TargetControlID="txtItem" UseContextKey="True">
                                                            </asp:AutoCompleteExtender>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <div id="AutoCompleteMyElement2">
                                                    </div>
                                                    <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight" style="width: 110px;">Issue To
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 257px">
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="True"
                                                                    SkinID="WithOutJquery">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="width: 150px">
                                                                <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="false"
                                                                    SkinID="WithOutJquery">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                <ContentTemplate>
                                                    <%--  <asp:DropDownList ID="ddlPurposeID" runat="server" CssClass="select" Width="100px">
                                </asp:DropDownList>--%>
                                                    <%--  <asp:TextBox ID="txtJobCode" runat="server" Text="" CssClass="textBoxLeft" Width="100px"></asp:TextBox>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <%-- <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                            </ContentTemplate>
                        </asp:UpdatePanel>--%>
                                        </td>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft"></td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <%-- <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>
                            </ContentTemplate>
                        </asp:UpdatePanel>--%>
                                        </td>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel123" runat="server">
                                                <ContentTemplate>
                                                    <%-- <asp:TextBox ID="txtDocumentID" runat="server" CssClass="textBoxLeft" Width="100px"></asp:TextBox>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" CssClass="button" Text="Search"
                            Width="70px"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnCreate" runat="server" CssClass="button" Text="New" Width="70px" />
                        &nbsp;
                          <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                              Width="80" Height="23" AccessKey="E" Style="display: inline;" />
                    </td>
                </tr>

            </table>
        </ContentTemplate>
    </asp:UpdatePanel>


    <div class="clear">
    </div>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID"
                    AutoGenerateColumns="false" runat="server" Width="100%" AllowSorting="True" ShowFooter="false"
                    SkinID="WithOutPaging">
                    <Columns>

                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((CInt(ViewState("currentPageNumber")) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Issue ID">
                            <ItemTemplate>
                                <a href="Issue.aspx?OperationMode=Edit&TransactionID=<%#Container.DataItem("Transaction ID")%>&SentTo=<%#Container.DataItem("Sent To")%>" id="a"
                                    onclick="showred()" target="_parent">
                                    <%# DataBinder.Eval(Container.DataItem, "Transaction ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Date" HeaderText="Date" />
                        <asp:BoundField DataField="Document" HeaderText="Trans Type" />
                        <asp:BoundField DataField="External_Ref_No1" HeaderText="IR ID / Receipt ID"></asp:BoundField>
                        <asp:BoundField DataField="PR_ID" HeaderText="PR ID" Visible="false"></asp:BoundField>
                        <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type" />
                        <asp:BoundField DataField="Issue_To" HeaderText="Issue To" />
                        <asp:BoundField DataField="Warehouse_Name" HeaderText="Store" />
                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent To" HeaderText="Sent To" />
                        <asp:BoundField DataField="Checked By" HeaderText="Checked By" />
                        <asp:BoundField DataField="Checked Date" HeaderText="Checked Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <%--<asp:BoundField DataField="Department" HeaderText="Department" />--%>
                        <%--<asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <a href="issue.aspx?TransactionID=<%#Container.DataItem("Transaction ID")%>" target="_parent">View </a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>
            </div>

            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last"
                    OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"> Page </asp:Label><asp:Label ID="lblCurrentPage" runat="server"
                        Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label><asp:Label
                            ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent">of</asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ibtnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <script language="javascript" type="text/javascript">

        function IAmSelected(source, eventArgs) {

            //alert(" Key : " + eventArgs.get_text() + "  Value :  " + eventArgs.get_value());
            document.getElementById('ctl00_BodyContentPlaceHolder_hdnServiceID').value = eventArgs.get_value();

            //alert(document.getElementById('ctl00_BodyContentPlaceHolder_TabIssue_tabIssueDetail_dgIssueDetail_ctl02_hdnItemCode').value);
        }

        function SelectedEmployeeID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtPreparedBy.ClientID%>").val(name[1].trim())
            $("#<%=hdnPreparedBy.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>
