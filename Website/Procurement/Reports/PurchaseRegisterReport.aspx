<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PurchaseRegisterReport.aspx.cs" Inherits="Procurement_Reports_PurchaseRegisterReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Purchase Register Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                   

                    

                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" CssClass="error" ErrorMessage="From Date is required."
                          ControlToValidate="txtFromDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">To Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" CssClass="error" ErrorMessage=" To Date is required."
                          ControlToValidate="txtToDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                     <td class="tdRight">Supplier
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetSupplierList"
                            TargetControlID="txtSupplier" CompletionListElementID="Div5" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierID">
                        </asp:AutoCompleteExtender>
                        <div id="Div5">
                        </div>
                         <asp:HiddenField ID="hdnSupplier" runat="server" />
                    </td>

                   <%-- <td class="tdRight" id="tdStore" runat="server">Cost Center/ Store
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtStore" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceStore" runat="server" ServiceMethod="GetStoreList"
                            TargetControlID="txtStore" CompletionListElementID="Div6" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedStoreID">
                        </asp:AutoCompleteExtender>
                        <div id="Div6">
                        </div>
                         <asp:HiddenField ID="hdnStore" runat="server"  />
                    </td>--%>
                     <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStore" runat="server" OnSelectedIndexChanged="ddlStore_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                     <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                   <%-- <td class="tdLeft">
                        <asp:TextBox ID="txtProperty" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetPropertyList"
                            TargetControlID="txtProperty" CompletionListElementID="Div7" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedPropertyID">
                        </asp:AutoCompleteExtender>
                        <div id="Div7">
                        </div>
                         <asp:HiddenField ID="hdnProperty" runat="server" />
                    </td>--%>
                    
                </tr>
            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S"  runat="server" Text="View" OnClick="btnSearch_Click"  />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server"  ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" OnClick="btnExcel_Click" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
         <div class="gridscroll">
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="250%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                         
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name"></asp:BoundField>

                         <asp:BoundField DataField="Store" HeaderText="Store"></asp:BoundField>
                        
                        <asp:BoundField DataField="Delivery Note" HeaderText="Delivery Note"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date"></asp:BoundField>
                        
                        <asp:BoundField DataField="Order Date" HeaderText="Order Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        
                        <asp:BoundField DataField="Article No" HeaderText="Article No"></asp:BoundField>
                        

                        <asp:BoundField DataField="Article" HeaderText="Article"></asp:BoundField>
                       
                        <asp:BoundField DataField="Unit" HeaderText="Unit" ></asp:BoundField>

                        <asp:BoundField DataField="QTY" HeaderText="QTY"></asp:BoundField>
                       
                        <asp:BoundField DataField="Price" HeaderText="Price" ></asp:BoundField>
                         <asp:BoundField DataField="Total Price" HeaderText="Total Price" ></asp:BoundField>

                        <asp:BoundField DataField="Order No" HeaderText="Order No."></asp:BoundField>
                       
                        <asp:BoundField DataField="Request No" HeaderText="Request No." ></asp:BoundField>

                          <asp:BoundField DataField="User" HeaderText="User" ></asp:BoundField>

                       
                       
                        
                         <asp:BoundField DataField="Last Purchase Price" HeaderText="Last Purchase Price" Visible="false"></asp:BoundField>
                         <asp:BoundField DataField="Last Receiving Date" HeaderText="Last Receiving Date" Visible="false"></asp:BoundField>
                      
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
                    <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next"
                        OnCommand="ChangePage" Visible="False" />
                    <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last"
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
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel"  />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function SelectedSupplierID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim())
            $("#<%=hdnSupplier.ClientID%>").val(name[0].trim())
        }

       


    </script>
</asp:Content>
