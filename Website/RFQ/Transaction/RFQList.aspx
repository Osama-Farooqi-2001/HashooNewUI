  <%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RFQList.aspx.cs" Inherits="RFQ_Transaction_RFQList" EnableEventValidation="false" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <style type="text/css">
        .myPanelClass {
            height: 200px !important;
        }
    </style>
   
    <div class="content-header">
        <p>
            RFQ List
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
  
   <table class="tbl-content" style="padding: 3px; top: -50px;">
        <tr>
            <td>
                <table>
                    <tr>
                        <td class="tdRight">View </td>
                        <td>
                            <asp:UpdatePanel ID="upRFQStatus" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlRFQStatus" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="lbrstatus" runat="server" Text="RFQ Status"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpStatus" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStatus" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel> 
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="Label2" runat="server" Text="Project"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtproject" runat="server" MaxLength="100"
                                        ReadOnly="false"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>


                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lbtitle" runat="server" Text="RFQ Title"></asp:Label>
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
                            <asp:Label ID="lbfrmdate" runat="server" Text="Prepared Date From"></asp:Label>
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
                            <asp:Label ID="lblclosing" runat="server" Text="Closing Date From"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtclosingdatefrom" runat="server" MaxLength="10" SkinID="small-textbox"
                                        Enabled="false"></asp:TextBox>
                                    <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtclosingdatefrom" Format="dd/MM/yyyy" PopupButtonID="Image1">
                                    </ajaxToolkit:CalendarExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="lblPublication" runat="server" Text="Publication Date From"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtPublicationfrom" runat="server" MaxLength="10" SkinID="small-textbox"
                                        Enabled="false"></asp:TextBox>
                                    <asp:Image ID="Image3" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="CalendarExtender3" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtPublicationfrom" Format="dd/MM/yyyy" PopupButtonID="Image3">
                                    </ajaxToolkit:CalendarExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                       
                        <td class="tdRight">
                            <asp:Label ID="lbid" runat="server" Text="RFQ ID"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpRFQID" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtRFQID" runat="server" MaxLength="50"
                                        ReadOnly="false"></asp:TextBox>


                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <%--<td style="width: 60px" colspan="2"></td>--%>

                        <td class="tdRight">
                            <asp:Label ID="lbtodate" runat="server" Text="Prepared Date To"></asp:Label>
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

                        <td class="tdRight">
                            <asp:Label ID="Label1" runat="server" Text="Closing Date To"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtClosingto" runat="server" MaxLength="10" SkinID="small-textbox"
                                        Enabled="false"></asp:TextBox>
                                    <asp:Image ID="Image2" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtClosingto" Format="dd/MM/yyyy" PopupButtonID="Image2">
                                    </ajaxToolkit:CalendarExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="lblPublicationTo" runat="server" Text="Publication Date To"></asp:Label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <ContentTemplate>


                                    <asp:TextBox ID="txtPublicationTo" runat="server" MaxLength="10" SkinID="small-textbox"
                                        Enabled="false"></asp:TextBox>
                                    <asp:Image ID="Image4" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="CalendarExtender4" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtPublicationTo" Format="dd/MM/yyyy" PopupButtonID="Image4">
                                    </ajaxToolkit:CalendarExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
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
  

 
     <asp:TabContainer ID="TabContainerMyRFQ" runat="server" ActiveTabIndex="0" >
        <ajaxToolkit:TabPanel runat="server" ID="TPMyRFQ" HeaderText="RFQ" OnClientActiveTabChanged="fillGVList">
            <ContentTemplate> 
                <asp:UpdatePanel ID="upGrid" runat="server" ChildrenAsTriggers="true">
                    <ContentTemplate>
                        <asp:GridView ID="gvMyRFQList" SkinID="WithOutPaging" DataKeyNames="RFQ_ID" OnRowDataBound="gvMyRFQList_RowDataBound" OnSelectedIndexChanged="gvMyRFQList_SelectedIndexChanged" ShowFooter="False" runat="server" Style="width: 104%;" AutoGenerateColumns="False" EmptyDataText="No Data Found!">
                            <Columns>
                          

                                <asp:BoundField HeaderText="ID " ItemStyle-Wrap="true" DataField="RFQ_ID" Visible="false" />
                                <asp:BoundField HeaderText="RFQ ID" ItemStyle-Wrap="true" DataField="RFQ_Code" />
                                <asp:BoundField HeaderText="RFQ Title" ItemStyle-Wrap="true" DataField="RFQ_Title" />

                                <asp:BoundField HeaderText="Project" ItemStyle-Wrap="true" DataField="Project_Title" />
                                <asp:BoundField HeaderText="Response Status" ItemStyle-Wrap="true" DataField="ResponseStatus" />
                                <asp:BoundField HeaderText="RFQ Status" ItemStyle-Wrap="true" DataField="RFQStatus" ItemStyle-Width="6%" />
                                <asp:BoundField HeaderText="Department" ItemStyle-Wrap="true" DataField="DepartmentName" ItemStyle-Width="15%" />
                                <asp:BoundField HeaderText="Publication Date" ItemStyle-Wrap="true" DataField="Auto_Publication_Date" />
                                <asp:BoundField HeaderText="Closing Date" ItemStyle-Wrap="true" DataField="Closing_Date" ItemStyle-Width="11%" />

                                
                                <asp:BoundField HeaderText="Supplier Access" ItemStyle-Wrap="true" DataField="Type_Of_Supplier_Access" ItemStyle-Width="20%" />

                                <asp:BoundField HeaderText="Prepared By" ItemStyle-Wrap="true" DataField="Created_By_Name" />
                                <asp:BoundField HeaderText="Prepared Date" ItemStyle-Wrap="true" DataField="Created_Date" ItemStyle-Width="11%" />
                                <asp:BoundField HeaderText="Modified By" ItemStyle-Wrap="true" DataField="Modified_By_Name" />
                                <asp:BoundField HeaderText="Modified Date" ItemStyle-Wrap="true" DataField="Modified_Date" ItemStyle-Width="20%" />

                                <asp:BoundField HeaderText="Active" ItemStyle-Wrap="true" DataField="Active" />


                            </Columns>
                            <EmptyDataRowStyle CssClass="emptyrow" />

                            <HeaderStyle CssClass="headerstyle2" />
                            <FooterStyle CssClass="footerstyle"></FooterStyle>
                            <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                            <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                        </asp:GridView>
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

                         
                        <asp:GridView ID="gvSupplier" SkinID="WithOutPaging" DataKeyNames="RFQ_ID" runat="server" EmptyDataText="No Data Found!">
                            <Columns>
                                
                                <asp:BoundField HeaderText="RFQ ID" DataField="RFQ_Code" />
                                <asp:BoundField HeaderText="RFQ Title" DataField="RFQ_Title" />
                                <asp:BoundField HeaderText="Project Title" DataField="Project_Title" />
                                <asp:BoundField HeaderText="RFQ Status" DataField="" />
                                <asp:BoundField HeaderText="RFQ Closing Date/Time" DataField="" />
                            </Columns>
                        </asp:GridView>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </ContentTemplate>
        </ajaxToolkit:TabPanel>
        <ajaxToolkit:TabPanel runat="server" Visible="false" ID="TPRFQOpenToAllSupplier" HeaderText="RFQ Open To All Suppliers" >
            <ContentTemplate>
                <asp:UpdatePanel ID="upOpenToallSupplier" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvOpenToallSupplier" SkinID="WithOutPaging" DataKeyNames="RFQ_ID" OnRowCommand="gvOpenToallSupplier_RowCommand" OnRowDataBound="gvOpenToallSupplier_RowDataBound" OnSelectedIndexChanged="gvOpenToallSupplier_SelectedIndexChanged" runat="server" EmptyDataText="No Data Found!" ShowFooter="False" AutoGenerateColumns="False">
                            <Columns>

                                <asp:BoundField HeaderText="RFQ ID" DataField="RFQ_Code" />
                                <asp:BoundField HeaderText="RFQ Title" DataField="RFQ_Title" />
                                <asp:BoundField HeaderText="Project" DataField="Project_Title" />
                                <asp:BoundField HeaderText="Publication Date" ItemStyle-Wrap="true" DataField="Auto_Publication_Date" />
                                <asp:BoundField HeaderText="RFQ Closing Date" DataField="Closing_Date" />
                                <asp:BoundField HeaderText="Prepared By" ItemStyle-Wrap="true" DataField="Created_By_Name" />
                                <asp:BoundField HeaderText="Prepared Date" ItemStyle-Wrap="true" DataField="Created_Date" ItemStyle-Width="19%" />
                                <asp:BoundField HeaderText="RFQ Status" DataField="RFQ_Status" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Button ID="btnSelfInvite" CommandName="Add" style="width: 100%;" runat="server" CommandArgument='<%#Eval("RFQ_ID")%>' Text="Express Interest" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataRowStyle CssClass="emptyrow" />
                            <HeaderStyle CssClass="headerstyle2" />
                            <FooterStyle CssClass="footerstyle"></FooterStyle>
                            <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                            <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                        </asp:GridView>
                        <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                            <asp:Button ID="btnFirstOpenToallSupplier" runat="server" Text="<<" CssClass="button" CommandName="First"
                                OnCommand="ChangePageOpenToallSupplier" Visible="False" />
                            <asp:Button ID="btnPreviousOpenToallSupplier" runat="server" Text="<" CssClass="button" CommandName="Previous"
                                OnCommand="ChangePageOpenToallSupplier" Visible="False" />
                            <asp:Button ID="btnNextOpenToallSupplier" runat="server" Text=">" CssClass="button" CommandName="Next"
                                OnCommand="ChangePageOpenToallSupplier" Visible="False" />
                            <asp:Button ID="btnLastOpenToallSupplier" runat="server" Text=">>" CssClass="button" CommandName="Last"
                                OnCommand="ChangePageOpenToallSupplier" Visible="False" />
                            <br />
                            <asp:Label ID="lblPageText1OpenToallSupplier" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent"> Page </asp:Label>
                            <asp:Label ID="lblCurrentPageOpenToallSupplier" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent"></asp:Label>
                            <asp:Label ID="lblPageText2OpenToallSupplier" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent"> of </asp:Label>
                            <asp:Label ID="lbltotalPagesOpenToallSupplier" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

            </ContentTemplate>
        </ajaxToolkit:TabPanel>
       
    </asp:TabContainer>

    <script type="text/javascript">
        function IAmSelectedEmployeeID(source, eventArgs) {
            var Result = eventArgs.get_value().toString().split('|');
            document.getElementById("hdnPreparedByID").value = Result[0].toString();

        }

    </script>

</asp:Content>
