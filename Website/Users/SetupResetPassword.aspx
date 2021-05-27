<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupResetPassword.aspx.vb" Inherits="SetupResetPassword" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function MinLength(sender, args) {
            args.IsValid = (args.Value.length >= 8);
        }
    </script>
    <div class="content-header">
        <p>Setup Reset Password</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
                <br />
                <%--<span class="error"> Password must contain 8 alpha numeric characters.  </span>--%>
            </td>
        </tr>
    </table>
    <table class="tbl-content">
        <tr>
            <td class="tdRight">User ID
            </td>
            <td>
                <asp:TextBox ID="txtUserID" runat="server" ></asp:TextBox>
                <asp:AutoCompleteExtender ID="aceUserID" TargetControlID="txtUserID" ServiceMethod="GetList"
                    CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" 
                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                    CompletionSetCount="30" OnClientItemSelected="IAmSelected" runat="server" >
                    </asp:AutoCompleteExtender>
                <asp:RequiredFieldValidator ID="rfvUserID" runat="server"
                    CssClass="error" EnableClientScript="False" ControlToValidate="txtUserID" Display="Dynamic"
                    ErrorMessage="User is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                <div id="AutoCompleteMyElement">
                </div>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" runat="server" Text="Reset Password" OnClick="btnSave_Click" /></td>
        </tr>
    </table>

       <script type="text/javascript">

           function IAmSelected(source, eventArgs) {
               var values = source._element.value.split(' | ');
               var UserID = values[1].trim();
               source._element.value = UserID;
        }
    </script>
</asp:Content>
