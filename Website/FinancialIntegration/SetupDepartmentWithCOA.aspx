<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupDepartmentWithCOA.aspx.cs" Inherits="FinancialIntegration_SetupDepartmentWithCOA" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Department Mapping with COA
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
            <td colspan="4">
                <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Company:
            </td>

            <td>
                <asp:Label ID="txtCompany" runat="server"> </asp:Label>
                <asp:Label ID="txtCompanyid" Visible="false" runat="server"> </asp:Label>
            </td>

            <td class="tdRight">Property <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlproperty" Enabled="false" runat="server">
                        </asp:DropDownList>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

        </tr>


    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <%--  <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" onclick="btnSave_Click" />
                &nbsp;
                <asp:Button ID="btnReset" runat="server" Text="Reset" onclick="btnReset_Click" />--%>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <asp:UpdatePanel ID="upgrid" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvDepartment" EmptyDataText="No Data Found!" SkinID="WithOutPaging" DataKeyNames="Department_ID" AutoGenerateColumns="false" runat="server" AllowPaging="False" AllowSorting="true" ShowFooter="true">
                <Columns>

                    <asp:BoundField ReadOnly="True" DataField="Name" HeaderText="Department Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                    <asp:BoundField ReadOnly="True" DataField="Type" HeaderText="Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />

                    <asp:TemplateField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                        <ItemTemplate>
                            <asp:TextBox ID="txtDepartment_ID" runat="server" Text='<%# Eval("Department_ID").ToString() %>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="T-Code 1">

                        <ItemTemplate>
                            <asp:TextBox ID="txtDepartment_COA_Code" Style="width: 50%;" Text='<%# Eval("Department_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Active">

                        <ItemTemplate>
                            <asp:CheckBox ID="chkActive" runat="server" Checked='<%#Eval("Is_Active") == DBNull.Value ? true : Convert.ToBoolean(Eval("Is_Active"))%>'></asp:CheckBox>
                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                <asp:Button ID="btnSave" runat="server" Text="Save" Visible="false" ValidationGroup="Save" onclick="btnSave_Click" />
                &nbsp;
            </ContentTemplate>
                    </asp:UpdatePanel>
            
                 
            </td>
        </tr>
    </table>
</asp:Content>
