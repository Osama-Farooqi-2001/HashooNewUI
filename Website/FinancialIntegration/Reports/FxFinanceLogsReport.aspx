<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FxFinanceLogsReport.aspx.cs" Inherits="FinancialIntegration_Reports_FxFinanceLogsReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Fx Finance Logs Report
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


                    <td class="tdRight">Property <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlproperty" runat="server" Enabled="false">
                                </asp:DropDownList>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">JV Type 
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlJvType" runat="server">
                                    <asp:ListItem Text="Success" Value ="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Failure" Value ="500"></asp:ListItem>
                                </asp:DropDownList>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">From Date <%--<span class="error">*  </span>--%>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ErrorMessage="From Date is required." ControlToValidate="txtFromDate"></asp:RequiredFieldValidator>--%>
                    </td>

                    <td class="tdRight">To Date <%--<span class="error">*  </span>--%>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvToDate" runat="server" ErrorMessage="To Date is required." ControlToValidate="txtToDate"></asp:RequiredFieldValidator>--%>
                    </td>


                </tr>


            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 700px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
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
                        <asp:BoundField HeaderText="Log Date" ItemStyle-Wrap="true" DataField="Logdate" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}" />
                        <asp:BoundField HeaderText="Status Code" ItemStyle-Wrap="true" DataField="Statuscode" />
                        <asp:BoundField HeaderText="Request Body" ItemStyle-Wrap="true" DataField="Requestbody" HeaderStyle-Wrap="true" />
                        <asp:BoundField HeaderText="Response Message" ItemStyle-Wrap="true" DataField="Responsemessage" HeaderStyle-Wrap="true" />
                        <asp:BoundField HeaderText="Last Process" ItemStyle-Wrap="true" DataField="Lastprocess" HeaderStyle-Wrap="true" />
                        <asp:BoundField HeaderText="Failure Attempt" ItemStyle-Wrap="true" DataField="Failureattempt" />
                        <asp:BoundField HeaderText="Data Modified" ItemStyle-Wrap="true" DataField="IsDirty" DataFormatString="{0:Yes/No}" />
                        <asp:BoundField HeaderText="Property Name" ItemStyle-Wrap="true" DataField="Branch_Name" />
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
