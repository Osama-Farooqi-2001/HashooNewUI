<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupRolesRights.aspx.vb" Inherits="SetupRolesRights" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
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
            overflow: auto !important;
            max-height: 300px;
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
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.wf-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Role Rights</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlModule.ClientID %>">Module <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlModule" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlRoles.ClientID %>">Role <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlRoles" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="Save" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView ID="gvRoleRights" SkinID="WithOutPaging" runat="server" AutoGenerateColumns="False"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="Role_Id" HeaderText="Role ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                                    <asp:BoundField DataField="Form_ID" HeaderText="Form ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                                    <asp:BoundField DataField="Form_Name" HeaderText="Form Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                                    <asp:TemplateField HeaderText="View" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkView" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_View") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Prepare" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkPrepareBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Prepare_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkEdit" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Edit") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Delete" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDelete" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Delete") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Verify / Check" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="ckhCheckBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Check_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Change Status" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkChangeStatusBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Change_Status_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve1" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove1By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve1_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve2" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove2By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve2_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve3" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove3By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve3_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve4" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove4By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve4_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve5" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove5By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve5_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve6" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove6By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve6_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve7" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove7By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve7_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve8" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove8By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve8_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve9" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove9By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve9_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve10" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove10By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve10_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve11" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove11By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve11_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve12" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove12By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve12_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approve13" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApprove13By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve13_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Receive" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkReceiveBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Receive_By") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
