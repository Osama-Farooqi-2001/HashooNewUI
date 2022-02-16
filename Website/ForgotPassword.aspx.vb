Imports System
Imports System.Data
Imports System.Net
Imports System.Net.Mail
Imports Modules.Common
Imports Security.SecurityBOL
Partial Class ForgotPassword
    Inherits System.Web.UI.Page
    Dim objUser As MembershipUser = Nothing
    Dim dtUserInformation As DataTable = Nothing
    Dim SCUPBO As SetupChangeUserPasswordBusinessObject
    Dim converted As String
    Dim Email As String
    Protected Sub btnForgotPasword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnForgotPasword.Click
        Dim UserEmail As String = String.Empty
        Try
            objUser = Membership.GetUser(txtbxUserID.Text)

            If objUser Is Nothing Then
                'lblError.ForeColor = Drawing.Color.Red
                lblError.Text = "Please enter valid Username!"
                Exit Sub
            Else
                If (objUser.Email <> String.Empty And Not objUser.Email Is Nothing) Then
                    Dim EmailArray As String() = objUser.Email.Split("@")

                    'If EmailArray(1) = "ubl.com.pk" Then
                    '    Email = objUser.Email
                    'Else
                    '    lblError.Text = "The Email ID defined in the profile is incorrect! "
                    '    Exit Sub
                    'End If
                End If

                If (objUser.Email <> String.Empty) Then
                    'SendEmail()
                    'Ahmer Edit
                    Dim Dayslimit As Integer = ConfigurationManager.AppSettings("ForgetPasswordDaysLimit")
                    SCUPBO = New SetupChangeUserPasswordBusinessObject(UtilityMethods.GetConnectionStringByUserID(txtbxUserID.Text.Trim.ToLower))
                    'SCUPBO = New SetupChangeUserPasswordBusinessObject(System.Configuration.ConfigurationManager.AppSettings("ConnectionString"))
                    'SCUPBO = New SetupChangeUserPasswordBusinessObject()
                    Dim CheckCount As Integer = CheckCounts(txtbxUserID.Text)
                    If CheckCount < Dayslimit Then

                        SCUPBO.UnlockAccount(txtbxUserID.Text)

                        Dim OldPassword As String = objUser.GetPassword()
                        Dim TempPassword As String
                        TempPassword = System.Guid.NewGuid.ToString("N").Substring(0, 8)

                        Dim blnValid As Boolean = True
                        blnValid = objUser.ChangePassword(OldPassword.ToString, TempPassword)
                        If blnValid = True Then
                            Membership.UpdateUser(objUser)
                            SCUPBO.UpdatePassword(txtbxUserID.Text)
                            SCUPBO.UpdateDailyCount(txtbxUserID.Text, DateTime.Now.ToString("yyyy-MM-dd"), CheckCount)

                            'objUser = Membership.GetUser(User.Identity.Name, True)
                            'Me.lblModifiedDate.Text = MU.LastPasswordChangedDate.ToString("dd/MM/yyyy hh:mm ttt")
                            SendEmail()
                            Alert.Show("Your new password has been sent on your email.")
                        End If
                    Else
                        lblError.Text = "Your per day limit for Forgot Password has exceeded! Please contact IT Help Desk."
                        Exit Sub
                    End If
                    ''send this gui in email ----sguid   
                Else
                    lblError.Text = "Failed sending email, User does not have any email address associated with the account."
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            lblError.Text = "Error while getting user information from membership : " & ex.Message
            Exit Sub
        End Try
    End Sub
    Protected Sub SendEmail()
        Try
            Dim statements(12) As String
            Dim objProfile As UserProfileProperties
            objProfile = UserProfileInfo.ProfileObject(txtbxUserID.Text)

            Dim Subject As String = "P2P-Forgot Password"

            statements(0) = "Respected User,"
            statements(1) = "Please note your login credential for P2P Portal:"
            statements(2) = "Username: "
            statements(3) = objProfile.UserName
            statements(4) = "Password: "
            statements(5) = objUser.GetPassword()
            statements(6) = "URL: "
            statements(7) = System.Configuration.ConfigurationManager.AppSettings("DashboardLink")
            statements(8) = "This is a system generated password, you must change your password after login."

            Try
                Dim EmailFormating As EmailFormating = New EmailFormating
                EmailFormating.SendEmail(objProfile.Email, Subject, statements, 0)
                'SCUPBO.InsertEmailLogs(0, "ForgotPassword", 1, objProfile.Email, "E", "E", "Forgot Password")
                'lblStatus.ForeColor = Drawing.Color.Blue
                lblStatus.Text = "Your password has been emailed to you."
            Catch ex As Exception
                Me.lblError.Text = " error while sending an email : " & ex.Message
                Exit Sub
            End Try

        Catch ex As Exception
            Me.lblError.Text = " error while making email construction  : " & ex.Message
            Exit Sub
        End Try
    End Sub

     
    Protected Function CheckCounts(ByVal UserID As String) As Integer
        Dim count As Integer = SCUPBO.CheckDailyCount(DateTime.Now.ToString("yyyy-MM-dd"), UserID)
        Return count
    End Function
End Class
