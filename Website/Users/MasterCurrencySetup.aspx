<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterCurrencySetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="MasterCurrencySetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <div class="content-header">
        <p>Setup Currency</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <table class="tbl-content" border="0">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

        <tr>
            <td class="tdRight">ID</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtCurrencyID" runat="server" SkinID="small-textboxNumeric" MaxLength="5" ReadOnly="True"></asp:TextBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td></td>
            <td style="width: 450px"></td>
        </tr>
        <tr>
            <td class="tdRight">Currency Name <span class="error">*</span></td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtCurrencyName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCurrencyName" runat="server" ControlToValidate="txtCurrencyName" ValidationGroup="Save" ErrorMessage="Currency Name is required." CssClass="error" Display="Dynamic" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Currency Symbol <span class="error">*</span></td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtSymbol" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSymbol" runat="server" ControlToValidate="txtSymbol" ValidationGroup="Save" ErrorMessage="Currency Symbol is required." CssClass="error" Display="Dynamic" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Country</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlCountry" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry" ErrorMessage="Country Name is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Active</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" Checked="true" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdCenter" colspan="4">
                <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vs" runat="server" CssClass="error" ShowMessageBox="False"></asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table style="float: right; margin-right: 685px;">

        <tr>
            <td class="tdCenter" colspan="2">
                <br>
                <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" Text="Save" CssClass="button"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>


    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:UpdatePanel ID="Ajaxpanel17" runat="server">
            <ContentTemplate>
                <asp:GridView ID="GridView1" runat="server" DataKeyNames="Currency_ID" AutoGenerateColumns="False" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" Width="100%">
                    <Columns>
                        <asp:BoundField HeaderText="ID" DataField="Currency_ID" />
                        <asp:BoundField HeaderText="Currency Name" DataField="Currency_Name" />
                        <asp:BoundField HeaderText="Currency Symbol" DataField="Symbol" />
                        <asp:BoundField HeaderText="Country ID" DataField="Country_ID" />
                        <asp:BoundField HeaderText="Country" DataField="Country_Name" />
                        <asp:BoundField HeaderText="Created By" DataField="Created_By_ID" />
                        <asp:BoundField HeaderText="Created Date" DataField="Created_Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField HeaderText="Modified By" DataField="Modified_By_ID" />
                        <asp:BoundField HeaderText="Modified Date" DataField="Modified_Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField HeaderText="Active" DataField="IsActive" />
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
