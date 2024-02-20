<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="GatePassReport.aspx.cs" Inherits="GatePassReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Gate Pass Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnGatePassID" runat="server" />
                        <asp:HiddenField ID="hdnOriginID" runat="server" />
                        <asp:HiddenField ID="hdnItemID" runat="server" />
                        <asp:HiddenField ID="hdnIssueTo" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Gate Pass ID</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtGatePassID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Department
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlDepartment" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Return Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlReturnType" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">Item / Article Name</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemID" AutoPostBack="true" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemID" runat="server" ServiceMethod="GetAllItemList"
                            TargetControlID="txtItemID" CompletionListElementID="Div4" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemListID">
                        </asp:AutoCompleteExtender>
                        <div id="Div4">
                        </div>
                    </td>

                    <td class="tdRight">Issue Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRequiredType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlRequiredType_SelectedIndexChanged">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                            <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                            <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Issue To</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtIssueTo" AutoPostBack="true" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceIssueTo" runat="server" ServiceMethod="GetIssueToList"
                            TargetControlID="txtIssueTo" CompletionListElementID="Div5" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedIssueToListID">
                        </asp:AutoCompleteExtender>
                        <div id="Div5">
                        </div>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>

                    <td class="tdRight">Closed</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlClosed" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Closed" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Closed" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Reason
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlReasons" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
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

                    <td class="tdRight">Expected From Date 
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtExpectedReturnDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgExpectedReturnDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceExpectedReturnDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtExpectedReturnDate" Format="dd/MM/yyyy" PopupButtonID="imgExpectedReturnDate">
                        </ajaxToolkit:CalendarExtender>
                    </td>

                    <td></td>
                    <td>
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" />
                    </td>

                </tr>

                <tr>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td class="tdRight">Expected To Date 
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtExpectedReturnToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgExpectedReturnToDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceExpectedReturnToDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtExpectedReturnToDate" Format="dd/MM/yyyy" PopupButtonID="imgExpectedReturnToDate">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>

            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 652px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="90px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">

                <asp:GridView ID="gvGatePassReport" SkinID="WithOutPaging" runat="server" Width="150%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Gate Pass ID">
                            <ItemTemplate>
                                <a href='<%# "/Inventory/Transactions/GatePass.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"Sent_To_UserName") + "&GPID="+ DataBinder.Eval(Container.DataItem,"Gatepass_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Gatepass_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Print">
                            <ItemTemplate>
                                <asp:HyperLink ID="lnkPrint" NavigateUrl='<%# "../Reports/rptGatePass.aspx?Gatepass_ID="+ DataBinder.Eval(Container.DataItem,"Gatepass_ID") %>'
                                    runat="server" Target="_parent">View</asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Version">
                            <ItemTemplate>
                                <a href='<%# "../../Inventory/Reports/GatePassVersioningReport.aspx?GPTID=" + DataBinder.Eval(Container.DataItem, "Transaction_ID")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                    target="_blank">View Version</a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Department" HeaderText="Department"></asp:BoundField>
                        <asp:BoundField DataField="Gatepass_Instructions" HeaderText="Gate Pass Instructions"></asp:BoundField>
                        <asp:BoundField DataField="Is_Returnable" HeaderText="Return Type"></asp:BoundField>
                        <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type"></asp:BoundField>
                        <asp:BoundField DataField="Required_For" HeaderText="Issue To"></asp:BoundField>
                        <asp:BoundField DataField="Reason" HeaderText="Reason"></asp:BoundField>
                        <asp:BoundField DataField="Item_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Item" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
                        <asp:BoundField DataField="GatePass_Qty" HeaderText="Original Quantity"></asp:BoundField>
                        <asp:BoundField DataField="CheckOutQuantity" HeaderText="Check-Out Quantity"></asp:BoundField>
                        <asp:BoundField DataField="ReceivedQuantity" HeaderText="Check-In Quantity"></asp:BoundField>                        
                        <asp:BoundField DataField="BalanceQuantity" HeaderText="Balance Quantity"></asp:BoundField>

                        <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>

                        <asp:BoundField DataField="Expected_Return_Date" HeaderText="Expected Return Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Actual_Return_Date" HeaderText="Actual Return Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>


                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>

                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>

                        <asp:BoundField DataField="Closed" HeaderText="Closed"></asp:BoundField>
                        <asp:BoundField DataField="Status_Name" HeaderText="Status"></asp:BoundField>
                        <asp:BoundField DataField="Last_Approved" HeaderText="Final Approved"></asp:BoundField>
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
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function SelectedItemListID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemID.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemID.ClientID%>").val(name[0].trim())
        }


        function SelectedIssueToListID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=hdnIssueTo.ClientID%>").val(name[0].trim())
            $("#<%=txtIssueTo.ClientID%>").val(name[1].trim())

        }

    </script>
</asp:Content>
