<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterCountrySetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="MasterCountrySetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

  
    <div class="content-header">
        <p>Country Setup</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with <span class="error">*</span> are mandatory</span>
            </td>
        </tr>
    </table>
    <table class="tbl-content">
  <tr>
        <td colspan="2">    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        </td>
        </tr>
              <tr>

            <td class="tdRight" style="width:155px;"><span class="error"></span></td>
            <td>

                <asp:TextBox ID="txtCountryID" Visible="false" runat="server" SkinID="small-textboxNumeric" MaxLength="5" ReadOnly="True"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revCountryID" runat="server" CssClass="error" ControlToValidate="txtCountryID"
                    Display="Dynamic" ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvCountryID" runat="server" CssClass="error" ControlToValidate="txtCountryID"
                    Display="Dynamic" ErrorMessage="ID is required." EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>
        </tr>
        <tr>
            <td class="tdRight">Country <span class="error">*</span></td>
            <td>

                <asp:TextBox ID="txtCountryName" runat="server" ></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvCountryName" runat="server" ControlToValidate="txtCountryName" ErrorMessage="Country is required." CssClass="error" EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>
        </tr>
        <tr>
            <td class="tdRight">Active</td>
            <td>

                <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" />

            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" ></asp:Button>
                &nbsp;
                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView ID="GridView1" runat="server" SkinID="WithOutPaging" DataKeyNames="Country_ID" AutoGenerateColumns="False" HorizontalAlign="Center"  EmptyDataText="No Data Found!">
            <Columns>
                   <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                <asp:BoundField HeaderText="ID" DataField="Country_ID" />
                <asp:BoundField HeaderText="Country" DataField="Country_Name" />
                <asp:BoundField HeaderText="Active" DataField="IsActive" />
            </Columns>
        </asp:GridView>
    </div>
      </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
