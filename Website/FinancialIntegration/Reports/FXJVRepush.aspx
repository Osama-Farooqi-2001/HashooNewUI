<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FXJVRepush.aspx.cs" Inherits="FinancialIntegration_Reports_FxJVRepush" %>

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
                <h4 class="hashoo-page-title">Fx Finance JV Repush</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card hashoo-mb-3">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="LblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlproperty.ClientID %>">Property <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlproperty" runat="server" Enabled="false" EnableTheming="false" CssClass="hashoo-form-control">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>

                            <%--                    From Date kept commented as original --%>

                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtToDate.ClientID %>">To Date <span class="hashoo-text-danger">*</span></label>
                                <div class="wf-date-wrap">
                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                        ReadOnly="false" CssClass="hashoo-form-control"></asp:TextBox>
                                    <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                </div>
                                <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ErrorMessage="To Date is required." ControlToValidate="txtToDate" CssClass="hashoo-text-danger"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnRepush" runat="server" Text="Repush Data" OnClick="btnRepush_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                            <asp:Button ID="btnExportJson" runat="server" Text="Export JSON Request" OnClick="btnExportJson_Click" CssClass="hashoo-btn hashoo-btn-secondary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper wf-grid-wrap">
                            <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:BoundField HeaderText="Log Date" ItemStyle-Wrap="true" DataField="Logdate" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}" />
                                    <asp:BoundField HeaderText="Status Code" ItemStyle-Wrap="true" DataField="Statuscode" />
                                    <asp:BoundField HeaderText="Request Body" ItemStyle-Wrap="true" DataField="Requestbody" HeaderStyle-Wrap="true" />
                                    <asp:BoundField HeaderText="Response Message" ItemStyle-Wrap="true" DataField="Responsemessage" HeaderStyle-Wrap="true" />
                                    <asp:BoundField HeaderText="Last Process" ItemStyle-Wrap="true" DataField="Lastprocess" HeaderStyle-Wrap="true" />
                                    <asp:BoundField HeaderText="Failure Attempt" ItemStyle-Wrap="true" DataField="Failureattempt" />
                                    <asp:BoundField HeaderText="Data Modified" ItemStyle-Wrap="true" DataField="IsDirty" DataFormatString="{0:Yes/No}" />
                                    <asp:BoundField HeaderText="Property Name" ItemStyle-Wrap="true" DataField="Branch_Name" />
                                </Columns>
                                <EmptyDataRowStyle CssClass="emptyrow" />
                                <HeaderStyle CssClass="headerstyle2" />
                                <FooterStyle CssClass="footerstyle"></FooterStyle>
                                <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnExportJson" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
    <script type="text/javascript">

     
    </script>
</asp:Content>
