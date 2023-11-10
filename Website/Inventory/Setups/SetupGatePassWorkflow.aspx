<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupGatePassWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupGatePassWorkflow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Gate Pass Workflow Setup       
       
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
                            <asp:HiddenField ID="hdnGatePassWorkflow_Id" runat="server" />
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>

                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">Designation </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlFunctionalCode" runat="server">
                                <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td></td>
                        <td></td>

                    </tr>

                    <tr>

                        <td class="tdRight">Approval Sequence <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlApprovalSequence" runat="server">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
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
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="-1"
                                ErrorMessage="Approval Sequence is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">
                            <label for="chkIsHod">Is HOD</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHod" runat="server" />
                        </td>

                        <td></td>
                        <td></td>

                    </tr>

                    <tr>

                        <td class="tdRight">Issue Type <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlIssueType" runat="server" AutoPostBack="True" Enabled="true">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvddlIssueType" runat="server" ControlToValidate="ddlIssueType" InitialValue="-1"
                                ErrorMessage="Issue Type is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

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

                        <td class="tdRight">Return Type <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlReturnType" runat="server" AutoPostBack="True" Enabled="true">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvReturnType" runat="server" ControlToValidate="ddlReturnType" InitialValue="-1"
                                ErrorMessage="Return Type is required." CssClass="error" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                        <td class="tdRight">
                            <label for="chkIsActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsActive" Checked="true" runat="server" />
                        </td>

                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight">Check-Out User </td>
                        <td>
                            <asp:CheckBox ID="chkbx_chkoutuser" Checked="false" runat="server" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight">Is First Approve User </td>
                        <td>
                            <asp:CheckBox ID="chkbxIsFirstApprovedUser" Checked="false" runat="server" />
                        </td>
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
                        <td class="tdRight">Issue Type
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchIssueType" runat="server" AutoPostBack="True" Enabled="true">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td class="tdRight">Return Type
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchReturnType" runat="server" AutoPostBack="True" Enabled="true">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                <asp:ListItem Text="Returnable" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Non-Returnable" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight"></td>
                        <td>

                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" ValidationGroup="Search" CssClass="button" Text="View"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_GatePassWorkflow" DataKeyNames="GatePass_Workflow_ID" OnSelectedIndexChanged="gv_GatePassWorkflow_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>
                            <asp:BoundField DataField="GatePass_Workflow_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                            <asp:BoundField DataField="F_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Designation" HeaderText="Designation" />


                            <asp:BoundField DataField="HOD" HeaderText="HOD" />
                            <asp:BoundField DataField="Last_Approved" HeaderText="Last Approved" />
                            <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Active" HeaderText="Active" />
                            <asp:BoundField DataField="Is_Returnable" HeaderText="Is Returnable" />
                            <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type" />
                            <asp:BoundField DataField="IsCheckOutUser" HeaderText="Is Check-out User" />
                            <asp:BoundField DataField="IsFirstApproved" HeaderText="Is First Approved" />

                        </Columns>
                    </asp:GridView>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>

