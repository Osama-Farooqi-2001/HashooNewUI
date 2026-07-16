<%@ Page Language="VB" AutoEventWireup="true" CodeFile="MasterSupplierSetup.aspx.vb" EnableViewStateMac="true" EnableEventValidation="false" MasterPageFile="~/MasterPage.master" Inherits="MasterSupplierSetup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">

    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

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
            <style>
                .hide {
                    display: none;
                }
            </style>
            <div class="content-header">
                <p>
                    Create Supplier Request
                </p>
            </div>

            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>

            <table>
                <tr>
                    <td colspan="4">
                        <asp:Label ID="Label1" runat="server" CssClass="error"></asp:Label>
                    </td>
                    <td style="display: none">
                        <asp:UpdatePanel ID="UpdatePanel23" runat="server">
                            <ContentTemplate>
                                <asp:Label ID="lbl_Property_ID" runat="server"></asp:Label>
                                <asp:Label ID="lbl_Property_Name" runat="server"></asp:Label>
                                <asp:Label ID="lbl_Current_Reason_ID" runat="server"></asp:Label>
                                <asp:TextBox ID="txthdnApprovalSequence" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txtApprovals" runat="server"></asp:TextBox>
                                <asp:TextBox ID="txthdnSupplierID" runat="server"></asp:TextBox>
                                <asp:TextBox ID="Prepare_By_Employee_ID" runat="server"></asp:TextBox>
                                <asp:RadioButton ID="IsthislastApproval" runat="server"></asp:RadioButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
            </table>

            <asp:CollapsiblePanelExtender ID="cpeSearchSupplier" runat="server" CollapseControlID="SearchSupplierHeader"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" Collapsed="true"
                ExpandControlID="SearchSupplierHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgSearchSupplier" TargetControlID="SearchSupplierDetailsBody">
            </asp:CollapsiblePanelExtender>

            <asp:Panel ID="SearchSupplierHeader" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgSearchSupplier" runat="server" ImageAlign="AbsMiddle" />
                    Search for Existing Supplier
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>

            <asp:Panel ID="SearchSupplierDetailsBody" runat="server" CssClass="tbl-content-cms">
                <br />

                <table class="tbl-content">
                    <tr>

                        <td class="tdRight">Supplier Name
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel28" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtFind" runat="server"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Supplier Group
                        </td>

                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel31" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="SearchFilterSupplierGroup" runat="server" Visible="false">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="SearchFilterSupplierOverGroup" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdLeft">
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View" OnClick="btnFind_Click"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:UpdatePanel ID="UpdatePanel42" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" DataKeyNames="Supplier_ID"
                                AutoGenerateColumns="False" EmptyDataText="No Data Found!" HtmlEncode="false">
                                <Columns>
                                    <%-- <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Select" CausesValidation="false"></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:BoundField ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" HeaderText="ID" DataField="Supplier_ID" />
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
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <asp:SqlDataSource ID="SDSProfile" runat="server" ConnectionString="<%$ ConnectionStrings:MembershipConnectionString %>"
                        SelectCommand="select * aspnet_CustomProfile ">
                        <DeleteParameters>
                            <asp:Parameter Name="username" />
                        </DeleteParameters>
                    </asp:SqlDataSource>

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

                </div>

            </asp:Panel>

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeSupplierInformation" runat="server" CollapseControlID="SupplierInformationHeader"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" Collapsed="false"
                ExpandControlID="SupplierInformationHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgSupplierInformation" TargetControlID="SupplierInformationDetailsBody">
            </asp:CollapsiblePanelExtender>

            <asp:Panel ID="SupplierInformationHeader" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgSupplierInformation" runat="server" ImageAlign="AbsMiddle" />
                    Supplier Information
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>

            <asp:Panel ID="SupplierInformationDetailsBody" runat="server" CssClass="tbl-content-cms">

                <table class="tbl-content">

                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <ContentTemplate>

                                    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight"></td>
                        <td class="tdLeft" colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel26" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox Visible="false" ID="txtSupplierID" runat="server" SkinID="small-textboxNumeric"
                                        MaxLength="5" ReadOnly="True"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight"></td>
                        <td class="tdLeft" colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel80" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox Visible="false" ID="txtSupplierRequestMasterID" runat="server" SkinID="small-textboxNumeric"
                                        MaxLength="5" ReadOnly="True"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>




                        <td class="tdRight">Request By Property<span class="error"> *</span>
                        </td>
                        <td class="tdLeft">
                            <div>
                                <asp:UpdatePanel ID="UpdatePanel81" runat="server">
                                    <ContentTemplate>

                                        <asp:TextBox ID="txtBranch" runat="server" CssClass="txtbox"
                                            Height="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvProperty" runat="server" ControlToValidate="txtBranch"
                                            ErrorMessage="Property is required." CssClass="error" Display="Dynamic" ValidationGroup="AddItems"></asp:RequiredFieldValidator>
                                        <asp:Panel ID="pnlBranches" runat="server" CssClass="PnlDesignBranches">
                                            &nbsp;<asp:CheckBox ID="chkAll" Text="Select All" OnCheckedChanged="chkAll_CheckedChanged" runat="server" AutoPostBack="true" />

                                            <asp:CheckBoxList ID="cblBranch" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" AutoPostBack="true" OnTextChanged="cblBranch_TextChanged">
                                            </asp:CheckBoxList>

                                        </asp:Panel>

                                        <br />
                                        <asp:PopupControlExtender ID="PceSelectBranches" runat="server" TargetControlID="txtBranch"
                                            PopupControlID="pnlBranches" Position="Bottom">
                                        </asp:PopupControlExtender>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>


                        <td class="tdRight">
                            <asp:Label ID="lblTransaction_Id" Text="Transaction Id" Visible="false" runat="server"></asp:Label>
                        </td>

                        <td class="tdLeft">

                            <asp:UpdatePanel ID="UpdatePanel22" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTransactionID" runat="server" Visible="false" ReadOnly="True"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight">Tejari/Jaggaer Code  <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                         <%--   <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtJaggaerCode" runat="server" MaxLength="50"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>--%>

                            <asp:UpdatePanel ID="UpdatePanel33" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtJaggaerCode" runat="server" MaxLength="50"></asp:TextBox>
                                     <asp:RequiredFieldValidator ID="rfvJaggaerCode" runat="server" ControlToValidate="txtJaggaerCode"
                                            ErrorMessage="Tejari/Jaggaer Code is required." CssClass="error" Display="Dynamic" ValidationGroup="AddItems"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Supplier Registration Date <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel34" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTransactionDate" runat="server" SkinID="small-textbox" ReadOnly="True" MaxLength="10"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>
                        <td class="tdRight">Company<span class="error"> *</span>
                        </td>
                        <td class="tdLeft">
                            <div>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>

                                        <asp:TextBox ID="txtCompany" runat="server" Enabled="false" CssClass="Categorydd"
                                            Height="50px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCompany" ValidationGroup="Save"
                                            ErrorMessage="Please select Company" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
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

                        <td class="tdRight">Supplier User ID <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel35" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="User_IDTextBox" runat="server" SkinID="small-textbox" ValidationGroup="editmember" MaxLength="50" autocomplete="off" />
                                    <asp:Label ID="lblstatus" runat="server" Text=""></asp:Label>
                                    <asp:TextBox ID="txtAvailability" runat="server" Style="display: none" Text="" />
                                    <asp:RequiredFieldValidator ID="rfvUserId" runat="server" ControlToValidate="User_IDTextBox" ValidationGroup="Save"
                                        ErrorMessage="User ID is required." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator runat="server" ID="revtxtUseID" ValidationGroup="Save"
                                        ErrorMessage="Please add a valid user Id e.g 'abc123' or 'abc.123'" Display="Dynamic"
                                        ControlToValidate="User_IDTextBox" ValidationExpression="[a-zA-Z0-9.]+" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Supplier Category<span class="error"> *</span></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel37" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlVendorCategoryID" runat="server">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rfvSupplierCategory" runat="server" ControlToValidate="ddlVendorCategoryID" ValidationGroup="Save"
                                        ErrorMessage="Supplier category is required." CssClass="error" InitialValue="-1" Display="Dynamic"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Supplier Type <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel38" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlSupplierType" runat="server">
                                        <asp:ListItem Value="F">Foriegn</asp:ListItem>
                                        <asp:ListItem Value="L" Selected="True">Local</asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Supplier Name <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel39" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSupplierName" runat="server" MaxLength="150"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSupplierName" runat="server" ControlToValidate="txtSupplierName"
                                        ErrorMessage="Supplier Name is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Contact Person 1 <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtContactPerson1" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvContactPerson1" runat="server" ControlToValidate="txtContactPerson1"
                                        ErrorMessage="Contact Person 1  is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>
                                    <asp:FilteredTextBoxExtender ID="ftbeContactPerson" runat="server" TargetControlID="txtContactPerson1"
                                        FilterType="LowercaseLetters, UppercaseLetters,Custom" ValidChars=" ">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                            <ContentTemplate>
                                <td style="text-align: center; display: none;" colspan="2" rowspan="5">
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

                                                    <asp:RegularExpressionValidator ID="revEmployeePic" runat="server" ViewStateMode="Disabled" ErrorMessage="Upload jpg and png files only." ValidationGroup="Save"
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

                        <td class="tdRight">Contact Person 2
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel41" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtContactPerson2" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtenderContactPerson2" runat="server" TargetControlID="txtContactPerson2"
                                        FilterType="LowercaseLetters, UppercaseLetters,Custom" ValidChars=" ">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Designation <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel43" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtDesignation" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfDesignation" runat="server" ControlToValidate="txtDesignation"
                                        ErrorMessage="Designation is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>
                                    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtenderDesignation" runat="server" TargetControlID="txtDesignation"
                                        FilterType="LowercaseLetters, UppercaseLetters,Custom" ValidChars=" ">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Address 1 <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel44" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtAddress1" runat="server" MaxLength="255"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfAddress1" runat="server" ControlToValidate="txtAddress1"
                                        ErrorMessage="Address1 is required." CssClass="error" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Address 2
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel45" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtAddress2" runat="server" MaxLength="50"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>

                        <td class="tdRight">Address 3
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel46" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtAddress3" runat="server" MaxLength="50"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">CNIC No.<span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel47" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtCNICNo" runat="server" MaxLength="50" onkeyup="RemoveKyword()"></asp:TextBox>
                                    <ajaxToolkit:MaskedEditExtender ID="MECNIC" runat="server" Mask="99999-9999999-9"
                                        ClearTextOnInvalid="true" ClearMaskOnLostFocus="true" MessageValidatorTip="true"
                                        MaskType="Number" InputDirection="LeftToRight" TargetControlID="txtCNICNo" ErrorTooltipEnabled="True" />
                                    <asp:RequiredFieldValidator ID="rfvCNIC" runat="server" ControlToValidate="txtCNICNo"
                                        ErrorMessage="CNIC No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Country <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel48" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlCountry" runat="server">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry" InitialValue="-1" ValidationGroup="Save"
                                        ErrorMessage="Country is required." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">State/Province <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel53" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlState" runat="server"></asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvState" runat="server" ControlToValidate="ddlState" ValidationGroup="Save"
                                        ErrorMessage="State/Province is required." CssClass="error" Display="Dynamic" InitialValue="-1">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>

                        <td class="tdRight">City <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel49" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlCity" runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity" ValidationGroup="Save"
                                        ErrorMessage="City Name is required." CssClass="error" Display="Dynamic" InitialValue="-1">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Fax No.
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel52" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtFaxNo" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="rfvFaxNo" runat="server" TargetControlID="txtFaxNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>


                    </tr>

                    <tr>
                        <td class="tdRight">Phone No. 
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel50" runat="server">
                                <ContentTemplate>
                                    <div class="hide">
                                        <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <asp:TextBox ID="txtPhoneNo1" runat="server" MaxLength="4" Width="60px" placeholder="03xx"></asp:TextBox>
                                    - 
                                    <asp:TextBox ID="txtPhoneNo2" runat="server" MaxLength="7" Width="134px"></asp:TextBox>
                                    <%--<asp:RequiredFieldValidator ID="rfPhoneNo" runat="server" ControlToValidate="txtPhoneNo"
                                        ErrorMessage="Phone No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>--%>
                                    <%--   <asp:RequiredFieldValidator ID="rfPhoneNo1" runat="server" ControlToValidate="txtPhoneNo1"
                                        ErrorMessage="Phone No. field 1 is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>
                                    <asp:RequiredFieldValidator ID="rfPhoneNo2" runat="server" ControlToValidate="txtPhoneNo2"
                                        ErrorMessage="Phone No. field 2 is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>--%>
                                    <asp:FilteredTextBoxExtender ID="ftxtPNo1" runat="server" TargetControlID="txtPhoneNo1"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:FilteredTextBoxExtender ID="ftxtPNo2" runat="server" TargetControlID="txtPhoneNo2"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhoneNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Mobile No.
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel51" runat="server">
                                <ContentTemplate>
                                    <div class="hide">
                                        <asp:TextBox ID="txtMobileNo" runat="server" MaxLength="11" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <asp:TextBox ID="txtMobileNo1" runat="server" MaxLength="4" Width="60px" placeholder="03xx"></asp:TextBox>
                                    - 
                                    <asp:TextBox ID="txtMobileNo2" runat="server" MaxLength="7" Width="134px"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteMobile1" runat="server" TargetControlID="txtMobileNo1"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:FilteredTextBoxExtender ID="fteMobile2" runat="server" TargetControlID="txtMobileNo2"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                    <asp:FilteredTextBoxExtender ID="fteMobile" runat="server" TargetControlID="txtMobileNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>

                        <td class="tdRight">Country Code
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel54" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtCountryCode" runat="server" MaxLength="50"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Postal Code
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel55" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPostalCode" runat="server" MaxLength="10"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="rfvPostalCode" runat="server" TargetControlID="txtPostalCode"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>

                        <td class="tdRight">Supplier Group
                        </td>

                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel56" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="DropDownListBusinessNature" runat="server" Visible="false">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="DropDownListSupplierOverGroup" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Company URL
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel57" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtURL" runat="server" MaxLength="50"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>


                    </tr>

                    <tr>

                        <td class="tdRight">Primary Email <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel58" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ValidationGroup="Save"
                                        ErrorMessage="Email is required." CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator runat="server" ID="revtxtEmail" ValidationGroup="Save" ControlToValidate="txtEmail"
                                        ErrorMessage="Please add a valid email e.g. abc@123.com" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Validity Date<span class="error"> *</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel71" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="ValidityDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                        ReadOnly="false" autocomplete="off"></asp:TextBox>
                                    <asp:Image ID="ValidityDateImage" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ValidityDateCalender" CssClass="MyCalendar" runat="server"
                                        TargetControlID="ValidityDate" Format="dd/MM/yyyy" PopupButtonID="ValidityDateImage">
                                    </ajaxToolkit:CalendarExtender>
                                    <asp:RequiredFieldValidator ID="RequiredValidityDate" runat="server" ControlToValidate="ValidityDate" ValidationGroup="Save"
                                        ErrorMessage="Please select Validity Date" CssClass="error" Display="Dynamic"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>


                    </tr>
                    <tr>
                        <td class="tdRight">Secondary Email 
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel59" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSecondaryEmail" runat="server" TextMode="MultiLine" placeholder="Please use ';' (semicolon) to separate multiple addresses."></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <b>Please use ';' (semicolon) to separate
                                <br>
                                multiple addresses.</b>
                        </td>

                        <td class="tdRight">
                            <asp:Label ID="lblVersion" Text="Version" runat="server"></asp:Label>
                        </td>

                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel27" runat="server">
                                <ContentTemplate>
                                    <asp:Label ID="txtVersion" runat="server"> </asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>


                    </tr>
                    <tr>
                        <td class="tdRight">Active
                        </td>
                        <td class="tdLeft" colspan="3">
                            <asp:UpdatePanel ID="UpdatePanel67" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" Enabled="False" Checked="true" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr style="display: none;">
                        <td class="tdRight">
                            <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                            <span id="spnlblpassword" runat="server" class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel60" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" ValidationGroup="editmember" Height="28px"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">
                            <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password "></asp:Label>
                            <span id="spnconfirmpassword" runat="server" class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel61" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtConfirmPassword" TextMode="Password" runat="server" ValidationGroup="editmember" Height="28px"></asp:TextBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                </table>


            </asp:Panel>

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpe_FinancialInformation" runat="server" CollapseControlID="FinancialInformationHeader"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" Collapsed="false"
                ExpandControlID="FinancialInformationHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgFinancialInformation" TargetControlID="FinancialInformationBody">
            </asp:CollapsiblePanelExtender>

            <asp:Panel ID="FinancialInformationHeader" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgFinancialInformation" runat="server" ImageAlign="AbsMiddle" />
                    Financial Information
                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>

            <asp:Panel ID="FinancialInformationBody" runat="server" CssClass="tbl-content-cms">
                <br />
                <table class="tbl-content">

