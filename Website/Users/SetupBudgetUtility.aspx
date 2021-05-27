<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" EnableViewStateMac="true"
    CodeFile="SetupBudgetUtility.aspx.cs" Inherits="Users_SetupBudgetUtility" %>

<asp:Content ID="Content5" ContentPlaceHolderID="BodyContentPlaceHolder" runat="Server">
    <div class="content-header">
        <p>
            Setup Budget Import Utility
        </p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg"  align="left">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <table class="tbl-content">
        <tr>
            <td  colspan="2"  style="text-align:center;">
                <span style="font-size:15px; color:#53539E;">Before uploading Excel Based Budget, please make sure that is no duplicated / existing Budgets mentioned in the Excel file.</span>
            </td>
        </tr>
        <tr>
            <td>&nbsp;&nbsp;</td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblerror" runat="server" CssClass="error"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="tdRight" style="width: 660px">
                <asp:FileUpload ID="fuAttachmentAdd" runat="server" Width="250px" />
            </td>
            <td class="tdLeft">
                <%--<asp:UpdatePanel ID="upButton" runat="server">
                    <ContentTemplate>--%>
                <asp:Button ID="btnImport" runat="server" Text="Import" OnClick="btnImport_Click" />
                <%--</ContentTemplate>
                </asp:UpdatePanel>--%>
            </td>
        </tr>
    </table>
    <div>
        <asp:UpdatePanel ID="upButton" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvlist" runat="server" SkinID="WithOutPaging"  Width="100%"  
                   onrowdatabound="gvlist_RowDataBound">
                    <Columns> 
                    <asp:BoundField DataField="CRC Combination" HeaderText="CRC" />
                  <asp:BoundField DataField="PRJ_PRJNAM" HeaderText="Project Name" />
                  <asp:BoundField DataField="Uni Bank GL Cobination" HeaderText="SL Code" />
                  <asp:BoundField DataField="Item Description" HeaderText="Budget Description" />
                  <asp:BoundField DataField="BPN_YEAR" HeaderText="Budget Year Date" />
                  <asp:BoundField DataField="Full Figure" HeaderText="Budget Amount" />
                    
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
