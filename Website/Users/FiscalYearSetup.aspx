<%@ Page Language="VB" AutoEventWireup="false" CodeFile="FiscalYearSetup.aspx.vb" MasterPageFile="../MasterPage.master" Inherits="FiscalYearSetup" Title="Setup Financial Year Date" %>

<asp:Content ContentPlaceHolderID="bodyContentPlaceHolder" runat="Server">
  <asp:UpdatePanel ID="updtMeasurment" runat="server">
        <ContentTemplate>
  
    <div class="content-header">
        <p>Financial Year Date Setup</p>
    </div>
    <table style="width: 100%; position: relative; top: -11px;">
        <tr>
            <td class="req-msg" colspan="10" align="right">
                <span>Fields marked with * are mandatory</span>
            </td>
        </tr>
    </table>
    <table class="tbl-content">
       <tr>
        <td colspan="4">    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
        </td>
        </tr>
        <tr>
            <td class="tdRight" style="width:155px;">Start Date <span class="error">*</span></td>
            <td>
                <asp:TextBox ID="txtStartDate" runat="server" SkinID="small-textbox" ReadOnly="true"></asp:TextBox>
            </td>

            <td class="tdRight">End Date <span class="error">*</span></td>
            <td>
                <asp:TextBox ID="txtEndDate" runat="server" SkinID="small-textbox" ReadOnly="true"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td class="tdRight">Title <span class="error">*</span></td>
            <td>
                <asp:TextBox ID="txtTitle" runat="server" ToolTip="Like: 2011-2012" SkinID="small-textbox" ReadOnly="True"></asp:TextBox>
            </td>
        </tr>
    </table>
    <table cellpadding="0" cellspacing="0" width="100%">
        <tr>
            <td align="center">
                <asp:Button ID="btnSave" runat="server" CssClass="button" Width="170px" Text="Setup New Financial Year" OnClientClick="return confirm('Are you sure to open new financial year?');" /></td>
        </tr>
    </table>
    <div class="clear"></div>
    <br />
    <div class="gridscroll">
        <asp:GridView ID="grdFiscalYearSetup" runat="server" AutoGenerateColumns="False" SkinID="WithOutPaging">
            <Columns>
                <asp:BoundField DataField="Financial_Year_ID" HeaderText="Financial Year ID" />
                <asp:BoundField DataField="Title" HeaderText="Title" />
                <asp:BoundField DataField="Start_Date" HeaderText=" Start Date " DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="End_Date" HeaderText=" End Date " DataFormatString="{0:dd/MM/yyyy}" />
            </Columns>
        </asp:GridView>
    </div>
      </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
