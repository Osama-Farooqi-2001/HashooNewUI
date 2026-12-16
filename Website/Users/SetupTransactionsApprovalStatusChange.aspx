<%@ Page Language="VB" MasterPageFile="../MasterPage.master" AutoEventWireup="false"
    CodeFile="SetupTransactionsApprovalStatusChange.aspx.vb" Inherits="SetupTransactionsApprovalStatusChange" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder,
        html body form .hashoo-card textarea.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
        }

        .mt-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .mt-grid-wrap,
        html body form .hashoo-table-wrapper.mt-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.mt-grid,
        html body form table.hashoo-table.mt-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.mt-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.mt-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.mt-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Modify Transaction</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="UpdatePanel91" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtTransactionID.ClientID %>">
                            Transaction ID <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtTransactionID" runat="server" CssClass="hashoo-form-control"
                            ToolTip='Enter Prefix "LID" for Link Detail ID.'
                            placeholder="Enter Transaction ID (Prefix LID for Link Detail ID)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtTransactionID" runat="server" CssClass="hashoo-validation-error"
                            ValidationGroup="SearchValidation" ControlToValidate="txtTransactionID"
                            ErrorMessage="Transaction is required!" Display="Dynamic"
                            SetFocusOnError="true" EnableViewState="False"></asp:RequiredFieldValidator>
                    </div>
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtComments.ClientID %>">
                            Comment <span class="hashoo-text-danger">*</span>
                        </label>
                        <asp:TextBox ID="txtComments" runat="server" CssClass="hashoo-form-control" TextMode="MultiLine"
                            Rows="3" MaxLength="500" placeholder="Enter comment"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtComments" runat="server" CssClass="hashoo-validation-error"
                            ValidationGroup="SaveValidation" ControlToValidate="txtComments"
                            ErrorMessage="Comment is required!" Display="Dynamic"
                            SetFocusOnError="true" EnableViewState="False"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <div class="mt-actions">
                    <asp:UpdatePanel ID="UpdatePanel85" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"
                                ValidationGroup="SearchValidation" CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-table-wrapper mt-grid-wrap hashoo-mb-4">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvForms" runat="server" AutoGenerateColumns="False" GridLines="None"
                                Width="100%" EnableTheming="false"
                                CssClass="hashoo-table table table-hover mt-grid"
                                EmptyDataText="No Data Found!">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" Wrap="true" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID"></asp:BoundField>
                                    <asp:TemplateField HeaderText="Active">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkStatus" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Status_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 1">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved1ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved1_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 2">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved2ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved2_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 3">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved3ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved3_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 4">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved4ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved4_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 5">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved5ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved5_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 6">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved6ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved6_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 7">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved7ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved7_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Closed">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkIsClosedByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Is_Closed") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="mt-actions">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"
                                ValidationGroup="SaveValidation" CssClass="hashoo-btn hashoo-btn-primary"></asp:Button>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
