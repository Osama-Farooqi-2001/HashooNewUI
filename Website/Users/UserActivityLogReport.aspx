<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UserActivityLogReport.aspx.cs" Inherits="Users_UserActivityLogReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            User Activity Log Report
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
                    <td class="tdRight  " style="width: 100px">User ID <span class="error">*</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtUserID" runat="server"></asp:TextBox>
                         <asp:RequiredFieldValidator ID="rfvUserID" runat="server" ControlToValidate="txtUserID" ValidationGroup="Search"
                            ErrorMessage="User ID is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>

                        <asp:AutoCompleteExtender ID="aceUserID" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtUserID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>

                    <td class="tdRight  " >Form <span class="error">*</span> </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlFormNames" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlFormNames_SelectedIndexChanged"></asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvFormNames" runat="server" ValidationGroup="Search" ControlToValidate="ddlFormNames" InitialValue="0"
                            ErrorMessage="Form is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </td>
                    
                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" Enabled="false" ></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" TargetControlID="txtFromDate" PopupButtonID="imgFromDate" 
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" Enabled="false"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceToDate" TargetControlID="txtToDate" PopupButtonID="imgToDate" 
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Transaction ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTransactionID" runat="server"></asp:TextBox>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td style="text-align: center">
                        <asp:Button ID="btnSearch" AccessKey="S" ValidationGroup="Search" runat="server" Text="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnReset" AccessKey="R"  runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </td>
                    <%--<td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>--%>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="System_Activity_ID" HeaderText="Activity ID"></asp:BoundField>
                        <asp:BoundField DataField="Transaction_ID" HeaderText="Transaction ID"></asp:BoundField>
                        <asp:BoundField DataField="Activity_Date" HeaderText="Activity Date"></asp:BoundField>
                        <asp:BoundField DataField="Activity_Type" HeaderText="Activity Type"></asp:BoundField>
                        <asp:BoundField DataField="Form_Name" HeaderText="Form ID"></asp:BoundField>
                        <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Sent_Comments" HeaderText="Sent Comments"></asp:BoundField>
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
    </asp:UpdatePanel>
</asp:Content>

