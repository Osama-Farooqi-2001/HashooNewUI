<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupCRC.aspx.cs" Inherits="Users_SetupCRC" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <script type="text/javascript">
        function Region(source, eventArgs) {
            var myhdnField = document.getElementById('<%= hdnRegion.ClientID%>');
            myhdnField.value = eventArgs.get_value();
            console.log(myhdnField);
        }
        function Business(source, eventArgs) {
            var myhdnField = document.getElementById('<%= hdnBusiness.ClientID%>');
            myhdnField.value = eventArgs.get_value();
            console.log(myhdnField);
        }
        function Department(source, eventArgs) {
            var myhdnField = document.getElementById('<%= hdnDepartment.ClientID%>');
            myhdnField.value = eventArgs.get_value();
            console.log(myhdnField);
        }
    </script>
    <div class="content-header">
        <p>
            Setup CRC
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table id="tblListContent" align="center" class="tbl-content">
                <tr>
                    <td colspan="4" class="tdCenter">
                        <asp:Label ID="LblError" runat="server" CssClass="error" Style="color: Red;"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight" style="width: 460px;">Region <span class="error"> * </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtRegionName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ValidationGroup="Save" ControlToValidate="txtRegionName" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:HiddenField ClientIDMode="Static" ID="hdnRegion" runat="server"></asp:HiddenField>
                        <asp:AutoCompleteExtender ID="aceRegionName" runat="server" ServiceMethod="GetRegionCodeList"
                            TargetControlID="txtRegionName" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="Region">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Business <span class="error"> * </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBusinessUnitName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBusiness" runat="server" ValidationGroup="Save" ControlToValidate="txtBusinessUnitName" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:HiddenField ClientIDMode="Static" ID="hdnBusiness" runat="server"></asp:HiddenField>
                        <asp:AutoCompleteExtender ID="aceBusinessUnitName" runat="server" ServiceMethod="GetBusinessUnitCodeList"
                            TargetControlID="txtBusinessUnitName" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="Business">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Department <span class="error"> * </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtDepartmentName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDepartment" runat="server" ValidationGroup="Save" ControlToValidate="txtDepartmentName" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:HiddenField ClientIDMode="Static" ID="hdnDepartment" runat="server"></asp:HiddenField>
                        <asp:AutoCompleteExtender ID="aceDepartmentName" runat="server" ServiceMethod="GetCRCCodeList"
                            TargetControlID="txtDepartmentName" CompletionListElementID="Div3" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false" OnClientItemSelected="Department">
                        </asp:AutoCompleteExtender>
                        <div id="Div3">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Active
                    </td>
                    <td class="tdLeft">
                        <asp:CheckBox ID="chkIsActive" Checked="true" runat="server" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" width="100%">
                <tr>
                    <td style="text-align: right; width: 48%;">
                        <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSubmit_Click" />&nbsp;
                    </td>
                    <td style="text-align: left">&nbsp;<asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" width="100%">
                <tr>
                    <td style="text-align: left; width: 30px;">
                        CRC &nbsp;
                    </td>
                    <td style="text-align: left; width: 1%;">
                        <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                    </td>
                    <td style="text-align: left">
                        <asp:Button ID="btnFind" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnFind_Click" />
                    </td>
                </tr>
            </table>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!" AutoGenerateSelectButton="true"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal" OnSelectedIndexChanged="gvList_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                        <asp:BoundField DataField="Region_Code" HeaderText="Region Code"></asp:BoundField>
                        <asp:BoundField DataField="Region_Name" HeaderText="Region"></asp:BoundField>
                        <asp:BoundField DataField="BusinessUnitCode" HeaderText="Business Code"></asp:BoundField>
                        <asp:BoundField DataField="Business_Unit_Name" HeaderText="Business"></asp:BoundField>
                        <asp:BoundField DataField="DeptCode" HeaderText="Department Code"></asp:BoundField>
                        <asp:BoundField DataField="Name" HeaderText="Department"></asp:BoundField>
                        <asp:BoundField DataField="Modified_By" HeaderText="Modified By"></asp:BoundField>
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
                        <asp:BoundField DataField="IsActive" HeaderText="Active"></asp:BoundField>
                    </Columns>
                    <EmptyDataRowStyle CssClass="emptyrow" />
                    <HeaderStyle CssClass="headerstyle2" />
                    <FooterStyle CssClass="footerstyle"></FooterStyle>
                    <EditRowStyle CssClass="editrowstyle"></EditRowStyle>
                    <SelectedRowStyle CssClass="selectedrowstyle"></SelectedRowStyle>
                    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center"></PagerStyle>
                </asp:GridView>
            </div>
            <div style="margin-top: 20px; margin-bottom: 70px;" align="center">
                <asp:Button ID="btnFirst" runat="server" Text="First" CommandName="First" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnPrevious" runat="server" Text="Previous" CommandName="Previous"
                    OnCommand="ChangePage" Visible="False" />
                <asp:Button ID="btnNext" runat="server" Text="Next" CommandName="Next" OnCommand="ChangePage"
                    Visible="False" />
                <asp:Button ID="btnLast" runat="server" Text="Last" CommandName="Last" OnCommand="ChangePage"
                    Visible="False" />
                <br />
                <br />
                <asp:Label ID="lblPageText1" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> Page </asp:Label>
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
                <asp:Label ID="lblPageText2" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#3495D0"> of </asp:Label>
                <asp:Label ID="lbltotalPages" runat="server" CssClass="label" Visible="False" BackColor="Transparent"
                    BorderColor="Transparent" ForeColor="#5c5c5c"></asp:Label>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

