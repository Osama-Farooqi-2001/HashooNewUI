<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupResetPassword.aspx.vb" Inherits="SetupResetPassword" %>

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

        .wf-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 10px;
        }
    </style>

    <script type="text/javascript">
        function MinLength(sender, args) {
            args.IsValid = (args.Value.length >= 8);
        }
    </script>

    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Reset Password</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <div class="hashoo-card">
            <div class="hashoo-card-body">
                <div class="row hashoo-mb-4">
                    <div class="col-md-6">
                        <label class="hashoo-form-label" for="<%= txtUserID.ClientID %>">User ID</label>
                        <asp:TextBox ID="txtUserID" runat="server" CssClass="hashoo-form-control"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceUserID" TargetControlID="txtUserID" ServiceMethod="GetList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" OnClientItemSelected="IAmSelected" runat="server">
                        </asp:AutoCompleteExtender>
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server"
                            CssClass="hashoo-text-danger" EnableClientScript="False" ControlToValidate="txtUserID" Display="Dynamic"
                            ErrorMessage="User is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                        <div id="AutoCompleteMyElement">
                        </div>
                    </div>
                </div>

                <div class="wf-actions hashoo-mt-3">
                    <asp:Button ID="btnSave" runat="server" Text="Reset Password" OnClick="btnSave_Click" CssClass="hashoo-btn hashoo-btn-primary" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function IAmSelected(source, eventArgs) {
            var values = source._element.value.split(' | ');
            var UserID = values[1].trim();
            source._element.value = UserID;
        }
    </script>
</asp:Content>
