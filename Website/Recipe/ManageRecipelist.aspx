<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="ManageRecipelist.aspx.cs" Inherits="Recipe_ManageRecipelist" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Recipe List</p>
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
                        <asp:Label ID="lblRecipe" runat="server" Text="Recipe"></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRecipe" runat="server">
                        </asp:TextBox>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" Visible="true">
                        </asp:DropDownList>
                    </td>
                    </td>
                    <td class="tdRight">
                    From Date
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate"
                            Format="dd/MM/yyyy" PopupButtonID="imgFromDate">
                        </asp:CalendarExtender>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblRecipeGroup" runat="server" Text="Recipe Group"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRecipeGroup" runat="server" Visible="true">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblCuisine" runat="server" Text="Recipe Cuisine"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRecipeCuisine" runat="server" Visible="true">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <asp:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate"
                            Format="dd/MM/yyyy" PopupButtonID="imgToDate">
                        </asp:CalendarExtender>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">
                        <asp:Label ID="lblMajorGorup" runat="server" Text="Major Group"></asp:Label>
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlMajorGroup" runat="server" Visible="true">
                        </asp:DropDownList>
                    </td>


                </tr>
            </table>

            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight">
                        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" /></td>
                    <td style="width: 6px"></td>
                    <td class="tdLeft">
                        <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click" /></td>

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
            <div class="gridscroll">

                <asp:GridView ID="gvRecipelist" EmptyDataText="No Data Found!" DataKeyNames="Recipe_ID" AutoGenerateColumns="false" SkinID="WithOutPaging" runat="server" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Recipe ID">
                            <ItemTemplate>
                                <a href='<%# "ManageRecipe.aspx?" + "&Recipe_ID=" + DataBinder.Eval(Container.DataItem, "Recipe_ID")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Recipe_ID")%>);"
                                    target="_blank"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                        <asp:BoundField DataField="Recipe_Title" HeaderText="Recipe" />
                        <%--   <asp:BoundField DataField="Major_Gorup" HeaderText="Major Group Category" />--%>
                        <%-- <asp:BoundField DataField="Name" HeaderText="Department" />--%>

                        <asp:BoundField DataField="Recipe_Cuisine" HeaderText="Recipe Cuisine" />
                        <%--<asp:BoundField DataField="Recipe_Yield" HeaderText="Recipe Yield" />--%>
                        <asp:BoundField DataField="Restaurant_Name" HeaderText="Recipe Group" />
                        <asp:TemplateField HeaderText="Recipe">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../Recipe/RecipeDetailedReport.aspx?RECTransID="+ DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                    runat="server" Target="_parent">View</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Detail">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../Recipe/RecipeReport.aspx?RECTransID="+ DataBinder.Eval(Container.DataItem,"Transaction_ID") %>'
                                    runat="server" Target="_parent">View</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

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


