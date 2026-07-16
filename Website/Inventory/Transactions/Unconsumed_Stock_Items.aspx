<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Unconsumed_Stock_Items.aspx.cs" Inherits="Inventory_Transactions_Unconsumed_Stock_Items" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Unconsumed Departmental Stock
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
                                        <asp:HiddenField ID="hdnCompanyId" runat="server" />
                                        <asp:Label ID="lblProperty_ID" runat="server" Visible="false"></asp:Label>
                                        <asp:TextBox ID="txtTransactionID" runat="server" Visible="false"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr>
                            <td class="tdRight">Property &nbsp;
                            </td>

                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblProperty" runat="server"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr>
                            <td class="tdRight">Department <span class="error">*</span>
                            </td>

                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlDepartment" runat="server" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged" AutoPostBack="true" Enabled="true">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvDepartments" runat="server" CssClass="error" ValidationGroup="Save" ErrorMessage="Department is required."
                                            ControlToValidate="ddlDepartment" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <td class="tdRight">Over Group <span class="error">*</span>
                            </td>

                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlItemGroup" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvItemGroup" runat="server" CssClass="error" ValidationGroup="Save" ErrorMessage="Department is required."
                                            ControlToValidate="ddlItemGroup" Display="Dynamic"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <td class="tdRight">Balance Date <span class="error">*</span>
                            </td>
                            <td class="tdLeft">

                                <asp:HiddenField ID="hdnReceiptDate" runat="server" Value="" />
                                <asp:TextBox ID="txtReceivingDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgReceivingDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                                <ajaxToolkit:CalendarExtender ID="ceReceivingDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtReceivingDate" Format="dd/MM/yyyy" PopupButtonID="imgReceivingDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RegularExpressionValidator ID="revReceiveDate" runat="server" CssClass="error"
                                    ErrorMessage="Receipt date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtReceivingDate"
                                    EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                            </td>

                            <td class="tdRight">Close 
                            </td>

                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkClosed" Visible="true" Enabled="true" runat="server"></asp:CheckBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <table class="tbl-content-cms">
                            <tr>
                                <td class="tdRight" style="width: 100px;">Comments 
                                </td>
                                <td class="tdLeft" style="padding-left: 11px;">
                                    <asp:TextBox ID="txtComments" runat="server" Width="625px" TextMode="MultiLine">
                                    </asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        <table class="tbl-content-cms">
                            <tr>
                                <td align="center" colspan="2">
                                    <asp:Button ID="btnView" runat="server" OnClick="btnView_Click" ValidationGroup="Save" CssClass="button" Text="View"></asp:Button>
                                </td>
                            </tr>
                        </table>
                    </tbody>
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
                                <div style="height: 600px; overflow-y: scroll;">
                                    <asp:GridView ID="gvItemDetail" runat="server" SkinID="WithOutPaging" Width="100%" AutoGenerateColumns="false" OnRowDataBound="gvItemDetail_RowDataBound">
                                        <Columns>
                                            <asp:TemplateField HeaderText="S.No.">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblSNo" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item Group">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblItemGroup" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemGroup" runat="server" Text='<%#Eval("Item_Group")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item ID">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblItemID" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item/Article Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemName" runat="server" Text='<%#Eval("Item_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblItemName" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Opening Quantity">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblOpeningBalance" runat="server" Text='<%#Eval("Opening_Balance")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblOpeningBalance" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Issued Quantity">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIssuedQuantity" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Issued_Qty"))%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblIssuedQuantity" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Unconsumed Quantity">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtUnconsumedQuantity" runat="server" Text='<%# Eval(String.Format("{0:0.##}","Unconsumed_Qty")) %>' SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvItemQuantityEdit" ValidationGroup="gvItemDetail" runat="server" Enabled="True"
                                                        ControlToValidate="txtUnconsumedQuantity" CssClass="error"
                                                        ErrorMessage="Unconsumed Quantity is required!">*</asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityEdit" runat="server" TargetControlID="txtUnconsumedQuantity"
                                                        FilterType="Custom" ValidChars=".0123456789" />
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="UoM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUoM" runat="server" Text='<%#Eval("UoM")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblUoM" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Unit Price">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUnitPrice" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Unit_Price"))%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblUnitPrice" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Price">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTotalPrice" runat="server" Text='<%#Eval(String.Format("{0:0.##}","Total_Price"))%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblTotalPrice" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                     <table class="tbl-content-cms">
                            <tr>
                                <td class="tdRight" style="width: 100px;">
                                </td>
                                <td class="tdRight" style="padding-left: 11px;">Grand Total 
                                    <asp:TextBox ID="txtGrandTotal" runat="server" Width="150px" ReadOnly="true" >
                                    </asp:TextBox>
                                </td>
                            </tr>
                        </table>

                    <table class="tbl-content-cms">
                        <tr>
                            <td align="center" colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnAddItems" runat="server" OnClick="btnAddItems_Click" Visible="false" CssClass="button" Text="Calculate Price"></asp:Button>
                                        <asp:Button ID="btnSave" Width="100px" AccessKey="S" Visible="false" runat="server" OnClick="btnSave_Click" ValidationGroup="Save" CssClass="button" Text="    Save    "></asp:Button>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>

                </asp:Panel>

            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
