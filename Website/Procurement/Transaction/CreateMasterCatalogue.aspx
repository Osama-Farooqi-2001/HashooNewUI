<%@ Page Title="" Language="C#" EnableViewStateMac="true" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="CreateMasterCatalogue.aspx.cs" Inherits="CreateMasterCatalogue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <asp:UpdatePanel ID="UpdatePanel211" runat="server">
        <ContentTemplate>

            <div class="content-header">
                <p>
                    Create Master Catalogue
                </p>
            </div>

            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>

            <table class="tbl-content">
                <tr>
                    <td colspan="4">

                        <asp:UpdatePanel ID="updpnl_PrintMC" runat="server">
                            <ContentTemplate>
                                <asp:LinkButton ID="lbtnRef" runat="server" Visible="false" OnClick="lbtnRef_Click">Print MC </asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>



                        <asp:UpdatePanel ID="Ajaxpanel1" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblError" runat="server" CssClass="error" Style="color: Red"> </asp:Label>
                                <asp:TextBox ID="txthdnApprovalSequence" runat="server" Style="display: none;"></asp:TextBox>
                                <asp:TextBox ID="txtApprovals" runat="server" Style="display: none;"></asp:TextBox>
                                <asp:TextBox ID="txtPaymentTerm" Visible="false" runat="server"></asp:TextBox>
                                <asp:TextBox ID="Prepare_By_Employee_ID" Visible="false" runat="server"></asp:TextBox>
                                <asp:RadioButton ID="IsthislastApproval" Visible="false" runat="server"></asp:RadioButton>
                                <asp:CheckBox ID="chkbx_Is_LastApproval" Visible="false" runat="server"></asp:CheckBox>
                                <asp:Label ID="lbl_PreparedBy_BranchId" runat="server" Visible="false"></asp:Label>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <asp:HiddenField ID="hdnItemID" runat="server" />
                        <asp:TextBox ID="txthdnMCID" runat="server" Style="display: none;"></asp:TextBox>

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
                            <asp:Button ID="Button1" runat="server" Text="Cancel" />
                        </div>
                        <asp:Button ID="btnMCTemplateClone" runat="server" CssClass="hashoo-btn hashoo-btn-primary hashoo-btn-sm" Text="Clone MC"
                            UseSubmitBehavior="false" CausesValidation="false" OnClick="btnMCTemplateClone_Click" />

                        <div id="CloID" runat="server">

                            <ajaxToolkit:ModalPopupExtender ID="mpClone" runat="server" PopupControlID="PanelMCClone" BehaviorID="MCCloneBehavior"
                                TargetControlID="btnMCTemplateClone" OkControlID="btnMCTemplateClone" BackgroundCssClass="Background_AZ">
                            </ajaxToolkit:ModalPopupExtender>

                            <asp:Panel ID="PanelMCClone" runat="server" CssClass="Popup_PRAZ">

                                <div class="Item-Dailog-content-header">
                                    <div style="width: 200px !important;font-size:12px">
                                        <p>
                                            MC ID 
                                        </p>
                                    </div>
                                    <div style="display: block;">
                                        <div class="AHSearchWrapper" style="margin: -30px -2px -3px 90px; width: 520px">

                                            <asp:TextBox
                                                ID="txtMcItemSearch"
                                                runat="server"
                                                SkinID="ah-textbox-dashboard"
                                                placeholder="Search by Master Catalogue ID"
                                                MaxLength="100"></asp:TextBox>
                                            <asp:AutoCompleteExtender ID="aceSearchByItemonMCClone" runat="server" ServiceMethod="GetItemsByCategoryId"
                                                TargetControlID="txtMcItemSearch" CompletionListElementID="Div4" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="50000" UseContextKey="false" OnClientItemSelected="SelectedItemID">
                                            </asp:AutoCompleteExtender>
                                            <asp:Button
                                                ID="btnMcCloneSearch"
                                                runat="server"
                                                SkinID="ah-btn-dashboard"
                                                Text="Search" OnClick="btnMcCloneSearch_Click" />

                                        </div>
                                        <div id="Div4" style="width: 290px !important;">
                                        </div>
                                    </div>

                                    <span style="font-size: 12px; float: left; margin-top: -66px;">
                                        <asp:Label ID="lblErrorClone" runat="server" CssClass="error"></asp:Label>
                                    </span>

                                    <span id="ahMCClone">
                                        <i class="fa fa-times-circle" style="font-size: 24px; float: right; margin-top: -70px;" onclick="MccancelClick();return false;" aria-hidden="true"></i>
                                    </span>
                                </div>

                                <div style="margin-left: 543px; margin-bottom: 20px;">
                                    <asp:Button ID="btnClone" runat="server" Text="Select" OnClick="btnClone_Click" />
                                </div>

                                <div style="width: 660px; height: 400px; overflow-y: scroll; position: relative; left: -10px; margin-top: 0;">
                                    <asp:GridView ID="gvMCClone" EmptyDataText="No MC is available." DataKeyNames="BPO_ID" AutoGenerateColumns="false" runat="server" SkinID="WithOutPaging">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>

                                                    <asp:RadioButton ID="rbdMCIds" ClientIDMode="Static" GroupName="Fruits" runat="server" Checked='<%# Convert.ToBoolean(Eval("Status_ID")) %>' onchange='<%# "SelectedMCID(" + Eval("BPO_ID").ToString() + ")"%>' AutoPostBack="true" OnCheckedChanged="rbdMCIds_CheckedChanged" />

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="MC ID" DataField="Transaction_ID" />
                                            <asp:BoundField HeaderText="Major Group Category" DataField="SecondLevelCategoryName" />
                                            <asp:BoundField HeaderText="MC Date" DataFormatString="{0:dd/MM/yyyy}" DataField="Created_Date" />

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
                <tr id="RevisionType" runat="server">
                    <td class="tdRight">
                        <asp:Label ID="lblIsDateRevsion" Text="Revision Type" runat="server">   </asp:Label>&nbsp;
                    </td>
                    <td class="tdLeft" style="padding-bottom: 10px;">
                        <asp:RadioButton ID="rdbDateRevision" Text="Date Revision" runat="server" GroupName="A" AutoPostBack="true" OnCheckedChanged="rdbDateRevision_CheckedChanged" />
                        <asp:RadioButton ID="rdbFullRevision" Text="Full Revision" runat="server" GroupName="A" AutoPostBack="true" OnCheckedChanged="rdbFullRevision_CheckedChanged" />
                    </td>
                </tr>


                <tr>
                    <td class="tdRight" style="width: 165px;">
                        <asp:Label ID="lblBPOID" Visible="false" runat="server">ID </asp:Label><span id="spanBPOID" runat="server" visible="false" class="error"> *</span>
                    </td>
                    <td class="tdLeft" style="width: 301px">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtBPOID" runat="server" Visible="false" ReadOnly="True"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Effective Date<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                            <ContentTemplate>

                                <asp:TextBox ID="EffectiveDate" Enabled="false" runat="server" MaxLength="10" SkinID="small-textbox"
                                    ReadOnly="false"></asp:TextBox>
                                <asp:Image ID="imgEffectiveDate" runat="server" CommandArgument='<%# (UserProfileInfo.GetProfile.CompanyID.ToString() == "1" ?  Visible=false :  Visible=true)%>' ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" CssClass="MyCalendar" runat="server"
                                    TargetControlID="EffectiveDate" Format="dd/MM/yyyy" PopupButtonID="imgEffectiveDate">
                                </ajaxToolkit:CalendarExtender>

                                <asp:RequiredFieldValidator ID="rfvEffectiveDate" runat="server" ControlToValidate="EffectiveDate"
                                    ErrorMessage="Effective Date is required." CssClass="error" ValidationGroup="AddItems" Display="Dynamic"></asp:RequiredFieldValidator>

                                </td>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <td style="padding-left: 85px; width: 190px;">Expiry Date<span class="error"> *</span>
                        </td>
                    <td style="width: 385px;">
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="ValidityTextBox" Enabled="false" runat="server" MaxLength="10" OnTextChanged="ValidityTextBox_TextChanged" AutoPostBack="true" SkinID="small-textbox"
                                    ReadOnly="false"></asp:TextBox>
                                <asp:Image ID="imgValidityDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="ValidityCalender" CssClass="MyCalendar" runat="server"
                                    TargetControlID="ValidityTextBox" Format="dd/MM/yyyy" PopupButtonID="imgValidityDate">
                                </ajaxToolkit:CalendarExtender>

                                <asp:RequiredFieldValidator ID="rfvValidityDate" runat="server" ControlToValidate="ValidityTextBox"
                                    ErrorMessage="Expiry Date is required." CssClass="error" ValidationGroup="AddItems" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td style="padding-left: 25px;">RFQ/Quotation Date<span class="error"> *</span>
                    </td>
                    <td style="width: 385px;">
                        <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtRfqDate" Enabled="false" runat="server" MaxLength="10" SkinID="small-textbox"
                                    ReadOnly="false"></asp:TextBox>
                                <asp:Image ID="imgRfqDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" CssClass="MyCalendar" runat="server"
                                    TargetControlID="txtRfqDate" Format="dd/MM/yyyy" PopupButtonID="imgRfqDate">
                                </ajaxToolkit:CalendarExtender>

                                <asp:RequiredFieldValidator ID="rfvQuotationDate" runat="server" ControlToValidate="txtRfqDate"
                                    ErrorMessage="RFQ/Quotation Date is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>

                    <td class="tdRight">Supplier <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel4" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlSupplier" OnSelectedIndexChanged="ddlSupplier_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvSupplier" ControlToValidate="ddlSupplier"
                                    ErrorMessage="Supplier is required." Display="Dynamic" ValidationGroup="AddItems" runat="server"></asp:RequiredFieldValidator>

                                <asp:CheckBox ID="chkbx_Distributor" runat="server" Visible="false" Text="Allow Distributors" AutoPostBack="true" OnCheckedChanged="chkbx_Distributor_CheckedChanged" />

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Property<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <div>
                            <asp:HiddenField ID="hdnAMRAttachment" runat="server"></asp:HiddenField>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtBranch" runat="server" CssClass="txtbox"
                                        Height="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvProperty" runat="server" ControlToValidate="txtBranch"
                                        ErrorMessage="Property is required." CssClass="error" Display="Dynamic" ValidationGroup="AddItems"></asp:RequiredFieldValidator>
                                    <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                        &nbsp;<asp:CheckBox ID="chkAll" Visible="false" Text="Select All" OnCheckedChanged="chkAll_CheckedChanged" runat="server" AutoPostBack="true" />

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

                    <td style="width: 175px; padding-left: 6px;">RFQ/Quotation Ref. No. <span class="error">*</span>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="Ajaxpanel3" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtQuotationID" placeholder="RFQ/Quotation Ref. No." runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvQuotationID" ControlToValidate="txtQuotationID"
                                    ErrorMessage="RFQ/Quotation Ref. No. is required." runat="server" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">Supplier Details &nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:Label ID="lblSupplierDetails" runat="server"></asp:Label>
                    </td>

                    <td class="tdRight">Expiry Alert <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtExpiryAlert" placeholder="Expiry Alert" SkinID="small-textbox" runat="server"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvExpiryAlert" ControlToValidate="txtExpiryAlert"
                                    ErrorMessage="Expiry Alert is required." runat="server" Display="Dynamic" ValidationGroup="FinalSave"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fteExpiryAlert" runat="server" TargetControlID="txtExpiryAlert"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td style="padding-left: 19px;">Over Group Category <span class="error">*</span>
                    </td>

                    <td>
                        <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlOverGroupCategory" OnSelectedIndexChanged="ddlOverGroupCategory_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvOverGroupID" runat="server" ControlToValidate="ddlOverGroupCategory"
                                    ErrorMessage="Over Group Category is required." CssClass="error" ValidationGroup="AddItems" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>
                    <td colspan="4"></td>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblCReduction" Text="Cost Reduction" runat="server"></asp:Label>
                                &nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCReduction" runat="server" placeholder="Cost Reduction"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                </tr>
                <tr>

                    <td colspan="4"></td>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblCAvoidance" Text="Cost Avoidance" runat="server" Visible="true"></asp:Label>
                                &nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCAvoidance" runat="server" placeholder="Cost Avoidance" Visible="true"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>


                </tr>





                <tr>

                    <td class="tdRight">Payment Terms <span class="error">*</span>
                    </td>
                    <td class="tdLeft" style="width: 625px;">
                        <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlPaymentTerms" runat="server">
                                </asp:DropDownList>

                                <asp:TextBox ID="txtPaymentTerms" MaxLength="500" placeholder="Payment Terms" runat="server"></asp:TextBox>

                                <asp:RequiredFieldValidator ID="rfvPaymentTerms" runat="server" ControlToValidate="ddlPaymentTerms"
                                    ErrorMessage="Payment Terms is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">One Time &nbsp;
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel15" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkbx_OneTime" CssClass="CheckBoxChecked" runat="server" OnCheckedChanged="chkbx_OneTime_CheckedChanged" Checked="false" AutoPostBack="true" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td style="padding-left: 100px;">
                        <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblVersion" Text="Version" runat="server" Visible="false"></asp:Label>
                                &nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        <asp:Label ID="txtVersion" runat="server" Visible="false"></asp:Label>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">Delivery Terms <span class="error">*</span>
                    </td>
                    <td class="tdLeft" style="width: 411px;">
                        <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlDeliveryTerms" runat="server">
                                </asp:DropDownList>

                                <asp:TextBox ID="txtDeliveryTerms" MaxLength="500" placeholder="Delivery Terms" runat="server"></asp:TextBox>

                                <asp:RequiredFieldValidator ID="rfvDeliveryTerms" runat="server" ControlToValidate="ddlDeliveryTerms"
                                    ErrorMessage="Delivery Terms is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel16" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblParentBPO" Visible="false" runat="server" Text="Parent Ref No."></asp:Label><span id="spnParentBPO" runat="server" visible="false" class="error"> *</span>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel17" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtParentBPORef" runat="server" placeholder="Parent Ref No." Visible="false" AutoPostBack="true" OnTextChanged="txtParentBPORef_TextChanged"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="acetxtParentBPORef" TargetControlID="txtParentBPORef" ServiceMethod="GetParentBPOWebMethodList"
                                    CompletionListElementID="DivParentBPO" CompletionInterval="0" EnableCaching="True"
                                    MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                    CompletionSetCount="30" OnClientItemSelected="SelectedBPOID" runat="server"
                                    UseContextKey="True" />
                                <asp:RequiredFieldValidator ID="rfvParentBPO" runat="server" Visible="false" ControlToValidate="txtParentBPORef"
                                    ErrorMessage="Parent Ref. No. is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic" Enabled="false"></asp:RequiredFieldValidator>
                                <asp:HiddenField ID="hdnParentBPORef" runat="server" />
                                <div id="DivParentBPO">
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblAddMorePropety" runat="server" Text="Property" Visible="false"></asp:Label>
                        &nbsp;
                    </td>

                    <td class="tdLeft">
                        <div>
                            <asp:UpdatePanel ID="UpdatePanel24" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtAddMoreBranches" Visible="false" runat="server" CssClass="txtbox"
                                        Height="100px"></asp:TextBox>

                                    <asp:Panel ID="pnlAddMoreBranches" runat="server" Visible="false" CssClass="PnlDesignBranches">

                                        <asp:CheckBoxList ID="cbl_AddMoreBranches" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" AutoPostBack="true" OnTextChanged="cblAddMoreBranch_TextChanged">
                                        </asp:CheckBoxList>

                                    </asp:Panel>

                                    <br />

                                    <asp:PopupControlExtender ID="pceAddMoreBranches" runat="server" TargetControlID="txtAddMoreBranches"
                                        PopupControlID="pnlAddMoreBranches" Position="Bottom">
                                    </asp:PopupControlExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </td>

                </tr>

                <tr>

                    <td class="tdRight">
                        <asp:Label ID="lblCompetitiveBidding" runat="server" Visible="true">Bidding Type <span class="error">*</span></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlCompetitiveBidding" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCompetitiveBidding" runat="server" ControlToValidate="ddlCompetitiveBidding"
                                    ErrorMessage="Bidding Type is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkIsActive" Enabled="false" runat="server" Checked="true" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>

                    <td class="tdRight">
                        <asp:Label ID="lblRFQType" runat="server" Visible="true"> RFQ Type <span class="error">*</span></asp:Label>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                            <ContentTemplate>
                                <asp:DropDownList ID="ddlRFQType" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvRFQType" runat="server" ControlToValidate="ddlRFQType"
                                    ErrorMessage="RFQ Type is required." CssClass="error" ValidationGroup="FinalSave" Display="Dynamic"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>



                <tr>

                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel14" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblReasonBPO" Text="Reason" runat="server" Visible="false"></asp:Label>
                                <span id="spanReasonBPO" runat="server" class="error" visible="false">*</span>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel18" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtReasonBPO" runat="server" placeholder="Reason" Width="285%" MaxLength="250" Visible="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvtxtReasonPO" runat="server" ControlToValidate="txtReasonBPO" CssClass="error" Display="Dynamic" Enabled="false" ErrorMessage="Reason is required." ValidationGroup="FinalSave" Visible="false"></asp:RequiredFieldValidator>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </td>
                </tr>

                <tr>
                    <td class="tdRight">
                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lblSubject" runat="server" Text="Subject" Visible="true"></asp:Label>
                                &nbsp;
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td class="tdLeft">
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtSubject" runat="server" MaxLength="500" placeholder="Subject" Visible="true" Width="289%"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>





            </table>

            <table class="tbl-content">
                <tr>

                    <td></td>
                    <td style="width: 115px;"></td>

                    <td style="margin-top: 1px;">
                        <asp:Button ID="btnAddItemArticle" runat="server" UseSubmitBehavior="false" CausesValidation="true" Text="Add Multiple Item/Article" ValidationGroup="AddItems" OnClick="btnAddItemArticle_Click1" />
                    </td>

                    <td>
                        <asp:Button ID="btnTemplateDownload" runat="server" Text="Download Item/Article Template" OnClick="btnTemplateDownload_Click" />
                    </td>

                    <td style="margin-bottom: -1px; margin-left: -43px;">
                        <asp:Button ID="btnBulkUploadItems" runat="server" ValidationGroup="BulkAttachment" Text="Upload Item/Article Template" OnClick="btnBulkUploadItems_Click" />
                    </td>
                    <td>

                        <asp:UpdatePanel ID="upd122" runat="server" style="margin-top: 20px;">
                            <ContentTemplate>
                                <asp:FileUpload ID="fupBulkUpload" runat="server" ValidationGroup="BulkAttachment" Width="175px" />
                                <asp:RequiredFieldValidator ID="rfvAttachment" runat="server" EnableViewState="False"
                                    CssClass="error" EnableClientScript="False" ControlToValidate="fupBulkUpload"
                                    Display="Dynamic" ValidationGroup="BulkAttachment" ErrorMessage="Attachment is required.">*</asp:RequiredFieldValidator>
                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnBulkUploadItems" />
                            </Triggers>
                        </asp:UpdatePanel>

                    </td>

                </tr>
            </table>

            <%--Popup Work Start--%>

            <table cellpadding="0" cellspacing="0" width="100%" border="0">
                <tr>
                    <td style="width: 545px;"></td>
                    <td>
                        <div style="display: none">
                            <asp:Button ID="Cancel" runat="server" Text="Cancel" />
                        </div>

                        <div style="height: 10px;">

                            <ajaxToolkit:ModalPopupExtender ID="bpopopup" runat="server" PopupControlID="Panl1" BehaviorID="modalbehavior" TargetControlID="btnAddItemArticle"
                                CancelControlID="Cancel" BackgroundCssClass="Background_AZ" OkControlID="btnAddItemArticle" OnCancelScript="cancelClick();">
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
                                                    <asp:LinkButton ID="Category_btn" Text='<%#Eval("Category_Name")%>' runat="server" OnClientClick="OnClick(this)" OnClick="Category_btn_Click1" CssClass="RemoveBoldSpecificfont" />
                                                    <div style="display: none">
                                                        <asp:Label ID="ID_Category" runat="server" Text='<%#Eval("Category_ID")%>'></asp:Label>
                                                    </div>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </div>

                                <div style="width: 633px; position: relative; left: 259px; margin-top: -515px">
                                    <asp:GridView ID="gv_BPO_Popup" AllowPaging="False" EmptyDataText="No item is available." DataKeyNames="Item_ID" AutoGenerateColumns="false" SkinID="WithOutPaging" runat="server">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkItemID" Checked='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "StatusID")) %>' runat="server" onclick="OnselectedValueDisplayintextbox(this)" />
                                                    <div style="display: none">
                                                        <table>
                                                            <asp:Label ID="ItemID" Text='<%#Eval("Item_ID")%>' runat="server"></asp:Label>
                                                        </table>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField HeaderText="Article ID" DataField="Item_ID" />
                                            <asp:BoundField HeaderText="Item / Article Name" DataField="Item_Name" />
                                            <asp:BoundField HeaderText="Description" DataField="Description" />
                                            <asp:BoundField HeaderText="UoM" DataField="Measurement_Type" />
                                            <asp:BoundField HeaderText="Expenditure Type" DataField="ExpenseType" />
                                            <asp:BoundField HeaderText="Stock/Direct" DataField="Stock_Item" />
                                            <asp:BoundField HeaderText="Serialized" DataField="Serialized" />
                                            <asp:BoundField HeaderText="Perishable" DataField="Perishable" />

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

            <%--Popup Work End--%>

            <div class="clear">
            </div>
            <br />
            <asp:UpdatePanel ID="UpdatePanel3" runat="server" style="overflow-x: scroll; overflow-y: scroll; height: 620px;">
                <ContentTemplate>
                    <asp:GridView
                        ID="gvBPOItemDetail"
                        runat="server"
                        Width="115%"
                        AutoGenerateSelectButton="false"
                        AutoGenerateColumns="false"
                        DataKeyNames="BPO_Detail_ID"
                        ShowFooter="False"
                        SkinID="WithOutPaging"
                        AllowPaging="false"
                        OnRowCommand="gvBPOItemDetail_RowCommand"
                        OnRowDeleting="gvBPOItemDetail_RowDeleting"
                        OnRowCancelingEdit="gvBPOItemDetail_RowCancelingEdit"
                        OnRowEditing="gvBPOItemDetail_RowEditing"
                        OnRowUpdating="gvBPOItemDetail_RowUpdating">
                        <Columns>
                            <asp:CommandField ShowEditButton="True" CausesValidation="false"></asp:CommandField>

                            <asp:TemplateField>
                                <FooterTemplate>
                                    <asp:LinkButton ID="btnAdd" Text="Add" runat="server" ValidationGroup="AddItems" CommandName="Add"></asp:LinkButton>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDel" runat="server" Text="Delete" CommandName="Delete"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Article ID">
                                <FooterTemplate>
                                    <asp:Label ID="lblitemID" runat="server" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblitemID" runat="server" ClientIDMode="Static" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item / Article Name">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtitem" runat="server" AutoPostBack="true" placeholder="Item / Article Name" OnTextChanged="txtitem_TextChanged"></asp:TextBox>
                                    <asp:AutoCompleteExtender ID="acetxtitem" TargetControlID="txtitem" ServiceMethod="GetItemList"
                                        CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListCssClass="CompletionListCssClass" CompletionListItemCssClass="CompletionListItemCssClass"
                                        CompletionSetCount="30" OnClientItemSelected="IAmSelectedItemDetail" runat="server"
                                        UseContextKey="True" />
                                    <asp:RequiredFieldValidator ID="rfvItemAdd" runat="server" CssClass="error" EnableClientScript="True"
                                        ControlToValidate="txtitem" Display="Dynamic" ErrorMessage="Item/Article Name is required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                    <asp:HiddenField ID="hdnitemCode" ClientIDMode="Static" runat="server" />
                                    <div id="AutoCompleteMyElement">
                                    </div>

                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Item_Name")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="UoM">
                                <FooterTemplate>
                                    <asp:Label ID="lblUoM" ClientIDMode="Static" runat="server"></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Measurement_Type")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Description">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtDescription" ClientIDMode="Static" placeholder="Description" Text='<%#Eval("Description")%>' MaxLength="2000" TextMode="MultiLine"
                                        Rows="1" runat="server"></asp:TextBox>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Description" runat="server" Width="200px" placeholder="Description" Style="word-wrap: normal; word-break: break-all;" Text='<%#Eval("Description")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtDescription" ClientIDMode="Static" placeholder="Description" MaxLength="2000" Text='<%#Eval("Description")%>' TextMode="MultiLine" Rows="1" runat="server"></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Expenditure Type">
                                <FooterTemplate>
                                    <asp:Label ID="lblExpenseType" ClientIDMode="Static" runat="server"></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Expenditure_Type")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Stock Article" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                <FooterTemplate>
                                    <asp:Label ID="lblStockItem" CssClass="hiddencol" ClientIDMode="Static" runat="server"></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Stock_Item")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Perishable" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                <FooterTemplate>
                                    <asp:Label ID="lblIsPerishable" CssClass="hiddencol" ClientIDMode="Static" runat="server"></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Is_Perishable")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Serialized" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                <FooterTemplate>
                                    <asp:Label ID="lblIsSerialized" CssClass="hiddencol" ClientIDMode="Static" runat="server"></asp:Label>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <%#Eval("Is_Serialized")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Quantity">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtQty" SkinID="small-textbox" onchange="add(this)" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbQty" runat="server" ValidChars="0123456789."
                                        FilterMode="ValidChars" TargetControlID="txtQty" />
                                    <asp:RequiredFieldValidator ID="rfvQty" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtQty" Display="Dynamic" ErrorMessage="Quantity is required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtQty" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Quantity"))%>' onchange="add(this)" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbQty" runat="server" ValidChars="0123456789."
                                        FilterMode="ValidChars" TargetControlID="txtQty" />
                                    <asp:RequiredFieldValidator ID="rfvQty" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtQty" Display="Dynamic" ErrorMessage="Quantity is required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtQty" Enabled="false" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Quantity"))%>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Unit Price">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtUnitPrice" SkinID="small-textbox" onchange="add(this)" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" ValidChars="0123456789."
                                        FilterMode="ValidChars" TargetControlID="txtUnitPrice" />
                                    <asp:RequiredFieldValidator ID="rfvUnitAdd" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtUnitPrice" Display="Dynamic" ErrorMessage="Unit Price is required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtUnitPrice" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Unit_Price"))%>' onchange="add(this)" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbUnitPrice" runat="server" ValidChars="0123456789."
                                        FilterMode="ValidChars" TargetControlID="txtUnitPrice" />
                                    <asp:RequiredFieldValidator ID="rfvUnitAdd" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtUnitPrice" Display="Dynamic" ErrorMessage="Unit Price is required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtUnitPrice" Enabled="false" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Unit_Price"))%>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Price">
                                <FooterTemplate>
                                    <asp:TextBox ID="lblTotalPrice" SkinID="small-textbox" Enabled="false" runat="server"></asp:TextBox>
                                </FooterTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="lblTotalPrice" SkinID="small-textbox" Enabled="false" Text='<%#String.Format("{0:N}", Eval("Total_Price"))%>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delivery Lead Time (Days)">
                                <FooterTemplate>
                                    <asp:TextBox ID="txtDays" SkinID="small-textbox" MaxLength="3" runat="server"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                        FilterMode="ValidChars" TargetControlID="txtDays" />
                                    <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="txtDays" Display="Dynamic" ErrorMessage="Delivery Lead Time (Days) are required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </FooterTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="edittxtDays" SkinID="small-textbox" MaxLength="3" runat="server" Text='<%#String.Format("{0:###}", Eval("TAT_Days"))%>'></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftbDays" runat="server" ValidChars="0123456789"
                                        FilterMode="ValidChars" TargetControlID="edittxtDays" />
                                    <asp:RequiredFieldValidator ID="rfvDaysAdd" runat="server" CssClass="error" EnableClientScript="False"
                                        ControlToValidate="edittxtDays" Display="Dynamic" ErrorMessage="Delivery Lead Time (Days) are required."
                                        EnableViewState="True" Enabled="False">*</asp:RequiredFieldValidator>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtDays" Enabled="false" SkinID="small-textbox" MaxLength="3" Text='<%#String.Format("{0:###}", Eval("TAT_Days"))%>' runat="server"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Active">
                                <FooterTemplate>
                                    <asp:CheckBox ID="ItemIsActive" Checked="true" SkinID="small-textboxNumeric" MaxLength="3" runat="server" OnCheckedChanged="ItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                </FooterTemplate>

                                <EditItemTemplate>
                                    <asp:CheckBox ID="chkItemIsActive" CommandName="Edit" Checked="true" MaxLength="3" runat="server" OnCheckedChanged="chkItemIsActive_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                                </EditItemTemplate>

                                <ItemTemplate>
                                    <%#Eval("Is_Active")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Flag" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                <FooterTemplate>
                                    <asp:HiddenField ID="hdnFlag" runat="server" Value='<%#Eval("Flag")%>'></asp:HiddenField>
                                </FooterTemplate>

                                <ItemTemplate>
                                    <%#Eval("Flag")%>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblNoofItems" runat="server" Text="Total No. of Items: "></asp:Label>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lbtCountofItems" Text="0" runat="server"></asp:Label>
                                </strong>
                            </td>
                            <td>
                                <asp:Label ID="lblCalculate" runat="server" Visible="false"></asp:Label>
                                <asp:HiddenField ID="hdnPreviousTotalVal" runat="server" />
                            </td>
                            <td style="margin-left: 1100px; width: 64px; float: left;">
                                <asp:Label ID="lblGrandTotal" runat="server" Visible="true" Text="Grand Total"></asp:Label>
                            </td>
                            <td style="margin-right: -80px; float: right;">
                                <strong>
                                    <asp:Label ID="bltotalprice" runat="server" Visible="true"></asp:Label></strong>
                            </td>
                        </tr>
                    </table>

                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="clear">
            </div>
            <br />
            <div id="DivHistory">

                <asp:CollapsiblePanelExtender ID="cpeHistory" runat="server"
                    CollapseControlID="pnlCollapsible_History"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                    ExpandControlID="pnlCollapsible_History"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                    ImageControlID="imgHistory"
                    Collapsed="true"
                    TargetControlID="pnlHistoryItems">
                </asp:CollapsiblePanelExtender>

                <asp:Panel ID="pnlCollapsible_History" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="imgHistory" runat="server" ImageAlign="AbsMiddle" />
                        Item / Article Revision
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>

                <asp:Panel ID="pnlHistoryItems" runat="server" CssClass="tbl-content-cms">
                    <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gv_History" runat="server" Width="100%" ShowFooter="False" SkinID="WithOutPaging" AllowPaging="false" AutoGenerateColumns="False"
                                DataKeyNames="BPO_Detail_ID">
                                <Columns>

                                    <asp:TemplateField HeaderText="Article ID">
                                        <FooterTemplate>
                                            <asp:Label ID="lblitemID" runat="server" ClientIDMode="Static" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblitemID" runat="server" ClientIDMode="Static" Text='<%#Eval("Item_ID")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Version">
                                        <ItemTemplate>
                                            <%#Eval("Version")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Item / Article Name">
                                        <ItemTemplate>
                                            <%#Eval("Item_Name")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="UoM">
                                        <ItemTemplate>
                                            <%#Eval("Measurement_Type")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Description">
                                        <ItemTemplate>
                                            <asp:Label ID="Description" runat="server" Width="200px" placeholder="Description" Style="word-wrap: normal; word-break: break-all;" Text='<%#Eval("Description")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Expenditure Type">
                                        <ItemTemplate>
                                            <%#Eval("Expenditure_Type")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Stock Article" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                        <ItemTemplate>
                                            <%#Eval("Stock_Item")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Perishable" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                        <ItemTemplate>
                                            <%#Eval("Is_Perishable")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Serialized" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol">
                                        <ItemTemplate>
                                            <%#Eval("Is_Serialized")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Quantity">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtQty" Enabled="false" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Quantity"))%>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Unit Price">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtUnitPrice" Enabled="false" SkinID="small-textbox" Text='<%#String.Format("{0:N}", Eval("Unit_Price"))%>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Total Price">
                                        <ItemTemplate>
                                            <asp:TextBox ID="lblTotalPrice" SkinID="small-textbox" Enabled="false" Text='<%#String.Format("{0:N}", Eval("Total_Price"))%>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Delivery Lead Time (Days)">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDays" Enabled="false" SkinID="small-textbox" MaxLength="3" Text='<%#String.Format("{0:###}", Eval("TAT_Days"))%>' runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </asp:Panel>

            </div>

            <div class="clear">
            </div>
            <br />
            <div id="Div1">

                <asp:CollapsiblePanelExtender ID="cepAttachmentDetail" runat="server"
                    CollapseControlID="pnlCollapsible_AttachmentDetailsHeader"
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
            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlCollapsible_AttachmentDetails" runat="server" CssClass="tbl-content-cms">
                    <asp:UpdatePanel ID="AttachmentMasterCatalogue" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="False" SkinID="WithOutPaging" AllowPaging="false" AutoGenerateColumns="False"
                                DataKeyNames="BPO_Attachment_ID" OnRowDeleting="gvAttachmentDetail_OnRowDeleting" OnRowCommand="gvAttachmentDetail_RowCommand">
                                <Columns>

                                    <asp:TemplateField>
                                        <FooterTemplate>
                                            <asp:LinkButton ID="btnAttachmentAdd" Text="Add" runat="server" CommandName="Add" ValidationGroup="Attachment"></asp:LinkButton>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnAttachmentDel" CausesValidation="false" Text="Delete" runat="server" CommandName="Delete"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="ID">
                                        <ItemTemplate>
                                            <%#Eval("BPO_Attachment_ID")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Attachment Type">
                                        <FooterTemplate>
                                            <asp:DropDownList ID="ddlAMRAttachmentTypeAdd" SkinID="WithOutJquery" ValidationGroup="Attachment" DataValueField="BPO_Attachment_Type_ID"
                                                DataTextField="BPO_Attachment_Type_Name" DataSource='<%#fillddlAMRAttachmentType()%>' runat="server" />
                                            <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                                CssClass="error" EnableClientScript="False" ControlToValidate="ddlAMRAttachmentTypeAdd"
                                                Display="Dynamic" ErrorMessage="Attachment Type is required." Enabled="False">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <%# Eval("BPO_Attachment_Type_Name") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Attachment">
                                        <FooterTemplate>
                                            <asp:FileUpload ID="fuAttachmentAdd" runat="server" ValidationGroup="Attachment" Width="250px" />
                                            <asp:RequiredFieldValidator ID="rfvAttachmentAdd" runat="server" EnableViewState="False"
                                                CssClass="error" EnableClientScript="False" ControlToValidate="fuAttachmentAdd"
                                                Display="Dynamic" ErrorMessage="Attachment is required!" Enabled="False">*</asp:RequiredFieldValidator>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# (UserProfileInfo.GetProfile.CompanyID.ToString() == "1" ? System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"].ToString() + "PSL/BPOAttachment/" + DataBinder.Eval(Container.DataItem, "Attachment").ToString() : System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"].ToString() + "HHL/BPOAttachment/" + DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Attachment" HeaderText="File"></asp:BoundField>

                                    <asp:TemplateField HeaderText="Description">
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtAttachmentRefNoEdit" ValidationGroup="Attachment" placeholder="Attachment Description" runat="server" Text='<%# Eval("Attachment_Ref_No") %>'></asp:TextBox>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtAttachmentRefNoAdd" runat="server" placeholder="Attachment Description" ValidationGroup="Attachment"></asp:TextBox>
                                        </FooterTemplate>
                                        <ItemTemplate>
                                            <%#Eval("Attachment_Ref_No")%>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Visible To Supplier">
                                        <ItemTemplate>
                                            <asp:Label ID="txtSupplier_Show" runat="server" UseContextKey="True" Text='<%# Eval("Is_Supplier_Visible")%>'></asp:Label>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:CheckBox ID="txtSupplier_Show" runat="server"></asp:CheckBox>
                                        </FooterTemplate>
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

            <ajaxToolkit:CollapsiblePanelExtender ID="PaymentDetail" runat="server" CollapseControlID="pnlCollapsible_PayDetail"
                ExpandControlID="pnlCollapsible_PayDetail" TargetControlID="pnlPayDetail"
                ImageControlID="imgPayDetail" Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>

            <asp:Panel ID="pnlCollapsible_PayDetail" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgPayDetail" runat="server" ImageAlign="AbsMiddle" />
                    Special Terms & Conditions <span class="error">*</span>
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlPayDetail" runat="server">

                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvSpecialTerms" ShowFooter="true" runat="server" OnRowCommand="gvSpecialTerms_RowCommand" AutoGenerateColumns="false"
                            AutoGenerateSelectButton="false" Width="100%" DataKeyNames="BPO_Special_Terms_Detail_ID"
                            SkinID="WithOutPaging">
                            <Columns>

                                <asp:TemplateField HeaderText="ID">
                                    <ItemTemplate>
                                        <%#Eval("BPO_Special_Terms_Detail_ID")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkPaymentDetail" CssClass="hiddencol" runat="server" Enabled="false" UseContextKey="True" Checked='<%# Convert.ToBoolean(DataBinder.Eval(Container.DataItem, "Checked")) %>' AutoPostBack="true" OnCheckedChanged="chkPaymentDetail_CheckedChanged" />
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:LinkButton ID="btnPaymentDetailAdd" runat="server" CommandName="Add" CommandArgument="<%# Container.DataItemIndex%>" Text="Add"></asp:LinkButton>
                                    </FooterTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Special Terms & Conditions" ItemStyle-Width="2000px">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPayment_Term" Width="1230px" placeholder="Special Terms & Conditions" Height="150px" TextMode="MultiLine" MaxLength="4000" runat="server" Enabled="true" UseContextKey="True" Text='<%# Eval("Special_Payment_Terms")%>'></asp:TextBox>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtPayment_Term" Width="1230px" placeholder="Special Terms & Conditions" Height="150px" TextMode="MultiLine" MaxLength="4000" runat="server"></asp:TextBox>
                                    </FooterTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>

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
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlSignatories" runat="server">
                <table class="tbl-content-cms">
                    <tr>
                        <td class="tdRight" style="width: 250px">Prepared By
                        </td>
                        <td style="width: 100px">

                            <asp:DropDownList ID="ddlPreparedBy" runat="server" Enabled="false" SkinID="WithOutJquery" EnableTheming="false"
                                CssClass="DropDown" Style="width: 200px !important">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvPreparedBy" runat="server" CssClass="error" ErrorMessage="Prepared By is required."
                                ControlToValidate="ddlPreparedBy" EnableClientScript="False">*</asp:RequiredFieldValidator>
                        </td>

                        <td class="tdLeft">
                            <asp:TextBox ID="txtPreparedDate" runat="server" Enabled="false" MaxLength="10"></asp:TextBox>
                        </td>
                    </tr>
                    <div id="dvApprovals" runat="server">
                        <tr>

                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblApprovedBy1" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td>

                                <asp:DropDownList ID="ddlCheckedBy" Visible="false" Enabled="false" runat="server" SkinID="WithOutJquery" EnableTheming="false"
                                    CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>

                            </td>

                            <td>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtCheckedDate" runat="server" Enabled="false" Visible="false"></asp:TextBox>
                                        <asp:Label ID="ApprovalSequence_1" Text="1" runat="server" Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlIsApproved1" runat="server" onchange="SelectedApprovalSequence('Approval1')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                            <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <%--                            <td>
                                <asp:TextBox ID="txtCheckedDate" runat="server" Visible="false" MaxLength="10" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="lblStatusApproved1" runat="server"></asp:Label>
                            &nbsp;--%>

                        <tr>

                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblApprovedBy2" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td>

                                <asp:DropDownList ID="ddlApprovedBy" runat="server" Visible="false" Enabled="false" SkinID="WithOutJquery" EnableTheming="false"
                                    CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>

                            </td>

                            <td>
                                <asp:UpdatePanel ID="UpdatePanel21" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtApprovedDate" runat="server" Enabled="false" Visible="False"></asp:TextBox>

                                        <asp:DropDownList ID="ddlIsddlApproval" runat="server" onchange="SelectedApprovalSequence('Approval2')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                            <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>

                            <%--                            <td>
                                <asp:TextBox ID="txtApprovedDate" runat="server" MaxLength="10" Visible="false" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="lblStatusApproved2" runat="server"></asp:Label>
                                &nbsp;
                            </td>--%>
                        </tr>
                        <tr>
                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblApprovedBy3" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlApprovedBy3" runat="server" Visible="false" SkinID="WithOutJquery" Enabled="false" EnableTheming="false" CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>
                            </td>

                            <td>
                                <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtApprovedDate3" runat="server" Enabled="false" Visible="False"></asp:TextBox>

                                        <asp:DropDownList ID="ddlIsddlApproval3" runat="server" onchange="SelectedApprovalSequence('Approval3')" AutoPostBack="false" Visible="False" SkinID="WithOutJquery">
                                            <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <%--                            <td>
                                <asp:TextBox ID="txtApprovedDate3" runat="server" MaxLength="10" Visible="false" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="lblStatusApproved3" runat="server"></asp:Label>
                                &nbsp;                         
                            </td>--%>
                        </tr>

                        <tr>
                            <td class="tdRight" style="width: 250px">
                                <asp:Label ID="lblApprovedBy4" runat="server" Visible="False"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlApprovedBy4" runat="server" Visible="false" SkinID="WithOutJquery" Enabled="false" EnableTheming="false" CssClass="DropDown" Style="width: 200px !important">
                                </asp:DropDownList>
                            </td>

                            <td>
                                <asp:UpdatePanel ID="UpdatePanel25" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtApproved4Date" runat="server" Enabled="false" Visible="False"></asp:TextBox>

                                        <asp:DropDownList ID="ddlIsddlApproval4" runat="server" AutoPostBack="false" onchange="SelectedApprovalSequence('Approval4')" Visible="False" SkinID="WithOutJquery">
                                            <asp:ListItem Selected="True" Text="--Select--" Value=""></asp:ListItem>
                                            <asp:ListItem Text="Approved" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Disapproved" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Sent Back To Initiator" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                            <%--                            <td>
                                <asp:TextBox ID="txtApprovedDate4" runat="server" MaxLength="10" Visible="false" ReadOnly="True"></asp:TextBox>
                                <asp:Label ID="lblStatusApproved4" runat="server"></asp:Label>
                                &nbsp;                         
                            </td>--%>
                        </tr>

                    </div>
                </table>

                <table class="tbl-content-cms">
                    <tr>
                        <td class="tdRight" style="width: 250px">Comments / Justifications <span id="spnComments" runat="server" class="error" visible="false">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="Ajaxpanel19" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSendingReasonEdit" placeholder="Comments / Justifications" runat="server" Width="588px" TextMode="MultiLine" Rows="1"></asp:TextBox>
                                    <asp:Label ID="lblCommentsError" runat="server" Text="Comments / Justifications is required." Visible="false" CssClass="error" Style="color: Red"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdCenter" colspan="2">
                            <asp:UpdatePanel ID="Ajaxpanel15" runat="server">
                                <ContentTemplate>
                                    <asp:ValidationSummary ID="vsMRR" runat="server" CssClass="error" ShowSummary="false"
                                        Width="473px" ShowMessageBox="True"></asp:ValidationSummary>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel19" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnSave" AccessKey="S" runat="server" OnClick="btnSave_Click" ValidationGroup="FinalSave" OnClientClick="return Validate()" CssClass="button" Text="Submit"></asp:Button>
                                    <asp:Button ID="btnSaveDraft" runat="server" OnClick="btnSave_Click" ValidationGroup="FinalSave" CssClass="button" Text="Save as Draft"></asp:Button>
                                    <asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" CssClass="button" Text="Close"></asp:Button>
                                    <asp:Button ID="btnApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" OnClientClick="SelectedApprovalSequence('Approve')" EnableViewState="false" Text="Approve" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" OnClientClick="SelectedApprovalSequence('Disapprove')" EnableViewState="false" Text="Disapprove" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="true" Visible="false" OnClientClick="SelectedApprovalSequence('Send Back To Initiator')" EnableViewState="false" Text="Send Back To Initiator" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnSupplierApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Approve" ValidationGroup="Save" OnClick="btnSupplierApproved_Click"></asp:Button>
                                    <asp:Button ID="btnSupplierDisapproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Disapprove" ValidationGroup="Save" OnClick="btnSupplierApproved_Click"></asp:Button>
                                    <asp:Button ID="btnSupplierSentBack" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Send Back To Initiator" ValidationGroup="Save" OnClick="btnSupplierApproved_Click"></asp:Button>
                                    <asp:Button ID="btnRevision" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Revise Master Catalogue" OnClick="btnRevision_Click"></asp:Button>
                                    <asp:Button ID="btnCancelBPO" runat="server" CssClass="button" CausesValidation="true" Visible="false" EnableViewState="false" Text="Cancel Master Catalogue" OnClick="btnRevision_Click" />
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
            <br />
            <ajaxToolkit:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals"
                ExpandControlID="pnlCollapsible_Approvals" TargetControlID="pnlApprovals" ImageControlID="pnlCollapsible_Approvals_Image1"
                Enabled="true" ExpandDirection="Vertical" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                Collapsed="true" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
            </ajaxToolkit:CollapsiblePanelExtender>
            <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="pnlCollapsible_Approvals_Image1" runat="server" ImageAlign="AbsMiddle" />
                    Routing
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlApprovals" runat="server">
                <br />
                <asp:UpdatePanel ID="UpdatePanel32" runat="server">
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

                        <br></br>
                        <br></br>
                        <br></br>
                        <asp:GridView ID="gvBPOParentRefDetail" runat="server" AutoGenerateSelectButton="false"
                            AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:TemplateField HeaderText="Parent Ref ID" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                    <ItemTemplate>
                                        <a style="font-size: 11px" href='<%# "../../Procurement/Transaction/CreateMasterCatalogue.aspx?OperationMode=Edit&BPOID=" + Eval("Transaction_ID")%>'
                                            onclick="javascript:GetItem(this,<%# DataBinder.Eval(Container.DataItem, "Transaction_ID")%>);"
                                            target="_blank"><%#Eval("Transaction_ID")%>  </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Supplier_Name" HeaderText="Supplier"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <br />
            </asp:Panel>
            </div>

        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnTemplateDownload" />
        </Triggers>

    </asp:UpdatePanel>

    <div class="clear">
    </div>

    <br />

    <script language="javascript" type="text/javascript">

        function Validate() {
            var isValid = false;
            isValid = Page_ClientValidate('AddItems');
            if (isValid) {
                isValid = Page_ClientValidate('FinalSave');
            }
            return isValid;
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

    function SelectedItemID(source, eventArgs) {

        var evalue = eventArgs.get_value();
        var DepCode = document.getElementById('<% = hdnItemID.ClientID%>');
        DepCode.value = evalue;

        var name = source._element.value.split(' --- ');
        $("#hdnItemID").val(name[0].trim());
        DepCode.value = name[0].trim();
        console.log(DepCode);
        source._element.value = name[1].trim();
    }


    function SelectedBPOID(source, eventArgs) {

        var evalue = eventArgs.get_value();
        var DepCode = document.getElementById('<% = hdnParentBPORef.ClientID%>');
        DepCode.value = evalue;

        var name = source._element.value.split(' - ');
        $("#hdnParentBPORef").val(DepCode.value);
        source._element.value = name[1].trim();
    }

    function OnClick(e) {
        debugger;
        var GetHideValue = $("#<%=ClientTxt.ClientID%>").val();
        var GetSelectedValue = e.parentNode.parentNode.getElementsByTagName("span")[1].innerHTML;
        $("#<%=ClientTxt.ClientID%>").val(GetSelectedValue);
    }

    function IAmSelectedItemDetail(source, eventArgs) {

        var evalue = eventArgs.get_value();
        var name = source._element.value.split('  ---  ');
        source._element.value = name[1].trim();
        $("#txtDescription").val(name[3].trim());
        var HiddenItemID = document.getElementById("hdnitemCode");
        HiddenItemID.value = evalue;
        var exptype = $("#lblExpenseType");
        var itemID = $("#lblitemID");
        var UoM = $("#lblUoM");
        var StockItem = $("#lblStockItem");
        var IsPerishable = $("#lblIsPerishable");
        var IsSerialized = $("#lblIsSerialized");
        UoM.text(name[2].trim());
        itemID.text(name[0].trim());
        exptype.text(name[4].trim());
        StockItem.text(name[5].trim());
        IsPerishable.text(name[6].trim());
        IsSerialized.text(name[7].trim());

    }


    function add(ctrl) {

        var OneTime = document.getElementById("<%=chkbx_OneTime.ClientID%>");

        if (OneTime.checked == true) {
            var requestqty = ctrl.value; //for request qty
            var row = ctrl.parentNode.parentNode //for gridview row
            var Qty = row.cells[9].children[0].value; // for unit price
            var uprice = row.cells[10].children[0].value; // for unit price
            var totprice = row.cells[11].children[0]; // for total price
            totprice.value = Number(Math.round(Qty * uprice + 'e2') + 'e-2'); // for setting the total value
        }
        else {

            var requestqty = ctrl.value; //for request qty
            var row = ctrl.parentNode.parentNode //for gridview row
            var Qty = row.cells[10].children[0].value; // for unit price
            var uprice = row.cells[11].children[0].value; // for unit price
            var totprice = row.cells[12].children[0]; // for total price
            totprice.value = Number(Math.round(Qty * uprice + 'e2') + 'e-2'); // for setting the total value                
        }
    }

    function SelectedApprovalSequence(selected) {

        $("#<%=txtApprovals.ClientID%>").val(selected);
    }

    function cancelClick() {
        $find('modalbehavior').hide();
    }

    function shwwindow(myurl) {
        window.open(myurl, '_blank');
    }
    function MccancelClick() {
        $find('MCCloneBehavior').hide();
    }

    function SelectedMCID(MCID) {
        $("#<%=txthdnMCID.ClientID%>").val(MCID);
    }

    </script>

</asp:Content>
