<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="ReceiptList.aspx.vb" Inherits="Inventory_Transactions_ReceiptList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtReciptListk" runat="server">

        <ContentTemplate>
            <div class="content-header">
                <p>
                    Receipt List
                </p>
            </div>
            <div class="tbl-content2" style="padding-bottom: -10px !important">
                <table class="tbl-content-cms" style="position: relative; top: -9px;">
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 70px;">Status
                        </td>
                        <td class="tdLeft" style="width: 289px">
                            <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStatus" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdLeft" style="width:60px">Receipt ID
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
                                        <td class="tdRight">Receipt Type
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlFormID" Enabled="false" runat="server" SkinID="WithOutJquery">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                        <td class="tdRight" style="width: 140px;">Store
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlWarehouseID" runat="server" SkinID="WithOutJquery">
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
                                        <td class="tdRight">Item
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" ServiceMethod="GetItemList"
                                                        TargetControlID="txtItem" CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                        CompletionSetCount="30" UseContextKey="True">
                                                    </asp:AutoCompleteExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <div id="AutoCompleteMyElement">
                                            </div>
                                            <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                        </td>

                                        <td class="tdRight">PO ID
                                        </td>
                                        <td class="tdLeft">
                                            <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                                        </td>

                                        <td class="tdRight">To Date
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                                    <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                                    <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate"
                                                        Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                                                    </asp:CalendarExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">Prepared By
                                        </td>
                                        <td class="tdLeft">
                                            <asp:DropDownList ID="ddlPreperedBy" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>

                                        <td class="tdRight">Origin
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                                <ContentTemplate>

                                                    <asp:DropDownList ID="ddlOriginType" Enabled="false" runat="server" AutoPostBack="True" SkinID="WithOutJquery">
                                                    </asp:DropDownList>

                                                    <asp:HiddenField ID="hdnOriginID" runat="server" />
                                                    <asp:TextBox ID="txtOriginID" runat="server" AutoPostBack="true" MaxLength="50" TabIndex="10"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvOriginID" runat="server" ControlToValidate="txtOriginID"
                                                        ErrorMessage="Origin is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                                    </asp:RequiredFieldValidator>
                                                    <asp:AutoCompleteExtender ID="aceOriginID" runat="server" ServiceMethod="GetOriginList"
                                                        TargetControlID="txtOriginID" CompletionListElementID="Div" CompletionInterval="0"
                                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                        CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedValue">
                                                    </asp:AutoCompleteExtender>
                                                    <div id="Div">
                                                    </div>

<%--                                                    <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="false" SkinID="WithOutJquery">
                                                    </asp:DropDownList>--%>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft"></td>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtDocumentID" runat="server" SkinID="small-textbox" Visible="false"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlPurchasedBy" runat="server" AppendDataBoundItems="true"
                                                        Visible="false" SkinID="WithOutJquery">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight"></td>
                                        <td class="tdLeft" colspan="3">
                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlPurchaseType" runat="server" AppendDataBoundItems="true"
                                                        Visible="false" SkinID="WithOutJquery">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </div>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 685px">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" CssClass="button" Text="Search"></asp:Button>
                        &nbsp;
                            <asp:Button ID="btnCreate" CssClass="button" runat="server" Text="New" />
                    </td>
                    <td>&nbsp;</td>
                    <td>
                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80" Height="23" AccessKey="E" Style="display: inline-block;" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>

    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:UpdatePanel ID="updgrid" runat="server"> <%--Changes by Owais--%>
                    <ContentTemplate>
                        <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID"
                    AutoGenerateColumns="false" Visible="false" runat="server" Width="100%" AllowPaging="false" AllowSorting="True"
                    ShowFooter="false" SkinID="WithOutPaging">
                    <Columns>

                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((CInt(ViewState("currentPageNumber")) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Transaction ID" HeaderText="Receipt ID" />
<%--                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID" />--%>
                        <%--<asp:BoundField DataField="Receipt_Date" HeaderText="Date" />--%>
                        <asp:BoundField DataField="Make_Date" HeaderText="Date" />
                        <asp:BoundField DataField="DocumentTR_ID" HeaderText="Document" />
                        <asp:BoundField DataField="ID" HeaderText="Supplier" />

                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent To" HeaderText="Sent To" />

                    </Columns>
                </asp:GridView>

                <asp:GridView ID="GridView2" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID"
                    AutoGenerateColumns="false" runat="server" Width="100%" SkinID="WithOutPaging" AllowPaging="false" AllowSorting="True"
                    ShowFooter="false">
                    <Columns>

                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((CInt(ViewState("currentPageNumber")) - 1) * 50) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="Transaction ID" HeaderText="Receipt ID"></asp:BoundField>--%>

                        <asp:TemplateField HeaderText="Receipt ID">
                            <ItemTemplate>
                                <a href="Receipt.aspx?OperationMode=Edit&TransactionID=<%#Container.DataItem("Transaction ID")%>&SentTo=<%#Container.DataItem("Sent_To")%>" id="a"
                                    onclick="showred()" target="_parent">
                                    <%# DataBinder.Eval(Container.DataItem, "Transaction ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

<%--                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID" />--%>
                        <%--<asp:BoundField DataField="Receipt_Date" HeaderText="Date" />--%>
                        <asp:BoundField DataField="Make_Date" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}" />
                        <asp:BoundField DataField="DocumentTR_ID" HeaderText="Receipt Type" />
                        <asp:BoundField DataField="ID" HeaderText="Supplier/Department" />

                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent To" HeaderText="Sent To" />
                        <asp:BoundField DataField="ActivityType_Name" HeaderText="Pending Action" />
                    </Columns>
                </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="ibtnExport" />
                    </Triggers>
                </asp:UpdatePanel>
                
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
                    BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"></asp:Label>
                &nbsp;<asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script language="javascript" type="text/javascript">
        
        function SelectedValue(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnOriginID.ClientID%>');
            DepCode.value = evalue;
            var name = source._element.value.split(' | ');
            DepCode.value = name[0].trim();
            source._element.value = name[1].trim();
        }
          
    </script>
</asp:Content>
