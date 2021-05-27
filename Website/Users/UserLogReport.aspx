<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="UserLogReport.aspx.vb" Inherits="UserLogReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtLogReport" runat="server">
        <ContentTemplate>
            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            <div class="content-header">
                <p>User Log Report</p>
            </div>

          <%--  <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>--%>
            <table class="tbl-content">
                <tr>
                    <td class="tdRight">User ID <span class="error">*</span></td>
                    <td>
                        <asp:DropDownList ID="ddlUserID" runat="server"></asp:DropDownList>
                    </td>
                    <td class="tdRight">From Date 
                        <%--<span class="error">*</span>--%>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"> </asp:TextBox>
                        <asp:Image ID="Image3" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender4" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="Image3"></ajaxToolkit:CalendarExtender>
                    </td>
                    <td class="tdRight">To Date 
                        <%--<span class="error">*</span>--%>
                    </td>
                    <td style="padding-right: 10px">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"> </asp:TextBox>
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="Image1"></ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" CssClass="button" Text="View"></asp:Button></td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <asp:GridView ID="gvList" runat="server" DataKeyNames="User_Log_Detail_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="false">
                <Columns>
                    <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                    <asp:BoundField DataField="User_Log_Detail_ID" HeaderText="ID"></asp:BoundField>
                    <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                    <asp:BoundField DataField="IP_Address" HeaderText="IP Address"></asp:BoundField>
                    <asp:BoundField DataField="LoginMessages" HeaderText ="Login Messages" ></asp:BoundField>
                    <asp:BoundField DataField="Login_Status" HeaderText ="Login Status" ></asp:BoundField>
                    
                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Login_Date" HeaderText="Login Date"></asp:BoundField>
                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Logout_Date" HeaderText="Logout Date"></asp:BoundField>
                </Columns>
            </asp:GridView>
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
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

