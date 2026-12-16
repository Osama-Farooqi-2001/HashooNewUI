<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupEmployeeRoles.aspx.vb" Inherits="SetupEmployeeRoles" %>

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

        .wf-search-row {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }

        .wf-search-row .wf-search-field {
            flex: 1 1 180px;
            max-width: 280px;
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
                <h4 class="hashoo-page-title">Setup Role Assignment to User</h4>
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

                        <div style="display: none">
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlModule.ClientID %>">Module</label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlModule" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlUserType.ClientID %>">Type <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlUserType" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control">
                                            <asp:ListItem Text="--Select--" Value="0" />
                                            <asp:ListItem Text="Employee" Value="E" />
                                            <asp:ListItem Text="Supplier" Value="S" />
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-4">
                                <label class="hashoo-form-label" for="<%= ddlRoles.ClientID %>">Roles <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlRoles" runat="server" AutoPostBack="True" EnableTheming="false" CssClass="hashoo-form-control"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div id="Employee" runat="server" visible="false" class="wf-search-row hashoo-mb-3">
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= txtUser.ClientID %>">User ID</label>
                                <asp:TextBox ID="txtUser" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetEmployeeList"
                                    TargetControlID="txtUser" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeID">
                                </asp:AutoCompleteExtender>
                                <div id="Div3">
                                </div>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlDepartment.ClientID %>">Department</label>
                                <asp:DropDownList ID="ddlDepartment" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="wf-search-field">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Property</label>
                                <asp:DropDownList ID="ddlProperty" runat="server" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div>
                                <asp:Button ID="btnSearch" runat="server" ValidationGroup="Val" Text="View" OnClick="btnSearch_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mb-3">
                            <asp:Button AccessKey="V" ID="btnView" runat="server" Visible="false" CssClass="hashoo-btn hashoo-btn-primary" Text="View"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-table-wrapper wf-grid-wrap hashoo-mb-3">
                            <asp:GridView ID="gvEmployee" SkinID="WithOutPaging" runat="server" DataKeyNames="User_ID" EmptyDataText="No data found."
                                AutoGenerateSelectButton="false" AutoGenerateColumns="False"
                                EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <input type="checkbox" id="ChkSelectUsersAll" runat="server" class="ChkAll" onchange="Call(this)" visible="false" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkEmployee" runat="server" Checked='<%# Container.DataItem("Role") %>' UseContextKey="True" CssClass="ChkSingle" onclick="OnselectedValueDisplayintextbox(this)" />
                                            <div style="display: none">
                                                <table>
                                                    <asp:Label ID="ID" Text='<%# Eval("User_ID")%>' runat="server"></asp:Label>
                                                </table>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="User_ID" HeaderText="User ID" ItemStyle-Width="10%"></asp:BoundField>
                                    <asp:BoundField DataField="EMP_NAME" HeaderText="Name" ItemStyle-Width="20%"></asp:BoundField>
                                    <asp:BoundField DataField="Designation" HeaderText="Designation" ItemStyle-Width="25%"></asp:BoundField>
                                    <asp:BoundField DataField="Dep_Name" HeaderText="Department" ItemStyle-Width="25%"></asp:BoundField>
                                    <asp:BoundField DataField="Branch_Name" HeaderText="Property" ItemStyle-Width="45%"></asp:BoundField>
                                </Columns>
                            </asp:GridView>

                            <asp:GridView ID="gvSupplier" SkinID="WithOutPaging" runat="server" DataKeyNames="User_ID" AutoGenerateSelectButton="false"
                                AutoGenerateColumns="False" EnableTheming="false" CssClass="hashoo-table table table-hover wf-grid"
                                HeaderStyle-BackColor="#495057" HeaderStyle-ForeColor="White"
                                AlternatingRowStyle-BackColor="#f8f9fa">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkEmployee" runat="server" Checked='<%# Container.DataItem("Role") %>' UseContextKey="True" onclick="OnselectedValueDisplayintextbox(this)" />
                                            <div style="display: none">
                                                <table>
                                                    <asp:Label ID="ID" Text='<%# Eval("User_ID")%>' runat="server"></asp:Label>
                                                </table>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="User_ID" HeaderText="User ID" ItemStyle-Width="10%"></asp:BoundField>
                                    <asp:BoundField DataField="EMP_NAME" HeaderText="Supplier" ItemStyle-Width="20%"></asp:BoundField>
                                    <asp:BoundField DataField="Address1" HeaderText="Address 1" ItemStyle-Width="25%"></asp:BoundField>
                                    <asp:BoundField DataField="City_Name" HeaderText="City" ItemStyle-Width="25%"></asp:BoundField>
                                    <asp:BoundField DataField="Business_Nature_Name" HeaderText="Supplier Group" ItemStyle-Width="45%"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </div>

                        <div class="wf-actions">
                            <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="hashoo-btn hashoo-btn-primary" Text="Save"></asp:Button>
                            <asp:Button AccessKey="R" ID="btnReset" runat="server" CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset"></asp:Button>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_pageLoaded(PageLoad);
        function PageLoad(sender, args) {
            $(".ChkAll").click(function () {
                $("[id$=chkEmployee]").attr('checked', this.checked);
            });
            $("[id$=chkUserName]").click(function () {
                if ($("[id$=chkEmployee]").length == $("[id$=chkEmployee]:checked").length) {
                    $(".ChkAll").attr("checked", "checked");
                } else {
                    $(".ChkAll").removeAttr("checked");
                }
            });

           <%-- $("#<%=TextBox1.ClientID%>").val("");--%>
        }

        function OnselectedValueDisplayintextbox(s, e) {
            var GetHideValue = $("#<%=TextBox1.ClientID%>").val();

            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                if (GetHideValue != "") {

                    $("#<%=TextBox1.ClientID%>").val(GetHideValue + "," + GetSelectedValue);
                }
                else {
                    $("#<%=TextBox1.ClientID%>").val(GetSelectedValue)

                }
            }
            else {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=TextBox1.ClientID%>").val(RemoveValue)

            }

        }

        function Call(s, e) {
            if (s.checked == true) {
                $("#<%=TextBox2.ClientID%>").val(true)
            }

            else {
                $("#<%=TextBox2.ClientID%>").val(false)
                $("#<%=TextBox1.ClientID%>").val("")
            }

        }

        function SelectedEmployeeID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
        }


    </script>

</asp:Content>
