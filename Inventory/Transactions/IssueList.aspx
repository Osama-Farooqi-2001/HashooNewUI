<%@ Page Title="" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="IssueList.aspx.vb" Inherits="Inventory_Transactions_IssueList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtIssueList" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Issue List</p>
            </div>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <table class="tbl-content" style="position: relative; top: -9px;">
                <tr>
                    <td class="tdRight">Status</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Issue ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionID" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Trans Name</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlFormID" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Issued To</td>
                    <td class="tdLeft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <table style="width: 460px">
                                    <tr>
                                        <td>
                                            <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                        <td>
                                            <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                        <td>
                                            <asp:DropDownList ID="ddlSite" runat="server"></asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Warehouse</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouseID" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Service/Cost Centre</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <%--<asp:dropdownlist id="ddlServiceID" runat="server" CssClass="select" ></asp:dropdownlist>--%>
                                <asp:TextBox ID="txtserviceid" runat="server" SkinID="small-textbox"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="acee" TargetControlID="txtserviceid" ServiceMethod="GetServiceList"
                                    CompletionListElementID="AutoCompleteMyElement"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    OnClientItemSelected="IAmSelected"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement"></div>
                        <asp:HiddenField ID="hdnServiceID" runat="server" Value="" />
                    </td>
                    <td class="tdRight">PHF ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPHFRef" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Link ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel42" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtLinkID" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Job Code</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtJobCode" runat="server" Text="" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Projection Code</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtProjectioncode" runat="server" Text="" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Item</td>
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
                                    CompletionSetCount="30"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div id="AutoCompleteMyElement2"></div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                    </td>
                </tr>
                <tr>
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

                    <td class="tdRight">Purpose</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPurposeID" runat="server"></asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">MRR ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <%--												<asp:dropdownlist id="ddlMRRRef" runat="server" AutoPostBack=true CssClass="select" Visible="False"></asp:dropdownlist>
                                --%>
                                <asp:TextBox ID="txtMRRRef" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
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
            </table>
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnView" AccessKey="V" runat="server" Text="Search"></asp:Button>
                        <asp:Button ID="btnCreate" runat="server" Text="Create" /></td>
                </tr>
            </table>
            <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel" Style="position: relative; left: 15px;"
                ImageUrl="../../Images/excel-logo.jpg" Height="26px" Width="26px" AccessKey="E" />
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID" AutoGenerateColumns="false" runat="server" Width="100%" AllowPaging="false" AllowSorting="True" ShowFooter="true">
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <a href="issue.aspx?TransactionID=<%#Container.DataItem("Transaction ID")%>" target="_blank">Edit
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../reports/IssueReport.aspx?ISSTransID="& DataBinder.Eval(Container.DataItem,"Transaction ID") %>' runat="server" Target="_blank">Print</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="S.No">
                            <ItemTemplate>
                                <%#((CInt(ViewState("currentPageNumber")) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Transaction ID" HeaderText="Trans ID"></asp:BoundField>
                        <asp:BoundField DataField="Date" HeaderText="Date" />
                        <asp:BoundField DataField="Document" HeaderText="Transaction Name" />
                        <asp:BoundField DataField="ID" HeaderText="Particular" />
                        <asp:BoundField DataField="PHFRef" HeaderText="PHF Ref." />
                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Sent By" HeaderText="Sent By" />
                        <asp:BoundField DataField="Sent To" HeaderText="Sent To" />

                    </Columns>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                &nbsp;<asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
            <script type="text/javascript">
                function IAmSelected(source, eventArgs) {
                    document.getElementById('ctl00_BodyContentPlaceHolder_hdnServiceID').value = eventArgs.get_value();
                }
            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

