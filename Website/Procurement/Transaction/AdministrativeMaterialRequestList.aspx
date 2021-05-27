<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" EnableViewStateMac="true"
    CodeFile="AdministrativeMaterialRequestList.aspx.vb" Inherits="AdministrativeMaterialRequestList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function GetItem(link, Id) {
            var row = link.parentNode.parentNode;
            row.style.cssText = 'background-color:#C0C0C0 !important';
        }

        function PreparedBy(source, eventArgs) {
            var myhdnField = document.getElementById('<%= hdnPreparedBy.ClientID%>');
            myhdnField.value = source._element.value.substring(0, source._element.value.indexOf('|', 0));
            var txtBoxValue = source._element.value.split('|');
            source._element.value = txtBoxValue[2].trim();
        }
    </script>
    <asp:UpdatePanel ID="updtProcurmentRequestList" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Purchase Request List
                </p>
            </div>
            <asp:Label ID="lblAppOrDisApp" runat="server"> </asp:Label>
            <div id="dvPRSearchList" runat="server" class="tbl-content2">
                <table class="tbl-content-cms" style="position: relative; top: -9px;">
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 116px">Status
                        </td>
                        <td style="width: 257px">
                            <asp:DropDownList ID="ddlStatus" runat="server">
                                <asp:ListItem Text="Pending Your Action" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Pending Next Level Action"></asp:ListItem>
                                <asp:ListItem Text="PO Generated"></asp:ListItem>
                                <asp:ListItem Text="Cancelled"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">PR ID
                        </td>
                        <td>
                            <asp:TextBox ID="txtAMRTransactionID" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                            <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories"
                                ExpandControlID="pnlCollapsible_signatories" TargetControlID="pnlSignatories"
                                ImageControlID="imgSignatories" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                            </ajaxToolkit:CollapsiblePanelExtender>
                            <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="collapsible-header">
                                <p class="p" style="cursor: pointer;">
                                    <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                                    Advance Search
                                </p>
                            </asp:Panel>
                            <asp:Panel ID="pnlSignatories" runat="server">
                                <table class="tbl-content-cms">
                                    <tr>
                                        <td class="tdRight">PO ID
                                        </td>
                                        <td class="tdLeft" style="width: 310px">
                                            <asp:TextBox ID="txtPOTransactionID" runat="server"></asp:TextBox>
                                        </td>
                                        <td class="tdRight">From Date
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txtFromDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="Image3" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txtFromDate"
                                                Format="dd/MM/yyyy" PopupButtonID="Image3">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight" style="width: 101px">Trans Status
                                        </td>
                                        <td style="width: 208px">
                                            <asp:DropDownList ID="ddlTransactionStatus" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>
                                        <td class="tdRight">To Date
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txtToDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtToDate"
                                                Format="dd/MM/yyyy" PopupButtonID="Image1">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>
                                        <td class="tdRight">Supplier
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSupplier" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetSupplier"
                                                TargetControlID="txtSupplier" CompletionListElementID="AutoCompleteMySupplier" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="AutoCompleteMySupplier">
                                            </div>
                                        </td>

                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <asp:TextBox ID="txtSentTo" Visible="false" runat="server"></asp:TextBox>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="tdRight">Prepared By
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtPreparedBy" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="acePreparedBy" runat="server" ServiceMethod="GetPreparedBy"
                                                TargetControlID="txtPreparedBy" CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True" OnClientItemSelected="PreparedBy">
                                            </asp:AutoCompleteExtender>
                                            <asp:HiddenField ClientIDMode="Static" ID="hdnPreparedBy" runat="server"></asp:HiddenField>
                                            <div id="AutoCompleteMyElement2">
                                            </div>
                                        </td>

                                        <td class="tdRight">Required Date
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txtRequiredDate" runat="server" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="ImageRequiredDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtRequiredDate"
                                                Format="dd/MM/yyyy" PopupButtonID="ImageRequiredDate">
                                            </ajaxToolkit:CalendarExtender>
                                        </td>

                                        <td class="tdRight">Item / Article Name
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server" ServiceMethod="GetItemList"
                                                TargetControlID="txtItem" CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="True">
                                            </asp:AutoCompleteExtender>
                                            <div id="AutoCompleteMyElement">
                                            </div>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td class="tdRight">Purpose
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlPurpose" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>

                                        <td class="tdRight">Property
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlProperty" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>

                                        <td class="tdRight">Department
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlRFDepartment" runat="server" SkinID="WithOutJquery">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <asp:DropDownList ID="ddlOutsourceService" Visible="false" runat="server" SkinID="WithOutJquery">
                                        </asp:DropDownList>
                                        <td class="tdRight">Item Type
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlExpenditureType" runat="server" SkinID="WithOutJquery">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="tdRight">Purchase Request Amount
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtAMRTotalAmount" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftbeAMRTotalAmount" runat="server" TargetControlID="txtAMRTotalAmount"
                                                FilterType="Custom" ValidChars="1234567890." />
                                            <asp:DropDownList ID="ddlAMRTotalAmtExpression" SkinID="WithOutJquery" runat="server">
                                                <asp:ListItem Text="All" Value="0"></asp:ListItem>
                                                <asp:ListItem Text="=" Value="="></asp:ListItem>
                                                <asp:ListItem Text=">" Value=">"></asp:ListItem>
                                                <asp:ListItem Text="<" Value="<"></asp:ListItem>
                                                <asp:ListItem Text=">=" Value=">="></asp:ListItem>
                                                <asp:ListItem Text="<=" Value="<="></asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </div>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnCreate" runat="server" Text="New" OnClick="btnCreate_Click"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear">
            </div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvList" SkinID="WithOutPaging" runat="server" Width="150%" DataKeyNames="Transaction_ID, Order For ID" AutoGenerateColumns="False"
                    EmptyDataText="No Data Found!" OnRowDataBound="gvList_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="PR ID">
                            <ItemTemplate>
                                <a href='<%# "AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="&DataBinder.Eval(Container.DataItem,"Sent_To_UserName") &"&AMRID="& DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Administrative_Material_Requisition_ID")%>);"
                                    target="_parent"><%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%></a> <%--target="_blank"--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Property" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                        <asp:BoundField DataField="DeptName" HeaderText="Department" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                        <asp:BoundField DataField="Comment" HeaderText="Subject" HeaderStyle-Wrap="false" ItemStyle-Width="15%" ItemStyle-Wrap="true"></asp:BoundField>
                        <asp:BoundField DataField="Catalogue" HeaderText="Catalogue" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                        <asp:BoundField DataField="Budgeted" HeaderText="Budgeted" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                        <asp:BoundField DataField="AMR_Type_Name" HeaderText="PR Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Category_Name" HeaderText="Major Group Category" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Prepared_by_ID" HeaderText="Prepared By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Reason_Name" HeaderText="Pending Action" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy}" DataField="Prepared_Date" HeaderText="Prepared Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Send_Date" HeaderText="Sent Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <%--                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Send_Date"
                                        HeaderText="Received On" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>--%>

                        <asp:BoundField DataField="Sent_By" HeaderText="Sent By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>


                        <asp:TemplateField HeaderText="Total Price" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <%#Container.DataItem("Currency") %>
                                <%#String.Format("{0:#,##0.##}",Container.DataItem("Total_Price")) %>
                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField DataField="Is_Closed_By" HeaderText="Closed By" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Is_Closed_Date" HeaderText="Closed Date" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:BoundField DataField="Status_Name" HeaderText="Status" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"></asp:BoundField>

                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a href='<%# "AdministrativeMaterialRequest.aspx?OperationMode=Edit&SentTo="&DataBinder.Eval(Container.DataItem,"Sent_To_ID") &"&AMRID="& DataBinder.Eval(Container.DataItem,"Administrative_Material_Requisition_ID") %>'
                                    onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Administrative_Material_Requisition_ID")%>);"
                                    target="_parent">View</a>
                            </ItemTemplate>
                            <ItemTemplate>
                                <%--<asp:LinkButton ID="btnOrderForHistory" runat="server" CommandArgument='<%#Eval("Order For ID")%>' OnCommand="btnOrderForHistory_Command" Text="History">
                          </asp:LinkButton>--%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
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
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

            <tr>
                <td>
                    <asp:DropDownList ID="ddlDepartment" Visible="false" runat="server" SkinID="WithOutJquery">
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:DropDownList ID="ddlApproved" Visible="false" runat="server" SkinID="WithOutJquery">
                        <asp:ListItem Text="All" Value="" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
