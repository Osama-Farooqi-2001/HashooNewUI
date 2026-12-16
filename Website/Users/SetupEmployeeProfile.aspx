<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupEmployeeProfile.aspx.cs" Inherits="Users_SetupEmployeeProfile" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="hashoo-container">
        <div class="row hashoo-mb-3">
            <div class="col-12">
                <h4 class="hashoo-page-title">Setup Employee Profile</h4>
                <p class="hashoo-page-subtitle">Fields marked with <span class="hashoo-text-danger">*</span> are mandatory</p>
            </div>
        </div>

        <asp:UpdatePanel ID="updtMeasurment" runat="server">
            <ContentTemplate>
                <div class="hashoo-card">
                    <div class="hashoo-card-body">
                        <div class="hashoo-text-center hashoo-mb-3">
                            <asp:Label ID="lblError" runat="server" CssClass="hashoo-text-danger"></asp:Label>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmployeeID.ClientID %>">Employee ID <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtEmployeeID" runat="server" SkinID="small-textboxNumeric" MaxLength="6" TabIndex="1"
                                    CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter employee ID"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID"
                                    ErrorMessage="Employee ID is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtEmployeeID"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlDesignation.ClientID %>">Designation <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlDesignation" runat="server" TabIndex="2" EnableTheming="false"
                                    CssClass="hashoo-form-control"
                                    OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                                <asp:HiddenField ID="hdnFCode" runat="server" />
                                <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="ddlDesignation"
                                    ErrorMessage="Designation is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFirstName.ClientID %>">First Name <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" TabIndex="3"
                                    CssClass="hashoo-form-control" placeholder="Enter first name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvSupplierName" runat="server" ControlToValidate="txtFirstName"
                                    ErrorMessage="Employee First Name is required." CssClass="hashoo-validation-error" Display="Dynamic"
                                    EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= ddlProperty.ClientID %>">Own Property <span class="hashoo-text-danger">*</span></label>
                                <asp:DropDownList ID="ddlProperty" runat="server" TabIndex="8" EnableTheming="false"
                                    CssClass="hashoo-form-control">
                                    <asp:ListItem Value="0" Text="-- Select --" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvProperty" runat="server" ControlToValidate="ddlProperty"
                                    InitialValue="0" ErrorMessage="Property is required." CssClass="hashoo-validation-error" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                        </div>

                        <div class="emp-unused-fields" aria-hidden="true">
                            <asp:Label ID="lbllevel" runat="server" Text="Level" Visible="true"></asp:Label>
                            <asp:DropDownList ID="ddlGroupLevel" runat="server" TabIndex="4" EnableTheming="false" Visible="true">
                            </asp:DropDownList>
                            <asp:Label ID="lblgrade" runat="server" Text="Grade" Visible="true"></asp:Label>
                            <asp:DropDownList ID="ddlGrade" runat="server" TabIndex="6" EnableTheming="false" Visible="true">
                            </asp:DropDownList>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMiddleName.ClientID %>">Middle Name</label>
                                <asp:TextBox ID="txtMiddleName" runat="server" MaxLength="50" TabIndex="5"
                                    CssClass="hashoo-form-control" placeholder="Enter middle name"></asp:TextBox>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtDepartment.ClientID %>">Department <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtDepartment" runat="server" MaxLength="50" TabIndex="10"
                                    CssClass="hashoo-form-control" placeholder="Enter department"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvBranchCode" runat="server" ControlToValidate="txtDepartment"
                                    ErrorMessage="Department is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="aceBranch" runat="server" ServiceMethod="GetDepartmentList"
                                    TargetControlID="txtDepartment" CompletionListElementID="Div2" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedDeptCode">
                                </asp:AutoCompleteExtender>
                                <div id="Div2"></div>
                                <asp:HiddenField ID="hdnDepartmentCode" runat="server" />
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtLastName.ClientID %>">Last Name <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtLastName" runat="server" MaxLength="50" TabIndex="7"
                                    CssClass="hashoo-form-control" placeholder="Enter last name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
                                    ErrorMessage="Employee Last Name is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtFatherName.ClientID %>">Father Name</label>
                                <asp:TextBox ID="txtFatherName" runat="server" MaxLength="50" TabIndex="9"
                                    CssClass="hashoo-form-control" placeholder="Enter father name"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmpID.ClientID %>">Supervisor ID <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtEmpID" runat="server" SkinID="small-textboxNumeric" MaxLength="50" TabIndex="11"
                                    CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter supervisor ID"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmpID"
                                    ErrorMessage="Supervisor ID is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetSupervisorList"
                                    TargetControlID="txtEmpID" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSuperVisorID">
                                </asp:AutoCompleteExtender>
                                <div id="Div3"></div>
                            </div>
                            <div class="col-md-6">
                                <asp:Label ID="lblSupNam" runat="server" Text="Supervisor Name" CssClass="hashoo-form-label"></asp:Label>
                                <asp:TextBox ID="txtSupNam" runat="server" ReadOnly="true" TabIndex="12"
                                    CssClass="hashoo-form-control readonly" placeholder="Supervisor name"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtOptionalSupervisorId.ClientID %>">Secondary Supervisor ID</label>
                                <asp:TextBox ID="txtOptionalSupervisorId" runat="server" SkinID="small-textboxNumeric" MaxLength="50" TabIndex="11"
                                    CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter secondary supervisor ID"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="aceOptionalSupervisorId" runat="server" ServiceMethod="GetOptionalSupervisorList"
                                    TargetControlID="txtOptionalSupervisorId" CompletionListElementID="DivOptionalSupervisorId" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOptionalSuperVisorID">
                                </asp:AutoCompleteExtender>
                                <div id="DivOptionalSupervisorId"></div>
                            </div>
                            <div class="col-md-6">
                                <asp:Label ID="lblOptionalSupNam" runat="server" Text="Secondary Supervisor Name" CssClass="hashoo-form-label"></asp:Label>
                                <asp:TextBox ID="txtOptionalSupNam" runat="server" ReadOnly="true" TabIndex="12"
                                    CssClass="hashoo-form-control readonly" placeholder="Secondary supervisor name"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress1.ClientID %>">Address 1 <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtAddress1" runat="server" MaxLength="150" TabIndex="13"
                                    CssClass="hashoo-form-control" placeholder="Enter address 1"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvAddress1" runat="server" ControlToValidate="txtAddress1"
                                    ErrorMessage="Address1 is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtAddress2.ClientID %>">Address 2</label>
                                <asp:TextBox ID="txtAddress2" runat="server" MaxLength="150" TabIndex="14"
                                    CssClass="hashoo-form-control" placeholder="Enter address 2"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCity.ClientID %>">City <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtCity" runat="server" MaxLength="50" TabIndex="15"
                                    CssClass="hashoo-form-control" placeholder="Enter city"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity"
                                    ErrorMessage="City Name is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtPhoneNo.ClientID %>">Phone No.</label>
                                <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50" TabIndex="16"
                                    CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter phone number"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftePhoneNo" runat="server" TargetControlID="txtPhoneNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtMobileNo.ClientID %>">Mobile No. <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtMobileNo" runat="server" MaxLength="11" TabIndex="17"
                                    CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter mobile number"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvMobileNo" runat="server" ControlToValidate="txtMobileNo"
                                    ErrorMessage="Mobile No. is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True">
                                </asp:RequiredFieldValidator>
                                <asp:FilteredTextBoxExtender ID="fteMobileNo" runat="server" TargetControlID="txtMobileNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtCatalogueProperty.ClientID %>">Catalogue Property <span class="hashoo-text-danger">*</span></label>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtCatalogueProperty" runat="server" CssClass="hashoo-form-control"
                                            Height="100px" placeholder="Select catalogue property"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCatalogueProperty"
                                            ErrorMessage="Catalogue Property is required." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                                        <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                            <asp:CheckBoxList ID="cblCatalogProperty" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" onclick="OnclickCatalogproperty(this)">
                                            </asp:CheckBoxList>
                                        </asp:Panel>
                                        <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCatalogueProperty"
                                            PopupControlID="PnlCust" Position="Bottom">
                                        </asp:PopupControlExtender>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <label class="hashoo-form-label" for="<%= txtEmail.ClientID %>">Email <span class="hashoo-text-danger">*</span></label>
                                <asp:TextBox ID="txtEmail" runat="server" MaxLength="50" TabIndex="19"
                                    CssClass="hashoo-form-control" placeholder="Enter email"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                                    ErrorMessage="Email is required in correct format." CssClass="hashoo-validation-error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator runat="server" ID="revtxtEmail" ControlToValidate="txtEmail"
                                    CssClass="hashoo-validation-error" Display="Dynamic"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                            </div>
                            <div class="col-md-6">
                                <label class="hashoo-form-label">&nbsp;</label>
                                <div class="emp-switch-row">
                                    <div class="emp-switch">
                                        <asp:CheckBox ID="chkActive" runat="server" Checked="true" TabIndex="18" />
                                        <label for="<%= chkActive.ClientID %>">Profile Active</label>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="row hashoo-mb-4">
                            <div class="col-md-6">
                                <div class="emp-switch">
                                    <asp:CheckBox ID="chkLockedOut" runat="server" TabIndex="20" />
                                    <asp:Label ID="lblLock" runat="server" Text="Account Locked" AssociatedControlID="chkLockedOut"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="emp-switch">
                                    <asp:CheckBox ID="chkhod" runat="server" TabIndex="20" />
                                    <asp:Label ID="lblhod" runat="server" Text="Head of Department" AssociatedControlID="chkhod"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div id="HideOnReadOnly" runat="server">
                            <div class="hashoo-text-center hashoo-mb-3">
                                <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="hashoo-btn hashoo-btn-primary"
                                    OnClick="btnSave_Click" TabIndex="21"></asp:Button>
                                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="hashoo-btn hashoo-btn-secondary" Text="Reset"
                                    CausesValidation="false" OnClick="btnReset_Click" TabIndex="22"></asp:Button>
                            </div>

                            <div id="dvCepEmployeeDetail" runat="server">
                                <asp:CollapsiblePanelExtender ID="cepEmployeeDetail" runat="server"
                                    CollapseControlID="pnlCollapsible_EmployeeDetail" Collapsed="True"
                                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True"
                                    ExpandControlID="pnlCollapsible_EmployeeDetail"
                                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png"
                                    ImageControlID="imgIs" TargetControlID="pnlItemServiceDetails">
                                </asp:CollapsiblePanelExtender>

                                <asp:Panel ID="pnlCollapsible_EmployeeDetail" runat="server" CssClass="emp-collapsible-header">
                                    <asp:Image ID="imgIs" runat="server" ImageAlign="AbsMiddle" />
                                    <span>View / Search Employees</span>
                                </asp:Panel>

                                <asp:Panel ID="pnlItemServiceDetails" runat="server">
                                    <div class="row hashoo-mb-4">
                                        <div class="col-md-6">
                                            <asp:Label ID="lblEmployeeId" runat="server" Text="Employee ID" CssClass="hashoo-form-label"></asp:Label>
                                            <asp:TextBox ID="txtFind" runat="server" SkinID="small-textboxNumeric" TabIndex="23"
                                                CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter employee ID"></asp:TextBox>
                                            <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtFind"
                                                FilterType="Numbers">
                                            </asp:FilteredTextBoxExtender>
                                        </div>
                                        <div class="col-md-6">
                                            <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name" CssClass="hashoo-form-label"></asp:Label>
                                            <asp:TextBox ID="txtEmployeeName" runat="server" TabIndex="24"
                                                CssClass="hashoo-form-control" placeholder="Enter employee name"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row hashoo-mb-4">
                                        <div class="col-md-6">
                                            <label class="hashoo-form-label" for="<%= txtUsername.ClientID %>">User ID</label>
                                            <asp:TextBox ID="txtUsername" runat="server" TabIndex="25"
                                                CssClass="hashoo-form-control" placeholder="Enter user ID"></asp:TextBox>
                                        </div>
                                        <div class="col-md-6">
                                            <label class="hashoo-form-label" for="<%= txtUserEmail.ClientID %>">Email</label>
                                            <asp:TextBox ID="txtUserEmail" runat="server" TabIndex="26"
                                                CssClass="hashoo-form-control" placeholder="Enter email"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row hashoo-mb-4">
                                        <div class="col-md-6">
                                            <label class="hashoo-form-label" for="<%= txtSupervisorID.ClientID %>">Supervisor ID</label>
                                            <asp:TextBox ID="txtSupervisorID" Text="0" runat="server" TabIndex="27"
                                                CssClass="hashoo-form-control emp-numeric-input" placeholder="Enter supervisor ID"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row hashoo-mb-4">
                                        <div class="col-12 text-center">
                                            <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="hashoo-btn hashoo-btn-primary"
                                                Text="View" OnClick="btnFind_Click" ValidationGroup="find" TabIndex="27"></asp:Button>
                                        </div>
                                    </div>

                                    <div class="hashoo-table-wrapper emp-grid-wrap">
                                        <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" DataKeyNames="Employee_ID"
                                            AutoGenerateSelectButton="true" AutoGenerateColumns="False" EmptyDataText="No Data Found!"
                                            CssClass="hashoo-table table table-hover emp-grid" EnableTheming="false"
                                            OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="100%" GridLines="None">
                                            <HeaderStyle BackColor="#495057" ForeColor="White" Font-Bold="true" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#FFFFFF" ForeColor="#212529" HorizontalAlign="Center" />
                                            <AlternatingRowStyle BackColor="#F8F9FA" ForeColor="#212529" HorizontalAlign="Center" />
                                            <Columns>
                                                <asp:BoundField HeaderText="Employee ID" DataField="Employee_ID" />
                                                <asp:BoundField HeaderText="First Name" DataField="First_Name" />
                                                <asp:BoundField HeaderText="Middle Name" DataField="Middle_Name" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Last Name" DataField="Last_Name" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Father Name" DataField="Father_Name" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="FCode" DataField="F_Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Designation" DataField="Designation" NullDisplayText=" " HtmlEncode="false" />
                                                <asp:BoundField DataField="Branch_Id" HeaderText="Branch_Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                                <asp:BoundField HeaderText="Property" DataField="Branch_Name" NullDisplayText=" " />
                                                <asp:BoundField DataField="Department_Id" HeaderText="Department_Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                                                <asp:BoundField HeaderText="Department" DataField="Department_Name" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Supervisor ID" DataField="Root_Employee_ID" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Supervisor Name" DataField="Supervisor" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Secondary Supervisor ID" DataField="Second_Root_Employee_Id" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Secondary Supervisor Name" DataField="SecondSupervisor" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Address 1" DataField="Address1" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Address 2" DataField="Address2" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="City" DataField="City" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Phone No." DataField="Phone_No" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" />
                                                <asp:BoundField HeaderText="Email" DataField="Email" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Created By" DataField="Created_By_ID" />
                                                <asp:BoundField HeaderText="Created Date" DataField="Created_Date" NullDisplayText=" " DataFormatString="{0:dd/MM/yyyy}" />
                                                <asp:BoundField HeaderText="Modified By" DataField="Modified_By_ID" />
                                                <asp:BoundField HeaderText="Modified Date" DataField="Modified_Date" DataFormatString="{0:dd/MM/yyyy}" />
                                                <asp:BoundField HeaderText="Account Locked " DataField="IsLockedOut" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Profile Active" DataField="IsActive" NullDisplayText=" " />
                                                <asp:BoundField HeaderText="Head of Department" DataField="Is_HOD" NullDisplayText=" " />
                                            </Columns>
                                        </asp:GridView>
                                    </div>

                                    <div class="hashoo-text-center" style="margin-top: 20px;">
                                        <asp:Button ID="btnFirst" runat="server" CausesValidation="false" Text="First" CommandName="First"
                                            OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                                        <asp:Button ID="btnPrevious" runat="server" CausesValidation="false" Text="Previous" CommandName="Previous"
                                            OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                                        <asp:Button ID="btnNext" runat="server" CausesValidation="false" Text="Next" CommandName="Next"
                                            OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                                        <asp:Button ID="btnLast" runat="server" CausesValidation="false" Text="Last" CommandName="Last"
                                            OnCommand="ChangePage" Visible="False" CssClass="hashoo-btn hashoo-btn-secondary" />
                                        <div style="margin-top: 12px;">
                                            <asp:Label ID="lblPageText1" runat="server" Visible="False" Text="Page"></asp:Label>
                                            <asp:Label ID="lblCurrentPage" runat="server" Visible="False"></asp:Label>
                                            <asp:Label ID="lblPageText2" runat="server" Visible="False" Text="of"></asp:Label>
                                            <asp:Label ID="lbltotalPages" runat="server" Visible="False"></asp:Label>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <style type="text/css">
        .hashoo-card label.hashoo-form-label::before,
        .hashoo-card label.hashoo-form-label::after {
            content: none !important;
        }

        /* Hide unused Level/Grade fields (kept for code-behind binding) */
        .emp-unused-fields {
            display: none !important;
            visibility: hidden !important;
            height: 0 !important;
            width: 0 !important;
            overflow: hidden !important;
            position: absolute !important;
            left: -9999px !important;
        }

        /* Remove Chosen theme duplicates under hashoo dropdowns */
        .hashoo-card .chzn-container,
        .hashoo-card select.chzn-select + .chzn-container,
        .hashoo-container .chzn-container {
            display: none !important;
        }

        html body form .hashoo-card select.hashoo-form-control {
            display: block !important;
            width: 100% !important;
            appearance: auto !important;
            -webkit-appearance: menulist !important;
            -moz-appearance: menulist !important;
        }

        html body form .hashoo-card input.hashoo-form-control::placeholder,
        html body form .hashoo-card textarea.hashoo-form-control::placeholder {
            color: #6c757d !important;
            font-style: normal !important;
            opacity: 1 !important;
        }

        html body form .hashoo-card input.emp-numeric-input,
        html body form .hashoo-card input.emp-numeric-input.textBoxRightSmall1 {
            text-align: left !important;
            direction: ltr !important;
        }

        .emp-switch-row,
        .emp-switch {
            display: flex !important;
            align-items: center !important;
            gap: 12px !important;
            min-height: 32px !important;
        }

        .emp-switch > span,
        .emp-switch > span[id*="chk"] {
            display: inline-flex !important;
            align-items: center !important;
            margin: 0 !important;
            padding: 0 !important;
            border: none !important;
            background: none !important;
        }

        .emp-switch span > label {
            display: none !important;
        }

        html body form .hashoo-card .emp-switch input[type="checkbox"] {
            -webkit-appearance: none !important;
            -moz-appearance: none !important;
            appearance: none !important;
            width: 48px !important;
            min-width: 48px !important;
            height: 26px !important;
            margin: 0 !important;
            border: 2px solid #d5dbe1 !important;
            border-radius: 13px !important;
            background-color: #e9ecef !important;
            background-image: none !important;
            position: relative !important;
            display: inline-block !important;
            cursor: pointer !important;
            outline: none !important;
            transition: background-color 0.35s ease, border-color 0.35s ease !important;
        }

        html body form .hashoo-card .emp-switch input[type="checkbox"]::before {
            content: "" !important;
            position: absolute !important;
            top: 2px !important;
            left: 2px !important;
            width: 18px !important;
            height: 18px !important;
            border-radius: 50% !important;
            background: #ffffff !important;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.22) !important;
            transition: transform 0.35s ease !important;
        }

        html body form .hashoo-card .emp-switch input[type="checkbox"]:checked {
            background-color: #28a745 !important;
            border-color: #28a745 !important;
        }

        html body form .hashoo-card .emp-switch input[id$="chkLockedOut"]:checked,
        html body form .hashoo-card .emp-switch input[id$="chkhod"]:checked {
            background-color: #007bff !important;
            border-color: #007bff !important;
        }

        html body form .hashoo-card .emp-switch input[type="checkbox"]:checked::before {
            transform: translateX(22px) !important;
        }

        html body form .hashoo-card .emp-switch > label,
        html body form .hashoo-card .emp-switch > span + label {
            display: inline-block !important;
            margin: 0 !important;
            font-size: 16px !important;
            font-weight: 700 !important;
            color: #212529 !important;
            cursor: pointer !important;
        }

        .emp-collapsible-header {
            display: flex !important;
            align-items: center !important;
            gap: 8px !important;
            cursor: pointer !important;
            font-size: 16px !important;
            font-weight: 600 !important;
            color: #495057 !important;
            margin: 20px 0 16px !important;
            padding-bottom: 8px !important;
            border-bottom: 1px dashed #ced4da !important;
        }

        .emp-grid-wrap,
        html body form .hashoo-table-wrapper.emp-grid-wrap {
            width: 100% !important;
            max-width: 100% !important;
            overflow-x: auto !important;
            overflow-y: visible !important;
            max-height: none !important;
            box-sizing: border-box !important;
        }

        html body form table.emp-grid,
        html body form table.hashoo-table.emp-grid {
            width: 100% !important;
            max-width: 100% !important;
            table-layout: auto !important;
            border-collapse: collapse !important;
            margin-bottom: 0 !important;
        }

        html body form table.emp-grid th {
            background: #495057 !important;
            color: #ffffff !important;
            font-size: 13px !important;
            font-weight: 600 !important;
            text-align: center !important;
            padding: 10px 6px !important;
            border: none !important;
            white-space: nowrap !important;
        }

        html body form table.emp-grid td {
            text-align: center !important;
            vertical-align: middle !important;
            padding: 10px 6px !important;
            font-size: 13px !important;
            color: #212529 !important;
            border: none !important;
            border-bottom: 1px solid #e9ecef !important;
            white-space: nowrap !important;
        }

        html body form table.emp-grid tr:nth-child(even) td {
            background-color: #f8f9fa !important;
        }

        html body form table.emp-grid .hiddencol {
            display: none !important;
        }

        .PnlDesignBranches {
            max-height: 220px !important;
            overflow-y: auto !important;
            background: #fff !important;
            border: 1px solid #ced4da !important;
            border-radius: 6px !important;
            padding: 8px 12px !important;
            box-shadow: 0 0.15rem 1rem rgba(58, 59, 69, 0.15) !important;
        }
    </style>

    <script type="text/jscript">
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

        function SelectedSuperVisorID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtSupNam.ClientID%>").val(name[1].trim())

        }

        function SelectedOptionalSuperVisorID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtOptionalSupNam.ClientID%>").val(name[1].trim())

        }

        function OnclickCatalogproperty(s, e) {
            var checked_checkboxes = $("[id*=cblCatalogProperty] input:checked");
            var PropertyName = "";
            checked_checkboxes.each(function () {

                var text = $(this).closest("td").find("label").html();
                PropertyName += text + ',';

            });
            $("#<%=txtCatalogueProperty.ClientID%>").val(PropertyName)

            return false;


        }

    </script>
</asp:Content>
