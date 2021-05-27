<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master"
    AutoEventWireup="true" CodeFile="Master_Department_Setup.aspx.cs" Inherits="HRM_Setup_Master_Department_Setup" Theme="Main" %>

<asp:Content ID="Content1" ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <div class="content-header">
        <p>Department Setup</p>
    </div>
    <asp:UpdatePanel ID="upDepartment" runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -9px;" cellpadding="0" cellspacing="0">
                <tr class="req-msg">
                    <td colspan="10" style="float: left;">
                        <asp:Label ID="lblDeptName" runat="server" Font-Size="12px"></asp:Label>
                    </td>
                    <td style="padding: 7px;" colspan="10" align="right">
                        <span>Fields marked with <span class="error">*</span> are mandatory</span>
                    </td>
                </tr>
            </table>
            <ajaxToolkit:TabContainer ID="tcDepartment" runat="server" CssClass="Tab">
                <ajaxToolkit:TabPanel ID="tpDepartment" runat="server">
                    <HeaderTemplate>
                        Department
                    </HeaderTemplate>
                    <ContentTemplate>
                        <table class="tbl-content" style="position: relative; top: -9px;">
                            <tr>
                                <td class="tdRight" style="width: 170px;">Department Name <span class="error">*</span>
                                </td>
                                <td class="tdLeft" style="width: 150px;">
                                    <asp:TextBox ID="txtDeptName" runat="server" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvCompany" runat="server" ControlToValidate="txtDeptName"
                                        ErrorMessage="Department required!" ValidationGroup="ValidateCompany"
                                        SetFocusOnError="true"></asp:RequiredFieldValidator>
                                </td>
                                <td class="tdRight" style="width: 250px;">Busniess Unit
                                </td>
                                <td class="tdLeft">
                                    <asp:DropDownList ID="ddlBusinessUnit" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">COA Code
                                </td>
                                <td class="tdLeft">
                                    <asp:Label ID="lblAccountCode" runat="server" />
                                    <asp:TextBox ID="txtAccountCode" runat="server" MaxLength="20"></asp:TextBox>
                                    <asp:AutoCompleteExtender ID="aceCOA" TargetControlID="txtAccountCode" ServiceMethod="GetCOAList"
                                        CompletionListElementID="AutoCompleteMyElement" CompletionInterval="0" EnableCaching="True"
                                        MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass" CompletionSetCount="1000" OnClientItemSelected="IAmSelected"
                                        runat="server" UseContextKey="True" />
                                    <div id="AutoCompleteMyElement" style="display: none; visibility: hidden; position: absolute;">
                                    </div>
                                </td>
                                <td class="tdRight">Active
                                </td>
                                <td class="tdLeft">
                                    <asp:Label ID="lblIsactive" runat="server" />
                                    <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:HiddenField ID="hdnID" runat="server" />
                                </td>
                            </tr>
                        </table>
                        <div id="dvMsgMaster" runat="server" visible="false">
                            <asp:Image ID="imgMaster" runat="server" ImageAlign="AbsMiddle" />
                            <asp:Label ID="lblError" runat="server"></asp:Label>
                        </div>
                        <table style="float: left; margin-left: 15px;">
                            <tr>
                                <td>
                                    <asp:Button ID="btnSave" AccessKey="S" ValidationGroup="ValidateCompany" runat="server"
                                        Text="Save" CssClass="button" OnClick="btnSave_Click"></asp:Button>
                                    <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Cancel"
                                        OnClick="btnReset_Click"></asp:Button>
                                </td>
                            </tr>
                        </table>
                        <div class="clear"></div>
                        <br />
                        <div class="gridscroll">
                            <asp:GridView ID="dgDepartment" runat="server" AutoGenerateColumns="false" EmptyDataText="No Data Found !"
                                DataKeyNames="DepartmentID" DataSourceID="odsDepartment" OnRowCommand="dgDepartment_RowCommand"
                                OnPageIndexChanging="dgDepartment_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imbSelect" runat="server" CommandName="Select" CommandArgument='<%# Eval("DepartmentID") %>'
                                                ImageUrl="../../App_Themes/Main/img/select.png" CausesValidation="false" ToolTip="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Name" HeaderText="Department" NullDisplayText="-" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" />
                                    <asp:BoundField DataField="BusinessUnitName" HeaderText="Business Unit" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField DataField="COAID" HeaderText="COA Code" NullDisplayText="-" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" />
                                    <asp:TemplateField HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:Image ID="imgIsActive" runat="server" ImageUrl="~/App_Themes/Main/img/yes.png"
                                                ImageAlign="AbsMiddle" Visible='<%# Eval("IsActive") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:ObjectDataSource ID="odsDepartment" runat="server" SelectMethod="fillDepartmenDataInGrid"
                                EnablePaging="true" SelectCountMethod="CountDepartmenDataInGrid" TypeName="HRMS.Data.BLL.MasterDepartmentBO">
                                <SelectParameters>
                                    <asp:Parameter Name="startRowIndex" Type="Int32" />
                                    <asp:Parameter Name="maximumRows" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </div>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
                <ajaxToolkit:TabPanel ID="tpDepartmentDetail" runat="server" Visible="false">
                    <HeaderTemplate>
                        Department Detail
                    </HeaderTemplate>
                    <ContentTemplate>
                        <table class="tbl-content" style="position: relative; top: -9px;">
                            <tr>
                                <td class="tdRight">Branch <span class="error">*</span>
                                </td>
                                <td class="tdLeft" colspan="4">
                                    <asp:DropDownList ID="ddlBranch" runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvBranch" runat="server" ControlToValidate="ddlBranch"
                                        ErrorMessage="Branch Name is required!" ValidationGroup="vgDeptDetail"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Contact Person 1
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtEmployeeName" runat="server" Enabled="false" SkinID="large-textbox-disabled"></asp:TextBox>
                                    <a id="lnkSelect0" class="toolTip" runat="server" href="javascript:void(0)" onclick="SearchContactPerson1()">
                                        <img src="../../App_Themes/Main/img/search.png" title="Search Contact Person" align="absmiddle" />
                                    </a>
                                    <asp:HiddenField ID="hdnEmployeeID" runat="server" />
                                </td>
                                <td class="tdRight">Contact Person 2
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtEmployeeName2" runat="server" Enabled="false" SkinID="large-textbox-disabled"></asp:TextBox>
                                    <a id="lnkSelect1" class="toolTip" runat="server" href="javascript:void(0)" onclick="SearchContactPerson2()">
                                        <img src="../../App_Themes/Main/img/search.png" title="Search Contact Person" align="absmiddle" /></a>
                                    <asp:HiddenField ID="hdnEmployeeID2" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Extension No.
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtExtensionNo" runat="server" MaxLength="20"></asp:TextBox>
                                </td>
                                <td class="tdRight">Phone No.
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtPhoneNo" runat="server" MaxLength="50"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Mobile No.
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtMobileNo" runat="server" MaxLength="50"></asp:TextBox>
                                </td>
                                <td class="tdRight">Fax No.
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtFaxNo" runat="server" MaxLength="50"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Email
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="50"></asp:TextBox>
                                    <br />
                                    <asp:RegularExpressionValidator ID="reEmail" runat="server" CssClass="error" ControlToValidate="txtEmail"
                                        Display="Dynamic" SetFocusOnError="true" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                        ValidationGroup="vgDeptDetail" ErrorMessage="Please enter Email as example@example.com"></asp:RegularExpressionValidator>
                                </td>
                                <td class="tdRight">Website
                                </td>
                                <td class="tdLeft">
                                    <asp:TextBox ID="txtURL" runat="server" MaxLength="50"></asp:TextBox>
                                    <br />
                                    <asp:RegularExpressionValidator ID="reURL" runat="server" CssClass="error" ControlToValidate="txtURL"
                                        Display="Dynamic" SetFocusOnError="true" ValidationExpression="([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?"
                                        ValidationGroup="vgDeptDetail" ErrorMessage="Please enter Url as www.example.com"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td class="tdRight">Active
                                </td>
                                <td class="tdLeft">
                                    <asp:CheckBox ID="chkActiveDetail" runat="server" Checked="true" />
                                </td>
                            </tr>
                        </table>
                        <div id="dvDetail" runat="server" visible="false">
                            <asp:Image ID="imgDetail" runat="server" ImageAlign="AbsMiddle" />
                            <asp:Label ID="lblDetail" runat="server"></asp:Label>
                        </div>
                        <table style="margin-left: 15px; float: left;">
                            <tr>
                                <td>
                                    <asp:Button ID="btnSaveDetail" AccessKey="S" runat="server" Text="Save" OnClick="btnSaveDetail_Click"
                                        ValidationGroup="vgDeptDetail"></asp:Button>
                                    <asp:Button ID="btnResetDetail" AccessKey="R" runat="server" Text="Cancel" OnClick="btnResetDetail_Click"></asp:Button>
                                </td>
                            </tr>
                        </table>
                        <div class="clear"></div>
                        <br />
                        <div class="gridscroll">
                            <asp:GridView ID="dgDeptDetail" runat="server" AutoGenerateColumns="false" EmptyDataText="Data Not Found !"
                                DataKeyNames="DepartmentDetailID" AutoGenerateSelectButton="false"
                                OnRowCommand="dgDeptDetail_RowCommand" OnPageIndexChanging="dgDeptDetail_PageIndexChanging">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imbSelect" runat="server" CommandName="Select" CommandArgument='<%# Eval("DepartmentDetailID") %>'
                                                ImageUrl="~/App_Themes/Main/img/select.png" CausesValidation="false" ToolTip="Edit" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Department" DataField="Name" HeaderStyle-Wrap="false"
                                        NullDisplayText="-" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Branch" DataField="Branch_Name" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField HeaderText="Contact Person 1" DataField="EmployeeName1" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField HeaderText="Contact Person 2" DataField="EmployeeName2" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField HeaderText="Extension No." DataField="ExtensionNo" HeaderStyle-Wrap="false"
                                        NullDisplayText="-" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Phone No." DataField="PhoneNo" HeaderStyle-Wrap="false"
                                        ItemStyle-Wrap="false" NullDisplayText="-" />
                                    <asp:BoundField HeaderText="Mobile No." DataField="MobileNo" HeaderStyle-Wrap="false"
                                        NullDisplayText="-" ItemStyle-Wrap="false" />
                                    <asp:BoundField HeaderText="Fax No." DataField="FaxNo" HeaderStyle-Wrap="false" ItemStyle-Wrap="false"
                                        NullDisplayText="-" />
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
                                    <asp:TemplateField HeaderText="Active" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                        <ItemTemplate>
                                            <asp:Image ID="imgIsActive" runat="server" ImageUrl="~/App_Themes/Main/img/yes.png"
                                                ImageAlign="AbsMiddle" Visible='<%# Eval("IsActive") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                        <asp:ObjectDataSource ID="odsDepartmentDetail" runat="server" SelectMethod="fillDeptDetailInGrid"
                            EnablePaging="true" SelectCountMethod="CountDeptDetailInGrid" OnSelecting="odsDepartmentDetail_Selecting" TypeName="HRMS.Data.BLL.MasterDepartmentDetailBO">
                            <SelectParameters>
                                <asp:Parameter Name="startRowIndex" Type="Int32" />
                                <asp:Parameter Name="maximumRows" Type="Int32" />
                                <asp:Parameter Name="deptID" Type="Int64" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </ContentTemplate>
                </ajaxToolkit:TabPanel>
            </ajaxToolkit:TabContainer>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        function SearchContactPerson1() {
            var QueryString;
            QueryString = new String("SearchEmployee.aspx?");
            QueryString = QueryString + "EmployeeID=ctl00_BodyContentPlaceHolder_tcDepartment_tpDepartmentDetail_hdnEmployeeID";
            QueryString = QueryString + "&EmployeeName=ctl00_BodyContentPlaceHolder_tcDepartment_tpDepartmentDetail_txtEmployeeName";
            window.open(QueryString.toString(), '', 'left=200,top=120,toolbar=0,scrollbars=1,location=0,statusbar=0,menubar=0,resizable=0,width=640,height=500');
        }
        function SearchContactPerson2() {
            var QueryString;
            QueryString = new String("SearchEmployee.aspx?");
            QueryString = QueryString + "EmployeeID=ctl00_BodyContentPlaceHolder_tcDepartment_tpDepartmentDetail_hdnEmployeeID2";
            QueryString = QueryString + "&EmployeeName=ctl00_BodyContentPlaceHolder_tcDepartment_tpDepartmentDetail_txtEmployeeName2";
            window.open(QueryString.toString(), '', 'left=200,top=120,toolbar=0,scrollbars=1,location=0,statusbar=0,menubar=0,resizable=0,width=640,height=500');
        }
        function IAmSelected(source, eventArgs) {
            source._element.value = source._element.value.substring(source._element.value.indexOf('|', 0) + 2);
        }
    </script>
</asp:Content>
