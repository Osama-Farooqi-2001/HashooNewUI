<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="CreditTerm.aspx.cs" Inherits="Users_CreditTerm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Credit Terms</h4>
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

                        <asp:HiddenField ID="ID" runat="server"></asp:HiddenField>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDays.ClientID %>">Days <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtDays" runat="server" SkinID="small-textboxNumeric" MaxLength="3"
                                    CssClass="hashoo-form-control credit-numeric-input" placeholder="Enter days"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTerm" runat="server" ValidationGroup="Save" ControlToValidate="txtDays"
                                    ErrorMessage="Days is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtDays"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= TextDescription.ClientID %>">Description</label>
                                <asp:TextBox ID="TextDescription" TextMode="MultiLine" runat="server" Rows="3"
                                    CssClass="hashoo-form-control" placeholder="Enter description"></asp:TextBox>
                            </div>
                        </div>

                        <div class="hashoo-text-center">
                            <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save" ValidationGroup="Save"
                                CssClass="hashoo-btn hashoo-btn-primary" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" TabIndex="0" AccessKey="R" runat="server" Text="Reset"
                                CssClass="hashoo-btn hashoo-btn-secondary" CausesValidation="false" OnClick="btnReset_Click" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper credit-grid-wrap">
                            <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="CreditTermID" AutoGenerateColumns="false"
                                EmptyDataText="No Data Found!" runat="server" AllowPaging="false" AllowSorting="false"
                                AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand"
                                EnableTheming="false" CssClass="hashoo-table table table-hover credit-grid"
                                Width="100%" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:BoundField DataField="CreditTermID" HeaderText="ID" />
                                    <asp:BoundField DataField="CreditDays" HeaderText="Days" Visible="true" />
                                    <asp:BoundField DataField="Description" HeaderText="Description" />
                                    <asp:BoundField DataField="Created_By_ID" HeaderText="Created By" />
                                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                                    <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By" />
                                    <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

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

        html body form .hashoo-card input.credit-numeric-input,
        html body form .hashoo-card input.credit-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .credit-grid-wrap,
        html body form .hashoo-table-wrapper.credit-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: visible !important;
            max-height: none !important;
            box-sizing: border-box !important;
        }

        html body form table.credit-grid,
        html body form table.hashoo-table.credit-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.credit-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 6px !important;
            border: none !important;
            white-space: nowrap !important;
        }

        html body form table.credit-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }

        html body form table.credit-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>
</asp:Content>
