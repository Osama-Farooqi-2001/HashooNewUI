<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="ExpenseBudgetReport.aspx.cs" Inherits="ExpenseBudgetList" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style>
        .PnlDesign {
            border: solid 1px #000000;
            height: 150px;
            width: 330px;
            overflow-y: scroll;
            background-color: #EAEAEA;
            font-size: 15px;
            font-family: Arial;
        }

        .txtbox {
            background-image: url(../images/drpdwn.png);
            background-position: right top;
            background-repeat: no-repeat;
            cursor: pointer;
            cursor: hand;
        }
    </style>
    <div class="content-header">
        <p>
            Expense Budget Report</p>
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
                    <td class="tdRight " style="width: 100px">
                        CRC
                    </td>
                    <td class="tdLeft" style="width: 350px">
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
                    <td class="tdRight">Item</td>
                    <td>
                        <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox>

                        <asp:PopupControlExtender ID="pcetxtDescription" runat="server"
                            Enabled="True" ExtenderControlID="" TargetControlID="txtDescription"
                            PopupControlID="Panel1" OffsetY="22">
                        </asp:PopupControlExtender>

                        <asp:Panel ID="Panel1" runat="server" CssClass="ah-multiTextSelect" Direction="LeftToRight" ScrollBars="Auto" BackColor="#CCCCCC" Style="display: none">

                            <asp:CheckBoxList ID="CheckBoxList1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="CheckBoxList1_SelectedIndexChanged"></asp:CheckBoxList>

                        </asp:Panel>


                    </td>
                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" ValidationGroup="Search"></asp:TextBox>
                        <asp:RequiredFieldValidator runat="server" ErrorMessage="Required" ControlToValidate="txtFromDate"></asp:RequiredFieldValidator>

                        <asp:ImageButton ID="Image" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image">
                        </ajaxToolkit:CalendarExtender>

                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" ValidationGroup="Search"></asp:TextBox>
                        <asp:RequiredFieldValidator runat="server" ErrorMessage="Required" ControlToValidate="txtToDate"></asp:RequiredFieldValidator>

                        <asp:ImageButton ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1">
                        </ajaxToolkit:CalendarExtender>

                    </td>
                </tr>
            </table>            
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
<%--                    <td align="center" colspan="2">
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23"  Style="display:inline;float:right;" OnClick="btnExcel_Click" ToolTip="Export to Excel" />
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
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvReport" runat="server" Width="100%" EmptyDataText="No Data Found!"  SkinID="WithOutPaging"
                    ShowFooter="true" AutoGenerateColumns="False" GridLines="Horizontal" >
                    <Columns>
                        <%--<asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>--%>
                        <asp:BoundField DataField="Transaction_ID" HeaderText="Exp Budg ID"></asp:BoundField>
                        <asp:BoundField DataField="Budget_Type_Name" HeaderText="Budget Type"></asp:BoundField>
                        <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}">
                        </asp:BoundField>
                        <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}">
                        </asp:BoundField>
                        <asp:BoundField DataField="CRC_Code" HeaderText="CRC"></asp:BoundField>
                        <asp:BoundField DataField="Project_ID" HeaderText="Project"></asp:BoundField>
                        <asp:BoundField DataField="SL_Code" HeaderText="SL Code"></asp:BoundField>
                        <%--<asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Item" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <FooterTemplate>
                                Grand Total
                            </FooterTemplate>
                            <ItemTemplate>
                                <%#Eval("Description")%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:BoundField DataField="Amount" HeaderText="Budget Amount" DataFormatString="{0:###,###.00}">
                        </asp:BoundField>--%>
                        <%--<asp:BoundField DataField="EXpense_Pending_Amount" HeaderText="Utilized Amount" DataFormatString="{0:###,###.##}">
                        </asp:BoundField>--%>
                        <%--<asp:BoundField DataField="Is_Active" HeaderText="Active"></asp:BoundField>--%>

                        <asp:TemplateField HeaderText="Budget Allocated" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <FooterTemplate>
                                <%--<%#String.Format("{0:N}", ViewState["sumBudgetAmount"])%>--%>
                                <%#ViewState["sumBudgetAmount"]%>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%# Convert.ToInt64( Eval("Amount"))%>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Budget Utilized" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <FooterTemplate>
                                <%--<%#String.Format("{0:N}", ViewState["SUM_Budget_Utilized"])%>--%>
                                <%# ViewState["SUM_Budget_Utilized"]%>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%# Convert.ToInt64(Eval("Budget_Utilized")) %>
                            </ItemTemplate>
                        </asp:TemplateField>

                           <asp:TemplateField HeaderText="Budget Balance" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <FooterTemplate>
                                <%#ViewState["SUM_AMount"]%>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%#Convert.ToInt64( Eval("Amount")) - Convert.ToInt64( Eval("Budget_Utilized"))%>
                                 <%--Eval("EXpense_Pending_Amount") --%>
                            </ItemTemplate>
                        </asp:TemplateField>

            
                    </Columns>
                    
                    
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

    </script>
</asp:Content>
