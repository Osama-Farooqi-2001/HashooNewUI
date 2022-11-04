<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupAssignPR2ndLevelCategory.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Procurement_SetupAssignPR2ndLevelCategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Procurement Category Assignment Setup      
       
        </p>
    </div>
    <div class="tbl-content" style="padding: 0px; width: auto;">
        <asp:UpdatePanel ID="Upd" runat="server">
            <ContentTemplate>
                <table id="ErrorLine" style="width: 100%; position: relative; top: 0px;">
                    <tr>
                        <td class="req-msg" colspan="10" align="right">
                            <span>Fields marked with * are mandatory</span>
                        </td>
                    </tr>
                </table>
                <table id="MasterInformation" align="center" class="tbl-content-cms">
                    <tr>
                        <td colspan="4" class="tdCenter">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hdnPRApprovalCategory_Code" runat="server" />
                            <asp:HiddenField ID="hdnEmployee_Code" ClientIDMode="Static" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 155px;">Value From <span class="error">*</span>
                        </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:TextBox ID="txtValueFrom" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="rfvValueFrom" runat="server" ControlToValidate="txtValueFrom" ValidationGroup="Save"
                                ErrorMessage="Value From is required." CssClass="error" Display="Dynamic" EnableClientScript="true">
                            </asp:RequiredFieldValidator>

                            <asp:FilteredTextBoxExtender ID="fteValueFrom" runat="server" TargetControlID="txtValueFrom"
                                FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </td>

                        <td class="tdRight" style="width: 155px;">Value To <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtValueTo" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="rfvValueTo" runat="server" ControlToValidate="txtValueTo" ValidationGroup="Save"
                                ErrorMessage="Value To is required." CssClass="error" Display="Dynamic" EnableClientScript="true">
                            </asp:RequiredFieldValidator>

                            <asp:FilteredTextBoxExtender ID="fteValueTo" runat="server" TargetControlID="txtValueTo"
                                FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsHOAuthority">Head Office Authority</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>

                        <td></td>
                        <td>
                            <asp:RadioButtonList ID="rblCatalogNonCatalogue" RepeatLayout="Flow" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Text="Catalogue" Value="1" Selected="True" />
                                <asp:ListItem Text="Non-Catalogue" Value="0" />
                            </asp:RadioButtonList>
                        </td>
                        <caption>
                            <br />
                        </caption>
                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">PR Type <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlPRType" runat="server">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rfvPRType" runat="server" ControlToValidate="ddlPRType" InitialValue="0"
                                ErrorMessage="PR Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight" style="width: 155px;">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" AutoPostBack="true" runat="server">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rfvProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">Expenditure Type <span class="error">*</span>
                        </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:DropDownList ID="ddlExpenditureType" runat="server">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rfvExpenditureType" runat="server" ControlToValidate="ddlExpenditureType" InitialValue="0"
                                ErrorMessage="Expenditure Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">Major Group Category<span class="error"> *</span>
                        </td>
                        <td class="tdLeft">
                            <div>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>

                                        <asp:TextBox ID="txtCategory" runat="server" CssClass="txtbox"
                                            Height="100px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="txtCategory" ValidationGroup="Save"
                                            ErrorMessage="Major Group Category is required." CssClass="error" Display="Dynamic" EnableClientScript="true">
                                        </asp:RequiredFieldValidator>
                                        <asp:Panel ID="PnlCust" runat="server" CssClass="PnlDesignBranches">
                                            <asp:CheckBoxList ID="cblCategory" runat="server" DataTextField="Category_Name" DataValueField="Category_ID" AutoPostBack="true" OnTextChanged="cblCategory_TextChanged" onclick="OnclickCatalogproperty(this)">
                                            </asp:CheckBoxList>

                                        </asp:Panel>

                                        <br />
                                        <asp:PopupControlExtender ID="PceSelectCustomer" runat="server" TargetControlID="txtCategory"
                                            PopupControlID="PnlCust" Position="Bottom">
                                        </asp:PopupControlExtender>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>
                    </tr>

                    <tr>
                        <td class="tdRight" style="width: 155px;">Employee Name <span class="error">*</span> </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtEmployeeCode" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="aceEmployee" runat="server" ServiceMethod="GetEmpployeesList"
                                TargetControlID="txtEmployeeCode" CompletionListElementID="Div2" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                            </asp:AutoCompleteExtender>
                            <div id="Div2">
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode" ValidationGroup="Save"
                                ErrorMessage="Employee Name is required." CssClass="error" Display="Dynamic" EnableClientScript="true">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsActive">Budgeted</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkBudgeted" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>

                    </tr>
                    <tr>

                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsActive" runat="server" Style="position: relative; top: 2px; left: 4px;" Checked="true" />
                        </td>

                    </tr>

                </table>

                <table cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td align="center">
                            <asp:Button ID="btnSave" runat="server" CssClass="button" ValidationGroup="Save" Text="Save" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                        </td>
                    </tr>
                </table>
                <ajaxToolkit:CollapsiblePanelExtender ID="cpeSourceDetails" runat="server" CollapseControlID="pnlCollapsible_SourceDetails"
                    ExpandControlID="pnlCollapsible_SourceDetails" TargetControlID="pnlSourceDetails"
                    ImageControlID="pnlCollapsible_SourceDetails_Image1" Enabled="true" ExpandDirection="Vertical"
                    ExpandedImage="~/App_Themes/Main/img/collapsible_pane_arrow_down.png" Collapsed="false"
                    CollapsedImage="~/App_Themes/Main/img/collapsible_pane_arrow_right.png">
                </ajaxToolkit:CollapsiblePanelExtender>
                <asp:Panel ID="pnlCollapsible_SourceDetails" runat="server" CssClass="collapsible-header">
                    <p class="p" style="cursor: pointer;">
                        <asp:Image ID="pnlCollapsible_SourceDetails_Image1" runat="server" ImageAlign="AbsMiddle" />
                        Search
                <p style="border-bottom: 1px dashed #CCCCCC; margin: 0 auto; position: relative; top: -12px; width: 99.7%;" />
                    </p>
                </asp:Panel>
                <asp:Panel ID="pnlSourceDetails" runat="server">
                    <table>
                        <tr>
                            <td class="tdRight">Property</span>
                            </td>
                            <td class="tdLeft">
                                <asp:DropDownList ID="ddlPropertySearch" SkinID="WithOutJquery" OnSelectedIndexChanged="ddlPropertySearch_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rfvddlPropertySearch" runat="server" ControlToValidate="ddlPropertySearch" InitialValue="0"
                                    ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                            </td>
                            <td class="tdRight" style="width: 155px;">Employee Name</td>
                            <td class="tdLeft">
                                <asp:TextBox ID="txtsrEmployeeCode" runat="server"></asp:TextBox>
                                <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server" ServiceMethod="GetEmpployeesList"
                                    TargetControlID="txtsrEmployeeCode" CompletionListElementID="Div3" CompletionInterval="0"
                                    EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                    CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                    CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                                </asp:AutoCompleteExtender>
                                <div id="Div3">
                                </div>
                            </td>

                            <td class="tdRight">Active Status
                            </td>
                            <td class="tdLeft">
                                <asp:DropDownList ID="ddlActiveStatus" runat="server">
                                    <asp:ListItem Text="Yes" Value="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdRight">PR Type</td>
                            <td class="tdLeft">
                                <asp:DropDownList ID="ddlcmbPrType" SkinID="WithOutJquery" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rfvddlPRType" runat="server" ControlToValidate="ddlcmbPrType" InitialValue="0"
                                    ErrorMessage="PR Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                            </td>


                            <td class="tdRight">Expenditure Type
                            </td>
                            <td class="tdLeft">
                                <asp:DropDownList ID="ddlexpenType" SkinID="WithOutJquery" runat="server">
                                </asp:DropDownList>

                                <asp:RequiredFieldValidator ID="rftddlexpenType" runat="server" ControlToValidate="ddlexpenType" InitialValue="0"
                                    ErrorMessage="Expenditure Type is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="tdLeft">Major Group Category
                            </td>
                            <td class="tdLeft">
                                <div>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>

                                            <asp:TextBox ID="txtCategories_Search" runat="server" CssClass="txtbox" Height="100px"></asp:TextBox>
                                            <asp:TextBox ID="txtCategoriesHidden" runat="server" CssClass="txtbox" Visible="false"></asp:TextBox>
                                            <asp:Panel ID="pnlCategories_Search" runat="server" CssClass="PnlDesignBranches">
                                                <asp:CheckBoxList ID="cblCategories_Search" runat="server" DataTextField="Category_Name" DataValueField="Category_ID" AutoPostBack="true" OnTextChanged="cblCategories_Search_TextChanged" onclick="OnclickCategoriesSearch(this)">
                                                </asp:CheckBoxList>
                                            </asp:Panel>

                                            <br />
                                            <asp:PopupControlExtender ID="pceCategories_Search" runat="server" TargetControlID="txtCategories_Search"
                                                PopupControlID="pnlCategories_Search" Position="Bottom">
                                            </asp:PopupControlExtender>

                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </td>
                            <td>
                            <td class="tdLeft">
                                <asp:RadioButtonList ID="rblsrCatalogNonCatalogue" RepeatLayout="Flow" RepeatDirection="Horizontal" runat="server">
                                    <asp:ListItem Text="Catalogue" Value="1" Selected="True" />
                                    <asp:ListItem Text="Non-Catalogue" Value="0" />
                                </asp:RadioButtonList>
                            </td>
                        </tr>

                        <%--<tr>
                        </tr>--%>
                    </table>
                    <table class="tbl-content-cms" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td align="center">
                                <asp:Button ID="btnSearch" runat="server" CssClass="button" Text="View" OnClick="btnSearch_Click" />
                                <%--<asp:Button ID="btnAddItem" AccessKey="I" runat="server" Visible="false" CssClass="Button" Text="Load Item" OnClick="btnAddItem_Click"></asp:Button>--%>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <br />
                <br />
                <div class="gridscroll" style="width: 100%">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_PRApproval2ndLevelCategory" DataKeyNames="PRCatgeoryApproval_Id"
                        OnSelectedIndexChanged="gv_PRApproval2ndLevelCategory_SelectedIndexChanged"
                        AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Record Found." runat="server">
                        <Columns>
                            <asp:BoundField DataField="PRCatgeoryApproval_Id" HeaderText="ID" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Value_From" HeaderText="Value From" />
                            <asp:BoundField DataField="Value_To" HeaderText="Value To" />
                            <asp:BoundField DataField="Expenditure_Type_ID" HeaderText="Value To" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type" />
                            <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="AMR_Type_ID" HeaderText="AMR Type ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="AMR_Type_Name" HeaderText="PR Type" />
                            <asp:BoundField DataField="Employee_ID" HeaderText="Employee Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                            <asp:BoundField DataField="Category_ID" HeaderText="Category Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Category_Name" HeaderText="Category" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="IsCatalogue" HeaderText="Catalogue" />
                            <asp:BoundField DataField="is_Budgeted" HeaderText="Budgeted" />
                            <asp:BoundField DataField="IsHoAuthority" HeaderText="HO Authority" />
                            <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Is_Active" HeaderText="Active" />
                        </Columns>
                    </asp:GridView>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <script type="text/javascript">

        function SelectedEmployeeCode(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var EmpCode = document.getElementById('<% = hdnEmployee_Code.ClientID%>');
            EmpCode.value = evalue;

            var name = source._element.value;
            source._element.value = name.trim();

        }

        function SelectedEmployeeCodeValue(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var EmpCode = document.getElementById('<% = hdnEmployee_Code.ClientID%>');
            EmpCode.value = evalue;

            var name = source._element.value;
            source._element.value = name.trim();

        }

        function OnclickCategoriesSearch(s, e) {

            var checked_checkboxes = $("[id*=cblCategories_Search] input:checked");
            var PropertyName = "";
            checked_checkboxes.each(function () {

                var text = $(this).closest("td").find("label").html();
                PropertyName += text + ',';

            });
            $("#<%=txtCategories_Search.ClientID%>").val(PropertyName)

            return false;

        }

        function OnclickCatalogproperty(s, e) {

            var checked_checkboxes = $("[id*=cblCategory] input:checked");
            var PropertyName = "";
            checked_checkboxes.each(function () {

                var text = $(this).closest("td").find("label").html();
                PropertyName += text + ',';

            });
            $("#<%=txtCategory.ClientID%>").val(PropertyName)

            return false;

        }
    </script>

</asp:Content>

