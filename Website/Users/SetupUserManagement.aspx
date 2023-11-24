<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="SetupUserManagement.aspx.vb" Inherits="Users_UserManagement" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    User Management
                </p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 155px;">Company
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlCompany" runat="server" DataSourceID="ODSCompanies" DataTextField="CompanyName"
                            DataValueField="CompanyID">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Full Name
                    </td>
                    <td>
                        <asp:TextBox ID="txtFullName" runat="server" Text=""></asp:TextBox>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Account Status
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlAccountStatus" runat="server" AutoPostBack="false">
                            <asp:ListItem Text="All" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Exist" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Exist" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Employee ID
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmployeeID" runat="server" SkinID="small-textboxNumeric" Text=""></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtEmployeeID"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Active
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlActiveStatus" runat="server" Visible="true">
                            <asp:ListItem Selected="True" Text="All" Value=""></asp:ListItem>
                            <asp:ListItem Text="Yes" Value="True"></asp:ListItem>
                            <asp:ListItem Text="No" Value="False"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">User ID
                    </td>
                    <td>
                        <asp:TextBox ID="txtUserID" runat="server" MaxLength="50" Text=""></asp:TextBox>
                    </td>

                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSearch" runat="server" Text="View" />
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:Label ID="lblMessage" runat="server" Text="" ForeColor="Red"></asp:Label><br />
                <asp:ListView ID="ListView1" runat="server" DataKeyNames="Employee_ID" DataSourceID="ODSEmployees">
                    <ItemTemplate>
                        <tr class='<%# IIf(Container.DataItemIndex Mod 2 = 0, "Row-Class", "Alternet-Row-Class")%>'>
                            <td>
                                <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="Edit" CommandArgument='<%# eval("User_ID") %>' />
                            </td>
                            <td>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeleteRecords" CommandArgument='<%# eval("User_ID") %>' OnClientClick="return confirm('Are you sure you want to delete this User?');" />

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
                                <%--<asp:CheckBox ID="IsActiveCheckBox" runat="server" 
                        Checked='<%# Eval("IsActive") %>' Enabled="false" />
                                --%>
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
                                    <table id="itemPlaceholderContainer" runat="server" cellspacing="0" width="100%">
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
                            <td colspan="10">
                                <table width="100%" border="0" class="table">
                                    <tr>
                                        <td width="200px" class="tdRight">User ID:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="User_IDTextBox" runat="server" MaxLength="50" Text='<%# Eval("User_ID") %>' ValidationGroup="editmember" />
                                            <asp:Label ID="lblstatus" runat="server" Text=""></asp:Label>
                                            <asp:RequiredFieldValidator ID="RFUID" runat="server" ControlToValidate="User_IDTextBox"
                                                Display="Dynamic" Text="*" ErrorMessage="Please enter User ID!" ValidationGroup="editmember" />
                                        </td>
                                        <td rowspan="7" valign="top">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:CheckBox ID="ckbExternalLoginAllowed" runat="server" Text="Allow External Access"
                                                Checked='<%# Eval("IsExternalLoginAllowed") %>' ValidationGroup="editmember" />
                                            <%--<asp:CustomValidator ID="cvalip" runat="server" ControlToValidate="ckbExternalLoginAllowed" Display="Dynamic" Text="*"  ErrorMessage="Enter IP Address" ClientValidationFunction="CheckIP"></asp:CustomValidator>--%>
                                            <br />

                                            IP Address:<asp:TextBox ID="txtIPAddress" runat="server" Text='<%# Eval("IPAddress") %>'
                                                MaxLength="47" ValidationGroup="editmember"></asp:TextBox>
                                            <br />
                                            <span style="color: black"><i>(Type comma seperated multiple IPs)</i></span>
                                            <%--<asp:CustomValidator ID="cvalIPAddress" runat="server" ControlToValidate="txtIPAddress" ClientValidationFunction="checkexternallogin"></asp:CustomValidator>--%>
                                        </td>
                                    </tr>
                                    <%--                    <asp:RegularExpressionValidator Id="vldRejex" RunAt="server"  ValidationGroup="editmember" 
ControlToValidate="txtIPAddress"
Display="Dynamic" Text="*" ErrorMessage="Please enter a valid IP Address"
ValidationExpression="^(([01]?\d\d?|2[0-4]\d|25[0-5])\.){3}([01]?\d\d?|25[0-5]|2[0-4]\d)$">
</asp:RegularExpressionValidator>--%>
                                    <%-- <tr>
                    <td class="tdRight">Password:</td>
                    <td><asp:TextBox ID="txtPassword" TextMode="Password" runat="server"  ValidationGroup="editmember" ></asp:TextBox>
                    <asp:RegularExpressionValidator ID="rePwd" runat="server"  ValidationGroup="editmember" ControlToValidate="txtPassword" ValidationExpression="^(?=.{8,20}$)(?=.*[0-9])(?=.*[a-zA-Z]).*" Display="Dynamic" ErrorMessage="New Password must have alpha-numeric characters and minimum 8 letters!" Text="*" />                    
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Confirm Password:</td>
                    <td><asp:TextBox ID="txtConfirmPassword"  TextMode="Password" runat="server"  ValidationGroup="editmember" ></asp:TextBox>
                      <asp:CompareValidator ID="CompareValidatorPWD" runat="server" ControlToCompare="txtPassword"
                                        Text="*" ControlToValidate="txtConfirmPassword" Type="String" Operator="Equal" ErrorMessage="Password and confirm password must match!" ValidationGroup="editmember"></asp:CompareValidator>   
                    </td>
                </tr>
                <tr>
                <td class="tdRight"></td>
                <td class="tdLeft"><span style="color:black"><i>(Leave passwords blank to keep old password)</i></span></td>
                </tr>--%>
                                    <tr>
                                        <td class="tdRight">Email Address:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="EmailTextBox" runat="server" Text='<%# Eval("Email") %>' ValidationGroup="editmember" />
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
                                                Text="Update" ValidationGroup="editmember" OnClientClick="if (Page_ClientValidate('editmember')){return confirm('Do you want to save changes?')}" />
                                            <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" CausesValidation="false"
                                                Text="Cancel" ValidationGroup="editmember" />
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
                    <%--<asp:ControlParameter ControlID="txtEmail" Name="Email" PropertyName="Text" Size="100"
                Type="String" ConvertEmptyStringToNull="false" />--%>
                </SelectParameters>
            </asp:ObjectDataSource>

            <asp:ObjectDataSource ID="ODSCompanies" runat="server" SelectMethod="GetCompanies" TypeName="Modules.Common.BOCompany"></asp:ObjectDataSource>

            <asp:SqlDataSource ID="SDSProfile" runat="server" ConnectionString="<%$ ConnectionStrings:MembershipConnectionString %>"
                SelectCommand="select * aspnet_CustomProfile " DeleteCommand="delete from aspnet_CustomProfile where username=@username">
                <DeleteParameters>
                    <asp:Parameter Name="username" />
                </DeleteParameters>
            </asp:SqlDataSource>
            <%--<asp:CheckBox id="csds" runat="server"/>--%>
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

                    //Watch for when typing is finished in the username field.

                    $("[id$=User_IDTextBox]").typeWatch(typeWatchOptions);

                    //When a user is typing in the username field, we don't want the availability status to show.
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


                //does the AJAX username lookup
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
                        // it is checked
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
                    //alert('unrevoke');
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
</asp:Content>
