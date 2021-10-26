<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="ProcurementLifecycleReport.aspx.cs" Inherits="Procurement_Reports_ProcurementLifecycleReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Procurement Lifecycle Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnMGCategory" runat="server" />
                        <asp:HiddenField ID="hdnItemArticle" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">PR ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPRID" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Major Group
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtGroupCategory" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceGroupCategory" runat="server" ServiceMethod="GetMajorGroupCategoryList"
                            TargetControlID="txtGroupCategory" CompletionListElementID="DivMG" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedMajorGroupCategoryID">
                        </asp:AutoCompleteExtender>
                        <div id="DivMG">
                        </div>
                    </td>

                    <td class="tdRight">From Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" Enabled="false" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgFromDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceFromDate" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="imgFromDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" CssClass="error" ErrorMessage="From Date is required."
                            ControlToValidate="txtFromDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>



                </tr>

                <tr>

                    <td class="tdRight">Catalogue/NonCatalogue
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCatNonCat" runat="server">
                            <asp:ListItem Text="--All--" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Catalogue" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Catalogue" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">PR Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPRTye" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Expenditure Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpenseType" runat="server">
                        </asp:DropDownList>
                    </td>


                    <td class="tdRight">To Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" Enabled="false" runat="server" SkinID="small-textbox" MaxLength="10"></asp:TextBox>
                        <asp:Image ID="imgToDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" Width="20" Height="20" />
                        <ajaxToolkit:CalendarExtender ID="ceToDate" CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="imgToDate"></ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" CssClass="error" ErrorMessage=" To Date is required."
                            ControlToValidate="txtToDate" Display="Dynamic"></asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Item/Article Name
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtItemArticleName" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceItemArticleName" runat="server" ServiceMethod="GetItemArticleList"
                            TargetControlID="txtItemArticleName" CompletionListElementID="DivItemArticle" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemArticle">
                        </asp:AutoCompleteExtender>
                        <div id="DivItemArticle">
                        </div>
                    </td>

                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" Checked="true" />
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
                <asp:GridView ID="gvReport" SkinID="WithOutPaging" runat="server" Width="280%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Company" HeaderText="Company"></asp:BoundField>
                        <asp:BoundField DataField="Property" HeaderText="Property"></asp:BoundField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                            <ItemTemplate>
                                <a href='<%# "../Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="+ DataBinder.Eval(Container.DataItem,"PR Sent To") +"&AMRID="+ DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Administrative_Material_Requisition_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "PR ID")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Department" HeaderText="Department"></asp:BoundField>
                        <asp:BoundField DataField="Prepared By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="PR Type" HeaderText="PR Type"></asp:BoundField>
                        <asp:BoundField DataField="Catalogue/NonCatalogue" HeaderText="Catalogue/NonCatalogue"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure Type" HeaderText="Expenditure Type"></asp:BoundField>
                        <asp:BoundField DataField="Major Group" HeaderText="Major Group"></asp:BoundField>
                        <asp:BoundField DataField="Item/Article Name" HeaderText="Item/Article Name"></asp:BoundField>
                        <asp:BoundField DataField="PR Qty" HeaderText="PR Qty"></asp:BoundField>
                        <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                        <asp:BoundField DataField="Unit Price" HeaderText="Unit Price"></asp:BoundField>
                        <asp:BoundField DataField="PR Approval Aging" HeaderText="PR Approval Aging"></asp:BoundField>
                        <asp:BoundField DataField="PR to PO Conversion Aging" HeaderText="PR to PO Conversion Aging"></asp:BoundField>
                        <asp:BoundField DataField="PR Close Status" HeaderText="PR Close Status"></asp:BoundField>
                        <asp:BoundField DataField="PO ID" HeaderText="PO ID"></asp:BoundField>
                        <asp:BoundField DataField="PO Qty" HeaderText="PO Qty"></asp:BoundField>
                        <asp:BoundField DataField="PO Created By" HeaderText="PO Created By"></asp:BoundField>
                        <asp:BoundField DataField="PO Creation Date" HeaderText="PO Creation Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="PO Approval Aging" HeaderText="PO Approval Aging"></asp:BoundField>
                        <asp:BoundField DataField="PR/PO Accumilative Aging" HeaderText="PR/PO Accumilative Aging"></asp:BoundField>
                        <asp:BoundField DataField="Supplier Acceptance" HeaderText="Supplier Acceptance"></asp:BoundField>
                        <asp:BoundField DataField="Supplier Approval Date" HeaderText="Supplier Approval Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="PO Close Status" HeaderText="PO Close Status"></asp:BoundField>
                        <asp:BoundField DataField="Receipt ID" HeaderText="Receipt ID"></asp:BoundField>
                        <asp:BoundField DataField="Receipt Date" HeaderText="Receipt Date" DataFormatString="{0:dd/MM/yyyy hh:mm:tt}"></asp:BoundField>
                        <asp:BoundField DataField="Receipt Created By" HeaderText="Receipt Created By"></asp:BoundField>
                        <asp:BoundField DataField="Received Qty" HeaderText="Received Qty"></asp:BoundField>
                        <asp:BoundField DataField="PR Sent To" HeaderText="PR Sent To"></asp:BoundField>
                        <asp:BoundField DataField="PO Status" HeaderText="PO Status"></asp:BoundField>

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

        function SelectedMajorGroupCategoryID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtGroupCategory.ClientID%>").val(name[1].trim())
            $("#<%=hdnMGCategory.ClientID%>").val(name[0].trim())
        }

        function SelectedItemArticle(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItemArticleName.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemArticle.ClientID%>").val(name[0].trim())
        }

    </script>
</asp:Content>
