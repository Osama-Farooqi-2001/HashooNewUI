<%@ Page Language="vb" AutoEventWireup="false" CodeFile="mrr.aspx.vb" MasterPageFile="~/Inventory/MasterPage.master" Inherits="WebInventory_mrr" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
    <div class="content-header">
        <p>Material Requisition Request Note</p>
    </div>
    <div class="tbl-content" style="padding: 0px;">
        <table class="tbl-content-cms">
            <tbody>
                <tr>
                    <td class="tdHeader" colspan="4"></td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 155px">Transaction ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtTransactionID" runat="server" ReadOnly="true" SkinID="small-textbox"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error" ErrorMessage="Transaction ID is required!"
                                    ControlToValidate="txtTransactionID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Request Date</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMRRDate" runat="server" MaxLength="10"
                                    ReadOnly="True" SkinID="small-textbox"></asp:TextBox>
                                <%--		<asp:Image ID="imgMRRDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                                <ajaxToolkit:CalendarExtender ID="ceMRRDate" CssClass="MyCalendar" runat="server" TargetControlID ="txtMRRDate" Format ="dd/MM/yyyy" PopupButtonID="imgMRRDate"></ajaxToolkit:CalendarExtender>--%>

                                <asp:RegularExpressionValidator ID="revMRRDate" runat="server" CssClass="error" ErrorMessage="MRR date is required as dd/mm/yyyy!"
                                    ControlToValidate="txtMRRDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvMRRDate" runat="server" CssClass="error" ErrorMessage="MRR Date is required!"
                                        ControlToValidate="txtMRRDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnPHFRef" runat="server">PHF ID</asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPHFRef" runat="server" AutoPostBack="True" Text="0" SkinID="small-textbox"></asp:TextBox>
                                <%--                                        <asp:Label ID="lblPHFRefNote" runat="server" CssClass="label" Text="Enter 0 if not applicable." BackColor="Transparent"></asp:Label>
                                --%><%--									<asp:dropdownlist id="ddlPHFRef" runat="server" CssClass="select" Width="200px" AutoPostBack="True"></asp:dropdownlist>
                                --%>
                                <asp:RequiredFieldValidator ID="rfvPHFRef" runat="server" CssClass="error" ErrorMessage="PHF ID is required!"
                                    ControlToValidate="txtPHFRef" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Material Required Date</td>
                    <td class="tdLeft">

                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMRDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                <asp:Image ID="imgMRDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ceMRDate" CssClass="MyCalendar" runat="server" TargetControlID="txtMRDate" Format="dd/MM/yyyy" PopupButtonID="imgMRDate"></ajaxToolkit:CalendarExtender>

                                <asp:RegularExpressionValidator ID="revMRDate" runat="server" CssClass="error" ErrorMessage="Material Required date is required as dd/mm/yyyy!"
                                    ControlToValidate="txtMRDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfvMRDate" runat="server" CssClass="error" ErrorMessage="Material Required Date is required!"
                                    ControlToValidate="txtMRDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Required For</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlRFTypeID" runat="server" AutoPostBack="True"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRFTypeID" runat="server" CssClass="error" ErrorMessage="Required For is required!"
                                    ControlToValidate="ddlRFTypeID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Required ID</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlRequiredID" runat="server" AutoPostBack="True"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRequiredID" runat="server" CssClass="error" ErrorMessage="Required ID is required!"
                                    ControlToValidate="ddlRequiredID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Purpose
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPurposeID" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPurposeID" runat="server" CssClass="error" ErrorMessage="Purpose is required!"
                                    ControlToValidate="ddlPurposeID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Service/Cost Centre</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>

                                <asp:TextBox ID="txtServiceID" runat="server" AutoPostBack="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvServiceID" runat="server" CssClass="error" ErrorMessage="Service/Cost Centre is required!"
                                    ControlToValidate="txtServiceID" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="acee" TargetControlID="txtServiceID" ServiceMethod="GetServiceList"
                                    CompletionListElementID="AutoCompleteMyElement2"
                                    CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true"
                                    CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass"
                                    OnClientItemSelected="ServiceSelected"
                                    CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30"
                                    runat="server" />
                                <asp:HiddenField ID="hdnServiceCode" runat="server" Value="" />
                                <div id="AutoCompleteMyElement2"></div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="Ajaxpanel24" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnPHLinkDetailID" runat="server">Link</asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <%--									<asp:UpdatePanel ID="Ajaxpanel23" runat="server">	
                                        <asp:TextBox ID="txtPHLinkDetailID" runat="server"  Width="100px" ></asp:TextBox>
										<asp:regularexpressionvalidator id="revPHLinkDetailID" runat="server" CssClass="error" ErrorMessage="Link ID must be numeric!"
											 ControlToValidate="txtPHLinkDetailID" EnableClientScript="False" ValidationExpression="\d+">*</asp:regularexpressionvalidator>
									</asp:UpdatePanel> 
                        --%>
                        <asp:UpdatePanel ID="Ajaxpanel21" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlLink" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvLink" runat="server" CssClass="error" ErrorMessage="Link is required!"
                                    ControlToValidate="ddlLink" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>

                    <td class="tdRight">Site</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel20" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSite" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvSite" runat="server" CssClass="error" ErrorMessage="Site is required!"
                                    ControlToValidate="ddlSite" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <%--									<td class="tdLeft">
									<asp:CheckBox ID="ckbAllItems" runat="server" Text="Show all items" Checked="true"  />
									</td>
                    --%>
                </tr>
                <tr>
                    <td class="tdRight">Nature</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel22" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlNature" runat="server"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvNature" runat="server" CssClass="error" ErrorMessage="Nature is required!"
                                    ControlToValidate="ddlNature" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight"></td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkAutoFillItem" runat="server" CssClass="checkbox" Text="Auto-fill Service relavent Primary Assigned Items" BackColor="Transparent" /></td>
                </tr>
                <tr>
                    <td class="tdRight">Job Code</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="updpnljobcode" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtJobCode" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdRight">Projection Code</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="updpnlprojection" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtProjectionCode" runat="server" SkinID="small-textbox"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Remarks</td>
                    <td class="tdLeft" colspan="3">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtRemarks" runat="server" Width="632px" TextMode="MultiLine" Height="30px"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </tbody>
        </table>
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeItemDetails" runat="server"
            CollapseControlID="pnlCollapsible_ItemDetails" ExpandControlID="pnlCollapsible_ItemDetails" TargetControlID="pnlItemDetails"
            ImageControlID="pnlCollapsible_ItemDetails_Image1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_ItemDetails" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="pnlCollapsible_ItemDetails_Image1" runat="server" ImageAlign="AbsMiddle" />
                Item Detail
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlItemDetails" runat="server">
            <table style="float: right; margin-right: 15px;">
                <tr>
                    <td>
                        <asp:Button ID="btnAddItem" AccessKey="I" runat="server" Text="Add Item"></asp:Button>
                        <asp:Button ID="btnDeleteItem" runat="server" Text="Delete Items" Visible="false"></asp:Button></td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="gvItemDetail" runat="server" Width="100%" AutoGenerateSelectButton="false" AutoGenerateColumns="false" DataKeyNames="UniqueID" EmptyDataText="No Item Data Found!">
                    <Columns>
                        <asp:TemplateField>
                            <FooterTemplate>
                                <asp:LinkButton Width="5" ID="btnItemAdd" Text="Add" runat="server" CommandName="Add"></asp:LinkButton>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkDeleteItem" runat="server" />

                                <%--								        <asp:LinkButton Width="5" id="btnItemDel" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                --%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="SNO" HeaderText="S No."></asp:BoundField>
                        <asp:BoundField DataField="UniqueID" HeaderText="ID"></asp:BoundField>
                        <asp:BoundField DataField="Item_ID" HeaderText="Item ID"></asp:BoundField>
                        <asp:TemplateField HeaderText="Item">
                            <FooterTemplate>
                                <asp:UpdatePanel runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtitem" runat="server" Text="" OnTextChanged="txtitem_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtitem"
                                            ServiceMethod="GetItemList"
                                            CompletionListElementID="AutoCompleteMyElement"
                                            CompletionInterval="0" EnableCaching="True"
                                            MinimumPrefixLength="1" FirstRowSelected="true"
                                            CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass"
                                            CompletionSetCount="30"
                                            CompletionListCssClass="CompletionListCssClass"
                                            OnClientItemSelected="IAmSelected"
                                            runat="server" UseContextKey="True" />
                                        <asp:RequiredFieldValidator ID="rfvItemAdd" runat="server" CssClass="error" EnableClientScript="False" ControlToValidate="txtitem" ErrorMessage="Item is required!" EnableViewState="False" Enabled="False">*</asp:RequiredFieldValidator>
                                        <div id="AutoCompleteMyElement"></div>
                                        <asp:HiddenField ID="hdnitemCode" runat="server" Value="" />

                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <%--<asp:DropDownList id="ddlItemAdd" CssClass="smallselect" runat="server" DataValueField="Item_ID" DataTextField="Item_Name" DataSource='<%#fillddlItemID()%>' Width="300px" />--%>
                                <%--<asp:requiredfieldvalidator id="rfvItemAdd" runat="server"  EnableViewState="False" CssClass="error" EnableClientScript="False" ControlToValidate="ddlItemAdd"
										         ErrorMessage="Item is required!" Enabled="False">*</asp:requiredfieldvalidator>--%>
                            </FooterTemplate>
                            <ItemTemplate>
                                <%#Container.DataItem("Item_Name")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity">
                            <FooterTemplate>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtItemQuantityAdd" runat="server" SkinID="small-textbox"
                                                Text="1"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMeasurementUnit" runat="server" Text="" Font-Bold="true" />
                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" runat="server" EnableViewState="False"
                                                ControlToValidate="txtItemQuantityAdd" CssClass="error" Enabled="False"
                                                ErrorMessage="Item Quantity is required!">*</asp:RequiredFieldValidator>
                                            <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityAdd" runat="server" TargetControlID="txtItemQuantityAdd"
                                                FilterType="Custom" ValidChars=".0123456789" />
                                        </td>
                                    </tr>
                                </table>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="txtItemQuantityEdit" runat="server" Text='<%# String.Format("{0:0.##}",Container.DataItem("Quantity")) %>' SkinID="small-textbox"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvItemQuantityEdit" runat="server" Enabled="False" EnableViewState="False" ControlToValidate="txtItemQuantityEdit"
                                    CssClass="error" ErrorMessage="Item Quantity is required!">*</asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityEdit" runat="server" TargetControlID="txtItemQuantityEdit" FilterType="Custom" ValidChars=".0123456789" />
                                <%#Container.DataItem("Measurement_Type")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Quantity" HeaderText="PHQuantity"></asp:BoundField>
                        <asp:BoundField DataField="Nature_ID" HeaderText="Nature ID"></asp:BoundField>
                        <asp:BoundField DataField="Nature" HeaderText="Nature"></asp:BoundField>
                        <asp:BoundField DataField="From_Site_ID" HeaderText="Site ID"></asp:BoundField>
                        <asp:BoundField DataField="From_Site_Name" HeaderText="Site"></asp:BoundField>
                        <asp:BoundField DataField="To_Site_ID" HeaderText="Link ID"></asp:BoundField>
                        <asp:BoundField DataField="To_Site_Name" HeaderText="Link"></asp:BoundField>
                    </Columns>
                </asp:GridView>
            </div>
        </asp:Panel>
        <br />
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeSignatories" runat="server"
            CollapseControlID="pnlCollapsible_Signatories" ExpandControlID="pnlCollapsible_Signatories" TargetControlID="pnlSignatories"
            ImageControlID="pnlCollapsible_Signatories_Image1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_Signatories" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="pnlCollapsible_Signatories_Image1" runat="server" ImageAlign="AbsMiddle" />
                Approvals Information
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlSignatories" runat="server">
            <table class="tbl-content-cms">
                <tr>
                    <td class="tdRight" style="width: 155px">Prepared By</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPreparedBy" runat="server" MaxLength="30"></asp:TextBox><asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required."
                            ControlToValidate="txtPreparedBy" EnableClientScript="False">*</asp:RequiredFieldValidator></td>
                    <td class="tdRight">Prepared Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPreparedDate" runat="server" MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator ID="revPreparedDate" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy"
                            ControlToValidate="txtPreparedDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
                                ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator></td>
                </tr>
                <tr>
                    <td class="tdRight">Checked By</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCheckedBy" runat="server" MaxLength="30"
                            ReadOnly="True"></asp:TextBox></td>
                    <td class="tdRight">Checked Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCheckedDate" runat="server" MaxLength="10"
                            ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkCheckedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
                </tr>
                <tr>
                    <td class="tdRight">Verified By Inventory</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtVerifiedBy" runat="server" MaxLength="30"
                            ReadOnly="True"></asp:TextBox>
                    </td>
                    <td class="tdRight">Verified Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtVerifiedDate" runat="server" MaxLength="10"
                            ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkVerifiedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
                </tr>
                <tr>
                    <td class="tdRight">Approved By</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtApprovedBy" runat="server" MaxLength="30"
                            ReadOnly="True"></asp:TextBox></td>
                    <td class="tdRight">Approved Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtApprovedDate" runat="server" MaxLength="10"
                            ReadOnly="True"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkApprovedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
                </tr>
                <tr>
                    <td class="tdRight">Received By Inventory</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtReceivedBy" runat="server" MaxLength="30"
                            ReadOnly="True"></asp:TextBox></td>
                    <td class="tdRight">Received Date</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtReceivedDate" runat="server" MaxLength="10"></asp:TextBox>&nbsp;&nbsp;
                        <asp:CheckBox ID="chkReceivedByApproved" runat="server" Text="Approved"></asp:CheckBox></td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <ajaxToolkit:CollapsiblePanelExtender ID="cpeApprovals" runat="server"
            CollapseControlID="pnlCollapsible_Approvals" ExpandControlID="pnlCollapsible_Approvals" TargetControlID="pnlApprovals"
            ImageControlID="pnlCollapsible_Approvals_Image1" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
            Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
        </ajaxToolkit:CollapsiblePanelExtender>
        <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
            <p class="p" style="cursor: pointer;">
                <asp:Image ID="pnlCollapsible_Approvals_Image1" runat="server" ImageAlign="AbsMiddle" />
                Routing Information
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
            </p>
        </asp:Panel>
        <asp:Panel ID="pnlApprovals" runat="server">
            <table class="tbl-content-cms">
                <tr>
                    <td class="tdRight" style="width: 155px">Send to</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSendTo" runat="server" CssClass="select"></asp:DropDownList><asp:RequiredFieldValidator ID="rfvSendTo" runat="server" CssClass="error" ErrorMessage="Send To is required."
                                    ControlToValidate="ddlSendTo" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Sending Reason</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReason" runat="server" Width="588px" TextMode="MultiLine" Rows="1"
                                    ReadOnly="True"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Write here</td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSendingReasonEdit" runat="server" Width="588px" TextMode="MultiLine" Rows="1"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="2">
                        <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                            <ContentTemplate>
                                <asp:ValidationSummary ID="vsMRR" runat="server" CssClass="error" ShowSummary="false" Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel16" runat="server">
                            <ContentTemplate>
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="button" Text="Submit"></asp:Button>
                                <%--									<asp:button id="btnSearch" accessKey="E" runat="server" CssClass="button" Text="Search"></asp:button>&nbsp;
									<asp:button id="btnReset" accessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:button>&nbsp;
									<asp:button id="btnBack" runat="server" CssClass="Button" Text="Back"></asp:button>
                                --%>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div class="clear"></div>
        <br />
        <div class="gridscroll">
            <asp:DataGrid ID="dgMRRDetail2" runat="server" Width="100%" DataKeyField="Transaction_ID"
                AutoGenerateColumns="False" ShowFooter="True" PageSize="25" AllowSorting="True">
                <Columns>
                    <asp:TemplateColumn HeaderText="Issue ID">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnIssueRef" Text='<%#Container.DataItem("Transaction_ID")%>' runat="server" CommandName="Click">
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn HeaderText="Transaction">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnDocument" Text='<%#Container.DataItem("Document_Name")%>' runat="server" CommandName="Click">
                            </asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                </Columns>
            </asp:DataGrid>
        </div>
        <br />
    </div>
    <script type="text/javascript">
        function NavigatePage() {
            window.location.href = 'javascript:history.go(-1)';
        }
        function IAmSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_gvItemDetail_ctl03_hdnItemCode').value = eventArgs.get_value();
        }
        function ServiceSelected(source, eventArgs) {
            document.getElementById('ctl00_BodyContentPlaceHolder_hdnServiceCode').value = eventArgs.get_value();
        }
    </script>
</asp:Content>
