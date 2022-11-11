<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="SupplierRequestList.aspx.cs" Inherits="SupplierRequestList" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <asp:UpdatePanel ID="updtMrrList" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>Supplier List</p>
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
                <div id="dvSupplier" runat="server">
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                        </td>

                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" Visible="true">

                                <asp:ListItem Text="Pending Your Action" Value="1" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Revision" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Pending Next Level Action" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Cancelled" Value="4"></asp:ListItem>

                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">
                            <asp:Label ID="lblSupplierName" runat="server" Text="Supplier Name"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtSupplierName" runat="server">
                            </asp:TextBox>
                        </td>
                        <td class="tdRight">
                            <asp:Label ID="lblSupplierListID" runat="server" Text="Supplier ID"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtSupplierID" runat="server">
                            </asp:TextBox>
                        </td>
                    </tr>
                </div>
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
            <div class="gridscroll" style="width: 100%">

                <asp:GridView ID="gvSupplierList" EmptyDataText="No Data Found." SkinID="WithOutPaging" AutoGenerateColumns="false" Width="110%" runat="server" ShowFooter="false">
                    <Columns>
                        <asp:TemplateField HeaderText="S.No.">
                            <ItemTemplate>
                                <%#((Convert.ToInt32(ViewState["currentPageNumber"]) - 1) * 20) + (Container.DataItemIndex + 1)%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Transaction ID">
                            <ItemTemplate>
                                <a href='<%# "MasterSupplierSetup.aspx?OperationMode=Edit&SUPPID=" + DataBinder.Eval(Container.DataItem, "Supplier_Request_Master_ID") + "&SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName") + "&PreparedBy=" + DataBinder.Eval(Container.DataItem, "Prepared_By")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Supplier_Request_Master_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name" />

                        <asp:BoundField DataField="User_ID" HeaderText="User ID" />

                        <asp:BoundField DataField="NTR_No" HeaderText="National Tax Number" />
                                    
                        <asp:BoundField DataField="Sales_Tax_No" HeaderText="Sales Tax Number" />
                        
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By" />
                        
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}" />

                        <asp:BoundField DataField="Sent_To" HeaderText="Last Sent To" />
                        
                        <asp:BoundField DataField="Pending Action" HeaderText="Pending Action" />
             
                        <asp:BoundField DataField="Status" HeaderText="Status" />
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


