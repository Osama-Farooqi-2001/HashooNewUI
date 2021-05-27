<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="CreditTerm.aspx.cs" Inherits="Users_CreditTerm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>Setup Credit Terms</p>
    </div>
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <table style="width: 100%; position: relative; top: -11px;">
                <tr>
                    <td class="req-msg" colspan="10" align="right">
                        <span>Fields marked with * are mandatory</span>
                    </td>
                </tr>
            </table>

            <table class="tbl-content" border="0">
                <tr>
                    <td colspan="4">


                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>


                    </td>
                </tr>
                <tr>
                    <td class="tdRight">Days <span class="error">*</span></td>
                    <td style="width: 400px;">

                        <asp:TextBox ID="txtDays" runat="server" SkinID="small-textboxNumeric" MaxLength="3"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="rfvTerm" runat="server" ValidationGroup="Save" ControlToValidate="txtDays" ErrorMessage="Days is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>
                        <asp:FilteredTextBoxExtender ID="fteEmployeeID" runat="server" TargetControlID="txtDays"
                            FilterType="Numbers">
                        </asp:FilteredTextBoxExtender>
                    </td>
                    <asp:HiddenField ID="ID" runat="server"></asp:HiddenField>
                    <td class="tdRight">Description  </td>
                    <td>

                        <asp:TextBox ID="TextDescription" TextMode="MultiLine" runat="server"></asp:TextBox>

                    </td>

                </tr>

            </table>
            <table id="tblbutton" width="100%">
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSubmit_Click" />&nbsp;
                    </td>
                    <td style="text-align: left">
                        <asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset" OnClick="btnReset_Click" />&nbsp;
                    </td>
                </tr>
            </table>

            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="CreditTermID" AutoGenerateColumns="false"
                    EmptyDataText="No Data Found!" runat="server"
                    AllowPaging="false" AllowSorting="false" AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="CreditTermID" HeaderText="ID" />
                        <asp:BoundField DataField="CreditDays" HeaderText="Days" Visible='true' />
                        <asp:BoundField DataField="Description" HeaderText="Description" />
                        <asp:BoundField DataField="Created_By_ID" HeaderText="Created By" />
                        <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField DataField="Modified_By_ID" HeaderText="Modified By" />
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy}" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
