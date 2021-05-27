<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupInventoryItemReorderLevel.aspx.cs" Inherits="SetupInventoryItemReorderLevel" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Item Stock Level Setup
        </p>
    </div>

    <table style="width: 100%; position: relative; top: -18px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

    <div class="tbl-content">
        <table class="tbl-content-cms">
            <tbody>
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" ForeColor="red"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Property <span class="error">*</span>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" runat="server" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" Enabled="true">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvProperty" runat="server" CssClass="error" InitialValue="-1" ValidationGroup="Save" ErrorMessage="Property is required."
                                    ControlToValidate="ddlProperty" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Item Group <span class="error">*</span>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlItemGroup" OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvItemGroup" runat="server" InitialValue="-1" CssClass="error" ValidationGroup="Save" ErrorMessage="Item Group  is required."
                                    ControlToValidate="ddlItemGroup" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="display: none;">Status
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlStatus" Visible="false" runat="server">
                            <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                            <asp:ListItem Text="InActive" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
        </table>
        <table class="tbl-content-cms">
            <tr>
                <td align="center" colspan="2">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" ValidationGroup="Save" CssClass="button" Text="View"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemDetails" runat="server" CollapseControlID="pnlCollapsible_ItemDetails"
            ExpandControlID="pnlCollapsible_ItemDetails" TargetControlID="pnlItemDetails"
            ImageControlID="pnlCollapsible_ItemDetails_Image1" Enabled="true" ExpandDirection="Vertical"
            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
            CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_ItemDetails" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="pnlCollapsible_ItemDetails_Image1" runat="server" ImageAlign="AbsMiddle" />
                Item/Article Detail
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlItemDetails" runat="server">
            <div class="gridscroll" style="overflow-x: hidden;">
                <asp:UpdatePanel ID="udp1233" runat="server">
                    <ContentTemplate>
                        <div style="height: 500px; overflow-y: scroll;">
                            <asp:GridView ID="gvItemDetail" runat="server" SkinID="WithOutPaging" Width="100%" AutoGenerateColumns="false">
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No.">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSerialNo" runat="server" Text='<%#Container.DataItemIndex+1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Item/Article Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblItemName" runat="server" Text='<%#Eval("Item_Name")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="UoM">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUoM" runat="server" Text='<%#Eval("Measurement_Type")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Minimum Level">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMinimuLevel" runat="server" Text='<%# Eval(String.Format("{0:0.##}","Minimum_Level")) %>' SkinID="text-small"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvMinimuLevel" ValidationGroup="Save" runat="server"
                                                ControlToValidate="txtMinimuLevel" CssClass="error"
                                                ErrorMessage="Minimum Level is required!">*</asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="ftetxtMinimuLevel" runat="server" TargetControlID="txtMinimuLevel"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Reorder Level">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtReorderLevel" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Reorder_Level"))%>' SkinID="text-small"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvReorderLevel" ValidationGroup="Save" runat="server"
                                                ControlToValidate="txtReorderLevel" CssClass="error"
                                                ErrorMessage="Reorder Level is required!">*</asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="fteReorderLevel" runat="server" TargetControlID="txtReorderLevel"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Maximum Level">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtMaximumLevel" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Maximum_Level"))%>' SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvMaximumLevel" ValidationGroup="Save" runat="server"
                                                        ControlToValidate="txtMaximumLevel" CssClass="error"
                                                        ErrorMessage="Minimum Level is required!">*</asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="ftetxtMaximumLevel" runat="server" TargetControlID="txtMaximumLevel"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

            <table class="tbl-content-cms">
                <tr>
                    <td align="center" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" OnClick="btnSave_Click" ValidationGroup="Save" Visible="false" CssClass="button" Text="   Save   "></asp:Button>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>

        </asp:Panel>

    </div>     
</asp:Content>
 
