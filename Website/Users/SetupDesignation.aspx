<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupDesignation.aspx.cs" Inherits="Users_SetupDesignation" %>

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
                    <asp:HiddenField ID="hdnF_Code" runat="server"></asp:HiddenField>
                    <td class="tdRight  " style="width: 100px">Designation <span class="error">*</span> </td>
                    <td class="tdLeft" style="width: 350px">
                        <asp:TextBox ID="txtDesignation" runat="server" MaxLength="500"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvDesignation" runat="server" ControlToValidate="txtDesignation" ValidationGroup="Save"
                            ErrorMessage="Designation is required." CssClass="error" Display="Dynamic" EnableClientScript="false">
                        </asp:RequiredFieldValidator>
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
                <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="F_Code" AutoGenerateColumns="false"
                    EmptyDataText="No Data Found!" runat="server"
                    AllowPaging="false" AllowSorting="false" AutoGenerateSelectButton="True" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                        <asp:BoundField DataField="F_Code" HeaderText="F Code" />
                        <asp:BoundField DataField="Designation" HeaderText="Designation"/>
                        <asp:BoundField DataField="Active" HeaderText="Active" />
                        <asp:BoundField DataField="Created_By" HeaderText="Created By" />
                        <asp:BoundField DataField="Created_Date" HeaderText="Created Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                        <asp:BoundField DataField="Modified_By" HeaderText="Modified By" />
                        <asp:BoundField DataField="Modified_Date" HeaderText="Modified Date" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
