<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ReOrderStockReport.aspx.cs" Inherits="Inventory_Reports_ReOrderStockReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Reorder Stock Report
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

                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Group/Category
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCategory" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStore" runat="server">
                        </asp:DropDownList>
                    </td>
                    
                </tr>
                <tr>
                    <td class="tdRight">Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceDate" CssClass="MyCalendar" runat="server" TargetControlID="txtDate" Format="dd/MM/yyyy" PopupButtonID="imgDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvDate" runat="server" CssClass="error" ErrorMessage="Date is required."
                            ControlToValidate="txtDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>

                    <td colspan="3">
                        <asp:CheckBox ID="ChkMinStock" Text="SOH less than Min Stock" AutoPostBack="true" OnCheckedChanged="ChkMinStock_CheckedChanged" runat="server" />
                        <asp:CheckBox ID="ChkMaxStock" Text="SOH less than Max Stock" AutoPostBack="true" OnCheckedChanged="ChkMaxStock_CheckedChanged" runat="server" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 560px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" OnClick="btnSearch_Click" runat="server" Text="View" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>
                        <asp:BoundField DataField="Store" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="Over_Group" HeaderText="Over Group"></asp:BoundField>
                        <asp:BoundField DataField="Major_Group" HeaderText="Major Group"></asp:BoundField>
                        <asp:BoundField DataField="Item_Group" HeaderText="Item Group"></asp:BoundField>
                        <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Article_Name" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Stock_Avail" HeaderText="Stock On Hand" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Min_Stock" HeaderText="Min Stock" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="Poten_Stock" HeaderText="Max Level" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="On_Order" HeaderText="On Order" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="To_Order" HeaderText="Reorder Level" DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="30_Days_Cons" HeaderText="30 Days Cons." DataFormatString="{0:N2}"></asp:BoundField>
                        <asp:BoundField DataField="365_Days_Cons" HeaderText="365 Days Cons." DataFormatString="{0:N2}"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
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
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

    </script>
</asp:Content>
