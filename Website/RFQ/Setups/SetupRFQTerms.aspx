<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SetupRFQTerms.aspx.cs" Inherits="RFQ_Setups_SetupRFQTerms" %>

<asp:Content ID="Content4" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup RFQ Terms
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" style=" text-align:right" >
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>

    <table class="tbl-content">
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="upError" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight">
                Terms Conditions
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upTermsConditions" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnRFQTermID"  runat="server" ></asp:HiddenField>
                        <asp:TextBox ID="txtTermsConditions" runat="server" MaxLength="50" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID ="rfvTermsConditions" runat="server" ControlToValidate="txtTermsConditions" SetFocusOnError="true" >*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td class="tdRight">
                Active 
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="upIsActive" runat="server">
                    <ContentTemplate>
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" ></asp:CheckBox>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table style="width:100%;text-align:center" >
        <tr>
            <td colspan="4">
                <asp:UpdatePanel ID="UpButtons" runat="server">
                    <ContentTemplate>
                        <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset" OnClick="btnReset_Click" CausesValidation="false"></asp:Button>
                        <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button" OnClick="btnSave_Click"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div>
        <asp:UpdatePanel ID="upGrid" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvList" SkinID="WithOutPaging" AutoGenerateSelectButton="true" OnRowCommand="gvList_RowCommand" DataKeyNames="RFQ_Terms_ID" runat="server" EmptyDataText="No Data Found!" >
                    <Columns>
                        <asp:BoundField HeaderText="Terms Conditions" DataField="Terms_Conditions" />
                        <asp:BoundField HeaderText="Active" DataField="Is_Active" />
                        <asp:BoundField HeaderText="Created By ID" DataField="Created_By_ID" />
                        <asp:BoundField HeaderText="Created By Name" DataField="Created_By_Name" />
                        <asp:BoundField HeaderText="Created Date" DataField="Created_By_Date" DataFormatString="{0:dd/MM/yyyy}" />
                        <asp:BoundField HeaderText="Modified By ID" DataField="Modified_By_ID" />
                        <asp:BoundField HeaderText="Modified By Name" DataField="Modified_By_Name" />
                        <asp:BoundField HeaderText="Modified Date" DataField="Modified_By_Date" DataFormatString="{0:dd/MM/yyyy}" />
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

