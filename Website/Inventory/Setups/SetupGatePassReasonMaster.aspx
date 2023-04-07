<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SetupGatePassReasonMaster.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="SetupGatePassReasonMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Gate Pass Reasons
       
        </p>
    </div>
   
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>
    <div class="tbl-content" >
        <asp:UpdatePanel ID="Upd" runat="server">
            <ContentTemplate>
                
                <table id="MasterInformation" align="center" class="tbl-content-cms">
                    <tr>
                        <td colspan="5" class="tdCenter">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                        <td>
                            <asp:HiddenField ID="hdnGatePassReasonMaster_Id" runat="server" />
                        </td>
                    </tr>

                    <tr>

                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" Enabled="false" >
                            </asp:DropDownList>
                        </td>
                        
                    </tr>
                    <tr>
                            <td class="tdRight">Issue Type <span class="error">*</span>
                            </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="Ajaxpanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlRFTypeID" runat="server" AutoPostBack="True" Enabled="true">
                                            <asp:ListItem Text="Supplier" Value="S" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                            <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvRFTypeID" runat="server" InitialValue="-1" ValidationGroup="Save" CssClass="error" ErrorMessage="Issue Type is required."
                                            ControlToValidate="ddlRFTypeID"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                    </tr>
                    <tr>
                        <td class="tdRight">Reason <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:TextBox runat="server" ID="txtReason" MaxLength="50"/>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight">
                            <label for="chkActive">Active</label>
                        </td>
                        <td class="tdLeft">
                            <asp:CheckBox ID="chkbx_Active" runat="server" Checked="true"/>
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

                         <td class="tdRight">Issue Type
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchIssueType" runat="server" AutoPostBack="True" Enabled="true">
                                            <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Supplier" Value="S"></asp:ListItem>
                                            <asp:ListItem Text="Property" Value="B"></asp:ListItem>
                                            <asp:ListItem Text="Other" Value="O"></asp:ListItem>
                                        </asp:DropDownList>
                        </td>
                         <td class="tdRight">Reason
                        <td class="tdLeft">
                            <asp:TextBox runat="server" ID="txtSearchReason"/>
                        </td>

                        <td class="tdRight"></td>
                        <td>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" ValidationGroup="Search" CssClass="button" Text="View"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_GatePassOtherDetail" DataKeyNames="Gatepass_Reason_ID" OnSelectedIndexChanged="gv_GatePassOtherDetail_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found!" runat="server">
                        <Columns>
                            <asp:BoundField DataField="Gatepass_Reason_ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <%--<asp:BoundField DataField="Branch_Name" HeaderText="Property" />--%>
                            <asp:BoundField DataField="Property_ID" HeaderText="Branch Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Issue_Type" HeaderText="Issue Type" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Gatepass_Reason" HeaderText="Gate Pass Reason" />

                            <asp:BoundField DataField="Created_By_ID" HeaderText="Created By" />
                            <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By" />
                            <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Active" HeaderText="Active" />
                            <asp:BoundField DataField="IssueTypeText" HeaderText="Issue Type" />
                        </Columns>
                    </asp:GridView>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

</asp:Content>

