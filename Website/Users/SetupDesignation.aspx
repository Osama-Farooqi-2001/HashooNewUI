<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupDesignation.aspx.cs" Inherits="Users_SetupDesignation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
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

        .desig-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .desig-grid-wrap,
        html body form .hashoo-table-wrapper.desig-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.desig-grid,
        html body form table.hashoo-table.desig-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.desig-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.desig-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.desig-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Designation</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <asp:HiddenField ID="hdnF_Code" runat="server"></asp:HiddenField>
                                <label class="hashoo-form-label" for="<%= txtDesignation.ClientID %>">
                                    Designation <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtDesignation" runat="server" MaxLength="500"
                                    CssClass="hashoo-form-control" placeholder="Enter designation"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation"
                                    ValidationGroup="Save" ErrorMessage="Designation is required."
                                    CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="desig-actions">
                            <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save"
                                ValidationGroup="Save" OnClick="btnSubmit_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset"
                                OnClick="btnReset_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper desig-grid-wrap">
                            <asp:GridView ID="GridView1" runat="server" DataKeyNames="F_Code" AutoGenerateColumns="false"
                                EmptyDataText="No Data Found!" AllowPaging="false" AllowSorting="false"
                                AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand" Width="100%"
                                EnableTheming="false" CssClass="hashoo-table table table-hover desig-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="F_Code" HeaderText="F Code" />
                                    <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                    <asp:BoundField DataField="Active" HeaderText="Active" />
                                    <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                                    <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
