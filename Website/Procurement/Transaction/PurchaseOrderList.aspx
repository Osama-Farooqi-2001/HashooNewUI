<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="PurchaseOrderList.aspx.vb" Inherits="PurchaseOrderList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function GetItem(link, Id) {
            var row = link.parentNode.parentNode;
            row.style.cssText = 'background-color:#C0C0C0 !important';
        }

        function PreparedBy(source, eventArgs) {
            var myhdnField = document.getElementById('<%= hdnPreparedBy.ClientID%>');
            myhdnField.value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            var txtBoxValue = source._element.value.split('|');
            source._element.value = txtBoxValue[2].trim();
        }
    </script>
    <asp:UpdatePanel ID="updtProcurmentRequestList" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Purchase Order List
                </p>
            </div>
            <div id="dvPOSearchList" runat="server" class="tbl-content2">
                <table class="tbl-content-cms" style="position: relative; top: -9px;">
                    <tr>
                        <td class="tdRight" style="width: 116px">Status
                        </td>
                        <td style="width: 257px">
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="Pending Your Action" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Delivered"></asp:ListItem>
                                <asp:ListItem Text="Pending Next Level Action"></asp:ListItem>
                                <asp:ListItem Text="Cancelled"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">PO ID
                        </td>
                        <td>
                            <asp:TextBox ID="txtPOTransactionID" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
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
                                <table class="tbl-content-cms">
                                    <tr>
                                        <td class="tdRight">PR ID
                                        </td>
                                        <td class="tdLeft" style="width: 310px">
                                            <asp:TextBox ID="txtMPRTransactionID" runat="server"></asp:TextBox>
                                        </td>

                                        <td class="tdRight">From Date
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender4" CssClass="MyCalendar" runat="server"
                                                TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image3">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="tdRight" style="width: 101px">Trans Status
                                        </td>
                                        <td style="width: 208px">
                                            <asp:DropDownList ID="ddlTransactionStatus" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>

                                        <td class="tdRight">To Date
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                                TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>


                                        <td class="tdRight">Supplier
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetSupplier"
                                                TargetControlID="txtSupplier" CompletionListElementID="AutoCompleteMySupplier" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="AutoCompleteMySupplier">
                                            </div>
                                        </td>


                                    </tr>
                                    <tr>
                                        <td class="tdRight">Prepared By
                                        </td>
                                        <td class="tdLeft">
                                            <asp:TextBox ID="txtPreparedBy" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetPreparedBy"
                                                TargetControlID="txtPreparedBy" CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True" OnClientItemSelected="PreparedBy">
                                            </asp:AutoCompleteExtender>
                                            <asp:HiddenField ClientIDMode="Static" ID="hdnPreparedBy" runat="server"></asp:HiddenField>
                                            <div id="AutoCompleteMyElement2">
                                            </div>
                                        </td>

                                        <td class="tdRight">Delivery Date
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtDeliveryDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="Image2" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" CssClass="MyCalendar" runat="server"
                                                TargetControlID="txtDeliveryDate" Format="dd/MM/yyyy" PopupButtonID="Image2">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>

                                        <td class="tdRight">Item / Article Name
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" TargetControlID="txtItem"
                                                ServiceMethod="GetItemList" CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="AutoCompleteMyElement">
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td class="tdRight">Property
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlProperty" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>

                                        <td class="tdRight">Item Type
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlExpenditureType" runat="server" SkinID="WithOutJquery">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>

                                        <td class="tdRight">PO Amount
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPOTotalAmount" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftbeAMRTotalAmount" runat="server" TargetControlID="txtPOTotalAmount"
                                                FilterType="Custom" ValidChars="1234567890." />
                                            <asp:DropDownList ID="ddlPOTotalAmtExpression" runat="server" SkinID="WithOutJquery">
                                                <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="=" Value="="></asp:ListItem>
                                                <asp:ListItem Text=">" Value=">"></asp:ListItem>
                                                <asp:ListItem Text="<" Value="<"></asp:ListItem>
                                                <asp:ListItem Text=">=" Value=">="></asp:ListItem>
                                                <asp:ListItem Text="<=" Value="<="></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:FilteredTextBoxExtender ID="ftbtxtPOTotalAmount" runat="server" ValidChars="0123456789."
                                                FilterMode="ValidChars" TargetControlID="txtPOTotalAmount" />
                                        </td>
                                    </tr>
                                    <tr>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtSentTo" Visible="false" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </div>
            <div id="dvError" runat="server" class="show-error" visible="false">
                <asp:Image ID="imgMaster" runat="server" ImageAlign="AbsMiddle" ImageUrl="~/App_Themes/Main/img/error.png" />
                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            </div>
            <br />
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnCreate" OnClick="btnCreate_Click" runat="server" Text="New"></asp:Button>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--    <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
        Style="display: inline; float: right;" Width="80" Height="23" AccessKey="E" />--%>

    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" DataKeyNames="Transaction_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!">
                    <Columns>

                       <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                           <ItemTemplate>
                               <a href='<%# "PurchaseOrder.aspx?OperationMode=Edit&SentTo="&DataBinder.Eval(Container.DataItem,"POSentTo") &"&POID="& DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                   onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                   target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                           </ItemTemplate>
                       </asp:TemplateField>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Comment" HeaderText="Subject" HeaderStyle-Wrap="false" ItemStyle-Width="15%" ItemStyle-Wrap="true"></asp:BoundField>

                        <asp:BoundField DataField="Prepared_by_ID" HeaderText="Prepared By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Prepared_Date" HeaderText="Prepared Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Delivery_Date" HeaderText="Delivery Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:TemplateField HeaderText="Total Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <FooterTemplate>
                                <%#String.Format("{0:#,##0.##}", ViewState("TotalAmount"))%>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%#Container.DataItem("Currency") %>
                                <%#String.Format("{0:#,##0.##}", Container.DataItem("Total_Amount"))%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Sent_By" HeaderText="Sent By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Send_Date" HeaderText="Sent Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="IsSupplierApproved" HeaderText="Acceptance" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="SupplierApprovedDate" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" HeaderText="Acceptance Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Is_Closed_By" HeaderText="Closed By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Is_Closed_Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" HeaderText="Closed Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                    </Columns>
                </asp:GridView>
                <div align="center" style="margin: 0 auto;">
                    <asp:Button ID="btnAccrued" runat="server" Text="Save Accruel" Visible="false" />
                </div>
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
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
