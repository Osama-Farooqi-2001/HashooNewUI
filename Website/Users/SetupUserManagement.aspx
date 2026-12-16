<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="SetupUserManagement.aspx.vb" Inherits="Users_UserManagement" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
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

        html body form .hashoo-card input.wf-numeric-input {
            text-align: left !important;
            direction: ltr !important;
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

        html body form .wf-listview-table {
            width: 100% !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form .wf-listview-table .Header-Class th,
        html body form .wf-listview-table th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            white-space: nowrap !important;
        }

        html body form .wf-listview-table td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            color: #212529 !important;
        }

        html body form .wf-listview-table .Alternet-Row-Class td,
        html body form .wf-listview-table tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form .wf-listview-table .selectedrowstyle td {
            background-color: #e9ecef !important;
        }

        .wf-edit-panel {
            background: #f8f9fa;
            border: 1px solid #dee2e6;
            padding: 16px;
            text-align: left !important;
        }

        .wf-edit-panel td {
            text-align: left !important;
            padding: 8px !important;
        }
    </style>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">User Management</h4>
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
                                <label class="hashoo-form-label" for="<%= ddlCompany.ClientID %>">Company</label>
                                <asp:DropDownList ID="ddlCompany" runat="server" DataSourceID="ODSCompanies" DataTextField="CompanyName"
                                    DataValueField="CompanyID" EnableTheming="false" CssClass="hashoo-form-control">
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFullName.ClientID %>">Full Name</label>
                                <asp:TextBox ID="txtFullName" runat="server" Text="" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlAccountStatus.ClientID %>">Account Status</label>
                                <asp:DropDownList ID="ddlAccountStatus" runat="server" AutoPostBack="false" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Text="All" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Exist" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Not Exist" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmployeeID.ClientID %>">Employee ID</label>
                                <asp:TextBox ID="txtEmployeeID" runat="server" SkinID="small-textboxNumeric" Text="" CssClass="hashoo-form-control wf-numeric-input"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtEmployeeID"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlActiveStatus.ClientID %>">Active</label>
                                <asp:DropDownList ID="ddlActiveStatus" runat="server" Visible="true" EnableTheming="false" CssClass="hashoo-form-control">
                                    <asp:ListItem Selected="True" Text="All" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="False"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtUserID.ClientID %>">User ID</label>
                                <asp:TextBox ID="txtUserID" runat="server" MaxLength="50" Text="" CssClass="hashoo-form-control"></asp:TextBox>
                            </div>
                        </div>

                        <div class="wf-actions hashoo-mt-3">
                            <asp:Button ID="btnSearch" runat="server" Text="View" CssClass="hashoo-btn hashoo-btn-primary" />
                        </div>
                    </div>
                </div>

                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <asp:Label ID="lblMessage" runat="server" Text="" CssClass="hashoo-text-danger"></asp:Label>
                        <div class="hashoo-table-wrapper wf-grid-wrap hashoo-mt-2">
                            <asp:ListView ID="ListView1" runat="server" DataKeyNames="Employee_ID" DataSourceID="ODSEmployees">
                                <ItemTemplate>
                                    <tr class='<%# IIf(Container.DataItemIndex Mod 2 = 0, "Row-Class", "Alternet-Row-Class")%>'>
                                        <td>
                                            <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="Edit" CommandArgument='<%# eval("User_ID") %>' CssClass="hashoo-btn hashoo-btn-secondary" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeleteRecords" CommandArgument='<%# eval("User_ID") %>' OnClientClick="return confirm('Are you sure you want to delete this User?');" CssClass="hashoo-btn hashoo-btn-secondary" />
                                        </td>
                                        <td>
                                            <asp:Label ID="Employee_IDLabel" runat="server" Text='<%# Eval("Employee_ID") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="User_IDLabel" runat="server" Text='<%# Eval("User_ID") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="Full_NameLabel" runat="server" Text='<%# String.Concat(Eval("First_Name")," ",Eval("Middle_Name")," ",Eval("Last_Name")).Replace("  "," ") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="EmailLabel" runat="server" Text='<%# Eval("Email") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="IsActiveLabel" runat="server" Text='<%# iif(Eval("IsActive"),"Yes","No") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="Modified_By_IDLabel" runat="server" Text='<%# Eval("Modified_By_ID") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="Modified_DateLabel" runat="server" Text='<%# Eval("Modified_Date") %>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="IsExternalLoginAllowedLabel" runat="server" Text='<%# iif(Eval("IsExternalLoginAllowed"),"Yes","No") %>'></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="IPAddressLabel" runat="server" Text='<%# Eval("IPAddress") %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <table id="Table1" runat="server" class="Empty-Class">
                                        <tr>
                                            <td>
                                                <b>No record Exists for the selected criteria.</b>
                                            </td>
                                        </tr>
                                    </table>
                                </EmptyDataTemplate>
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" cellspacing="0" width="100%" class="wf-listview-table hashoo-table">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th></th>
                                                        <th></th>
                                                        <th id="Th1" runat="server" style="width: 70px">Employee ID
                                                        </th>
                                                        <th id="Th2" runat="server">User ID
                                                        </th>
                                                        <th id="Th6" runat="server">Full Name
                                                        </th>
                                                        <th id="Th29" runat="server">Email
                                                        </th>
                                                        <th id="Th31" runat="server" style="width: 50px">Active
                                                        </th>
                                                        <th id="Th27" runat="server">Modified By
                                                        </th>
                                                        <th id="Th28" runat="server">Modified Date
                                                        </th>
                                                        <th id="Th00" runat="server">Ext. Access
                                                        </th>
                                                        <th id="Th30" runat="server">IP Address
                                                        </th>
                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr id="Tr3" runat="server">
                                            <td id="Td2" runat="server" class="Pager-Class" align="center">
                                                <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListView1" PageSize="20">
                                                    <Fields>
                                                        <asp:NextPreviousPagerField ButtonType="Button" ShowFirstPageButton="True" ShowNextPageButton="False"
                                                            ShowPreviousPageButton="False" />
                                                        <asp:NumericPagerField />
                                                        <asp:NextPreviousPagerField ButtonType="Button" ShowLastPageButton="True" ShowNextPageButton="False"
                                                            ShowPreviousPageButton="False" />
                                                    </Fields>
                                                </asp:DataPager>
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <EditItemTemplate>
                                    <tr class="selectedrowstyle">
                                        <td></td>
                                        <td></td>
                                        <td align="center">
                                            <asp:Label ID="Employee_IDLabel" runat="server" Text='<%# Eval("Employee_ID") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="User_IDLabel" runat="server" Text='<%# Eval("User_ID") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Full_NameLabel" runat="server" Text='<%# String.Concat(Eval("First_Name")," ",Eval("Middle_Name")," ",Eval("Last_Name")).Replace("  "," ") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="EmailLabel" runat="server" Text='<%# Eval("Email") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Eval("IsActive") %>' Enabled="false" />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Modified_By_IDLabel" runat="server" Text='<%# Eval("Modified_By_ID") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="Modified_DateLabel" runat="server" Text='<%# Eval("Modified_Date") %>' />
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="IsExternalLoginAllowedLabel" runat="server" Text='<%# iif(Eval("IsExternalLoginAllowed"),"Yes","No") %>'></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="IPAddressLabel" runat="server" Text='<%# Eval("IPAddress") %>' />
                                        </td>
                                    </tr>
                                    <tr class="Table">
                                        <td colspan="11">
                                            <table width="100%" border="0" class="wf-edit-panel">
                                                <tr>
                                                    <td width="200px" class="tdRight">User ID:
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="User_IDTextBox" runat="server" MaxLength="50" Text='<%# Eval("User_ID") %>' ValidationGroup="editmember" CssClass="hashoo-form-control" />
                                                        <asp:Label ID="lblstatus" runat="server" Text=""></asp:Label>
                                                        <asp:RequiredFieldValidator ID="RFUID" runat="server" ControlToValidate="User_IDTextBox"
                                                            Display="Dynamic" Text="*" ErrorMessage="Please enter User ID!" ValidationGroup="editmember" />
                                                    </td>
                                                    <td rowspan="7" valign="top">
                                                        <asp:CheckBox ID="ckbExternalLoginAllowed" runat="server" Text="Allow External Access"
                                                            Checked='<%# Eval("IsExternalLoginAllowed") %>' ValidationGroup="editmember" />
                                                        <br />
                                                        IP Address:<asp:TextBox ID="txtIPAddress" runat="server" Text='<%# Eval("IPAddress") %>'
                                                            MaxLength="47" ValidationGroup="editmember" CssClass="hashoo-form-control"></asp:TextBox>
                                                        <br />
                                                        <span style="color: black"><i>(Type comma seperated multiple IPs)</i></span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdRight">Email Address:
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="EmailTextBox" runat="server" Text='<%# Eval("Email") %>' ValidationGroup="editmember" CssClass="hashoo-form-control" />
                                                        <asp:RegularExpressionValidator ID="valemail" ControlToValidate="EmailTextBox" Text="*"
                                                            runat="server" Display="Dynamic" ErrorMessage="Enter Valid Email Address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                            ValidationGroup="editmember"></asp:RegularExpressionValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdRight">Active
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="IsActiveCheckBox" runat="server" Checked='<%# Eval("IsActive") %>'
                                                            ValidationGroup="editmember" onchange="unrevoke();" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdRight">Revoke Rights:
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="ckbRevokeRights" runat="server" Checked='false' ValidationGroup="editmember"
                                                            onchange="unrevokestrict();" />
                                                        <span style="color: black; padding-left: 20px"><i>(Remove Role rights of this user)</i></span>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="tdRight">
                                                        <asp:Label ID="lblCompany" runat="server">Company Assignment:</asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="chkCompanyPSL" runat="server" ValidationGroup="editmember" />
                                                        <asp:Label ID="lblCompanyPSL" runat="server"><span style="color: black; padding-left: 1px">PSL</span></asp:Label>
                                                        <asp:CheckBox ID="chkCompanyHHL" runat="server" ValidationGroup="editmember" />
                                                        <asp:Label ID="lblchkCompanyHHL" runat="server"><span style="color: black; padding-left: 1px">HHL</span></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="8" class="footerstyle" align="center">
                                                        <asp:Button ID="UpdateButton" runat="server" CommandName="Update" CommandArgument='<%#  Eval("User_ID") %>'
                                                            Text="Update" ValidationGroup="editmember" CssClass="hashoo-btn hashoo-btn-primary" OnClientClick="if (Page_ClientValidate('editmember')){return confirm('Do you want to save changes?')}" />
                                                        <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" CausesValidation="false"
                                                            Text="Cancel" ValidationGroup="editmember" CssClass="hashoo-btn hashoo-btn-secondary" />
                                                        <asp:ValidationSummary ID="valsum" runat="server" ShowMessageBox="true" ShowSummary="false"
                                                            ValidationGroup="editmember" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </EditItemTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>

                <asp:ObjectDataSource ID="ODSEmployees" runat="server" EnablePaging="True" SelectCountMethod="GetEmployeeAccountsCount"
                    SelectMethod="GetEmployeeAccounts" TypeName="Modules.Common.BOMembership"
                    OldValuesParameterFormatString="original_{0}">
                    <SelectParameters>
                        <asp:Parameter Name="startRowIndex" Type="Int32" DefaultValue="1" />
                        <asp:Parameter Name="maximumRows" Type="Int32" DefaultValue="30" />
                        <asp:ControlParameter ControlID="ddlCompany" Name="CompanyID" PropertyName="SelectedValue"
                            Type="Int32" DefaultValue="1" />
                        <asp:ControlParameter ControlID="txtFullName" Name="FullName" PropertyName="Text"
                            DefaultValue="" Size="255" ConvertEmptyStringToNull="false" Type="String" />
                        <asp:ControlParameter ControlID="txtUserID" Name="User_ID" PropertyName="Text" Size="255"
                            Type="String" ConvertEmptyStringToNull="false" />
                        <asp:ControlParameter ControlID="txtEmployeeID" Name="Employee_ID" PropertyName="Text"
                            Type="String" Size="10" ConvertEmptyStringToNull="true" />
                        <asp:ControlParameter ControlID="ddlAccountStatus" DefaultValue="2" Name="AccountStatus"
                            PropertyName="SelectedValue" Type="Int16" />
                        <asp:Parameter Name="IsActive" Type="Boolean"></asp:Parameter>
                        <asp:Parameter Name="Total" Direction="Output" Type="Int32" DefaultValue="" />
                    </SelectParameters>
                </asp:ObjectDataSource>

                <asp:ObjectDataSource ID="ODSCompanies" runat="server" SelectMethod="GetCompanies" TypeName="Modules.Common.BOCompany"></asp:ObjectDataSource>

                <asp:SqlDataSource ID="SDSProfile" runat="server" ConnectionString="<%$ ConnectionStrings:MembershipConnectionString %>"
                    SelectCommand="select * aspnet_CustomProfile " DeleteCommand="delete from aspnet_CustomProfile where username=@username">
                    <DeleteParameters>
                        <asp:Parameter Name="username" />
                    </DeleteParameters>
                </asp:SqlDataSource>

                <script type="text/javascript" language="javascript">
                    var prm = Sys.WebForms.PageRequestManager.getInstance();
                    prm.add_initializeRequest(InitializeRequest);
                    prm.add_endRequest(EndRequest);
                    function InitializeRequest(sender, args) {
                    }

                    function EndRequest(sender, args) {
                        var typeWatchOptions = {
                            callback: function () { checkUsernameAvailability(); },
                            wait: 750,
                            highlight: true,
                            captureLength: 3
                        }

                        $("[id$=User_IDTextBox]").typeWatch(typeWatchOptions);

                        $("[id$=User_IDTextBox]").keypress(function (e) {

                            var key = e.which;
                            if (e.which != 0) {
                                $("[id$=lblstatus]").text('');
                            }
                            if ($("[id$=User_IDTextBox]").val() == '') {
                                $("[id$=lblstatus]").text('');
                            }

                        });
                    }


                    function checkUsernameAvailability() {
                        $("[id$=lblstatus]").text('Checking availability...');
                        PageMethod("checkusernameavailability", ["strUserName", $("[id$=User_IDTextBox]").val()], AjaxSucceeded, AjaxFailed);

                    }

                    function AjaxSucceeded(result) {
                        if (result.d == 'True')
                            $("[id$=lblstatus]").html('<span class="available" style="display: inline; visibility: visible;">Available</span>');
                        else
                            $("[id$=lblstatus]").html('<span style="color: Red; visibility: visible; display: inline;" class="taken" >Already assigned!</span>');
                    }
                    function AjaxFailed(request, error) {
                        $("[id$=lblstatus]").text('fail: ' + error);
                    }

                    function PageMethod(fn, paramArray, successFn, errorFn) {
                        var pagePath = window.location.pathname;
                        var paramList = '';
                        if (paramArray.length > 0) {
                            for (var i = 0; i < paramArray.length; i += 2) {
                                if (paramList.length > 0) paramList += ',';
                                paramList += '"' + paramArray[i] + '":"' + paramArray[i + 1] + '"';
                            }
                        }
                        paramList = '{' + paramList + '}';
                        $.ajax({
                            type: "POST",
                            url: pagePath + "/" + fn,
                            contentType: "application/json; charset=utf-8",
                            data: paramList,
                            dataType: "json",
                            success: successFn,
                            error: errorFn
                        });
                    }
                    function CheckIP(sender, args) {
                        var ip = $.trim($("[id$=ckbExternalLoginAllowed]").val());
                        if ($("[id$=ckbExternalLoginAllowed]").is(":checked")) {
                        }
                        else {
                            var length = ip.length;
                            if (length == 0) {
                                args.IsValid = false;
                                return;
                            }
                        }
                        args.IsValid = true;
                    }

                    function unrevoke() {
                        $("[id$=ckbRevokeRights]").attr('checked', false);
                    }
                    function unrevokestrict() {
                        if ($("[id$=IsActiveCheckBox]").is(":checked")) {
                            $("[id$=ckbRevokeRights]").attr('checked', false);
                        }

                    }

                </script>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
