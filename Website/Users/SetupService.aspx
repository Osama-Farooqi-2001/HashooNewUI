<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupService.aspx.vb" Inherits="WebInventory_SetupService" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>

    
    <div class="content-header" style="padding-top:-10px">
        <p>Service Setup</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with <span class="error">*</span> are mandatory</span>
            </td>
        </tr>
    </table>
    <table class="tbl-content" border="0">
     <tr>
        <td colspan="3">    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        </td>
        </tr>
        <tr>
            <td class="tdRight" style="width:155px;"> <span class="error"></span>
            </td>
            <td colspan="3">

                <asp:TextBox ID="txtServiceID" Visible="false" runat="server" SkinID="small-textboxNumeric"
                    ReadOnly="true" MaxLength="5"></asp:TextBox>
                <asp:RegularExpressionValidator ID="revServiceID" runat="server" CssClass="error"
                    ControlToValidate="txtServiceID" Display="Dynamic" ErrorMessage="Only Numeric values allowed."
                    EnableClientScript="False" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                <asp:RequiredFieldValidator ID="rfvServiceID" runat="server" CssClass="error" ControlToValidate="txtServiceID"
                    Display="Dynamic" ErrorMessage="Service ID is required" EnableClientScript="False">*</asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Service <span class="error">*</span>
            </td>
            <td >

                <asp:TextBox ID="txtServiceName" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvServiceName" runat="server" ErrorMessage="Service Name is required!"
                    CssClass="error" Display="Dynamic" ControlToValidate="txtServiceName" EnableClientScript="False">*</asp:RequiredFieldValidator>
            </td>
        
       
            <td class="tdRight">Description
            </td>
            <td>
                <asp:TextBox ID="txtServiceDescription" runat="server"
                    MaxLength="255"></asp:TextBox>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" AccessKey="S" runat="server" CssClass="Button" Text="Save"></asp:Button>
                &nbsp;
                <asp:Button ID="btnReset" AccessKey="R" runat="server" CssClass="Button" Text="Reset"></asp:Button>
            </td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView ID="GridView1" SkinID="WithOutPaging" DataKeyNames="ID" AutoGenerateColumns="false"
           EmptyDataText="No Data Found!" runat="server"
            AllowPaging="false" AllowSorting="false">
            <Columns>
                   <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit" CausesValidation="false"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                <asp:BoundField DataField="ID" HeaderText="ID" />
                <asp:BoundField DataField="Cost_Centre_Code" HeaderText="Cost Centre Code" Visible='false' />
                <asp:BoundField DataField="Name" HeaderText="Service" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="COA_ID" HeaderText="COA ID" Visible='false' />
                <asp:BoundField DataField="COA_Name" HeaderText="COA Name" Visible='false' />
            </Columns>
        </asp:GridView>
    </div>
  </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

<%--<asp:Content ID="Content5" runat="server" ContentPlaceHolderID="head">
</asp:Content>
--%>