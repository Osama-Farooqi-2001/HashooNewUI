<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="StockOnHandReport.aspx.cs" Inherits="StockOnHandReport" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Stock Detail Report</p>
            </div>
            <table class="tbl-content" style="position: relative; top: -9px;">
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>

                    <td class="tdRight">Property <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" ErrorMessage="From Date required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Store <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" ControlToValidate="ddlWarehouse" ErrorMessage="Store is required."></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" ErrorMessage="To Date required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Item Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlItemGroup" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Item/Article</td>
                    <td class="tdLeft" colspan="3">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                    ServiceMethod="GetItemList" TargetControlID="txtItem"
                                    CompletionListElementID="AutoCompleteMyElement"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtItem">*</asp:RequiredFieldValidator>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                </tr>
                <tr>
                    <td class="tdRight">Expenditure Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpType" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">View Articles
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStoreItems" runat="server">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Stock" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Non-Stock" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 652px">
                        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                    </td>
                    <td>
                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                            ImageUrl="~/App_Themes/Main/img/excel2.jpg" OnClick="ibtnExport_Click" Height="23px" Width="90px" Style="margin-left: 15px" AccessKey="E" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <div class="clear"></div>
            <br />
            <div class="gridscroll" style="width: 100%">

                <asp:GridView ID="gvArticleList" EmptyDataText="No Data Found!" SkinID="WithOutPaging" AutoGenerateColumns="false" Width="150%" runat="server" ShowFooter="false">
                    <Columns>
                        <%--<asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:BoundField DataField="Property" HeaderText="Property" />
                        <asp:BoundField DataField="Store" HeaderText="Store" />
                        <asp:BoundField DataField="Item_Group_Category" HeaderText="Item Group" />
                        <asp:BoundField DataField="Article ID" HeaderText="Article ID" />
                        <asp:BoundField DataField="Article Name" HeaderText="Item/Article Name" />
                        <asp:BoundField DataField="Measurement_Type" HeaderText="UoM" />
                        <asp:BoundField DataField="Stock_Item" HeaderText="Stock Item" />
                        <asp:BoundField DataField="Exp_Type" HeaderText="Expenditure Type" />
                        <asp:BoundField DataField="Opening_Qty" HeaderText="Opening Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="OB_Total_Price" HeaderText="Opening Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="PurchaseReturnQty" HeaderText="Purchase Return Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="PurchaseReturnTotal" HeaderText="Purchase Return Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="Rec_Qty" HeaderText="Rec Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="Re_Total_Price" HeaderText="Receiving Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="Total_Rec_Qty" HeaderText="Total Rec Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="Total_Re_Total_Price" HeaderText="Total Receiving Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="StoreReturnQty" HeaderText="Store Return Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="TotalStoreReturn" HeaderText="Store Return Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="Issue_Qty" HeaderText="Issue Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="IN_Total_Price" HeaderText="Issuance Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="Total_Issue_Qty" HeaderText="Total Issue Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="Total_IN_Total_Price" HeaderText="Total Issuance Amount" DataFormatString="{0:N}" />

                        <asp:BoundField DataField="Avail_Balance" HeaderText="Balance Qty" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="Avail_Balance_Amount" HeaderText="Balance Amount" DataFormatString="{0:N}" />

                    </Columns>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="ibtnExport" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .newStyle1 {
            clip: rect(auto, auto, auto, 144px);
        }
    </style>

</asp:Content>


