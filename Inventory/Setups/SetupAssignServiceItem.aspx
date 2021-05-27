<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" CodeFile="SetupAssignServiceItem.aspx.vb" Inherits="WebInventory_SetupAssignServiceItem" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
    <div class="content-header">
        <p>Assign Service Item Setup</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with <span class="error">*</span> are mandatory</span>
            </td>
        </tr>
    </table>

    <table class="tbl-content">

        <tr>
            <td class="tdRight">Assign ID</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtAssignID" runat="server" SkinID="small-textbox" MaxLength="5" ReadOnly="true"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revAssignID" runat="server" CssClass="error" ControlToValidate="txtAssignID"
                            ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvAssignID" runat="server" CssClass="error" ControlToValidate="txtAssignID"
                            ErrorMessage="Assign ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Service</td>
            <td>
                <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList CssClass="select" ID="ddlService" runat="server"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvService" runat="server" ErrorMessage="Service is required." CssClass="error"
                            ControlToValidate="ddlService" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Item Category</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList CssClass="select" ID="ddlItemCategory" runat="server" AutoPostBack="True"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvItemCategory" runat="server" ErrorMessage="Item Category is required." CssClass="error"
                            ControlToValidate="ddlItemCategory" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">Item</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                    <ContentTemplate>
                        <asp:ListBox ID="lstBoxItem" runat="server" CssClass="select" Rows="3" Width="150px"></asp:ListBox>
                        <asp:RequiredFieldValidator ID="rfvItem" runat="server" ErrorMessage="Item is required." CssClass="error"
                            ControlToValidate="lstBoxItem" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Is Primary</td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsPrimary" runat="server" CssClass="checkbox" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdCenter" colspan="2">
                <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vsSetup" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>

    </table>
    <table style="float: right; margin-right: 15px;">
        <tr>
            <td>
                <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
            </td>
        </tr>
    </table>
    <table style="margin-left: 15px;">
        <tr>
            <td class="tdRight">Service</td>
            <td>
                <asp:DropDownList ID="ddlServiceFind" runat="server"></asp:DropDownList>
                <asp:Button ID="btnFind" AccessKey="F" runat="server" Text="Find" OnClick="btnFind_Click" Style="position: relative; top: 2px; right: 7px;"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView SkinID="subgrid" ID="GridView1" runat="server" DataKeyNames="Assign_ID" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" Width="100%" AllowPaging="False">
            <Columns>
                <asp:BoundField HeaderText="ID" DataField="Assign_ID" />
                <asp:BoundField HeaderText="Service ID" DataField="Service_ID" />
                <asp:BoundField HeaderText="Category ID" DataField="Category_ID" />
                <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                <asp:BoundField HeaderText="Item Name" DataField="Name" />
                <asp:BoundField HeaderText="Is Primary" DataField="Is_Primary" />
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>
