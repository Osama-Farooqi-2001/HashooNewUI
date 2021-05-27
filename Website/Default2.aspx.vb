Imports Security.SecurityBOL

Partial Class Default2
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        'Try

        '    'Dim txtUserName As TextBox
        '    'Dim txtPassword As TextBox
        '    'Dim lblError As Literal
        '    'isAlreadyLogin = False
        '    ''Dim ckbRemeber As CheckBox
        '    'Dim hdnPinCode As HiddenField
        '    'Dim LoginCntrl As Login = DirectCast(lgnMain.Controls(0).FindControl("LoginCntrl"), Login)
        '    'txtUserName = DirectCast(LoginCntrl.FindControl("UserName"), TextBox)
        '    'txtPassword = DirectCast(LoginCntrl.FindControl("Password"), TextBox)
        '    'hdnPinCode = DirectCast(LoginCntrl.FindControl("hdnPinCode"), HiddenField)
        '    'lblError = DirectCast(LoginCntrl.FindControl("FailureText"), Literal)
        '    ''ckbRemeber = DirectCast(LoginCntrl.FindControl("RememberMe"), CheckBox)
        '    'Dim strConCat As String = txtUserName.Text + txtPassword.Text
        '    'Dim strUser As String = Convert.ToString(Cache(strConCat))

        '    ''''' Active Directory Domain Name
        '    'Dim ADDomain As String = ConfigurationManager.AppSettings("LDAPPath").ToString

        '    'Dim blnLastLogout As Boolean = False
        '    'Dim blnIsOnline As Boolean = False
        '    'Dim ClientIp As String = Nothing
        '    'ClientIp = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        '    'Dim currentuser As MembershipUser = Membership.GetUser(txtUserName.Text)
        '    'If Not currentuser Is Nothing Then
        '    '    blnIsOnline = currentuser.IsOnline
        '    '    If String.IsNullOrEmpty(currentuser.Comment) Then
        '    '        blnLastLogout = True
        '    '    End If
        '    'End If


        '    'Authenticate AD User
        '    ' If Membership.ValidateUser(txtUserName.Text, txtPassword.Text) Then
        '    ' If AuthenticateADUser(ADDomain, txtUserName.Text.Trim, txtPassword.Text) Then

        '    '   If AuthenticateADUser(ADDomain, txtUserName.Text.Trim, txtPassword.Text) And Membership.FindUsersByName(txtUserName.Text.Trim) IsNot Nothing Then

        '    Dim strUserID As String

        '    ''Label1.Text = AppUtility.Decrypt("70b0f9c0f63f389e4a5f92e4b2439bf5")
        '    ''Label1.Text = AppUtility.Decrypt("1c4a7557e637a32f")
        '    strUserID = AppUtility.Decrypt("1c4a7557e637a32f")
        '    ''''''''''''''''''''''''''''''
        '    ''strUserID = AppUtility.Decrypt("70b0f9c0f63f389e4a5f92e4b2439bf5")  '' encrypted for ShahzadAB 

        '    ''strUserID = AppUtility.Decrypt("1c4a7557e637a32f") '' encrypted for gahmed
        '    ''HttpContext.Current.Session("SecurityUserRights") = Nothing


        '    If (Membership.FindUsersByName(strUserID).Count > 0) Then

        '        UserProfileInfo.Reset()
        '        HttpContext.Current.Session("UserRights") = Nothing
        '        HttpContext.Current.Session("InvoicingUserRights") = Nothing
        '        HttpContext.Current.Session("PMSUserRights") = Nothing
        '        HttpContext.Current.Session("InventoryUserRights") = Nothing
        '        HttpContext.Current.Session("EFinancialUserRights") = Nothing
        '        HttpContext.Current.Session("HomeUserRights") = Nothing
        '        HttpContext.Current.Session("HRUserRights") = Nothing
        '        'If UtilityMethods.ValidatePinCode(txtUserName.Text, hdnPinCode.Value) = False Then
        '        '    lblError.Text = "Invalid PIN Code!"
        '        '    isAlreadyLogin = True
        '        '    Exit Sub
        '        'End If

        '        Dim PCIP As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        '        Dim PublicIP As String = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")

        '        'If Not HttpContext.Current.Request.ServerVariables("HTTP_VIA") Is Nothing Then
        '        '    requestIP = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        '        'Else
        '        '    requestIP = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
        '        'End If

        '        Dim objUserProfile As UserProfileProperties
        '        objUserProfile = UserProfileInfo.ProfileObject(strUserID)

        '        If objUserProfile.IsExternalLoginAllowed = False Then
        '            If objUserProfile.IPAddress.Contains(PublicIP) = False And PublicIP <> "127.0.0.1" Then
        '                ''isAlreadyLogin = True
        '                'lblError.Text = String.Concat("Access from ", PublicIP, " is not allowed")
        '                'lblError.Visible = True
        '                Exit Sub
        '            End If
        '        End If

        '        If objUserProfile.IsActive = False Then
        '            'isAlreadyLogin = True
        '            'lblError.Text = "User ID Doesn't Exists in this System!"
        '            'lblError.Visible = True
        '            Exit Sub
        '        End If

        '        Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(strUserID))
        '        LoginBO.UserID = strUserID
        '        LoginBO.IPAddress = IIf(PCIP Is Nothing, "127.0.0.1", PCIP)
        '        LoginBO.LogInDate = DateTime.Now
        '        Dim rst As Result = LoginBO.InsertUserLogDetailRecord()
        '        If Not rst.IsSuccessful Then
        '            'lblError.Text = rst.Message
        '            'isAlreadyLogin = True
        '            Exit Sub
        '        End If

        '        'Allow Successfull login
        '        FormsAuthentication.SetAuthCookie(strUserID, False)
        '        'FormsAuthentication.RedirectFromLoginPage(txtUserName.Text, True)
        '        Dim objProfile As ProfileCommon
        '        objProfile = Profile.GetProfile(strUserID)
        '        ''' work here '''''

        '        Response.Redirect("default.aspx", True)
        '        'SingleSessionPreparation.CreateAndStoreSessionToken(txtUserName.Text, blnLastLogout, blnIsOnline, ClientIp)
        '    Else

        '    End If

        'Catch ex As Exception

        'End Try

    End Sub
End Class
