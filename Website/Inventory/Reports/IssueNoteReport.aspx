<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="IssueNoteReport.aspx.cs" Inherits="IssueNotetReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Issue Note Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnNoteID" runat="server" />
                        <asp:HiddenField ID="hdnIssueTo" runat="server" />
                        <asp:HiddenField ID="hdnIRID" runat="server" />
                        <asp:HiddenField ID="hdnItemID" runat="server" />
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Issue ID</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtIssueNoteID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceIssueNoteID" runat="server" ServiceMethod="GetIssueNoteIDList"
                            TargetControlID="txtIssueNoteID" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedIssueNoteID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>

                    <%--                    <td class="tdRight">Request By Department
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlDepartment" runat="server">
                        </asp:DropDownList>
                    </td>--%>
                    <td class="tdRight">Issue Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlOriginType" OnSelectedIndexChanged="ddlOriginType_SelectedIndexChanged" AutoPostBack="true" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Store
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStore" runat="server">
                        </asp:DropDownList>
                    </td>

                </tr>

                <tr>
                    <%--                    <td class="tdRight">Origin</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtOrigin" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceOrigin" runat="server" ServiceMethod="GetUserList"
                            TargetControlID="txtOrigin" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOriginID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>

                    </td>--%>

                    <td class="tdRight">IR ID</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtIRID" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="acePOID" runat="server" ServiceMethod="GetIRIDList"
                            TargetControlID="txtIRID" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedIssueRequestID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>

                    </td>

                    <td class="tdRight">Serial No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSerialNo" runat="server"></asp:TextBox>
                    </td>

                    <td class="tdRight">Issue To</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtIssueTo" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceIssueTo" runat="server" ServiceMethod="GetUserList"
                            TargetControlID="txtIssueTo" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOriginID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>

                    <td class="tdRight">Item / Article</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtItemID" AutoPostBack="true" runat="server"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceItemID" runat="server" ServiceMethod="GetAllItemList"
                                    TargetControlID="txtItemID" CompletionListElementID="Div4" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedItemListID">
                                </asp:AutoCompleteExtender>
                                <div id="Div4">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <%--                    <td class="tdRight">Final Approval
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlLastApproved" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Not Approved" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>--%>
                    <td class="tdRight">Item Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlRootCategoryID" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Segment
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlSegement" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Status
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlActive" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Cancelled" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="FromDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="FromDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="FromDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate">*</asp:RequiredFieldValidator>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Expenditure Type
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlExpType" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">MFF Post
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlPost" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Posted" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Un-posted" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Stock</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlStock" runat="server">
                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Stock" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Non-Stock" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ToDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ToDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ToDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate">*</asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <%--                    <td class="tdRight">Checked/Un-Checked</td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCheckedBy" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Checked" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Un-Checked" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>--%>

                    <td class="tdRight">Major Group
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList CssClass="select" ID="ddlMajorGroupCategory" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">IDs Post
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlIDSPosted" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Posted" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Un-posted" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Checked By
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCheckedBy" runat="server">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Checked" Value="1" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Un-Checked" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td></td>
                    <td>
                        <asp:CheckBox ID="ChkShowArticles" Text="Show Articles" runat="server" />
                    </td>
                </tr>
            </table>

            <table id="tblbutton" cellpadding="0" cellspacing="0" width="100%">
                <tr>

                    <td class="tdRight" style="width: 652px">
                        <asp:Button ID="btnSearch" TabIndex="0" AccessKey="S" runat="server" Text="View" OnClick="btnSearch_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="btnExcel" runat="server" ImageUrl="~/App_Themes/Main/img/excel2.jpg"
                            Width="90px" Height="23px" Style="margin-left: 15px;" OnClick="btnExcel_Click" ToolTip="Excel" />
                    </td>
                </tr>
            </table>
            <br />
            <div class="clear">
            </div>
            <div class="gridscroll">
                <asp:GridView ID="gvIssueNoteReport" SkinID="WithOutPaging" runat="server" Width="100%" EmptyDataText="No Data Found!"
                    ShowFooter="False" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Issue ID">
                            <ItemTemplate>
                                <a href='<%# "/"+DataBinder.Eval(Container.DataItem,"Link")+DataBinder.Eval(Container.DataItem,"Sent_To_UserName") + "&TransactionID="+ DataBinder.Eval(Container.DataItem,"Issue_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Issue_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Issue_ID")%>
                                </a>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# "Total" %>
                            </FooterTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="StoreReturnIDs" HeaderText="Store Return ID"></asp:BoundField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property"></asp:BoundField>
                        <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type"></asp:BoundField>
                        <asp:BoundField DataField="Issue_To" HeaderText="Issue To"></asp:BoundField>
                        <asp:BoundField DataField="Segment" HeaderText="Segment"></asp:BoundField>
                        <asp:BoundField DataField="Meal_Type" HeaderText="Meal Type"></asp:BoundField>
                        <asp:BoundField DataField="IR_ID" HeaderText="IR ID / Receipt ID"></asp:BoundField>
                        <asp:BoundField DataField="Issue_Date" HeaderText="Issue Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Checked_By" HeaderText="Checked By"></asp:BoundField>
                        <asp:BoundField DataField="Checked_Date" HeaderText="Checked Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="Store" HeaderText="Store"></asp:BoundField>
                        <asp:BoundField DataField="MajorGroup" HeaderText="Major Group"></asp:BoundField>
                        <asp:BoundField DataField="Category" HeaderText="Item Group"></asp:BoundField>
                        <asp:BoundField DataField="Item_ID" HeaderText="Article ID"></asp:BoundField>
                        <asp:BoundField DataField="Item" HeaderText="Item / Article Name"></asp:BoundField>
                        <asp:TemplateField HeaderText="Store Return Qty" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}",DataBinder.Eval(Container.DataItem,"StoreReturnQty"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}",ViewState["SRQtyTotal"])%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Issued Qty" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}",DataBinder.Eval(Container.DataItem,"Issue_Qty"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}",ViewState["QtyTotal"])%>
                            </FooterTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Total Issued Qty" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}",DataBinder.Eval(Container.DataItem,"TotalIssuedQty"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}",ViewState["TotalIssuedQuantity"])%>
                            </FooterTemplate>
                        </asp:TemplateField>

                        <%--<asp:BoundField DataField="Issue_Qty" HeaderText="Quantity" DataFormatString="{0:N2}"></asp:BoundField>--%>
                        <asp:BoundField DataField="UoM" HeaderText="UoM"></asp:BoundField>
                        <%--<asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:N2}"></asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Unit Price" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}",DataBinder.Eval(Container.DataItem,"UnitPrice"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}",ViewState["UnitTotal"])%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="TotalPrice" HeaderText="Total Price" DataFormatString="{0:N2}"></asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Total Price" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:N2}",DataBinder.Eval(Container.DataItem,"TotalPrice"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}",ViewState["TPTotal"])%>
                            </FooterTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Stock" HeaderText="Stock"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type"></asp:BoundField>
                        <asp:BoundField DataField="posted_in_gl" HeaderText="MFF Post"></asp:BoundField>
                        <asp:BoundField DataField="IDsPost" HeaderText="IDs Post"></asp:BoundField>
                        <asp:BoundField DataField="IDs Posted Date" HeaderText="IDs Posted Date"  DataFormatString="{0:dd/MM/yyyy hh:mm tt}"></asp:BoundField>
                        <asp:BoundField DataField="Is_Active" HeaderText="Status"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle" Font-Bold="true"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px; display: none" align="center">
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

        function SelectedIssueNoteID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtIssueNoteID.ClientID%>").val(name[2].trim())
            $("#<%=hdnNoteID.ClientID%>").val(name[2].trim())
        }

        function SelectedOriginID(source, eventArgs) {
            var name = source._element.value;
            var value = eventArgs._value;
            $("#<%=txtIssueTo.ClientID%>").val(name.trim());
            $("#<%=hdnIssueTo.ClientID%>").val(value);
        }

        function SelectedIssueRequestID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtIRID.ClientID%>").val(name[2].trim())
            $("#<%=hdnIRID.ClientID%>").val(name[2].trim())
        }

        function SelectedItemListID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            $("#<%=hdnItemID.ClientID%>").val(name[0].trim());
            $("#<%=txtItemID.ClientID%>").val(name[1].trim());
        }

    </script>
</asp:Content>
