<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="PurchaseOrderReport.aspx.cs" Inherits="PurchaseOrderReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Purchase Order Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnPreparedBy" runat="server" />
                        <asp:HiddenField ID="hdnItems" runat="server" />
                        <asp:HiddenField ID="hdnSentTo" runat="server" />
                        <asp:HiddenField ID="hdnSupplier" runat="server" />
                        <asp:HiddenField ID="hdnMajorGroup" runat="server" />
                        <asp:HiddenField ID="hdnOverGroup" runat="server" />
                        <asp:HiddenField ID="hdnItemGroup" runat="server" />
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Prepared By
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPreparedBy" ReadOnly="true" runat="server" CssClass="txtbox"></asp:TextBox>
                        <%--<asp:HiddenField ID="hdnPrepared" runat="server" />--%>
                        <%--<asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetEmployeeList"
                            TargetControlID="txtPreparedBy" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>--%>
                        <asp:Panel ID="PnlPrepared" runat="server" CssClass="PnlDesignBranches">
                            <asp:CheckBoxList ID="cblPrepared" runat="server" DataTextField="Employee_Name" DataValueField="User_ID" AutoPostBack="true" OnTextChanged="cblPrepared_TextChanged">
                            </asp:CheckBoxList>

                        </asp:Panel>

                        <br />
                        <asp:PopupControlExtender ID="PcePrepared" runat="server" TargetControlID="txtPreparedBy"
                            PopupControlID="PnlPrepared" Position="Bottom">
                        </asp:PopupControlExtender>
                    </td>

                    <td class="tdRight">Budget Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlBudgeted" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Budgeted" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Budgeted" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ErrorMessage="From Date is required." ControlToValidate = "txtFromDate"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Catalogue
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCatalogue" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Catalogue" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Catalogue" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Expenditure Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpenditure" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPRType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">PO Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPRType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPRType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">To Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityToImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityToCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ValidityToImage">
                        </ajaxToolkit:CalendarExtender>
                        <%--<asp:RequiredFieldValidator ID="rfvToDate" runat="server" ErrorMessage="To Date is required." ControlToValidate="txtToDate"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Article
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItems" runat="server" ServiceMethod="GetItemList"
                            TargetControlID="txtItem" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>
                    <td class="tdRight">Last Sent To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSentTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSentTo" runat="server" ServiceMethod="GetSentToList"
                            TargetControlID="txtSentTo" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSentToID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>
                    </td>

                    <td class="tdRight">Pending Action
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPendingAction" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Supplier
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetSupplierList"
                            TargetControlID="txtSupplier" CompletionListElementID="Div5" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierID">
                        </asp:AutoCompleteExtender>
                        <div id="Div5">
                        </div>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">PO ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPOID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStatus" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="3"></asp:ListItem>
                        </asp:DropDownList>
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

                    <td class="tdRight">Close
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlClosed" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Closed" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Closed" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Over Group
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtOverGroup" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceOverGroup" runat="server" ServiceMethod="GetOverGroupCategoryList"
                            TargetControlID="txtOverGroup" CompletionListElementID="Div4" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOverGroupCategoryID">
                        </asp:AutoCompleteExtender>
                        <div id="Div4">
                        </div>
                    </td>

                    <td class="tdRight">Major Group
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtGroupCategory" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceGroupCategory" runat="server" ServiceMethod="GetMajorGroupCategoryList"
                            TargetControlID="txtGroupCategory" CompletionListElementID="Div6" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedMajorGroupCategoryID">
                        </asp:AutoCompleteExtender>
                        <div id="Div6">
                        </div>
                    </td>

                    <td class="tdRight">Item Group
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemGroup" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemGroup" runat="server" ServiceMethod="GetItemGroupCategoryList"
                            TargetControlID="txtItemGroup" CompletionListElementID="Div7" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemGroupCategoryID">
                        </asp:AutoCompleteExtender>
                        <div id="Div7">
                        </div>
                    </td>

                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" /></td>
                </tr>
                <%--hussain code for cer type Aug-22--%>
                <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblCERType" runat="server" Visible="false"> CER Type </asp:Label>
                        </td>

                        <td>
                            <asp:DropDownList ID="ddlCERType" runat="server" Visible="false"> 
                                <asp:ListItem Text="All"  Value=""/> 
                                <asp:ListItem Text="Normal" Value="1"/> 
                                <asp:ListItem Text="Urgent" Value="2"/> 
                                <asp:ListItem Text="Emergency" Value="3"/> 
                                <asp:ListItem Text="EXPOST Facto" Value="4"/> 
                            </asp:DropDownList>
                        </td>
                    </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 560px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="80px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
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

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PO ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"POSentTo") +"&POID="+ DataBinder.Eval(Container.DataItem,"Purchase_Order_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Purchase_Order_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="PR_Transaction_ID" HeaderText="PR ID" ItemStyle-Wrap="true"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Exp Type"></asp:BoundField>
                        <asp:BoundField DataField="AMR_Type_Name" HeaderText="PO Type"></asp:BoundField>
                        <asp:BoundField DataField="Cer_Type_Name" HeaderText="CER Type"></asp:BoundField>
                        <asp:BoundField DataField="Import_Ref_No" HeaderText="RFQ No."></asp:BoundField>
                        <asp:BoundField DataField="RFQ_Date" HeaderText="RFQ Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="RFQType_Name" HeaderText="RFQ Type"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Terms" HeaderText="Delivery Terms"></asp:BoundField>
                        <asp:BoundField DataField="Delivery_Date" HeaderText="Delivery Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Bidding_Process" HeaderText="Competitive Bidding"></asp:BoundField>
                        <asp:BoundField DataField="Payment_Terms" HeaderText="Payment Terms"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>

                        <asp:BoundField DataField="OverGroup" HeaderText="Over Group"></asp:BoundField>
                        <asp:BoundField DataField="MajorGroup" HeaderText="Major Group"></asp:BoundField>
                        <asp:BoundField DataField="ItemGroup" HeaderText="Item Group"></asp:BoundField>

                        <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Item" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Quantity" DataFormatString="{0:N2}" HeaderText="Quantity"></asp:BoundField>
                        <asp:BoundField DataField="Measurement_Type" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Unit_Price" DataFormatString="{0:N2}" HeaderText="Unit Price"></asp:BoundField>

                        <asp:BoundField DataField="GSTPercentage" HeaderText="GST %"></asp:BoundField>
                        <asp:BoundField DataField="GSTAmount" HeaderText="GST Amount"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" HeaderText="Total Price" DataFormatString="{0:##,##0.##}"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Is_Budgeted" HeaderText="Budget Status"></asp:BoundField>
                        <asp:BoundField DataField="Is_Catalogue" HeaderText="Catalogue"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To_Date" HeaderText="Sent To Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Is_last_Approval" HeaderText="Final Approval"></asp:BoundField>
                        <asp:BoundField DataField="Is_Closed" HeaderText="Closed"></asp:BoundField>
                        <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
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
                <asp:Button ID="btnFirst" runat="server" Text="First" CssClass="button" CommandName="First" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CssClass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CssClass="button" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CssClass="button" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                <br />
                <asp:Label ID="lblPageText1" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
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

        function SelectedItemID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItem.ClientID%>").val(name[1].trim())
            $("#<%=hdnItems.ClientID%>").val(name[0].trim())
        }

        function SelectedSupplierID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim())
            $("#<%=hdnSupplier.ClientID%>").val(name[0].trim())
        }

        function SelectedMajorGroupCategoryID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtGroupCategory.ClientID%>").val(name[1].trim())
            $("#<%=hdnMajorGroup.ClientID%>").val(name[0].trim())
        }

        function SelectedOverGroupCategoryID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtOverGroup.ClientID%>").val(name[1].trim())
            $("#<%=hdnOverGroup.ClientID%>").val(name[0].trim())
        }

        function SelectedItemGroupCategoryID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemGroup.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemGroup.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>
