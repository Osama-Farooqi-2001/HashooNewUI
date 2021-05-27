<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ItemGroupMappingWIthCOA.aspx.cs" Inherits="FinancialIntegration_ItemGroupMappingWIthCOA" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Item Group Mapping with COA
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

            <td class="tdRight">Property:
            </td>


            <td>
                <asp:Label ID="txtProperty" runat="server"> </asp:Label>
                <asp:Label ID="txtPropertyid" Visible="false" runat="server"> </asp:Label>
            </td>


            <td class="tdRight">Over Group <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlOverGroupCategory" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator InitialValue="-1" ID="ReqOverGroupCategory" Display="Dynamic"
                            runat="server" ControlToValidate="ddlOverGroupCategory"
                            Text="Please select Over Group Category" ErrorMessage="ErrorMessage"></asp:RequiredFieldValidator>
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
            <asp:GridView ID="gvItemGroup"  Width="100%" EmptyDataText="No Data Found!" SkinID="WithOutPaging" DataKeyNames="ItemGroupID" AutoGenerateColumns="false" runat="server" AllowPaging="False" AllowSorting="true" ShowFooter="true">
                <Columns>
                    <asp:TemplateField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                        <ItemTemplate>
                            <asp:TextBox ID="txtItemGroupCategory_ID" style="width: 80%;" Text='<%# Eval("ItemGroupID").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
<%--                    <asp:BoundField ReadOnly="True" DataField="ItemGroupID" HeaderText="ItemGroupID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />--%>
                    <asp:BoundField ReadOnly="True" DataField="majorGroup" HeaderText="Major Group" HeaderStyle-Wrap="false" ItemStyle-Wrap="true" />
                    <asp:BoundField ReadOnly="True" DataField="ITem_Group" HeaderText="Item Group" HeaderStyle-Wrap="false" ItemStyle-Wrap="true" />
                    <asp:TemplateField HeaderText="Inventory COA Code">
                        <ItemTemplate>
                            <asp:TextBox ID="txtInventory_COA_Code" style="width: 80%;" Text='<%# Eval("Inventory_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Inventory COA Title">
                        <ItemTemplate>
                            <asp:TextBox ID="txtInventory_COA_Title"  Text='<%# Eval("Inventory_COA_Title").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Expense COA Code">
                        <ItemTemplate>
                            <asp:TextBox ID="txtExpense_COA_Code" style="width: 80%;"  Text='<%# Eval("Expense_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Expense COA Title">
                        <ItemTemplate>
                            <asp:TextBox ID="txtExpense_COA_Title" Text='<%# Eval("Expense_COA_Title").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="CAPEX COA Code">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCapex_COA_Code"  style="width: 80%;" Text='<%# Eval("Capex_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="CAPEX COA Title">
                        <ItemTemplate>
                            <asp:TextBox ID="txtCapex_COA_Title"  Text='<%# Eval("Capex_COA_Title").ToString() %>' runat="server"></asp:TextBox>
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
                        <asp:Button ID="btnSave" runat="server" Text="Save" Visible="false" ValidationGroup="Save" OnClick="btnSave_Click" />
                        &nbsp;
                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>
        </tr>
    </table>
</asp:Content>
