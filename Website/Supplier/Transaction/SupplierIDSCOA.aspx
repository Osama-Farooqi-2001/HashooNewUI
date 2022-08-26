<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SupplierIDSCOA.aspx.cs" Inherits="Supplier_SupplierCOA" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Supplier Mapping with COA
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

            <td class="tdRight">Supplier 
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlSupplier" runat="server">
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

    <div class="gridscroll" style="overflow-x: hidden;">
        <asp:UpdatePanel ID="upgrid" runat="server">
            <ContentTemplate>
                <div style="height: 600px; overflow-y: scroll; overflow-x:hidden;">

                    <asp:GridView ID="gvSupplier" Width="105%" EmptyDataText="No Data Found!" SkinID="WithOutPaging" DataKeyNames="Supplier_ID" AutoGenerateColumns="false" runat="server" AllowPaging="False" AllowSorting="true" ShowFooter="true">
                        <Columns>

                            <asp:TemplateField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:TextBox ID="txt_SupplierCOA_Code" Enabled="false" Text='<%# Eval("Supplier_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:BoundField ReadOnly="True" DataField="supplier_name" HeaderText="Supplier Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />

                            <asp:TemplateField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSupplier_ID" Enabled="false" Text='<%# Eval("Supplier_ID").ToString() %>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Supplier COA Code">

                                <ItemTemplate>
                                    <asp:TextBox ID="txtSupplier_COA_Code" Text='<%# Eval("Supplier_COA_Code").ToString() %>' runat="server"></asp:TextBox>
                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>
      
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <br />
    <br />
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
