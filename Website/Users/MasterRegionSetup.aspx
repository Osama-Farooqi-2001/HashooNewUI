<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterRegionSetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="MasterRegionSetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
   
    <div class="content-header">
        <p>Region Setup</p>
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
        <td colspan="4">    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        </td>
        </tr>
        <tr>
            <td class="tdRight" style="width:155px;"> <span class="error"></span></td>
            <td colspan="3">
                <asp:TextBox ID="txtRegionID" runat="server" Visible="false" SkinID="small-textboxNumeric" MaxLength="5" ReadOnly="True"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revRegionID" runat="server" CssClass="error" ControlToValidate="txtRegionID"
                    Display="Dynamic" ErrorMessage="Only Numeric values allowed." EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvRegionID" runat="server" CssClass="error" ControlToValidate="txtRegionID"
                    Display="Dynamic" ErrorMessage="ID is required." EnableClientScript="False">*</asp:RequiredFieldValidator>
            </td>

        </tr>
        <tr>
            <td class="tdRight">Region <span class="error">*</span></td>
            <td>

                <asp:TextBox ID="txtRegionName" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvRegionName" runat="server" ControlToValidate="txtRegionName" ErrorMessage="Region is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>

                <td class="tdRight">Country <span class="error">*</span></td>
            <td  style="padding-right:200px">

                <asp:DropDownList ID="ddlCountry" runat="server">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry" ErrorMessage="Country is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>
        </tr>
        <tr>

        <td class="tdRight">Region Code</td>
            <td>
                <asp:TextBox ID="txtRegionCode" runat="server"></asp:TextBox>
            </td>

            <td class="tdRight">Active</td>
            <td>
                <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" />
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" AccessKey="S" runat="server" Text="Save" CssClass="button"></asp:Button>
                &nbsp;
                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="button" Text="Reset"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView ID="GridView1" runat="server" SkinID="WithOutPaging" DataKeyNames="Region_ID" AutoGenerateColumns="False" EmptyDataText="No Data Found!" GridLines="None">
            <Columns>
                   <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                <asp:BoundField HeaderText="ID" DataField="Region_ID" />
                <asp:BoundField HeaderText="Region" DataField="Region_Name" />
                <asp:BoundField HeaderText="Country ID" DataField="Country_ID" />
                <asp:BoundField HeaderText="Country" DataField="Country_Name" />
                <asp:BoundField HeaderText="Region Code" DataField="Region_Code" />
                <asp:BoundField HeaderText="Active" DataField="IsActive" />
            </Columns>
        </asp:GridView>
    </div>
      </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
