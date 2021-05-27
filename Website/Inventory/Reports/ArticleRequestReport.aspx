<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="ArticleRequestReport.aspx.cs" Inherits="ArticleRequestReport" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Article Request Report</p>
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
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblArticleRequestID" runat="server" Text="Article Request ID"></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtArticleRequestID" runat="server">
                        </asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td class="tdRight">Over Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlOverGroup" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate = "txtFromDate">*</asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Status</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate = "txtToDate">*</asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Final Approval
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlLastApproved" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Approved" Value="0"></asp:ListItem>
                        </asp:DropDownList>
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

                <asp:GridView ID="gvArticleList" EmptyDataText="No Data Found!" SkinID="WithOutPaging" AutoGenerateColumns="false" Width="100%" runat="server" ShowFooter="false">
                    <Columns>
                        <%--<asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Article Request ID">
                            <ItemTemplate>
                                <%--<asp:LinkButton ID="lbtnArticleOPTransactionID" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>' CommandArgument='<%# "ArticleRequestID=" + DataBinder.Eval(Container.DataItem, "Article_Request_ID").ToString() + "&" + "SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName").ToString()%>' OnCommand="lbtnArticleOPTransactionID_Command">
                                </asp:LinkButton>--%>
                                <a href='<%# "../Transactions/ArticleOpeningSetup.aspx?OperationMode=Edit&ArticleRequestID=" + DataBinder.Eval(Container.DataItem, "Article_Request_ID") + "&SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Article_Request_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                        <asp:BoundField DataField="Department" HeaderText="Department" />
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To" />
                        <asp:BoundField DataField="Send_Date" HeaderText="Send Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Status_Name" HeaderText="Status" />
                        <asp:BoundField DataField="Over_Group" HeaderText="Over Group" />
                        <asp:BoundField DataField="Major_Group" HeaderText="Major Group" />
                        <asp:BoundField DataField="Item_Group" HeaderText="Item Group" />
                        <asp:BoundField DataField="Item_Group" HeaderText="Item Group" />
                        <asp:BoundField DataField="Article_Name" HeaderText="Item / Article Name" />
                        <asp:BoundField DataField="Description" HeaderText="Description" />
                        <asp:BoundField DataField="UoM" HeaderText="UoM" />
                        <asp:BoundField DataField="Exp_Type" HeaderText="Exp Type" />
                        <asp:BoundField DataField="Item_Type" HeaderText="Item Type" />
                        <asp:BoundField DataField="Perishable" HeaderText="Perishable" />
                        <asp:BoundField DataField="Most_Frequent" HeaderText="Most Frequently Used" />
                        <asp:BoundField DataField="Serialized" HeaderText="Serialized" />
                        <asp:BoundField DataField="Stock_Item" HeaderText="Stock Item" />
                        <asp:BoundField DataField="Pending_Action" HeaderText="Pending Action" />
                        <asp:BoundField DataField="Last_Approval" HeaderText="Last Approved" />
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


