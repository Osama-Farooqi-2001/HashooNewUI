<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupGeneralTerms.aspx.cs" Inherits="Users_SetupGeneralTerms" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>Setup PO General Terms</p>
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
                    <td class="tdRight" style="width: 100px;">Terms <span class="error">*</span></td>
                    <td class="tdLeft" style="width: 12px !important;">

                        <asp:TextBox ID="txtTerm" runat="server"  TextMode="MultiLine" Width="380px" Height="65px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTerm" runat="server" ValidationGroup="Save" ControlToValidate="txtTerm" ErrorMessage="Term is required." CssClass="error" Display="Dynamic" EnableClientScript="True"></asp:RequiredFieldValidator>

                    </td>
                    <asp:HiddenField ID="ID" runat="server"></asp:HiddenField>
                    <td class="tdRight" style="width: 250px;">Description  </td>
                    <td class="tdLeft" style="width: 12px;">

                        <asp:TextBox ID="TextDescription" runat="server"  TextMode="MultiLine"></asp:TextBox>

                    </td>

                    <td class="tdRight">Default </td>
                    <td class="tdLeft">

                        <asp:CheckBox ID="chkbx_Default" runat="server" Checked="false" CssClass="checkbox" />

                    </td>

                    <td class="tdRight">Active </td>
                    <td class="tdLeft">

                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" CssClass="checkbox" />

                    </td>

                </tr>

            </table>
            <table id="tblbutton" width="100%">
                <tr>
                    <td style="text-align: right">&nbsp;
                        <asp:Button ID="btnSubmit" TabIndex="0" AccessKey="S" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSubmit_Click" />&nbsp;
                    </td>
                    <td style="text-align: left">&nbsp;
                        <asp:Button ID="btnReset" TabIndex="0" AccessKey="S" runat="server" Text="Reset" OnClick="btnReset_Click" />&nbsp;
                    </td>
                </tr>
            </table>

            <div class="gridscroll">
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="GeneralTermID" AutoGenerateColumns="false"
                    EmptyDataText="No Data Found!" runat="server"
                    AllowPaging="false" AllowSorting="false" AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <%--  <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                        <asp:BoundField DataField="GeneralTermID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField DataField="Terms" HeaderText="Terms" Visible='true' />
                        <asp:BoundField DataField="Description" HeaderText="Description" />
                        <asp:BoundField DataField="Is_Default" HeaderText="Default" />
                        <asp:BoundField DataField="Isactive" HeaderText="Active" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
