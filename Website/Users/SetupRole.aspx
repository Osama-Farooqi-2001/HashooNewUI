<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupRole.aspx.vb" Inherits="SetupRole" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Setup Role </p>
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
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 155px;"><span class="error"></span></td>
                    <td>
                        <asp:TextBox ID="txtRoleID" Visible="false" runat="server" SkinID="small-textbox" ReadOnly="True"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRoleID" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="ID is required!" ControlToValidate="txtRoleID">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revRoleID" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="Only Numeric values allowed!" ControlToValidate="txtRoleID" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                    </td>


                </tr>
                <tr>
                    <td class="tdRight">Role <span class="error">*</span></td>
                    <td>
                        <asp:TextBox ID="txtRoleName" runat="server" MaxLength="75"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRoleName" runat="server" ControlToValidate="txtRoleName" ErrorMessage="Role is required!" CssClass="error" EnableClientScript="False">*</asp:RequiredFieldValidator>

                    </td>
                    <td class="tdRight">Description <span class="error">*</span></td>
                    <td style="padding-right: 140px">
                        <asp:TextBox ID="txtDescription" runat="server" MaxLength="100"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="Description is required!" ControlToValidate="txtDescription">*</asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Module <span class="error">*</span></td>
                    <td>
                        <asp:DropDownList ID="ddlModule" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvModule" runat="server" CssClass="error" EnableClientScript="False" ErrorMessage="Module is required!" ControlToValidate="ddlModule">*</asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Active</td>
                    <td>
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" />
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button"></asp:Button>
                        &nbsp;
                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <table style="margin-left: 15px;">
                <tr>
                    <td class="tdRight">Module </td>
                    <td>
                        <asp:DropDownList ID="ddlModuleView" runat="server">
                        </asp:DropDownList>
                        <asp:Button ID="btnView" runat="server" CssClass="button" Text="View" Style="position: relative; left: 5px;" />
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <asp:GridView ID="gvRole" SkinID="WithOutPaging" runat="server" DataKeyNames="Role_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Select" CausesValidation="false"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Role_ID" HeaderText="Role ID"></asp:BoundField>
                    <asp:BoundField DataField="Role_Name" HeaderText="Role"></asp:BoundField>
                    <asp:BoundField DataField="Description" NullDisplayText=" " HeaderText="Description"></asp:BoundField>
                    <asp:BoundField DataField="Module_ID" HeaderText="Module ID"></asp:BoundField>
                    <asp:BoundField DataField="Module_Name" HeaderText="Module"></asp:BoundField>
                    <asp:BoundField DataField="Created_By_ID" HeaderText="Created By"></asp:BoundField>
                    <asp:BoundField DataField="Created_Date" HeaderText="Created Date"></asp:BoundField>
                    <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

