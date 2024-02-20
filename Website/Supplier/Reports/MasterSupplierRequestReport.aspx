<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MasterSupplierRequestReport.aspx.cs" Inherits="Supplier_Reports_MasterSupplierRequestReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Supplier Request Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnPreparedBy" runat="server" />
                        <asp:HiddenField ID="hdnSentTo" runat="server" />
                    </td>
                </tr>
                <tr>
                    
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>
                    
                    <td class="tdRight">Transaction ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTransactionID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Supplier Name</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplierName" runat="server"></asp:TextBox>
                    </td>


                    <td class="tdRight">User ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtUserID" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Primary Email
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPrimaryEmail" runat="server"></asp:TextBox>
                    </td>
                    
                    <td class="tdRight">Supplier Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplierCOACode" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Final Approval
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlLastApproved" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Approved" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Prepared By
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPreparedBy" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetEmployeeList"
                            TargetControlID="txtPreparedBy" CompletionListElementID="DivPreparedBy" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeID">
                        </asp:AutoCompleteExtender>
                        <div id="DivPreparedBy">
                        </div>
                    </td>

                </tr>
                <tr>

                    <td class="tdRight">Last Sent To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSentTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSentTo" runat="server" ServiceMethod="GetSentToList"
                            TargetControlID="txtSentTo" CompletionListElementID="DivLastSentTo" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSentToID">
                        </asp:AutoCompleteExtender>
                        <div id="DivLastSentTo">
                        </div>
                    </td>
                    
                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    
                    <td class="tdRight">NT No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtNtNo" runat="server"></asp:TextBox>
                    </td>
                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                    </td>

                </tr>
            </table>
            <table id="tblbutton">
                <tr>
                    <tr>
                        <td class="tdRight" style="width: 725px">
                            <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                        </td>
                        <%--<td style="float: right; margin-left: 2px">--%>
                        <td>
                            <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                                Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                        </td>
                    </tr>
                    <%--<td>
                        <asp:Button ID="btnSearch" AccessKey="S" runat="server" Text="Search" OnClick="btnSearch_Click" />
                    </td>
                    <td style="float: right; margin-left: 2px">
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel.png"
                            Width="27px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>--%>
                </tr>
            </table>
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="250%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal">
                    <Columns>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Transaction ID">
                            <ItemTemplate>
                                <a href='<%# "/Supplier/Transaction/MasterSupplierSetup.aspx?OperationMode=Edit&SUPPID=" + DataBinder.Eval(Container.DataItem, "Supplier_Request_Master_ID") + "&SentTo=" + DataBinder.Eval(Container.DataItem, "Sent_To_UserName") + "&PreparedBy=" + DataBinder.Eval(Container.DataItem, "Prepared_By")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Supplier_Request_Master_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction Id")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField DataField="Jaggaer Code" HeaderText="Jaggaer Code"></asp:BoundField>

                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier Name"></asp:BoundField>
                        
                        <asp:BoundField DataField="Request By Property" HeaderText="Request By Property"></asp:BoundField>

                        <asp:BoundField DataField="User_ID" HeaderText="User ID"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Code" HeaderText="Supplier Code"></asp:BoundField>

                        <asp:BoundField DataField="Supplier Group" HeaderText="Supplier Group"></asp:BoundField>

                        <asp:BoundField DataField="Distributor Name" HeaderText="Distributor Name"></asp:BoundField>
                        <asp:BoundField DataField="Distributor City" HeaderText="Distributor City"></asp:BoundField>
                        <asp:BoundField DataField="Contact_Person" HeaderText="Contact Person"></asp:BoundField>

                        <asp:BoundField DataField="Designation" HeaderText="Designation"></asp:BoundField>
                        <asp:BoundField DataField="CNIC_No" HeaderText="CNIC"></asp:BoundField>
                        <asp:BoundField DataField="Address1" HeaderText="Address1"></asp:BoundField>

                        <asp:BoundField DataField="Address2" HeaderText="Address2"></asp:BoundField>
                        <asp:BoundField DataField="City_Name" HeaderText="City"></asp:BoundField>
                        <asp:BoundField DataField="Mobile_No" HeaderText="Mobile No."></asp:BoundField>

                        <asp:BoundField DataField="Phone_No" HeaderText="Phone No."></asp:BoundField>
                        <asp:BoundField DataField="Fax_No" HeaderText="Fax No."></asp:BoundField>
                        <asp:BoundField DataField="Email" HeaderText="Primary Email"></asp:BoundField>

                        <asp:BoundField DataField="Secondary Email" HeaderText="Secondary Email"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To_Date" HeaderText="Sent To Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        
                        <asp:BoundField DataField="Is_last_Approval" HeaderText="Finally Approved"></asp:BoundField>
                        <asp:BoundField DataField="Pending Action" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Vendor_Category_Name" HeaderText="Supplier Category"></asp:BoundField>

                        <asp:BoundField DataField="Vendor_Type_Name" HeaderText="Supplier Type"></asp:BoundField>

                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Registration_Status_Name" HeaderText="Registration Status"></asp:BoundField>

                        <asp:BoundField DataField="NTN" HeaderText="NTR No."></asp:BoundField>
                        <asp:BoundField DataField="Sales_Tax_No" HeaderText="Sales Tax No."></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Status"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Branch Name"></asp:BoundField>
                        <asp:BoundField DataField="Version" HeaderText="Version"></asp:BoundField>

                        <asp:TemplateField HeaderText="View Version Detail">
                            <ItemTemplate>
                                <a href='<%# "../../Supplier/Reports/SupplierVersionDetailReport.aspx?SuppId=" + DataBinder.Eval(Container.DataItem, "Transaction Id")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction Id")%>);"
                                    target="_blank">View Version</a>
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

    <script type="text/javascript">

        function SelectedEmployeeID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtPreparedBy.ClientID%>").val(name[1].trim())
            $("#<%=hdnPreparedBy.ClientID%>").val(name[2].trim())
        }

        function SelectedSentToID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSentTo.ClientID%>").val(name[1].trim())
            $("#<%=hdnSentTo.ClientID%>").val(name[0].trim())
        }

    </script>

</asp:Content>

