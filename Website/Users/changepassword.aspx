<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" ViewStateMode="Enabled"
    CodeFile="changepassword.aspx.vb" Inherits="Users_changepassword" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function MinLength(sender, args) {
            args.IsValid = (args.Value.length >= 8);
        }
    </script>
    <div class="content-header">
        <p>Change Password</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
                <br />
                <%--<span class="error"> Password must contain 8 alpha numeric characters.  </span>--%>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblerror" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <div id="divChangePassword" runat="server">


        <table class="tbl-content">
            <tr>
                <td class="tdRight">User ID
                </td>
                <td>
                    <asp:Label ID="lblUserName" runat="server" Text="[UserName]" Style="background-color: #d9d5d5;" />
                </td>
            </tr>
            <tr>
                <td class="tdRight">Old Password <span class="error">*</span>
                </td>
                <td>
                    <asp:TextBox ID="txtbxOldPassword" runat="server" autocomplete="off" AutoCompleteType="Disabled" Height="28px" TextMode="Password" CssClass="textBoxLeft"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLName0" runat="server" AutoPostBack="true" ClientIDMode="Static" ControlToValidate="txtbxOldPassword"
                        ErrorMessage="Old Password is required." SetFocusOnError="true"></asp:RequiredFieldValidator>
                </td>

            </tr>
            <tr>
                <td class="tdRight">New Password <span class="error">*</span>
                </td>
                <td>
                    <asp:TextBox ID="txtbxNewPassword" runat="server" autocomplete="off" Height="28px" AutoCompleteType="Disabled" CssClass="textBoxLeft"
                        TextMode="Password"></asp:TextBox>
                    <span class="error">Password must contain 10 alphanumeric + special characters.  </span>
                    <asp:RequiredFieldValidator ID="rfvLName1" runat="server" EnableClientScript="true" ControlToValidate="txtbxNewPassword"
                        ErrorMessage="New Password is required." SetFocusOnError="true"></asp:RequiredFieldValidator>
         <%--           <asp:RegularExpressionValidator ID="revbxNewPassword" EnableClientScript="true" runat="server" ControlToValidate="txtbxNewPassword"
                        ValidationExpression="^(?=.*[a-z])(?=.*\d)[A-Za-z\d$@$!%*~?&_!^|]{8,}" Display="Dynamic"
                        ErrorMessage="New Password must have 10 characters!"
                        Text=" " />--%>

                         <asp:RegularExpressionValidator ID="revbxNewPassword" EnableClientScript="true" runat="server" ControlToValidate="txtbxNewPassword"
                        ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{10,}$" Display="Dynamic"
                        ErrorMessage="New Password must have 10 alphanumeric + special characters."
                        Text=" " />
                </td>
            </tr>
            <tr>
                <td class="tdRight">Confirm Password <span class="error">*</span>
                </td>
                <td>
                    <asp:TextBox ID="txtConfirmPassword" runat="server" autocomplete="off" Height="28px" AutoCompleteType="Disabled" CssClass="textBoxLeft"
                        TextMode="Password"></asp:TextBox>
                    <span class="error">Password must contain 10 alphanumeric + special characters.  </span>
                    <%--<asp:CustomValidator ID="CustomValidator1" runat="server" Display="Dynamic" ControlToValidate="txtConfirmPassword"
                    ErrorMessage="Minimum 8 characters required!" ClientValidationFunction="MinLength"
                    Text=""></asp:CustomValidator>--%>
                    <%--<asp:RegularExpressionValidator ID="rePwd" runat="server" ControlToValidate="txtConfirmPassword"
                    ValidationExpression="^(?=.{8,20}$)(?=.*[0-9])(?=.*[a-zA-Z]).{10,10}$" Display="Dynamic"
                    ErrorMessage="New Password must have alpha-numeric characters and minimum 8 letters!"
                    Text=" " />--%>
                    <asp:RequiredFieldValidator ID="rfvLName2" runat="server" ControlToValidate="txtConfirmPassword" EnableClientScript="true"
                        ErrorMessage="Confirmation Password is required." SetFocusOnError="true"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="compareValidator" runat="server" Display="Dynamic" EnableClientScript="true" ErrorMessage="New Password and Confirm Password must be same."
                        ControlToValidate="txtConfirmPassword" ControlToCompare="txtbxNewPassword" Operator="Equal"
                        Text="" />
                </td>
                <td class="tdRight">Last Password Change
                </td>
                <td>
                    <asp:Label ID="lblModifiedDate" runat="server" Style="background-color: #d9d5d5;"></asp:Label>
                </td>
            </tr>
        </table>
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td align="center">
                    <asp:Button ID="btnSave" runat="server" Text="Update" OnClick="btnSave_Click" /></td>
            </tr>
        </table>
    </div>   
</asp:Content>
