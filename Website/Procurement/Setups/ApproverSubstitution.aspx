<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ApproverSubstitution.aspx.cs" MasterPageFile="~/MasterPage.master" Inherits="Procurement_Setups_ApproverSubstitution" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Approver Substitution       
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

                <table id="ApproverInformation" align="center" class="tbl-content-cms">
                    <tr>
                        <td colspan="4" class="tdCenter">
                            <asp:Label ID="lblerror" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hdnApproverSubtitutionId" runat="server" />
                            <asp:HiddenField ID="hdnFrom" runat="server" />
                            <asp:HiddenField ID="hdnTo" runat="server" />
                        </td>
                    </tr>
                    <tr>

                        <td class="tdRight">Start Substitution Immediately <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="upIsImmediate" runat="server">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlIsImmediate" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlIsImmediate_SelectedIndexChanged">
                                        <asp:ListItem Text="-- Select --" Selected="True" Value="-1"></asp:ListItem>
                                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvIsImmediate" runat="server" ControlToValidate="ddlIsImmediate" InitialValue="-1"
                                        ErrorMessage="Please select an option." CssClass="error" ValidationGroup="Save" Display="Dynamic" EnableClientScript="false"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">Property <span class="error">*</span>
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rteProperty" runat="server" ControlToValidate="ddlProperty" InitialValue="0"
                                ErrorMessage="Property is required." CssClass="error" ValidationGroup="Save" Display="Dynamic" EnableClientScript="false">
                            </asp:RequiredFieldValidator>

                        </td>

                    </tr>

                    <tr>
                        <td class="tdRight">Start Date </td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="upStartDate" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtStartDate" Enabled="false" runat="server" AutoPostBack="true" SkinID="small-textbox" OnTextChanged="txtStartDate_TextChanged"></asp:TextBox>
                                    <asp:CalendarExtender ID="txtStartDate_CalendarExtender" Format="dd/MM/yyyy"
                                        runat="server" Enabled="True" TargetControlID="txtStartDate" PopupButtonID="imgStartDate">
                                    </asp:CalendarExtender>
                                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                    <asp:RegularExpressionValidator ID="revStartDate" runat="server" ControlToValidate="txtStartDate" ErrorMessage="Please Enter a valid date in the format (dd/mm/yyyy)" ValidationGroup="Save" ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"></asp:RegularExpressionValidator>
                                    <asp:RequiredFieldValidator ID="rfvStartDate" runat="server" ControlToValidate="txtStartDate"
                                        ErrorMessage="Start Date is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>

                        <div id="divEndDate" runat="server">
                            <td class="tdRight">End Date </td>
                            <td class="tdLeft">
                                <asp:UpdatePanel ID="upEndDate" runat="server">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txtEndDate" Enabled="false" runat="server" AutoPostBack="true" SkinID="small-textbox" OnTextChanged="txtEndDate_TextChanged"></asp:TextBox>
                                        <asp:CalendarExtender ID="txtEndDate_CalendarExtender" Format="dd/MM/yyyy"
                                            runat="server" Enabled="True" TargetControlID="txtEndDate" PopupButtonID="imgEndDate">
                                        </asp:CalendarExtender>
                                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                                        <asp:RegularExpressionValidator ID="revEndDate" runat="server" ControlToValidate="txtEndDate" ErrorMessage="Please Enter a valid date in the format (dd/mm/yyyy)" ValidationGroup="Save" ValidationExpression="(((0|1)[0-9]|2[0-9]|3[0-1])\/(0[1-9]|1[0-2])\/((19|20)\d\d))$"></asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator ID="rfvEndDate" runat="server" ControlToValidate="txtEndDate"
                                            ErrorMessage="End Date is required." CssClass="error" Display="Dynamic" EnableClientScript="true" ValidationGroup="Save"></asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </div>
                    </tr>

                    <tr>
                        <td class="tdRight">From <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="upUserFrom" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtUserFrom" runat="server" Enabled="True" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvUserFrom" runat="server" ControlToValidate="txtUserFrom"
                                        ErrorMessage="From is required." CssClass="error" Display="Dynamic" EnableClientScript="True">
                                    </asp:RequiredFieldValidator>
                                    <asp:AutoCompleteExtender ID="aceUserFrom" runat="server" ServiceMethod="GetEmployeesList"
                                        TargetControlID="txtUserFrom" CompletionListElementID="DivFrom" CompletionInterval="0"
                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                        CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedUserFromID">
                                    </asp:AutoCompleteExtender>
                                    <div id="DivFrom">
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight">To <span class="error">*</span></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="upUserTo" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtUserTo" runat="server" Enabled="True" TextMode="SingleLine"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvUserTo" runat="server" ControlToValidate="txtUserTo"
                                        ErrorMessage="To is required." CssClass="error" Display="Dynamic" EnableClientScript="True">
                                    </asp:RequiredFieldValidator>
                                    <asp:AutoCompleteExtender ID="aceUserTo" runat="server" ServiceMethod="GetEmployeesList"
                                        TargetControlID="txtUserTo" CompletionListElementID="DivTo" CompletionInterval="0"
                                        EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                                        CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                                        CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="SelectedUserToID">
                                    </asp:AutoCompleteExtender>
                                    <div id="DivTo">
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdRight"></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsActive" runat="server" Text="Active" Width="300px"></asp:CheckBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="tdRight"></td>
                        <td class="tdLeft">
                            <asp:UpdatePanel ID="UpdatePanel56" runat="server">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkIsResigned" runat="server" Text="Employee Resigned" Width="300px" AutoPostBack="true" OnCheckedChanged="chkIsResigned_CheckedChanged"></asp:CheckBox>
                                </ContentTemplate>
                            </asp:UpdatePanel>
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

                        <td class="tdRight">Property
                        </td>
                        <td class="tdLeft">
                            <asp:DropDownList ID="ddlSearchProperty" runat="server">
                            </asp:DropDownList>
                        </td>

                        <td class="tdRight">Date 
                        </td>
                        <td class="tdLeft">
                            <asp:TextBox ID="txtSearchDate" Enabled="false" runat="server" AutoPostBack="true" SkinID="small-textbox" OnTextChanged="txtStartDate_TextChanged"></asp:TextBox>
                            <asp:CalendarExtender ID="ceSearchDate" Format="dd/MM/yyyy"
                                runat="server" Enabled="True" TargetControlID="txtSearchDate" PopupButtonID="imgSearchDate">
                            </asp:CalendarExtender>
                            <asp:Image ID="imgSearchDate" runat="server" ImageUrl="~/App_Themes/Main/img/Calender.png" />
                        </td>
                        <td class="tdRight"></td>
                        <td>
                            <asp:Button ID="btnFind" AccessKey="F" runat="server" OnClick="btnFind_Click" ValidationGroup="Find" CssClass="button" Text="View"></asp:Button>
                        </td>
                    </tr>
                </table>

                <div class="gridscroll">
                    <asp:GridView SkinID="WithOutPaging" ID="gv_ApproverSubstitution" DataKeyNames="Setup_Approver_Substitution_Id" OnSelectedIndexChanged="gv_ApproverSubstitution_SelectedIndexChanged" AutoGenerateColumns="false" AutoGenerateSelectButton="True" EmptyDataText="No Data Found." runat="server">
                        <Columns>

                            <asp:BoundField DataField="Setup_Approver_Substitution_Id" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Branch_Id" HeaderText="Branch_Id" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="User_Id_From" HeaderText="User_Id_From" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="User_Id_To" HeaderText="User_Id_To" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:BoundField DataField="Branch_Name" HeaderText="Property" />
                            <asp:BoundField DataField="Start_Date" HeaderText="Start Date" DataFormatString="{0:dd/MM/yyyy}"/>
                            <asp:BoundField DataField="End_Date" HeaderText="End Date" DataFormatString="{0:dd/MM/yyyy}"/>
                            <asp:BoundField DataField="Is_Immediate" HeaderText="Start Immediate" />
                            <asp:BoundField DataField="Is_Resigned" HeaderText="Functional Code" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="From" HeaderText="From" />
                            <asp:BoundField DataField="To" HeaderText="To" />
                            <asp:BoundField DataField="Is_Closed" HeaderText="Closed" />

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
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="head">
    <script type="text/javascript">
        function SelectedUserFromID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtUserFrom.ClientID%>").val(name[1].trim())
            $("#<%=hdnFrom.ClientID%>").val(name[0].trim())
        }
        function SelectedUserToID(source, eventArgs) {

            var name = source._element.value.split(' | ');
            source._element.value = name[0].trim();
            $("#<%=txtUserTo.ClientID%>").val(name[1].trim())
            $("#<%=hdnTo.ClientID%>").val(name[0].trim())
        }
    </script>
</asp:Content>

