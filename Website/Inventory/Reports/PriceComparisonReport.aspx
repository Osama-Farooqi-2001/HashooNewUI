<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PriceComparisonReport.aspx.cs" Inherits="Inventory_Reports_PriceComparisonReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Price Comparison Report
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
                    
                    <td class="tdRight">Property </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlProperty" SkinID="Inventory" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                    <td class="tdRight">Category <span class="error">*  </span></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlCategoryID" SkinID="Inventory" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator InitialValue="-1" ID="ReqRootCategoryID" Display="Dynamic"
                                    runat="server" ControlToValidate="ddlCategoryID"
                                    Text="Please select category" ErrorMessage="ErrorMessage"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" ErrorMessage="From Date required."></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">To Date <span class="error">*  </span>


                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityToImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityToCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ValidityToImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" ErrorMessage="To Date required."></asp:RequiredFieldValidator>
                    </td>


                </tr>


            </table>
            <table id="tblbutton" align="center" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px;">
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
                        <asp:BoundField HeaderText="Property" ItemStyle-Wrap="true" DataField="Branch_Name" />
                        <asp:BoundField HeaderText="Item / Article Name" ItemStyle-Wrap="true" DataField="Name" />
                        <asp:BoundField HeaderText="UoM" ItemStyle-Wrap="true" DataField="Measurement_Type" />
                        <asp:BoundField HeaderText="Ref Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="RefPrice" />
                        <asp:BoundField HeaderText="Act Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="Act.Price" />
                        <asp:BoundField HeaderText="Variance" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="Variance" />
                        <asp:BoundField HeaderText="Average Price" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}" DataField="AVE.Price" />
                        <asp:BoundField HeaderText="Average Price Var" ItemStyle-Wrap="true" DataFormatString="{0:###,##0.##}"  DataField="AVE.PR.VAR" />
                        <asp:BoundField HeaderText="Prepared Date" ItemStyle-Wrap="true" DataField="date" />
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
</asp:Content>

