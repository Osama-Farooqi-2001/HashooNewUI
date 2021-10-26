<%@ Page Language="vb" AutoEventWireup="true" EnableViewStateMac="true" CodeFile="mrr.aspx.vb" MaintainScrollPositionOnPostback="true" MasterPageFile="~/MasterPage.master" Inherits="WebInventory_mrr" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <%--    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>--%>
    <div class="content-header">
        <p>
            Issue Request
        </p>
    </div>

    <div class="tbl-content" style="padding: 0px; width: auto;">
        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <table style="width: 100%; position: relative; top: -18px;">
                    <tr>
                        <td class="req-msg" colspan="10" align="right">
                            <span>Fields marked with * are mandatory</span>
                        </td>
                    </tr>
                </table>
                <table id="MasterInformation" align="center" class="tbl-content-cms">
                    <tbody>
                        <tr>
                            <td colspan="4">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:Label ID="lblerror" runat="server" ForeColor="red"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <asp:TextBox ID="txthdnIRID" runat="server" Style="display: none;"></asp:TextBox>
                            </td>
                        </tr>

                        <%--                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td class="tdLeft">
                                <asp:Button ID="btnCreateIN" runat="server" CssClass="button" Text="Create IN" Visible="false" OnClick="btnCreateIN_Click" UseSubmitBehavior="false" CausesValidation="false" />
                            </td>
                        </tr>--%>

                        <tr>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td></td>
                            <td class="tdLeft">

                                <div style="display: none">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" />
                                </div>

                                <asp:Button ID="btnPRTemplateClone" runat="server" CssClass="button" Text="Clone IR" ValidationGroup="Save" UseSubmitBehavior="false" CausesValidation="false" OnClick="btnPRTemplateClone_Click" />

                                <div id="CloID" style="height: 10px;">

                                    <ajaxToolkit:ModalPopupExtender ID="mpClone" runat="server" PopupControlID="PanelPRClone" BehaviorID="PRCloneBehavior"
                                        TargetControlID="btnPRTemplateClone" OkControlID="btnPRTemplateClone" BackgroundCssClass="Background_AZ">
                                    </ajaxToolkit:ModalPopupExtender>

                                    <asp:Panel ID="PanelPRClone" runat="server" CssClass="Popup_PRAZ">

                                        <div class="Item-Dailog-content-header">
                                            <div style="width: 146px !important">
                                                <p>
                                                    Item Search  
                                                </p>
                                            </div>
                                            <div style="display: block;">
                                                <div class="AHSearchWrapper" style="margin: -30px -2px -3px 90px; width: 520px">

                                                    <asp:TextBox
                                                        ID="txtPRItemSearch"
                                                        runat="server"
                                                        SkinID="ah-textbox-dashboard"
                                                        placeholder="Search by Item / Article Name"
                                                        MaxLength="100"></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="aceSearchByItemonPRClone" runat="server" ServiceMethod="GetItemsByCategoryId"
                                                        TargetControlID="txtPRItemSearch" CompletionListElementID="DivClone" CompletionInterval="0"
                                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                        CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                                                    </asp:AutoCompleteExtender>
                                                    <asp:Button
                                                        ID="btnPrCloneSearch"
                                                        runat="server"
                                                        SkinID="ah-btn-dashboard"
                                                        Text="Search" OnClick="btnPrCloneSearch_Click" />

                                                </div>
                                                <div id="DivClone" style="width: 290px !important;">
                                                </div>
                                            </div>

                                            <span style="font-size: 12px; float: left; margin-top: -66px;">
                                                <asp:Label ID="lblErrorClone" runat="server" CssClass="error"></asp:Label>
                                            </span>

                                            <span id="ahPrClone">
                                                <i class="fa fa-times-circle" style="font-size: 24px; float: right; margin-top: -70px;" onclick="PRcancelClick();return false;" aria-hidden="true"></i>
                                            </span>
                                        </div>

                                        <div style="margin-left: 533px; margin-bottom: 20px;">
                                            <asp:Button ID="btnClone" runat="server" Text="Select" OnClick="btnClone_Click" />
                                        </div>

                                        <div style="width: 563px; height: 400px; overflow-y: scroll; position: relative; left: 40px; margin-top: 0;">
                                            <asp:GridView ID="gvPrClone" EmptyDataText="No IR is available." DataKeyNames="Issue_Request_ID" AutoGenerateColumns="false" runat="server" SkinID="WithOutPaging">
                                                <Columns>

                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:RadioButton ID="rbdIRIds" ClientIDMode="Static" AutoPostBack="true" GroupName="Fruits" runat="server" OnCheckedChanged="rbdIRIds_CheckedChanged" Checked='<%# Container.DataItem("Status_ID") %>' onchange='<%# "SelectedPRID(" + Container.DataItem("Issue_Request_ID").ToString() + ")"%>' />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField HeaderText="IR ID" DataField="Transaction_ID" />
                                                    <asp:BoundField HeaderText="IR Date" DataFormatString="{0:dd/MM/yyyy}" DataField="Make_Date" />

                                                </Columns>
                                                <EmptyDataRowStyle CssClass="emptyrow" />
                                                <HeaderStyle CssClass="headerstyle2" />
                                                <FooterStyle CssClass="footerstyle"></FooterStyle>
                                                <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                                <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                                <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>

                                            </asp:GridView>
                                        </div>

                                    </asp:Panel>
                                </div>
                            </td>
                        </tr>

                        <tr>
                            <asp:HiddenField ID="hdnItemID" runat="server" />
                            <td class="tdRight" style="width: 190px">
                                <%--Issue Request ID <span class="error">*</span>--%>
                                <asp:Label ID="lblIssueRequestID" Visible="false" Text="Issue Request ID" runat="server"> </asp:Label>
                            </td>
                            <td class="tdLeft" style="width: 400px">
                                <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtTransactionID" Visible="false" runat="server" ReadOnly="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                            ErrorMessage="Transaction ID is required!" ControlToValidate="txtTransactionID"
                                            EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Property &nbsp </span>
                            </td>
                            <td>
                                <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                                <div style="display: none">
                                    <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                                </div>
                            </td>
                            <td class="tdRight">Request Date <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtMRRDate" runat="server" MaxLength="10" ReadOnly="True" SkinID="small-textbox"></asp:TextBox>

                                        <asp:RegularExpressionValidator ID="revMRRDate" runat="server" CssClass="error" ErrorMessage="MRR date is required as dd/mm/yyyy!"
                                            ControlToValidate="txtMRRDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                                ID="rfvMRRDate" runat="server" CssClass="error" ErrorMessage="MRR Date is required!"
                                                ControlToValidate="txtMRRDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>

                            <td class="tdRight">Request by Department &nbsp  </span>
                            </td>
                            <td class="tdLeft">
                                <asp:Label ID="lblDepartment" runat="server"> </asp:Label>
                                <div style="display: none">
                                    <asp:Label ID="lblDepartmentID" runat="server"> </asp:Label>
                                </div>
                            </td>
                            <td class="tdRight">&nbsp;Required Date <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                    <ContentTemplate>
                                        <div style="position: relative">
                                            <asp:TextBox ID="txtMRDate" runat="server" MaxLength="10" SkinID="small-textbox"></asp:TextBox>
                                            <asp:Image ID="imgMRDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                            <asp:CalendarExtender ID="ceMRDate" CssClass="MyCalendar" runat="server"
                                                TargetControlID="txtMRDate" Format="dd/MM/yyyy" PopupButtonID="imgMRDate">
                                            </asp:CalendarExtender>
                                            <asp:RegularExpressionValidator ID="revMRDate" runat="server" CssClass="error" ErrorMessage="Material Required date is required as dd/mm/yyyy!"
                                                ControlToValidate="txtMRDate" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>
                                            <asp:RequiredFieldValidator ID="rfvMRDate" runat="server" CssClass="error" ErrorMessage="Material Required Date is required!"
                                                ControlToValidate="txtMRDate">*</asp:RequiredFieldValidator>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Required Type <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlRFTypeID" OnSelectedIndexChanged="ddlRFTypeID_SelectedIndexChanged" runat="server" AutoPostBack="True" Enabled="false">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvRFTypeID" runat="server" CssClass="error" ErrorMessage="Required Type is required."
                                            ControlToValidate="ddlRFTypeID">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">Store <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="upd_pnl_Store" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlStore" AutoPostBack="true" OnSelectedIndexChanged="ddlStore_SelectedIndexChanged" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvStore" runat="server" ValidationGroup="Save"
                                            CssClass="error" ErrorMessage="Store is required." ControlToValidate="ddlStore">
                                        </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Required For <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="up_Required_For" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hdnRequired" runat="server" />
                                        <asp:TextBox ID="txtRequiredID" runat="server" AutoPostBack="true" MaxLength="50" TabIndex="10"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtRequiredID"
                                            ErrorMessage="Required For is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                        </asp:RequiredFieldValidator>
                                        <asp:AutoCompleteExtender ID="aceRequiredID" runat="server" ServiceMethod="GetEmplyeeORDepartmentList"
                                            TargetControlID="txtRequiredID" CompletionListElementID="Div" CompletionInterval="0"
                                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedValue">
                                        </asp:AutoCompleteExtender>
                                        <div id="Div">
                                        </div>
                                        <asp:Label ID="lblDepartmentName" runat="server"></asp:Label>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <td class="tdRight">
                                <asp:Label ID="lblStatus" Text="Status" runat="server" Visible="false"></asp:Label>
                            </td>

                            <td class="tdLeft">
                                <asp:Label ID="txtStatus" Text="Status" runat="server" Visible="false"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">Segment
                            </td>
                            <td class="tdLeft" colspan="2">
                                <asp:DropDownList ID="ddlMealPeriod" runat="server">
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlMealType" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Label ID="lblStore" runat="server" Style="margin-left: -39px;" Visible="false" Text="Closed"></asp:Label>
                            </td>
                            <td class="tdLeft" style="padding-bottom: 5px;">
                                <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkClosed" AutoPostBack="true" Style="margin-left: -479px;" Visible="false" Enabled="false" runat="server" OnCheckedChanged="chkClosed_CheckedChanged"></asp:CheckBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr>
                            <td class="tdRight">Comment
                            </td>
                            <td class="tdLeft" colspan="3">
                                <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtRemarks" runat="server" Width="550px" Rows="1" TextMode="MultiLine"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <div id="dvCepISDetails" runat="server">
                    <asp:CollapsiblePanelExtender ID="cepISDetails" runat="server" CollapseControlID="pnlCollapsible_ItemDetails"
                        Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_ItemDetails" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="pnlCollapsible_ItemDetails_Image1" TargetControlID="pnlItemDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_ItemDetails" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="pnlCollapsible_ItemDetails_Image1" runat="server" ImageAlign="AbsMiddle" />
                            Item / Article Detail
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlItemDetails" runat="server" CssClass="tbl-content-cms">
                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="width: 228px;"></td>
                                <td class="tdLeft" style="width: 135px;">
                                    <asp:Label ID="lblPerishable" runat="server" Text="Show Perishable Article" Visible="true"></asp:Label>
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_IsPerishable" Visible="true" AutoPostBack="true" OnCheckedChanged="chkbx_IsPerishable_CheckedChanged" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>

                        <br />

                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="padding-left: 270px;">
                                    <asp:HiddenField ID="hdnItemSearch" runat="server" />
                                    <asp:Label ID="lblAddItem" Style="padding-left: 20px; padding-right: 8px;" runat="server" Text="Search Item / Article"></asp:Label>

                                    <asp:TextBox ID="txtItemSearch" placeholder="Search by Item / Article Name" runat="server" Width="500px"></asp:TextBox>
                                    <asp:Button ID="btnSearchItem" runat="server" CssClass="button" Text="Add Item" OnClick="btnSearchItem_Click" />
                                    <asp:AutoCompleteExtender ID="aceItemSearch" runat="server" ServiceMethod="GetItemName"
                                        TargetControlID="txtItemSearch" CompletionListElementID="DivItemSearch" CompletionInterval="0"
                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                        CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedItemCode">
                                    </asp:AutoCompleteExtender>
                                    <div id="DivItemSearch">
                                    </div>
                                </td>
                            </tr>
                        </table>

                        <br />

                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td></td>
                                <%--                                <td class="tdLeft" style="padding-left: 237px;">
                                Major Group Category
                                <td class="tdLeft">
                                    <asp:DropDownList ID="SecondLevelCategory" AutoPostBack="True" runat="server" OnSelectedIndexChanged="SecondLevelCategory_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvsecondlevel" runat="server" ControlToValidate="SecondLevelCategory"
                                        ErrorMessage="Major Group Category is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem">*</asp:RequiredFieldValidator>
                                </td>--%>
                                <td class="tdLeft" style="padding-left: 366px;">
                                    <asp:Button ID="AddItems" runat="server" Text="Pick Items" UseSubmitBehavior="false" CausesValidation="true" ValidationGroup="AddItem" OnClick="AddItems_Click" />
                                </td>
                            </tr>
                        </table>

                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="width: 600px;"></td>
                                <td>
                                    <div style="display: none">
                                        <asp:Button ID="Cancel" runat="server" Text="Cancel" />
                                    </div>

                                    <div style="height: 10px;">

                                        <ajaxToolkit:ModalPopupExtender ID="mpIR" runat="server" PopupControlID="Panl1" BehaviorID="modalbehaviorIR" TargetControlID="AddItems"
                                            CancelControlID="Cancel" BackgroundCssClass="Background_IRAZ" OkControlID="AddItems" OnCancelScript="cancelClick();">
                                        </ajaxToolkit:ModalPopupExtender>

                                        <asp:Panel ID="Panl1" runat="server" CssClass="Popup_AZ">

                                            <div class="Item-Dailog-content-header">
                                                <div style="width: 146px !important">
                                                    <p>
                                                        Categories & Items  
                                                    </p>
                                                </div>
                                                <div style="display: block;">
                                                    <div class="AHSearchWrapper" style="margin: -30px -2px -3px 165px; width: 600px">

                                                        <asp:TextBox
                                                            ID="txtSearchGlobally"
                                                            runat="server"
                                                            SkinID="ah-textbox-dashboard"
                                                            placeholder="Search by Item / Article Name"
                                                            MaxLength="100"></asp:TextBox>
                                                        <asp:AutoCompleteExtender ID="aceSearchByItem" runat="server" ServiceMethod="GetTransactionByItemName"
                                                            TargetControlID="txtSearchGlobally" CompletionListElementID="Div2" CompletionInterval="0"
                                                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                            CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                                                        </asp:AutoCompleteExtender>
                                                        <asp:Button
                                                            ID="BtnSearch"
                                                            runat="server"
                                                            SkinID="ah-btn-dashboard"
                                                            Text="Search" OnClick="BtnSearch_Click" />

                                                    </div>
                                                    <div id="Div2" style="width: 290px !important;">
                                                    </div>
                                                </div>

                                                <span style="font-size: 12px; float: left; margin-top: -66px;">

                                                    <asp:Label ID="lblerror2" runat="server" CssClass="error"></asp:Label>

                                                </span>

                                                <span id="ahDropDownClose">

                                                    <i class="fa fa-times-circle" style="font-size: 24px; float: right; margin-top: -70px;" onclick="cancelClick();return false;" aria-hidden="true"></i>
                                                </span>

                                            </div>
                                            <div style="display: none">
                                                <asp:TextBox ID="txtItemsID" runat="server"></asp:TextBox>
                                                <asp:TextBox ID="ClientTxt" runat="server"></asp:TextBox>
                                            </div>

                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkbx_MostFrequent" CssClass="MostFrequentCheckBox" runat="server" Text="Most frequently used item" AutoPostBack="true" OnCheckedChanged="chkbx_MostFrequent_CheckedChanged" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblmdynamicChanges" runat="server" CssClass="dynamicname"></asp:Label>
                                                    </td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td></td>
                                                    <td>
                                                        <asp:Label ID="lblcdynamicChanges" runat="server" CssClass="dynamicname"></asp:Label>
                                                    </td>
                                                    <td>
                                                </tr>
                                            </table>

                                            <div class="ButtongSetting">
                                                <asp:Button ID="AddnClose" runat="server" Text="Add selected item & Close" UseSubmitBehavior="false" OnClick="AddnClose_Click" CssClass="ButtongSetting" />
                                            </div>
                                            <div id="DivhidenShow" runat="server" style="display: block; height: 10px; border: 0; border-top: 1px solid #ccc; margin: 11px 12px 4px 0px; padding: 0;"></div>
                                            <div>
                                                <asp:Label ID="lblsecondlevel_A" runat="server" CssClass="AddBoldSpecificfont"></asp:Label>
                                            </div>
                                            <div style="overflow: auto; width: 250px; height: 500px;">
                                                <asp:ListView runat="server" ID="ListCategorynItem" DataKeyNames="Category_ID">
                                                    <LayoutTemplate>
                                                        <table runat="server" id="table1">
                                                            <tr runat="server" id="itemPlaceholder"></tr>
                                                        </table>
                                                    </LayoutTemplate>
                                                    <ItemTemplate>
                                                        <tr runat="server">
                                                            <td valign="middle">
                                                                <span class="spritor" style="display: block;"></span>
                                                            </td>
                                                            <td>
                                                                <asp:LinkButton ID="Category_btn" Text='<%#Eval("Category_Name") %>' runat="server" OnClientClick="OnClick(this)" OnClick="Category_btn_Click1" CssClass="RemoveBoldSpecificfont" />
                                                                <div style="display: none">
                                                                    <asp:Label ID="ID_Category" runat="server" Text='<%#Eval("Category_ID") %>'></asp:Label>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:ListView>
                                            </div>
                                            <div style="width: 633px; position: relative; left: 259px; margin-top: -515px">
                                                <asp:GridView ID="CatalogID" AllowPaging="False" EmptyDataText="No item is available." DataKeyNames="Item_ID" AutoGenerateColumns="false" SkinID="WithOutPaging" runat="server">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkItemID" Checked='<%# Container.DataItem("StatusID") %>' runat="server" onclick="OnselectedValueDisplayintextbox(this)" />
                                                                <div style="display: none">
                                                                    <table>
                                                                        <asp:Label ID="ItemID" Text='<%# Eval("Item_ID")%>' runat="server"></asp:Label>
                                                                    </table>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                                                        <asp:BoundField HeaderText="Item / Article Name" DataField="Item_Name" />
                                                        <asp:BoundField HeaderText="Description" DataField="Description" />
                                                        <%--<asp:BoundField HeaderText="Requested Quantity" DataField="Quantity" />--%>
                                                        <asp:BoundField HeaderText="UoM" DataField="Measurement_Type" />
                                                        <%--                                                        <asp:BoundField HeaderText="Stock Available" DataField="StockQty" />--%>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="emptyrow" />
                                                    <HeaderStyle CssClass="headerstyle2" />
                                                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                                                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                                                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                                                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>

                                                </asp:GridView>
                                            </div>

                                            <div style="margin-top: 20px; margin-bottom: 70px; margin-left: 250px;" align="center">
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

                                        </asp:Panel>
                                    </div>
                                </td>

                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel3509" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="btnLoadItems" runat="server" Visible="false" CssClass="button"
                                                Text="Add Item"></asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                </td>
                            </tr>
                        </table>

                        <br />
                        <div class="clear">
                        </div>
                        <br />
                        <br />
                        <br />
                        <div style="overflow-y: scroll; position: relative; margin-top: -38px;">
                            <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="gvItemDetail" runat="server" Width="100%" ShowFooter="true"
                                        AutoGenerateColumns="false" SkinID="WithOutPaging" EmptyDataText="No Item Data Found!">
                                        <Columns>
                                            <%--                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnDelItem" runat="server" CausesValidation="false" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>--%>
                                            <asp:TemplateField HeaderText="S.No.">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex+1 %>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblSNo" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item ID">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblItemID" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemID" runat="server" Text='<%#Container.DataItem("Item_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Item / Article Name">
                                                <FooterTemplate>
                                                    <asp:Label ID="lblItemName" runat="server"></asp:Label>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemName" runat="server" Text='<%#Container.DataItem("Item_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Container.DataItem("Description")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblDescription" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Request Quantity">
                                                <ItemTemplate>
                                                    <%--<asp:TextBox ID="txtItemQuantityEdit" runat="server" Text='<%# String.Format("{0:0.##}",Container.DataItem("Quantity")) %>' SkinID="text-small"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvItemQuantityEdit" runat="server" Enabled="False"
                                                    EnableViewState="False" ControlToValidate="txtItemQuantityEdit" CssClass="error"
                                                    ErrorMessage="Item Quantity is required!">*</asp:RequiredFieldValidator>
                                                <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityEdit" runat="server" TargetControlID="txtItemQuantityEdit"
                                                    FilterType="Custom" ValidChars=".0123456789" />--%>
                                                    <asp:TextBox ID="txtItemQuantityEdit" runat="server" Text='<%# String.Format("{0:0.##}", Container.DataItem("Quantity"))%>' onchange="add(this)" SkinID="text-small"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvItemQuantityEdit" ValidationGroup="gvItemDetail" runat="server" Enabled="False"
                                                        ControlToValidate="txtItemQuantityEdit" CssClass="error"
                                                        ErrorMessage="Item Quantity is required!">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="revItemQuantityEdit" runat="server" CssClass="error" Style="display: block" ValidationGroup="gvItemDetail" ErrorMessage="Quantity can't have more than 2 decimal places"
                                                        ControlToValidate="txtItemQuantityEdit" ValidationExpression="^\d+([\.\d].{1,2})?$"></asp:RegularExpressionValidator>
                                                    <asp:FilteredTextBoxExtender ID="ftetxtItemQuantityEdit" runat="server" TargetControlID="txtItemQuantityEdit"
                                                        FilterType="Custom" ValidChars=".0123456789" />

                                                    <%-- <asp:Label ID="lblItemQuantityEdit" runat="server" Text='<%# String.Format("{0:0.##}",Container.DataItem("Requested_Quantity")) %>'></asp:Label>--%>
                                                </ItemTemplate>
                                                <FooterTemplate>

                                                    <%--<ajaxToolkit:MaskedEditExtender ID="ftetxtItemQuantityEdit" runat="server" Mask="9.99"
                                                    ClearTextOnInvalid="true" ClearMaskOnLostFocus="true" MessageValidatorTip="true"
                                                    MaskType="Number" InputDirection="LeftToRight" TargetControlID="txtItemQuantityEdit" ErrorTooltipEnabled="True" />--%>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="UoM">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblMeasurementType" runat="server" Text='<%#Container.DataItem("Measurement_Type")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblMeasurementType" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Stock/Direct">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStockNonStock" runat="server" Text='<%#Container.DataItem("StockNonStock")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Serialized">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSerialized" runat="server" Text='<%#Container.DataItem("Serialized")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Perishable">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPerishable" runat="server" Text='<%#Container.DataItem("Perishable")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Unit Price">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="lblUnitPrice" Width="100" Enabled="false" runat="server" Text='<%#String.Format("{0:0.##}", Container.DataItem("Unit_Price"))%>'></asp:TextBox>
                                                </ItemTemplate>

                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Total Price">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="lblTotalPrice" Width="100" Enabled="false" runat="server" Text='<%#String.Format("{0:0.##}", Container.DataItem("Total_Price"))%>'></asp:TextBox>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Stock in Hand">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblStock" runat="server" Text='<%#Container.DataItem("StockQty")%>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="lblStock" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <table>
                                <tr>

                                    <td style="margin-left: 380px; float: left">
                                        <asp:Label ID="lblTotal" runat="server" Text='Total'></asp:Label>
                                    </td>
                                    <td style="margin-left: 95px; float: left">
                                        <asp:Label ID="llblToal" runat="server" Visible="true"></asp:Label>
                                    </td>

                                    <td style="margin-left: 635px; float: right;">
                                        <asp:Label ID="bltotalprice" runat="server" Visible="true"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                </div>
                <br />
                <br />
                <br />
                <asp:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_Signatories"
                    Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                    ExpandControlID="pnlCollapsible_Signatories" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    ImageControlID="pnlCollapsible_Signatories_Image1" TargetControlID="pnlSignatories">
                </asp:CollapsiblePanelExtender>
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
                            <td class="tdRight" style="width: 250px">Prepared By
                            </td>
                            <td style="width: 100px">

                                <asp:DropDownList ID="ddlPreparedBy" runat="server" EnableTheming="false"
                                    CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required."
                                    ControlToValidate="ddlPreparedBy" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>

                            <td class="tdLeft">
                                <asp:TextBox ID="txtPreparedDate" runat="server" MaxLength="10"></asp:TextBox><asp:RegularExpressionValidator
                                    ID="revPreparedDate" runat="server" CssClass="error" ErrorMessage="Date is required as dd/mm/yyyy"
                                    ControlToValidate="txtPreparedDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator><asp:RequiredFieldValidator
                                        ID="rfvPreparedDate" runat="server" CssClass="error" ErrorMessage="Prepared Date is required."
                                        ControlToValidate="txtPreparedDate" EnableClientScript="False">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <div id="dvApprovals" runat="server">
                            <tr>

                                <td class="tdRight" style="width: 250px">
                                    <asp:Label ID="lblApprovedBy1" runat="server" Visible="False"></asp:Label>
                                </td>
                                <td>

                                    <asp:DropDownList ID="ddlCheckedBy" Visible="false" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                                        CssClass="DropDown" Style="width: 200px !important">
                                    </asp:DropDownList>
                                    <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                                </td>

                                <td>
                                    <asp:TextBox ID="txtCheckedDate" runat="server" Visible="false" MaxLength="10" ReadOnly="True"></asp:TextBox>&nbsp;
                                            <asp:Label ID="lblStatusApproved1" runat="server"></asp:Label>

                                    <tr>

                                        <td class="tdRight" style="width: 250px">
                                            <asp:Label ID="lblApprovedBy2" runat="server" Visible="False"></asp:Label>
                                        </td>
                                        <td>

                                            <asp:DropDownList ID="ddlApprovedBy" runat="server" Visible="false" SkinID="WithOutJquery" EnableTheming="false"
                                                CssClass="DropDown" Style="width: 200px !important">
                                            </asp:DropDownList>
                                        </td>

                                        <td>
                                            <asp:TextBox ID="txtApprovedDate" runat="server" MaxLength="10" Visible="false" ReadOnly="True"></asp:TextBox>&nbsp;
                                            <asp:Label ID="lblStatusApproved2" runat="server"></asp:Label>

                                        </td>
                                    </tr>
                                    <td class="tdRight" style="width: 250px">
                                        <asp:Label ID="lblApprovedBy3" runat="server" Visible="False"></asp:Label>
                                    </td>
                                    <td>

                                        <asp:DropDownList ID="ddlApprovedBy3" runat="server" Visible="false" SkinID="WithOutJquery" Enabled="false" EnableTheming="false"
                                            CssClass="DropDown" Style="width: 200px !important">
                                        </asp:DropDownList>
                                    </td>

                                    <td>
                                        <asp:TextBox ID="txtApprovedDate3" runat="server" MaxLength="10" Visible="false" ReadOnly="True"></asp:TextBox>&nbsp;
                                                <asp:Label ID="lblStatusApproved3" runat="server"></asp:Label>
                                    </td>
                            </tr>
                            <tr>
                                <td class="tdRight" style="display: none">Received By Inventory
                                </td>
                                <td class="tdLeft">

                                    <asp:DropDownList ID="ddlReceivedBy" Visible="false" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                                        CssClass="DropDown" Style="width: 200px !important">
                                    </asp:DropDownList>
                                </td>

                                <td class="tdLeft">
                                    <asp:TextBox ID="txtReceivedDate" Visible="false" runat="server" MaxLength="10"></asp:TextBox>&nbsp;
                        
                                </td>
                            </tr>
                        </div>
                    </table>

                    <table class="tbl-content-cms">

                        <tr>
                            <td class="tdRight" style="width: 250px">Comments / Justification
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtSendingReasonEdit" runat="server" Width="588px" TextMode="MultiLine"
                                            Rows="1"></asp:TextBox>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdCenter" colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                                    <ContentTemplate>
                                        <asp:ValidationSummary ID="vsMRR" runat="server" CssClass="error" ShowSummary="false"
                                            Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" colspan="2">
                                <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" CssClass="button" Text="Save"></asp:Button>
                                        <asp:Button ID="btnApproved" runat="server" CssClass="button" Width="79" CausesValidation="true" Visible="false" Text="Approve" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" Text="Disapprove" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="true" Visible="false" Text="Send Back To Initiator" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <br />
                                        <br />
                                        <asp:Button ID="btnGenerateIssueNote" runat="server" Visible="false" Text="Generate Issue Note" OnClick="btnGenerateIssueNote_Click"></asp:Button>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            .
                        </tr>
                    </table>
                </asp:Panel>
                <br />
                <asp:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals"
                    Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                    ExpandControlID="pnlCollapsible_Approvals" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    ImageControlID="pnlCollapsible_Approvals_Image1" TargetControlID="pnlApprovals">
                </asp:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_Approvals" Visible="false" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="pnlCollapsible_Approvals_Image1" runat="server" ImageAlign="AbsMiddle" />
                        Routing
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlApprovals" runat="server" CssClass="tbl-content-cms">
                    <br />
                    <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvForwardSummary" Width="100%" runat="server" AutoGenerateSelectButton="false"
                                AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                                <Columns>
                                    <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                    <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="Sent_Date"
                                        HeaderText="Sent Date"></asp:BoundField>
                                    <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="gridscroll">
                        <asp:DataGrid ID="dgMRRDetail2" runat="server" Width="100%" DataKeyField="Transaction_ID"
                            AutoGenerateColumns="False" ShowFooter="True" PageSize="25" AllowSorting="True">
                            <Columns>
                                <asp:TemplateColumn HeaderText="Issue ID">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnIssueRef" Text='<%#Container.DataItem("Transaction_ID")%>'
                                            runat="server" CommandName="Click">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                                <asp:TemplateColumn HeaderText="Transaction">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDocument" Text='<%#Container.DataItem("Document_Name")%>'
                                            runat="server" CommandName="Click">
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateColumn>
                            </Columns>
                        </asp:DataGrid>
                    </div>
                    <br />
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div class="clear">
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

    <%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">

    <style type="text/css">
        .style1 {
            width: 50%;
        }
    </style>

    <script type="text/javascript">

        function SelectedValue(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnRequired.ClientID%>');
            DepCode.value = evalue;
            var name = source._element.value.split(' | ');
            DepCode.value = name[0].trim();
            source._element.value = name[1].trim();
        }

        function SelectedItemCode(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnItemSearch.ClientID%>');
            DepCode.value = evalue;

            var name = source._element.value.split(' | ');
            $("#hdnItemSearch").val(name[0].trim());
            DepCode.value = name[0].trim();
            console.log(DepCode);
            source._element.value = name[1].trim();
        }

        function SelectedItemID(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<% = hdnItemID.ClientID%>');
            DepCode.value = evalue;

            var name = source._element.value.split(' | ');
            $("#hdnItemID").val(name[0].trim());
            DepCode.value = name[0].trim();
            console.log(DepCode);
            source._element.value = name[1].trim();
        }

        function cancelClick() {
            $find('modalbehaviorIR').hide();
        }

        function PRcancelClick() {
            $find('PRCloneBehavior').hide();
        }

        function OnselectedValueDisplayintextbox(s, e) {

            var GetHideValue = $("#<%=txtItemsID.ClientID%>").val();

            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;
                if (GetHideValue != "") {

                    $("#<%=txtItemsID.ClientID%>").val(GetHideValue + "," + GetSelectedValue);
                }
                else {
                    $("#<%=txtItemsID.ClientID%>").val(GetSelectedValue);

                }
            }
            else if (s.checked == false) {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=txtItemsID.ClientID%>").val(RemoveValue);

            }
    }

    function SelectedPRID(AMRID) {
        $("#<%=txthdnIRID.ClientID%>").val(AMRID);
    }


    function OnClick(e) {

        var GetHideValue = $("#<%=ClientTxt.ClientID%>").val();

        var GetSelectedValue = e.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
        $("#<%=ClientTxt.ClientID%>").val(GetSelectedValue);
    }




    //$(function add(ctrl) {
    //    $("[id*=txtItemQuantityEdit]").val("0");
    //    //Check whether Quantity value is valid Float number.
    //    var quantity = parseFloat($.trim($(this).val()));
    //    if (isNaN(quantity)) {
    //        quantity = 0;
    //    }

    //    //Update the Quantity TextBox.
    //    $(this).val(quantity);

    //    //Calculate and update Row Total.
    //    var row = $(this).closest("tr");
    //    $("[id*=lblTotalPrice]", row).html(parseFloat($(".lblUnitPrice", row).html()) * parseFloat($(this).val()));

    //    //Calculate and update Grand Total.
    //    var grandTotal = 0;
    //    $("[id*=lblTotalPrice]").each(function () {
    //        grandTotal = grandTotal + parseFloat($(this).html());
    //    });
    //    alert(grandTotal.toString());
    //    //$("[id*=lblGrandTotal]").html(grandTotal.toString());
    //});


    //function add(ctrl) {
    //    var table = $("#MainContent_GridView1");
    //    table.find('tr').each(function () {
    //        var Qty = $('input[title="Qty"]').val();
    //        var unit = $('input[title="Unit"]').val();
    //        var tot = Qty * unit;
    //        $('input[title="Total"]').val(tot);
    //    });
    function add(ctrl) {
        var qty = 0;
        var TotalPrice = 0;
        var unitprice = 0;
        var grid = document.getElementById("<%= gvItemDetail.ClientID%>");
        for (var i = 0; i < grid.rows.length - 2; i++) {
            var txtqty = $("input[id*=txtItemQuantityEdit]")
            var lblUnitPrice = $("input[id*=lblUnitPrice]")
            var witoutcommaunitprice = lblUnitPrice[i].value.replace(/,/g, '');

            if (txtqty[i].value != "0") {
                var gQty = txtqty[i].value
                qty = qty + parseFloat(gQty)
                unitprice = unitprice + parseFloat(witoutcommaunitprice)
                $("input[id*=lblTotalPrice]")[i].value = (parseFloat(gQty) * parseFloat(witoutcommaunitprice)).toFixed(2)
                TotalPrice = TotalPrice + parseFloat((parseFloat(gQty) * parseFloat(witoutcommaunitprice)).toFixed(2))

            }
            else {
                $("input[id*=lblTotalPrice]")[i].value = 0;
            }
        }
        $('#<%=llblToal.ClientID%>').html(qty);
        $('#<%=bltotalprice.ClientID%>').html(parseFloat(TotalPrice.toFixed(2)));
    }


    //if (GridView1.SelectedIndex == i)
    //{
    //    LinkButton lb = (LinkButton) GridView1.Rows[i].Cells[0].Controls[0];



    //}

        <%--var Qty = $('#<%=llblToal.ClientID%>').html();
            var TotalValue = $('#<%=bltotalprice.ClientID%>').html();
        var requestqty = ctrl.value; //for request qty
        var row = ctrl.parentNode.parentNode //for gridview row
        var uprice = row.cells[6].children[0]; // for unit price
        var totprice = row.cells[7].children[0]; // for total price
        totprice.innerText = Number(Math.round(requestqty * uprice.innerText + 'e2') + 'e-2'); // for setting the total value
            if (Qty != "") {

                Qty = parseFloat(Qty) + parseFloat(requestqty)
                TotalValue = parseFloat(TotalValue) + parseFloat(totprice.innerText)
            }
            else {
                Qty = requestqty
                TotalValue = totprice.innerText
            }
            $('#<%=llblToal.ClientID%>').html(Qty);
        $('#<%=bltotalprice.ClientID%>').html(TotalValue);--%>
        //}
    </script>

</asp:Content>
