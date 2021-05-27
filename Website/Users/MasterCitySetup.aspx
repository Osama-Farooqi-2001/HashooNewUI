<%@ Page Language="VB" AutoEventWireup="false" CodeFile="MasterCitySetup.aspx.vb"
    MasterPageFile="../MasterPage.master" Inherits="MasterCitySetup" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

    <div class="content-header">
        <p>City Setup</p>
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
            <td class="tdRight" style="width:155px;"> <span class="error"></span>
            </td>
            <td colspan="3">
                <asp:TextBox Visible="false" ID="txtCityID" runat="server" SkinID="small-textboxNumeric" MaxLength="5"
                    ReadOnly="True"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revCityID" runat="server" CssClass="error" ControlToValidate="txtCityID"
                    Display="Dynamic" ErrorMessage="Only Numeric value allowed!" EnableClientScript="False"
                    ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvCityID" runat="server" CssClass="error" ControlToValidate="txtCityID"
                    Display="Dynamic" ErrorMessage="ID is required!" EnableClientScript="False">*</asp:RequiredFieldValidator>
            </td>

          
        </tr>
        <tr>

          <td class="tdRight">City <span class="error">*</span>
            </td>
            <td  >

                <asp:TextBox ID="txtCityName" runat="server"  ></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvCityName" runat="server" ControlToValidate="txtCityName"
                    ErrorMessage="City is required!" CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>
            </td>
            <td class="tdRight">Country <span class="error">*</span>
            </td>
            <td style="padding-right:200px">

                <asp:DropDownList ID="ddlCountryName" runat="server"   >
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvCountryName" runat="server" ControlToValidate="ddlCountryName"
                    ErrorMessage="Country is required!" CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>

          
        </tr>
        <tr>
          <td class="tdRight">Region <span class="error">*</span>
            </td>
            <td>

                <asp:DropDownList ID="ddlRegion" runat="server"  >
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfvRegion" runat="server" ControlToValidate="ddlRegion"
                    ErrorMessage="Region is required." CssClass="error" Display="Dynamic" EnableClientScript="False">*</asp:RequiredFieldValidator>

            </td>
            <td class="tdRight">Active
            </td>
            <td>

                <asp:CheckBox ID="chkIsActive" runat="server" CssClass="checkbox" Checked="true" />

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
    <table style="margin-left: 15px;">
        <tr>
            <td class="tdRight">City
            </td>
            <td>
                <asp:TextBox ID="txtFind" runat="server" MaxLength="50"></asp:TextBox>
                <asp:Button ID="btnFind" AccessKey="F" runat="server" CssClass="button" Text="View"
                    OnClick="btnFind_Click"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView ID="GridView1" runat="server" DataKeyNames="City_ID" SkinID="WithOutPaging"
            AutoGenerateColumns="False"  EmptyDataText="No Data Found!">
            <Columns>
            <asp:TemplateField>
            <ItemTemplate>
           <asp:LinkButton ID="lnkbtn" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton> 
            </ItemTemplate>
            </asp:TemplateField>


                <asp:BoundField HeaderText="ID" DataField="City_ID" />
                <asp:BoundField HeaderText="City" DataField="City_Name" />
              <%--  <asp:BoundField HeaderText="Country ID" DataField="Country_ID" ConvertEmptyStringToNull="false" />--%>
                <asp:BoundField HeaderText="Country" DataField="Country_Name" />
             <%--   <asp:BoundField HeaderText="Region ID" DataField="Region_ID" />--%>
                <asp:BoundField HeaderText="Region" DataField="Region_Name" />
                <asp:BoundField HeaderText="Active" DataField="IsActive" />
            </Columns>
        </asp:GridView>
    </div>
      </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
