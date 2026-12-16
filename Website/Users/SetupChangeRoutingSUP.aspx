<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master" CodeFile="SetupChangeRoutingSUP.aspx.cs" Inherits="Users_SetupChangeRoutingSUP" %>

<asp:Content ID="Content6" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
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

        html body form .hashoo-card select.hashoo-form-control {
            display: block !important;
            width: 100% !important;
            appearance: auto !important;
            -webkit-appearance: menulist !important;
            -moz-appearance: menulist !important;
        }

        .cr-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }

        .cr-filter-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .cr-filter-row .cr-filter-field {
            flex: 1 1 200px;
            max-width: 280px;
        }

        .cr-grid-wrap,
        html body form .hashoo-table-wrapper.cr-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
        }

        html body form table.cr-grid,
        html body form table.hashoo-table.cr-grid {
            width: 100% !important;
            max-width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.cr-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form table.cr-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
            color: #212529 !important;
        }

        html body form table.cr-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }
    </style>

    <script type="text/javascript">
        function Check_Click(objRef) {
            var row = objRef.parentNode.parentNode;
            var GridView = row.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                var headerCheckBox = inputList[0];
                var checked = true;
                if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {
                    if (!inputList[i].checked) {
                        checked = false;
                        break;
                    }
                }
            }
            headerCheckBox.checked = checked;
        }

        function checkAll(objRef) {
            var GridView = objRef.parentNode.parentNode.parentNode;
            var inputList = GridView.getElementsByTagName("input");
            for (var i = 0; i < inputList.length; i++) {
                var row = inputList[i].parentNode.parentNode;
                if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                    if (objRef.checked) {
                        inputList[i].checked = true;
                    }
                    else {
                        inputList[i].checked = false;
                    }
                }
            }
        }
    </script>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Change SUP Routing</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                                    <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtSentTo.ClientID %>">
                                    Route To Employee ID <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtSentTo" runat="server" MaxLength="50" CssClass="hashoo-form-control"
                                    placeholder="Search employee ID"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtSentTo" ValidationGroup="Save"
                                    ErrorMessage="Route To User ID is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false">
                                </asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceSentTo" runat="server" ServiceMethod="GetEmployeesList"
                                    TargetControlID="txtSentTo" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedID">
                                </asp:AutoCompleteExtender>
                                <div id="Div3"></div>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlReason.ClientID %>">
                                    Pending Action <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:DropDownList ID="ddlReason" runat="server" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvddlReason" runat="server" ControlToValidate="ddlReason" ValidationGroup="Save"
                                    ErrorMessage="Reason is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-12">
                                <label class="hashoo-form-label" for="<%= txtRoutingComments.ClientID %>">
                                    Justification <span class="hashoo-text-danger">*</span>
                                </label>
                                <asp:TextBox ID="txtRoutingComments" runat="server" TextMode="MultiLine" Rows="2"
                                    CssClass="hashoo-form-control" placeholder="Enter justification"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtRoutingComments" runat="server" ControlToValidate="txtRoutingComments" ValidationGroup="Save"
                                    ErrorMessage="Comment is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="cr-filter-row hashoo-mb-4">
                            <div class="cr-filter-field">
                                <label class="hashoo-form-label" for="<%= txtLastSentTo.ClientID %>">Last Sent To Employee ID</label>
                                <asp:TextBox ID="txtLastSentTo" runat="server" CssClass="hashoo-form-control"
                                    placeholder="Search last sent to"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceLastSentTo" runat="server" ServiceMethod="GetEmployeesList"
                                    TargetControlID="txtLastSentTo" CompletionListElementID="Div4" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedLastSentToID">
                                </asp:AutoCompleteExtender>
                                <div id="Div4"></div>
                            </div>
                            <div class="cr-filter-field">
                                <label class="hashoo-form-label" for="<%= txtTransactionID.ClientID %>">SUP ID</label>
                                <asp:TextBox ID="txtTransactionID" runat="server" MaxLength="50" CssClass="hashoo-form-control"
                                    placeholder="Enter SUP ID"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                        </div>

                        <div class="cr-actions">
                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" ValidationGroup="Save"
                                CssClass="hashoo-btn hashoo-btn-primary" />
                            <asp:Button ID="btnReset" runat="server" OnClick="btnReset_Click" Text="Reset"
                                CssClass="hashoo-btn hashoo-btn-secondary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper cr-grid-wrap">
                            <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                                ShowHeaderWhenEmpty="False" ShowFooter="False" AutoGenerateColumns="False"
                                EnableTheming="false" CssClass="hashoo-table table table-hover cr-grid" GridLines="None">
                                <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="checkAll" runat="server" onclick="checkAll(this);" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CheckBox1" runat="server" onclick="Check_Click(this)" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SUP ID">
                                        <ItemTemplate>
                                            <asp:Literal ID="litSUP_ID" runat="server" Visible="false" Text='<%# Eval("SUP_ID") %>'></asp:Literal>
                                            <a href='<%# "=Edit&SentTo="+ User.Identity.Name +"&SUPID=" + DataBinder.Eval(Container.DataItem,"SUPID").ToString() %>'
                                                onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "SUP_ID").ToString() %>);" target="_blank">
                                                <%# DataBinder.Eval(Container.DataItem, "SUP_ID").ToString()%>
                                            </a>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="SUP Date">
                                        <ItemTemplate>
                                            <asp:Literal ID="litSUP_DATE" runat="server" Text='<%# Eval("SUP_DATE", "{0:dd/MM/yyyy}") %>'> </asp:Literal>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Last Sent To Employee ID">
                                        <ItemTemplate>
                                            <asp:Literal ID="litSent_To" runat="server" Text='<%# Eval("LastSentTo") %>'></asp:Literal>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Pending Action">
                                        <ItemTemplate>
                                            <asp:Literal ID="litEReasonName" runat="server" Text='<%# Eval("Reason_Name") %>'></asp:Literal>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Employee Name">
                                        <ItemTemplate>
                                            <asp:Literal ID="litESent_To" runat="server" Text='<%# Eval("Sent_To") %>'></asp:Literal>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataRowStyle CssClass="emptyrow" />
                                <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">
        function SelectedID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSentTo.ClientID%>").val(name[0].trim())
        }

        function SelectedLastSentToID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtLastSentTo.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>
