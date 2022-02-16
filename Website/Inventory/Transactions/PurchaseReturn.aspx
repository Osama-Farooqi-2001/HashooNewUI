<%@ Page Language="vb" AutoEventWireup="false" CodeFile="PurchaseReturn.aspx.vb" Inherits="WebInventory_issue"
    MasterPageFile="~/MasterPage.master" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>
            Purchase Return
        </p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <table style="width: 100%; position: relative; top: -18px;">
            <tr>
                <td class="req-msg" colspan="10" align="right">
                    <span>Fields marked with * are mandatory</span>
                </td>
            </tr>
        </table>
        <table class="tbl-content-cms">

            <tbody>
                <tr>
                    <td colspan="4">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                                <asp:HiddenField ID="hdnIssuanceDepart" runat="server" />
                                <asp:HiddenField ID="hdnOriginDepart" runat="server" />
                                <asp:HiddenField ID="hdnReceiptID" runat="server" />
                                
                                <asp:HiddenField ID="hdnProperty_ID" runat="server" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblTransactionId" runat="server" Text="Issue ID"></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                    EnableClientScript="False" ControlToValidate="txtTransactionID" Display="Dynamic"
                                    ErrorMessage="Transaction ID is required!">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revTransactionID" runat="server" CssClass="error"
                                    EnableClientScript="False" ControlToValidate="txtTransactionID" Display="Dynamic"
                                    ErrorMessage="Only Numeric values allowed in Transaction ID!" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight" style="width: 155px;">Transaction Type 
                    </td>
                    <td class="tdLeft" style="width: 400px">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlDocumentID" runat="server" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlDocumentID_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvDocumentID" runat="server" CssClass="error" ControlToValidate="ddlDocumentID"
                                    Display="Dynamic" ErrorMessage="Document is required!">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Return Date <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnIssueDate" runat="server" Value="" />
                                <asp:HiddenField ID="hdnIssueTime" runat="server" Value="" />
                                <asp:TextBox ID="txtIssueDate" runat="server" SkinID="small-textbox" MaxLength="10" AutoPostBack="true" OnTextChanged="txtIssueDate_TextChanged"></asp:TextBox>
                                <asp:Image ID="imgIssueDate" runat="server" ImageUrl="~/App_Themes/Main/img/calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceIssueDate" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtIssueDate" Format="dd/MM/yyyy" PopupButtonID="imgIssueDate">
                                </ajaxToolkit:CalendarExtender>
                                <asp:RegularExpressionValidator ID="revIssueDate" runat="server" ValidationGroup="Save" CssClass="error"
                                    ControlToValidate="txtIssueDate" Display="Dynamic" ErrorMessage="Issue date is required as dd/mm/yyyy!"
                                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvIssueDate" runat="server" ValidationGroup="Save" CssClass="error" EnableClientScript="False"
                                    ControlToValidate="txtIssueDate" Display="Dynamic" ErrorMessage="Issue Date is required!">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lbtnReceiptRef" runat="server" Text="Receipt ID" Visible="false"> </asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReceiptRef" runat="server" Text="0" Visible="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <div style="display: none">
                                    <asp:TextBox ID="txtMRRRef" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <asp:TextBox ID="txtWarehouseID" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <asp:TextBox ID="txtIssue_Org_Type" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <asp:TextBox ID="txtRequired_For_ID" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <asp:TextBox ID="txtRequiredName" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <asp:TextBox ID="txtMealPeriod_ID" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <%--                                    <asp:TextBox ID="txtMealPeriodName" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>--%>
                                    <asp:TextBox ID="txtMealType_ID" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>
                                    <%--                                    <asp:TextBox ID="txtMealTypeName" runat="server" AutoPostBack="true" Visible="true"></asp:TextBox>--%>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblIssueType" runat="server" Text="Return Type" Visible="false" />

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlIssueTypeID" runat="server" AutoPostBack="True" Visible="false" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblWarehouse" runat="server" Text="Store" Visible="false" />
                                <span id="spnWarehouse" visible="false" runat="server" class="error">*</span>


                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlWarehouseID" runat="server" Visible="false" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddlWarehouseID_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvWarehouseID" runat="server" CssClass="error"
                                    ControlToValidate="ddlWarehouseID" ValidationGroup="Search" Display="Dynamic" ErrorMessage="Store is required!"
                                    Enabled="False"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblOriginDepart" runat="server" Visible="false" />
                                <span id="spnOriginDepart" visible="false" runat="server" class="error">*</span>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtOriginDepart" runat="server" AutoPostBack="true" OnTextChanged="txtOriginDepart_TextChanged" Visible="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvOriginDepart" runat="server" CssClass="error"
                                    ControlToValidate="txtOriginDepart" Display="Dynamic" ValidationGroup="Search" ErrorMessage="From Department is required!"
                                    Enabled="False"></asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceOriginDepart" runat="server" ServiceMethod="GetOriginDepartList"
                                    TargetControlID="txtOriginDepart" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOriginDepart">
                                </asp:AutoCompleteExtender>
                                <div id="Div3">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblMealPeriod" runat="server" Text="Segment" Visible="false" Enabled="false" />

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft" colspan="2">
                        <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlMealPeriod" runat="server" Visible="false" Enabled="false">
                                </asp:DropDownList>

                                <asp:DropDownList ID="ddlMealType" runat="server" Visible="false" Enabled="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblIssuanceDepart" runat="server" Visible="false" />
                                <span id="spnIssuanceDepart" visible="false" runat="server" class="error">*</span>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtIssuanceDepart" runat="server" Visible="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvIssuanceDepart" runat="server" CssClass="error"
                                    ControlToValidate="txtIssuanceDepart" Display="Dynamic" ValidationGroup="Search" ErrorMessage="Issue To is required."
                                    Enabled="False"></asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceIssuanceDepart" runat="server" ServiceMethod="GetIssuanceDepartList"
                                    TargetControlID="txtIssuanceDepart" CompletionListElementID="Div2" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedIssuanceDepart">
                                </asp:AutoCompleteExtender>
                                <div id="Div2">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                      <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblReceiptID" runat="server" Text="Receipt ID" Visible="false" /> <span id="spnReceiptID" visible="false" runat="server" class="error">*</span>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                     <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReceiptID" runat="server" AutoPostBack="true" OnTextChanged="txtReceiptID_TextChanged" Visible="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvreceiptID" runat="server" CssClass="error"
                                    ControlToValidate="txtReceiptID" Display="Dynamic" ValidationGroup="Search" ErrorMessage="Receipt ID is required."
                                    Enabled="False"></asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="sceReceiptID" runat="server" ServiceMethod="GetReceiptList"
                                    TargetControlID="txtReceiptID" CompletionListElementID="Div4" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedReceiptList">
                                </asp:AutoCompleteExtender>
                                <div id="Div4">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>


                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                            <ContentTemplate>

                                <asp:Label ID="lblExpenseTupe" runat="server" Text="Expenditure Type" Visible="false" />

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlExpenseType" runat="server" Visible="false">
                                </asp:DropDownList>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSite" runat="server" Visible="false">
                                </asp:DropDownList>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </tbody>
        </table>


        <asp:UpdatePanel ID="UpdatePanel16" runat="server">
            <ContentTemplate>
                <ajaxToolkit:CollapsiblePanelExtender ID="CollapsiblePanelExtender1" runat="server"
                    CollapseControlID="pnlCollapsible_SourceDetail" ExpandControlID="pnlCollapsible_SourceDetail"
                    TargetControlID="pnlSourceDetail" ImageControlID="ImgSourceDetail" Enabled="true"
                    ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    Collapsed="False" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_SourceDetail" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="ImgSourceDetail" runat="server" ImageAlign="AbsMiddle" />
                        <span style="position: relative; left: 5px;">Issue Request Detail</span>
                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99%;" />
                    </p>

                </asp:Panel>
                <asp:Panel ID="pnlSourceDetail" runat="server">
                    <div id="DivHiddenIssueRequest" style="margin-bottom: 10px; height: 150px; overflow-y: scroll; overflow-x: hidden">
                        <asp:GridView ID="gvIssueRequestSourceDetail" runat="server" ShowFooter="True" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" DataKeyNames="Transaction_ID" AllowPaging="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:TemplateField HeaderText="Select">
                                    <ItemTemplate>
                                        <asp:RadioButton ID="rbtselect" runat="server" onclick="CheckOtherIsCheckedByGVID(this);" Checked='<%# Eval("Checked")%>'></asp:RadioButton>
                                        <div style="display: none;">
                                            <table>
                                                <asp:Label ID="lblTransaction_ID" Text='<%# Eval("Transaction_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblWarehouse_ID" Text='<%# Eval("Warehouse_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblRequired_For_Type" Text='<%# Eval("Required_For_Type")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblRequired_For_ID" Text='<%# Eval("Required_For_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblRequiredName" Text='<%# Eval("RequiredName")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblMealPeriod_ID" Text='<%# Eval("Meal_Period_ID")%>' runat="server"></asp:Label>
                                                <asp:Label ID="lblMealType_ID" Text='<%# Eval("Meal_Type_ID")%>' runat="server"></asp:Label>
                                            </table>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IR ID">
                                    <ItemTemplate>
                                        <a href='<%# "mrr.aspx?OperationMode=Edit&SentTo="+ User.Identity.Name +"&IRRID=" + DataBinder.Eval(Container.DataItem,"Issue_Request_ID").ToString %>'
                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, " Transaction_ID").ToString %>);" target="_blank">
                                            <%# DataBinder.Eval(Container.DataItem, "Transaction_ID").ToString%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Property">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Branch_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Department">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Prepared By">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Make_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Prepared Date">
                                    <ItemTemplate>
                                        <%#String.Format("{0:dd/MM/yyyy hh:mm tt}", Container.DataItem("Make_Date"))%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Created Date" Visible="false">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Make_Date")%>
                                    </ItemTemplate>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Store">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Warehouse_Name")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Warehouse_ID" Visible="false">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Warehouse_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Required For Type" Visible="false">
                                    <ItemTemplate>
                                        <%#Container.DataItem("Required_For_Type")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                    <ContentTemplate>

                                        <asp:Button ID="btnLoadItems" runat="server" Width="100px" CssClass="button" Text="Add Item"
                                            Visible="false"></asp:Button>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel134" runat="server">
            <ContentTemplate>

                <div style="display: none">
                    <asp:TextBox ID="txtOpeningStock" runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtStockQty" runat="server"></asp:TextBox>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel143" runat="server">
            <ContentTemplate>
                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                    <tr>
                        <td style="padding-left: 73px;">
                            <asp:HiddenField ID="hdnItemSearch" runat="server" />
                            <asp:Label ID="lblAddItem" Visible="false" Style="padding-left: 20px; padding-right: 8px;" runat="server" Text="Search Item"></asp:Label><span id="spnItemSearch" visible="false" runat="server" class="error">*</span>

                            <asp:TextBox ID="txtItemSearch" Visible="false" AutoPostBack="true" placeholder="Search by Item Name" runat="server" Width="500px" OnTextChanged="txtItemSearch_TextChanged"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvItemSearch" runat="server" CssClass="error"
                                ControlToValidate="txtItemSearch" Display="Dynamic" ValidationGroup="Search" ErrorMessage="Item Search is required."
                                Enabled="False"></asp:RequiredFieldValidator>

                            <asp:AutoCompleteExtender ID="aceItemSearch" runat="server" ServiceMethod="GetItemName"
                                TargetControlID="txtItemSearch" CompletionListElementID="DivItemSearch" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="500" UseContextKey="false" OnClientItemSelected="SelectedItemCode">
                            </asp:AutoCompleteExtender>
                            <div id="DivItemSearch">
                            </div>
                            <asp:Button ID="btnSearchItem" OnClick="btnSearchItem_Click" Visible="false" runat="server" CssClass="button" Text="Add Item" />
                        </td>
                    </tr>

                    <tr>
                        <td style="padding-left: 73px;">

                            <asp:HiddenField ID="hdnItemPRSearch" runat="server" />
                            <asp:HiddenField ID="hdnReceiptItemDetailID" runat="server" />
                            <asp:HiddenField ID="hdnPreviousQty" runat="server"/>
                            <asp:Label ID="lblAddPRItem" Visible="false" Style="padding-left: 27px; padding-right: 8px;" runat="server" Text="Search Item"></asp:Label><span id="Span1" visible="false" runat="server" class="error">*</span>

                            <asp:TextBox ID="txtItemPRSearch" Visible="false" AutoPostBack="true" placeholder="Search by Item Name" runat="server" Width="500px" OnTextChanged="txtItemPRSearch_TextChanged"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="rfvItemPRSearch" runat="server" CssClass="error"
                                ControlToValidate="txtItemPRSearch" Display="Dynamic" ValidationGroup="Search" ErrorMessage="Item Search is required."
                                Enabled="False">
                            </asp:RequiredFieldValidator>

                            <asp:AutoCompleteExtender ID="aceItemPRSearch" runat="server" ServiceMethod="GetPRItemName"
                                TargetControlID="txtItemPRSearch" CompletionListElementID="DivItemPRSearch" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="500" UseContextKey="false" OnClientItemSelected="SelectedItemPRCode">
                            </asp:AutoCompleteExtender>

                            <div id="DivItemPRSearch">
                            </div>

                            <asp:Button ID="btnSearchPRItem" OnClick="btnSearchPRItem_Click" Visible="false" runat="server" CssClass="button" Text="Add Item" />

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <br>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 22px;">
                            <asp:Label ID="lblOpeningQty" Visible="false" runat="server" Text="Opening Qty "></asp:Label>
                            &nbsp;&nbsp;&nbsp;<asp:Label ID="lblnopqty" Visible="true" runat="server" Font-Bold="true" Width="75px"></asp:Label>
                            <asp:Label ID="lblStockQty" Visible="false" runat="server" Text="Issued Qty "></asp:Label>
                            <asp:Label ID="lblnQty" Visible="true" runat="server" Font-Bold="true" Width="75px"></asp:Label>

                            <asp:Label ID="lblRecQty" Visible="false" runat="server" ></asp:Label>
                            <asp:Label ID="lblTolRecQty" Visible="true" runat="server" Font-Bold="true" Width="75px"></asp:Label>

                             <asp:Label ID="lblRemaining" Visible="false" runat="server" ></asp:Label>
                            <asp:Label ID="lblRemainqty" Visible="true" runat="server" Font-Bold="true" Width="75px"></asp:Label>


                            <asp:Label ID="lblMeasurementType" Visible="false" runat="server" Text="UoM "></asp:Label>
                            <asp:Label ID="lblUoM" Visible="true" runat="server" Font-Bold="true" Width="100px"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 112px;">
                            <asp:Label ID="lbltranfQty" Visible="false" Text="Transfer Qty" runat="server"></asp:Label>
                            &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtTransfertqty" Width="100px" Visible="false" SkinID="text-small" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="fteTransfertqty" runat="server" TargetControlID="txtTransfertqty"
                                FilterType="Custom" ValidChars=".0123456789" />
                        </td>
                    </tr>

                    <%--<tr>
                        <td style="padding-left: 92px;">
                            <asp:Label ID="lblPRStockQty" Visible="false" runat="server" Text="Stock Qty "></asp:Label>
                            <asp:Label ID="lblPRQty" Visible="false" runat="server" Font-Bold="true" Width="75px"></asp:Label>
                            <asp:Label ID="lblPRUOM" Visible="false" runat="server" Text="UoM "></asp:Label>
                            <asp:Label ID="lblPRUOMName" Visible="false" runat="server" Font-Bold="true" Width="100px"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br>
                        </td>
                    </tr>
                    <tr>
                        <td style="padding-left: 92px;">
                            <asp:Label ID="lblIssuePRQty" Visible="false" Text="Issue Qty" runat="server"></asp:Label>
                            &nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtIssuePRQuantity" Width="100px" Visible="false" SkinID="text-small" runat="server"></asp:TextBox>
                            <asp:FilteredTextBoxExtender ID="ftePRIssueQty" runat="server" TargetControlID="txtIssuePRQuantity"
                                FilterType="Custom" ValidChars=".0123456789" />
                        </td>
                    </tr>--%>
                </table>

            </ContentTemplate>
        </asp:UpdatePanel>

        <table align="center">
            <tr>
                <td align="center">
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:Button ID="btnAddItem" AccessKey="I" runat="server" CssClass="button" Text="Add Item"></asp:Button>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        <br />
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <asp:TabContainer ID="TabIssue" runat="server" ActiveTabIndex="0" ScrollBars="Auto"
                    CssClass="yui">
                    <asp:TabPanel runat="server" ID="tabIssueDetail" HeaderText="Issue Detail">
                        <ContentTemplate>
                            <asp:DataGrid ID="dgIssueDetail" runat="server" PageSize="25" AutoGenerateColumns="False"
                                DataKeyField="UniqueID" ShowFooter="True">
                                <Columns>

                                    <asp:TemplateColumn>

                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="S.No.">
                                        <ItemTemplate>
                                            <%#Container.DataItem("SNo")%>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Item ID">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Item_ID") %>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Item / Article Name">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Item Name") %>
                                        </ItemTemplate>

                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Description">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Description") %>
                                        </ItemTemplate>

                                        <EditItemTemplate>
                                            <asp:TextBox ID="Edit_Description" MaxLength="255" runat="server" Text='<%# Container.DataItem("Description")%>'></asp:TextBox>
                                        </EditItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Serial No.">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Serial_No") %>
                                        </ItemTemplate>

                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Stock in Hand">
                                        <ItemTemplate>
                                            <center>
                                                <%# String.Format("{0:0.##}", Container.DataItem("Available_Quantity"))%>
                                            </center>
                                        </ItemTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Return Qty">
                                        <ItemTemplate>
                                            <%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>
                                            <%#  Container.DataItem("Measurement_Type") %>
                                        </ItemTemplate>

                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Unit Price">
                                        <ItemTemplate>
                                            <%#String.Format("{0:N2}", Container.DataItem("UnitPrice"))%>
                                        </ItemTemplate>
                                        <%--<FooterTemplate>
                                            <asp:TextBox ID="Add_UnitPrice" runat="server" Text="0.00" MaxLength="10" SkinID="small-textboxNumeric"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2Add_UnitPrice" runat="server"
                                                TargetControlID="Add_UnitPrice" FilterType="Custom" ValidChars=".0123456789" />
                                        </FooterTemplate>--%>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Total Price">
                                        <ItemTemplate>
                                            <%# String.Format("{0:N2}", Container.DataItem("Total_Value"))%>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <b><%# String.Format("{0:N2}", ViewState("IssueTotal"))%></b>
                                        </FooterTemplate>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Nature" Visible="false">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Nature") %>
                                        </ItemTemplate>


                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Status" Visible="false">
                                        <ItemTemplate>
                                            <%#  Container.DataItem("Status") %>
                                        </ItemTemplate>

                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Type" Visible="false">
                                        <ItemTemplate>
                                            <%#Container.DataItem("Type")%>
                                        </ItemTemplate>

                                        <EditItemTemplate>
                                            <asp:DropDownList runat="server" ID="Edit_Type" DataValueField="Type_ID" SkinID="WithOutJquery"
                                                DataTextField="Type" DataSource='<%#fillddlItemType()%>' SelectedValue='<%# Container.DataItem("Type")%>' />
                                        </EditItemTemplate>
                                    </asp:TemplateColumn>
                                </Columns>
                            </asp:DataGrid>
                        </ContentTemplate>
                    </asp:TabPanel>
                    <asp:TabPanel runat="server" ID="tabMRRDetail" HeaderText="IR Detail">
                        <ContentTemplate>
                            <asp:ListView ID="lvIssueTemplate" runat="server">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" cellspacing="0" cellpadding="5"
                                                    width="100%">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th></th>
                                                        <th>S. No.
                                                        </th>
                                                        <th>Item ID
                                                        </th>
                                                        <th style="width: 150px">Item / Article Name
                                                        </th>
                                                        <th>Request Quantity
                                                        </th>

                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                        <td>
                                            <asp:Button ID="btnEdit" runat="server" CommandName="Edit" Text="Detail" CommandArgument='<%# eval("ID") %>' />
                                        </td>
                                        <td>
                                            <%#Eval("SNO")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblItemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <%#Eval("Name")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMRRQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Quantity"))%>'></asp:Label>
                                            <%#Eval("Measurement_Type")%>
                                        </td>

                                    </tr>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <tr class="Alternet-Row-Class">
                                        <td></td>
                                        <td>
                                            <%#Eval("SNO")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblItemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                        </td>
                                        <td>
                                            <%#Eval("Name")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMRRQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Quantity"))%>'></asp:Label>
                                        </td>

                                    </tr>
                                    <tr class="rowstyle">
                                        <td colspan="9">
                                            <table class="tbl-content-cms">
                                                <tr>
                                                    <td colspan="4"></td>
                                                </tr>
                                                <tr>
                                        </td>
                                        <td width="100px"></td>

                                    </tr>

                                    <tr>
                                        <td>Available Quantity in Stock
                                        </td>
                                        <td>
                                            <asp:Label ID="lblCurrentBalanceQuantity" runat="server" Text="0"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Remaining Quantity as per IR
                                        </td>
                                        <td>
                                            <asp:Label ID="lblQuantityRequired" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Quantity"))%>'
                                                CssClass="textBoxRight" Width="95px"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Issue Quantity
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtIssueQuantity" MaxLength="10" runat="server" Text="0" SkinID="small-textboxNumeric" />

                                            <asp:RegularExpressionValidator ID="revItemQuantityEdit" runat="server" CssClass="error" ValidationGroup="lvIssueTemplate" ErrorMessage="Quantity can't have more than 2 decimal places"
                                                ControlToValidate="txtIssueQuantity" ValidationExpression="^\d+([\.\d].{1,2})?$"></asp:RegularExpressionValidator>
                                            <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityEdit" runat="server" TargetControlID="txtIssueQuantity"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </td>

                                        <td rowspan="6">
                                            <div style="width: 400px; height: 150px; overflow-x: hidden; overflow-y: auto; border: solid 0px #CCCCCC;">
                                                <asp:GridView ID="gvSerials" runat="server" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:CheckBox runat="server" ID="chkSerial" OnCheckedChanged="chkSerial_CheckedChanged"
                                                                    AutoPostBack="true" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Serial No.">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSerialNo" runat="server" Text='<%# Eval("Serial_No") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td>
                                            <asp:TextBox ID="txtUnitPrice" Visible="false" runat="server" MaxLength="10" Text="0.00"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1txtUnitPrice" runat="server"
                                                TargetControlID="txtUnitPrice" FilterType="Custom" ValidChars=".0123456789" />
                                            <br />
                                            <asp:Label ID="lblQuantityError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td colspan="4">
                                            <asp:Button ID="UpdateButton" runat="server" CommandName="Update" CommandArgument='<%#  Eval("Item_ID") %>'
                                                Text="Add" />
                                            <asp:Button ID="CancelButton" runat="server" CommandName="Cancel" CausesValidation="false"
                                                Text="Cancel" />
                                        </td>
                                    </tr>
                                    </table> </td> </tr>
                                </EditItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>
                    
                    <asp:TabPanel runat="server" Visible="false" HeaderText="Costing" ID="tabPanelFinancialSummary">
                        <ContentTemplate>
                            <asp:ListView ID="lvFinancialSummary" runat="server">
                                <LayoutTemplate>
                                    <table id="Table2" runat="server" border="0" width="100%">
                                        <tr id="Tr1" runat="server">
                                            <td id="Td1" runat="server">
                                                <table id="itemPlaceholderContainer" runat="server" class="tablestyle" cellspacing="0"
                                                    width="100%">
                                                    <tr id="Tr2" runat="server" class="Header-Class">
                                                        <th></th>
                                                        <th style="width: 60px">Item ID
                                                        </th>
                                                        <th style="width: 200px">Item / Article Name
                                                        </th>
                                                        <th>Issue Quantity
                                                        </th>

                                                        <th>Unit Price
                                                        </th>
                                                    </tr>
                                                    <tr id="itemPlaceholder" runat="server">
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class='<%# iif(Container.DataItemIndex Mod 2=0,"Row-Class","Alternet-Row-Class") %>'>
                                        <td>
                                            <asp:Button ID="btnAdd" runat="server" CommandName="AddItem" Text="Update" CommandArgument='<%# eval("Item_ID") %>' />
                                        </td>
                                        <td>
                                            <%#Eval("Item_ID")%>
                                        </td>
                                        <td>
                                            <%#Eval("Name")%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblIssueQuantity" runat="server" Text='<%# String.Format("{0:0.##}",Eval("Issue_Quantity"))%>'></asp:Label>
                                        </td>
                                        </td>
                                         
                                        <td>
                                            <asp:TextBox ID="txtUnitPriceCosting" SkinID="small-textboxNumeric" runat="server"
                                                Text="0.00"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2txtUnitPriceCosting" runat="server"
                                                TargetControlID="txtUnitPriceCosting" FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyItemTemplate>
                                    There is no item in the Receipt list
                                </EmptyItemTemplate>
                            </asp:ListView>
                        </ContentTemplate>
                    </asp:TabPanel>

                </asp:TabContainer>
            </ContentTemplate>
        </asp:UpdatePanel>

        <br />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:Button ID="btnAvgUnitPrice" AccessKey="A" runat="server" CssClass="Button" Text="Update Average Price"
                    align="center"></asp:Button>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_Signatories"
            ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
            ImageControlID="pnlCollapsible_Signatories_Image1" Enabled="true" ExpandDirection="Vertical"
            ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
            CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="pnlCollapsible_Signatories_Image1" runat="server" ImageAlign="AbsMiddle" />
                Approval
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlSignatories" runat="server">
            <table class="tbl-content-cms">
                <tr>
                    <td class="tdRight" style="width: 155px;">Prepared By
                    </td>
                    <td class="tdLeft" style="width: 255px;">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPreparedBy" runat="server" MaxLength="30"></asp:TextBox>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel410" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPreparedDate" runat="server" MaxLength="10"></asp:TextBox>

                                <%--<asp:RegularExpressionValidator
                                    ID="revPreparedDate" runat="server" CssClass="error" EnableClientScript="False"
                                    ControlToValidate="txtPreparedDate" Display="Dynamic" ErrorMessage="Date is required as dd/mm/yyyy!"
                                    ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>--%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReceivedBy" runat="server" MaxLength="30" ReadOnly="True" Visible="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReceivedDate" runat="server" MaxLength="10" ReadOnly="True" Visible="false"></asp:TextBox>
                                <asp:CheckBox ID="chkReceivedByApproved" runat="server" Text="Approved" Visible="false"></asp:CheckBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Checked By
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCheckedBy" runat="server" MaxLength="30" ReadOnly="True"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCheckedDate" runat="server" MaxLength="10" ReadOnly="True"></asp:TextBox>
                                <div style="display: none">
                                    <asp:CheckBox ID="chkCheckedByApproved" Checked="true" runat="server" Text="Approved"></asp:CheckBox>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td style="padding-right: 500px">
                        <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkClosed" Enabled="false" Visible="false" Text="Close IR" runat="server"></asp:CheckBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <%--<td class="tdRight">Approved By
                    </td>--%>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApprove2By" runat="server" MaxLength="30" ReadOnly="True" Visible="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtApprove2Date" runat="server" MaxLength="10" ReadOnly="True" Visible="false"></asp:TextBox>
                                <asp:CheckBox ID="chkApprove2ByApproved" runat="server" Text="Approved" Visible="false"></asp:CheckBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>

            <table class="tbl-content-cms">
                <tr>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>

                                <asp:TextBox ID="txtSendTo" runat="server" AutoPostBack="True" Visible="false"></asp:TextBox>

                                <asp:AutoCompleteExtender ID="aceAB" TargetControlID="txtSendTo" ServiceMethod="GetEmployeeList"
                                    CompletionListElementID="AutoCompleteMyElement2" CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionSetCount="1000" OnClientItemSelected="IAmSelectedSendTo" runat="server"
                                    UseContextKey="True">
                                </asp:AutoCompleteExtender>
                                <div id="Div1">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel21" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReason" runat="server" Width="588px" TextMode="MultiLine"
                                    Rows="1" ReadOnly="True" Visible="false"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="padding-left: 21px;">Comments
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel22" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReasonEdit" runat="server" Width="588px" TextMode="MultiLine"
                                    Rows="1"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsIssue" ShowSummary="false" runat="server" CssClass="error"
                                    Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel18" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </asp:Panel>

    </div>

    <%-- </script>--%>
    <script language="javascript" type="text/javascript">
        function NavigatePage() {
            window.location.href = 'javascript:history.go(-1)';
        }
        function NewPage() {
            var queryString;
            queryString = window.location.toString() + "/phforminprocess.jsp?PHFRef=" + document.forms["frmReceipt"].item["ddlPHFRef"]

            window.open(queryString, '', 'left=215,top=190,height=500,width=400,resizable=no,scrollbars');
        }

        function IAmSelected(source, eventArgs) {

            document.getElementById('ctl00_BodyContentPlaceHolder_dgIssueDetail_ctl03_hdnItemCode').value = eventArgs.get_value();

        }
        function ServiceSelected(source, eventArgs) {


            document.getElementById('ctl00_BodyContentPlaceHolder_hdnServiceCode').value = eventArgs.get_value();

        }

    </script>
    <script type="text/javascript">
        function IAmSelectedSendTo(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }



        function onclickChkTrunsactionID(s, e) {

            var GetHideValue = $("#<%=txtMRRRef.ClientID%>").val();
            var GetWarehouseID = $("#<%=txtWarehouseID.ClientID%>").val();
            var GettxtIssue_Org_Type = $("#<%=txtIssue_Org_Type.ClientID%>").val();
            var lblRequired_For_ID = $("#<%=txtRequired_For_ID.ClientID%>").val();
            var lblReq_Name = $("#<%=txtRequiredName.ClientID%>").val();
            var lblMealPeriod_ID = $("#<%=txtMealPeriod_ID.ClientID%>").val();
            var lblMealType_ID = $("#<%=txtMealType_ID.ClientID%>").val();
            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;
                var warehouse_ID = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                var org_Type = s.parentNode.parentNode.getElementsByTagName("span")[2].innerHTML;
                var tRequired_For_ID = s.parentNode.parentNode.getElementsByTagName("span")[3].innerHTML;
                var tRequired_For_Name = s.parentNode.parentNode.getElementsByTagName("span")[4].innerHTML;
                var Meal_Period_ID = s.parentNode.parentNode.getElementsByTagName("span")[5].innerHTML;
                var Meal_Type_ID = s.parentNode.parentNode.getElementsByTagName("span")[6].innerHTML;
                if (GetHideValue != "") {

                    $("#<%=txtMRRRef.ClientID%>").val(GetSelectedValue);
                    $("#<%=txtWarehouseID.ClientID%>").val(warehouse_ID);
                    $("#<%=txtIssue_Org_Type.ClientID%>").val(org_Type);
                    $("#<%=txtRequired_For_ID.ClientID%>").val(tRequired_For_ID);
                    $("#<%=txtRequiredName.ClientID%>").val(tRequired_For_Name);
                    $("#<%=txtMealPeriod_ID.ClientID%>").val(Meal_Period_ID);
                    $("#<%=txtMealType_ID.ClientID%>").val(Meal_Type_ID);
                }
                else {
                    $("#<%=txtMRRRef.ClientID%>").val(GetSelectedValue)
                    $("#<%=txtWarehouseID.ClientID%>").val(warehouse_ID);
                    $("#<%=txtIssue_Org_Type.ClientID%>").val(org_Type);
                    $("#<%=txtRequired_For_ID.ClientID%>").val(tRequired_For_ID);
                    $("#<%=txtRequiredName.ClientID%>").val(tRequired_For_Name);
                    $("#<%=txtMealPeriod_ID.ClientID%>").val(Meal_Period_ID);
                    $("#<%=txtMealType_ID.ClientID%>").val(Meal_Type_ID);
                }
            }
            else if (s.checked == false) {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;
                var warehouse_ID = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                var org_Type = s.parentNode.parentNode.getElementsByTagName("span")[2].innerHTML;
                var lblRequiredID = s.parentNode.parentNode.getElementsByTagName("span")[3].innerHTML;
                var tRequired_For_Name = s.parentNode.parentNode.getElementsByTagName("span")[4].innerHTML;
                var Meal_Period_ID = s.parentNode.parentNode.getElementsByTagName("span")[5].innerHTML;
                var Meal_Type_ID = s.parentNode.parentNode.getElementsByTagName("span")[6].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=txtMRRRef.ClientID%>").val(RemoveValue)

                var RemoveValue1 = GetWarehouseID.replace(warehouse_ID, '');
                $("#<%=txtWarehouseID.ClientID%>").val(RemoveValue1)

                var RemoveValue2 = GettxtIssue_Org_Type.replace(org_Type, '');
                $("#<%=txtIssue_Org_Type.ClientID%>").val(RemoveValue2)

                var RemoveValue3 = lblRequired_For_ID.replace(lblRequiredID, '');
                $("#<%=txtRequired_For_ID.ClientID%>").val(RemoveValue3)

                var RemoveValue4 = lblReq_Name.replace(tRequired_For_Name, '');
                $("#<%=txtRequiredName.ClientID%>").val(RemoveValue4)

                var RemoveValue5 = lblMealPeriod_ID.replace(Meal_Period_ID, '');
                $("#<%=txtMealPeriod_ID.ClientID%>").val(RemoveValue5)

                var RemoveValue6 = lblMealType_ID.replace(Meal_Type_ID, '');
                $("#<%=txtMealType_ID.ClientID%>").val(RemoveValue6)
            }
        }

    </script>

    <script language="javascript" type="text/javascript">

        function CheckOtherIsCheckedByGVID(rb) {

            var isChecked = rb.checked;
            var row = rb.parentNode.parentNode;

            var currentRdbID = rb.id;
            parent = document.getElementById("<%= gvIssueRequestSourceDetail.ClientID%>");
            var items = parent.getElementsByTagName('input');

            for (i = 0; i < items.length; i++) {
                if (items[i].id != currentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                    }
                }
            }
            onclickChkTrunsactionID(rb)
        }

        function SelectedIssuanceDepart(source, eventArgs) {

            var name = source._element.value;
            $("#<%=txtIssuanceDepart.ClientID%>").val(name.trim())
            $("#<%=hdnIssuanceDepart.ClientID%>").val(eventArgs._value)
        }

        function SelectedOriginDepart(source, eventArgs) {

            var name = source._element.value;

            $("#<%=txtOriginDepart.ClientID%>").val(name.trim())
            $("#<%=hdnOriginDepart.ClientID%>").val(eventArgs._value)
        }


        function SelectedReceiptList(source, eventArgs) {

            var name = source._element.value;

            $("#<%=txtReceiptID.ClientID%>").val(name.trim())
            $("#<%=hdnReceiptID.ClientID%>").val(eventArgs._value)
        }


        function SelectedItemCode(source, eventArgs) {

            var evalue = eventArgs.get_value();

            $("#<%=hdnItemSearch.ClientID%>").val(evalue)

        }

        function SelectedItemPRCode(source, eventArgs) {

            var name = source._element.value.split(' | ');

            $("#<%=txtItemPRSearch.ClientID%>").val(name[1].trim())
            $("#<%=hdnItemPRSearch.ClientID%>").val(name[0].trim())
            $("#<%=hdnReceiptItemDetailID.ClientID%>").val(name[2].trim())

        }


    </script>

</asp:Content>
