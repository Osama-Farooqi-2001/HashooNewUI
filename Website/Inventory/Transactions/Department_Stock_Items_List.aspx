<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Department_Stock_Items_List.aspx.cs" EnableEventValidation="false" Inherits="Inventory_Transactions_Department_Stock_Items_List" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Unconsumed Departmental Stock List</p>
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
                <tr>
                    <td colspan="2">
                        <asp:Panel ID="pnlSignatories" runat="server">
                            <table>
                                <tr>
                                    <div style="display: none">
                                    <td class="tdRight">Department</td>
                                    <td class="tdLeft" style="width: 304px">
                                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlDepartment" runat="server">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="tdRight">Closed</td>
                                    <td class="tdLeft" style="width: 304px">
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlIsClosed" runat="server">
                                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td class="tdRight">From Date</td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                                <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></asp:CalendarExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td class="tdRight">To Date</td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                                <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></asp:CalendarExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">Item/Article Name</td>
                                    <td class="tdLeft">

                                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>

                                                <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                                    ServiceMethod="GetItemList" TargetControlID="txtItem"
                                                    CompletionListElementID="AutoCompleteMyElement2"
                                                    CompletionInterval="0" EnableCaching="True"
                                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                                    CompletionListCssClass="CompletionListCssClass"
                                                    OnClientItemSelected="SelectedItem"
                                                    CompletionSetCount="30"
                                                    UseContextKey="true">
                                                </asp:AutoCompleteExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div id="AutoCompleteMyElement2"></div>
                                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                                    </td>
                                    <td class="tdRight">Prepared By </td>
                                    <td class="tdLeft">
                                        <asp:UpdatePanel ID="UpdatePanel505" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtPreparedByID" runat="server"></asp:TextBox>
                                                <asp:AutoCompleteExtender ID="acPreparedBy" runat="server"
                                                    ServiceMethod="GetPreparedBys" TargetControlID="txtPreparedByID"
                                                    CompletionListElementID="AutoCompleteMyElement3"
                                                    CompletionInterval="0" EnableCaching="True"
                                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                                    CompletionListCssClass="CompletionListCssClass"
                                                    CompletionSetCount="30"
                                                    OnClientItemSelected="SelectedPreparedBy"
                                                    UseContextKey="true">
                                                </asp:AutoCompleteExtender>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                        <div id="AutoCompleteMyElement3"></div>
                                        <asp:HiddenField ID="hdnPreparedByID" runat="server" Value="" />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        </div>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search" OnClick="btnView_Click"></asp:Button>
                    </td>
                </tr>
            </table>

        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server" ChildrenAsTriggers="true">
        <ContentTemplate>

            <div class="clear"></div>
            <br />
            <div class="gridscroll">

                <asp:GridView ID="gvStockItems" EmptyDataText="No Data Found!" SkinID="WithOutPaging" DataKeyNames="Stock_ID" AutoGenerateColumns="false"
                    runat="server" OnRowDataBound="gvStockItems_RowDataBound" OnSelectedIndexChanged="gvStockItems_SelectedIndexChanged" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                        <asp:BoundField DataField="Name" HeaderText="Department" />
                        <asp:BoundField DataField="Comments" HeaderText="Comments" />
                        <asp:BoundField DataField="Stock_Date" HeaderText="Balance Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Is_Closed" HeaderText="Closed" />
                        <asp:BoundField DataField="Is_Active" HeaderText="Status" />
                    </Columns>

                    <EmptyDataRowStyle CssClass="emptyrow" />

                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>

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
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .newStyle1 {
            clip: rect(auto, auto, auto, 144px);
        }
    </style>
    <script type="text/javascript">
        function GetItem(link, Id) {
            var row = link.parentNode.parentNode;
            row.style.cssText = 'background-color:#C0C0C0 !important';
        }
        function SelectedItem(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnitemCode = document.getElementById('<%=hdnitemCode.ClientID%>');
            hdnitemCode.value = evalue
            var name = source._element.value
            source._element.value = name
        }
        function SelectedPreparedBy(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var hdnPreparedByID = document.getElementById('<%=hdnPreparedByID.ClientID%>');
            hdnPreparedByID.value = evalue
            var name = source._element.value
            source._element.value = name
        }
    </script>
</asp:Content>


