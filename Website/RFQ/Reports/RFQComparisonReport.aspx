<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="RFQComparisonReport.aspx.cs" Inherits="RFQ_Reports_RFQComparisonReport" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .myPanelClass {
            height: 200px !important;
        }
    </style>

    <div class="content-header">
        <p>
            RFQ Comparison Report
        </p>
    </div>

    <table>
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <br />
    <br />
    <br />

    <table class="tbl-content" style="padding: 3px; top: -42px;">
        <tr>
            <td>
                <table>
                    <tr>

                        <td class="tdRight">
                            <asp:Label ID="lbid" runat="server" Text="RFQ ID:"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpRFQID" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtRFQID" runat="server" MaxLength="50"
                                        ReadOnly="false"></asp:TextBox>


                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">
                            <asp:Label ID="lbtitle" runat="server" Text="RFQ Title:"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpRFQTitle" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtRFQTitle" runat="server" MaxLength="100"
                                        ReadOnly="false"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        
                        <td class="tdRight">
                            <asp:Label ID="lbfrmdate" runat="server" Text="Prepared Date From:"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <%-- <asp:UpdatePanel ID="UpFromDate" runat="server">
                                <ContentTemplate>--%>


                            <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                Enabled="false"></asp:TextBox>
                            <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                            <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                                TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                            </ajaxToolkit:CalendarExtender>

                            <%-- </ContentTemplate>
                            </asp:UpdatePanel>--%>
                        </td>
                           <td class="tdRight">
                            <asp:Label ID="lbtodate" runat="server" Text="Prepared Date To :"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpEndDate" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                        Enabled="false"></asp:TextBox>
                                    <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                                    </ajaxToolkit:CalendarExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                  
                    <tr>
                        


                     
                    </tr>

                


                </table>



                <table align="center">
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSearch" runat="server" Text="View" OnClick="btnSearch_Click" />
                                    <%-- <asp:Button ID="btnCreate" runat="server" Text="Create" OnClick="btnCreate_Click" />--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td>

                            <asp:ImageButton ID="btnExcel" runat="server" OnClick="btnExcel_Click" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" Style="margin-left: 15px;" ToolTip="Excel" />

                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>


    <asp:UpdatePanel ID="upGrid"  runat="server"  style="margin-top: -3%;" ChildrenAsTriggers="true">
        <ContentTemplate>
            <asp:GridView ID="gvMyRFQListComparison" SkinID="WithOutPaging" ShowFooter="False" runat="server"    Style="width: 100%; overflow-x:scroll;" AutoGenerateColumns="False" EmptyDataText="No Data Found!">
                <Columns>


                    <asp:BoundField HeaderText="RFQ ID" ItemStyle-Wrap="true" DataField="RFQ_Code"  />
                    <asp:BoundField HeaderText="Project" ItemStyle-Wrap="true" DataField="Project_Title" />
                    <asp:BoundField HeaderText="RFQ Title" ItemStyle-Wrap="true" DataField="RFQ_Title" />

                    <asp:BoundField HeaderText="Description" ItemStyle-Wrap="true" DataField="RFQ_Description" />
                    <asp:BoundField HeaderText="Prepare Date" ItemStyle-Wrap="true" DataField="Created_Date" />
                    <asp:BoundField HeaderText="Publish Date" ItemStyle-Wrap="true" DataField="Publishdate"/>
                    <asp:BoundField HeaderText="Last Bid Submission Date" ItemStyle-Wrap="true" DataField="Last Bid Submission Date" />
                      <asp:BoundField HeaderText="Closing Date" ItemStyle-Wrap="true" DataField="Closing_Date" />
                    <asp:BoundField HeaderText="Evaluation Start Date" ItemStyle-Wrap="true" DataField="Evaluation Start Date"  />
                         
                    <asp:BoundField HeaderText="CS Submission Date" ItemStyle-Wrap="true" DataField="CS Submission Date" />
                    <asp:BoundField HeaderText="CS 1st Approval By" ItemStyle-Wrap="true" DataField="Approval1_By_ID" />
                     <asp:BoundField HeaderText="CS 1st Approval Date" ItemStyle-Wrap="true" DataField="Approval1_Date"  />
                    <asp:BoundField HeaderText="CS 2nd Approval By" ItemStyle-Wrap="true" DataField="Approval2_By_ID" />
                        <asp:BoundField HeaderText="CS 2nd Approval Date" ItemStyle-Wrap="true" DataField="Approval2_Date" />
                    <asp:BoundField HeaderText="CS 3rd Approval By" ItemStyle-Wrap="true" DataField="Approval3_By_ID" />
                       <asp:BoundField HeaderText="CS 3rd Approval Date" ItemStyle-Wrap="true" DataField="Approval3_Date"  />
           
                      <asp:BoundField HeaderText="Award Date" ItemStyle-Wrap="true" DataField="Award Date"  />

                </Columns>
                <EmptyDataRowStyle CssClass="emptyrow" />

                <HeaderStyle CssClass="headerstyle2" />
                <FooterStyle CssClass="footerstyle"></FooterStyle>
                <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
            </asp:GridView>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First"
                    Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                    Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" 
                    Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" 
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





    <script type="text/javascript">
        function IAmSelectedEmployeeID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnPreparedByID").value = Result[0].toString();

        }
        function IAmSelected(source, eventArgs) {
            document.getElementById("hdnSupplierID").value = eventArgs.get_value().toString();
        }

    </script>
    </asp:Content>