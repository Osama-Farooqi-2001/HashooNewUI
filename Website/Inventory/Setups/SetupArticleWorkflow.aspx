<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupArticleWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupArticleWorkflow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Article Workflow Setup       
        </p>
    </div>
      <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
    <div class="tbl-content">
        <asp:UpdatePanel ID="Upd" runat="server">
            <ContentTemplate>
                

                <table id="MasterInformation" align="center" class="tbl-content-cms">
                    <tr>
                        <td colspan="4" class="tdCenter">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hdnArticleWorkflow_Id" runat="server" />
                            <asp:HiddenField ID="hdnEmployee_Code" ClientIDMode="Static" runat="server" />
                            <asp:HiddenField ID="hdnEmployeeSearch_Code" ClientIDMode="Static" runat="server" />
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="-1"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">Employee Name <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtsrEmployeeCode" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="aceEmployee" runat="server" ServiceMethod="GetEmpployeesList"
                                TargetControlID="txtsrEmployeeCode" CompletionListElementID="Div3" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                            </asp:AutoCompleteExtender>
                            <div id="Div3">
                            </div>
                        </td>

                        <td></td>
                        <td></td>

                    </tr>

                    <tr>

                        <td class="tdRight">Over Group Category <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlOverGroupCategory" runat="server">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rfeCategory" runat="server" ControlToValidate="ddlOverGroupCategory" InitialValue="-1"
                                ErrorMessage="Over Group Category is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">Approval Sequence <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlApprovalSequence" runat="server">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="-1"
                                ErrorMessage="Approval Sequence is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <td></td>
                        <td></td>

                    </tr>

                    <%--<tr>
                        <td></td>
                        <td></td>

                        <td class="tdRight">
                            <label for="chkIsHod">Is HOD</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHod" runat="server" />
                        </td>

                        <td></td>
                        <td></td>
                    </tr>--%>

                    <tr>
                        <td></td>
                        <td></td>

                        <td class="tdRight">
                            <label for="chkIsLastApproved">Last Approved</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsLastApproved" runat="server" />
                        </td>

                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>

                        <td class="tdRight">
                            <label for="chkIsSupplier">Head Office Authority</label>
                        </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="updpnl_HOAuthority" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <td></td>
                        <td></td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>

                        <td class="tdRight">
                            <label for="chkIsEditable">Editable</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsEditable" runat="server" />
                        </td>

                        <td></td>
                        <td></td>
                    </tr>

                    <tr>

                        <td></td>
                        <td></td>

                        <td class="tdRight">
                            <label for="chkIsActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsActive" Checked="true" runat="server" />
                        </td>

                        <td></td>
                        <td></td>
                    </tr>

                </table>

                <table style="margin-right: 15px; margin-left: 595px;">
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

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchProperty" runat="server">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Employee Name</td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtSearchEmployeeName" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="aceEmployeeName" runat="server" ServiceMethod="GetEmpployeesSearchList"
                                TargetControlID="txtSearchEmployeeName" CompletionListElementID="Div4" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCodeSearch">
                            </asp:AutoCompleteExtender>
                            <div id="Div4">
                            </div>
                        </td>

                        <td class="tdRight">Over Group Category
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlOverGroupSearch" runat="server">
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">Active</td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_Active" runat="server" Checked="true"></asp:CheckBox>
                        </td>

                        <td class="tdRight"></td>
                        <td>

                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" ValidationGroup="Search" CssClass="button" Text="View"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_ArticleWorkflow" DataKeyNames="Approval_Workflow_ID" OnSelectedIndexChanged="gv_ArticleWorkflow_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>
                            <asp:BoundField DataField="Approval_Workflow_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            
                            <asp:BoundField DataField="Employee_ID" HeaderText="Employee ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />

                            <asp:BoundField DataField="Category_ID" HeaderText="Category ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Category_Name" HeaderText="Over Group Category" />
                            <asp:BoundField DataField="Sequence" HeaderText="Approval Sequence" />

                            <asp:BoundField DataField="Last_Approved" HeaderText="Last Approved" />
                            <asp:BoundField DataField="HOAuthority" HeaderText="HO Authority" />

                            <asp:BoundField DataField="Editable" HeaderText="Editable" />
                            <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Active" HeaderText="Active" />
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

        function SelectedEmployeeCodeSearch(source, eventArgs) {

            var evalue = eventArgs.get_value();
            var EmpCode = document.getElementById('<% = hdnEmployeeSearch_Code.ClientID%>');
            EmpCode.value = evalue;

            var name = source._element.value;
            source._element.value = name.trim();
        }

    </script>

</asp:Content>

