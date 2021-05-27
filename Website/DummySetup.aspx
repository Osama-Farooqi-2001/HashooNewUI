<%@ Page Language="VB" AutoEventWireup="false" CodeFile="DummySetup.aspx.vb" Inherits="DummySetup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>

<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="lblerror" runat="server" Text=""></asp:Label>
    <asp:sqldatasource ID="Sqldatasource1" runat="server" 
            ConnectionString="Data Source=Admin-PC;Initial Catalog=ComstarISA_ERP;Persist Security Info=True;User ID=sa;Password=default1" 
            ProviderName="System.Data.SqlClient" 
            SelectCommand="select distinct User_ID,Password,isnull(Email,'')Email,replace(IsNull(First_Name,'')+' '+Isnull(Middle_Name,'')+' '+Isnull(Last_Name,''),'  ',' ')FullName,CNIC_No from mastersetup.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER where User_ID is not null and User_ID not in (select UserName as User_ID from ERPMembership.dbo.aspnet_CustomProfile)"></asp:sqldatasource>
    <asp:LoginName ID="LoginName1" runat="server" />
        <asp:LoginStatus ID="LoginStatus1" runat="server" />
    UserID<asp:TextBox ID="txtUser" runat="server" Text=""></asp:TextBox><br />
    DisplayName:<asp:TextBox ID="txtDisplayName" runat="server" Text=""></asp:TextBox><br />
    <asp:Button ID="btnAddUser" runat="server"  Text="Add User" />
    <asp:Button id="btnCreateRole" runat="server" Text="CreateRole" />
    <asp:Button id="btnGetPassword" runat="server" Text="GetPassword"/>
    <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
    </div>
    </form>
</body>
</html>
