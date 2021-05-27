<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" 
     CodeFile="SetupDeviationApprovalTreatment.aspx.cs" Inherits="SetupFinacialMatrix" %> 

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Deviation Approval Treatment</p>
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
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 250px">
                ID <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upDeviationApprovalID" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtDeviationApprovalID" runat="server" SkinID="small-textboxNumeric"
                            Enabled="false"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 250px">
                Exceptional Item ID <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upFinancialHeadID" runat="server">
                    <ContentTemplate>
                        <%-- <asp:DropDownList ID="ddlFinancialHeadID" runat="server">
                        </asp:DropDownList>--%>
                        <asp:TextBox ID="txtExceptionalItemID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItem" runat="server" ServiceMethod="GetItemList"
                            TargetControlID="txtExceptionalItemID" CompletionListElementID="AutoCompleteMyElement"
                            CompletionInterval="20" EnableCaching="True" MinimumPrefixLength="0" FirstRowSelected="true"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            UseContextKey="true" CompletionSetCount="20" OnClientItemSelected="IAmSelectedItemDetail"
                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass">
                        </asp:AutoCompleteExtender>
                        <div id="AutoCompleteMyElement">
                        </div>
                        <asp:HiddenField ID="hdnItemID" runat="server" Value="" />
                        <asp:RequiredFieldValidator ID="rfvExceptionalItemID" runat="server" ControlToValidate="txtExceptionalItemID"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">
                Minimum Grade <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upLevel" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlMinimumGradeAbbr" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMinimumGradeAbbr" runat="server" ControlToValidate="ddlMinimumGradeAbbr"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">
                Approver 1 (Level) <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlApprover1FLevel" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlApprover1FLevel" runat="server" ControlToValidate="ddlApprover1FLevel"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">
                Approver 2 (Designation) <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlApprover2Designation" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvApprover2Designation" runat="server" ControlToValidate="ddlApprover2Designation"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save" ></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                        &nbsp;
                        <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvDeviationApprovalTreatment" runat="server" EmptyDataText="No Data Found!"
                AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvDeviationApprovalTreatment_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="Deviation_Approval_ID" />
                    <asp:BoundField HeaderText="Exceptional Item ID" DataField="Exceptional_Item_ID" />
                    <asp:BoundField HeaderText="Exceptional Item Name" DataField="Name" />
                    <asp:BoundField HeaderText="Minimum Grade ID" DataField="Minimum_Grade_ID" />
                    <asp:BoundField HeaderText="Minimum Grade" DataField="Abbreviation" />
                    <asp:BoundField HeaderText="Approver 1" DataField="Approver1_F_Level" HtmlEncode="false" />
                    <asp:BoundField HeaderText="Approver 2" DataField="Approver2_Designation" HtmlEncode="false" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script language="javascript">
        function IAmSelectedItemDetail(source, eventArgs) {
            source._element.value = source._element.value.substring(0, source._element.value.indexOf('--', 0) - 1);
        }
    </script>
</asp:Content>
