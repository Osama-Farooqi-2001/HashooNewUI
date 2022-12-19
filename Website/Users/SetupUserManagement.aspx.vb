Imports System.Web.Services
Imports Modules.Common
Imports Security.SecurityBOL
Imports Security.SecurityDAL
Imports System.Data
Imports System.Web.Security
Imports System.Web.UI.WebControls
Imports System

Partial Class Users_UserManagement
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private RoleBO As RoleBusinessObject
    Private ChangeAdminPasswordBO As SetupChangeAdministratorPasswordBusinessObject
    Private SetupChangeUserPasswordDataObjectBO As SetupChangeUserPasswordBusinessObject
    Dim FormID As Integer = 154
    Dim ModuleType As String
    Dim _cls As clsSetup
    Dim dt As DataTable
#End Region

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    <WebMethod()> _
    Public Shared Function checkusernameavailability(ByVal strUserName As String) As String
        Return System.Web.Security.Membership.GetUser(strUserName) Is Nothing
    End Function

    Protected Sub ListView1_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView1.DataBound
        If Me.ListView1.EditIndex > -1 Then
            Dim lvitem As ListViewItem = Me.ListView1.EditItem
            Try
                Dim lblUser As Label = CType(lvitem.FindControl("User_IDLabel"), Label)
                Dim ckbRevokeRights As CheckBox = CType(lvitem.FindControl("ckbRevokeRights"), CheckBox)
                Dim txtUser As TextBox = CType(lvitem.FindControl("User_IDTextBox"), TextBox)
                'Modify Edit Item Values
                If lblUser.Text <> String.Empty Then
                    txtUser.Enabled = False
                    ckbRevokeRights.Checked = False
                Else
                    ckbRevokeRights.Checked = False
                    ckbRevokeRights.Enabled = False
                End If
                'for company assignment
                Dim lblCompany As Label = CType(lvitem.FindControl("lblCompany"), Label)
                Dim lblCompanyPSL As Label = CType(lvitem.FindControl("lblCompanyPSL"), Label)
                Dim lblchkCompanyHHL As Label = CType(lvitem.FindControl("lblchkCompanyHHL"), Label)
                Dim chkCompanyPSL As CheckBox = CType(lvitem.FindControl("chkCompanyPSL"), CheckBox)
                Dim chkCompanyHHL As CheckBox = CType(lvitem.FindControl("chkCompanyHHL"), CheckBox)

                'If lblUser.Text <> String.Empty Then
                '    lblCompany.Visible = False
                '    chkCompanyPSL.Visible = False
                '    lblCompanyPSL.Visible = False
                '    chkCompanyHHL.Visible = False
                '    lblchkCompanyHHL.Visible = False
                'Else
                    'chkCompanyPSL.Enabled = True
                    'chkCompanyHHL.Enabled = True
                    If (AppUtility.SelectedCompanyID = "1") Then
                    chkCompanyPSL.Checked = True
                    chkCompanyHHL.Visible = False
                    lblchkCompanyHHL.Visible = False
                    Else
                    chkCompanyHHL.Checked = True
                    chkCompanyPSL.Visible = False
                    lblCompanyPSL.Visible = False
                    End If
                'End If

            Catch ex As Exception
                'PageMessage.ShowAlert(AlertMessage, PageMessage.MessageType.Errors, ex.Message)
            End Try
            lblMessage.Text = ""
            lblMessage.ForeColor = Drawing.Color.Green
        End If
    End Sub

    Protected Sub ListView1_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles ListView1.ItemCommand

        Dim rst As Result
        Select Case e.CommandName
            Case "Update"
                UpdateMembers(e.CommandArgument, e.Item)
                Exit Select
            Case "DeleteRecords"
                If (e.CommandArgument <> "") Then
                    rst = RoleBO.DeleteUserID(e.CommandArgument)
                    If rst.IsSuccessful Then
                        lblMessage.Text = "User deleted successfully!"
                    Else
                        lblMessage.Text = rst.Message.ToString()
                        ''Exit Sub
                    End If

                ElseIf (e.CommandArgument = "") Then
                    lblMessage.Text = "User ID does not exist!"
                End If
                Me.ListView1.EditIndex = -1
                ListView1.DataBind()
        End Select
    End Sub

    Private Sub UpdateMembers(ByVal UserName As String, ByVal editItem As ListViewItem)
        Dim txtUserID As TextBox = CType(editItem.FindControl("User_IDTextBox"), TextBox)
        Dim txtEmail As TextBox = CType(editItem.FindControl("EmailTextBox"), TextBox)
        Dim lblFullName As Label = CType(editItem.FindControl("Full_NameLabel"), Label)
        Dim ckbIsActive As CheckBox = CType(editItem.FindControl("IsActiveCheckBox"), CheckBox)
        Dim lblEmployeeID As Label = CType(editItem.FindControl("Employee_IDLabel"), Label)
        ' Dim txtConfirmPassword As TextBox = CType(editItem.FindControl("txtConfirmPassword"), TextBox)
        Dim ckbIsExternalLoginAllowed As CheckBox = CType(editItem.FindControl("ckbExternalLoginAllowed"), CheckBox)
        Dim ckbRevokeRights As CheckBox = CType(editItem.FindControl("ckbRevokeRights"), CheckBox)
        Dim txtIPAddress As TextBox = CType(editItem.FindControl("txtIPAddress"), TextBox)
        Dim chkCompanyPSL As CheckBox = CType(editItem.FindControl("chkCompanyPSL"), CheckBox)
        Dim chkCompanyHHL As CheckBox = CType(editItem.FindControl("chkCompanyHHL"), CheckBox)
        Dim objUser As MembershipUser
        Dim objProfile As ProfileCommon
        Dim objEmployee As New BOMembership

        If UserName = String.Empty Then
            'insert Member
            ' If CreateUser(txtUserID.Text, txtConfirmPassword.Text, lblFullName.Text, txtEmail.Text, Me.ddlCompany.SelectedValue, ckbIsActive.Checked) Then
            If CreateUser(txtUserID.Text.Trim().ToLower(), "default1", lblFullName.Text, txtEmail.Text, Me.ddlCompany.SelectedValue, ckbIsActive.Checked) Then
                Try
                    ' objEmployee.UpdateMembership(Me.ddlCompany.SelectedValue, lblEmployeeID.Text, txtUserID.Text, IIf(txtConfirmPassword.Text = String.Empty, Nothing, txtConfirmPassword.Text), txtEmail.Text, ckbIsActive.Checked, ckbIsExternalLoginAllowed.Checked)
                    objEmployee.UpdateMembership(Me.ddlCompany.SelectedValue, lblEmployeeID.Text, txtUserID.Text.Trim().ToLower(), Nothing, txtEmail.Text, ckbIsActive.Checked, ckbIsExternalLoginAllowed.Checked)
                    SetupChangeUserPasswordDataObjectBO.UpdatePassword(txtUserID.Text.Trim().ToLower())
                    'SendEmail(txtUserID.Text.Trim().ToLower())
                    ''Dim s As String = _cls.Insert("update SETUP_EMPLOYEE_PERSONAL_MASTER set Email = '" & txtEmail.Text & "' where User_ID = " & txtUserID.Text)

                    ''Assigning the companies

                    Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
                    If chkCompanyPSL.Checked Then
                       Dim rst As Result = CUBO.AssignCompanyUserManually(txtUserID.Text.Trim().ToLower(), 1)
                    End If
                    If chkCompanyHHL.Checked Then
                        Dim rst As Result = CUBO.AssignCompanyUserManually(txtUserID.Text.Trim().ToLower(), 2)
                    End If
                    '' End Company Assignmnet

                    lblMessage.Text = "Record has been saved successfully."
                    lblMessage.ForeColor = Drawing.Color.Red
                Catch ex As Exception
                    lblMessage.Text = ex.Message
                    lblMessage.ForeColor = Drawing.Color.Red
                    Exit Sub
                End Try
            Else
                Exit Sub
            End If
        Else
            Try
                'Update Membership
                objUser = Membership.GetUser(UserName)
                objProfile = Profile.GetProfile(UserName)
                With objUser
                    'If txtConfirmPassword.Text <> String.Empty Then
                    '    .ChangePassword(objUser.GetPassword(), txtConfirmPassword.Text)
                    'End If
                    .Email = txtEmail.Text
                    .IsApproved = ckbIsActive.Checked
                    If .IsLockedOut Then
                        .UnlockUser()
                    End If
                End With
                With objProfile
                    .Member.Email = txtEmail.Text
                    .Member.IsActive = ckbIsActive.Checked
                    .PersonalInfo.IsExternalLoginAllowed = ckbIsExternalLoginAllowed.Checked
                    .PersonalInfo.IPAddress = txtIPAddress.Text
                    .Member.User_Type = "E"
                    .Save()
                End With

                ' objEmployee.UpdateMembership(Me.ddlCompany.SelectedValue, lblEmployeeID.Text, txtUserID.Text, IIf(txtConfirmPassword.Text = String.Empty, Nothing, txtConfirmPassword.Text), txtEmail.Text, ckbIsActive.Checked, ckbIsExternalLoginAllowed.Checked)
                objEmployee.UpdateMembership(Me.ddlCompany.SelectedValue, lblEmployeeID.Text, txtUserID.Text.Trim().ToLower(), Nothing, txtEmail.Text, ckbIsActive.Checked, ckbIsExternalLoginAllowed.Checked)

                Membership.UpdateUser(objUser)
                'Revokes Rights if InActive and Revoked is marked
                If ckbIsActive.Checked = False Then
                    If ckbRevokeRights.Checked Then
                        ChangeAdminPasswordBO.DeleteUserRights(UserName.ToString.ToLower)
                    End If
                End If

                ''Assigning the companies

                Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
                If chkCompanyPSL.Checked Then
                    Dim rst As Result = CUBO.AssignCompanyUserManually(txtUserID.Text.Trim().ToLower(), 1)
                End If
                If chkCompanyHHL.Checked Then
                    Dim rst As Result = CUBO.AssignCompanyUserManually(txtUserID.Text.Trim().ToLower(), 2)
                End If
                '' End Company Assignmnet

            Catch ex As Exception
                lblMessage.Text = ex.Message
                lblMessage.ForeColor = Drawing.Color.Red
                Exit Sub
            End Try
        End If
        lblMessage.Text = "User account saved successfully."
        lblMessage.ForeColor = Drawing.Color.Red
        Me.ListView1.EditIndex = -1
    End Sub

    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                Me.lblMessage.Text = GetErrorMessage(Status)
                Me.lblMessage.ForeColor = System.Drawing.Color.Red
                Return False
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                myProfile.Member.User_Type = "E"
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
                Return True
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
            Return False
        End Try
    End Function

    Protected Sub ListView1_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles ListView1.ItemUpdating
        e.Cancel = True
    End Sub

    Public Function GetErrorMessage(ByVal status As MembershipCreateStatus) As String
        Select Case status
            Case MembershipCreateStatus.DuplicateUserName
                Return "The User ID is already assigned, please enter a new User ID!"
            Case MembershipCreateStatus.DuplicateEmail
                Return "The Email Address is already assigned, please enter a new Email Address!"
            Case MembershipCreateStatus.InvalidPassword
                Return "The Password is invalid, please enter a valid password!"
            Case MembershipCreateStatus.InvalidEmail
                Return "The Email is invalid, please try again!"
            Case MembershipCreateStatus.InvalidAnswer
                Return "The password retrieval answer provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidQuestion
                Return "The password retrieval question provided is invalid, please try again!"
            Case MembershipCreateStatus.InvalidUserName
                Return "The User ID is invalid, please try again!"
            Case MembershipCreateStatus.ProviderError
                Return "The authentication provider returned an error. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case MembershipCreateStatus.UserRejected
                Return "The user creation request has been canceled. Please verify your entry and try again. If the problem persists, please contact your system administrator."
            Case Else
                Return "An unknown error occurred. Please verify your entry and try again. If the problem persists, please contact your system administrator."
        End Select
    End Function

    Protected Sub ODSEmployees_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles ODSEmployees.Selecting
        If ddlActiveStatus.SelectedValue = "" Then
            e.InputParameters("IsActive") = Nothing
        Else
            e.InputParameters("IsActive") = IIf(Me.ddlActiveStatus.SelectedValue = "True", True, False)
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        lblMessage.Text = ""
        lblMessage.ForeColor = Drawing.Color.Green
        Me.ListView1.DataBind()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        RoleBO = New RoleBusinessObject
        ChangeAdminPasswordBO = New SetupChangeAdministratorPasswordBusinessObject
        SetupChangeUserPasswordDataObjectBO = New SetupChangeUserPasswordBusinessObject

        Master.FindControl("MenuPlaceHolder").Visible = True

        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            ' If Session("HomeUserRights") Is Nothing Then
            Dim userBO As New LoginBusinessObject()
            Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Session("HomeUserRights") = rst.ResultSet.Tables(0)
                    'Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                Else
                    Alert.Show("You aren't allowed to access the page!")
                    Response.Redirect("../default.aspx", True)
                End If
            End If
            'End If

            If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanPrepare") = False Then
                'Me.btnSave.Enabled = False

                If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanView") = False Then
                    Alert.Show("You aren't allowed to access the page!")
                    'Response.Redirect("../default.aspx", True)
                End If
            Else
                'Me.btnSave.Enabled = True
            End If
        End If
    End Sub

    Protected Sub SendEmail(ByVal username As String)
        Try
            Dim newUser As MembershipUser = Nothing
            newUser = Membership.GetUser(username)
            Dim statements(12) As String
            Dim objProfile As UserProfileProperties
            objProfile = UserProfileInfo.ProfileObject(username)
            Dim Subject As String = "UBL Procure-To-Pay Account Creation"

            statements(0) = "Respected User,"
            statements(1) = "Thank you for registering at UBL Procure-To-Pay Portal. To access the system, please go to the below URL using Chrome browser: "
            statements(2) = System.Configuration.ConfigurationManager.AppSettings("liveLoginLink")
            statements(3) = "Username:"
            statements(4) = newUser.UserName
            statements(5) = "Temporary Password:"
            statements(6) = newUser.GetPassword()
            statements(7) = "Upon first time login, please change your password as soon as possible within 10 digits."
            statements(8) = "For further assisstance, you may also contact us at below support numbers."
            statements(9) = "Best Regards,"
            statements(10) = "UBL Tejari Team"

            'statements(0) = "Dear User,"
            'statements(1) = "Your P2P Account has been created. Please note your login credential for P2P Portal:"
            'statements(2) = "Username: "
            'statements(3) = objProfile.UserName
            'statements(4) = "Password: "
            'statements(5) = newUser.GetPassword()
            'statements(6) = "URL: "
            'statements(7) = System.Configuration.ConfigurationManager.AppSettings("TestDashboardLink")
            'statements(8) = "This is a system generated password, you must change your password after login."

            Try
                Dim EmailFormating As EmailFormating = New EmailFormating
                'EmailFormating.SendEmail(objProfile.Email, Subject, statements, 5)
                SetupChangeUserPasswordDataObjectBO.InsertEmailLogs(FormID, newUser.UserName, AppUtility.GetEmployeeID, objProfile.Email, "E", "E", "User Account Creation!")
                'lblStatus.ForeColor = Drawing.Color.Blue
                lblError.Text = "The Username and Password have been sent on registered email of the user."
            Catch ex As Exception
                Me.lblError.Text = " error while sending an email : " & ex.Message
                Exit Sub
            End Try

        Catch ex As Exception
            Me.lblError.Text = " error while making email construction  : " & ex.Message
            Exit Sub
        End Try
    End Sub
End Class