<%--                    <tr>
                        <td>
                            <br />
                            <br />
                        </td>
                    </tr>--%>

                    <tr>
                        <td class="tdRight">Company Type<span class="error"> *</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel69" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlVendorTypeID" runat="server">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rfvddlVendorTypeID" runat="server" ControlToValidate="ddlVendorTypeID" ValidationGroup="Save"
                                        ErrorMessage="Company Type is required." CssClass="error" InitialValue="-1" Display="Dynamic"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>

                        <td class="tdRight">Registration Status 
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel68" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlResgistrationStatusID" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight">National Tax No. <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel62" runat="server">
                                <ContentTemplate>
                                    <div class="hide">
                                        <asp:TextBox ID="txtNTRNo" runat="server" MaxLength="50" ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <asp:TextBox ID="txtNTRNo1" runat="server" MaxLength="12" Width="160px"></asp:TextBox>
                                    - 
                                    <asp:TextBox ID="txtNTRNo2" runat="server" MaxLength="1" Width="30px"></asp:TextBox>
                                    <%-- <asp:RequiredFieldValidator ID="rfvNTNo" runat="server" ControlToValidate="txtNTRNo"
                                        ErrorMessage="National Tax No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>--%>
                                    <asp:RequiredFieldValidator ID="rfvNTNo1" runat="server" ControlToValidate="txtNTRNo1"
                                        ErrorMessage="National Tax No. is required." CssClass="error" Display="Dynamic" ValidationGroup="Save">
                                    </asp:RequiredFieldValidator>
                                    <%--          <asp:FilteredTextBoxExtender ID="fteNTNo" runat="server" TargetControlID="txtNTRNo"
                                        FilterType="Numbers, Custom" ValidChars="1234567890-">
                                    </asp:FilteredTextBoxExtender>  --%>
                                    <%--         <asp:FilteredTextBoxExtender ID="fteNTNo1" runat="server" TargetControlID="txtNTRNo1"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>  
                                    <asp:FilteredTextBoxExtender ID="fteNTNo2" runat="server" TargetControlID="txtNTRNo2"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Sales Tax No.
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel63" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSalesTaxNo" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteSTNo" runat="server" TargetControlID="txtSalesTaxNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>
                    <tr>
                        <td class="tdRight">NTN Status
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlNTNStatus" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">STRN Status
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSTNStatus" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Tax Exempt Certificate No.
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel64" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTECertificateNo" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="fteCertificate" runat="server" TargetControlID="txtTECertificateNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Tax Exempt Expiry Date
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel65" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtTEExpiryDate" runat="server" MaxLength="10" SkinID="small-textbox"
                                        ReadOnly="false"></asp:TextBox>
                                    <asp:Image ID="imgTEExpiryDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <ajaxToolkit:CalendarExtender ID="ceTEExpiryDate" CssClass="MyCalendar" runat="server"
                                        TargetControlID="txtTEExpiryDate" Format="dd/MM/yyyy" PopupButtonID="imgTEExpiryDate">
                                    </ajaxToolkit:CalendarExtender>
                                    <%-- <asp:RegularExpressionValidator ID="revTEExpiryDate" runat="server" ValidationGroup="Save"
                                        ErrorMessage="Tax Exempt Expiry Date is required as dd/mm/yyyy." Display="Dynamic"
                                        ControlToValidate="txtTEExpiryDate" ValidationExpression="^(((0[1-9]|[12]\d|3[01])\/(0[13578]|1[02])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|[12]\d|30)\/(0[13456789]|1[012])\/((1[6-9]|[2-9]\d)\d{2}))|((0[1-9]|1\d|2[0-8])\/02\/((1[6-9]|[2-9]\d)\d{2}))|(29\/02\/((1[6-9]|[2-9]\d)(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00))))$">*</asp:RegularExpressionValidator>--%>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Tax Exempt
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel66" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkTaxExempt" runat="server" CssClass="checkbox" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Credit Term (Days)
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel70" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="CredittermList" runat="server">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

 <%--                   <tr>
                        <td>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                        </td>
                    </tr>--%>
                </table>

            </asp:Panel>

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeBankingDetails" runat="server" CollapseControlID="BankingInformationHeader"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" Collapsed="false"
                ExpandControlID="BankingInformationHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgBankingInformation" TargetControlID="BankingInformationBody">
            </asp:CollapsiblePanelExtender>

            <asp:Panel ID="BankingInformationHeader" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgBankingInformation" runat="server" ImageAlign="AbsMiddle" />
                    Banking Information
                                            <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>

            <asp:Panel ID="BankingInformationBody" runat="server" CssClass="tbl-content-cms">
                <br />
                <table class="tbl-content">

                    <%--            <tr>
                        <td>
                            <br />
                            <br />
                        </td>
                    </tr>--%>

                    <tr>
                        <td class="tdRight">Bank Name <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanelddlBank" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBank" runat="server">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rfvdllBank" runat="server" ControlToValidate="ddlBank" ValidationGroup="Save"
                                        ErrorMessage="Bank Name is required." CssClass="error" Display="Dynamic" InitialValue="-1">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Branch City <span class="error">*</span>
                        </td>
                        <td class="tdLeft">

                            <asp:UpdatePanel ID="UpdatePanel77" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBranchCity" runat="server">
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="rfvddlBranchCity" runat="server" ControlToValidate="ddlBranchCity" InitialValue="-1" ValidationGroup="Save"
                                        ErrorMessage="Branch City is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>

                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>


                    </tr>

                    <tr>
                        <td class="tdRight">Branch Code <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel73" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtBranchCode" runat="server">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvtxtBranchCode" runat="server" ControlToValidate="txtBranchCode" ValidationGroup="Save"
                                        ErrorMessage="Branch Code is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>

                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>

                        <td class="tdRight">Account Number <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel74" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtAccountNumber" runat="server" MaxLength="24">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvtxtAccountNumber" runat="server" ControlToValidate="txtAccountNumber" ValidationGroup="Save"
                                        ErrorMessage="Account Number is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>
                                    <asp:FilteredTextBoxExtender ID="fteAccountNumber" runat="server" TargetControlID="txtAccountNumber"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Branch Address <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel75" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtBranchAddress" TextMode="MultiLine" runat="server">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvtxtBranchAddress" runat="server" ControlToValidate="txtBranchAddress" ValidationGroup="Save"
                                        ErrorMessage="Branch Address is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td class="tdRight">Branch Tel. No. <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel76" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtBranchNo" runat="server">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvtxtBranchNo" runat="server" ControlToValidate="txtBranchNo" ValidationGroup="Save"
                                        ErrorMessage="Branch Tel. No. is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>

                                    <asp:FilteredTextBoxExtender ID="ftePhoneNum" runat="server" TargetControlID="txtBranchNo"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Branch Name <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel72" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtBranch_Name" runat="server">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvBranch" runat="server" ControlToValidate="txtBranch_Name" ValidationGroup="Save"
                                        ErrorMessage="Branch Name is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">IBAN <span class="error">*</span>
                        </td>
                        <td class="tdLeft">

                            <asp:UpdatePanel ID="UpdatePanel78" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtIBAN" Width="250px" runat="server" MaxLength="24">
                                    </asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfvIBAN" runat="server" ControlToValidate="txtIBAN" ValidationGroup="Save"
                                        ErrorMessage="IBAN is required." CssClass="error" Display="Dynamic">
                                    </asp:RequiredFieldValidator>

                                    <asp:RegularExpressionValidator runat="server" ID="reIBAN" ValidationGroup="Save"
                                        ErrorMessage="Special characters not allowed" Display="Dynamic"
                                        ControlToValidate="txtIBAN" ValidationExpression="[a-zA-Z0-9]+" />
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </td>
                    </tr>
                    <%--            <tr>
                        <td>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                        </td>
                    </tr>--%>
                </table>

            </asp:Panel>


            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeDistributorDetails" runat="server" CollapseControlID="DistributorDetailsHeader" Collapsed="true"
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
                <style>
                    #DivDistributorSearch {
                        position: relative !important;
                        left: 110px !important;
                        top: 0px !important;
                    }
                </style>
                <table class="tbl-content">
                    <tr>
                        <td style="padding-left: 228px;">
                            <asp:UpdatePanel ID="UpdatePanel79" runat="server">
                                <ContentTemplate>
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
                                    <div>
                                        <div id="DivDistributorSearch">
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>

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

                                <asp:TemplateField HeaderText="Distributor ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol">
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

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeAttachmentCheckList" runat="server" CollapseControlID="AttachmentCheckListHeader"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" Collapsed="false"
                ExpandControlID="AttachmentCheckListHeader" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgAttachmentCheckList" TargetControlID="AttachmentCheckListBody">
            </asp:CollapsiblePanelExtender>

            <asp:Panel ID="AttachmentCheckListHeader" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgAttachmentCheckList" runat="server" ImageAlign="AbsMiddle" />
                    Attachment <span class="error">*</span>
                    <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                </p>
            </asp:Panel>

            <asp:Panel ID="AttachmentCheckListBody" runat="server" CssClass="tbl-content-cms">
                <br />
                <asp:UpdatePanel ID="asdf" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvAttachmentDetail" runat="server" Width="100%" ShowFooter="True"
                            DataKeyNames="Supplier_Attachment_Id" AutoGenerateColumns="False" CssClass="Marginsetting">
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
                                        <%#Container.DataItem("Supplier_Attachment_Id")%>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Attachment Type">
                                    <FooterTemplate>
                                        <asp:DropDownList ID="ddlSupplierAttachmentTypeAdd" SkinID="WithOutJquery" runat="server" DataValueField="Supplier_Attachment_Type_Id"
                                            DataTextField="Supplier_Attachment_Type_Name" DataSource='<%#fillddlSupplierAttachmentTypes()%>' />
                                        <asp:RequiredFieldValidator ID="rfvAMRAttachmentTypeAdd" runat="server" EnableViewState="False"
                                            CssClass="error" EnableClientScript="False" ControlToValidate="ddlSupplierAttachmentTypeAdd"
                                            Display="Dynamic" ErrorMessage="Attachment Type is required." Enabled="False">*</asp:RequiredFieldValidator>
                                    </FooterTemplate>
                                    <ItemTemplate>
                                        <%#Container.DataItem("Supplier_Attachment_Type_Name")%>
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
                                        <asp:LinkButton ID="hlAttachmentView" runat="server" CommandArgument='<%# IIf(UserProfileInfo.GetProfile.CompanyID.ToString() = "1", System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "PSL\SupplierAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString(), System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath") & "HHL\SupplierAttachment/" & DataBinder.Eval(Container.DataItem, "Attachment").ToString())%>' OnClick="hlAttachmentView_Click">View</asp:LinkButton>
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

            <div class="clear">
            </div>

            <div style="display: none;">

                <asp:CollapsiblePanelExtender ID="cpeSupplierDetails" runat="server" CollapseControlID="SupplierDetailsHeader" Collapsed="false"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="SupplierDetailsHeader"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgBranch" TargetControlID="SupplierDetailsBody">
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
                                            <asp:TextBox ID="txtPhone" runat="server" Width="200px" MaxLength="15"></asp:TextBox>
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

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeSignatories" runat="server" CollapseControlID="pnlCollapsible_signatories" Collapsed="false"
                CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_signatories"
                ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgSignatories" TargetControlID="pnlSignatories">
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
                        <asp:UpdatePanel ID="updpnl_Signatories" runat="server">
                            <ContentTemplate>

                                <td class="tdRight" style="width: 240px">Prepared By
                                </td>
                                <td class="tdLeft" style="width: 20px">
                                    <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlPreparedBy" runat="server" EnableTheming="false"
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
                                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlApproved2By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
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
                                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="ddlApproved3By" runat="server" CssClass="DropDown" EnableTheming="false" Style="width: 200px !important" Visible="False">
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel9" runat="server">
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
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </tr>
                </table>

                <table width="100%" class="tbl-content-cms" border="0">

                    <tr>

                        <td class="tdRight" style="width: 240px">
                            <asp:Label ID="lblComment" runat="server" Text="Comment / Justification"></asp:Label>
                            <span class="error">*</span>
                            <asp:Label ID="lblCommentValidatorSign" runat="server" CssClass="error"></asp:Label>

                        </td>
                        <td class="tdLeft" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel30" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSendingReason" runat="server" MaxLength="1000" TextMode="MultiLine" Width="600px"
                                        Rows="1"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvSendingReason" runat="server" ControlToValidate="txtSendingReason"
                                        SetFocusOnError="true" ValidationGroup="Save" ErrorMessage="Comments / Justification is required"> </asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td align="center" colspan="2">
                            <asp:UpdatePanel ID="UpdatePanel36" runat="server">
                                <ContentTemplate>
                                    <div id="Display" runat="server" style="display: inline-block">
                                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset" CausesValidation="false"></asp:Button>
                                        <asp:Button ID="btnSaveasDraft" AccessKey="D" runat="server" ValidationGroup="Save" Text="Save as Draft" CssClass="button" OnClick="btnSaveasDraft_Click" OnClientClick="scrollOnErrors()"></asp:Button>
                                        <asp:Button ID="btnSave" AccessKey="S" runat="server" ValidationGroup="Save" Text="Submit" CssClass="button" OnClick="btnSave_Click" OnClientClick="scrollOnErrors()"></asp:Button>
                                    </div>
                                    <div id="DisplayApprovalButtons" runat="server" style="display: inline-block">
                                        <asp:Button ID="btnRevision" runat="server" CssClass="button" Visible="false" CausesValidation="true" Text="Revise Supplier" ValidationGroup="Save" OnClick="btnRevision_Click" OnClientClick="checkDirtyData()" />
                                        <asp:Button ID="btnApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" Text="Approve" OnClientClick="SelectedApprovalSequence('Approve')" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnDisApproved" runat="server" CssClass="button" CausesValidation="true" Visible="false" Text="Disapprove" OnClientClick="return SelectedApprovalSequence('Disapprove');" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnSentBack" runat="server" CssClass="button" CausesValidation="false" Visible="false" Text="Send Back To Initiator" OnClientClick="SelectedApprovalSequence('Send Back To Initiator')" ValidationGroup="Save" OnClick="btnSave_Click"></asp:Button>
                                        <asp:Button ID="btnDisable" runat="server" CssClass="button" CausesValidation="false" Visible="false" Text="Deactivate Supplier" OnClientClick="return ConfirmationSupplierActivation();" ValidationGroup="Save" OnClick="btnDisable_Click"></asp:Button>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight"></td>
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

            <div class="clear">
            </div>

            <asp:CollapsiblePanelExtender ID="cpeApprovals" runat="server" CollapseControlID="pnlCollapsible_Approvals"
                Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                ExpandControlID="pnlCollapsible_Approvals" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                ImageControlID="imgApprovals" TargetControlID="pnlApprovals">
            </asp:CollapsiblePanelExtender>
            <asp:Panel ID="pnlCollapsible_Approvals" runat="server" CssClass="collapsible-header">
                <p class="p" style="cursor: pointer;">
                    <asp:Image ID="imgApprovals" runat="server" ImageAlign="AbsMiddle" />
                    Routing
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                </p>
            </asp:Panel>
            <asp:Panel ID="pnlApprovals" runat="server">

                <asp:UpdatePanel ID="UpdatePanel32" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="gvForwardSummary" runat="server" Width="100%" AutoGenerateSelectButton="false"
                            AutoGenerateColumns="false" ShowFooter="false" SkinID="WithOutPaging">
                            <Columns>
                                <asp:BoundField DataField="User_ID" HeaderText="Sent By"></asp:BoundField>
                                <asp:BoundField DataField="Sent_To" HeaderText="Sent To"></asp:BoundField>
                                <asp:BoundField HtmlEncode="False" DataFormatString="{0:dd/MM/yyyy hh:mm:ss}" DataField="Sent_Date" HeaderText="Sent Date"></asp:BoundField>
                                <asp:BoundField DataField="Sent_Comments" HeaderText="Comment" ControlStyle-CssClass="Charactor"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                        </br>
                                            </br>
                                            </br>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">

        var data = '';
        $(function () {
            data = $('form').serialize();

            //splitPhoneNumber();
            //splitMobileNumber();
        });

        function SelectedDistributorCode(source, eventArgs) {
            var evalue = eventArgs.get_value();
            var DepCode = document.getElementById('<%=hdnDistributorSearch.ClientID%>');
            DepCode.value = evalue;

            var name = source._element.value.split(' | ');
            $("#hdnDistributorSearch").val(name[0].trim());
            DepCode.value = name[0].trim();
            console.log(DepCode);
            source._element.value = name[1].trim();
        }

        function SelectedApprovalSequence(selected) {


            $("#<%=txtApprovals.ClientID%>").val(selected);
            if (selected == 'Disapprove') {
                return confirm('Are you sure you want to disapprove supplier?');
            }
        }
        function scrollOnErrors() {
            setTimeout(function () {
                if ($('.error:visible:not(:contains("*"))').length > 1) {
                    let loc = $('.error:visible:not(:contains("*"))').first().offset().top;
                    $("html, body").animate({ scrollTop: loc - 30 }, 1000);
                }
            }, 500)
        }
        function ConfirmationSupplierActivation() {
            return confirm('Are you sure you want to <%=btnDisable.Text%>?');
        }
        function checkDirtyData() {
            if ($('form').serialize() == data) {
                alert('There are no changes done. You cannot proceed with revision!');
                returnToPreviousPage();
                return false;
            } else {
                scrollOnErrors();
            }
        }
        function returnToPreviousPage(e) {
            e = e || window.event;
            // validation code

            // if invalid
            if (e.preventDefault) {
                e.preventDefault();
            } else {
                e.returnValue = false;
            }
        }
        //this is method to validate the phone number for both fields
        function phoneNumberCustomValidator(source, args) {
            if (document.getElementById("<%=txtPhoneNo1.ClientID%>").value == "" ||
            document.getElementById("<%=txtPhoneNo2.ClientID%>").value == "") {
                args.IsValid = false;
            }
            else {
                args.IsValid = true;
            }
        }
        <%--$(document).on('change', $("#<%=txtPhoneNo1.ClientID%>"), function () {
            makePhoneNumber();
        })
        $(document).on('change', $("#<%=txtPhoneNo2.ClientID%>"), function () {
            makePhoneNumber();
        })
        $(document).on('change', $("#<%=txtMobileNo1.ClientID%>"), function () {
            makeMobNumber();
        })
        $(document).on('change', $("#<%=txtMobileNo2.ClientID%>"), function () {
            makeMobNumber();
        })
        function makePhoneNumber() {
            let phonePart1 = $("#<%=txtPhoneNo1.ClientID%>").val().trim();
            let phonePart2 = $("#<%=txtPhoneNo2.ClientID%>").val().trim();
            if (phonePart1 != '') {
                $("#<%=txtPhoneNo.ClientID%>").val(phonePart1 + phonePart2);
            } else {
                $("#<%=txtPhoneNo.ClientID%>").val('');
            }
        }
        function makeMobNumber() {
            let phonePart1 = $("#<%=txtMobileNo1.ClientID%>").val().trim();
            let phonePart2 = $("#<%=txtMobileNo2.ClientID%>").val().trim();
            if (phonePart1 != '') {
            $("#<%=txtMobileNo.ClientID%>").val(phonePart1 + phonePart2);
            } else {
                $("#<%=txtMobileNo.ClientID%>").val('');
            }
        }

        function splitPhoneNumber() {
            let phoneNumber = $("#<%=txtPhoneNo.ClientID%>").val().trim();
            if (phoneNumber.length > 0) {
                if (phoneNumber.length > 4) {
                    $("#<%=txtPhoneNo1.ClientID%>").val(phoneNumber.substring(0, 4))
                    $("#<%=txtPhoneNo2.ClientID%>").val(phoneNumber.substring(4, phoneNumber.length))
                } else {
                    $("#<%=txtPhoneNo1.ClientID%>").val(phoneNumber)
                }
            }
        }
        function splitMobileNumber() {
            let phoneNumber = $("#<%=txtMobileNo.ClientID%>").val().trim();
            if (phoneNumber.length > 0) {
                if (phoneNumber.length > 4) {
                    $("#<%=txtMobileNo1.ClientID%>").val(phoneNumber.substring(0, 4))
                    $("#<%=txtMobileNo2.ClientID%>").val(phoneNumber.substring(4, phoneNumber.length))
                } else {
                    $("#<%=txtMobileNo1.ClientID%>").val(phoneNumber)
                }
            }
        }--%>
    </script>


</asp:Content>
