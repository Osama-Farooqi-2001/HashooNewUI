<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MasterCatalogueWorkflow.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Procurement_Setups_MasterCatalogueWorkflow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Master Catalogue Workflow Setup       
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
                            <asp:HiddenField ID="hdnBPOApprovalId_Code" runat="server" />
                        </td>
                    </tr>
                    <tr>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" ValidationGroup="Save" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>

                        </td>

                        <td class="tdRight">Designation <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlFunctionalCode" runat="server">
                                <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="ddlFunctionalCode" InitialValue="0"
                                ErrorMessage="Designation is required." CssClass="error" ValidationGroup="Save" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>
                        </td>

                    </tr>

                    <tr>

                        <td class="tdRight">Over Group ID </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlOverGroupID" runat="server">
                                <asp:ListItem Text="---Select---" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Approval Sequence <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlApprovalSequence" runat="server">
                                <asp:ListItem Text="-- Select --" Selected="True" Value="0"></asp:ListItem>
                                <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                 <%--               <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                <asp:ListItem Text="10" Value="10"></asp:ListItem>--%>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvApprovalSequence" runat="server" ControlToValidate="ddlApprovalSequence" InitialValue="0"
                                ErrorMessage="Approval Sequence is required." CssClass="error" ValidationGroup="Save" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                        </td>

                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight">
                            <label for="chkisOneTime">One Time</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_OneTime" runat="server" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight">
                            <label for="chkIsHOAuthority">Head Office Authority</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsHoAuthority" OnCheckedChanged="chkbx_IsHoAuthority_CheckedChanged" AutoPostBack="true" runat="server" />
                        </td>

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
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight">
                            <label for="chkIsDateExtended">Date Revision</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_DateRevision" runat="server" />
                        </td>
                    </tr>

                    <tr>
                        <td></td>
                        <td></td>
                        <td class="tdRight" style="padding-top: 5px">
                            <label for="chkIsActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_IsActive" runat="server" Checked="true" />
                        </td>
                    </tr>
                </table>

                <table style="margin-right: 15px; margin-left: 634px;">
                    <tr>
                        <td>
                            <asp:Button ID="btnSave" runat="server" CssClass="button" ValidationGroup="Save" Text="Save" OnClick="btnSave_Click"></asp:Button>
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

                        <td class="tdRight">Date Revision 
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlDateRevision" runat="server">
                                <asp:ListItem Text="--All--" Value="-1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                <asp:ListItem Text="No" Value="0"></asp:ListItem>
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
                    <asp:GridView SkinID="WithOutPaging" ID="gv_BPOWorkflow" DataKeyNames="BPO_Workflow_ID" OnSelectedIndexChanged="gv_BPOApprovalHierarchy_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found." runat="server">
                        <Columns>

                            <asp:BoundField DataField="BPO_Workflow_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Id" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Approval_Sequence" HeaderText="Approval Sequence" />

                            <asp:BoundField DataField="Overgroup_ID" HeaderText="Overgroup_ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Overgroup_Category" HeaderText="Over Group" />

                            <asp:BoundField DataField="Functional_Code" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Designation" HeaderText="Designation" />
                            <asp:BoundField DataField="Is_One_Time" HeaderText="One Time" />
                            <asp:BoundField DataField="IsLastApproved" HeaderText="Last Approved" />

                            <asp:BoundField DataField="IsHOAuthority" HeaderText="Head Office Authority" />
                            <asp:BoundField DataField="Is_Date_Revision" HeaderText="Date Revision" />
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

</asp:Content>


