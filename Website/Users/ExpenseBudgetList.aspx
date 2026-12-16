<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true"
    CodeFile="ExpenseBudgetList.aspx.cs" Inherits="ExpenseBudgetList" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Expense Budget List</h4>
                <p class="hashoo-page-subtitle">Search and manage expense budgets</p>
            </div>
        </div>

        <script type="text/javascript">
            function GetItem(link, Id) {
                var row = link.parentNode.parentNode;
                row.style.cssText = 'background-color:#C0C0C0 !important';
            }
        </script>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="emp-unused-fields" aria-hidden="true" style="display: none;">
                    <asp:TextBox ID="txtCRCCode" runat="server"></asp:TextBox>
                    <asp:AutoCompleteExtender ID="acCrcCode" runat="server" ServiceMethod="GetCRCCodeList"
                        TargetControlID="txtCRCCode" CompletionListElementID="Div1" CompletionInterval="0"
                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true"
                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                        CompletionSetCount="30" UseContextKey="false">
                    </asp:AutoCompleteExtender>
                    <div id="Div1"></div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="LblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlStatus.ClientID %>">Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="All"></asp:ListItem>
                                    <asp:ListItem Text="Pending Your Action" Selected="true"></asp:ListItem>
                                    <asp:ListItem Text="Pending Next Level Action"></asp:ListItem>
                                    <asp:ListItem Text="Approved"></asp:ListItem>
                                    <asp:ListItem Text="Cancelled"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTransactionID.ClientID %>">Exp Budget ID</label>
                                <asp:TextBox ID="txtTransactionID" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter Exp Budget ID"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Sort By</label>
                                <div class="eb-sort-row">
                                    <asp:DropDownList ID="ddlSorting" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        <asp:ListItem Text="Expense Budget ID" Value="T"></asp:ListItem>
                                        <asp:ListItem Text="Start Date" Value="D"></asp:ListItem>
                                        <asp:ListItem Text="Prepared Date" Value="P" Selected="true"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSortingExpression" runat="server" EnableTheming="false" CssClass="hashoo-form-control eb-sort-dir">
                                        <asp:ListItem Text="Ascending" Value="ASC"></asp:ListItem>
                                        <asp:ListItem Text="Descending" Value="DESC" Selected="true"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFromDate.ClientID %>">From Date</label>
                                <div class="eb-date-wrap">
                                    <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" ReadOnly="false"
                                        CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                    <asp:Image ID="Image" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" CssClass="eb-cal-icon" />
                                    <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtProjectID.ClientID %>">Project</label>
                                <asp:TextBox ID="txtProjectID" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter Project ID"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date</label>
                                <div class="eb-date-wrap">
                                    <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" ReadOnly="false"
                                        CssClass="hashoo-form-control" placeholder="dd/MM/yyyy"></asp:TextBox>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" CssClass="eb-cal-icon" />
                                    <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtPageSize.ClientID %>">Records / Page</label>
                                <asp:TextBox ID="txtPageSize" runat="server" SkinID="small-textboxNumeric" Text="20"
                                    CssClass="hashoo-form-control eb-numeric-input" placeholder="Records per page"></asp:TextBox>
                                <asp:FilteredTextBoxExtender runat="server" ID="fteps" TargetControlID="txtPageSize"
                                    ValidChars="1234567890">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="hashoo-text-center eb-actions">
                            <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80" Height="23" CssClass="eb-excel-btn" OnClick="btnExcel_Click" ToolTip="Export to Excel" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper eb-grid-wrap">
                            <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="None"
                                DataKeyNames="Expense_Budget_ID" EnableTheming="false"
                                CssClass="hashoo-table table table-hover eb-grid">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <EmptyDataRowStyle CssClass="emptyrow" />
                                <Columns>
                                    <asp:TemplateField HeaderText="">
                                        <ItemTemplate>
                                            <a href='<%# "ExpenseBudget.aspx?OperationMode=Edit&SentTo=" + DataBinder.Eval(Container.DataItem,"Sent_To_ID").ToString() + "&EBID=" + DataBinder.Eval(Container.DataItem,"Expense_Budget_ID").ToString() %>'
                                                onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Expense_Budget_ID").ToString()%>);"
                                                target="_parent" class="eb-select-link">Select</a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                                    <asp:BoundField DataField="Transaction_ID" HeaderText="Exp Budg ID"></asp:BoundField>
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                                    <asp:BoundField DataField="Category_Name" HeaderText="Item Group Category"></asp:BoundField>
                                    <asp:BoundField DataField="Name" HeaderText="Department"></asp:BoundField>
                                    <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="Project_ID" HeaderText="Project"></asp:BoundField>
                                    <asp:BoundField DataField="Prepared_By_ID" HeaderText="Created By"></asp:BoundField>
                                    <asp:BoundField DataField="Prepared_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_By" HeaderText="Sent By"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                    <asp:BoundField DataField="Approval_Status" HeaderText="Approval Status"></asp:BoundField>
                                    <asp:BoundField DataField="Is_Active" HeaderText="Active"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="hashoo-text-center" style="margin-top: 20px;">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" CausesValidation="false" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                                OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" CausesValidation="false" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" CausesValidation="false" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                                Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" CausesValidation="false" />
                            <div style="margin-top: 12px;">
                                <asp:Label ID="lblPageText1" runat="server" Visible="False"> Page </asp:Label>
                                <asp:Label ID="lblCurrentPage" runat="server" Visible="False"></asp:Label>
                                <asp:Label ID="lblPageText2" runat="server" Visible="False"> of </asp:Label>
                                <asp:Label ID="lbltotalPages" runat="server" Visible="False"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnExcel" />
            </Triggers>
        </asp:UpdatePanel>
    </div>

    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
        }

        html body form .hashoo-card input.eb-numeric-input,
        html body form .hashoo-card input.eb-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container {
            display: none !important;
        }

        html body form .hashoo-card select.hashoo-form-control {
            display: block !important;
            width: 100% !important;
            appearance: auto !important;
            -webkit-appearance: menulist !important;
            -moz-appearance: menulist !important;
        }

        .eb-sort-row {
            display: flex !important;
            gap: 10px !important;
            align-items: center !important;
        }

        .eb-sort-row .hashoo-form-control {
            flex: 1 1 auto !important;
        }

        .eb-sort-row .eb-sort-dir {
            flex: 0 0 140px !important;
            width: 140px !important;
            max-width: 140px !important;
        }

        .eb-date-wrap {
            position: relative !important;
        }

        .eb-date-wrap .hashoo-form-control {
            padding-right: 42px !important;
        }

        .eb-cal-icon {
            position: absolute !important;
            right: 12px !important;
            top: 50% !important;
            transform: translateY(-50%) !important;
            cursor: pointer !important;
            z-index: 2 !important;
        }

        .eb-actions {
            position: relative !important;
        }

        .eb-excel-btn {
            margin-left: 15px !important;
            vertical-align: middle !important;
        }

        .eb-grid-wrap,
        html body form .hashoo-table-wrapper.eb-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: auto !important;
            max-height: 600px !important;
            box-sizing: border-box !important;
        }

        html body form table.eb-grid,
        html body form table.hashoo-table.eb-grid {
            width: 100% !important;
            min-width: 1100px !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.eb-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 6px !important;
            border: none !important;
            white-space: nowrap !important;
        }

        html body form table.eb-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }

        html body form table.eb-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.eb-grid a.eb-select-link {
            display: inline-flex !important;
            align-items: center !important;
            justify-content: center !important;
            min-width: 64px !important;
            height: 30px !important;
            padding: 0 12px !important;
            border-radius: 16px !important;
            background: #007bff !important;
            color: #ffffff !important;
            text-decoration: none !important;
            font-size: 13px !important;
            font-weight: 600 !important;
        }

        html body form table.eb-grid a.eb-select-link:hover {
            background: #0069d9 !important;
            color: #ffffff !important;
            text-decoration: none !important;
        }
    </style>
</asp:Content>
