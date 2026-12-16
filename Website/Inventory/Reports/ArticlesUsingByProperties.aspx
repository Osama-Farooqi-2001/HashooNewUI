<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ArticlesUsingByProperties.aspx.cs" Inherits="Inventory_Reports_ArticleUsingByProperties" %>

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
                <h4 class="hashoo-page-title">Article Using By Properties</h4>
                <p class="hashoo-page-subtitle">Filter and view articles by property</p>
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
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property</label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlProperty" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlWarehouse.ClientID %>">Store</label>
                                <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlWarehouse" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="report-actions hashoo-mt-3">
                            <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" OnClick="btnExcel_Click" ToolTip="Excel" />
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
                                    <asp:BoundField DataField="Over Group Category" HeaderText="Over Group Category"></asp:BoundField>
                                    <asp:BoundField DataField="Major Group Category" HeaderText="Major Group Category"></asp:BoundField>
                                    <asp:BoundField DataField="Item Group Category" HeaderText="Item Group Category"></asp:BoundField>
                                    <asp:BoundField DataField="Article ID" HeaderText="Article ID"></asp:BoundField>
                                    <asp:BoundField DataField="Item / Article Name" HeaderText="Item / Article Name"></asp:BoundField>
                                    <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                                    <asp:BoundField DataField="Expense Type" HeaderText="Expense Type"></asp:BoundField>
                                    <asp:BoundField DataField="Stockable" HeaderText="Stockable"></asp:BoundField>
                                    <asp:BoundField DataField="Serialized" HeaderText="Serialized"></asp:BoundField>
                                    <asp:BoundField DataField="Perishable" HeaderText="Perishable"></asp:BoundField>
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
