Imports System.Data
Imports System.Web.Security
Imports System
Imports System.Data.SqlClient
Imports Security.SecurityDAL


Partial Class DummySetup
    Inherits System.Web.UI.Page
    
    Private _cls As clsSetup
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            _cls = New clsSetup

            If User.Identity.Name <> "" Then


                Dim _myTable As DataTable
                _myTable = _cls.QueryTable("select USER_ID ,is_Enable from SETUP_USERS_DETAIL WHERE 1=1 and User_ID  ='" + User.Identity.Name + "'")

                If (_myTable.Rows(0)(1) = "0") Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../dashboard.aspx'</Script>")
                Else
                    Me.txtUser.Text = String.Format("{0:dd/MMM/yyyy}", Me.txtUser.Text)
                    Response.Write("HTTP_VIA " & HttpContext.Current.Request.ServerVariables("HTTP_VIA") & "</br>")
                    Response.Write("HTTP_X_FORWARDED_FOR " & HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR") & "</br>")
                    Response.Write("REMOTE_ADDR " & HttpContext.Current.Request.ServerVariables("REMOTE_ADDR") & "</br>")
                    Response.Write("X-Real-IP " & HttpContext.Current.Request.ServerVariables("X-Real-IP") & "</br>")
                    Dim strHostName As String = System.Net.Dns.GetHostName()
                    Response.Write("HostName" & strHostName & "</br>")
                    Dim clientIPAddress As String = System.Net.Dns.GetHostAddresses(strHostName).GetValue(1).ToString()
                    Response.Write("ClientIP " & clientIPAddress & "</br>")
                End If
            Else

                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../login.aspx'</Script>")

            End If
        End If

    End Sub

    Protected Sub btnCreateRole_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCreateRole.Click
        Try


            If Not Roles.RoleExists("EFinancial") Then
                Roles.CreateRole("EFinancial")
            End If
            If Not Roles.RoleExists("Procurement") Then
                Roles.CreateRole("Procurement")
            End If
            If Not Roles.RoleExists("PMS") Then
                Roles.CreateRole("PMS")
            End If
            If Not Roles.RoleExists("Inventory") Then
                Roles.CreateRole("Inventory")
            End If
            If Not Roles.RoleExists("Invoicing") Then
                Roles.CreateRole("Invoicing")
            End If
            If Not Roles.RoleExists("HRM") Then
                Roles.CreateRole("HRM")
            End If
            If Not Roles.RoleExists("SAASAdmin") Then
                Roles.CreateRole("SAASAdmin")
            End If
            Me.lblStatus.Text = "Role Created Successfully"
        Catch ex As Exception
            Me.lblStatus.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnAddUser_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddUser.Click
        Dim myProfile As ProfileCommon
        Dim Status As MembershipCreateStatus
        Dim strRole As String = String.Empty

        Dim newUser As MembershipUser = Membership.CreateUser(Me.txtUser.Text, "demo", "", Nothing, Nothing, True, Status)
        strRole = "Registered"
        If newUser Is Nothing Then
            'Error Registering User
            Me.lblStatus.Text = GetErrorMessage(Status)
            Me.lblStatus.ForeColor = System.Drawing.Color.Red
            Exit Sub
        Else
            Roles.AddUserToRole(newUser.UserName, "EFinancial")
            Roles.AddUserToRole(newUser.UserName, "Procurement")
            Roles.AddUserToRole(newUser.UserName, "PMS")
            Roles.AddUserToRole(newUser.UserName, "Inventory")
            Roles.AddUserToRole(newUser.UserName, "Invoicing")
            Roles.AddUserToRole(newUser.UserName, "HRM")
            Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
            myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
            'Default Membership Properties for All Users
            myProfile.Member.UserName = newUser.UserName
            myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM,SAASAdmin"
            myProfile.Member.IsActive = True
            myProfile.Member.Email = ""
            'FOR ALL USERS
            myProfile.PersonalInfo.DisplayName = Me.txtDisplayName.Text
            myProfile.PersonalInfo.CompanyID = 1
            myProfile.Save()
            Me.lblStatus.Text = String.Concat(Me.txtDisplayName.Text, " added successfully")

        End If
    End Sub

    Public Function GetErrorMessage(ByVal status As MembershipCreateStatus) As String
        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "The email address provided for registration has been used already. Please use a different email address."
            Case MembershipCreateStatus.DuplicateEmail
                Return "A UserName for that Email Address already exists. Please enter a different e-mail address."
            Case MembershipCreateStatus.InvalidPassword
                Return "The password provided is invalid. Please enter a valid password value."
            Case MembershipCreateStatus.InvalidEmail
                Return "The e-mail address provided is invalid. Please check the value and try again."
            Case MembershipCreateStatus.InvalidAnswer
                Return "The password retrieval answer provided is invalid. Please check the value and try again."
            Case MembershipCreateStatus.InvalidQuestion
                Return "The password retrieval question provided is invalid. Please check the value and try again."
            Case MembershipCreateStatus.InvalidUserName
                Return "The user name provided is invalid. Please check the value and try again."
            Case MembershipCreateStatus.ProviderError
                Return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case MembershipCreateStatus.UserRejected
                Return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case Else
                Return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator."
        End Select

    End Function

    Protected Sub btnGetPassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGetPassword.Click
        Dim objuser As MembershipUser
        objuser = Membership.GetUser(Me.txtUser.Text)
        If objuser Is Nothing Then
            lblStatus.Text = "User not Exist!"
        Else
            Me.lblStatus.Text = objuser.GetPassword()
        End If
    End Sub

    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer) As Boolean
        Dim myProfile As ProfileCommon
        Dim Status As MembershipCreateStatus
        Dim strRole As String = String.Empty
        Dim newUser As MembershipUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, True, Status)
        If newUser Is Nothing Then
            'Error Registering User
            'Me.lblStatus.Text = GetErrorMessage(Status)
            'Me.lblStatus.ForeColor = System.Drawing.Color.Red
            'Exit Function
        Else
            Roles.AddUserToRole(newUser.UserName, "EFinancial")
            Roles.AddUserToRole(newUser.UserName, "Procurement")
            Roles.AddUserToRole(newUser.UserName, "PMS")
            Roles.AddUserToRole(newUser.UserName, "Inventory")
            Roles.AddUserToRole(newUser.UserName, "Invoicing")
            Roles.AddUserToRole(newUser.UserName, "HRM")
            'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
            myProfile = CType(ProfileCommon.Create(newUser.UserName, False), ProfileCommon)
            'Default Membership Properties for All Users
            myProfile.Member.UserName = newUser.UserName
            myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
            myProfile.Member.IsActive = True
            myProfile.Member.Email = Email
            'FOR ALL USERS
            myProfile.PersonalInfo.DisplayName = FullName
            myProfile.PersonalInfo.CompanyID = CompanyID
            myProfile.Save()
        End If
    End Function
End Class
