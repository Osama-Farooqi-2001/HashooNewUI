<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="PRKPIReport.aspx.cs" Inherits="Procurement_Reports_PRKPIReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            PR KPI Report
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
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Catalogue/NonCatalogue
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCatNonCat" runat="server">
                            <asp:ListItem Text="--All--" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Catalogue" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Catalogue" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" CssClass="error" ErrorMessage="From Date is required."
                          ControlToValidate="txtFromDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">To Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" CssClass="error" ErrorMessage=" To Date is required."
                          ControlToValidate="txtToDate" Display="Dynamic"></asp:RequiredFieldValidator>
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
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="250%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                            <ItemTemplate>
                                <a href='<%# "../Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ DataBinder.Eval(Container.DataItem,"Sent_To") +"&AMRID="+ DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Administrative_Material_Requisition_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "PR_ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:BoundField DataField="PR_Type" HeaderText="PR Type"></asp:BoundField>
                        <asp:BoundField DataField="Catalogue/NonCatalogue" HeaderText="Catalogue/NonCatalogue"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By_ID" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="PR_Date" HeaderText="PR Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        
                        <asp:BoundField DataField="PR Life Cycle Days" HeaderText="PR Life Cycle Days"></asp:BoundField>
                        <asp:BoundField DataField="PR Till PO Days" HeaderText="PR Till PO Days"></asp:BoundField>

                        <asp:BoundField DataField="Approved1_By_ID" HeaderText="Approved1 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved1_Date" HeaderText="Approved1 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="First_Approval" HeaderText="First Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved2_By_ID" HeaderText="Approved2 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved2_Date" HeaderText="Approved2 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Second_Approval" HeaderText="Second Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved3_By_ID" HeaderText="Approved3 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved3_Date" HeaderText="Approved3 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Third_Approval" HeaderText="Third Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved4_By_ID" HeaderText="Approved4 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved4_Date" HeaderText="Approved4 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Fourth_Approval" HeaderText="Fourth Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved5_By_ID" HeaderText="Approved5 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved5_Date" HeaderText="Approved5 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Fifth_Approval" HeaderText="Fifth Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved6_By_ID" HeaderText="Approved6 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved6_Date" HeaderText="Approved6 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Six_Approval" HeaderText="Sixth Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved7_By_ID" HeaderText="Approved7 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved7_Date" HeaderText="Approved7 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Seven_Approval" HeaderText="Seventh Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved8_By_ID" HeaderText="Approved8 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved8_Date" HeaderText="Approved8 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>                        
                        <asp:BoundField DataField="Eight_Approval" HeaderText="Eight Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved9_By_ID" HeaderText="Approved9 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved9_Date" HeaderText="Approved9 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>                        
                        <asp:BoundField DataField="Ninth_Approval" HeaderText="Ninth Approval" DataFormatString="{0:N0}"></asp:BoundField>

                        <asp:BoundField DataField="Approved10_By_ID" HeaderText="Approved10 By"></asp:BoundField>
                        <asp:BoundField DataField="Approved10_Date" HeaderText="Approved10 Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>                        
                        <asp:BoundField DataField="Tenth_Approval" HeaderText="Tenth Approval" DataFormatString="{0:N0}"></asp:BoundField>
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
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

    </script>
</asp:Content>
