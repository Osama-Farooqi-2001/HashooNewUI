<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="POCostHistoryReport.aspx.vb" Inherits="POCostHistoryReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:Label ID="lblerror" runat="server" CssClass="error" Visible="false"></asp:Label>
    <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Purchase Order Price History Report </p>
            </div>
            <%--     <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>--%>
            <table class="tbl-content">

                <tr>
                    <td class="tdRight">Item </td>

                    <td>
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
                            UseContextKey="True"                                      
                          
                            >
                        </asp:AutoCompleteExtender>
                        <div id="AutoCompleteMyElement"></div>


                    </td>
                    <td class="tdRight">Outsource Service</td>
                    <td>
                        <asp:DropDownList ID="ddlOutsourceService" runat="server" CssClass="select"></asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                       
                    </td>
                </tr>
            </table>

            <table cellpadding="0" cellspacing="0" width="100%">
                <%--<tr>
                    <td align="center" colsapn="20">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"></asp:Button>
                        
                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                            ImageUrl="~/App_Themes/Main/img/excel2.jpg"  Width="80" Height="23" Style="display:inline;float:right;" AccessKey="E" />                    
                                                                     
                    </td>                    
                </tr>--%>
                 <tr >
                    <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <%--<td style="float: right; margin-left: 2px">--%>
                    <td   >
<%--                        <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                            ImageUrl="~/App_Themes/Main/img/excel2.jpg"  Width="80" Height="23" Style="display:inline;float:right;" AccessKey="E" />  --%>
                        
                        <asp:ImageButton ID="ibtnExport" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Export to Excel"  />
                      <%--  <asp:ImageButton ID="ibtnExport" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />--%>
                    </td>
                </tr>


            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server"
                    DataKeyNames="Transaction_ID"
                    AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="false">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                        <asp:TemplateField HeaderText="PO Transaction ID">
                            <ItemTemplate>
                                <asp:HyperLink ID="hlPO" NavigateUrl='<%# "../Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID="&DataBinder.Eval(Container.DataItem,"Transaction_ID") %>' runat="server" Target="_blank">
                	<%#Container.DataItem("Transaction_ID")%>
                                </asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Prepared_Date" HeaderText="PO Date"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Item/Service Name"></asp:BoundField>
                        <asp:TemplateField HeaderText="Price">
                            <ItemTemplate>
                                <%# Container.DataItem("Currency")%>
                                <%# String.Format("{0:N}", Container.DataItem("Unit_Price"))%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
               <%-- <div style="position: relative; top: 5px;">
                    <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />

                    <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                    <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                    <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                    <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                </div>--%>
                    <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
            </div>
            </div>
        </ContentTemplate>
            <Triggers>
        <asp:PostBackTrigger ControlID="ibtnExport" />
    </Triggers>
    </asp:UpdatePanel>
</asp:Content>
