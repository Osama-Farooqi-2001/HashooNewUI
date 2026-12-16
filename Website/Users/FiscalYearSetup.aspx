<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FiscalYearSetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="FiscalYearSetup" Title="Setup Financial Year Date" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="Server">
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

        .fy-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .fy-grid-wrap,
        html body form .hashoo-table-wrapper.fy-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.fy-grid,
        html body form table.hashoo-table.fy-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.fy-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.fy-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.fy-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Financial Year Date Setup</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtStartDate.ClientID %>">
                                    Start Date <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" ReadOnly="true"
                                    CssClass="hashoo-form-control readonly" placeholder="dd/MM/yyyy"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEndDate.ClientID %>">
                                    End Date <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtEndDate" runat="server" SkinID="small-textbox" ReadOnly="true"
                                    CssClass="hashoo-form-control readonly" placeholder="dd/MM/yyyy"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTitle.ClientID %>">
                                    Title <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtTitle" runat="server" ToolTip="Like: 2011-2012" SkinID="small-textbox"
                                    ReadOnly="True" CssClass="hashoo-form-control readonly"
                                    placeholder="e.g., 2011-2012"></asp:TextBox>
                            </div>
                        </div>

                        <div class="fy-actions">
                            <asp:Button ID="btnSave" runat="server" Text="Setup New Financial Year"
                                CssClass="hashoo-btn hashoo-btn-primary"
                                OnClientClick="return confirm('Are you sure to open new financial year?');" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper fy-grid-wrap">
                            <asp:GridView ID="grdFiscalYearSetup" runat="server" AutoGenerateColumns="False"
                                EmptyDataText="No Data Found!" Width="100%" EnableTheming="false"
                                CssClass="hashoo-table table table-hover fy-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Financial_Year_ID" HeaderText="Financial Year ID" />
                                    <asp:BoundField DataField="Title" HeaderText="Title" />
                                    <asp:BoundField DataField="Start_Date" HeaderText=" Start Date " DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="End_Date" HeaderText=" End Date " DataFormatString="{0:dd/MM/yyyy}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
