<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupCRCMapping.aspx.cs" Inherits="Users_SetupCRCMapping" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup CRC Mapping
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
                    <td class="tdRight" style="width: 460px;">Employee CRC <span class="error"> * </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtEmployeeCRC" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmployeeCRC" runat="server" ValidationGroup="Save" ControlToValidate="txtEmployeeCRC" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:HiddenField ClientIDMode="Static" ID="hdnID" runat="server"></asp:HiddenField>
                        <asp:AutoCompleteExtender ID="aceEmployeeCRC" runat="server" ServiceMethod="GetEmployeeCRCList"
                            TargetControlID="txtEmployeeCRC" CompletionListElementID="Div1" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div1">
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Budget CRC  <span class="error"> * </span>
                    </td>
                    <td class="tdLeft">
                        <asp:TextBox ID="txtBudgetCRC" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvBudgetCRC" runat="server" ValidationGroup="Save" ControlToValidate="txtBudgetCRC" InitialValue="" SetFocusOnError="true"></asp:RequiredFieldValidator>
                        <asp:AutoCompleteExtender ID="aceBudgetCRC" runat="server" ServiceMethod="GetBudgetCRCList"
                            TargetControlID="txtBudgetCRC" CompletionListElementID="Div2" CompletionInterval="0"
                            EnableCaching="True" MinimumPrefixLength="1" FirstRowSelected="true" CompletionListHighlightedItemCssClass="CompletionListHighlightedItemCssClass"
                            CompletionListItemCssClass="CompletionListItemCssClass" CompletionListCssClass="CompletionListCssClass"
                            CompletionSetCount="30" UseContextKey="false">
                        </asp:AutoCompleteExtender>
                        <div id="Div2">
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
                        <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" ValidationGroup="Save" runat="server" Text="Save" OnClick="btnSubmit_Click" />
                        &nbsp;
                    </td>
                    <td style="text-align: left">&nbsp;<asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset" OnClick="btnReset_Click" />
                    </td>
                </tr>
            </table>
            <table id="tblbutton" width="100%">
                <td style="text-align: left; width: 80px;">Budget CRC &nbsp;
                </td>
                <td style="text-align: left; width: 1%;">
                    <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                </td>
                <td style="text-align: left;">
                    <asp:Button ID="btnFind" TabIndex="0" AccessKey="S" runat="server" Text="Search" OnClick="btnFind_Click" />
                </td>
            </table>
            <div class="gridscroll">
                <asp:GridView ID="gvList" runat="server" Width="100%" EmptyDataText="No Data Found!" AutoGenerateSelectButton="true"
                    ShowFooter="False" AutoGenerateColumns="False" SkinID="WithOutPaging" GridLines="Horizontal"
                    OnSelectedIndexChanged="gvList_SelectedIndexChanged" OnRowCreated="gvList_RowCreated">
                    <Columns>
                        <asp:BoundField DataField="SNO" HeaderText="S. No."></asp:BoundField>
                        <asp:BoundField DataField="ID" HeaderText="ID"></asp:BoundField>
                        <asp:BoundField DataField="Budget_CRC" HeaderText="Budget CRC"></asp:BoundField>
                        <asp:BoundField DataField="Empolyee_CRC" HeaderText="Employee CRC"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_By" HeaderText="Prepared By"></asp:BoundField>
                        <asp:BoundField DataField="Prepared_Date" HeaderText="Prepared Date" DataFormatString="{0:dd/MM/yyyy}"></asp:BoundField>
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

