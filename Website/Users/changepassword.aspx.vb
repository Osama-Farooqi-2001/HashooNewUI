Imports System.Security.Cryptography
Imports Security.SecurityBOL
Imports System.Data

Partial Class Users_changepassword
    Inherits System.Web.UI.Page
    Public MU As MembershipUser
    Private Shared UserIsAuthentic As Boolean = True
    Private AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            MU = Membership.GetUser(User.Identity.Name, True)
            Me.lblUserName.Text = User.Identity.Name
            Me.lblModifiedDate.Text = MU.LastPasswordChangedDate.ToString("dd/MM/yyyy hh:mm tt")

        End If
    End Sub

    Sub LoginStatus_LoggingOut(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.LoginCancelEventArgs)
        Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)

        If UserIsAuthentic = True Then
            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
            Dim UserSessionId As String = Request.Cookies("UserSessionId").Value
            Dim rst2 As Result = LoginBO.ValidateIsUserLoggedIn(Context.User.Identity.Name, UserSessionId, True)
        End If
        currentuser.Comment = String.Empty
        Membership.UpdateUser(currentuser)
        Dim LogoutBO As New LogoutBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
        LogoutBO.UserID = Context.User.Identity.Name
        LogoutBO.LogoutDate = Now
        Dim rst As Result = LogoutBO.UpdateUserLogDetailRecord()
        Session.Clear()
        Session.Abandon()
        Session.RemoveAll()
        Response.Cookies("UserSessionId").Expires = DateTime.Now.AddMonths(-20)
        Response.Cookies("ERPSystem.ASPXAUTH").Expires = DateTime.Now.AddMonths(-20)
        Response.Cookies(AntiXsrfTokenKey).Value = String.Empty
        Response.Cookies(AntiXsrfTokenKey).Expires = DateTime.Now.AddMonths(-20)

        If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then
            Response.Cookies("ASP.NET_SessionId").Value = String.Empty
            Response.Cookies("ASP.NET_SessionId").Expires = DateTime.Now.AddMonths(-20)
        End If
        Response.Redirect("~/login.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim rst As Result
            Dim blnValid As Boolean = True
            MU = Membership.GetUser(User.Identity.Name)
            Dim ChangeUserPasswordBO As New SetupChangeUserPasswordBusinessObject
            If Me.txtbxNewPassword.Text.Trim <> "" And Me.txtConfirmPassword.Text.Trim <> "" Then
                blnValid = MU.ChangePassword(Me.txtbxOldPassword.Text, Me.txtbxNewPassword.Text)
                If blnValid = True Then

                    If txtbxNewPassword.Text = txtbxOldPassword.Text Then
                        lblerror.Text = "your old password and new password is same please choose diferent new password."
                        Exit Sub
                    End If
                    ChangeUserPasswordBO.UserID = User.Identity.Name
                    ChangeUserPasswordBO.CurrentPassword = Me.txtbxOldPassword.Text
                    ChangeUserPasswordBO.NewPassword = Me.txtbxNewPassword.Text.Trim
                    ChangeUserPasswordBO.ModifiedByID = User.Identity.Name
                    ChangeUserPasswordBO.ModifiedDate = Now()

                    'Add by Ahmer for Password History Maintain


                    'new pwd length, alpha numeric, match, current pwd
                    Dim encryptPwd As String = Me.txtbxOldPassword.Text
                    rst = ChangeUserPasswordBO.GetPasswordHistory(User.Identity.Name)
                    If rst.ResultSet.Tables(0).Rows(0)(0) = "0" Then
                        'Encrypt New Password
                        encryptPwd = CryptorEngine.Encrypt(encryptPwd, True)
                        'Insert Old Password into Password History Table
                        ChangeUserPasswordBO.InsertOldPassword(User.Identity.Name, encryptPwd, Date.Now.ToString("MM/dd/yyyy HHH:mm:ss"))
                        encryptPwd = String.Empty
                    Else
                        Dim olddecryptPwd As String
                        For Each row As DataRow In rst.ResultSet.Tables(0).Rows
                            olddecryptPwd = CryptorEngine.Decrypt(row("OLDPASSWORD"), True)
                            If olddecryptPwd = Me.txtbxNewPassword.Text.Trim Then
                                lblerror.Text = "The new password is matched with one of your last 10 passwords, please enter a different password."
                                Exit Sub
                               
                            End If
                        Next row
                        
                        encryptPwd = CryptorEngine.Encrypt(Me.txtbxOldPassword.Text, True)
                        If rst.ResultSet.Tables(0).Rows.Count < ConfigurationManager.AppSettings("PasswordHistoryCount") Then
                            ChangeUserPasswordBO.InsertOldPassword(User.Identity.Name, encryptPwd, Date.Now.ToString("MM/dd/yyyy HHH:mm:ss"))
                        Else
                            ChangeUserPasswordBO.UpdateOldPassword(User.Identity.Name, encryptPwd, Date.Now.ToString("MM/dd/yyyy HHH:mm:ss"))
                        End If
                        encryptPwd = String.Empty
                    End If

                    MU.ChangePassword(Me.txtbxOldPassword.Text, Me.txtbxNewPassword.Text)                    
                    rst = ChangeUserPasswordBO.UpdateRecord()
                    Membership.UpdateUser(MU)
                    MU = Membership.GetUser(User.Identity.Name, True)
                    Me.lblModifiedDate.Text = MU.LastPasswordChangedDate.ToString("dd/MM/yyyy hh:mm ttt")
                    Session("forceRouttoChangePassword") = "0"
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Password changed successfully.'); window.location.href='../../default4.aspx'", True)
                Else
                    lblerror.Text = "Please enter correct old password."
                    Exit Sub
                End If
            End If
           
        Catch ex As Exception
            lblerror.Text = ex.Message.ToString

        End Try
    End Sub
End Class
