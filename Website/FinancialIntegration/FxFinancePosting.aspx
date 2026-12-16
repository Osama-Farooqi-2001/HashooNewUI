<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FxFinancePosting.aspx.cs" Inherits="FinancialIntegration_FxFinancePosting" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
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

        .wf-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
            align-items: flex-end;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Post JVs</h4>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-text-center hashoo-mb-3">
                    <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="row hashoo-mb-4">
                    <div class="col-md-4">
                        <label class="hashoo-form-label">Company</label>
                        <div class="hashoo-form-control" style="background: #e9ecef;">
                            <asp:Label ID="txtCompany" runat="server"></asp:Label>
                        </div>
                        <asp:Label ID="txtCompanyid" Visible="false" runat="server"></asp:Label>
                        <asp:TextBox ID="PropertyId" Visible="false" runat="server" />
                    </div>
                    <div class="col-md-4">
                        <label class="hashoo-form-label" for="<%= ddlproperty.ClientID %>">Property</label>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-md-4">
                        <label class="hashoo-form-label">&nbsp;</label>
                        <div>
                            <asp:Button ID="btnPostFxFinance" runat="server" Text="Post JVs" OnClick="btnPostFxFinance_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                        </div>
                    </div>
                </div>

                <%--            <asp:Button ID="btnUnPostFXFinance" runat="server" Text="Un-Post JVs" Visible="false" OnClick="btnUnPostFXFinance_Click" />--%>
            </div>
        </div>
    </div>
</asp:Content>
