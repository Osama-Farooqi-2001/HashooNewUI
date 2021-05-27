<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DepartmentCOAMappingReport.aspx.cs" Inherits="FinancialIntegration_Reports_DepartmentCOAMappingReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Department COA Mapping Report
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

                    <td class="tdRight">Company:
                    </td>


                    <td>
                        <asp:Label ID="txtCompany" runat="server"> </asp:Label>
                        <asp:Label ID="txtCompanyid" Visible="false" runat="server"> </asp:Label>
                    </td>

                    <td class="tdRight">Property <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlproperty" runat="server">
                                </asp:DropDownList>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Department 
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlDepartment" runat="server">
                                </asp:DropDownList>
                               
                            </ContentTemplate>
                        </asp:UpdatePanel>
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
                        <asp:BoundField HeaderText="Department Code" ItemStyle-Wrap="true" DataField="DeptCode" />
                        <asp:BoundField HeaderText="Department Name" ItemStyle-Wrap="true" DataField="Name" />
                        <asp:BoundField HeaderText="T-Code" ItemStyle-Wrap="true" DataField="Department_COA_Code" />
                        <asp:BoundField HeaderText="Prepared By" ItemStyle-Wrap="true" DataField="User_ID" />
                        <asp:BoundField HeaderText="Prepared Date" ItemStyle-Wrap="true" DataField="Prepared_Date" />
                        <asp:BoundField HeaderText="Active" ItemStyle-Wrap="true" DataField="Is_Active" />
                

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
