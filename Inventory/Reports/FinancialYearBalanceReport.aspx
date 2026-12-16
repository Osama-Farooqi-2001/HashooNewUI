<%@ Page Language="vb" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="WebInventory_FinancialYearBalanceReport" CodeFile="FinancialYearBalanceReport.aspx.vb" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtFinancialBalanceReport" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Financial Year Balance Report</p>
            </div>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <table class="tbl-content">
                <tr>

                    <td class="tdRight">Property <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="upd_pnlProperty" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Financial Year Start Date</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                                <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceStartDate" CssClass="MyCalendar" runat="server" TargetControlID="txtStartDate" Format="dd/MM/yyyy" PopupButtonID="imgStartDate"></ajaxToolkit:CalendarExtender>

                                <asp:RegularExpressionValidator ID="revStartDate" runat="server" CssClass="error" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$"
                                    EnableClientScript="False" ControlToValidate="txtStartDate" ErrorMessage="Start date is required as dd/mm/yyyy"></asp:RegularExpressionValidator>
                                <%--<asp:RequiredFieldValidator ID="rfvStartDate" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtStartDate"
                                    ErrorMessage="Start Date is required.">*</asp:RequiredFieldValidator>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                </tr>
                <tr>                    

                    <td class="tdRight">Category</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlRootCategoryID" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Item/Article Name</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                    ServiceMethod="GetItemList" TargetControlID="txtItem"
                                    CompletionListElementID="AutoCompleteMyElement"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionSetCount="30"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement"></div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />

                    </td>
                </tr>

                <tr>
                    <td colspan="5" class="tdCenter">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsBalance" runat="server" ShowSummary="false" Width="473px" CssClass="error" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>


            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSubmit" AccessKey="S" runat="server" Text="View" CssClass="button"></asp:Button>
                    </td>
                    <td>
                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                            ImageUrl="~/App_Themes/Main/img/excel2.jpg" Width="80" Height="23" AccessKey="E" Style="display: inline; margin-left: 15px;" />
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" SkinID="WithOutPaging" AutoGenerateColumns="false" runat="server" OnSorting="GridView1_Sorting" AllowPaging="False" AllowSorting="true" ShowFooter="true">
                    <Columns>
                        <asp:BoundField ReadOnly="True" DataField="Branch_Name" HeaderText="Property" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Item_Id" HeaderText="Article ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Name" HeaderText="Item/Article Name" HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Serial_No" HeaderText="Serial No." HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />

                        <asp:TemplateField HeaderText="Quantity" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="UoM" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%#Container.DataItem("Measurement_Type")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Unit Price" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Unit_Price"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# "Total: "%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Price" ItemStyle-Wrap="false" HeaderStyle-Wrap="false">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}", Container.DataItem("Total_Price"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState("sumTotalPrice"))%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ReadOnly="True" DataField="Warehouse_Name" HeaderText="Store" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />
                        <asp:BoundField ReadOnly="True" DataField="Nature" HeaderText="Nature" ItemStyle-Wrap="false" HeaderStyle-Wrap="false" />

                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ibtnExport" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
