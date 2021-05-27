<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="ArticleOpeningList.aspx.cs" Inherits="ArticleOpeningList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Article Opening Request List</p>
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
                    <td class="tdRight">
                        <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" Visible="true">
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

            </table>
            <table class="tbl-content-cms">
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
                        <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:ImageButton runat="server" ID="ibtnExport" Visible="false" ToolTip="Export to Excel"
        ImageUrl="../../Images/excel-logo.jpg" Height="26px" Width="26px" Style="position: relative; left: 15px; margin-top: 5px" AccessKey="E" />

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>

            <div class="clear"></div>
            <br />
            <div class="gridscroll" style="width:100%">

                <asp:GridView ID="gvArticleList" EmptyDataText="No Data Found!" SkinID="WithOutPaging" AutoGenerateColumns="false" Width="100%" runat="server" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Article Opening ID">
                            <ItemTemplate>
                                <%--<asp:LinkButton ID="lbtnArticleOPTransactionID" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>' CommandArgument='<%# "ArticleRequestID=" + DataBinder.Eval(Container.DataItem, "Article_Request_ID").ToString() + "&" + "SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName").ToString()%>' OnCommand="lbtnArticleOPTransactionID_Command">
                                </asp:LinkButton>--%>
                                <a href='<%# "ArticleOpeningSetup.aspx?OperationMode=Edit&ArticleRequestID=" + DataBinder.Eval(Container.DataItem, "Article_Request_ID") + "&SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Article_Request_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                        <asp:BoundField DataField="Department" HeaderText="Department" />
                        <asp:BoundField DataField="Over_Group" HeaderText="Over Group" />
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By" />
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To" />
                        <asp:BoundField DataField="Status_Name" HeaderText="Status" />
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
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content5" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .newStyle1 {
            clip: rect(auto, auto, auto, 144px);
        }
    </style>

</asp:Content>


