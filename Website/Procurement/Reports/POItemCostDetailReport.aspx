<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="POItemCostDetailReport.aspx.vb" Inherits="POItemCostDetailReport" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <center>

        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
            <ProgressTemplate>
                <div class="UpdateProgress1" id="Div1">
                    <asp:Image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />
                    Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

        <div class="content-header" style="text-align: left;">
            <p>
                Price History Report
            </p>
        </div>

        <table width="100%">
            <tr>
                <td class="tdCentre" width="100%">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Visible="false"></asp:Label>
                            <asp:HiddenField ID="hdnSupplierId" runat="server" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <table class="Table" id="Table2" cellspacing="1" cellpadding="1" width="80%" align="Center" border="0">
                        <tr>
                            <td colspan="4" class="tdCenter"></td>
                        </tr>
                        <tr>
                            <td colspan="4" style="text-align: center">
                                <br />
                            </td>
                        </tr>
                        <tr>

                            <td class="tdRight">Item ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtItem" runat="server" Width="200px"></asp:TextBox>

                                        <asp:AutoCompleteExtender ID="txtItem_AutoCompleteExtender" runat="server"
                                            ServiceMethod="GetItemList" TargetControlID="txtItem"
                                            CompletionListElementID="AutoCompleteMyElement"
                                            CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true"
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30"
                                            UseContextKey="True"
                                            OnClientItemSelected="SelectedItemID">
                                        </asp:AutoCompleteExtender>
                                        <div id="AutoCompleteMyElement"></div>

                                    </ContentTemplate>

                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">PO ID</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel129" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtPOTransactionID" runat="server" Width="200px"></asp:TextBox>

                                        <asp:AutoCompleteExtender ID="aceTransactionID" runat="server" ServiceMethod="GetPOList"
                                            TargetControlID="txtPOTransactionID" CompletionListElementID="Div4" CompletionInterval="0"
                                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedTransactionID">
                                        </asp:AutoCompleteExtender>

                                        <div id="Div4">
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                        </tr>
                        <tr>

                            <td class="tdRight">Supplier
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSupplier" runat="server" Width="200px"></asp:TextBox>

                                        <asp:AutoCompleteExtender ID="aceSupplier" runat="server" ServiceMethod="GetSupplierList"
                                            TargetControlID="txtSupplier" CompletionListElementID="Div3" CompletionInterval="0"
                                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSupplierID">
                                        </asp:AutoCompleteExtender>

                                        <div id="Div3">
                                        </div>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <td class="tdRight" style="display: none;">Report Type</td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel126" runat="server" style="display: none;">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlReportType" runat="server" CssClass="select">
                                            <asp:ListItem Text="Item" Selected="true" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>



                    </table>

                    <table cellpadding="0" cellspacing="0" width="100%">

                        <tr>
                            <td class="tdRight" style="width: 560px">

                                <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                    <ContentTemplate>

                                        <asp:Button ID="btnSearch" runat="server" CssClass="button" Text="Search" OnClick="btnSearch_Click"></asp:Button>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td>&nbsp;</td>
                            <td>
                                <asp:ImageButton runat="server" ID="ibtnExport" ToolTip="Export to Excel"
                                    ImageUrl="~/App_Themes/Main/img/excel2.jpg" Width="80" Height="23" Style="display: inline;" AccessKey="E" />
                            </td>
                        </tr>
                    </table>

                </td>
            </tr>
        </table>
        <br />

        <table width="100%">
            <tr>
                <td align="center">
                    <div class="bigscroll">
                        <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvList" runat="server" SkinID="WithOutPaging" Width="100%"
                                    DataKeyNames="Transaction_ID"
                                    AutoGenerateColumns="False" EmptyDataText="No Data Found!" ShowFooter="true">
                                    <Columns>
                                        <asp:BoundField DataField="SNO" HeaderText="S.No."></asp:BoundField>
<%--                                        <asp:TemplateField HeaderText="PO ID" Visible="false">
                                            <ItemTemplate>
                                                <asp:HyperLink ID="hlPO" NavigateUrl='<%# "/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID="&DataBinder.Eval(Container.DataItem,"Transaction_ID") %>' runat="server" Target="_blank">
                	<%#Container.DataItem("Transaction_ID")%>
                                                </asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:BoundField DataField="Transaction_ID" HeaderText="PO ID"></asp:BoundField>
                                        <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" DataField="Prepared_Date" HeaderText="PO Date"></asp:BoundField>
                                        <asp:BoundField DataField="Item_ID" HeaderText="Item ID" />
                                        <asp:BoundField DataField="Name" HeaderText="Item / Article Name"></asp:BoundField>
                                        <asp:BoundField DataField="Unit_Price" HeaderText="Unit Price" HtmlEncode="False" DataFormatString="{0:N}"></asp:BoundField>

                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <%-- <tr>
            <td  align="center" colspan="3">
                <asp:UpdatePanel id="UpdatePanel177" runat="server">
                    <contenttemplate>
        		    <asp:button ID="btnFirst" runat="server" Text="First" cssclass="button" CommandName="First" OnCommand="ChangePage" Visible="False"/>
        		    <asp:button ID="btnPrevious" runat="server" Text="Previous" cssclass="button" CommandName="Previous" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnNext" runat="server" Text="Next" cssclass="button" CommandName="Next" OnCommand="ChangePage" Visible="False"/>
				    <asp:button ID="btnLast" runat="server" Text="Last" cssclass="button" CommandName="Last" OnCommand="ChangePage" Visible="False"/>
                 </contenttemplate> 
             </asp:UpdatePanel> 
            </td>
        </tr>
        <tr>
            <td  align="center" colspan="3">
                <asp:UpdatePanel id="UpdatePanel178" runat="server">
                    <contenttemplate>
                        <asp:label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> Page </asp:label>
                        <asp:label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:label>
                        <asp:label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"> of </asp:label>
                        <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent" BorderColor="Transparent"></asp:Label>
                 </contenttemplate> 
             </asp:UpdatePanel> 
            </td>
        </tr>--%>
        </table>

        <br />
    </center>

    <script type="text/javascript">

        function SelectedSupplierID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSupplier.ClientID%>").val(name[1].trim())
            $("#<%=hdnSupplierId.ClientID%>").val(name[0].trim())
        }

        function SelectedTransactionID(source, eventArgs) {
            $("#<%=txtPOTransactionID.ClientID%>").val(source._element.value)
        }

        function SelectedItemID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtItem.ClientID%>").val(name[1].trim())
        }

    </script>

</asp:Content>
