<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="NonBudgetedReport.aspx.vb" Inherits="Procurement_Reports_NonBudgetedReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">

    <div class="content-header">
        <p>
            Non Budgeted Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">PR ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtPRID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight " style="width: 100px">CRC
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtCRCCode" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceCRC" BehaviorID="ace" TargetControlID="txtCRCCode" ServiceMethod="GetCRCCodeList"
                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" runat="server" />
                         
                    </td>
                </tr>
                <tr>
                    <td class="tdRight " style="width: 100px">Item ID
                    </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtItemID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItem" BehaviorID="aceA" TargetControlID="txtItemID" ServiceMethod="GetItemList" OnClientItemSelected="IAmSelectedSendTo"                                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" runat="server" />
                         
                    </td>
                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                   <%-- <td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>--%>

                        <td  class="tdRight" style="width:560px" >
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td   >
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                             width="80px" Height="23px"   Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal" >
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                         <asp:TemplateField HeaderText="PR ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                  <a style="font-size:11px" href='<%# "../../Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID="+ Eval("Transaction_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                    target="_parent"> <%#Eval("Transaction_ID") %>  </a>          
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:BoundField DataField="Transaction_ID" HeaderText="PR ID"></asp:BoundField>--%>
                        <asp:BoundField DataField="CRC_Code" HeaderText="CRC"></asp:BoundField>
                        <asp:BoundField DataField="Material_Required_Date" HeaderText="Required Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Item Name"></asp:BoundField>
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,###}" ></asp:BoundField>
                        <asp:BoundField DataField="Total Price" HeaderText="Total Price" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                        <asp:BoundField DataField="Initiator_NAME" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="OrderFor_NAME" HeaderText="Order For"></asp:BoundField>
                        <asp:BoundField DataField="Justification" HeaderText="Justification"></asp:BoundField>
                        <asp:BoundField DataField="FinacialApprover_NAME" HeaderText="Finacial Approver"></asp:BoundField>
                        <asp:BoundField DataField="Approved1_Date" HeaderText="Finacial Approved Date" DataFormatString="{0:dd/MM/yyyy}" ></asp:BoundField>
                        <asp:BoundField DataField="NonBudgetedApprover_NAME" HeaderText="Non Budgeted Approver"></asp:BoundField>
                        <asp:BoundField DataField="Approved4_Date" HeaderText="Non Budget Approved Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Status_Name" HeaderText="Status"></asp:BoundField>
                        <asp:BoundField DataField="Last_Sent_To" HeaderText="Last Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Last_Sent_Date" HeaderText="Last Sent Date"></asp:BoundField>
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
                <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                    Visible="False" />
                <br />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/jscript">
        function IAmSelectedSendTo(source, eventArgs) {
            
            //            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
            //source._element.value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            var name = source._element.value.split('|');
            source._element.value = name[0].trim();
        }
    </script>
</asp:Content>

