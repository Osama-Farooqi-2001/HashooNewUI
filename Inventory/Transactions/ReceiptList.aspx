<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="ReceiptList.aspx.vb" Inherits="Inventory_Transactions_ReceiptList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after { content: none !important; }
        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container { display: none !important; }
        html body form .hashoo-card select.hashoo-form-control {
            display: block !important; width: 100% !important;
            appearance: auto !important; -webkit-appearance: menulist !important; -moz-appearance: menulist !important;
        }
        .rl-actions {
            display: flex;
            justify-content: center;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
        }
        .rl-date-wrap {
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .rl-date-wrap .hashoo-form-control { flex: 1 1 auto; }
        .rl-date-wrap img { cursor: pointer; flex-shrink: 0; }
        .rl-advance-header {
            cursor: pointer;
            padding: 8px 0;
            border-bottom: 1px dashed #dee2e6;
            margin-bottom: 16px;
            font-weight: 600;
            color: #495057;
        }
        .rl-grid-wrap,
        html body form .hashoo-table-wrapper.rl-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }
        html body form table.rl-grid,
        html body form table.hashoo-table.rl-grid {
            width: 100% !important;
            margin-bottom: 0 !important;
            border-collapse: collapse !important;
        }
        html body form table.rl-grid th {
            background: #495057 !important;
            color: #fff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 8px !important;
            border: none !important;
            white-space: nowrap !important;
        }
        html body form table.rl-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 8px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }
        html body form table.rl-grid tr:nth-child(even) td { background-color: #f8f9fa !important; }
        html body form table.rl-grid a {
            color: #007bff !important;
            font-weight: 600 !important;
            text-decoration: none !important;
        }
        .rl-pager {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 8px;
            align-items: center;
            margin-top: 16px;
            margin-bottom: 24px;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Receipt List</h4>
                <p class="hashoo-page-subtitle">Search and manage receipt notes</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtReciptListk" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblerror" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlStatus.ClientID %>">Status</label>
                                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlStatus" runat="server" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTransactionID.ClientID %>">Receipt ID</label>
                                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtTransactionID" runat="server" CssClass="hashoo-form-control" placeholder="Enter Receipt ID"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories"
                            ExpandControlID="pnlCollapsible_signatories" TargetControlID="pnlSignatories"
                            ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical"
                            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                        </ajaxToolkit:CollapsiblePanelExtender>
                        <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="rl-advance-header">
                            <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                            Advance Search
                        </asp:Panel>
                        <asp:Panel ID="pnlSignatories" runat="server">
                            <div class="row hashoo-mb-4">
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= ddlFormID.ClientID %>">Receipt Type</label>
                                    <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlFormID" Enabled="false" runat="server" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= ddlWarehouseID.ClientID %>">Store</label>
                                    <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlWarehouseID" runat="server" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= txtFromDate.ClientID %>">From Date</label>
                                    <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                        <ContentTemplate>
                                            <div class="rl-date-wrap">
                                                <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                                <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate"
                                                    Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                                                </asp:CalendarExtender>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                            <div class="row hashoo-mb-4">
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= txtItem.ClientID %>">Item</label>
                                    <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtItem" runat="server" CssClass="hashoo-form-control" placeholder="Search item"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" ServiceMethod="GetItemList"
                                                TargetControlID="txtItem" CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <div id="AutoCompleteMyElement"></div>
                                    <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                </div>
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= txtPOID.ClientID %>">PO ID</label>
                                    <asp:TextBox ID="txtPOID" runat="server" CssClass="hashoo-form-control" placeholder="Enter PO ID"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date</label>
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <div class="rl-date-wrap">
                                                <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                                <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                                <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate"
                                                    Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                                                </asp:CalendarExtender>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                            <div class="row hashoo-mb-4">
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= ddlPreperedBy.ClientID %>">Prepared By</label>
                                    <asp:DropDownList ID="ddlPreperedBy" runat="server" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                </div>
                                <div class="col-md-4">
                                    <label class="hashoo-form-label" for="<%= ddlOriginType.ClientID %>">Origin</label>
                                    <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlOriginType" Enabled="false" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control hashoo-mb-2"></asp:DropDownList>
                                            <asp:HiddenField ID="hdnOriginID" runat="server" />
                                            <asp:TextBox ID="txtOriginID" runat="server" AutoPostBack="true" MaxLength="50" TabIndex="10" CssClass="hashoo-form-control" placeholder="Origin"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvOriginID" runat="server" ControlToValidate="txtOriginID"
                                                ErrorMessage="Origin is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                            </asp:RequiredFieldValidator>
                                            <asp:AutoCompleteExtender ID="aceOriginID" runat="server" ServiceMethod="GetOriginList"
                                                TargetControlID="txtOriginID" CompletionListElementID="Div" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                                                CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedValue">
                                            </asp:AutoCompleteExtender>
                                            <div id="Div"></div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>

                            <div style="display: none;">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtDocumentID" runat="server" Visible="false"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlPurchasedBy" runat="server" AppendDataBoundItems="true" Visible="false" EnableTheming="false"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlPurchaseType" runat="server" AppendDataBoundItems="true" Visible="false" EnableTheming="false"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </asp:Panel>

                        <div class="rl-actions hashoo-mt-3">
                            <asp:Button ID="btnView" AccessKey="V" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="Search"></asp:Button>
                            <asp:Button ID="btnCreate" CssClass="hashoo-btn hashoo-btn-primary" runat="server" Text="New" />
                            <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80" Height="23" AccessKey="E" Style="display: inline-block;" />
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper rl-grid-wrap">
                            <asp:UpdatePanel ID="updgrid" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID"
                                        AutoGenerateColumns="false" Visible="false" runat="server" Width="100%" AllowPaging="false" AllowSorting="True"
                                        ShowFooter="false" EnableTheming="false" GridLines="None"
                                        CssClass="hashoo-table table table-hover rl-grid">
                                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.No.">
                                                <ItemTemplate>
                                                    <%#((CInt(ViewState("currentPageNumber")) - 1) * 20) + (Container.DataItemIndex + 1)%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Transaction ID" HeaderText="Receipt ID" />
                                            <asp:BoundField DataField="Make_Date" HeaderText="Date" />
                                            <asp:BoundField DataField="DocumentTR_ID" HeaderText="Document" />
                                            <asp:BoundField DataField="ID" HeaderText="Supplier" />
                                            <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                                            <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                                            <asp:BoundField DataField="Sent To" HeaderText="Sent To" />
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView ID="GridView2" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID"
                                        AutoGenerateColumns="false" runat="server" Width="100%" AllowPaging="false" AllowSorting="True"
                                        ShowFooter="false" EnableTheming="false" GridLines="None"
                                        CssClass="hashoo-table table table-hover rl-grid">
                                        <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                        <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.No.">
                                                <ItemTemplate>
                                                    <%#((CInt(ViewState("currentPageNumber")) - 1) * 50) + (Container.DataItemIndex + 1)%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Receipt ID">
                                                <ItemTemplate>
                                                    <a href="Receipt.aspx?OperationMode=Edit&TransactionID=<%#Container.DataItem("Transaction ID")%>&SentTo=<%#Container.DataItem("Sent_To")%>" id="a"
                                                        onclick="showred()" target="_parent">
                                                        <%# DataBinder.Eval(Container.DataItem, "Transaction ID")%>
                                                    </a>
                                                </ItemTemplate>
                                            </asp:TemplateField>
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

                        <div class="rl-pager">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="First"
                                OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Previous"
                                OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Next"
                                OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Last"
                                OnCommand="ChangePage" Visible="False" />
                        </div>
                        <div class="hashoo-text-center">
                            <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                            <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                            <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                            <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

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
