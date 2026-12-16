<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="InventoryMonthlyClosing.aspx.cs" Inherits="Inventory_Transactions_InventoryMonthlyClosing" %>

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
            align-items: center;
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

        .wf-date-wrap {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .wf-date-wrap img {
            cursor: pointer;
            flex-shrink: 0;
        }

        .wf-grid-wrap,
        html body form .hashoo-table-wrapper.wf-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow: auto !important;
            max-height: 290px;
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
                <h4 class="hashoo-page-title">Stock Closing Month</h4>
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
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= ddlproperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlproperty" runat="server" Enabled="false" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvProperty" ControlToValidate="ddlproperty" ErrorMessage="Property is required." Display="Dynamic" ValidationGroup="Save" CssClass="hashoo-text-danger" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= ddlStore.ClientID %>">Store <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlStore" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvddlStore" ControlToValidate="ddlStore" ErrorMessage="Store is required." Display="Dynamic" ValidationGroup="Save" CssClass="hashoo-text-danger" runat="server"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label" for="<%= txtClosingDate.ClientID %>">Closing Date <span class="hashoo-text-danger">*</span></label>
                                <div class="wf-date-wrap">
                                    <asp:TextBox ID="txtClosingDate" runat="server" SkinID="small-textbox" MaxLength="10" CssClass="hashoo-form-control"></asp:TextBox>
                                    <asp:Image ID="imgClosingDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                </div>
                                <ajaxToolkit:CalendarExtender ID="ceClosingDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtClosingDate" Format="dd/MM/yyyy" PopupButtonID="imgClosingDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RequiredFieldValidator ID="rfvClosingDate" ControlToValidate="txtClosingDate" ErrorMessage="Closing Date is required." Display="Dynamic" ValidationGroup="Save" CssClass="hashoo-text-danger" runat="server"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-3">
                                <label class="hashoo-form-label">Close</label>
                                <div class="wf-switch">
                                    <asp:CheckBox ID="chkClose" Checked="true" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnView" runat="server" Text="View Pending Transaction" OnClick="btnView_Click" ValidationGroup="Save" CssClass="hashoo-btn hashoo-btn-primary" />
                                    <asp:Button ID="btnUpdateDateTime" runat="server" Text="Update Date &amp; Time" ValidationGroup="Save" OnClick="btnUpdateDateTime_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                                    <asp:Button ID="btnSave" runat="server" Text="Month Close" Visible="false" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                                    <asp:ImageButton ID="btnExcel" runat="server" ValidationGroup="Save" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                        Width="90px" Height="23px" OnClick="btnExcel_Click" ToolTip="Excel" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView ID="gvmonthlyClosing" SkinID="WithOutPaging" runat="server" AllowPaging="false" DataKeyNames="Transaction_ID"
                                AutoGenerateColumns="False" EmptyDataText="No Data Found!"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField DataField="Property" HeaderText="Property" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="Type" HeaderText="Transaction Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <%--<asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />--%>
                                    <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Transaction ID">
                                        <ItemTemplate>
                                            <a href='<%# DataBinder.Eval(Container.DataItem,"Link") %>'
                                                onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                                target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                            </a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="TransDate" HeaderText="Transaction Date" DataFormatString="{0:dd/MM/yyyy}" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <asp:BoundField DataField="Supplier_Department" HeaderText="Supplier / Department" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HtmlEncode="false" />
                                    <asp:BoundField DataField="Store" HeaderText="Store" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                                </Columns>
                            </asp:GridView>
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
