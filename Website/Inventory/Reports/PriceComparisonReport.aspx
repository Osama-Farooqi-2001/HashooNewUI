<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PriceComparisonReport.aspx.cs" Inherits="Inventory_Reports_PriceComparisonReport" %>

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
        .report-pager { display: flex; justify-content: center; flex-wrap: wrap; gap: 8px; align-items: center; margin-top: 16px; margin-bottom: 40px; }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Price Comparison Report</h4>
                <p class="hashoo-page-subtitle">Filter and view price comparison</p>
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
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property</label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlProperty" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= ddlCategoryID.ClientID %>">Category <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlCategoryID" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator InitialValue="-1" ID="ReqRootCategoryID" Display="Dynamic"
                                            runat="server" ControlToValidate="ddlCategoryID" CssClass="hashoo-text-danger"
                                            Text="Please select category" ErrorMessage="ErrorMessage"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= txtFromDate.ClientID %>">From Date <span class="hashoo-text-danger">*</span></label>
                                <div class="report-date-field">
                                    <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" CssClass="hashoo-form-control" ReadOnly="false"></asp:TextBox>
                                    <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" ErrorMessage="From Date required." CssClass="hashoo-text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date <span class="hashoo-text-danger">*</span></label>
                                <div class="report-date-field">
                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" CssClass="hashoo-form-control" ReadOnly="false"></asp:TextBox>
                                    <asp:Image ID="ValidityToImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ValidityToCalender" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ValidityToImage">
                                    </ajaxToolkit:CalendarExtender>
                                </div>
                                <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" ErrorMessage="To Date required." CssClass="hashoo-text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="report-actions hashoo-mt-3">
                            <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" CssClass="hashoo-btn hashoo-btn-primary" />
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
                                    <asp:BoundField HeaderText="Property" ItemStyle-Wrap="true" DataField="Branch_Name" />
                                    <asp:BoundField HeaderText="Item / Article Name" ItemStyle-Wrap="true" DataField="Name" />
                                    <asp:BoundField HeaderText="UoM" ItemStyle-Wrap="true" DataField="Measurement_Type" />
                                    <asp:BoundField HeaderText="Ref Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="RefPrice" />
                                    <asp:BoundField HeaderText="Act Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="Act.Price" />
                                    <asp:BoundField HeaderText="Variance" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="Variance" />
                                    <asp:BoundField HeaderText="Average Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="AVE.Price" />
                                    <asp:BoundField HeaderText="Average Price Var" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="AVE.PR.VAR" />
                                    <asp:BoundField HeaderText="Prepared Date" ItemStyle-Wrap="true" DataField="date" />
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
</asp:Content>
