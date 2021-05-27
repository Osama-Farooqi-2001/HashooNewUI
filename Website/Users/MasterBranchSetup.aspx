<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterBranchSetup.aspx.vb" MasterPageFile="~/MasterPage.master" Inherits="MasterBranchSetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">

    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
            <div class="content-header">
                <p>Setup Property</p>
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
                    <td class="tdRight" width="40%">Property ID <span class="error">*</span> </td>
                    <td>
                        <asp:TextBox ID="txtBranchID" runat="server" CssClass="textBoxRight" MaxLength="5" ReadOnly="True"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revBranchID" runat="server" CssClass="error" ControlToValidate="txtBranchID"
                            ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvBranchID" runat="server" CssClass="error" ControlToValidate="txtBranchID"
                            ErrorMessage="Branch ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight" width="40%">Property Name <span class="error">*</span> </td>
                    <td>
                        <asp:TextBox ID="txtBranchName" runat="server" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBranchName" runat="server" ControlToValidate="txtBranchName" ErrorMessage="Property Name is required." CssClass="error" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight" width="40%" style="display: none;">Company Name <span class="error">*</span> </td>
                    <td class="tdLeft" style="display: none;">
                        <asp:DropDownList ID="ddlCompany" runat="server" CssClass="select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="ddlCompany" ErrorMessage="Company Name is required." CssClass="error" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight" width="40%">Root Property Name</td>
                    <td class="tdLeft" width="60%">
                        <asp:DropDownList ID="ddlRootBranch" runat="server" CssClass="select">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" width="40%">Property Type <span class="error">*</span> </td>
                    <td class="tdLeft" width="60%">
                        <asp:DropDownList ID="ddlBranchType" runat="server" CssClass="select">
                            <asp:ListItem>Property</asp:ListItem>
                            <asp:ListItem>Head Office</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBranchType" runat="server" ControlToValidate="ddlBranchType" ErrorMessage="Branch Type is required." CssClass="error" EnableClientScript="False"></asp:RequiredFieldValidator>

                    </td>

                    <td class="tdRight" width="40%">COA Code 
                    </td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel8" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtAccountCode" runat="server" CssClass="textBoxLeft" MaxLength="20"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
                <tr>
                    <td class="tdRight" width="40%">Contact Person 1 (Employee) <span class="error">*</span> </td>
                    <td class="tdLeft" width="60%">
                        <asp:TextBox ID="txtContactPerson1" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceContactPerson1" runat="server" ServiceMethod="GetEmpList" OnClientItemSelected="IAmSelectedContactPerson1"
                            TargetControlID="txtContactPerson1" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                        <asp:HiddenField ID="hdnContactPerson1" runat="server" Value="" />
                        <asp:RequiredFieldValidator ID="rfvContactPerson1" runat="server" ControlToValidate="txtContactPerson1" ErrorMessage="Contact Person 1 is required." CssClass="error" EnableClientScript="False"></asp:RequiredFieldValidator>
                    </td>

                    <td class="tdRight" width="40%">Contact Person 2 (Employee) </td>
                    <td class="tdLeft" width="60%">
                        <asp:TextBox ID="txtContactPerson2" runat="server"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceContactPerson2" runat="server" ServiceMethod="GetEmpList" OnClientItemSelected="IAmSelectedContactPerson2"
                            TargetControlID="txtContactPerson2" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                        <asp:HiddenField ID="hdnContactPerson2" runat="server" Value="" />

                    </td>
                </tr>
                <tr>
                    <td class="tdRight" width="40%">Address 1</td>
                    <td class="tdLeft" width="60%">
                        <asp:TextBox ID="txtAddress1" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="208px"></asp:TextBox>
                    </td>

                    <td class="tdRight" width="40%">Address 2</td>
                    <td class="tdLeft" width="60%">

                        <asp:TextBox ID="txtAddress2" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="208px"></asp:TextBox>

                    </td>
                </tr>
                <tr>
                    <td class="tdRight" width="40%">City <span class="error">*</span> </td>
                    <td class="tdLeft" width="60%">

                        <asp:DropDownList ID="ddlCity" runat="server" CssClass="select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity" ErrorMessage="City Name is required." CssClass="error" EnableClientScript="False"></asp:RequiredFieldValidator>

                    </td>

                    <td class="tdRight" width="40%">Phone No.</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel6" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPhoneNo" runat="server" CssClass="textBoxLeft" MaxLength="15" Width="208px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftxt" runat="server" TargetControlID="txtPhoneNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" width="40%">Mobile No.</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel10" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtMobileNo" runat="server" CssClass="textBoxLeft" MaxLength="15" Width="208px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="fteMobile" runat="server" TargetControlID="txtMobileNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" width="40%">Fax No.</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel11" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtFaxNo" runat="server" CssClass="textBoxLeft" Width="208px" MaxLength="15"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="fteFax" runat="server" TargetControlID="txtFaxNo"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" width="40%">Postal Code</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtPostalCode" runat="server" CssClass="textBoxLeft" MaxLength="10" Width="208px"></asp:TextBox>
                                <asp:FilteredTextBoxExtender ID="ftePostal" runat="server" TargetControlID="txtPostalCode"
                                    FilterType="Numbers">
                                </asp:FilteredTextBoxExtender>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" width="40%">Email</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel12" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="208px"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>

                    <td class="tdRight" width="40%">URL</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel13" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtURL" runat="server" CssClass="textBoxLeft" MaxLength="50" Width="208px"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" style="display: none;" width="40%">Property Code
                    </td>
                    <td class="tdLeft" style="display: none;" width="60%">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>
                                <asp:TextBox ID="txtBranchCode" runat="server" CssClass="textBoxLeft" MaxLength="20"></asp:TextBox>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td class="tdRight" width="40%">Active</td>
                    <td class="tdLeft" width="60%">
                        <asp:UpdatePanel ID="Ajaxpanel14" runat="server">
                            <ContentTemplate>
                                <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" Checked="true" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                </tr>
            </table>
            <table cellpadding="0" cellspacing="0" width="100%">
                <tr>
                    <td align="center">
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button"></asp:Button>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"></asp:Button>
                    </td>
                </tr>
            </table>
            <table cellpadding="0" cellspacing="0">
                <tr>
                    <td class="tdRight" style="display: none;">
                        <asp:Label ID="lblCompany" runat="server">Company: </asp:Label>
                    </td>
                    <td>&nbsp;&nbsp;
                    </td>
                    <td class="tdLeft" style="display: none;">
                        <asp:DropDownList ID="ddlCompanySearch" runat="server">
                        </asp:DropDownList>

                    </td>
                    <td>&nbsp;&nbsp;
                    </td>
                    <td class="tdRight">
                        <asp:Label ID="lblPropertyName" runat="server">Property Name: </asp:Label>
                    </td>
                    <td>&nbsp;&nbsp;
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFindBranchName" runat="server"></asp:TextBox>
                    </td>
                    <td>&nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View"></asp:Button>
                    </td>
                </tr>
            </table>
            <div class="clear"></div>
            <br />
            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" runat="server" DataKeyNames="Branch_ID" AutoGenerateSelectButton="true">
                    <Columns>
                        <asp:BoundField HeaderText="Property ID" DataField="Branch_ID" />
                        <asp:BoundField HeaderText="Property Name" DataField="Branch_Name" />
                        <asp:BoundField HeaderText="Company ID" DataField="Company_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Company Name" DataField="Company_Name" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Root Property ID" DataField="Root_Branch_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Property Type" DataField="Branch_Type" />
                        <asp:BoundField HeaderText="Contact Person ID1" DataField="Contact_Person_ID1" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Contact Person 1" DataField="CPName1" />
                        <asp:BoundField HeaderText="Contact Person ID2" DataField="Contact_Person_ID2" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Contact Person 2" DataField="CPName2" />
                        <asp:BoundField HeaderText="Address 1" DataField="Address1" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Address 2" DataField="Address2" NullDisplayText=" " />
                        <asp:BoundField HeaderText="City ID" DataField="City_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="City" DataField="City_Name" />
                        <asp:BoundField HeaderText="Phone No." DataField="Phone_No" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Mobile No." DataField="Mobile_No" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Fax No." DataField="Fax_No" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Postal Code" DataField="Postal_Code" NullDisplayText=" " />
                        <asp:BoundField HeaderText="Email" DataField="Email" NullDisplayText=" " />
                        <asp:BoundField HeaderText="URL" DataField="URL" NullDisplayText=" " />
                        <asp:BoundField HeaderText="COA ID" DataField="COA_ID" NullDisplayText=" " ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField HeaderText="Active" DataField="IsActive" />
                        <asp:BoundField HeaderText="Branch Code" DataField="Branch_Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function IAmSelectedContactPerson2(source, eventArgs) {
            var i = source._element.value.split('|');
            $("[id$=hdnContactPerson2]").val(i[1]);
            $("[id$=txtContactPerson2]").val(i[0]);
        }
        function IAmSelectedContactPerson1(source, eventArgs) {
            var i = source._element.value.split('|');
            $("[id$=hdnContactPerson1]").val(i[1]);
            $("[id$=txtContactPerson1]").val(i[0]);
        }
    </script>
</asp:Content>
