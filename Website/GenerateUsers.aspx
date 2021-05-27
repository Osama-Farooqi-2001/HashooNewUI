<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GenerateUsers.aspx.vb" Inherits="GenerateUsers"  %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
          <link id="Link1"   type="text/css" href="~/StyleSheet.css" rel="stylesheet" media="screen" runat="server" />
     <!--[if lt IE 7]>
    <link runat="server" rel="stylesheet" href="~/scripts/menu/CSS/BrowserSpecific/IEMenu6.css" type="text/css" id="IEMenu6CSS" />
    <![endif]-->        
</head>
<body>
    <form id="form1" runat="server">
     <ajaxToolkit:ToolkitScriptManager runat="Server" ID="ToolkitScriptManager1" >
         <Scripts>
        <asp:ScriptReference Path="~/scripts/jquery.min.js" />
        <asp:ScriptReference Path="~/scripts/plugins/menu/js/superfish.js" />
        <asp:ScriptReference Path="~/scripts/plugins/jquery.blockUI.js" />
        <asp:ScriptReference Path="~/scripts/plugins/jquery.marquee.js" />
    </Scripts>
     </ajaxToolkit:ToolkitScriptManager>
     <asp:sqldatasource ID="Sqldatasource1" runat="server" 
            ConnectionString="Data Source=Admin-PC;Initial Catalog=ISA_ERP;Persist Security Info=True;User ID=sa;Password=default1" 
            ProviderName="System.Data.SqlClient" 
            
         SelectCommand="select distinct User_ID,Password,isnull(Email,'')Email,replace(IsNull(First_Name,'')+' '+Isnull(Middle_Name,'')+' '+Isnull(Last_Name,''),'  ',' ')FullName,CNIC_No,IsActive from mastersetup.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER where User_ID is not null and User_ID not in (select UserName as User_ID from ERPMembership.dbo.aspnet_CustomProfile Where CompanyID=1);SELECT @TOT=@@ROWCOUNT;">
         <SelectParameters>
             <asp:Parameter Direction="Output" Name="TOT" Type="Int32" Size="4" />
         </SelectParameters>
     </asp:sqldatasource>
     <asp:sqldatasource ID="Sqldatasource2" runat="server" 
            ConnectionString="Data Source=Admin-PC;Initial Catalog=ISA_ERP;Persist Security Info=True;User ID=sa;Password=default1" 
            ProviderName="System.Data.SqlClient" 
            
         SelectCommand="select distinct User_ID,Password,isnull(Email,'')Email,replace(IsNull(First_Name,'')+' '+Isnull(Middle_Name,'')+' '+Isnull(Last_Name,''),'  ',' ')FullName,CNIC_No,IsActive from mastersetup.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER where User_ID is not null;SELECT @TOT=@@ROWCOUNT;">
         <SelectParameters>
             <asp:Parameter Direction="Output" Name="TOT" Type="Int32" Size="4" />
         </SelectParameters>
     </asp:sqldatasource>
            <asp:sqldatasource ID="SDSProfile" runat="server" 
            ConnectionString="<%$ ConnectionStrings:MembershipConnectionString %>" 
            
         SelectCommand="select * aspnet_CustomProfile " DeleteCommand="delete from aspnet_CustomProfile where username=@username
">
                <DeleteParameters>
                    <asp:Parameter Name="username" />
                </DeleteParameters>
         
     </asp:sqldatasource> 
     <asp:UpdateProgress ID="UpdateProgress1"  runat="server">
            <ProgressTemplate >
               <div class="UpdateProgress1"  id="Div1" >
                    <asp:image ID="imgLoadingbar" runat="server" ImageUrl="~/images/ajax-loader.gif" /><br />Processing...
                </div>
            </ProgressTemplate>
            </asp:UpdateProgress>
     <asp:UpdatePanel ID="updpnl" runat="server">
     <ContentTemplate>
     
     
 <asp:GridView ID="grdView1" runat="server" AllowPaging="True" 
         AutoGenerateColumns="False" CellPadding="4" DataSourceID="Sqldatasource1" 
         ForeColor="#333333" GridLines="None">
     <RowStyle BackColor="#EFF3FB" />
     <Columns>
         <asp:BoundField DataField="User_ID" HeaderText="User_ID" 
             SortExpression="User_ID" />
         <asp:BoundField DataField="Email" HeaderText="Email" ReadOnly="True" 
             SortExpression="Email" />
         <asp:BoundField DataField="FullName" HeaderText="FullName" ReadOnly="True" 
             SortExpression="FullName" />
         <asp:BoundField DataField="CNIC_No" HeaderText="CNIC_No" 
             SortExpression="CNIC_No" />
     </Columns>
     <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
     <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
     <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
     <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
     <EditRowStyle BackColor="#2461BF" />
     <AlternatingRowStyle BackColor="White" />
     </asp:GridView>           
     Total:<asp:Label ID="lblTotal" runat="server" Text="" Font-Bold="True"></asp:Label>
     <br />
     <asp:Button ID="btnExecute" runat="server" text="Generate Users" />
     <asp:Button ID="btnUpdateActivation" runat="server" Text="Update Activation" />
</ContentTemplate>
     </asp:UpdatePanel>
    </form>
</body>
</html>
