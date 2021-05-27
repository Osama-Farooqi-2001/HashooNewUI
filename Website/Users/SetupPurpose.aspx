<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeFile="SetupPurpose.aspx.vb" Inherits="WebInventory_SetupPurpose" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <table id="Table1" cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tdCenter">
                <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                    <ProgressTemplate>
                        <div class="UpdateProgress1" id="Div1">
                            <asp:Image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />
                            Processing...
                        </div>
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td>
                <table class="Table" id="tblSetuppurpose" cellspacing="1" cellpadding="1" width="45%" align="center"
                    border="0">
                    <tr>
                        <td class="tdHeader" colspan="2">Master Purpose Setup</td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 169px">Purpose ID</td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPurposeID" runat="server" CssClass="textBoxRight" Width="80px" MaxLength="5"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revPurposeID" runat="server" CssClass="error" ControlToValidate="txtPurposeID"
                                        Display="Dynamic" ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvPurposeID" runat="server" CssClass="error" ControlToValidate="txtPurposeID"
                                        Display="Dynamic" ErrorMessage="Purpose ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 169px">Purpose Name</td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPurposeName" runat="server" CssClass="textBoxLeft" Width="250px" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator ID="rfvPurposeName" runat="server" ErrorMessage="Purpose Name is required." CssClass="error"
                                        Display="Dynamic" ControlToValidate="txtPurposeName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                                <ContentTemplate>
                                    <asp:ValidationSummary ID="vsSetupPurpose" runat="server" CssClass="error" ShowMessageBox="True"></asp:ValidationSummary>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdCenter" colspan="2" align="center">
                            <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                                    <%--									<asp:button id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="Search"></asp:button>
    &nbsp;
                                    --%>									&nbsp;
                                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center">
                <br />
                <div class="bigscrolldata">
                    <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                        <ContentTemplate>

                            <asp:GridView SkinID="subgrid" ID="GridView1" DataKeyNames="ID" AutoGenerateColumns="true" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server" OnSorting="GridView1_Sorting" Width="60%" AllowPaging="false" AllowSorting="True">
                            </asp:GridView>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </td>
        </tr>
    </table>
</asp:Content>
