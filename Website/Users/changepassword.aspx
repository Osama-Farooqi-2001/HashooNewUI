<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" ViewStateMode="Enabled"
    CodeFile="changepassword.aspx.vb" Inherits="Users_changepassword" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function MinLength(sender, args) {
            args.IsValid = (args.Value.length >= 8);
        }
    </script>

    <%-- MasterPage already wraps BodyContentPlaceHolder in hashoo-main-content.
         Do NOT nest another hashoo-main-content (double margin-left breaks layout). --%>
    <div class="hashoo-container">
            <!-- Page Header -->
            <div class="row hashoo-mb-3">
                <div class="col-12">
                    <h4 class="hashoo-page-title">Change Password</h4>
                    <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
                </div>
            </div>

            <!-- Change Password Form Card -->
            <div class="row hashoo-mb-3">
                <div class="col-lg-8 col-xl-6 mx-auto">
                    <div class="hashoo-card">
                        <div class="hashoo-card-body">

                            <div class="hashoo-alert hashoo-alert-danger" role="alert" id="dvMsg" style="display: none;">
                                <asp:Label ID="lblerror" runat="server"></asp:Label>
                            </div>

                            <div id="divChangePassword" runat="server">
                                <div class="hashoo-mb-4">
                                    <label class="hashoo-form-label">User ID</label>
                                    <asp:Label ID="lblUserName" runat="server" Text="[UserName]"
                                        CssClass="hashoo-form-control readonly" />
                                </div>

                                <div class="hashoo-mb-4">
                                    <label class="hashoo-form-label required" for="<%= txtbxOldPassword.ClientID %>">
                                        Old Password
                                    </label>
                                    <asp:TextBox ID="txtbxOldPassword" runat="server" autocomplete="off" AutoCompleteType="Disabled"
                                        TextMode="Password" CssClass="hashoo-form-control"
                                        placeholder="Enter your current password"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvLName0" runat="server" AutoPostBack="true" ClientIDMode="Static"
                                        ControlToValidate="txtbxOldPassword" ErrorMessage="Old Password is required."
                                        SetFocusOnError="true" CssClass="hashoo-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
                                </div>

                                <div class="hashoo-mb-4">
                                    <label class="hashoo-form-label required" for="<%= txtbxNewPassword.ClientID %>">
                                        New Password
                                    </label>
                                    <asp:TextBox ID="txtbxNewPassword" runat="server" autocomplete="off" AutoCompleteType="Disabled"
                                        CssClass="hashoo-form-control" TextMode="Password"
                                        placeholder="Enter new password"></asp:TextBox>
                                    <small class="hashoo-text-muted" style="margin-top: 5px; font-size: 14px; display: block;">
                                        Password must contain 10 alphanumeric + special characters.
                                    </small>
                                    <asp:RequiredFieldValidator ID="rfvLName1" runat="server" EnableClientScript="true"
                                        ControlToValidate="txtbxNewPassword" ErrorMessage="New Password is required."
                                        SetFocusOnError="true" CssClass="hashoo-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revbxNewPassword" EnableClientScript="true" runat="server"
                                        ControlToValidate="txtbxNewPassword"
                                        ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&])[A-Za-z\d@$!%*#?&]{10,}$"
                                        Display="Dynamic" ErrorMessage="New Password must have 10 alphanumeric + special characters."
                                        CssClass="hashoo-validation-error" Text="" />
                                </div>

                                <div class="hashoo-mb-4">
                                    <label class="hashoo-form-label required" for="<%= txtConfirmPassword.ClientID %>">
                                        Confirm Password
                                    </label>
                                    <asp:TextBox ID="txtConfirmPassword" runat="server" autocomplete="off" AutoCompleteType="Disabled"
                                        CssClass="hashoo-form-control" TextMode="Password"
                                        placeholder="Confirm new password"></asp:TextBox>
                                    <small class="hashoo-text-muted" style="margin-top: 5px; font-size: 14px; display: block;">
                                        Password must contain 10 alphanumeric + special characters.
                                    </small>
                                    <asp:RequiredFieldValidator ID="rfvLName2" runat="server" ControlToValidate="txtConfirmPassword"
                                        EnableClientScript="true" ErrorMessage="Confirmation Password is required."
                                        SetFocusOnError="true" CssClass="hashoo-validation-error" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="compareValidator" runat="server" Display="Dynamic" EnableClientScript="true"
                                        ErrorMessage="New Password and Confirm Password must be same."
                                        ControlToValidate="txtConfirmPassword" ControlToCompare="txtbxNewPassword"
                                        Operator="Equal" CssClass="hashoo-validation-error" Text="" />
                                </div>

                                <div class="hashoo-mb-4">
                                    <label class="hashoo-form-label">Last Password Change</label>
                                    <asp:Label ID="lblModifiedDate" runat="server"
                                        CssClass="hashoo-form-control readonly"></asp:Label>
                                </div>

                                <div class="hashoo-text-center">
                                    <asp:Button ID="btnSave" runat="server" Text="Update Password"
                                        CssClass="hashoo-btn hashoo-btn-primary" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </div>

    <script type="text/javascript">
        (function () {
            var lbl = document.getElementById('<%= lblerror.ClientID %>');
            var box = document.getElementById('dvMsg');
            if (lbl && box && lbl.innerHTML.replace(/\s/g, '').length > 0) {
                box.style.display = 'block';
            }
        })();
    </script>
</asp:Content>
