<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="ReceiptList.aspx.vb" Inherits="ReceiptList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtReciptListk" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Receipt List
                </p>
            </div>
            <table class="tbl-content" style="padding-bottom: -10px !important">
           
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 90px">Status
                        </td>
                        <td class="tdLeft" style="width: 259px">
                            <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStatus" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Receipt ID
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
                            <asp:Panel ID="pnlSignatories" runat="server" CssClass="ah-extra-height">
                                <table class="tbl-content-cms" style="padding-bottom: -10px !important;" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td class="tdRight" style="width: 117px">Trans Name
                                        </td>
                                        <td class="tdLeft" style="width: 100px">
                                            <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlFormID" runat="server">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight" style="width: 177px">CRC
                                        </td>
                                        <td class="tdLeft" style="width: 350px">
                                            <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtCRCCode" runat="server"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="txtCRCCodeAutoCompleteExtender" runat="server" ServiceMethod="GetCRCCodeList"
                                                        TargetControlID="txtCRCCode" CompletionListElementID="AutoCompleteMyElement2"
                                                        CompletionInterval="0" EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                        CompletionSetCount="30" UseContextKey="True">
                                                    </asp:AutoCompleteExtender>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <div id="AutoCompleteMyElement2">
                                            </div>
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
                                        <td class="tdRight">Warehouse
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlWarehouseID" runat="server">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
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
                                        <td class="tdRight">Prepered By
                                        </td>
                                        <td class="tdLeft">
                                            <asp:DropDownList ID="ddlPreperedBy" runat="server" >
                                            </asp:DropDownList>
                                        </td>
                                        <td class="tdRight">PO ID
                                        </td>
                                        <td class="tdLeft" colspan="1">
                                            <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtPORef" runat="server"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">Origin
                                        </td>
                                        <td class="tdLeft">
                                            <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                                <ContentTemplate>
                                                    <table style="width: 257px">
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                            
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px">
                                                                <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="false" SkinID="WithOutJquery">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <%--<td class="tdRight">
                        PR ID
                    </td>
                    <td class="tdLeft">
                     <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAmrID" runat="server" ></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    
                    </td>--%>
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
                
                <table cellpadding="0" cellspacing="0" width="100%">
                    <%--<tr>
                        <td align="center">
                            
                            &nbsp;
                            <asp:Button ID="btnCreate" runat="server" Width="70px" Text="New" />
                        </td>
                    </tr>--%>
                    <tr>
                        <td align="right" style="width: 55%;">
                            <asp:Button ID="btnView" AccessKey="V" runat="server" CssClass="button" Text="Search"
                                Width="70px"></asp:Button>
                            &nbsp;
                <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click"></asp:Button>
                        </td>
                        <td class="tdRight">
                            <asp:UpdatePanel ID="upExcel" runat="server">
                                <ContentTemplate>
                                    <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                        Height="23px" Width="80px" Style="display: inline; float: right;" AccessKey="E" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="ibtnExport" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
        </ContentTemplate>
    </asp:UpdatePanel>

    <%--<asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
        Width="80" Height="23" AccessKey="E" Style="display: inline; float: right;" />--%>


    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No data found!" DataKeyNames="Transaction ID"
                    AutoGenerateColumns="false" runat="server" Width="100%" AllowPaging="false" AllowSorting="True"
                    ShowFooter="false">
                    <Columns>

                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((CInt(ViewState("currentPageNumber")) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="Transaction ID" HeaderText="Receipt ID"></asp:BoundField>--%>

                       <asp:TemplateField HeaderText="Receipt ID">
                            <ItemTemplate>
                                <%--<a href="Receipt.aspx?TransactionID=<%#Container.DataItem("Transaction ID")%>" id="a"
                                    onclick="showred()" target="_parent">
                                    <%# DataBinder.Eval(Container.DataItem, "Transaction ID")%>
                                </a>--%>
                                <asp:LinkButton ID="lbtnRoutingTransactionID" Text='<%#Container.DataItem("Transaction ID")%>' CommandArgument='<%#Container.DataItem("Transaction ID")%>' OnCommand="lbtnRoutingTransactionID_Command" runat="server">
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="PO_ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="PR_ID" HeaderText="PR ID"></asp:BoundField>

                        <%-- <asp:BoundField DataField="DocumentTR_ID" HeaderText="Document ID"></asp:BoundField>--%>
                        <asp:BoundField DataField="Date" HeaderText="Date" />
                        <asp:BoundField DataField="Document" HeaderText="Transaction Name" />
                        <asp:BoundField DataField="ID" HeaderText="Particular" />
                        <%--                        <asp:BoundField DataField="Inspection_report_No" HeaderText="CRC" />
                        --%>
                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent To" HeaderText="Sent To" />
                        <%--<asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <a href="Receipt.aspx?TransactionID=<%#Container.DataItem("Transaction ID")%>" id="a"
                                    onclick="showred()" target="_parent">View </a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../reports/ReceiptReport.aspx?RSSTransID="& DataBinder.Eval(Container.DataItem,"Transaction ID") %>'
                                    runat="server" Target="_parent">Print</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="<<" CssClass="button" CommandName="First"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="<" CssClass="button" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text=">" CssClass="button" CommandName="Next"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text=">>" CssClass="button" CommandName="Last"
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
    <%--<script language="javascript" type="text/javascript">           
          Function showred()
                {
                document.getElementById('a').style.color='Red';
                }
          
    </script>--%>
</asp:Content>
