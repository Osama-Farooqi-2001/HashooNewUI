<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupEmployeeProfile.aspx.cs" Inherits="Users_SetupEmployeeProfile" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>
                    Setup Employee Profile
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
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td class="tdRight">Employee ID <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmployeeID" runat="server" SkinID="small-textboxNumeric"
                            MaxLength="6" TabIndex="1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmployeeID" runat="server" ControlToValidate="txtEmployeeID"
                            ErrorMessage="Employee ID is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtEmployeeID"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>

                    <td class="tdRight">Designation <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlDesignation" runat="server" TabIndex="2" OnSelectedIndexChanged="ddlDesignation_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:HiddenField ID="hdnFCode" runat="server" />
                        <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="ddlDesignation"
                            ErrorMessage="Designation is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">First Name <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" TabIndex="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSupplierName" runat="server" ControlToValidate="txtFirstName"
                            ErrorMessage="Employee First Name is required." CssClass="error" Display="Dynamic"
                            EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Own Property<span class="error"> *</span></td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlProperty" runat="server" TabIndex="8">
                        </asp:DropDownList>
                        <asp:ListItem Value="0" Text="-- Select --" Selected="True"></asp:ListItem>
                        <asp:RequiredFieldValidator ID="rfvProperty" runat="server" ControlToValidate="ddlProperty"
                            InitialValue="0" ErrorMessage="Property is required." CssClass="error" EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight" style="display: none;">
                        <asp:Label ID="lbllevel" runat="server" Text="Level &nbsp;&nbsp;" Visible="true"> </asp:Label></td>


                    <td class="tdLeft" style="display: none;">
                        <asp:DropDownList ID="ddlGroupLevel" runat="server" TabIndex="4" Visible="true">
                        </asp:DropDownList>

                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Middle Name &nbsp;</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtMiddleName" runat="server" MaxLength="50" TabIndex="5"></asp:TextBox>
                    </td>

                    <td class="tdRight">Department <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDepartment" runat="server" MaxLength="50" TabIndex="10"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBranchCode" runat="server" ControlToValidate="txtDepartment"
                            ErrorMessage="Department is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:AutoCompleteExtender ID="aceBranch" runat="server" ServiceMethod="GetDepartmentList"
                            TargetControlID="txtDepartment" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedDeptCode">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>

                    <td class="tdRight" style="display: none;">
                        <asp:Label ID="lblgrade" runat="server" Text="Grade &nbsp;&nbsp;" Visible="true"> </asp:Label>
                    </td>

                    <td class="tdLeft" style="display: none;">
                        <asp:DropDownList ID="ddlGrade" runat="server" TabIndex="6" Visible="true">
                        </asp:DropDownList>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Last Name <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtLastName" runat="server" MaxLength="50" TabIndex="7"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLastName" runat="server" ControlToValidate="txtLastName"
                            ErrorMessage="Employee Last Name is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Father Name &nbsp;</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFatherName" runat="server" MaxLength="50" TabIndex="9"></asp:TextBox>

                    </td>

                    <td>
                        <asp:HiddenField ID="hdnDepartmentCode" runat="server" />
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Supervisor ID <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmpID" runat="server" SkinID="small-textboxNumeric" MaxLength="50" TabIndex="11"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmpID"
                            ErrorMessage="Supervisor ID is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetSupervisorList"
                            TargetControlID="txtEmpID" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedSuperVisorID">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblSupNam" runat="server" Text="Supervisor Name"> </asp:Label></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtSupNam" runat="server" ReadOnly="true" TabIndex="12"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Secondary Supervisor ID </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtOptionalSupervisorId" runat="server" SkinID="small-textboxNumeric" MaxLength="50" TabIndex="11"></asp:TextBox>

                        <asp:AutoCompleteExtender ID="aceOptionalSupervisorId" runat="server" ServiceMethod="GetOptionalSupervisorList"
                            TargetControlID="txtOptionalSupervisorId" CompletionListElementID="DivOptionalSupervisorId" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedOptionalSuperVisorID">
                        </asp:AutoCompleteExtender>
                        <div id="DivOptionalSupervisorId">
                        </div>
                    </td>

                    <td class="tdRight">
                        <asp:Label ID="lblOptionalSupNam" runat="server" Text="Secondary Supervisor Name"> </asp:Label></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtOptionalSupNam" runat="server" ReadOnly="true" TabIndex="12"></asp:TextBox>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight">Address 1 <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress1" runat="server" MaxLength="150" TabIndex="13"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAddress1" runat="server" ControlToValidate="txtAddress1"
                            ErrorMessage="Address1 is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Address 2 &nbsp;&nbsp;</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress2" runat="server" MaxLength="150" TabIndex="14"></asp:TextBox>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight">City <span class="error">*</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtCity" runat="server" MaxLength="50" TabIndex="15"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity"
                            ErrorMessage="City Name is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight">Phone No. &nbsp;</td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50" TabIndex="16"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftePhoneNo" runat="server" TargetControlID="txtPhoneNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>

                </tr>

                <tr>
                    <td class="tdRight">Mobile No.<span class="error">*</span> </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtMobileNo" runat="server" MaxLength="11" TabIndex="17"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvMobileNo" runat="server" ControlToValidate="txtMobileNo"
                            ErrorMessage="Mobile No. is required." CssClass="error" Display="Dynamic" EnableClientScript="True">
                        </asp:RequiredFieldValidator>

                        <asp:FilteredTextBoxExtender ID="fteMobileNo" runat="server" TargetControlID="txtMobileNo"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Catalogue Property<span class="error"> *</span>
                    </td>
                    <td class="tdLeft">
                        <div>

                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>

                                    <asp:TextBox ID="txtCatalogueProperty" runat="server" CssClass="txtbox"
                                        Height="100px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtCatalogueProperty"
                                        ErrorMessage="Catalogue Property is required." CssClass="error" Display="Dynamic" EnableClientScript="true"></asp:RequiredFieldValidator>
                                    <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                        <asp:CheckBoxList ID="cblCatalogProperty" runat="server" DataTextField="Branch_Name" DataValueField="Branch_ID" onclick="OnclickCatalogproperty(this)">
                                        </asp:CheckBoxList>

                                    </asp:Panel>

                                    <br />
                                    <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCatalogueProperty"
                                        PopupControlID="PnlCust" Position="Bottom">
                                    </asp:PopupControlExtender>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Email<span class="error"> *</span></td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmail" runat="server" MaxLength="50" TabIndex="19"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="Email is required in correct format." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator runat="server" ID="revtxtEmail" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
                    </td>

                    <td class="tdRight">Profile Active &nbsp; </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkActive" runat="server" CssClass="checkbox" Checked="true" TabIndex="18" />
                    </td>
                </tr>

                <tr>

                    <td></td>
                    <td></td>

                    <td class="tdRight">
                        <asp:Label ID="lblLock" runat="server" Text="Account Locked"></asp:Label>
                        &nbsp;</td>


                    <td class="tdLeft">
                        <asp:CheckBox ID="chkLockedOut" runat="server" CssClass="checkbox" TabIndex="20" />
                    </td>



                </tr>
                <tr>
                    <td></td>
                    <td></td>
                    <td class="tdRight">
                        <asp:Label ID="lblhod" runat="server" Text="Head of Department"></asp:Label>
                        &nbsp;</td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkhod" runat="server" CssClass="checkbox" TabIndex="20" />
                    </td>
                </tr>

            </table>
            <div id="HideOnReadOnly" runat="server">
                <table cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td colspan="4" align="center">

                            <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button" OnClick="btnSave_Click" TabIndex="21"></asp:Button>
                            &nbsp;
                              <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"
                                  CausesValidation="false" OnClick="btnReset_Click" TabIndex="22"></asp:Button>
                        </t>

                    </tr>
                </table>
                <br />
                <div id="dvCepEmployeeDetail" runat="server">
                    <asp:CollapsiblePanelExtender ID="cepEmployeeDetail" runat="server" CollapseControlID="pnlCollapsible_EmployeeDetail" Collapsed="True" CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png" Enabled="True" ExpandControlID="pnlCollapsible_EmployeeDetail" ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" ImageControlID="imgIs" TargetControlID="pnlItemServiceDetails">
                    </asp:CollapsiblePanelExtender>
                    <asp:Panel ID="pnlCollapsible_EmployeeDetail" runat="server" CssClass="collapsible-header">

                        <p class="p" style="cursor: pointer;">
                            <asp:Image ID="imgIs" runat="server" ImageAlign="AbsMiddle" />
                            View
                                        <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: 10px; width: 99.7%;" />
                        </p>
                    </asp:Panel>
                    <asp:Panel ID="pnlItemServiceDetails" runat="server" CssClass="tbl-content-cms">
                        <table width="100%" style="margin-left: 15px;">
                            <tr>
                                <td class="tdRight" style="padding: 0px 3px;">
                                    <asp:Label ID="lblEmployeeId" runat="server" Text="Employee ID"></asp:Label>
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtFind" runat="server" SkinID="small-textboxNumeric" TabIndex="23"></asp:TextBox>
                                    <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtFind"
                                        FilterType="Numbers">
                                    </asp:FilteredTextBoxExtender>
                                </td>
                                <td class="tdRight" style="padding: 0px 3px;">
                                    <asp:Label ID="lblEmployeeName" runat="server" Text="Employee Name"></asp:Label>
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtEmployeeName" runat="server" TabIndex="24"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight" style="padding: 0px 3px">User ID
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtUsername" runat="server" TabIndex="25"></asp:TextBox>
                                </td>
                                <td class="tdRight" style="padding: 0px 3px">Email
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtUserEmail" runat="server" TabIndex="26"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight" style="padding: 0px 3px">Supervisor ID
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtSupervisorID" Text="0" runat="server" TabIndex="27"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" class="tdLeft" align="center">
                                    <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View" OnClick="btnFind_Click" ValidationGroup="find"
                                        TabIndex="27"></asp:Button>
                                    &nbsp;
                          
                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <br />

                        <div class="gridscroll">
                            <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" DataKeyNames="Employee_ID" AutoGenerateSelectButton="true"
                                AutoGenerateColumns="False" EmptyDataText="No Data Found!" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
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
                        <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                            <asp:Button ID="btnFirst" runat="server" CausesValidation="false" Text="First" CommandName="First" OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnPrevious" runat="server" CausesValidation="false" Text="Previous" CommandName="Previous" OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnNext" runat="server" CausesValidation="false" Text="Next" CommandName="Next" OnCommand="ChangePage" Visible="False" />
                            <asp:Button ID="btnLast" runat="server" CausesValidation="false" Text="Last" CommandName="Last" OnCommand="ChangePage" Visible="False" />
                            <br />
                            <br />
                            <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#3495D0" Text="Page"></asp:Label>
                            <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                            <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#3495D0" Text="of"></asp:Label>
                            <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                                BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                        </div>

                    </asp:Panel>
                </div>

            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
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

