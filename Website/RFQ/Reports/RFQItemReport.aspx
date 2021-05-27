<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="RFQItemReport.aspx.cs" Inherits="RFQ_Reports_RFQItemReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
           RFQ Item Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnPreparedBy" runat="server" />
                        <asp:HiddenField ID="hdnItems" runat="server" />
                        <asp:HiddenField ID="hdnSentTo" runat="server" />
                        <asp:HiddenField ID="hdnSupplier" runat="server" />
                    </td>
                </tr>
                <tr>
                    
                                      
                       <td class="tdRight">Item
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                 <asp:HiddenField ID="hdnitemID" ClientIDMode="Static" runat="server" />
                                <asp:TextBox ID="txtitem" runat="server" ValidationGroup="ItemTransHistory"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceItem" TargetControlID="txtitem" ServiceMethod="GetItemList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="true"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" OnClientItemSelected="IAmSelected"
                            CompletionSetCount="30" runat="server" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                      
                        <div id="AutoCompleteMyElement">
                        </div>
                               
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        
                       
                    </td>
                    <td class="tdRight">RFQ ID 
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtRFQID" runat="server" ValidationGroup="ItemTransHistory"></asp:TextBox>
                               
                             
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        
                       
                    </td>
              
                      
        
                     
                </tr>
                <tr>
                    <td class="tdRight">Question
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtQuestion"  TextMode="MultiLine" runat="server" ValidationGroup="ItemTransHistory"></asp:TextBox>
                               
                              
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        
                       
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
          
              <asp:UpdatePanel ID="upGrid"  runat="server"  >
                  <ContentTemplate>
                       <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                      <%--  <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"POSentTo") +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>--%>

                        <asp:BoundField DataField="RFQ_Code" HeaderText="RFQ ID"></asp:BoundField>
                        <asp:BoundField DataField="RFQ_Title" HeaderText="RFQ Title"></asp:BoundField>
                        <asp:BoundField DataField="Project_Title" HeaderText="Project"></asp:BoundField>
                        <asp:BoundField DataField="RFQStatus" HeaderText="Status"></asp:BoundField>
                        <asp:BoundField DataField="QI" HeaderText="Question/Item"></asp:BoundField>
                        <asp:BoundField DataField="Question_Description" HeaderText="Question Description"></asp:BoundField>
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,##0.##}"></asp:BoundField>
                        <asp:BoundField DataField="Units_Of_Measurement" HeaderText="UoM"></asp:BoundField>
                     
                         <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price"  DataFormatString="{0:###,##0.00}"></asp:BoundField>
                         <asp:BoundField DataField="Response" HeaderText="Response"></asp:BoundField>
                           <asp:BoundField DataField="Supplier_Name" HeaderText="Bid Submitted By"></asp:BoundField>
                         <asp:BoundField DataField="Bid_submit_date" HeaderText="Bid Submitted Date"></asp:BoundField>
                        <asp:BoundField DataField="Created_By_Name" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="CreatedDate" HeaderText="Prepared Date"></asp:BoundField>
                        
                      
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
                 <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                                        <asp:Button ID="btnFirst" runat="server" Text="<<" CssClass="button" CommandName="First"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnPrevious" runat="server" Text="<" CssClass="button" CommandName="Previous"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnNext" runat="server" Text=">" CssClass="button" CommandName="Next"
                                            OnCommand="ChangePage" Visible="False" />
                                        <asp:Button ID="btnLast" runat="server" Text=">>" CssClass="button" CommandName="Last"
                                            OnCommand="ChangePage" Visible="False" />
                                        <br />
                                        <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"> Page </asp:Label>
                                        <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"></asp:Label>
                                        <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"> of </asp:Label>
                                        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                            BorderColor="Transparent"></asp:Label>
                                    </div>
                  </ContentTemplate>
              </asp:UpdatePanel>
            
               
            
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function IAmSelected(source, eventArgs) {
            document.getElementById("hdnitemID").value = eventArgs.get_value().toString();
        }
   
    </script>
</asp:Content>

