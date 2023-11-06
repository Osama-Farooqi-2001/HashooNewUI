<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="GatePassList.aspx.cs" Inherits="Inventory_Transactions_GatePassList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Gate Pass List</p>
            </div>
            <table class="tbl-content" style="position: relative; top: -9px;">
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
                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Gate Pass ID
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionID" runat="server"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server"
                                    ServiceMethod="GetTransactionIDS" TargetControlID="txtTransactionID"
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
                                <asp:HiddenField ID="hdnTransactionID" runat="server" Value="" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <tr>
                        <td colspan="4">
                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories"
                                ExpandControlID="pnlCollapsible_signatories" TargetControlID="pnlSignatories"
                                ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                            </ajaxToolkit:CollapsiblePanelExtender>
                            <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="collapsible-header">
                                <p class="p" style="cursor: pointer;">
                                    <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                                    Advance Search
                                </p>
                            </asp:Panel>
                            <asp:Panel ID="pnlSignatories" runat="server">
                                <table>
                                    <tr>
                                        <div style="display: none">
                                        <td class="tdRight">Issue Type</td>
                                        <td class="tdLeft" style="width: 304px">
                                            <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlOriginType" runat="server" SkinID="WithOutJquery" AutoPostBack="True">
                                                                    <asp:ListItem Text="All" Value="0" Selected="True"></asp:ListItem>
                                                                    <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                                                    <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                                                    <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <%--<asp:DropDownList ID="ddlOriginID" runat="server"></asp:DropDownList>--%>
                                                                <asp:TextBox ID="txtOriginID" Visible="false" runat="server"></asp:TextBox>
                                                                <asp:AutoCompleteExtender ID="acRequiredID" runat="server"
                                                                    ServiceMethod="GetEmplyeeORDepartmentList" TargetControlID="txtOriginID"
                                                                    CompletionListElementID="dvRequiredID"
                                                                    CompletionInterval="0" EnableCaching="True"
                                                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                                                    CompletionListCssClass="CompletionListCssClass"
                                                                    OnClientItemSelected="SelectedRequiredID"
                                                                    CompletionSetCount="30"
                                                                    UseContextKey="True">
                                                                </asp:AutoCompleteExtender>
                                                                <div id="dvRequiredID"></div>
                                                                <asp:HiddenField ID="hdnRequiredID" runat="server" Value="" />
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">From Date</td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>

                                                    <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></asp:CalendarExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">To Date</td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                                    <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                    <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></asp:CalendarExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">Item/Article</td>
                                        <td class="tdLeft">


                                            <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                                                    <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                                        ServiceMethod="GetItemList" TargetControlID="txtItem"
                                                        CompletionListElementID="AutoCompleteMyElement2"
                                                        CompletionInterval="0" EnableCaching="True"
                                                        MinimumPrefixLength="1" FirstRowSelected="true"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListCssClass="CompletionListCssClass"
                                                        OnClientItemSelected="SelectedItem"
                                                        CompletionSetCount="30"
                                                        UseContextKey="true">
                                                    </asp:AutoCompleteExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <div id="AutoCompleteMyElement2"></div>
                                            <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                            <asp:HiddenField ID="hdnItemName" runat="server" Value="" />
                                        </td>

                                        <td class="tdRight">Prepared By </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel505" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPreparedByID" runat="server"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="acPreparedBy" runat="server"
                                                        ServiceMethod="GetPreparedBys" TargetControlID="txtPreparedByID"
                                                        CompletionListElementID="AutoCompleteMyElement3"
                                                        CompletionInterval="0" EnableCaching="True"
                                                        MinimumPrefixLength="1" FirstRowSelected="true"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass"
                                                        CompletionListCssClass="CompletionListCssClass"
                                                        CompletionSetCount="30"
                                                        OnClientItemSelected="SelectedPreparedBy"
                                                        UseContextKey="true">
                                                    </asp:AutoCompleteExtender>
                                                    <%--                                  <asp:TextBox ID="txtLinkID" runat="server" SkinID="small-textbox" Visible="false"></asp:TextBox>
                                                    --%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <div id="AutoCompleteMyElement3"></div>
                                            <asp:HiddenField ID="hdnPreparedByID" runat="server" Value="" />
                                        </td>

                                        <td class="tdRight">Return Type</td>
                                        <td class="tdLeft">
                                            <asp:DropDownList ID="ddlReturnType" runat="server" SkinID="WithOutJquery">
                                                <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>


                                        <td class="tdRight">Check Out/In </td>
                                        <td class="tdLeft">
                                            <asp:DropDownList ID="ddlCheckInCheckOut" runat="server" SkinID="WithOutJquery">
                                                <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                                <asp:ListItem Text="Ready for Check-Out" Value="39"></asp:ListItem>
                                                <asp:ListItem Text="Check-In" Value="35"></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight" style="display: none">Purpose</td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel10" Visible="false" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlPurposeID" Visible="false" runat="server"></asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            </div>
                    </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search" OnClick="btnView_Click"></asp:Button>
                    </td>
                </tr>
            </table>

        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:ImageButton runat="server" ID="ibtnExport" Visible="false" ToolTip="Export to Excel"
        ImageUrl="../../Images/excel-logo.jpg" Height="26px" Width="26px" Style="position: relative; left: 15px; margin-top: 5px" AccessKey="E" />

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <div class="clear"></div>
            <br />
            <div class="gridscroll">

                <asp:GridView ID="gvGatePass" EmptyDataText="No Data Found!" DataKeyNames="Gatepass_ID" AutoGenerateColumns="false" runat="server" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Gate Pass ID">
                            <ItemTemplate>
                                <a href='<%# "GatePass.aspx?SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To") + "&GPID=" + DataBinder.Eval(Container.DataItem, "Gatepass_ID")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Gatepass_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type" />
                        <asp:BoundField DataField="IssueTO" HeaderText="Issue To" />
                        <asp:BoundField DataField="Is_Returnable" HeaderText="Return Type" />
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Created_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Sent_By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent_To_Name" HeaderText="Sent To" />
                        <asp:BoundField DataField="Send_Date" HeaderText="Sent Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action" />
                        <asp:BoundField DataField="Is_Closed" HeaderText="Closed" />
                        <asp:BoundField DataField="Is_Active" HeaderText="Status" />

                        <asp:TemplateField HeaderText="Print">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../Reports/rptGatePass.aspx?Gatepass_ID="+ DataBinder.Eval(Container.DataItem,"Gatepass_ID") %>'
                                    runat="server" Target="_parent">View</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .newStyle1 {
            clip: rect(auto, auto, auto, 144px);
        }
    </style>
    <script type="text/javascript">
        function GetItem(link, Id) {
            var row = link.parentNode.parentNode;
            row.style.cssText = 'background-color:#C0C0C0 !important';
        }
        function SelectedTransaction(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnTransaction = document.getElementById('<%=hdnTransactionID.ClientID%>');
            hdnTransaction.value = evalue
            var name = source._element.value
            source._element.value = name
        }
        function SelectedRequiredID(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnRequiredID = document.getElementById('<%=hdnRequiredID.ClientID%>');
            hdnRequiredID.value = evalue
            var name = source._element.value
            source._element.value = name
        }
        function SelectedItem(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnitemCode = document.getElementById('<%=hdnitemCode.ClientID%>');
            var hdnitemName = document.getElementById('<%=hdnItemName.ClientID%>');
            hdnitemCode.value = evalue
            var name = source._element.value
            source._element.value = name
            hdnitemName.value = name
        }
        function SelectedPreparedBy(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnPreparedByID = document.getElementById('<%=hdnPreparedByID.ClientID%>');
            hdnPreparedByID.value = evalue
            var name = source._element.value
            source._element.value = name
        }
    </script>
</asp:Content>


