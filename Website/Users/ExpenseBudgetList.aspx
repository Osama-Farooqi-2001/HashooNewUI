<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true"
    CodeFile="ExpenseBudgetList.aspx.cs" Inherits="ExpenseBudgetList" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Expense Budget List
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table>
                <tr>
                
                    <td class="tdRight " style="width: 100px; display: none;">CRC
                    </td>
                    <td class="tdLeft" style="width: 300px; display: none;">
                        <asp:TextBox ID="txtCRCCode" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acCrcCode" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtCRCCode" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                    </tr>
            </table>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 88px">Status
                    </td>
                    <td style="width: 309px">

                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All"></asp:ListItem>
                            <asp:ListItem Text="Pending Your Action" Selected="true"></asp:ListItem>
                            <asp:ListItem Text="Pending Next Level Action"></asp:ListItem>
                            <asp:ListItem Text="Approved"></asp:ListItem>
                            <asp:ListItem Text="Cancelled"></asp:ListItem>
                        </asp:DropDownList>
                    </td>


                    <td class="tdRight" style="width: 80px">Exp Budget ID
                    </td>
                    <td class="tdLeft" style="width: 330px">
                        <asp:TextBox ID="txtTransactionID" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Sort By
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlSorting" runat="server">
                            <asp:ListItem Text="Expense Budget ID" Value="T"></asp:ListItem>
                            <asp:ListItem Text="Start Date" Value="D"></asp:ListItem>
                            <asp:ListItem Text="Prepared Date" Value="P" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                         
                          
                        <asp:DropDownList ID="ddlSortingExpression" runat="server">
                            <asp:ListItem Text="Ascending" Value="ASC"></asp:ListItem>
                            <asp:ListItem Text="Descending" Value="DESC" Selected="true"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date
                    </td>


                    <td class="tdLeft">

                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="Image" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image">
                        </ajaxToolkit:CalendarExtender>

                    </td>
                </tr>
                <tr>
                  <td class="tdRight">Project
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtProjectID" runat="server"></asp:TextBox>
                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    
                    <td class="tdRight">Records / Page
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPageSize" runat="server" SkinID="small-textboxNumeric" Text="20"></asp:TextBox>
                        <asp:FilteredTextBoxExtender runat="server" ID="fteps" TargetControlID="txtPageSize"
                            ValidChars="1234567890">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                        &nbsp;
                        <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click" />

                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80" Height="23" Style="margin-left: 15px; display: inline; float: right;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />

                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal" DataKeyNames="Expense_Budget_ID">
                    <Columns>
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>                                
                                <a href='<%# "ExpenseBudget.aspx?OperationMode=Edit&SentTo=" + DataBinder.Eval(Container.DataItem,"Sent_To_ID").ToString() + "&EBID=" + DataBinder.Eval(Container.DataItem,"Expense_Budget_ID").ToString() %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Expense_Budget_ID").ToString()%>);"
                                    target="_parent">Select</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                        <asp:BoundField DataField="Transaction_ID" HeaderText="Exp Budg ID"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Category_Name" HeaderText="Item Group Category"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Department"></asp:BoundField>
                        <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>                        
                        <asp:BoundField DataField="Project_ID" HeaderText="Project"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By_ID" HeaderText="Created By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Sent_By" HeaderText="Sent By"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>                        
                        <asp:BoundField DataField="Approval_Status" HeaderText="Approval Status"></asp:BoundField>
                        <asp:BoundField DataField="Is_Active" HeaderText="Active"></asp:BoundField>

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
            <%--            <asp:PostBackTrigger ControlID="btnSave" />
            <asp:PostBackTrigger ControlID="btnNew" />
            <asp:PostBackTrigger ControlID="btnCancel" />--%>
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

    </script>
</asp:Content>
