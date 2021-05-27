<%@ Page Language="vb" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="IssueRef.aspx.vb" Inherits="WebInventory_IssueRef" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtDeliveryReport" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Delivery Note</p>
            </div>
            <asp:Label ID="lblError" runat="server" CssClass="Error"></asp:Label>
            <table class="tbl-content">
                <tr>
                    <td class="tdRight">Issue Ref. No.</td>
                    <td class="tdLeft" valign="middle">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <%--									<asp:dropdownlist id="ddlIssueRef" runat="server" CssClass="select" AutoPostBack=true ></asp:dropdownlist>
									<asp:requiredfieldvalidator id="rfvIssueRef" runat="server" CssClass="error" ErrorMessage="Issue Ref. is required."
											 ControlToValidate="ddlIssueRef" EnableClientScript="False" Enabled="False">*</asp:requiredfieldvalidator>&nbsp;&nbsp;&nbsp;
                                --%>
                                <asp:TextBox ID="txtIssueRef" runat="server" SkinID="small-textbox"></asp:TextBox>&nbsp;<asp:Button ID="btnAdd" runat="server" CssClass="button" Text="Add"></asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <%--        						<asp:UpdatePanel ID="Ajaxpanel6" runat="server">			<ContentTemplate>
										
								</ContentTemplate></asp:UpdatePanel> --%>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Selected Issue Ref. No.</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:ListBox ID="lstIssueRef" runat="server" Rows="3" Style="width: 150px;"></asp:ListBox>
                                <asp:RequiredFieldValidator ID="rfvSelectedIssueRef" runat="server" CssClass="error" EnableClientScript="False"
                                    ControlToValidate="lstIssueRef"  ErrorMessage="Issue Ref. is not selected.">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2" height="10">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsIssueRef" runat="server" CssClass="error" ShowSummary="false" Height="25px" Width="234px" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnSearch" AccessKey="V" runat="server" Text="View"></asp:Button>&nbsp;
									<asp:Button ID="btnReset" AccessKey="R" runat="server" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
