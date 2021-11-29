<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableEventValidation="false" CodeFile="DepartmentStockTransferReport.aspx.cs" Inherits="Inventory_Reports_DepartmentStockTransferReport" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Department Stock Transfer Report
        </p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        <asp:HiddenField ID="hdnFromCostCentre" runat="server" />
                        <asp:HiddenField ID="hdnToCostCentre" runat="server" />
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Property
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel23" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Group/Category
                    </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSubSegment" runat="server">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Major Group" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Item Group" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Article" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">From Date <span class="error">*  </span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromDate" runat="server" MaxLength="10" SkinID="small-textbox" ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtFromDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" ControlToValidate="txtFromDate" ErrorMessage="From Date is required."></asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">From Department</td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtFromCostCentre" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceFromCostCentre" runat="server" ServiceMethod="GetFromCostCentreList"
                            TargetControlID="txtFromCostCentre" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedFromCostCentreID">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>

                    <td class="tdRight">To Department <span class="error">*  </span></td>

                    <td class="tdLeft">
                        <asp:TextBox ID="txtToCostCentre" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceToCostCentre" runat="server" ServiceMethod="GetToCostCentreList"
                            TargetControlID="txtToCostCentre" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedToCostCentreID">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                        <asp:RequiredFieldValidator ID="rfvToCostCentre" runat="server" ControlToValidate="txtToCostCentre" ErrorMessage="To Department is required."></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">To Date <span class="error">*  </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtToDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityToImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityToCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtToDate" Format="dd/MM/yyyy" PopupButtonID="ValidityToImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="rfvToDate" runat="server" ControlToValidate="txtToDate" ErrorMessage="To Date is required."></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Store 
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouse" runat="server">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" style="display: none;">Closed
                    </td>
                    <td style="display: none;">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlClosed" runat="server">
                                    <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="2"></asp:ListItem>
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
                    ShowFooter="True" AutoGenerateColumns="False" GridLines="Horizontal">
                    <Columns>

                        <asp:BoundField DataField="Major_Group_Category" HeaderText="Major Group Category"></asp:BoundField>
                        <asp:BoundField DataField="Item_Group" HeaderText="Item Group"></asp:BoundField>
                        <asp:BoundField DataField="Article" HeaderText="Item/Article Name"></asp:BoundField>
                        <asp:TemplateField HeaderText="Opening Stock Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"OpeningStockQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["OpeningStockQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Opening Stock Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"OpeningStockTotalValue"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["OpeningStockTotalValue"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Transfer By Store Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TransferByStoreQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TransferByStoreQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Transfer By Store Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TransferByStoreTotalValue"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TransferByStoreTotalValue"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Transfer By Department Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TransferByDepartmentQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TransferByDepartmentQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Transfer By Department Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TransferByDepartmentTotalValue"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TransferByDepartmentTotalValue"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Receiving Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TotalReceivingQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TotalReceivingQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Receiving Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TotalReceivingTotalValue"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TotalReceivingTotalValue"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Closing Stock Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TotalClosingStockQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TotalClosingStockQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Closing Stock Total Value" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TotalClosingStockTotalValue"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TotalClosingStockTotalValue"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Consumed Quantity" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"TotalConsumedQuantity"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["TotalConsumedQuantity"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cost of Goods Sold" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# String.Format("{0:0.00}",DataBinder.Eval(Container.DataItem,"COGS"))%>
                            </ItemTemplate>
                            <FooterTemplate>
                                <%# String.Format("{0:N2}", ViewState["COGS"])%>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            <ItemStyle HorizontalAlign="Right" Wrap="False"></ItemStyle>
                        </asp:TemplateField>
                        <%--  <asp:BoundField DataField="Is_Closed" HeaderText="Closed"></asp:BoundField>--%>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
                <%--                <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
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
                </div>--%>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExcel" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">

        function SelectedFromCostCentreID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtFromCostCentre.ClientID%>").val(name[1].trim())
            $("#<%=hdnFromCostCentre.ClientID%>").val(name[0].trim())
        }

        function SelectedToCostCentreID(source, eventArgs) {
            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtToCostCentre.ClientID%>").val(name[1].trim())
            $("#<%=hdnToCostCentre.ClientID%>").val(name[0].trim())
        }
    </script>

</asp:Content>
