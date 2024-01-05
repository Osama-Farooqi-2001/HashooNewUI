<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReceiptWorkflowSetup.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="ReceiptWorkflowSetup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Inventory Workflow Setup       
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
                            <asp:HiddenField ID="hdnReceiptWorkflowId_Code" runat="server" />
                            <asp:HiddenField ID="hdnEmployee_Code" ClientIDMode="Static" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight" style="width: 155px;">Transaction <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlFormID" runat="server">
                                <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Issue Request" Value="159"></asp:ListItem>
                                <asp:ListItem Text="Receipt Note" Value="163"></asp:ListItem>
                                <asp:ListItem Text="Issue Note" Value="161"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvFormID" runat="server" ControlToValidate="ddlFormID" InitialValue="0"
                                ErrorMessage="Transaction is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>
                        </td>
                        <asp:RequiredFieldValidator ID="reqtxtValueTo" Text="(Required)" InitialValue="none" ControlToValidate="ddlFormID" runat="server" />

                        <td class="tdRight" style="width: 155px;">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>

                        </td>

                    </tr>

                    <tr>


                        <td class="tdRight" style="width: 155px;">Store <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlStore" runat="server">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvStore" runat="server" ControlToValidate="ddlStore" InitialValue="0"
                                ErrorMessage="Store is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight" style="width: 155px;">Property Type
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtBranchType" ReadOnly="true" runat="server"></asp:TextBox>
                        </td>

                        <br />
                    </tr>

                    <tr>

                        <td class="tdRight" style="width: 155px;">Employee ID</td>
                        <td class="tdLeft" style="width: 400px;">
                            <asp:TextBox ID="txtEmployeeId" runat="server"></asp:TextBox>
                            <asp:AutoCompleteExtender ID="aceEmployee" runat="server" ServiceMethod="GetEmpployeesList"
                                TargetControlID="txtEmployeeId" CompletionListElementID="Div2" CompletionInterval="0"
                                EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedEmployeeCode">
                            </asp:AutoCompleteExtender>
                            <div id="Div2">
                            </div>
                            <asp:RequiredFieldValidator ID="rfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeId" ValidationGroup="Save"
                                ErrorMessage="Employee is required." CssClass="error" Display="Dynamic" EnableClientScript="true">
                            </asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight" style="width: 155px;">Approval Sequence <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlApprovalSequence" runat="server">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="0"></asp:ListItem>
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="0"
                                ErrorMessage="Approval Sequence is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                    </tr>

                    <tr>

                        <td></td>
                        <td></td>

                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsHod">Is HOD</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHod" runat="server" AutoPostBack="true" OnCheckedChanged="chkbx_IsHod_CheckedChanged" Style="position: relative; top: 2px; left: 4px;" />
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

                        <td class="tdRight">Transaction <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchFormID" runat="server">
                                <asp:ListItem Text="--Select--" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Issue Request" Value="159"></asp:ListItem>
                                <asp:ListItem Text="Receipt Note" Value="163"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchProperty" AutoPostBack="true" OnSelectedIndexChanged="ddlSearchProperty_SelectedIndexChanged" runat="server">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Store <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchStore" runat="server">
                            </asp:DropDownList>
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
                    <asp:GridView SkinID="WithOutPaging" ID="gv_ReceiptWorkflowHierarchy" DataKeyNames="RE_Approval_ID" OnSelectedIndexChanged="gv_ReceiptWorkflowHierarchy_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>
                            <%--1 To 12 Columns Chunked in 3--%>
                            <asp:BoundField DataField="RE_Approval_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Form_Id" HeaderText="Form_Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Form_Name" HeaderText="Transaction" />

                            <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Branch_Type" HeaderText="Branch Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Store_ID" HeaderText="Store ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Store_Name" HeaderText="Store" />
                            <asp:BoundField DataField="Functional_Code" HeaderText="Employee ID" HtmlEncode="false" />

                            <asp:BoundField DataField="Employee_Name" HeaderText="Employee Name" />
                            <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                            <asp:BoundField DataField="IsHod" HeaderText="Is HOD" />
                            
                            <asp:BoundField DataField="IsLastApproved" HeaderText="Last Approved" />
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

            var name = source._element.value.split('|');
            source._element.value = name[0].trim();

        }
    </script>

</asp:Content>

