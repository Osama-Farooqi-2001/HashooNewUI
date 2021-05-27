<%@ Page Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="UserPendingCountReport.aspx.vb" Inherits="UserPendingCountReport"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="BodyContentPlaceHolder" Runat="Server">

             <div class="content-header">
                <p>
                    User Action Items Report</p>
            </div>
         
            <div class="tbl-content" style="padding: 0px;">
          <table class="tbl-content-cms">
                    <tbody>
                            <tr>
                <td colspan="4">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                <asp:Label ID="lblerror" runat="server" CssClass="error" style="color:Red;"></asp:Label>
                </ContentTemplate>
                </asp:UpdatePanel>
                </td>
                    </tr>
        <tr>
            <td class ="tdRight"  >User</td>
            <td class ="tdLeft"  style="width:200px" >
                <asp:UpdatePanel id="UpdatePanel11" runat="server">
                    <contenttemplate>
                        <asp:DropDownList id="ddlUserID" runat="server" cssClass="select"></asp:DropDownList> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
            </td>
              <td class="tdLeft" >
                <asp:UpdatePanel id="UpdatePanel27" runat="server">
                    <contenttemplate>
                        <asp:Button id="btnSearch" onclick="btnSearch_Click" runat="server" CssClass="button" Text="View" ></asp:Button> 
                    </contenttemplate> 
                </asp:UpdatePanel> 
           </td>

       </tr>
  </table>
  </div>
  

    <br />

     <div class="clear">
        </div>
        <br />


 <div class="gridscroll" align="center" style="width:100%; ">
    <table>
    <tr>
    <td>
          <asp:UpdatePanel id="UpdatePanel17" runat="server">
                    <contenttemplate>
<asp:GridView id="gvList" SkinID="WithOutPaging" runat="server" Width="100%"  AutoGenerateColumns="False" AutoGenerateSelectbutton="False" showfooter="False" EmptyDataText="No Data Found!" GridLines="None" >
<Columns>
<asp:BoundField DataField="Transaction_Name" HeaderText="Transactions"></asp:BoundField>
<asp:BoundField DataField="Count" HeaderText="Action Items"></asp:BoundField>
</Columns>
</asp:GridView> 
</contenttemplate> 
             </asp:UpdatePanel> 
        </td>
    </tr>
    </table>
    </div>

</asp:Content>

