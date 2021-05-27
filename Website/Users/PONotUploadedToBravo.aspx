<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PONotUploadedToBravo.aspx.cs" Inherits="Users_PONotUploadedToBravo" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Purchase Order(s) not Uploaded Onto Bravo
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colsapn="20">

                        <asp:ImageButton runat="server" ID="btnExcel" ToolTip="Export to Excel"
                            ImageUrl="~/App_Themes/Main/img/excel2.jpg" Width="80" Height="23" Style="display: inline; float: right;" AccessKey="E" OnClick="btnExcel_Click" />
                </tr>
            </table>

            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                        <asp:BoundField DataField="PO ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="PREPARED_DATE" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="ISBRAVOUPLOADED" HeaderText="Uploaded onto Bravo"></asp:BoundField>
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
</asp:Content>

