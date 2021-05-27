<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="OFAMAdditionReport.aspx.cs" Inherits="Inventory_Reports_OFAMAdditionReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            OFAM Addition Report</p>
    </div>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="tbl-content">
                <tr>
                    <td>
                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                    <td class="tdRight">
                        To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="ceToDate" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"
                            runat="server">
                        </ajaxToolkit:CalendarExtender>
                        <asp:ImageButton ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                     <td  class="tdRight" style="width:560px" >
                            <asp:Button ID="btnView" runat="server" Text="Veiw" OnClick="btnView_Click" />
                    </td>
                    <td >
                        <asp:ImageButton ID="btnExcel" Visible="false" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            width="80px" Height="23px"   Style="margin-left: 15px;"  OnClick="btnExcel_Click" ToolTip="Export to Excel" />
                    </td>

                    <td align="center">
                    

                        
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" SkinID="WithOutPaging" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="Issue_ID" HeaderText="Issue ID"></asp:BoundField>
                        <asp:BoundField DataField="OFAMS_Transaction_ID" HeaderText="OFAMS ID">
                        </asp:BoundField>
                        <asp:BoundField DataField="Date" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}">
                        </asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Item Name"></asp:BoundField>
                        <asp:BoundField DataField="Asset_Code" HeaderText="Asset Code"></asp:BoundField>
                        
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:###,###.##}" ></asp:BoundField>
                        <asp:BoundField DataField="Tag_Number" HeaderText="Tag Number"></asp:BoundField>
                        <asp:BoundField DataField="OFAMS_Status" HeaderText="OFAMS Status"></asp:BoundField>
                        <asp:BoundField DataField="OFAMS_Status_Desc" HeaderText="OFAMS Status Description">
                        </asp:BoundField>
                        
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
</asp:Content>
