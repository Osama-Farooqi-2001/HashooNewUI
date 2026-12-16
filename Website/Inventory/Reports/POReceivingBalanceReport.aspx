<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="POReceivingBalanceReport.aspx.cs" Inherits="Inventory_Reports_POReceivingBalanceReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after { content: none !important; }
        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container { display: none !important; }
        html body form .hashoo-card select.hashoo-form-control {
            display: block !important; width: 100% !important;
            appearance: auto !important; -webkit-appearance: menulist !important; -moz-appearance: menulist !important;
        }
        .report-actions { display: flex; justify-content: center; align-items: center; flex-wrap: wrap; gap: 12px; }
        .report-date-field { display: flex; align-items: center; gap: 8px; }
        .report-date-field .hashoo-form-control { flex: 1 1 auto; }
        .report-date-field img { cursor: pointer; flex-shrink: 0; }
        .report-grid-wrap, html body form .hashoo-table-wrapper.report-grid-wrap {
            width: 100% !important; max-width: 100% !important; overflow-x: auto !important;
            overflow-y: visible !important; max-height: none !important;
        }
        html body form table.report-grid, html body form table.hashoo-table.report-grid {
            width: 100% !important; max-width: none !important; border-collapse: collapse !important; margin-bottom: 0 !important;
        }
        html body form table.report-grid th {
            background: #495057 !important; color: #fff !important; font-size: 13px !important; font-weight: 600 !important;
            text-align: center !important; padding: 10px 6px !important; border: none !important; white-space: nowrap !important;
        }
        html body form table.report-grid td {
            text-align: center !important; vertical-align: middle !important; padding: 10px 6px !important;
            font-size: 13px !important; color: #212529 !important; border: none !important;
            border-bottom: 1px solid #e9ecef !important; white-space: nowrap !important;
        }
        html body form table.report-grid tr:nth-child(even) td { background-color: #f8f9fa !important; }
        html body form table.report-grid a { color: #007bff !important; font-weight: 600 !important; text-decoration: none !important; }
        .report-pager { display: flex; justify-content: center; flex-wrap: wrap; gap: 8px; align-items: center; margin-top: 16px; margin-bottom: 40px; }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">PO Receiving Balance Report</h4>
                <p class="hashoo-page-subtitle">Filter and view PO receiving balance</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="LblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                            <asp:HiddenField ID="hdnItemID" runat="server" />
                            <asp:HiddenField ID="hdnSupplierID" runat="server" />
                        </div>

                        <div class="row hashoo-mb-3">
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property</label>
                                <asp:DropDownList ID="ddlProperty" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtPOID.ClientID %>">PO ID</label>
                                <asp:TextBox ID="txtPOID" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="rfvPOID" runat="server" ControlToValidate="txtPOID" ErrorMessage="PO ID is required."></asp:RequiredFieldValidator>--%>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtSupplier.ClientID %>">Supplier</label>
                                <asp:TextBox ID="txtSupplier" AutoPostBack="true" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetAllSupplierList"
                                    TargetControlID="txtSupplier" CompletionListElementID="DivSupplier" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierListID">
                                </asp:AutoCompleteExtender>
                                <div id="DivSupplier">
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-3">
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtFromDate.ClientID %>">From Date</label>
                                <div class="report-date-field">
                                    <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" CssClass="hashoo-form-control"></asp:TextBox>
                                    <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                    <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlPendingAction.ClientID %>">Pending Action</label>
                                <asp:DropDownList ID="ddlPendingAction" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtItemID.ClientID %>">Item / Article Name</label>
                                <asp:TextBox ID="txtItemID" AutoPostBack="true" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceItemID" runat="server" ServiceMethod="GetAllItemList"
                                    TargetControlID="txtItemID" CompletionListElementID="Div1" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemListID">
                                </asp:AutoCompleteExtender>
                                <div id="Div1">
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-3">
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date</label>
                                <div class="report-date-field">
                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" CssClass="hashoo-form-control"></asp:TextBox>
                                    <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                    <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlRootCategoryID.ClientID %>">Group/Category</label>
                                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlRootCategoryID" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="report-actions hashoo-mt-3">
                            <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" OnClick="btnSearch_Click" runat="server" Text="View" CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" ToolTip="Excel" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper report-grid-wrap">
                            <asp:GridView ID="gvReport" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                ShowFooter="False" AutoGenerateColumns="False" GridLines="None" EnableTheming="false"
                                CssClass="hashoo-table table table-hover report-grid">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Property" HeaderText="Property"></asp:BoundField>
                                    <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                                        <ItemTemplate>
                                            <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                                onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                                target="_parent"><%# DataBinder.Eval(Container.DataItem, "PO_ID")%></a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                                    <asp:BoundField DataField="PO_Date" HeaderText="PO Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                                    <asp:BoundField DataField="Items" HeaderText="Item / Article Name"></asp:BoundField>
                                    <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                                    <asp:BoundField DataField="Full_Name" HeaderText="Received By"></asp:BoundField>
                                    <asp:BoundField DataField="POqty" HeaderText="PO Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="ReceivingQty" HeaderText="Received Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="PurchaseReturnQty" HeaderText="Purchase Return Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Total_Receivingqty" HeaderText="Total Received Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Receipt_Date" HeaderText="Receiving Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="PO_BalanaceQty" HeaderText="PO Balance Quantity" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Pending Action" HeaderText="Pending Action"></asp:BoundField>
                                </Columns>
                                <EmptyDataRowStyle CssClass="emptyrow" />
                            </asp:GridView>
                        </div>
                        <div class="report-pager">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="First"
                                OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Previous"
                                OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Next"
                                OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Last"
                                OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Label ID="lblPageText1" runat="server" Visible="False"> Page </asp:Label>
                            <asp:Label ID="lblCurrentPage" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblPageText2" runat="server" Visible="False"> of </asp:Label>
                            <asp:Label ID="lbltotalPages" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnExcel" />
            </Triggers>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">
        function SelectedItemListID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            $("#<%=hdnItemID.ClientID%>").val(name[0].trim());
            $("#<%=txtItemID.ClientID%>").val(name[1].trim());
        }

        function SelectedSupplierListID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            $("#<%=hdnSupplierID.ClientID%>").val(name[0].trim());
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim());
        }

    </script>
</asp:Content>
