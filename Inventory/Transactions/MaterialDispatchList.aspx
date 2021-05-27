<%@ Page Title="" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="MaterialDispatchList.aspx.vb" Inherits="Inventory_Transactions_MaterialDispatchList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMaterialDispatchList" runat="server">
        <ContentTemplate>


            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>

            <div class="content-header">
                <p>Material Dispatch List</p>
            </div>
            <table class="tbl-content" style="position: relative; top: -9px;">
                <tr>
                    <td class="tdRight">Status </td>
                    <td class="tdLeft">

                        <asp:DropDownList ID="ddlStatus" runat="server"></asp:DropDownList>

                    </td>
                    <td class="tdRight">Material Dispatch ID </td>
                    <td class="tdLeft">

                        <asp:TextBox ID="txtTransactionID" runat="server" SkinID="small-textbox"></asp:TextBox>

                    </td>
                    <td class="tdRight">Issue ID</td>
                    <td class="tdLeft">

                        <%--												<asp:dropdownlist id="ddlIssueRef" runat="server" CssClass="select" AutoPostBack=true Visible="False"></asp:dropdownlist>
                        --%>
                        <asp:TextBox ID="txtIssueRef" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>

                    </td>


                </tr>
                <tr>
                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">

                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></asp:CalendarExtender>

                    </td>
                    <td class="tdRight">To Date</td>
                    <td class="tdLeft">

                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></asp:CalendarExtender>

                    </td>
                    <td class="tdRight">Item</td>
                    <td class="tdLeft" style="width: 200px">

                        <asp:TextBox ID="txtItem" runat="server" CssClass="textBoxLeft" Width="100px"></asp:TextBox>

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

                        <div id="AutoCompleteMyElement"></div>
                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Issued To</td>
                    <td class="tdLeft" colspan="3">
                        <table style="width: 460px">
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlOriginType" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="ddlOriginID" runat="server" AutoPostBack="True"></asp:DropDownList></td>
                                <td>
                                    <asp:DropDownList ID="ddlSite" runat="server"></asp:DropDownList></td>
                            </tr>
                        </table>
                    </td>
                    <td class="tdRight">Purpose</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPurposeID" runat="server"></asp:DropDownList>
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
            <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                ImageUrl="../../Images/excel-logo.jpg" Height="26px" Width="26px" Style="margin-left: 15px;" AccessKey="E" />

            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" EmptyDataText="No Data Found!" DataKeyNames="Transaction ID" AutoGenerateColumns="false" runat="server" ShowFooter="true">
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <a href="MaterialDispatch.aspx?TransactionID=<%#Container.DataItem("Transaction ID")%>" target="_blank">Edit
                                </a>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

