<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FXJVRepush.aspx.cs" Inherits="FinancialIntegration_Reports_FxJVRepush" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Fx Finance JV Repush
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


                    <%--                    <td class="tdRight">From Date 
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                    </td>--%>

                    <td class="tdRight">To Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ErrorMessage="To Date is required." ControlToValidate="txtToDate"></asp:RequiredFieldValidator>
                    </td>

                </tr>

            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td class="tdRight" style="width: 600px;">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td class="tdRight" style="width: 150px;">
                        <asp:Button ID="btnRepush" runat="server" Text="Repush Data" OnClick="btnRepush_Click" />
                    </td>
                    <td class="tdRight" style="width: 50px;">
                    <td>
                        <asp:Button ID="btnExportJson" runat="server" Text="Export JSON Request" OnClick="btnExportJson_Click" />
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
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExportJson" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

     
    </script>
</asp:Content>
