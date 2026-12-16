<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="InventoryAgingReport.aspx.cs" Inherits="Inventory_Reports_InventoryAgingReport" %>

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
        html body form .hashoo-table-wrapper.report-grid-wrap table.hashoo-table.report-grid {
            width: 200% !important;
            min-width: 2400px !important;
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
                <h4 class="hashoo-page-title">Inventory Aging Report</h4>
                <p class="hashoo-page-subtitle">Filter and view inventory aging</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="LblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-3">
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlOverGroup.ClientID %>">Over Group</label>
                                <asp:DropDownList ID="ddlOverGroup" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date <span class="hashoo-text-danger">*</span></label>
                                <div class="report-date-field">
                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" CssClass="hashoo-form-control"></asp:TextBox>
                                    <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                    <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvToDate" runat="server" CssClass="hashoo-text-danger" ErrorMessage="To Date is required."
                                    ControlToValidate="txtToDate" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div style="display: none;">
                            <asp:TextBox ID="txtFromDate" runat="server" Visible="false" MaxLength="10" CssClass="hashoo-form-control"></asp:TextBox>
                            <asp:Image ID="imgFromDate" runat="server" Visible="false" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                            <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                            <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" Visible="false" Enabled="false" CssClass="error" ErrorMessage="From Date is required."
                                ControlToValidate="txtFromDate" Display="Dynamic"></asp:RequiredFieldValidator>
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
                            <asp:GridView ID="gvReport" runat="server" Width="200%" EmptyDataText="No Data Found!"
                                ShowFooter="False" AutoGenerateColumns="False" GridLines="None" EnableTheming="false"
                                CssClass="hashoo-table table table-hover report-grid">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Property" HeaderText="Property"></asp:BoundField>
                                    <asp:BoundField DataField="Item_Group_Category" HeaderText="Item Group"></asp:BoundField>
                                    <asp:BoundField DataField="Article ID" HeaderText="Article ID"></asp:BoundField>
                                    <asp:BoundField DataField="Article Name" HeaderText="Item / Article Name"></asp:BoundField>
                                    <asp:BoundField DataField="Avail_Balance" HeaderText="Closing (SOH) Qty" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Avail_Balance_Amount" HeaderText="Closing (SOH) Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="PerUnitCost" HeaderText="Per Unit Cost" DataFormatString="{0:N2}"></asp:BoundField>
                                    <%--<asp:BoundField DataField="Inv_Holding" HeaderText="Inventory Holding Period" DataFormatString="{0:N2}"></asp:BoundField>--%>
                                    <asp:BoundField DataField="LessThirty" HeaderText="<30" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="LessThirtyAmount" HeaderText="<30 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="ThirtySixty" HeaderText="30-60" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="ThirtySixtyAmount" HeaderText="30-60 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="SixtyNinty" HeaderText="60-90" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="SixtyNintyAmount" HeaderText="60-90 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Ninty1Twenty" HeaderText="90-120" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Ninty1TwentyAmount" HeaderText="90-120 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="OneTwenty1Eighty" HeaderText="120-180" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="OneTwenty1EightyAmount" HeaderText="120-180 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="OneEighty3Sixty" HeaderText="180-360" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="OneEighty3SixtyAmount" HeaderText="180-360 Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="GreaterYear" HeaderText=">1 Year" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="GreaterYearAmount" HeaderText=">1 Year Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Greater2Year" HeaderText=">2 Year" DataFormatString="{0:N2}"></asp:BoundField>
                                    <asp:BoundField DataField="Greater2YearAmount" HeaderText=">2 Year Total Value" DataFormatString="{0:N2}"></asp:BoundField>
                                </Columns>
                                <EmptyDataRowStyle CssClass="emptyrow" />
                            </asp:GridView>
                        </div>
                        <div class="report-pager">
                            <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="First" OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Previous" OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Next" OnCommand="ChangePage" Visible="False" CausesValidation="false" />
                            <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="hashoo-btn hashoo-btn-secondary" CommandName="Last" OnCommand="ChangePage" Visible="False" CausesValidation="false" />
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

    </script>
</asp:Content>
