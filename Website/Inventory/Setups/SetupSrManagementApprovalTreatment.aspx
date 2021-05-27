<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SetupSrManagementApprovalTreatment.aspx.cs" Inherits="SetupSrManagementApprovalTreatment" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Sr.Management Approval Treatment</p>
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
                        <asp:TextBox ID="txtSrManagementID" runat="server" SkinID="small-textboxNumeric"
                            Enabled="false"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        
        <tr>
            <td class="tdRight">
                Functional Title <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlFunctionalTitle" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvFunctionalTitle" runat="server" ControlToValidate="ddlFunctionalTitle"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
                <td class="tdRight">
                 Approver Functional Title <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlApproverFunctionalTitle" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvApproverFunctionalTitle" runat="server" ControlToValidate="ddlApproverFunctionalTitle"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" onclick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" onclick="btnReset_Click" />
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvDeviationApprovalTreatment" runat="server" EmptyDataText="No Data Found!"
                AutoGenerateSelectButton="True" onselectedindexchanged="gvDeviationApprovalTreatment_SelectedIndexChanged" 
                >
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="ID" />
                    <asp:BoundField HeaderText="Functional Title" DataField="Order_For_Designation" HtmlEncode="false" />
                    <asp:BoundField HeaderText=" Approver Functional Title" DataField="Approver_Designation"  HtmlEncode="false"  />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
