<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="Master_Company_Branch_Setup.aspx.cs" Inherits="HRM_Setup_Master_Company_Branch_Setup" Theme="Main" %>

<asp:Content ID="MainEmployeeContent" ContentPlaceHolderID="bodyContentPlaceHolder"
    runat="server">
    <div class="content-header">
        <p>Company Branch Setup</p>
    </div>
    <asp:UpdatePanel ID="UpdtCompanyBranch" runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <table class="tbl-content">
                <tr>
                    <td class="tdRight">Company Name <span class="error">*</span>
                    </td>
                    <td class="tdLeft" colspan="2">
                        <asp:DropDownList ID="ddlCompany" runat="server" Enabled="false">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Branch ID
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBranchID" runat="server" Enabled="false" SkinID="small-textbox-disabled"></asp:TextBox>

                    </td>
                    <td class="tdRight">Branch Name <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBranchName" runat="server" MaxLength="150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBranchName" runat="server" ControlToValidate="txtBranchName"
                            ErrorMessage="Branch Name is required!" SetFocusOnError="true" ValidationGroup="ValidateCompanyBranch"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Root Branch Name
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlRootBranch" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td class="tdRight">Branch Type <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlBranchType" runat="server">
                            <asp:ListItem Value="" Text="--Select--"></asp:ListItem>
                            <asp:ListItem>Branch Office</asp:ListItem>
                            <asp:ListItem>Head Office</asp:ListItem>
                            <asp:ListItem>Regional Office</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredBranchType" runat="server" ControlToValidate="ddlBranchType"
                            ErrorMessage="Branch Type is required!" SetFocusOnError="true" ValidationGroup="ValidateCompanyBranch"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Contact Person 1
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="TxtContactPerson1" runat="server" Enabled="false" SkinID="large-textbox-disabled"></asp:TextBox>
                        <a id="SrchContactPerson1" class="toolTip" runat="server" href="javascript:void(0)" onclick="SearchContactPerson1()">
                            <img src="../../App_Themes/Main/img/search.png" title="Search Contact Person" align="absmiddle" />
                        </a>
                        <asp:HiddenField ID="HdnContactPerson1" runat="server" />
                    </td>
                    <td class="tdRight">Contact Person 2
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="TxtContactPerson2" runat="server" Enabled="false" SkinID="large-textbox-disabled"></asp:TextBox>
                        <a id="SrchContactPerson2" class="toolTip" runat="server" href="javascript:void(0)" onclick="SearchContactPerson2()"
                            style="color: Blue; font-size: 9px">
                            <img src="../../App_Themes/Main/img/search.png" title="Search Contact Person" align="absmiddle" />
                        </a>
                        <asp:HiddenField ID="HdnContactPerson2" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Address 1
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress1" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                    <td class="tdRight">Address 2
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAddress2" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">City <span class="error">*</span>
                    </td>
                    <td class="tdLeft">
                        <asp:DropDownList ID="ddlCity" runat="server">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="ddlCity"
                            ErrorMessage="City Name is required!" SetFocusOnError="true" ValidationGroup="ValidateCompanyBranch"></asp:RequiredFieldValidator>
                    </td>
                    <td class="tdRight">Phone No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="ftePhoneNo" runat="server" Enabled="True" TargetControlID="txtPhoneNo"
                            ValidChars=".0123456789">
                        </asp:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Mobile No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="TxtMobile" runat="server" MaxLength="11"></asp:TextBox>
                        <asp:FilteredTextBoxExtender ID="fteMobileNo" runat="server" Enabled="True" TargetControlID="TxtMobile"
                            ValidChars=".0123456789">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <td class="tdRight">Fax No.
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtFaxNo" runat="server" MaxLength="50"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Postal Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtPostalCode" runat="server" MaxLength="10"></asp:TextBox>
                    </td>
                    <td class="tdRight">Email
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="reEmail" runat="server" CssClass="error" ControlToValidate="txtEmail"
                            Display="Dynamic" SetFocusOnError="true" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            ValidationGroup="ValidateCompanyBranch" ErrorMessage="Please enter Email as example@example.com"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Website
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtURL" runat="server" MaxLength="50"></asp:TextBox>
                        <br />
                        <asp:RegularExpressionValidator ID="reURL" runat="server" CssClass="error" ControlToValidate="txtURL"
                            Display="Dynamic" SetFocusOnError="true" ValidationExpression="([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"
                            ValidationGroup="ValidateCompanyBranch" ErrorMessage="Please enter Url as www.example.com"></asp:RegularExpressionValidator>
                    </td>
                    <td class="tdRight">COA Code
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtAccountCode" runat="server" MaxLength="20"></asp:TextBox>
                        <asp:AutoCompleteExtender ID="aceCOA" TargetControlID="txtAccountCode" ServiceMethod="GetCOAList"
                            CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                            MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" CompletionSetCount="1000" OnClientItemSelected="IAmSelected"
                            runat="server" UseContextKey="True" />
                        <div id="AutoCompleteMyElement">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                    </td>
                </tr>
            </table>
            <div id="dvMsgMaster" runat="server" visible="false">
                <asp:Image ID="imgMaster" runat="server" ImageAlign="AbsMiddle" />
                <asp:Label ID="lblError" runat="server"></asp:Label>
            </div>

            <table style="margin-right: 15px; float: right;">
                <tr>
                    <td>
                        <asp:Button ID="BtnSaveCompanyBranch" ValidationGroup="ValidateCompanyBranch" AccessKey="S"
                            runat="server" Text="Save" OnClick="BtnSaveCompanyBranch_Click"></asp:Button>
                        <asp:Button ID="btnResetCompanyBranch" AccessKey="R" runat="server" Text="Cancel"
                            CausesValidation="false" OnClick="btnResetCompanyBranch_Click"></asp:Button>
                    </td>
                </tr>

                <table style="margin-left: 11px;">
                    <tr>
                        <td style="text-align: right;">Branch
                        </td>
                        <td>
                            <asp:TextBox ID="txtBranchFind" Enabled="true" runat="server"></asp:TextBox>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" Style="margin-top: -4px;" Text="View"
                                OnClick="btnFind_Click"></asp:Button>
                        </td>
                    </tr>
                </table>
                <br />
            </table>
            <div class="clear"></div>

            <div class="gridscroll">
                <asp:GridView ID="GrdCompanyBranch" runat="server" EmptyDataText="Data Not Found!"
                    AutoGenerateColumns="false" OnRowCommand="GrdCompanyBranch_RowCommand"
                    OnPageIndexChanging="GrdCompanyBranch_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="imbSelect" runat="server" CommandName="Select" CommandArgument='<%# Eval("BranchID") %>'
                                    ImageUrl="~/App_Themes/Main/img/select.png" CausesValidation="false" ToolTip="Edit" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField DataField="CompanyName" HeaderText="Company" NullDisplayText="-"
                            HeaderStyle-Wrap="false" ItemStyle-Wrap="false" />--%>
                        <%--  <asp:BoundField DataField="BranchID" HeaderText="Branch ID" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />--%>
                        <asp:BoundField DataField="Branch_Name" HeaderText="Branch Name" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="rbname" HeaderText="Root Branch" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="BranchType" HeaderText="Branch Type" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="PersonID1" HeaderText="Contact Person 1" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="PersonID2" HeaderText="Contact Person 2" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="Address1" HeaderText="Address1" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="Address2" HeaderText="Address2" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="CityName" HeaderText="City" HeaderStyle-Wrap="false" NullDisplayText="-"
                            ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="PhoneNo" HeaderText="Phone No." HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="MobileNo" HeaderText="Mobile No." HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:BoundField DataField="FaxNo" HeaderText="Fax No." HeaderStyle-Wrap="false" NullDisplayText="-"
                            ItemStyle-Wrap="false" />
                        <asp:BoundField DataField="PostalCode" HeaderText="Postal Code" HeaderStyle-Wrap="false"
                            ItemStyle-Wrap="false" NullDisplayText="-" />
                        <asp:TemplateField HeaderText="Email" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a href='<%# string.Concat( "mailto:" +  DataBinder.Eval(Container.DataItem, "Email"))%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Email")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Website" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <a href='<%# string.Concat( "http://" +  DataBinder.Eval(Container.DataItem, "URL"))%>'
                                    target="_blank">
                                    <%# DataBinder.Eval(Container.DataItem, "URL")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="COAID" HeaderText="COA Code" HeaderStyle-Wrap="false" NullDisplayText="-"
                            ItemStyle-Wrap="false" />
                        <asp:TemplateField HeaderStyle-Wrap="false" ItemStyle-Wrap="false" HeaderText="Active">
                            <ItemTemplate>
                                <asp:Image ID="imgIsActive" runat="server" ImageUrl="~/App_Themes/Main/img/yes.png"
                                    ImageAlign="AbsMiddle" Visible='<%# Eval("IsActive") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:ObjectDataSource ID="odsCompanyBranch" runat="server" SelectMethod="GetCompanyBranch"
                    EnablePaging="true" SelectCountMethod="CountCompanyBranch" OnSelecting="odsCompanyBranch_Selecting" TypeName="HRMS.Data.BLL.MasterCompanyBranchBO">
                    <SelectParameters>
                        <asp:Parameter Name="startRowIndex" Type="Int32" />
                        <asp:Parameter Name="maximumRows" Type="Int32" />
                        <asp:Parameter Name="BranchName" Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>

    <script type="text/javascript">
        function SearchContactPerson1() {
            var QueryString;
            QueryString = new String("SearchEmployee.aspx?");
            QueryString = QueryString + "EmployeeID=ctl00_BodyContentPlaceHolder_HdnContactPerson1";
            QueryString = QueryString + "&EmployeeName=ctl00_BodyContentPlaceHolder_TxtContactPerson1";
            window.open(QueryString.toString(), '', 'left=200,top=120,toolbar=0,scrollbars=1,location=0,statusbar=0,menubar=0,resizable=0,width=640,height=500');
        }
        function SearchContactPerson2() {
            var QueryString;
            QueryString = new String("SearchEmployee.aspx?");
            QueryString = QueryString + "EmployeeID=ctl00_BodyContentPlaceHolder_HdnContactPerson2";
            QueryString = QueryString + "&EmployeeName=ctl00_BodyContentPlaceHolder_TxtContactPerson2";
            window.open(QueryString.toString(), '', 'left=200,top=120,toolbar=0,scrollbars=1,location=0,statusbar=0,menubar=0,resizable=0,width=640,height=500');
        }
        function IAmSelected(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>
</asp:Content>
