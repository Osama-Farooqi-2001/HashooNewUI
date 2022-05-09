<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterSupplierSetup.aspx.vb"
    MasterPageFile="~/MasterPage.master" Inherits="MasterSupplierSetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">

    <script type="text/javascript">
        function preview(input) {
            if (input.files && input.files[0]) {
                let reader = new FileReader();

                reader.onload = function (e) {
                    $('#imgImage').attr('src', e.target.result);
                    console.log(e.target.result);
                }
                reader.readAsDataURL(input.files[0]);
            }
        }
    </script>
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Setup Supplier 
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
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <td colspan="4">
                                <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                            </td>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </tr>
                <tr>
                    <td class="tdRight"></td>
                    <td class="tdLeft" colspan="4">
                        <asp:TextBox Visible="false" ID="txtSupplierID" runat="server" SkinID="small-textboxNumeric"
                            MaxLength="5" ReadOnly="True"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revSupplierID" runat="server" CssClass="error"
                            ControlToValidate="txtSupplierID" Display="Dynamic" ErrorMessage="Only Numeric values allowed."
                            EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvSupplierID" runat="server" CssClass="error" ControlToValidate="txtSupplierID"
                            Display="Dynamic" ErrorMessage="Supplier ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <td class="tdRight">Company<span class="error"> *</span>
                </td>
                <td class="tdLeft">
                    <div>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtCompany" runat="server" Enabled="false" CssClass="Categorydd"
                                    Height="50px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCompany" ValidationGroup="Save"
                                    ErrorMessage="Please select Company" CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                                <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesign">
                                    <asp:CheckBoxList ID="cblCustomerList" runat="server" DataTextField="CompanyName" Enabled="false" DataValueField="CompanyID" AutoPostBack="true" OnTextChanged="cblCustomerList_TextChanged">
                                    </asp:CheckBoxList>
                                </asp:Panel>

                                <br />
                                <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCompany"
                                    PopupControlID="PnlCust" Position="Bottom">
                                </asp:PopupControlExtender>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </td>
                <tr>
                    <td class="tdRight">Supplier Code<span class="error"> *</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplierCode" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSupplierCodes" runat="server" ControlToValidate="txtSupplierCode" ValidationGroup="Save"
                            ErrorMessage="Supplier code is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Supplier Name <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupplierName" runat="server" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSupplierName" runat="server" ControlToValidate="txtSupplierName"
                            ErrorMessage="Supplier Name is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                        </asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Contact Person 1 <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtContactPerson1" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvContactPerson1" runat="server" ControlToValidate="txtContactPerson1"
                            ErrorMessage="Contact Person 1  is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                        </asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Contact Person 2
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtContactPerson2" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <td style="text-align: center" colspan="2" rowspan="5">
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:HyperLink ID="hypImgEmployee" runat="server" ToolTip="Blank user" Style="display: inline-block; border-radius: 3px; overflow: hidden;">
                                                <asp:Image
                                                    ID="imgImage"
                                                    ClientIDMode="Static"
                                                    ImageUrl="~/App_Themes/Main/img/default.png"
                                                    OnClick="imbClearImage_Click"
                                                    Style="height: 120px; width: 120px; border-width: 0px;"
                                                    runat="server" />
                                            </asp:HyperLink>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Panel ID="PnPOPUPMain" runat="server" Style="position: relative;">
                                                <asp:FileUpload ID="FpEmployeePic" ToolTip="Provide JPG or PNG format." runat="server" Style="padding: 2px; position: relative; width: 120px; opacity: 0; z-index: 2;" onchange="preview(this);" />
                                                <input type="button" value="Choose Image" style="position: absolute; width: 120px; left: 0; right: 0; margin: 0 auto; z-index: 0;">

                                                <asp:RegularExpressionValidator ID="revEmployeePic" runat="server" ViewStateMode="Disabled" ErrorMessage="Upload jpg and png files only."
                                                    ValidationExpression="^.+(.jpg|.png)$" Style="color: Red; color: red; position: absolute; margin-left: 8px; display: inline; top: 28px; left: 0; visibility: hidden; right: 0;"
                                                    ControlToValidate="FpEmployeePic"> </asp:RegularExpressionValidator>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </tr>
                <tr>
                    <td class="tdRight">Designation <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDesignation" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfDesignation" runat="server" ControlToValidate="txtDesignation"
                            ErrorMessage="Designation is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                        </asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">CNIC No.<span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCNICNo" runat="server" MaxLength="50" onkeyup="RemoveKyword()"></asp:TextBox>
                        <ajaxToolkit:MaskedEditExtender ID="MECNIC" runat="server" Mask="99999-9999999-9"
                            ClearTextOnInvalid="true" ClearMaskOnLostFocus="true" MessageValidatorTip="true"
                            MaskType="Number" InputDirection="LeftToRight" TargetControlID="txtCNICNo" ErrorTooltipEnabled="True" />
                        <asp:RequiredFieldValidator ID="rfvCNIC" runat="server" ControlToValidate="txtCNICNo"
                            ErrorMessage="CNIC No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Address 1 <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress1" runat="server" MaxLength="255"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfAddress1" runat="server" ControlToValidate="txtAddress1"
                            ErrorMessage="Address1 is required." CssClass="error" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Address 2
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress2" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Address 3
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress3" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                    <td class="tdRight">City <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCity" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity"
                            ErrorMessage="City Name is required." CssClass="error" Display="Dynamic" EnableClientScript="False">
                        </asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Phone No. <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfPhoneNo" runat="server" ControlToValidate="txtPhoneNo"
                            ErrorMessage="Phone No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                        </asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhoneNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Fax No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFaxNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="rfvFaxNo" runat="server" TargetControlID="txtFaxNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Mobile No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtMobileNo" runat="server" MaxLength="11"></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="fteMobile" runat="server" TargetControlID="txtMobileNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Email <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ValidationGroup="Save"
                            ErrorMessage="Email is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator runat="server" ID="revtxtEmail" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Postal Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPostalCode" runat="server" MaxLength="10"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="rfvPostalCode" runat="server" TargetControlID="txtPostalCode"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">URL
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtURL" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">N.T. No.<span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtNTRNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvNTNo" runat="server" ControlToValidate="txtNTRNo"
                            ErrorMessage="N.T. No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                        </asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="fteNTNo" runat="server" TargetControlID="txtNTRNo"
                            FilterType="Numbers, Custom" ValidChars="1234567890-">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Sales Tax No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSalesTaxNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteSTNo" runat="server" TargetControlID="txtSalesTaxNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Supplier Group
                    </td>

                    <td class="tdLeft">
                        <asp:DropDownList ID="DropDownListBusinessNature" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Supplier Type <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlSupplierType" runat="server">
                            <asp:ListItem Value="F">Foriegn</asp:ListItem>
                            <asp:ListItem Value="L" Selected="True">Local</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Tax Exempt Certificate No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTECertificateNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteCertificate" runat="server" TargetControlID="txtTECertificateNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Tax Exempt Expiry Date
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtTEExpiryDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="imgTEExpiryDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ceTEExpiryDate" CssClass="MyCalendar" runat="server"
                            TargetControlID="txtTEExpiryDate" Format="dd/MM/yyyy" PopupButtonID="imgTEExpiryDate">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RegularExpressionValidator ID="revTEExpiryDate" runat="server" CssClass="error"
                            ErrorMessage="Tax Exempt Expiry Date is required as dd/mm/yyyy." Display="Dynamic"
                            ControlToValidate="txtTEExpiryDate" EnableClientScript="False" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>

                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Tax Exempt
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkTaxExempt" runat="server" CssClass="checkbox" />
                    </td>
                    <td class="tdRight">COA Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAccountCode" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:HiddenField ID="txtCOAName" runat="server" Value="" />

                    </td>
                </tr>
                <tr>

                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft" colspan="3">
                        <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" Enabled="True"
                            Checked="true" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Vendor Category 
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlVendorCategoryID" runat="server">
                        </asp:DropDownList>

                    </td>
                    <td class="tdRight">Vendor Type 
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlVendorTypeID" runat="server">
                        </asp:DropDownList>

                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Registration Status 
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlResgistrationStatusID" runat="server">
                        </asp:DropDownList>
                    </td>

                    <td class="tdRight">Validity Date<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="ValidityDate" runat="server" MaxLength="10" SkinID="small-textbox"
                            ReadOnly="false"></asp:TextBox>
                        <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                            TargetControlID="ValidityDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                        </ajaxToolkit:CalendarExtender>
                        <asp:RequiredFieldValidator ID="RequiredValidityDate" runat="server" ControlToValidate="ValidityDate" ValidationGroup="Save"
                            ErrorMessage="Please select Validity Date" CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">User ID <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="User_IDTextBox" runat="server" SkinID="small-textbox" ValidationGroup="editmember" />
                        <asp:Label ID="lblstatus" runat="server" Text=""></asp:Label>
                        <asp:TextBox ID="txtAvailability" runat="server" Style="display: none" Text="" />
                        <asp:RequiredFieldValidator ID="rfvUserId" runat="server" ControlToValidate="User_IDTextBox" ValidationGroup="Save"
                            ErrorMessage="User ID is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Credit Term (Days)
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="CredittermList" runat="server">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">
                        <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                        <span id="spnlblpassword" runat="server" class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" ValidationGroup="editmember" Height="28px"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="rePwd" runat="server" ControlToValidate="txtPassword"
                            ValidationExpression="^(?=.{8,20}$)(?=.*[0-9])(?=.*[a-zA-Z]).*" Display="Dynamic"
                            CssClass="error" ErrorMessage="New Password must have alpha-numeric characters and minimum 8 letters."
                            Text="*" />
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ValidationGroup="Save"
                            ErrorMessage="Password is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password "></asp:Label>
                        <span id="spnconfirmpassword" runat="server" class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtConfirmPassword" TextMode="Password" runat="server" ValidationGroup="editmember" Height="28px"></asp:TextBox>

                        <asp:CompareValidator ID="cvPWD" runat="server" ControlToCompare="txtPassword" CssClass="error"
                            Text="*" ControlToValidate="txtConfirmPassword" Type="String" Operator="Equal"
                            ErrorMessage="Password and confirm password must match!" EnableClientScript="false">
                        </asp:CompareValidator>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" ValidationGroup="Save"
                            ErrorMessage="Confirm Password is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td colspan="8">
                        <div id="dvSupplierDetails" runat="server">
                            <asp:CollapsiblePanelExtender ID="cpeSupplierDetails" runat="server" CollapseControlID="SupplierDetailsHeader" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="SupplierDetailsHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgBranch" TargetControlID="SupplierDetailsBody">
                            </asp:CollapsiblePanelExtender>
                            <asp:Panel ID="SupplierDetailsHeader" runat="server" CssClass="collapsible-header">
                                <p class="p" style="cursor: pointer;">
                                    <asp:Image ID="imgBranch" runat="server" ImageAlign="AbsMiddle" />
                                    Other Details
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                                </p>
                            </asp:Panel>
                            <asp:Panel ID="SupplierDetailsBody" runat="server" CssClass="tbl-content-cms">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvSupplier" runat="server" Width="100%" OnRowCommand="gvSupplier_RowCommand" AutoGenerateSelectButton="false"
                                            AutoGenerateColumns="false" OnRowUpdating="gvSupplier_RowUpdating" EnableViewState="true" OnRowCancelingEdit="gvSupplier_RowCancelingEdit" OnRowEditing="gvSupplier_RowEditing" DataKeyNames="Supplier_Details_ID" ShowFooter="True">
                                            <Columns>
                                                <asp:CommandField ShowEditButton="true" CausesValidation="false"></asp:CommandField>
                                                <asp:TemplateField>
                                                    <FooterTemplate>
                                                        <asp:LinkButton ID="btnAdd" Text="Add" runat="server" ValidationGroup="AddDetail" CommandName="Add"></asp:LinkButton>
                                                    </FooterTemplate>
                                                    <%--<ItemTemplate>
                                                        <asp:LinkButton ID="btnDel" runat="server" Text="Delete" CausesValidation="false" CommandName="Delete"></asp:LinkButton>
                                                    </ItemTemplate>--%>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Address">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtAddress" runat="server" Width="230px" MaxLength="250"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvAddress" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="txtAddress" Display="Dynamic" ErrorMessage="Address is required."
                                                            EnableViewState="False" Enabled="False"></asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtAddress2" Width="230px" Text='<%#Eval("Address")%>' MaxLength="250" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvAddress2" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="false"
                                                            ControlToValidate="txtAddress2" Display="Dynamic" ErrorMessage="Address is required."
                                                            EnableViewState="False" Enabled="False"></asp:RequiredFieldValidator>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("Address")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Phone No.">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtPhone" runat="server" Width="200px"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvPhone" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="txtPhone" Display="Dynamic" ErrorMessage="Phone is required."
                                                            EnableViewState="False" Enabled="False">
                                                        </asp:RequiredFieldValidator>
                                                        <asp:FilteredTextBoxExtender ID="ftePhone" runat="server" TargetControlID="txtPhone"
                                                            FilterType="Custom" ValidChars="0123456789">
                                                        </asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtPhone2" runat="server" Width="200px" Text='<%#Eval("Phone")%>'></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvPhone2" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="txtPhone2" Display="Dynamic" ErrorMessage="Phone is required."
                                                            EnableViewState="False" Enabled="False">
                                                        </asp:RequiredFieldValidator>
                                                        <asp:FilteredTextBoxExtender ID="ftePhone2" runat="server" TargetControlID="txtPhone2"
                                                            FilterType="Custom" ValidChars="0123456789">
                                                        </asp:FilteredTextBoxExtender>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("Phone")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="City">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtCity" SkinID="" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvCity" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="txtCity" Display="Dynamic" ErrorMessage="City is required."
                                                            EnableViewState="False" Enabled="False"></asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtCity2" SkinID="" runat="server" Text='<%#Eval("City")%>'></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvCity2" ValidationGroup="AddDetail" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="txtCity2" Display="Dynamic" ErrorMessage="City is required."
                                                            EnableViewState="False" Enabled="False"></asp:RequiredFieldValidator>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("City")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Province">
                                                    <FooterTemplate>
                                                        <asp:DropDownList ID="ddlProvince" DataSource='<%# fillddlProvince()%>' AppendDataBoundItems="true" SkinID="WithOutJquery" DataValueField="Province_ID" DataTextField="Province_Name" runat="server">
                                                            <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvProvince" InitialValue="" runat="server" ValidationGroup="AddDetail" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="ddlProvince" Display="Dynamic" ErrorMessage="Province is required."
                                                            EnableViewState="False" Enabled="False">
                                                        </asp:RequiredFieldValidator>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:DropDownList ID="ddlProvince" DataSource='<%# fillddlProvince()%>' AppendDataBoundItems="true" ValidationGroup="AddDetail" SkinID="WithOutJquery" DataValueField="Province_ID" DataTextField="Province_Name" runat="server">
                                                            <asp:ListItem Text="--Select--" Value=""></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvProvince2" InitialValue="" runat="server" CssClass="error" EnableClientScript="true"
                                                            ControlToValidate="ddlProvince" Display="Dynamic" ErrorMessage="Province is required."
                                                            EnableViewState="False" Enabled="False"></asp:RequiredFieldValidator>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("Province_Name")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="FED Percentage" Visible="false">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtFEDPercentage" Width="150px" runat="server"></asp:TextBox>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtFEDPercentage2" runat="server" Width="150px" Text='<%#Eval("FED_Percentage", "{0:F}")%>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("FED_Percentage", "{0:F}")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Sales Tax No.">
                                                    <FooterTemplate>
                                                        <asp:TextBox ID="txtSalesTaxNumber" runat="server" Width="220px"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvSalesTaxNo" runat="server" ValidationGroup="AddDetail"
                                                            CssClass="error" ControlToValidate="txtSalesTaxNumber" Display="Dynamic"
                                                            ErrorMessage="Sales Tax No. is required." EnableViewState="False" Enabled="false">
                                                        </asp:RequiredFieldValidator>
                                                        <asp:FilteredTextBoxExtender ID="ftesalestaxnumber" runat="server" TargetControlID="txtSalesTaxNumber"
                                                            FilterType="Custom" ValidChars="0123456789">
                                                        </asp:FilteredTextBoxExtender>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtSalesTaxNumber2" runat="server" Width="220px" Text='<%#Eval("Sales_Tax_No")%>'></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="rfvSalesTaxNo2" runat="server" ValidationGroup="AddDetail"
                                                            CssClass="error" ControlToValidate="txtSalesTaxNumber2" Display="Dynamic"
                                                            ErrorMessage="Sales Tax No. is required." EnableViewState="False" Enabled="false">
                                                        </asp:RequiredFieldValidator>
                                                        <asp:FilteredTextBoxExtender ID="ftesalestaxnumber2" runat="server" TargetControlID="txtSalesTaxNumber2"
                                                            FilterType="Custom" ValidChars="0123456789">
                                                        </asp:FilteredTextBoxExtender>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("Sales_Tax_No")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Active">
                                                    <FooterTemplate>
                                                        <asp:CheckBox ID="chkIsActive" Checked="true" SkinID="small-textboxNumeric" MaxLength="3" runat="server"></asp:CheckBox>
                                                    </FooterTemplate>
                                                    <EditItemTemplate>
                                                        <asp:CheckBox ID="chkIsActive2" SkinID="small-textboxNumeric" Checked='<%# IIf(IsDBNull(Eval("Is_Active")), 0, Eval("Is_Active"))%>' MaxLength="3" runat="server"></asp:CheckBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <%#Eval("Is_Active")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>

                <table style="margin-left: 15px;">
                    <tr>

                        <td class="tdRight">Supplier Name
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtFind" runat="server"></asp:TextBox>

                        </td>
                        <td class="tdRight">Supplier Group
                        </td>

                        <td class="tdLeft">
                            <asp:DropDownList SkinID="WithOutJquery" ID="SearchFilterSupplierGroup" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="tdLeft">
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View"
                                OnClick="btnFind_Click" CausesValidation="false"></asp:Button>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:SqlDataSource ID="SDSProfile" runat="server" ConnectionString="<%$ ConnectionStrings:MembershipConnectionString %>"
                    SelectCommand="select * aspnet_CustomProfile ">
                    <DeleteParameters>
                        <asp:Parameter Name="username" />
                    </DeleteParameters>
                </asp:SqlDataSource>

                <div class="gridscroll">
                    <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" DataKeyNames="Supplier_ID"
                        AutoGenerateColumns="False" EmptyDataText="No Data Found!" HtmlEncode="false">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Select" CausesValidation="false"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="ID" DataField="Supplier_ID" />
                            <asp:BoundField HeaderText="Supplier Code" DataField="Supplier_Code" NullDisplayText=" " HtmlEncode="false" />
                            <asp:BoundField HeaderText="Supplier Name" DataField="Supplier_Name" HtmlEncode="false" />
                            <asp:BoundField HeaderText="Contact Person 1" DataField="Contact_Person1" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Contact Person 2" DataField="Contact_Person2" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Designation" DataField="Designation" NullDisplayText=" " />
                            <asp:BoundField HeaderText="CNIC No." DataField="CNIC_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Address1" DataField="Address1" NullDisplayText=" " HtmlEncode="false" />
                            <asp:BoundField HeaderText="Address2" DataField="Address2" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Address3" DataField="Address3" NullDisplayText=" " />
                            <asp:BoundField HeaderText="City" DataField="City_Name" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Phone No." DataField="Phone_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Fax No." DataField="Fax_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Email" DataField="Email" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Postal Code" DataField="Postal_Code" NullDisplayText=" " />
                            <asp:BoundField HeaderText="URL" DataField="URL" NullDisplayText=" " />
                            <asp:BoundField HeaderText="NT No." DataField="NTR_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Sales Tax No." DataField="Sales_Tax_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Supplier Group" DataField="Business_Nature_Name" NullDisplayText=" " HtmlEncode="false" />
                            <asp:BoundField HeaderText="Supplier Type" DataField="Supplier_Type" />
                            <asp:BoundField HeaderText="TE Certificate No" DataField="Tax_Exempt_Certificate_No" NullDisplayText=" " />
                            <asp:BoundField HeaderText="TE Expiry Date" DataField="Tax_Exempt_Expiry_Date" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Tax Exempt" DataField="Tax_Exempt" />
                            <asp:BoundField HeaderText="COA Code" DataField="COA_ID" NullDisplayText=" " HtmlEncode="false" />
                            <asp:BoundField HeaderText="Vendor Category" DataField="Vendor_Category_Name" />
                            <asp:BoundField HeaderText="Vendor Type" DataField="Vendor_Type_Name" />
                            <asp:BoundField HeaderText="Registration Status" DataField="Registration_Status_Name" />
                            <asp:BoundField HeaderText="Validity Date" DataField="Validity_Date" NullDisplayText=" " />
                            <asp:BoundField HeaderText="User ID" DataField="User_ID" HtmlEncode="false" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Credit Term (Days)" DataField="CreaditDays" NullDisplayText=" " />
                            <asp:BoundField HeaderText="Active" DataField="IsActive" />
                            <asp:BoundField HeaderText="Supplier Logo" DataField="Supplier_logo" />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="CreditTermID" DataField="CreditTermID" NullDisplayText=" " />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="Business_Nature_ID" DataField="Business_Nature_ID" NullDisplayText=" " />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="Registration Status ID" DataField="Registration_Status_ID" HtmlEncode="false" NullDisplayText=" " />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="City ID" DataField="City_ID" />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="Vendor Type ID" DataField="Vendor_Type_ID" HtmlEncode="false" NullDisplayText=" " />
                            <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="Vendor Category ID" DataField="Vendor_Category_ID" HtmlEncode="false" NullDisplayText=" " />

                        </Columns>
                    </asp:GridView>
                </div>
                <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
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

                <tr>
                    <td colspan="8">
                        <div id="divDistributor" runat="server">

                            <asp:CollapsiblePanelExtender ID="cpeDistributorDetails" runat="server" CollapseControlID="DistributorDetailsHeader" Collapsed="True"
                                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                                ExpandControlID="DistributorDetailsHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                ImageControlID="imgDistributor" TargetControlID="DistributorDetailsBody">
                            </asp:CollapsiblePanelExtender>

                            <asp:Panel ID="DistributorDetailsHeader" runat="server" CssClass="collapsible-header">
                                <p class="p" style="cursor: pointer;">
                                    <asp:Image ID="imgDistributor" runat="server" ImageAlign="AbsMiddle" />
                                    Distributor Details
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                                </p>
                            </asp:Panel>

                            <asp:Panel ID="DistributorDetailsBody" runat="server" CssClass="tbl-content-cms">

                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr>
                                        <td style="padding-left: 228px;">
                                            <asp:HiddenField ID="hdnDistributorSearch" runat="server" />
                                            <asp:Label ID="lblAddDistributor" Style="padding-left: 20px; padding-right: 8px;" runat="server" Text="Add Distributor"></asp:Label>

                                            <asp:TextBox ID="txtDistributorSearch" placeholder="Search by Distributor Name" runat="server" Width="500px"></asp:TextBox>
                                            <asp:Button ID="btnSearchDistributor" runat="server" CssClass="button" OnClick="btnSearchItem_Click" Text="Add Distributor" />
                                            <asp:AutoCompleteExtender ID="aceDsitrubutorSearch" runat="server" ServiceMethod="GetDistrubutorsName"
                                                TargetControlID="txtDistributorSearch" CompletionListElementID="DivDistributorSearch" CompletionInterval="0"
                                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedDistributorCode">
                                            </asp:AutoCompleteExtender>
                                            <div id="DivDistributorSearch">
                                            </div>
                                        </td>
                                    </tr>
                                </table>

                                <br />
                                <br />

                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>

                                        <asp:GridView ID="gvDistributor" runat="server" Width="100%" AutoGenerateSelectButton="false"
                                            AutoGenerateColumns="false" OnRowDeleting="gvDistributor_RowDeleting" EnableViewState="true"
                                            ShowFooter="True">

                                            <Columns>

                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnDel" runat="server" Text="Delete" CausesValidation="false" CommandName="Delete"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Distributor ID">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDistributorID" runat="server" Text='<%#Eval("Distributor_ID")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Distributor Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDistributorName" runat="server" Text='<%#Eval("Distributor_Name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Phone No.">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPhoneNumber" runat="server" Text='<%#Eval("Phone")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Contact Person">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblContactPerson" runat="server" Text='<%#Eval("Contact_Person")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Address">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("Address")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdCenter" colspan="4">
                        <asp:ValidationSummary ID="vs" runat="server" CssClass="error" ShowMessageBox="False"></asp:ValidationSummary>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" Text="Save" CssClass="button"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"
                            CausesValidation="false"></asp:Button>
                        &nbsp;
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="button" Visible="false"
                            CausesValidation="false"></asp:Button>
                    </td>
                </tr>
            </table>


            <script type="text/javascript" language="javascript">

                //function DisplayAccountWindow() {
                //    var QueryString;
                //    //Initialization of Query String
                //    QueryString = new String("../EFinancials/Setups/ChartOfAccountSearch.aspx?");
                //    QueryString = QueryString + "formname=ctl00$BodyContentPlaceHolder$txtAccountCode";
                //    QueryString = QueryString + "&AccountName=ctl00$BodyContentPlaceHolder$txtCOAName";
                //    window.open(QueryString.toString(), '', 'left=215,top=190,height=500,width=550,resizable=no,scrollbars,status=1');
                //}

                <%--                function checkcnic_ntrno(sender, args) {
                    suppliertype = $('#<%=ddlSupplierType.ClientID %>').val();


                    if (suppliertype == 'L') {

                        if ($.trim($("[id$=txtCNICNo]").val()) == '' && $.trim($("[id$=txtNTRNo]").val()) == '') {
                            args.IsValid = false;
                            return;
                        }
                    }
                    args.IsValid = true;
                }
                function RemoveKyword() {

                    var input = document.getElementById("#txtCNICNo");

                    var key = event.keyCode || event.charCode;

                    if (key == 8 || key == 46)
                        return false;

                }--%>

            </script>

            <script type="text/javascript">

                //var prm = Sys.WebForms.PageRequestManager.getInstance();
                //prm.add_initializeRequest(InitializeRequest);
                //prm.add_endRequest(EndRequest);
                //var typeWatchOptions = {
                //    callback: function () { checkUsernameAvailability(); },
                //    wait: 750,
                //    highlight: true,
                //    captureLength: 3
                //}
                ////Watch for when typing is finished in the username field.
                //$("[id$=User_IDTextBox]").typeWatch(typeWatchOptions);
                ////When a user is typing in the username field, we don't want the availability status to show.
                //$("[id$=User_IDTextBox]").keypress(function (e) {
                //    var key = e.which;
                //    if (e.which != 0) {
                //        $("[id$=lblstatus]").text('');

                //    }
                //    if ($("[id$=User_IDTextBox]").val() == '') {
                //        $("[id$=lblstatus]").text('');
                //    }
                //});



                //function EndRequest(sender, args) {

                //    var typeWatchOptions = {
                //        callback: function () { checkUsernameAvailability(); },
                //        wait: 750,
                //        highlight: true,
                //        captureLength: 3
                //    }
                //    //Watch for when typing is finished in the username field.
                //    $("[id$=User_IDTextBox]").typeWatch(typeWatchOptions);
                //    //When a user is typing in the username field, we don't want the availability status to show.
                //    $("[id$=User_IDTextBox]").keypress(function (e) {
                //        var key = e.which;
                //        if (e.which != 0) {
                //            $("[id$=lblstatus]").text('');
                //        }
                //        if ($("[id$=User_IDTextBox]").val() == '') {
                //            $("[id$=lblstatus]").text('');
                //        }
                //    });
                //}


                ////does the AJAX username lookup
                //function checkUsernameAvailability() {
                //    $("[id$=lblstatus]").text('Checking availability...');

                //    PageMethod("checkusernameavailability", ["strUserName", $("[id$=User_IDTextBox]").val()], AjaxSucceeded, AjaxFailed);

                //}

                //function AjaxSucceeded(result) {
                //    if (result.d == 'True') {
                //        $("[id$=lblstatus]").html('<span class="available" style="display: inline; visibility: visible;">Available</span>');
                //    }
                //    else {
                //        $("[id$=lblstatus]").html('<span style="color: Red; visibility: visible; display: inline;" class="taken" >Already assigned!</span>');
                //    }
                //}
                //function AjaxFailed(request, error) {
                //    $("[id$=lblstatus]").text('fail: ' + error);
                //}

                function SelectedDistributorCode(source, eventArgs) {
                    debugger;
                    var evalue = eventArgs.get_value();
                    var DepCode = document.getElementById('<% = hdnDistributorSearch.ClientID%>');
                    DepCode.value = evalue;

                    var name = source._element.value.split(' | ');
                    $("#hdnDistributorSearch").val(name[0].trim());
                    DepCode.value = name[0].trim();
                    console.log(DepCode);
                    source._element.value = name[1].trim();
                }

                //function PageMethod(fn, paramArray, successFn, errorFn) {
                //    var pagePath = window.location.pathname;
                //    var paramList = '';
                //    if (paramArray.length > 0) {
                //        for (var i = 0; i < paramArray.length; i += 2) {
                //            if (paramList.length > 0) paramList += ',';
                //            paramList += '"' + paramArray[i] + '":"' + paramArray[i + 1] + '"';
                //        }
                //    }
                //    paramList = '{' + paramList + '}';
                //    $.ajax({
                //        type: "POST",
                //        url: pagePath + "/" + fn,
                //        contentType: "application/json; charset=utf-8",
                //        data: paramList,
                //        dataType: "json",
                //        success: successFn,
                //        error: errorFn
                //    });
                //}
                //function CheckIP(sender, args) {
                //    var ip = $.trim($("[id$=ckbExternalLoginAllowed]").val());
                //    if ($("[id$=ckbExternalLoginAllowed]").is(":checked")) {
                //        // it is checked
                //    }
                //    else {
                //        var length = ip.length;
                //        if (length == 0) {
                //            args.IsValid = false;
                //            return;
                //        }
                //    }
                //    args.IsValid = true;
                //}

                //function unrevoke() {
                //    //alert('unrevoke');
                //    $("[id$=ckbRevokeRights]").attr('checked', false);
                //}
                //function unrevokestrict() {
                //    if ($("[id$=IsActiveCheckBox]").is(":checked")) {
                //        $("[id$=ckbRevokeRights]").attr('checked', false);
                //    }

                //}

            </script>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
