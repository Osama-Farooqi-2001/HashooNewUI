<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupPaymentAdviceWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupPaymentAdviceWorkflow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Payment Advice Workflow Setup       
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
                            <asp:HiddenField ID="hdnPaymentAdviceWorkflow_Id" runat="server" />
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
                            <label for="chkIsSupplier">Supplier</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsSupplier" runat="server" />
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
                    <asp:GridView SkinID="WithOutPaging" ID="gv_PaymentAdviceWorkflow" DataKeyNames="PAApproval_ID" OnSelectedIndexChanged="gv_PaymentAdviceWorkflow_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>
                            <asp:BoundField DataField="PAApproval_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />
                            <asp:BoundField DataField="F_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Designation" HeaderText="Designation" />

                            <asp:BoundField DataField="HOD" HeaderText="HOD" />
                            <asp:BoundField DataField="Last_Approved" HeaderText="Last Approved" />
                            <asp:BoundField DataField="Supplier" HeaderText="Supplier" />

                            <asp:BoundField DataField="Editable" HeaderText="Editable" />
                            <asp:BoundField DataField="Created_By_ID" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By" />
                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Active" HeaderText="Active" />
                        </Columns>
                    </asp:GridView>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>

