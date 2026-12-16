<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupGeneralTerms.aspx.cs" Inherits="Users_SetupGeneralTerms" %>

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

        .hashoo-card .chzn-container,
        .hashoo-container .chzn-container {
            display: none !important;
        }

        .wf-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .wf-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .wf-switch input[type="checkbox"] {
            width: 42px !important;
            height: 22px !important;
            appearance: none !important;
            -webkit-appearance: none !important;
            background: #ced4da;
            border-radius: 999px;
            position: relative;
            cursor: pointer;
            transition: background 0.35s ease;
            outline: none;
            margin: 0;
            flex-shrink: 0;
        }

        .wf-switch input[type="checkbox"]::after {
            content: "";
            position: absolute;
            top: 2px;
            left: 2px;
            width: 18px;
            height: 18px;
            border-radius: 50%;
            background: #fff;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.25);
            transition: transform 0.35s ease;
        }

        .wf-switch input[type="checkbox"]:checked {
            background: #198754;
        }

        .wf-switch input[type="checkbox"]:checked::after {
            transform: translateX(20px);
        }

        .wf-grid-wrap,
        html body form .hashoo-table-wrapper.wf-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.wf-grid,
        html body form table.hashoo-table.wf-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.wf-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.wf-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            color: #212529 !important;
        }

        html body form table.wf-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup PO General Terms</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <asp:HiddenField ID="ID" runat="server"></asp:HiddenField>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtTerm.ClientID %>">Terms <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtTerm" runat="server" TextMode="MultiLine" Rows="3" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTerm" runat="server" ValidationGroup="Save" ControlToValidate="txtTerm"
                                    ErrorMessage="Term is required." CssClass="hashoo-text-danger" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= TextDescription.ClientID %>">Description</label>
                                <asp:TextBox ID="TextDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Default</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkbx_Default" runat="server" Checked="false" />
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">Active</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                </div>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save" ValidationGroup="Save"
                                OnClick="btnSubmit_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset"
                                OnClick="btnReset_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="GeneralTermID" AutoGenerateColumns="false"
                                EmptyDataText="No Data Found!" runat="server"
                                AllowPaging="false" AllowSorting="false" AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <%--  <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                                    <asp:BoundField DataField="GeneralTermID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                    <asp:BoundField DataField="Terms" HeaderText="Terms" Visible="true" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:BoundField DataField="Is_Default" HeaderText="Default" />
                                    <asp:BoundField DataField="Isactive" HeaderText="Active" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
