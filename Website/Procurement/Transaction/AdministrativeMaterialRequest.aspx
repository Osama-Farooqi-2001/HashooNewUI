<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true"
    EnableEventValidation="true" CodeFile="AdministrativeMaterialRequest.aspx.vb" MaintainScrollPositionOnPostback="true"
    Inherits="AdministrativeMaterialRequest" %>


<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">

    <div class="content-header">
        <p>
            Purchase Request  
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

                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txthdnApprovalSequence" runat="server" Style="display: none;"></asp:TextBox>
                            <asp:TextBox ID="txtApprovals" runat="server" Style="display: none;"></asp:TextBox>
                            <asp:TextBox ID="txthdnPRID" runat="server" Style="display: none;"></asp:TextBox>
                        </td>
                    </tr>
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

                            <asp:Button ID="btnPRTemplateClone" runat="server" CssClass="button" Text="Clone PR"
                                UseSubmitBehavior="false" CausesValidation="false" OnClick="btnPRTemplateClone_Click" />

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
                                                    TargetControlID="txtPRItemSearch" CompletionListElementID="Div4" CompletionInterval="0"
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
                                            <div id="Div4" style="width: 290px !important;">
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
                                        <asp:GridView ID="gvPrClone" EmptyDataText="No PR is available." DataKeyNames="Administrative_Material_Requisition_ID" AutoGenerateColumns="false" runat="server" SkinID="WithOutPaging">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="rbdPRIds" ClientIDMode="Static" AutoPostBack="true" GroupName="Fruits" runat="server" OnCheckedChanged="rbdPRIds_CheckedChanged" Checked='<%# Container.DataItem("Status_ID") %>' onchange='<%# "SelectedPRID(" + Container.DataItem("Administrative_Material_Requisition_ID").ToString() + ")"%>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField HeaderText="PR ID" DataField="Transaction_ID" />
                                                <asp:BoundField HeaderText="Major Group Category" DataField="SecondLevelCategoryName" />
                                                <asp:BoundField HeaderText="PR Date" DataFormatString="{0:dd/MM/yyyy}" DataField="Prepared_Date" />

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
                        <td class="tdRight" style="width: 180px;">
                            <asp:Label ID="lblRequestReferenceID" Visible="False" runat="server"> PR ID <span class="error">*</span> </asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTransactionID" runat="server" Visible="false" ReadOnly="True"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvTransactionID" runat="server" CssClass="error"
                                        ControlToValidate="txtTransactionID" ErrorMessage="Transaction ID is required!"
                                        Display="Dynamic" Enabled="False">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="lblVersion" Text="Version" runat="server"></asp:Label>
                            &nbsp
                        </td>
                        <td>
                            <asp:Label ID="txtVersion" runat="server"> </asp:Label>
                        </td>
                    </tr>
                    <tr>

                        <div style="display: none">
                            <asp:Label ID="isCheckedValueOpexnCapex" runat="server"> </asp:Label>
                            <asp:Label ID="isCheckedbudgetnnonBudgeted" runat="server"></asp:Label>

                            <asp:TextBox ID="txtTotalValue" runat="server"></asp:TextBox>
                            <asp:RadioButton ID="IsthislastApproval" runat="server"></asp:RadioButton>
                            <asp:TextBox ID="Prepare_By_Employee_ID" runat="server"></asp:TextBox>
                        </div>

                        <asp:Label ID="IsBudgtedornonBudgeted" runat="server" Visible="false"></asp:Label>

                        <asp:HiddenField ID="hdnDepartmentCode" runat="server" />

                        <td class="tdRight">Property &nbsp </span>
                        </td>
                        <td>
                            <asp:Label ID="lblProperty" runat="server"> </asp:Label>
                            <div style="display: none">
                                <asp:Label ID="lblPropertyID" runat="server"> </asp:Label>
                            </div>
                        </td>

                        <td class="tdRight" style="width: 140px;">PR Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTransactionDate" runat="server" SkinID="small-textbox" ReadOnly="True"
                                        MaxLength="10"></asp:TextBox>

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

                        <td class="tdRight">Required Date <span class="error">*</span>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="upRequriedDate" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtMaterialRequiredDate" Enabled="false" runat="server" AutoPostBack="true" SkinID="small-textbox" OnTextChanged="txtMaterialRequiredDate_TextChanged"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtMaterialRequiredDate_CalendarExtender" Format="dd/MM/yyyy" OnClientDateSelectionChanged="checkDate" 
                                        runat="server" Enabled="True" TargetControlID="txtMaterialRequiredDate" PopupButtonID="imgMaterialRequiredDate">
                                    </asp:CalendarExtender>


                                    <asp:Image ID="imgMaterialRequiredDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <asp:RegularExpressionValidator ID="revMaterialRequiredDate" runat="server" ControlToValidate="txtMaterialRequiredDate" ErrorMessage="Please Enter a valid date in the format (dd/mm/yyyy)" ValidationGroup="Save" ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvMaterialRequiredDate" runat="server" ControlToValidate="txtMaterialRequiredDate"
                                        ErrorMessage="Required Date is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>
                        <td class="tdRight">Request for Department <span class="error">*  </span>
                        </td>

                        <td class="tdLeft">
                            <asp:TextBox ID="txtDepartment" runat="server" AutoPostBack="true" OnTextChanged="txtDepartment_TextChanged" MaxLength="50" TabIndex="10"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ControlToValidate="txtDepartment"
                                ErrorMessage="Request for Department is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                            <asp:AutoCompleteExtender ID="acedepartment" runat="server" ServiceMethod="GetDepartmentList"
                                TargetControlID="txtDepartment" CompletionListElementID="Div3" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedDeptCode">
                            </asp:AutoCompleteExtender>
                            <div id="Div3">
                            </div>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblIscatalogue" Text="Catalogue" runat="server">   </asp:Label>&nbsp;
                        </td>
                        <td class="tdLeft">
                            <asp:RadioButton ID="rdbListedItems" Text="Yes" runat="server" GroupName="A"
                                AutoPostBack="True" Visible="True" OnCheckedChanged="rdbListedItems_CheckedChanged1" />
                            <asp:RadioButton ID="rdbUnListedItems" Text="No" runat="server" GroupName="A"
                                AutoPostBack="True" Visible="True" OnCheckedChanged="rdbUnListedItems_CheckedChanged1" />
                        </td>
                        <td class="tdRight">Expenditure Type<span class="error"> * </span>
                        </td>

                        <%-- <td class="tdRight" style="padding-right: 10px">
                            <asp:Label ID="lblexpensetype" runat="server" Text="Expenditure Type"><span class="error">*</span></asp:Label>
                          

                        </td>--%>
                        <%--  <td class="tdLeft">
                                  <asp:DropDownList ID="ddlExpenseType" AutoPostBack="True" runat="server">
                            </asp:DropDownList>
                        </td>--%>

                        <td class="tdLeft">
                            <asp:UpdatePanel ID="Ajaxpanel9" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlExpenseType" OnSelectedIndexChanged="ddlExpenseType_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                    </asp:DropDownList>
    <%--                                <asp:RequiredFieldValidator ID="rfvExpenseType" runat="server" CssClass="error" ErrorMessage="Expenditure Type is required."
                                            ControlToValidate="ddlExpenseType" ValidationGroup="Save"></asp:RequiredFieldValidator>--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <%--                        <td class="tdLeft">
                            <asp:TextBox ID="ExpenditureTypeName_A" runat="server" ReadOnly="true">
                            </asp:TextBox>
                            <div style="display: none">
                                <asp:TextBox ID="ItemType" runat="server" ReadOnly="true">
                                </asp:TextBox>
                            </div>
                        </td>--%>
                    </tr>
                    <tr>
                        <asp:HiddenField ID="hdnItemID" runat="server" />

                        <td class="tdRight">PR Type <span class="error">*</span>
                        </td>

                        <td>
                            <asp:DropDownList ID="ddlPRType" AutoPostBack="True" runat="server" Enabled="false" OnSelectedIndexChanged="ddlPRType_SelectedIndexChanged" >
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlPRType" runat="server" ControlToValidate="ddlPRType"
                                ErrorMessage="PR Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>

                            
                            <asp:DropDownList ID="ddlCERType" AutoPostBack="True" runat="server" Visible="false"> 
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlCERType" runat="server" ControlToValidate="ddlCERType"
                                ErrorMessage="CER Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                            <asp:CheckBox ID="chkContractPR" runat="server" Text="Contract PR" OnCheckedChanged="chkContractPR_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                        </td>
                    
                        <td class="tdRight">
                            <asp:Label ID="lblBudgeted" runat="server" Text="Budgeted" Visible="false"></asp:Label>
                        </td>

                        <td class="tdleft">
                            <asp:CheckBox ID="rbdisbudgted" runat="server" Enabled="false" Visible="false"></asp:CheckBox>
                        </td>

                    </tr>
                    <%--hussain code for cer type Aug-22--%>
                    <%--<tr>
                        <td class="tdRight">
                            <asp:Label ID="lblCERType" runat="server" Visible="false"> CER Type <span class="error">*</span> </asp:Label>
                        </td>

                        <td>
                            <asp:DropDownList ID="ddlCERType" AutoPostBack="True" runat="server" Visible="false"> 
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlCERType" runat="server" ControlToValidate="ddlCERType"
                                ErrorMessage="CER Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem"></asp:RequiredFieldValidator>
                        </td>
                    </tr>--%>
                    <tr>
                        <td class="tdRight">
                            <asp:Label ID="lblStatus" runat="server"> Status <span class="error">*</span> </asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStatus" runat="server" Enabled="false">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvStatus" runat="server" ControlToValidate="ddlStatus" CssClass="error" Display="Dynamic" EnableViewState="False" ErrorMessage="Status is required!">*</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="isClosed" runat="server" Text="Closed" Visible="false"> </asp:Label>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsClosed" runat="server" Enabled="false" Visible="false" AutoPostBack="true" OnCheckedChanged="chkIsClosed_CheckedChanged"></asp:CheckBox>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Subject
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtComment" runat="server" Enabled="True" Width="500px" TextMode="SingleLine"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td></td>
                    </tr>
                </table>

                <div class="clear">
                </div>

                <div id="dvCepISDetails" runat="server">
                    <asp:CollapsiblePanelExtender ID="cepISDetails" runat="server" CollapseControlID="pnlCollapsible_ISDetails"
                        Collapsed="false" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_ISDetails" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="imgIs" TargetControlID="pnlItemServiceDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_ISDetails" runat="server" CssClass="collapsible-header">

                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgIs" runat="server" ImageAlign="AbsMiddle" />
                            Item / Article Detail
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlItemServiceDetails" runat="server" CssClass="tbl-content-cms">
                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="width: 228px;"></td>
                                <td class="tdLeft" style="width: 135px;">
                                    <asp:Label ID="lblPerishable" runat="server" Text="Show Perishable Article" Visible="false"></asp:Label>
                                </td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_IsPerishable" Visible="false" AutoPostBack="true" OnCheckedChanged="chkbx_IsPerishable_CheckedChanged" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="padding-left: 228px;">
                                    <asp:HiddenField ID="hdnItemSearch" runat="server" />
                                    <asp:Label ID="lblAddItem" Style="padding-left: 20px; padding-right: 8px;" runat="server" Text="Search Item / Article"></asp:Label>

                                    <asp:TextBox ID="txtItemSearch" placeholder="Search by Item / Article Name" runat="server" Width="500px"></asp:TextBox>
                                    <asp:Button ID="btnSearchItem" runat="server" CssClass="button" Text="Add Item" OnClick="btnSearchItem_Click" />
                                    <asp:AutoCompleteExtender ID="aceItemSearch" runat="server" ServiceMethod="GetItemName"
                                        TargetControlID="txtItemSearch" CompletionListElementID="DivItemSearch" CompletionInterval="0"
                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                        CompletionSetCount="500" UseContextKey="false" OnClientItemSelected="SelectedItemCode">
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
                                <td class="tdLeft" style="padding-left: 237px;">
                                Major Group Category
                                <td class="tdLeft">
                                    <asp:DropDownList ID="SecondLevelCategory" AutoPostBack="True" runat="server" OnSelectedIndexChanged="SecondLevelCategory_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvsecondlevel" runat="server" ControlToValidate="SecondLevelCategory"
                                        ErrorMessage="Major Group Category is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="AddItem">*</asp:RequiredFieldValidator>
                                </td>
                                <td class="tdLeft" style="padding-right: 532px;">
                                    <asp:Button ID="AddItems" runat="server" Text="Pick Items by Major Group" UseSubmitBehavior="false" CausesValidation="true" ValidationGroup="AddItem" OnClick="AddItems_Click" />
                                </td>
                            </tr>
                        </table>
                        <br />
                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                            <tr>
                                <td style="width: 545px;"></td>
                                <td>
                                    <div style="display: none">
                                        <asp:Button ID="Cancel" runat="server" Text="Cancel" />
                                    </div>

                                    <div style="height: 10px;">

                                        <ajaxToolkit:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panl1" BehaviorID="modalbehavior" TargetControlID="AddItems"
                                            CancelControlID="Cancel" BackgroundCssClass="Background_AZ" OkControlID="AddItems" OnCancelScript="cancelClick();">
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
                                                <asp:TextBox ID="txtSupplierIDs" runat="server"></asp:TextBox>
                                                <asp:TextBox ID="txtCatalogIDs" runat="server"></asp:TextBox>
                                                <asp:TextBox ID="txtCatalogItemDetailIDs" runat="server"></asp:TextBox>
                                            </div>

                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkbx_MostFrequent" CssClass="MostFrequentCheckBox" runat="server" Text="Most frequently used items" AutoPostBack="true" OnCheckedChanged="chkbx_MostFrequent_CheckedChanged" />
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
                                            <div id="DivhidenShow" runat="server" style="display: block; height: 1px; border: 0; border-top: 1px solid #ccc; margin: 11px 12px 4px 0px; padding: 0;"></div>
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
                                                                        <asp:Label ID="SupplierID" Text='<%# Eval("Supplier_ID")%>' runat="server"></asp:Label>
                                                                        <asp:Label ID="Catalog_ID" Text='<%# Eval("Catalog_ID")%>' runat="server"></asp:Label>
                                                                        <asp:Label ID="Catalog_Item_Detail_ID" Text='<%# Eval("Catalog_Item_Detail_ID")%>' runat="server"></asp:Label>
                                                                    </table>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Item ID" DataField="Item_ID" />
                                                        <asp:BoundField HeaderText="Item / Article Name" DataField="Item_Name" />
                                                        <asp:BoundField HeaderText="Description" DataField="Description" />
                                                        <asp:BoundField HeaderText="Unit Price" DataField="Unit_Price" DataFormatString="{0:##,##0.##}" />
                                                        <asp:BoundField HeaderText="Supplier" DataField="Supplier_Name" />
                                                        <asp:BoundField HeaderText="Expenditure Type" DataField="ExpenseType" />
                                                        <asp:BoundField HeaderText="Expense Budget ID" DataField="Expense_Budget_ID" Visible="false" />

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
                        <div class="clear">
                        </div>
                        <div style="width: 2000px; overflow-y: scroll; position: relative; margin-top: 0;">
                            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                <ContentTemplate>

                                    <asp:Label ID="lblDep" runat="server"></asp:Label>

                                    <asp:GridView ID="gvItemDetail" runat="server" Width="100%" SkinID="WithOutPaging" AllowPaging="false" AutoGenerateColumns="False"
                                        DataKeyNames="AMR_Item_Detail_ID" OnRowDeleting="gvItemDetail_RowDeleting" OnRowDataBound="gvItemDetail_RowDataBound">
                                        <Columns>
                                            <asp:CommandField ShowEditButton="false"></asp:CommandField>
                                            <asp:TemplateField HeaderText="S.No." Visible="false">
                                                <ItemTemplate>
                                                    <%#Container.DataItem("SNO")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="ExpenTypeID" Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpenTypeID" runat="server" Text='<%#Container.DataItem("ItemType")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblCategoryID" runat="server" Text='<%#Container.DataItem("Category_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Item Group Category">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblCategory" runat="server" Text='<%#Container.DataItem("Category_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Item ID">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemId" runat="server" Text='<%#Container.DataItem("Item_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Item / Article Name">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemName" runat="server" Text='<%#Container.DataItem("Item_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Description / Specification">

                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtItemDescription" runat="server" Text='<%#Container.DataItem("Item_Description")%>' TextMode="MultiLine"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvItemDescriptionAdd" runat="server" ControlToValidate="txtItemDescription"
                                                        ErrorMessage="Description / Specification is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Fixed Asset Code">
                                                <ItemTemplate>

                                                    <asp:TextBox ID="txtfixassetcode" runat="server" Text='<%#Container.DataItem("Fix_Asset_Code")%>'></asp:TextBox>

                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Quantity">

                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtItemQuantityAdd" Width="100px" runat="server" Text='<%# String.Format("{0:#,##0.##}",Container.DataItem("Quantity"))%>' SkinID="small-textboxNumeric"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvItemQuantityAdd" runat="server" ControlToValidate="txtItemQuantityAdd"
                                                        ErrorMessage="Quantity is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="fteItemQuantityAdd" runat="server" TargetControlID="txtItemQuantityAdd"
                                                        FilterType="Numbers">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>

                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="UOM">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblMeasurementType" runat="server" Text='<%#Container.DataItem("Measurement_Type")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Unit Price">

                                                <ItemTemplate>

                                                    <asp:TextBox Enabled="false" ID="txtUnitPrice" Width="100px" SkinID="small-textboxNumeric" runat="server" Text='<%#String.Format("{0:#,##0.##}",Container.DataItem("Unit_Price"))%>'></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfvUnitPrice" runat="server" ControlToValidate="txtUnitPrice"
                                                        ErrorMessage="Quantity is required" CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                                    <asp:FilteredTextBoxExtender ID="fteUnitPrice" runat="server" TargetControlID="txtUnitPrice"
                                                        FilterType="Custom, Numbers" ValidChars="123456789.,">
                                                    </asp:FilteredTextBoxExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="UnitPrice" Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblunitPrice" runat="server" Text='<%# Container.DataItem("Unit_Price")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Total Price">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblItemTotalPrice" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("ItemTotalPrice"))%>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Purpose" Visible="false">
                                                <ItemTemplate>
                                                    <asp:DropDownList SkinID="WithOutJquery" ValidationGroup="items"
                                                        runat="server" ID="ddlPurposeAdd" Width="100px" DataValueField="Purpose_ID" DataTextField="Purpose_Name"
                                                        DataSource='<%#fillddlPurpose()%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Expenditure Type" Visible="true">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpenTypeName" Width="100px" runat="server" Text='<%#Container.DataItem("Expenditure_Type_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Supplier Name" Visible="true">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblSupplierName" Width="100px" runat="server" Text='<%#Container.DataItem("Supplier_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Effective Date" Visible="true">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblEffectiveDate" Width="100px" runat="server" Text='<%#Container.DataItem("Effective_Date")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Validity Date" Visible="true">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblValidityDate" Width="100px" runat="server" Text='<%#Container.DataItem("Validity_Date")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Expense_Budget_ID" Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblExpenseBudgetID" Width="100px" runat="server" Text='<%#Container.DataItem("Expense_Budget_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Supplier_ID" Visible="false">

                                                <ItemTemplate>
                                                    <asp:Label ID="lblSupplierID" Width="100px" runat="server" Text='<%#Container.DataItem("Supplier_ID")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Budget Head" ControlStyle-CssClass="">
                                                <ItemTemplate>
                                                    <%#Container.DataItem("BudgetHead")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Budget Status" ControlStyle-CssClass="">
                                                <ItemTemplate>

                                                    <%#Container.DataItem("BudgetedStatus")%>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Available Budget Before">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblAvailableBudgetBefore" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("budgetedValueBefore"))%>'></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>


                                            <asp:TemplateField HeaderText="Available Budget After">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblbudgetedValueAfter" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("budgetedValueAfter"))%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField Visible="false">
                                                <FooterTemplate>
                                                    <asp:ValidationSummary ID="vsgrid1" CssClass="error" runat="server" ShowMessageBox="True"
                                                        ValidationGroup="items" ShowSummary="false" />
                                                    <asp:LinkButton ID="btnItemAdd" ValidationGroup="items" Text="Add" runat="server"
                                                        CommandName="Add" Visible="false"></asp:LinkButton>
                                                </FooterTemplate>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnItemDel" Text="Delete" runat="server" CommandName="Delete"
                                                        CausesValidation="false"></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <div style="display: none">
                                                        <table>
                                                            <asp:Label ID="Catalog_ID" Text='<%# Eval("Catalog_ID")%>' runat="server"></asp:Label>
                                                            <asp:Label ID="Catalog_Item_Detail_ID" Text='<%# Eval("Catalog_Item_Detail_ID")%>' runat="server"></asp:Label>
                                                        </table>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                            <ContentTemplate>
                                <table style="width: 100%; margin: 0px 0px 0px 523px">
                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel3171" runat="server">
                                                <ContentTemplate>
                                                    <asp:Button ID="btnCalculateTotalPrice" runat="server" CssClass="button" OnClick="btnCalculateTotalPrice_Click"
                                                        Text="Calculate Value" Width="170px" />
                                                    <asp:HiddenField ID="hdnBudgeted_Value" runat="server" />
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </asp:Panel>
                </div>

                <div id="dvCpeCost" runat="server" visible="false">
                    <asp:CollapsiblePanelExtender ID="cpeCost" runat="server" CollapseControlID="pnlCollapsible_Cost" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_Cost" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgCost" TargetControlID="pnlCostEstimations">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_Cost" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgCost" runat="server" ImageAlign="AbsMiddle" />
                            Cost Valuation
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>

                    <asp:Panel ID="pnlCostEstimations" runat="server" CssClass="tbl-content-cms">



                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvItemCostEstimation" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                    AutoGenerateColumns="false" DataKeyNames="Item_ID" ShowFooter="True">
                                    <Columns>
                                        <%--<asp:CommandField ShowEditButton="False"></asp:CommandField>--%>
                                        <asp:TemplateField HeaderText="Item ID" Visible="false">
                                            <ItemTemplate>
                                                <%#Container.DataItem("Item_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Budget Head" ControlStyle-CssClass="">
                                            <ItemTemplate>
                                                <%#Container.DataItem("BudgetHead")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Item / Article Name" Visible="true">
                                            <ItemTemplate>
                                                <%#Container.DataItem("Item_Name")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Budget Status" ControlStyle-CssClass="">
                                            <ItemTemplate>
                                                <%--                                                <asp:Label ID="lblBudgetedStatus" runat="server" Text='<%# Container.DataItem("BudgetedStatus")%>'></asp:Label>--%>
                                                <%#Container.DataItem("BudgetedStatus")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Available Budget Before">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAvailableBudgetBefore" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("budgetedValueBefore"))%>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Total Price">
                                            <ItemTemplate>
                                                <asp:Label ID="lblItemTotalPrice" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("ItemTotalPrice"))%>'></asp:Label>

                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Available Budget After">
                                            <ItemTemplate>
                                                <asp:Label ID="lblbudgetedValueAfter" runat="server" Text='<%#String.Format("{0:#,##0.##}", Container.DataItem("budgetedValueAfter"))%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>

                                </asp:GridView>

                            </ContentTemplate>
                        </asp:UpdatePanel>


                    </asp:Panel>
                </div>
                <table>
                    <tr>
                        <td style="font-weight: bold">
                            <asp:Label ID="lblGrandtotal" runat="server" Text="Total Value" Visible="False"></asp:Label>

                        </td>
                        <td style="font-weight: bold">
                            <asp:Label ID="txtgrandtotal" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="ShowGrandTotal" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                </table>

                <div id="Div5" runat="server">
                    <asp:CollapsiblePanelExtender ID="pnl_ClosureAttachment" runat="server"
                        CollapseControlID="pnlCollapsible_AttachmentClosureHeader"
                        Collapsed="False"
                        CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_AttachmentClosureHeader"
                        ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="ClosureAttachment"
                        TargetControlID="pnlCollapsible_AttachmentClosure">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_AttachmentClosureHeader" runat="server" CssClass="collapsible-header" Visible="false">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="ClosureAttachment" runat="server" ImageAlign="AbsMiddle" />
                            Closure Attachment
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlCollapsible_AttachmentClosure" runat="server" CssClass="tbl-content-cms" Visible="false">

                        <asp:UpdatePanel ID="UpdatePanel42" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvClosureAttachment" runat="server" Width="100%" ShowFooter="True" AllowPaging="false" SkinID="WithOutPaging"
                                    DataKeyNames="AMR_Attachment_Detail_ID" AutoGenerateColumns="False" CssClass="Marginsetting">
                                    <Columns>
                                        <asp:TemplateField>
                                            <FooterTemplate>
                                                <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="gvClosureAttachment"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnAttachmentDel" runat="server" CausesValidation="false" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID">
                                            <ItemTemplate>
                                                <%#Container.DataItem("AMR_Attachment_Detail_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment Type">
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" runat="server" DataValueField="AMR_Attachment_Type_ID"
                                                    DataTextField="AMR_Attachment_Type_Name" DataSource='<%#fillddlAMRAttachmentType()%>' />
                                                <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("AMR_Attachment_Type_Name")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment">
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuClosureAttachmentAdd" runat="server" Width="250px" />
                                                <asp:RequiredFieldValidator ID="rfvClosureAttachmentAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="fuClosureAttachmentAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="hlClosureAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL\AMRAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL\AMRAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Attachment Ref No.">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Container.DataItem("Attachment_Ref_No") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("Attachment_Ref_No")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="gvClosureAttachment" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>

                <div id="Div1" runat="server">
                    <asp:CollapsiblePanelExtender ID="cepAttachmentDetail" runat="server"
                        CollapseControlID="pnlCollapsible_AttachmentDetailsHeader"
                        Collapsed="True"
                        CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                        ExpandControlID="pnlCollapsible_AttachmentDetailsHeader"
                        ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                        ImageControlID="AttachmentImg"
                        TargetControlID="pnlCollapsible_AttachmentDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetailsHeader" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="AttachmentImg" runat="server" ImageAlign="AbsMiddle" />
                            Attachment
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlCollapsible_AttachmentDetails" runat="server" CssClass="tbl-content-cms">
                        <%-- Note: Please exclude special characters from file name.
                        <br />
                        <br />--%>
                        <asp:UpdatePanel ID="asdf" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True" AllowPaging="false" SkinID="WithOutPaging"
                                    DataKeyNames="AMR_Attachment_Detail_ID" AutoGenerateColumns="False" CssClass="Marginsetting">
                                    <Columns>
                                        <asp:TemplateField>
                                            <FooterTemplate>
                                                <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="gvAttachmentDetail"></asp:LinkButton>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnAttachmentDel" runat="server" CausesValidation="false" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="ID">
                                            <ItemTemplate>
                                                <%#Container.DataItem("AMR_Attachment_Detail_ID")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment Type">
                                            <FooterTemplate>
                                                <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" runat="server" DataValueField="AMR_Attachment_Type_ID"
                                                    DataTextField="AMR_Attachment_Type_Name" DataSource='<%#fillddlAMRAttachmentType()%>' />
                                                <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment Type is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("AMR_Attachment_Type_Name")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Attachment">
                                            <FooterTemplate>
                                                <asp:FileUpload ID="fuAttachmentAdd" runat="server" Width="250px" />
                                                <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                    CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                    Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL\AMRAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL\AMRAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>
                                        <asp:TemplateField HeaderText="Attachment Ref No.">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoEdit" runat="server" Text='<%# Container.DataItem("Attachment_Ref_No") %>'></asp:TextBox>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <%#Container.DataItem("Attachment_Ref_No")%>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="gvAttachmentDetail" />
                            </Triggers>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>

                <div id="dvCpeSignatories" runat="server">

                    <asp:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories" Collapsed="False" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_signatories" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgSignatories" TargetControlID="pnlSignatories">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_signatories" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgSignatories" runat="server" ImageAlign="AbsMiddle" />
                            Approval
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlSignatories" runat="server">
                        <table class="tbl-content-cms">
                            <tr>
                                <td class="tdRight" style="width: 240px">Prepared By
                                </td>
                                <td class="tdLeft" style="width: 20px">
                                    <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlPreparedBy" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                                                CssClass="DropDown" Style="width: 200px !important">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" EnableViewState="False"
                                                CssClass="error" Display="Dynamic" ErrorMessage="Prepared By is required!" ControlToValidate="ddlPreparedBy">*</asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtPreparedDate" runat="server"></asp:TextBox>&nbsp;
                                                        <asp:RequiredFieldValidator ID="rfvPreparedDate" runat="server" CssClass="error"
                                                            ErrorMessage="Prepared date is required as dd/mm/yyyy!" Display="Dynamic" ControlToValidate="txtPreparedDate"
                                                            EnableViewState="False">*</asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <div id="dvOtherSignatories" runat="server">
                                <tr style="display: none;">
                                    <td class="tdRight">Modified By
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlModifiedBy" SkinID="WithOutJquery" runat="server" EnableTheming="false"
                                                    CssClass="DropDown" Style="width: 200px !important">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtModifiedDate" runat="server"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td class="tdRight">Status Changed By
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlStatusChangedBy" runat="server" EnableTheming="false" CssClass="DropDown"
                                                    Style="width: 200px !important">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtStatusChangedDate" runat="server"></asp:TextBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApprovedBy1" runat="server" Text="Approval 1 HOD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved1By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved1Date" runat="server" Visible="False"></asp:TextBox>
                                                <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="False"></asp:Label>
                                                <asp:DropDownList ID="ddlIsApproved1" runat="server" onchange="SelectedApprovalSequence('Approval1')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproval2Df" runat="server" Text="Approval 2 DF" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved2By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved2Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval2" runat="server" onchange="SelectedApprovalSequence('Approval2')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproval3GM" runat="server" Text="Approval 3 GM" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved3By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved3Date" runat="server" Visible="False"></asp:TextBox>



                                                <asp:DropDownList ID="ddlIsddlApproval3" runat="server" onchange="SelectedApprovalSequence('Approval3')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproval4DFOPS" runat="server" Text="Approval 4 DF OPS" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved4By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved4Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval4" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval4')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproval5CorpHOD" runat="server" Text="Approval 5 Corp HOD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved5By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved5Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval5" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval5')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproval6VPOPS" runat="server" Text="Approval 6 VP OPS" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved6By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved6Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval6" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval6')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved7CFO" runat="server" Text="Approval 7 CFO " Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved7By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved7Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval7" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval7')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved8CFOHD" runat="server" Text="Approval 8 CFO HD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved8By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved8Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval8" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval8')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved9CFOHD" runat="server" Text="Approval 9 CFO HD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved9By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel38" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved9Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval9" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval9')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                </tr>

                                <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved10FA" runat="server" Text="Approval 9 CFO HD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel39" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved10By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved10Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval10" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval10')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                </tr>

                                 <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved11FA" runat="server" Text="Approval 11 CFO HD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel43" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved11By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel44" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved11Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval11" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval11')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                </tr>

                                 <tr>
                                    <td class="tdRight">
                                        <asp:Label ID="lblApproved12FA" runat="server" Text="Approval 12 CFO HD" Visible="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel45" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlApproved12By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txtApproved12Date" runat="server" Visible="False"></asp:TextBox>

                                                <asp:DropDownList ID="ddlIsddlApproval12" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval12')" Visible="False" SkinID="WithOutJquery">
                                                    <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                                    <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                </tr>
                            </div>

                            <tr>
                                <td class="tdRight">
                                    <asp:Label ID="lblSentBackToInitiator" runat="server" Text="Send Back To Initiator" Visible="false"></asp:Label>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkbx_SentBackToInitiator" OnCheckedChanged="chkbx_SentBackToInitiator_CheckedChanged" AutoPostBack="true" runat="server" Visible="false" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>

                        </table>

                        <table width="100%" class="tbl-content-cms" border="0">

                            <tr>

                                <td class="tdRight">
                                    <asp:Label ID="lblComment" runat="server" Text="Comment / Justification"></asp:Label>
                                    <asp:Label ID="lblCommentValidatorSign" runat="server" CssClass="error"></asp:Label>

                                </td>
                                <td class="tdLeft" colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSendingReason" runat="server" MaxLength="1000" TextMode="MultiLine" Width="600px"
                                                Rows="1"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvSendingReason" runat="server" ControlToValidate="txtSendingReason"
                                                SetFocusOnError="true" ValidationGroup="Save" Enabled="false"> </asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>

                            <tr>
                                <td align="center" colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                        <ContentTemplate>
                                            <div id="Display" runat="server" style="display: inline-block">
                                                <asp:Button ID="btnSubmit" runat="server" CssClass="button" CausesValidation="true" EnableViewState="false" Text="Save" ValidationGroup="Save" OnClientClick="SelectedValuesDisabale()" OnClick="btnSubmit_Click"></asp:Button>
                                                <asp:Button ID="btnSaveasDraft" runat="server" CssClass="button" CausesValidation="true" EnableViewState="false" Text="Save as Draft" ValidationGroup="Save" OnClientClick="SelectedValuesDisabale()" OnClick="btnSaveasDraft_Click"></asp:Button>
                                            </div>
                                            <div id="DisplayApprovalButtons" runat="server" style="display: inline-block">
                                                <asp:Button ID="btnApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Approve" OnClientClick="SelectedApprovalSequence('Approve')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>

                                                <asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Disapprove" OnClientClick="SelectedApprovalSequence('Disapprove')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>
                                                <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Send Back To Initiator" OnClientClick="SelectedApprovalSequence('Send Back To Initiator')" ValidationGroup="Save" OnClick="btnSubmit_Click"></asp:Button>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>

                        </table>
                        <table style="margin: 0px 0px 0px 500px;">
                            <tr>

                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="btnSentBackToIntitaor" runat="server" CssClass="button" Text=" Send Back To Initiator " Visible="false" ValidationGroup="Sent Back"
                                                OnClick="btnSentBackToIntitaor_Click"></asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>



                                <td style="margin-right: 15px;" colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel55" runat="server">
                                        <ContentTemplate>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <asp:Button ID="btnGeneratePO" runat="server" CssClass="button" CausesValidation="false" Visible="false" Text="Generate Purchase Order"
                                                            OnClick="btnGeneratePO_Click"></asp:Button>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>

                            <tr>
                                <td class="tdCenter" colspan="2">
                                    <asp:UpdatePanel ID="UpdatePanel94" runat="server">
                                        <ContentTemplate>
                                            <asp:ValidationSummary ID="vsError" CssClass="error" runat="server" ShowMessageBox="True" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight" style="width: 155px;"></td>
                                <td class="tdLeft">
                                    <asp:UpdatePanel ID="UpdatePanel29" runat="server">
                                        <ContentTemplate>
                                            <asp:TextBox ID="txtSendTo" runat="server" Style="padding: 5px;" AutoPostBack="true" Visible="false"></asp:TextBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>

                    </asp:Panel>
                </div>
                <div id="dvcpeApprovals" runat="server">

                    <asp:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_Approvals" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgApprovals" TargetControlID="pnlApprovals">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgApprovals" runat="server" ImageAlign="AbsMiddle" />
                            Routing
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlApprovals" runat="server">

                        <div class="clear">
                        </div>

                        <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvForwardSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                    AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                                    <Columns>
                                        <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                        <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                        <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="Sent_Date"
                                            HeaderText="Sent Date"></asp:BoundField>
                                        <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                                    </Columns>
                                </asp:GridView>
                                </br>
                                            </br>
                                            </br>
                                            <asp:GridView Caption="PO Detail" ID="gvPODetail" runat="server" AutoGenerateSelectButton="false"
                                                AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                                                <Columns>
                                                    <%--<asp:BoundField DataField="Transaction_ID" HeaderText="PO ID"></asp:BoundField>--%>
                                                    <asp:TemplateField HeaderText="PO ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                        <ItemTemplate>
                                                            <a style="font-size: 11px" href='<%# "../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" + Eval("Transaction_ID")%>'
                                                                onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                                                target="_blank"><%#Eval("Transaction_ID")%>  </a>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="Transaction_Date" DataFormatString="{0:dd/MM/yyyy}" HeaderText="PO Date"></asp:BoundField>
                                                    <asp:BoundField DataField="Status" HeaderText="Status"></asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>
                <br />

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">

    <script type="text/javascript">

        function IAmSelected(source, eventArgs) {
            document.getElementById("hdnItemCode").value = eventArgs.get_value();
            //document.getElementById('ctl00_BodyContentPlaceHolder_gvItemDetail_ctl03_hdnItemCode').value = eventArgs.get_value();
        }

        function SelectedApprovalSequence(selected) {


            $("#<%=txtApprovals.ClientID%>").val(selected);
        }

        function checkDate(sender, args) {

            var CheckInDateCalendarExtender = $find("CheckIndateExtender");
            if (sender._selectedDate < CheckInDateCalendarExtender.get_selectedDate()) {
                alert("You cannot select a Required Date earlier than Date.");
                sender._selectedDate = CheckInDateCalendarExtender.get_selectedDate();
                sender._textbox.set_Value(sender._selectedDate.format(sender._format))
            }
        }

        function OnselectedValueDisplayintextbox(s, e) {

            var GetHideValue = $("#<%=txtItemsID.ClientID%>").val();
            var GetSupplierIDValue = $("#<%=txtSupplierIDs.ClientID%>").val();
            var GetCatalogIDValue = $("#<%=txtCatalogIDs.ClientID%>").val();
            var GetCatalogItemDetailIDValue = $("#<%=txtCatalogItemDetailIDs.ClientID%>").val();

            if (s.checked == true) {
                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;
                var GetSupplierValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                var GetCatalogValue = s.parentNode.parentNode.getElementsByTagName("span")[2].innerHTML;
                var GetCatalogItemDetailValue = s.parentNode.parentNode.getElementsByTagName("span")[3].innerHTML;
                if (GetHideValue != "") {

                    $("#<%=txtItemsID.ClientID%>").val(GetHideValue + "," + GetSelectedValue);
                    $("#<%=txtSupplierIDs.ClientID%>").val(GetSupplierIDValue + "," + GetSupplierValue);
                    $("#<%=txtCatalogIDs.ClientID%>").val(GetCatalogIDValue + "," + GetCatalogValue);
                    $("#<%=txtCatalogItemDetailIDs.ClientID%>").val(GetCatalogItemDetailIDValue + "," + GetCatalogItemDetailValue);
                }
                else {
                    $("#<%=txtItemsID.ClientID%>").val(GetSelectedValue);
                    $("#<%=txtSupplierIDs.ClientID%>").val(GetSupplierValue);
                    $("#<%=txtCatalogIDs.ClientID%>").val(GetCatalogValue);
                    $("#<%=txtCatalogItemDetailIDs.ClientID%>").val(GetCatalogItemDetailValue);

                }
            }
            else if (s.checked == false) {

                var GetSelectedValue = s.parentNode.parentNode.getElementsByTagName("span")[0].innerHTML;
                var GetSupplierValue = s.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
                var GetCatalogValue = s.parentNode.parentNode.getElementsByTagName("span")[2].innerHTML;
                var GetCatalogItemDetailValue = s.parentNode.parentNode.getElementsByTagName("span")[3].innerHTML;

                var RemoveValue = GetHideValue.replace(GetSelectedValue, '');
                $("#<%=txtItemsID.ClientID%>").val(RemoveValue);

                var RemoveSupplierValue = GetSupplierValue.replace(GetSupplierValue, '');
                $("#<%=txtSupplierIDs.ClientID%>").val(RemoveSupplierValue);

                var RemoveCatalogValue = GetCatalogValue.replace(GetCatalogValue, '');
                $("#<%=txtCatalogIDs.ClientID%>").val(RemoveCatalogValue);

                var RemoveCatalogItemDetailValue = GetCatalogItemDetailValue.replace(GetCatalogValue, '');
                $("#<%=txtCatalogItemDetailIDs.ClientID%>").val(RemoveCatalogItemDetailValue);

            }
    }

    function SelectedPRID(AMRID) {
        $("#<%=txthdnPRID.ClientID%>").val(AMRID);
    }

    function OnClick(e) {
        var GetHideValue = $("#<%=ClientTxt.ClientID%>").val();


        var GetSelectedValue = e.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
        $("#<%=ClientTxt.ClientID%>").val(GetSelectedValue);
    }

    function cancelClick() {
        $find('modalbehavior').hide();
        var CapexOpexItems = document.getElementById('<% = isCheckedValueOpexnCapex.ClientID%>');
        CapexOpexItems.value = 0;
    }

    function PRcancelClick() {
        $find('PRCloneBehavior').hide();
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

    function SelectedDeptCode(source, eventArgs) {

        var evalue = eventArgs.get_value();
        var DepCode = document.getElementById('<% = hdnDepartmentCode.ClientID%>');
        DepCode.value = evalue;

        var name = source._element.value.split(' | ');
        $("#hdnDepartmentCode").val(name[0].trim());
        DepCode.value = name[0].trim();
        console.log(DepCode);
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

    function SelectedValuesDisabale() {
        $("#Display").hide();
        //$("#btnSubmit").attr("visibility", "visible");
    }

    </script>
</asp:Content>
