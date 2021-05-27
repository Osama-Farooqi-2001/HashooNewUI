<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeFile="SetupOutsourceService.aspx.vb" Inherits="SetupOutsourceService" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <%--<center> 
      
      <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>--%>
    <div class="content-header">
        <p>
            Outsource Service Setup</p>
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
            <td colspan="4">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <ContentTemplate>
                        <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 155px;">
                <span class="error"></span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                    <ContentTemplate>
                        <asp:TextBox Visible="false" ID="txtOutsourceServiceID" runat="server" SkinID="small-textboxNumeric"
                            ReadOnly="True"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvOutsourceServiceID" runat="server" CssClass="error"
                            EnableClientScript="False" Display="Dynamic" ErrorMessage="Outsource Service ID is required!"
                            ControlToValidate="txtOutsourceServiceID">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revOutsourceServiceID" runat="server" CssClass="error"
                            EnableClientScript="False" Display="Dynamic" ErrorMessage="Only Numeric values allowed!"
                            ControlToValidate="txtOutsourceServiceID" ValidationExpression="\d+">*</asp:RegularExpressionValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
            <td></td>
            <td></td>
        </tr>
        <tr>
            <td class="tdRight">
                Outsource Service <span class="error">*</span>
            </td>
            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <asp:TextBox ID="txtOutsourceServiceName" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvOutsourceServiceName" runat="server" ControlToValidate="txtOutsourceServiceName"
                            ErrorMessage="Outsource Service Name is required!" CssClass="error" Display="Dynamic"
                            EnableClientScript="False">*</asp:RequiredFieldValidator>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>

            <td class="tdRight">
                Expenditure Type 
            </td>

            <td class="tdLeft">
                <asp:UpdatePanel ID="UpdatePanel40" runat="server">
                    <ContentTemplate> 

                    <asp:DropDownList ID="ddlExpenditureType" runat="server">
                    </asp:DropDownList> 

                    </ContentTemplate>
                </asp:UpdatePanel>

            </td>

        </tr>
        <tr>
            <td class="tdCenter" colspan="4">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                    <ContentTemplate>
                        <asp:ValidationSummary ID="vs" runat="server" CssClass="error" ShowMessageBox="True">
                        </asp:ValidationSummary>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:UpdatePanel ID="UpdatePanel5" runat="server" style="display:inline;">
                    <ContentTemplate>
                        <asp:Button AccessKey="S" ID="btnSave" runat="server" CssClass="button" Text="Save">
                        </asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
                &nbsp;
                <asp:UpdatePanel ID="UpdatePanel66" runat="server" style="display:inline;">
                    <ContentTemplate>
                        <asp:Button AccessKey="R" ID="btnReset" runat="server" CssClass="button" Text="Reset"
                            OnClick="btnReset_Click"></asp:Button>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>
    <div class="clear">
    </div>
    <br />
    <div class="gridscroll">
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gv" runat="server" EmptyDataText="No Data Found!" SkinID="WithOutPaging"
                    AutoGenerateColumns="False" AllowPaging="false" AllowSorting="false" DataKeyNames="Outsource_Service_ID">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Select" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Outsource_Service_ID" HeaderText="ID"></asp:BoundField>
                        <asp:BoundField DataField="Outsource_Service_Name" HeaderText="Outsource Service"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_ID" HeaderText="Expenditure Type ID"></asp:BoundField>
                        <asp:BoundField DataField="Expenditure_Type_Name" HeaderText="Expenditure Type"></asp:BoundField>
                        
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
