<%@ Page Language="VB" MasterPageFile="../MasterPage.master" AutoEventWireup="false"
    CodeFile="SetupTransactionsApprovalStatusChange.aspx.vb" Inherits="SetupTransactionsApprovalStatusChange" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Modify Transaction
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
            <td class="tdCenter" colspan="4">
                <asp:UpdatePanel ID="UpdatePanel91" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Transaction ID <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:TextBox ID="txtTransactionID" runat="server" CssClass="textBoxLeft"
                    ToolTip='Enter Prefix "LID" for Link Detail ID.'></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxtTransactionID" runat="server" CssClass="error" ValidationGroup="SearchValidation"
                    ControlToValidate="txtTransactionID" ErrorMessage="Transaction is required!" Display="Dynamic"
                    SetFocusOnError="true" EnableViewState="False"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 150px;">Comment <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:TextBox ID="txtComments" runat="server" Style="height: 32px; width: 100%;" CssClass="textBoxLeft" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvtxtComments" runat="server" CssClass="error" ValidationGroup="SaveValidation"
                    ControlToValidate="txtComments" ErrorMessage="Comment is required!" Display="Dynamic"
                    SetFocusOnError="true" EnableViewState="False"></asp:RequiredFieldValidator>
            </td>
            <td>&nbsp;&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2" class="tdCenter"></td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel85" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSearch" runat="server" CssClass="button" Text="Search" OnClick="btnSearch_Click" ValidationGroup="SearchValidation"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div style="clear: both">
    </div>
    <br />
    <div class="bigscroll">
        <table align="center" width="100%" class="Table2">
            <tr>
                <td class="tdCenter">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvForms" runat="server" AutoGenerateColumns="False" GridLines="None"
                                ForeColor="#333333" CellPadding="4" Width="100%">
                                <HeaderStyle Wrap="true" />
                                <Columns>
                                    <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID"></asp:BoundField>
                                    <asp:TemplateField HeaderText="Active">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkStatus" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Status_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 1">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved1ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved1_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 2">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved2ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved2_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 3">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved3ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved3_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 4">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved4ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved4_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 5">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved5ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved5_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 6">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved6ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved6_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Approval 7">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproved7ByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Approved7_By_ID") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Closed">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkIsClosedByID" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Is_Closed") %>'></asp:CheckBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <table cellpadding="0" cellspacing="0" width="100%">
            <tr>
                <td align="center">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" OnClick="btnSave_Click" ValidationGroup="SaveValidation"></asp:Button>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
