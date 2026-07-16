<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="MasterCatalogueReport.aspx.cs" Inherits="MasterCatalogueReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Master Catalogue Report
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
                        <asp:HiddenField ID="hdnCategory" runat="server" />
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>


                    <td class="tdRight">Master Catalogue ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBPOID" runat="server"></asp:TextBox>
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

                    <td class="tdRight">Supplier
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlSupplier" runat="server">
                        </asp:DropDownList>
                    </td>

                </tr>
                <tr>
                </tr>
                <tr>

                    <td class="tdRight">Prepared For
                    </td>
                    <td class="tdLeft">
                        <div>
                            <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtBranch" runat="server" CssClass="txtbox" Height="100px"></asp:TextBox>
                                    <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                        <asp:CheckBoxList ID="cblBranch" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" AutoPostBack="true" OnTextChanged="cblBranch_TextChanged">
                                        </asp:CheckBoxList>

                                    </asp:Panel>

                                    <br />
                                    <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtBranch"
                                        PopupControlID="PnlCust" Position="Bottom">
                                    </asp:PopupControlExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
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

                    <td class="tdRight">Over Group
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtGroupCategory" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceGroupCategory" runat="server" ServiceMethod="GetCategoryList"
                            TargetControlID="txtGroupCategory" CompletionListElementID="Div4" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedCategoryID">
                        </asp:AutoCompleteExtender>
                        <div id="Div4">
                        </div>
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

                    <td class="tdRight">Item / Article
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
                <tr>

                    <td class="tdRight">Effective Date From
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEffectiveFrom" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgEffecctiveFrom" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceEffecctiveFrom" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtEffectiveFrom" Format="dd/MM/yyyy" PopupButtonID="imgEffecctiveFrom">
                        </ajaxToolkit:CalendarExtender>
                    </td>

                    <td class="tdRight">Expiry Date From
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtValidityFrom" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgValidityFrom" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceValidityFrom" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtValidityFrom" Format="dd/MM/yyyy" PopupButtonID="imgValidityFrom">
                        </ajaxToolkit:CalendarExtender>
                    </td>

                    <td class="tdRight">Prepared By
                    </td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtPreparedBy" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetEmployeeList"
                            TargetControlID="txtPreparedBy" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>

                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" /></td>
                </tr>

                <tr>
                    <td class="tdRight">Effective Date To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEffectiveTo" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgEffecctiveTo" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="CalEffecctiveTo" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtEffectiveTo" Format="dd/MM/yyyy" PopupButtonID="imgEffecctiveTo">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                    <td class="tdRight">Expiry Date To
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtValidityTo" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgValidityTo" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceValidityTo" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtValidityTo" Format="dd/MM/yyyy" PopupButtonID="imgValidityTo">
                        </ajaxToolkit:CalendarExtender>
                    </td>
                </tr>
            </table>
            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 720px">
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

                <%-- <asp:Repeater ID="rptMCParentReport" runat="server" OnItemDataBound="rptMCParentReport_ItemDataBound">
                    <HeaderTemplate>
                        <table class="Grid" cellspacing="0" rules="all" border="1">
                            <tr>
                                <th scope="col">&nbsp;
                                </th>

                                <th>Property
                                </th>

                                <th>Master Catalogue ID
                                </th>

                                <th>Parent Ref No.
                                </th>

                                <th>Prepared For
                                </th>

                                <th>Effective Date
                                </th>

                                <th>Expiry Date
                                </th>

                                <th>Supplier
                                </th>

                                <th>Distributor
                                </th>

                                <th>Prepared By
                                </th>

                                <th>Prepared Date
                                </th>

                                <th>Over Group
                                </th>

                                <th>Article ID
                                </th>

                                <th>Item / Article Name
                                </th>

                                <th>Description
                                </th>

                                <th>Quantity
                                </th>

                                <th>Unit Price
                                </th>

                                <th>Total Price
                                </th>

                                <th>UoM
                                </th>

                                <th>Delivery Lead Time (Days)
                                </th>

                                <th>Last Sent To
                                </th>

                                <th>Comments/Justification
                                </th>

                                <th>Sent To Date
                                </th>

                                <th>Pending Action
                                </th>

                                <th>Final Approval
                                </th>

                                <th>Status
                                </th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <img alt="" style="cursor: pointer" src="/App_Themes/Main/img/plus-sign.png" />
                                <asp:Panel ID="pnlChildReport" runat="server" Style="display: none">
                                    <asp:Repeater ID="rptr_MC_ChildReport" runat="server">

                                        <HeaderTemplate>
                                            <table class="ChildGrid" cellspacing="0" rules="all" border="1">
                                                <tr>
                                                    <th scope="col" style="width: 150px">Parent Ref No.
                                                    </th>
                                                </tr>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTransactionIDs" runat="server" Text='<%# Eval("Transaction_ID") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </ItemTemplate>

                                        <FooterTemplate>
                                            </table>
                                        </FooterTemplate>

                                    </asp:Repeater>
                                </asp:Panel>
                                <asp:HiddenField ID="hdnMCID" runat="server" Value='<%# Eval("Transaction_ID") %>' />
                            </td>
                            <td>
                                <asp:Label ID="lblProperty" runat="server" Text='<%# Eval("Branch_Name") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTransactionID" runat="server" Text='<%# Eval("Transaction_ID") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblParentRefNo" runat="server" Text='<%# Eval("Parent_BPO_RefNo") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPreparedFor" runat="server" Text='<%# Eval("Prepared_For") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblEffectiveDate" runat="server" Text='<%# Eval("Effective_Date") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblValidityDate" runat="server" Text='<%# Eval("Validity_Date") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSupplierName" runat="server" Text='<%# Eval("Supplier_Name") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDistributor" runat="server" Text='<%# Eval("Distributor") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPreparedBy" runat="server" Text='<%# Eval("Prepared_By") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCreatedDate" runat="server" Text='<%# Eval("Created_Date") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblOverGroup" runat="server" Text='<%# Eval("Category_Name") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblArticleID" runat="server" Text='<%# Eval("Article_ID") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblItemName" runat="server" Text='<%# Eval("Item") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblUnitPrice" runat="server" Text='<%# Eval("Unit_Price") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTotalPrice" runat="server" Text='<%# Eval("Total_Price") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblUom" runat="server" Text='<%# Eval("Measurement_Type") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTat" runat="server" Text='<%# Eval("TAT_Days") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSentTo" runat="server" Text='<%# Eval("Sent_To") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblComments" runat="server" Text='<%# Eval("Comments/Justification") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblSentToDate" runat="server" Text='<%# Eval("Sent_To_Date") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblReasonName" runat="server" Text='<%# Eval("Reason_Name") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblLastApproval" runat="server" Text='<%# Eval("Is_last_Approval") %>'></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status_ID") %>'></asp:Label>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>--%>

                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="200%" EmptyDataText="No Data Found."
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Master Catalogue ID">
                            <ItemTemplate>
                                <a href='<%# "/Procurement/Transaction/CreateMasterCatalogue.aspx?OperationMode=Edit&SentTo="+DataBinder.Eval(Container.DataItem,"Sent_To_UserName") +"&BPOID="+ DataBinder.Eval(Container.DataItem,"BPO_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "BPO_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Parent BPO Ref No." HeaderText="Parent Ref No."></asp:BoundField>

                        <asp:BoundField DataField="Version Details" HeaderText="Version Details"></asp:BoundField>

                        <asp:TemplateField HeaderText="Version">
                            <ItemTemplate>
                                <a href='<%# "../../Procurement/Reports/MasterCatalogueChildReport.aspx?MCTransactionID=" + DataBinder.Eval(Container.DataItem, "Transaction_ID")%>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                    target="_blank">View Version</a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Subject" HeaderText="Subject"></asp:BoundField>
                        <asp:BoundField DataField="Prepared For" HeaderText="Prepared For"></asp:BoundField>
                        <asp:BoundField DataField="Effective_Date" HeaderText="Effective Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Validity_Date" HeaderText="Expiry Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                        <asp:BoundField DataField="Distributor" HeaderText="Distributor"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Created_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Category_Name" HeaderText="Over Group"></asp:BoundField>
                        <asp:BoundField DataField="Article_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Item" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>

                        <asp:BoundField DataField="Quantity" DataFormatString="{0:N2}" HeaderText="Quantity"></asp:BoundField>
                        <asp:BoundField DataField="Unit_Price" DataFormatString="{0:N2}" HeaderText="Unit Price"></asp:BoundField>
                        <asp:BoundField DataField="Total_Price" DataFormatString="{0:N2}" HeaderText="Total Price"></asp:BoundField>

                        <asp:BoundField DataField="Measurement_Type" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="TAT_Days" HeaderText="Delivery Lead Time (Days)"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To" HeaderText="Last Sent To"></asp:BoundField>
                        <asp:BoundField DataField="Comments/Justification" HeaderText="Comments/Justification"></asp:BoundField>
                        <asp:BoundField DataField="Sent_To_Date" HeaderText="Sent To Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action"></asp:BoundField>
                        <asp:BoundField DataField="Is_last_Approval" HeaderText="Final Approval"></asp:BoundField>
                        <asp:BoundField DataField="Status_ID" HeaderText="Status"></asp:BoundField>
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

        function SelectedCategoryID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtGroupCategory.ClientID%>").val(name[1].trim())
            $("#<%=hdnCategory.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>
