<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="ItemPriceFinancialSummary.aspx.vb" Inherits="Inventory_Reports_ItemPriceFinancialSummary" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtItemPriceReport" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Item Price Summary</p>
            </div>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <table class="tbl-content">
                <tr>
                    <td>
                        <table style="margin: 0 auto;">
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlFinancialYear" runat="server"></asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                    <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                        ServiceMethod="GetItemList" TargetControlID="txtItem"
                                        CompletionListElementID="AutoCompleteMyElement"
                                        CompletionInterval="0" EnableCaching="True"
                                        MinimumPrefixLength="1" FirstRowSelected="true"
                                        CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass"
                                        CompletionSetCount="30"
                                        UseContextKey="True">
                                    </asp:AutoCompleteExtender>
                                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtitem"  ErrorMessage="Item is required." EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                    <div id="AutoCompleteMyElement"></div>
                                    <asp:HiddenField ID="hdnItemCode" runat="server" Value="" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSubmit" runat="server" Text="Search" />

                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                ImageUrl="~/App_Themes/Main/img/excel2.jpg" Width="80" Height="23" AccessKey="E" Style="display:inline;float:right;" />

                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <asp:GridView ID="gvAveragePrice" runat="server" ShowHeader="True" EmptyDataText="Item not Exists!" AutoGenerateColumns="false" Width="500px">
                <Columns>
                    <asp:TemplateField HeaderText="Average Price">
                        <ItemTemplate>
                            <table width="100%">
                                <tr>
                                    <td>Opening Balance Price:</td>
                                    <td></td>
                                    <td><%#String.Format("{0:F2}", Eval("FinancialYearBalance"))%></td>
                                </tr>
                                <tr>
                                    <td>Receipt Price:</td>
                                    <td><%#String.Format("{0:F2}", Eval("ReceiptBalance"))%></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Issue Price:</td>
                                    <td><%#String.Format("{0:F2}", Eval("IssueBalance"))%></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Price (Receipt-Issue):</td>
                                    <td></td>
                                    <td><%#String.Format("{0:F2}", Eval("CurrentYearBalance"))%></td>
                                </tr>
                                <tr>
                                    <td><b>Total Balance Price(OB+[Rec-Iss]):</b></td>
                                    <td></td>
                                    <td style="background: #e7e7e7"><b><%#String.Format("{0:F2}", Eval("FinancialYearBalance") + Eval("CurrentYearBalance"))%></b></td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Current Balance Quantity:</td>
                                    <td><%# String.Format("{0:0.##}", Eval("BalanceQuantity"))%></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Opening Balance Quantity with Zero Price:</td>
                                    <td><%# String.Format("{0:0.##}", Eval("FinancialYearQuantityWithoutPrice"))%></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td>Current Balance Quantity with Zero Price:</td>
                                    <td><%# String.Format("{0:0.##}", Eval("CurrentBalanceQuantityWithoutPrice"))%></td>
                                    <td></td>
                                </tr>
                                <tr>
                                    <td><b>Total Balance Quantity:</b></td>
                                    <td></td>
                                    <td style="background: #e7e7e7"><b><%# String.Format("{0:0.##}", Eval("BalanceQuantity") - Eval("FinancialYearQuantityWithoutPrice") - Eval("CurrentBalanceQuantityWithoutPrice"))%></b></td>
                                </tr>
                                <tr>
                                    <td><b>Average Unit Price:</b></td>
                                    <td></td>
                                    <td style="background: #C0C0C0"><b><%#String.Format("{0:F2}", Eval("Avg_Price"))%></b></td>
                                </tr>
                            </table>

                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_hdnItemCode').value = eventArgs.get_value();
        }
    </script>
</asp:Content>

