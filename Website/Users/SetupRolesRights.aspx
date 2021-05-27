<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="SetupRolesRights.aspx.vb" Inherits="SetupRolesRights" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
  <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
    

    <div class="content-header">
        <p>Setup Role Rights </p>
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
        <td colspan="4">    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        </td>
        </tr>

        <tr>
            <td class="tdRight" style="width:155px;">Module <span class="error">*</span></td>
            <td>
                <asp:DropDownList ID="ddlModule" runat="server" AutoPostBack="True">
                </asp:DropDownList>
            </td>
            <td class="tdRight">Role <span class="error">*</span></td>
            <td>
                <asp:DropDownList ID="ddlRoles" runat="server" AutoPostBack="True"></asp:DropDownList>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="button" Text="Save" />
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll" style="margin-bottom: 10px; height: 300px; overflow-y: scroll; overflow-x: scroll;">
        <asp:GridView ID="gvRoleRights" SkinID="WithOutPaging" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="Role_Id" HeaderText="Role ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                <asp:BoundField DataField="Form_ID" HeaderText="Form ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                <asp:BoundField DataField="Form_Name" HeaderText="Form Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                <asp:TemplateField HeaderText="View" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkView" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_View") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Prepare" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkPrepareBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Prepare_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Edit" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkEdit" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Edit") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Delete" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkDelete" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Delete") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Verify / Check" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="ckhCheckBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Check_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Change Status" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkChangeStatusBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Change_Status_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve1" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove1By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve1_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve2" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove2By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve2_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve3" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove3By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve3_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve4" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove4By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve4_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve5" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove5By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve5_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve6" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove6By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve6_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve7" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove7By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve7_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve8" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove8By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve8_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve9" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove9By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve9_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve10" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove10By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve10_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve11" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove11By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve11_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve12" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove12By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve12_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Approve13" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkApprove13By" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Approve13_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Receive" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkReceiveBy" runat="server" Checked='<%# DataBinder.Eval(Container.DataItem,"Can_Receive_By") %>'></asp:CheckBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
       </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

