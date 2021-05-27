<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="SetupFinacialMatrix.aspx.cs" Inherits="SetupFinacialMatrix" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Financial Matrix</p>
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
                <asp:UpdatePanel ID="upFinancialMatrixID" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtFinancialMatrixID" runat="server" SkinID="small-textboxNumeric" Enabled="false"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight" style="width: 250px">
                Financial Head <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upFinancialHeadID" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlFinancialHeadID" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvFinancialHeadID" runat="server" ControlToValidate="ddlFinancialHeadID"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">
                Level <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upLevel" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlLevel" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvLevel" runat="server" ControlToValidate="ddlLevel"
                            SetFocusOnError="true" Enabled="true" InitialValue="" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">
                Limit Amount <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upLimitAmount" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtLimitAmount" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftbLimitAmount" runat="server" TargetControlID="txtLimitAmount"
                            ValidChars="1234567890.">
                        </asp:FilteredTextBoxExtender>
                        <asp:RequiredFieldValidator ID="rfvLimitAmount" runat="server" ControlToValidate="txtLimitAmount"
                            SetFocusOnError="true" Enabled="true" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvFinacialMatrix" runat="server" EmptyDataText="No Data Found!"
                AutoGenerateSelectButton="True" OnSelectedIndexChanged="gvFinacialMatrix_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField HeaderText="ID" DataField="Financial_Matrix_ID" />
                    <asp:BoundField HeaderText="Financial Head ID" DataField="Financial_Head_ID" />
                    <asp:BoundField HeaderText="Financial Head" DataField="Financial_Head" />
                    <asp:BoundField HeaderText="Level" DataField="F_Level" />
                    <asp:BoundField HeaderText="Limit Amount" DataField="Limit_Amount" DataFormatString="{0:###,###.##}" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
