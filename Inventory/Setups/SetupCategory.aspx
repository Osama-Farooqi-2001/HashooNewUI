<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Inventory/MasterPage.master" CodeFile="SetupCategory.aspx.vb" Inherits="WebInventory_SetupCategory" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtSetupCategory" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>Category Setup</p>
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
                    <td class="tdRight">ID</td>
                    <td>

                        <asp:TextBox CssClass="textBoxRight" ID="txtCategoryID" runat="server" Width="80px" ReadOnly="true"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revCategoryID" runat="server" CssClass="error" ValidationExpression="\d+" ErrorMessage="Only Numeric values allowed."
                            ControlToValidate="txtCategoryID" EnableClientScript="False">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvCategoryID" runat="server" CssClass="error" ErrorMessage="Category ID is required."
                                ControlToValidate="txtCategoryID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Root Category ID</td>
                    <td>

                        <asp:DropDownList ID="ddlRootCategoryID" runat="server" Width="250px">
                        </asp:DropDownList>
                        <asp:Button ID="btnFilter" runat="server" Text="Filter" Style="position: relative; right: 10px; top: 2px;" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Category Code</td>
                    <td>
                        <asp:TextBox ID="txtCategoryCode" runat="server"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCategoryCode" FilterType="Numbers" />
                    </td>

                    <td class="tdRight">Category Name</td>
                    <td>
                        <asp:TextBox ID="txtCategoryName" runat="server"></asp:TextBox><asp:RequiredFieldValidator ID="rfvCategoryName" runat="server" CssClass="error" ErrorMessage="Category Name is required!"
                            ControlToValidate="txtCategoryName" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">COA ID</td>
                    <td>
                        <asp:TextBox ID="txtCOAID" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:ValidationSummary ID="vsSetupCategory" runat="server" CssClass="error" ShowSummary="false" ShowMessageBox="True"></asp:ValidationSummary>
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
            <div class="clear"></div>
            <br />
            <asp:GridView ID="GridView1"
                DataKeyNames="Category_ID" SkinID="WithOutPaging" AutoGenerateColumns="False"
                AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                <Columns>
                    <asp:BoundField DataField="Category_ID" HeaderText="ID" />
                    <asp:BoundField DataField="Category_Code" HeaderText="Category Code" />
                    <asp:TemplateField HeaderText="Category Name">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="spaces" Width='<%#cstr((Eval("Depth")-1)*50)%>' Text=""></asp:Label><div style="border-left: solid 1px #326597; display: inline;">&nbsp;</div>
                            <asp:Label ID="lblCategoryName" runat="server" Text='<%# Eval("Category_Name") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="COA_ID" HeaderText="COA ID" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

