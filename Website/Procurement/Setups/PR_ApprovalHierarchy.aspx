<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PR_ApprovalHierarchy.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Procurement_Setups_PR_ApprovalHierarchy" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Purchase Request Workflow Setup       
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
                            <asp:HiddenField ID="hdnPRApprovalId_Code" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 155px;">Value From <span class="error">*</span>
                        </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:TextBox ID="txtValueFrom" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvValueFrom" runat="server" ControlToValidate="txtValueFrom"
                                ErrorMessage="Value From is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>

                            <asp:FilteredTextBoxExtender ID="rfeValueFrom" runat="server" TargetControlID="txtValueFrom"
                                FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <asp:RequiredFieldValidator ID="reqtxtValueFrom" Text="(Required)" InitialValue="none" ControlToValidate="txtValueFrom" runat="server" />

                        <td class="tdRight" style="width: 155px;">Value To <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtValueTo" runat="server" SkinID="small-textboxNumeric"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvValueto" runat="server" ControlToValidate="txtValueTo"
                                ErrorMessage="Value To is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>

                            <asp:FilteredTextBoxExtender ID="rf3evalueto" runat="server" TargetControlID="txtValueTo"
                                FilterType="Numbers">
                            </asp:FilteredTextBoxExtender>
                        </td>
                        <asp:RequiredFieldValidator ID="reqtxtValueTo" Text="(Required)" InitialValue="none" ControlToValidate="txtValueTo" runat="server" />
                    </tr>

                    <tr>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsHOAuthority">Head Office Authority</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" Style="position: relative; top: 2px; left: -3px;" />
                        </td>

                        <td></td>
                        <td>
                            <asp:RadioButtonList ID="rblCatalogNonCatalogue" RepeatLayout="Flow" RepeatDirection="Horizontal" runat="server">
                                <asp:ListItem Text="Catalogue" Value="1" Selected="True" />
                                <asp:ListItem Text="Non-Catalogue" Value="0" />
                            </asp:RadioButtonList>
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>

                        </td>
                        <td class="tdRight" style="width: 155px;">PR Type <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlPRType" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvPRType" runat="server" ControlToValidate="ddlPRType" InitialValue="0"
                                ErrorMessage="PR Type is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <br />
                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">Property Type
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtBranchType" ReadOnly="true" runat="server"></asp:TextBox>
                        </td>

                        <td class="tdRight" style="width: 155px;">Expenditure Type <span class="error">*</span>
                        </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:DropDownList ID="ddlExpenditureType" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvExpenditureType" runat="server" ControlToValidate="ddlExpenditureType" InitialValue="0"
                                ErrorMessage="Expenditure Type is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">Designation </td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:DropDownList ID="ddlFunctionalCode" runat="server">
                                <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight" style="width: 155px;">Approval Sequence <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlApprovalSequence" runat="server">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="0"></asp:ListItem>
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                <asp:ListItem Text="12" Value="12"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="0"
                                ErrorMessage="Approval Sequence is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Major Group Category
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


                                        <asp:PopupControlExtender ID="pceCategories_Search" runat="server" TargetControlID="txtCategories_Search"
                                            PopupControlID="pnlCategories_Search" Position="Bottom">
                                        </asp:PopupControlExtender>

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </td>

                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsHod">HOD</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHod" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>


                    </tr>

                    <tr>

                        <td></td>
                        <td></td>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsLastApproved">Last Approved</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsLastApproved" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsBudgeted">Budgeted</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsBudgeted" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsBudgeted">Editable</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_Editable" runat="server" Style="position: relative; top: 2px; left: 4px;" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsActive" runat="server" Style="position: relative; top: 2px; left: 4px;" Checked="true" />
                        </td>
                    </tr>
                </table>

                <table style="margin-right: 15px; margin-left: 634px;">
                    <tr>
                        <td>
                            <asp:Button ID="btnSave" runat="server" CssClass="button" Text="Save" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnReset" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="clear">
                </div>
                <br />

                <table style="margin-left: 10px;">
                    <tr>
                        <td class="tdRight">Expenditure Type <span class="error">*</span>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlSearchExpenditureType" runat="server" SkinID="WithOutJquery">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchProperty" runat="server" SkinID="WithOutJquery">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">PR Type <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchPOType" runat="server" SkinID="WithOutJquery">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Catalogue</td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chckbx_Catalogue" runat="server" Checked="true"></asp:CheckBox>
                        </td>

                        <td class="tdRight">Budgeted</td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chckbx_Budgeted" runat="server" Checked="true"></asp:CheckBox>
                        </td>
                        
                        <td class="tdRight">Active</td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_Active" runat="server" Checked="true"></asp:CheckBox>
                        </td>

                        <td class="tdRight"></td>
                        <td>

                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" CssClass="button" Text="View"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_PRApprovalHierarchy" DataKeyNames="PRApproval_Id" OnSelectedIndexChanged="gv_PRApprovalHierarchy_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>

                            <asp:BoundField DataField="PRApproval_Id" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Value_From" HeaderText="Value From" />

                            <asp:BoundField DataField="Value_To" HeaderText="Value To" />
                            <asp:BoundField DataField="Expenditure_Type_ID" HeaderText="Value To" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type" />

                            <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="AMR_Type_ID" HeaderText="AMR Type ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="AMR_Type_Name" HeaderText="PR Type" />
                            <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                            <asp:BoundField DataField="Functional_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Designation" HeaderText="Designation" />

                            <asp:BoundField DataField="IsHod" HeaderText="Is HOD" />
                            <asp:BoundField DataField="IsLastApproved" HeaderText="Last Approved" />

                            <asp:BoundField DataField="IsCatalogue" HeaderText="Catalogue" />
                            <asp:BoundField DataField="IsBudgeted" HeaderText="Budgeted" />
                            <asp:BoundField DataField="IsHOAuthority" HeaderText="Head Office Authority" />

                            <asp:BoundField DataField="Is_Editable" HeaderText="Is Editable" />
                            <asp:BoundField DataField="Category_Name" HeaderText="Major Group Category" />


                            <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />

                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Is_Active" HeaderText="Active" />

                        </Columns>
                    </asp:GridView>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>


    <script type="text/jscript">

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

    </script>
</asp:Content>


