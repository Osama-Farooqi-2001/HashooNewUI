<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterCurrencySetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="MasterCurrencySetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Currency</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <%-- ID is auto-generated; keep control for code-behind, do not show on UI --%>
                <asp:TextBox ID="txtCurrencyID" runat="server" Visible="false" SkinID="small-textboxNumeric" MaxLength="5" ReadOnly="True"></asp:TextBox>
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server" Visible="false">
                    <ContentTemplate></ContentTemplate>
                </asp:UpdatePanel>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtCurrencyName.ClientID %>">Currency Name <span class="hashoo-text-danger">*</span></label>
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCurrencyName" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter currency name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCurrencyName" runat="server" ControlToValidate="txtCurrencyName"
                                    ValidationGroup="Save" ErrorMessage="Currency Name is required." CssClass="hashoo-validation-error"
                                    Display="Dynamic" EnableClientScript="False"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtSymbol.ClientID %>">Currency Symbol <span class="hashoo-text-danger">*</span></label>
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSymbol" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Enter currency symbol"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSymbol" runat="server" ControlToValidate="txtSymbol"
                                    ValidationGroup="Save" ErrorMessage="Currency Symbol is required." CssClass="hashoo-validation-error"
                                    Display="Dynamic" EnableClientScript="False"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= ddlCountry.ClientID %>">Country</label>
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCountry" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry"
                                    ErrorMessage="Country Name is required." CssClass="hashoo-validation-error"
                                    Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label">&nbsp;</label>
                        <div class="currency-switch">
                            <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                    <label for="<%= chkIsActive.ClientID %>">Active</label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <div class="hashoo-mb-3">
                    <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                        <ContentTemplate>
                            <asp:ValidationSummary ID="vs" runat="server" CssClass="hashoo-validation-error" ShowMessageBox="False"></asp:ValidationSummary>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="hashoo-text-center">
                    <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" Text="Save"
                                CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                            <asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"
                                CssClass="hashoo-btn hashoo-btn-secondary"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-table-wrapper currency-grid-wrap">
                    <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="GridView1" runat="server" DataKeyNames="Currency_ID" AutoGenerateColumns="False"
                                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" Width="100%"
                                EnableTheming="false" CssClass="hashoo-table table table-hover currency-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField HeaderText="ID" DataField="Currency_ID" />
                                    <asp:BoundField HeaderText="Currency Name" DataField="Currency_Name" />
                                    <asp:BoundField HeaderText="Currency Symbol" DataField="Symbol" />
                                    <asp:BoundField HeaderText="Country ID" DataField="Country_ID" />
                                    <asp:BoundField HeaderText="Country" DataField="Country_Name" />
                                    <asp:BoundField HeaderText="Created By" DataField="Created_By_ID" />
                                    <asp:BoundField HeaderText="Created Date" DataField="Created_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField HeaderText="Modified By" DataField="Modified_By_ID" />
                                    <asp:BoundField HeaderText="Modified Date" DataField="Modified_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField HeaderText="Active" DataField="IsActive" />
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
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

        html body form .hashoo-card input.currency-numeric-input,
        html body form .hashoo-card input.currency-numeric-input.textBoxRightSmall1 {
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

        .currency-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .currency-switch > div,
        .currency-switch span[id*="UpdatePanel"],
        .currency-switch span[id*="chk"] {
            display: inline-flex !important;
            align-items: center !important;
            gap: 12px !important;
        }

        .currency-switch span > label {
            display: none !important;
        }

        html body form .hashoo-card .currency-switch input[type="checkbox"] {
            -webkit-appearance: none !important;
            -moz-appearance: none !important;
            appearance: none !important;
            width: 48px !important;
            min-width: 48px !important;
            height: 26px !important;
            margin: 0 !important;
            border: 2px solid #d5dbe1 !important;
            border-radius: 13px !important;
            background-color: #e9ecef !important;
            background-image: none !important;
            position: relative !important;
            display: inline-block !important;
            cursor: pointer !important;
            outline: none !important;
            transition: background-color 0.35s ease, border-color 0.35s ease !important;
        }

        html body form .hashoo-card .currency-switch input[type="checkbox"]::before {
            content: "" !important;
            position: absolute !important;
            top: 2px !important;
            left: 2px !important;
            width: 18px !important;
            height: 18px !important;
            border-radius: 50% !important;
            background: #ffffff !important;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.22) !important;
            transition: transform 0.35s ease !important;
        }

        html body form .hashoo-card .currency-switch input[type="checkbox"]:checked {
            background-color: #28a745 !important;
            border-color: #28a745 !important;
        }

        html body form .hashoo-card .currency-switch input[type="checkbox"]:checked::before {
            transform: translateX(22px) !important;
        }

        html body form .hashoo-card .currency-switch label {
            display: inline-block !important;
            margin: 0 !important;
            font-size: 16px !important;
            font-weight: 700 !important;
            color: #212529 !important;
            cursor: pointer !important;
        }

        .currency-grid-wrap,
        html body form .hashoo-table-wrapper.currency-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: visible !important;
            max-height: none !important;
            box-sizing: border-box !important;
        }

        html body form table.currency-grid,
        html body form table.hashoo-table.currency-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.currency-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 6px !important;
            border: none !important;
            white-space: nowrap !important;
        }

        html body form table.currency-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }

        html body form table.currency-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>
</asp:Content>
