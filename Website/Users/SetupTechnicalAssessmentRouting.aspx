<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false"
    CodeFile="SetupTechnicalAssessmentRouting.aspx.vb" Inherits="SetupResetPassword" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function MinLength(sender, args) {
            args.IsValid = (args.Value.length >= 8);
        }
    </script>
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Setup Technical Assessment Routing</p>
            </div>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                   
                    <td class="req-msg" x align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
                <tr>
                     <td colspan="10">
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
               
                <tr>
                    <td class="tdRight">Item ID
                    </td>
                    <td>
                        <%--<asp:TextBox ID="txtItemID" runat="server"></asp:TextBox>--%>
                        <%--<asp:AutoCompleteExtender ID="acetxtItemID" TargetControlID="txtItemID" ServiceMethod="GetListItemID"
                            CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" OnClientItemSelected="GetItemID" runat="server">
                        </asp:AutoCompleteExtender>
                        <asp:RequiredFieldValidator ID="rfvtxtItemID" runat="server" ValidationGroup="Save" 
                            CssClass="error"  ControlToValidate="txtItemID" Display="Dynamic"
                            ErrorMessage="Item is required." EnableViewState="False" ></asp:RequiredFieldValidator>
                        <div id="AutoCompleteMyElement2">
                        </div>--%>
                        <asp:DropDownList ID="ddlItemID" runat="server" ></asp:DropDownList >
                        <asp:RequiredFieldValidator ID="rfvddlItemID" runat="server" ValidationGroup="Save" 
                            CssClass="error"  ControlToValidate="ddlItemID" Display="Dynamic"
                            ErrorMessage="Item is required." EnableViewState="False" ></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">User ID
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUserID" runat="server" ></asp:DropDownList >
                        <asp:RequiredFieldValidator ID="rfvUserID" runat="server"
                            CssClass="error"  ControlToValidate="ddlUserID" ValidationGroup="Save"  Display="Dynamic"
                            ErrorMessage="User is required." EnableViewState="False" ></asp:RequiredFieldValidator>
                        
                    </td>

                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" runat="server"  ValidationGroup="Save"  Text="Save" OnClick="btnSave_Click"  />
                        <asp:Button ID="btnReset" runat="server" CausesValidation="false" Text="Reset" OnClick="btnReset_Click"  />
                    </td>
                </tr>
            </table>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" AutoGenerateSelectButton="true"
                    AutoGenerateColumns="False" EmptyDataText="No Data Found!" >
                    <Columns>
                        <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                        <asp:BoundField HeaderText="Item Name" DataField="Name" />
                        <asp:BoundField HeaderText="User ID" DataField="User_ID" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Employee Name" DataField="Employee_Name" NullDisplayText=" " />
                    </Columns>
                </asp:GridView>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function IAmSelected(source, eventArgs) {
            var values = source._element.value.split(' | ');
            var UserID = values[1].trim();
            source._element.value = UserID;
        }
        function GetItemID(source, eventArgs) {
            var values = source._element.value.split(' | ');
            var ItemID = values[0].trim();
            source._element.value = ItemID;
        }
    </script>
</asp:Content>
