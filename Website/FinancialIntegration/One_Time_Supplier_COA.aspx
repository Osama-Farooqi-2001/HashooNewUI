<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="One_Time_Supplier_COA.aspx.cs" Inherits="FinancialIntegration_One_Time_Supplier_COA" %>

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
                <h4 class="hashoo-page-title">One Time Supplier Mapping with COA</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlproperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <%-- COA CODE One_Time_COA kept commented as original --%>

                        <div class="wf-actions hashoo-mt-3">
                            <%--  <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" onclick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" onclick="btnReset_Click" />--%>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="hashoo-table-wrapper wf-grid-wrap hashoo-mb-3">
                    <asp:UpdatePanel ID="upgrid" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvOne_Time_COA" runat="server" Width="100%" AutoGenerateColumns="false"
                                OnSelectedIndexChanged="gvOne_Time_COA_SelectedIndexChanged" SkinID="WithOutPaging"
                                DataKeyNames="OneTimeSupplierId" EnableTheming="false"
                                CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField ReadOnly="True" DataField="SupplierName" HeaderText="Supplier Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:TemplateField HeaderText="Supplier ID">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSupplier_ID" Enabled="false" Style="width: 80%;" Text='<%# Eval("OneTimeSupplierId").ToString() %>' runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Supplier COA Code">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtSupplier_COA_Code" Style="width: 50%;" Text='<%# Eval("Supplier_COA_Code").ToString() %>' runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Active">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkActive" runat="server" Checked='<%#Eval("Is_Active") == DBNull.Value ? true : Convert.ToBoolean(Eval("Is_Active"))%>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div class="wf-actions">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSave" runat="server" Text="Save" Visible="false" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
