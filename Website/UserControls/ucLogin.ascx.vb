Imports Modules.Common
Imports Security.SecurityBOL
Imports System.DirectoryServices
Imports System.Net
Imports System.Net.Sockets
Imports System.Windows.Forms
Imports System.Net.NetworkInformation
Imports System.Management

Partial Class PublicUserControls_ucLogin
    Inherits System.Web.UI.UserControl

    Dim isAlreadyLogin As Boolean = False
    Dim SCUPBO As SetupChangeUserPasswordBusinessObject
    Private AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String
    Private Shared tokengenerated As Boolean = False
    Private Shared UserIsAuthentic As Boolean = True

    Protected Sub LoginCntrl_LoggingIn(ByVal sender As Object, ByVal e As LoginCancelEventArgs)
        e.Cancel = isAlreadyLogin
    End Sub
    Private Function RoleChecker(ByVal strRole As String(), ByVal CurrentRole As String) As Boolean
        Dim IsValid As Boolean = False
        For i As Integer = 0 To strRole.Length - 1
            If strRole(i).ToString() = CurrentRole Then
                IsValid = True
                Exit For
            Else
                IsValid = False
            End If
        Next
        Return IsValid
    End Function
    Sub LoginStatus_LoggingOut(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.LoginCancelEventArgs)
        Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)

        If UserIsAuthentic = True Then
            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
            Dim UserSessionId As String = Request.Cookies("UserSessionId").Value
            Dim rst2 As Result = LoginBO.ValidateIsUserLoggedIn(Context.User.Identity.Name, UserSessionId, True)
        End If

        'Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try


            If Not Page.IsPostBack Then

                Dim Switcing = Request.QueryString("Switcing")
                If (Switcing = "Switch") Then
                    lstCompany_Switching(Session("Company_ID"))
                End If

                ScriptManager.RegisterHiddenField(Me.Page, "__EVENTTARGET", "LoginButton")

                If Not String.IsNullOrEmpty(Context.User.Identity.Name) And String.IsNullOrEmpty(AppUtility.SelectedCompanyID) Then
                    Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
                    Dim rst As Result
                    rst = CUBO.GetUserCompaniesData(Context.User.Identity.Name)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 1 Then
                            divCompanies.Visible = True
                            lstCompany.DataSource = rst.ResultSet.Tables(0)
                            lstCompany.DataBind()
                        Else
                            AppUtility.SelectedCompanyID = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
                            UserProfileInfo.GetProfile.CompanyID = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
                            UserProfileInfo.GetProfile.SetConnectionStringByCompanyID(rst.ResultSet.Tables(0).Rows(0)(0).ToString())
                            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))

                            Dim objProfile As ProfileCommon
                            objProfile = Profile.GetProfile(Context.User.Identity.Name)

                            'Dim _ReturnValue As Array
                            Dim _RetVal As String
                            Dim rstPassValidate As Result
                            rstPassValidate = LoginBO.ValidateIs_Pass_Reset(Context.User.Identity.Name)
                            _RetVal = IIf(rstPassValidate.ResultSet.Tables(0).Rows(0)(0).ToString() = "False", 0, 1)
                            HttpContext.Current.Session("forceRouttoChangePassword") = _RetVal
                            If _RetVal <> 1 Then

                                Select Case objProfile.Member.User_Type
                                    Case "E"

                                        Response.Redirect("~/Dashboard.aspx")

                                        Exit Select

                                    Case "S"

                                        Response.Redirect("~/DashboardSupplier.aspx")

                                        Exit Select
                                    Case Else
                                End Select
                            Else
                                Response.Redirect("Users/changepassword.aspx", True)

                            End If

                        End If

                    End If
                    Return
                ElseIf Not String.IsNullOrEmpty(Context.User.Identity.Name) Then
                    Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
                    Dim rst As Result
                    rst = CUBO.GetUserCompaniesData(Context.User.Identity.Name)
                    If rst.IsSuccessful Then
                        divCompanies.Visible = True
                        AppUtility.SelectedCompanyID = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
                        lstCompany.DataSource = rst.ResultSet.Tables(0)
                        lstCompany.DataBind()
                    End If
                    Return
                End If

                Dim LoginCntrl As Login = DirectCast(lgnMain.Controls(0).FindControl("LoginCntrl"), Login)

                Dim txtUserName As System.Web.UI.WebControls.TextBox
                txtUserName = DirectCast(LoginCntrl.FindControl("UserName"), System.Web.UI.WebControls.TextBox)
                Dim lblError As Literal

                lblError = DirectCast(LoginCntrl.FindControl("FailureText"), Literal)

                Dim lblDomainName As System.Web.UI.WebControls.TextBox = DirectCast(LoginCntrl.FindControl("Domain"), System.Web.UI.WebControls.TextBox)
                lblDomainName.Text = ConfigurationManager.AppSettings("ADDomainName")
                lblDomainName.ReadOnly = True

                Dim access As String = Request.QueryString("AD")
                If Not access Is Nothing Then
                    If access = "1" Then
                        isAlreadyLogin = True
                        lblError.Text = "Someone is already signed-in with this User ID."
                        lblError.Visible = True
                    End If

                End If
                If Not HttpContext.Current.User.Identity.IsAuthenticated Then
                    Dim focusScript As String = "document.getElementById('" + txtUserName.ClientID + "').focus();"
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType(), "FocusScript", focusScript, True)
                End If
            End If
        Catch ex As Exception
            'Response.Redirect("login.aspx")
            'Dim LoginCntrl As Login = DirectCast(lgnMain.Controls(0).FindControl("LoginCntrl"), Login)
            'Dim lblError = DirectCast(LoginCntrl.FindControl("FailureText"), Literal)
            'lblError.Text = "Invalid Username or Password."


        End Try

    End Sub
    Protected Sub btnClick_Click(ByVal sender As Object, ByVal e As EventArgs)

        Try
            Dim txtUserName As System.Web.UI.WebControls.TextBox
            Dim txtPassword As System.Web.UI.WebControls.TextBox
            Dim lblError As Literal
            isAlreadyLogin = False

            Dim hdnPinCode As HiddenField
            Dim LoginCntrl As Login = DirectCast(lgnMain.Controls(0).FindControl("LoginCntrl"), Login)
            txtUserName = DirectCast(LoginCntrl.FindControl("UserName"), System.Web.UI.WebControls.TextBox)
            txtPassword = DirectCast(LoginCntrl.FindControl("Password"), System.Web.UI.WebControls.TextBox)
            hdnPinCode = DirectCast(LoginCntrl.FindControl("hdnPinCode"), HiddenField)
            lblError = DirectCast(LoginCntrl.FindControl("FailureText"), Literal)
            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(txtUserName.Text.Trim.ToLower))

            Dim strConCat As String = txtUserName.Text.Trim.ToLower + txtPassword.Text
            Dim strUser As String = Convert.ToString(Cache(strConCat))

            Dim result As Result = LoginBO.GetApplicationExpiry(txtUserName.Text.Trim.ToLower)
            Dim LicenseExpiryDate As Date = DirectCast(result.ResultSet.Tables(0).Rows(0)(0), Date)
            If Date.Now >= LicenseExpiryDate Then
                isAlreadyLogin = True
                lblError.Text = String.Concat("P2P license has expired. Please contact system administrator.")
                lblError.Visible = True
                Exit Sub
            End If


            Dim blnLastLogout As Boolean = False
            Dim blnIsOnline As Boolean = False
            Dim ClientIp As String = Nothing
            ClientIp = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
            Dim currentuser As MembershipUser = Membership.GetUser(txtUserName.Text.ToString().ToLower())

            If Not currentuser Is Nothing Then
                blnIsOnline = currentuser.IsOnline
                If String.IsNullOrEmpty(currentuser.Comment) Then
                    blnLastLogout = True
                End If

            End If


            If Request.Cookies("UserSessionId") Is Nothing Then
                Dim cookie As String = System.Guid.NewGuid.ToString("N").Substring(0, 20)
                Response.Cookies.Add(New HttpCookie("UserSessionId", cookie))
            End If

            If Membership.ValidateUser(txtUserName.Text.Trim.ToLower, txtPassword.Text) Then
                'Added By Ahmer, Check If User haven't change password till 45 Days?
                Dim Days As Integer = ConfigurationManager.AppSettings("PasswordExpiryDays")
                Dim LastPassChangeDate As Date = currentuser.LastPasswordChangedDate.Date
                Dim PasswordExpiry As Integer = (DateTime.Now.Date - LastPassChangeDate).TotalDays


                Dim UserSessionId As String = Request.Cookies("UserSessionId").Value
                UserSessionId = CryptorEngine.Encrypt(UserSessionId, True)

                'Me.Application. CryptorEngine.Encrypt(clearText, true);
                Dim rst2 As Result = LoginBO.ValidateIsUserLoggedIn(txtUserName.Text.Trim.ToLower, UserSessionId, False)
                Dim IsUserLoggedIn As String = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()

                If IsUserLoggedIn = "1" Or IsUserLoggedIn = "0" Then


                    UserProfileInfo.Reset()
                    HttpContext.Current.Session("UserRights") = Nothing
                    HttpContext.Current.Session("InvoicingUserRights") = Nothing
                    HttpContext.Current.Session("PMSUserRights") = Nothing
                    HttpContext.Current.Session("InventoryUserRights") = Nothing
                    HttpContext.Current.Session("EFinancialUserRights") = Nothing
                    HttpContext.Current.Session("HomeUserRights") = Nothing
                    HttpContext.Current.Session("HRUserRights") = Nothing


                    Dim PCIP As String = GetVisitorIp()
                    'Dim PCIP As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
                    Dim PublicIP As String = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")

                    Dim objUserProfile As UserProfileProperties
                    objUserProfile = UserProfileInfo.ProfileObject(txtUserName.Text.Trim.ToLower)

                    If objUserProfile.IsExternalLoginAllowed = False Then
                        If objUserProfile.IPAddress.Contains(PublicIP) = False And PublicIP <> "127.0.0.1" Then
                            isAlreadyLogin = True
                            lblError.Text = String.Concat("Access from ", PublicIP, " is not allowed")
                            lblError.Visible = True
                            Exit Sub
                        End If
                    End If

                    If objUserProfile.IsActive = False Then
                        isAlreadyLogin = True
                        lblError.Text = "Username doesn't exist in this System."
                        lblError.Visible = True
                        Exit Sub
                    End If

                    LoginBO.UserID = txtUserName.Text.Trim.ToLower
                    LoginBO.IPAddress = IIf(PCIP Is Nothing, "127.0.0.1", PCIP)
                    LoginBO.LogInDate = DateTime.Now
                    LoginBO.LoginMessages = "Login successful !"
                    LoginBO.Login_Status = True
                    LoginBO.MAC_Address = GetMACAddress()

                    Dim rst1 As Result = LoginBO.InsertUserLogDetailRecord()
                    If Not rst1.IsSuccessful Then
                        lblError.Text = rst1.Message
                        isAlreadyLogin = True
                        Exit Sub
                    End If

                    If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then
                        Response.Cookies("ASP.NET_SessionId").Value = String.Empty
                        Response.Cookies("ASP.NET_SessionId").Expires = DateTime.Now.AddMonths(-20)
                        ''Response.Cookies.Add(New HttpCookie("ASP.NET_SessionId", ""))
                    End If

                    FormsAuthentication.SetAuthCookie(txtUserName.Text.Trim.ToLower, False)
                    'FormsAuthentication.RedirectFromLoginPage(txtUserName.Text, False)

                    Dim objProfile As ProfileCommon
                    objProfile = Profile.GetProfile(txtUserName.Text.Trim.ToLower)

                    Dim GetComputerName As String = System.Windows.Forms.SystemInformation.ComputerName
                    ' Dim INSERT As Result = LoginBO.GetInsertUser(txtUserName.Text.Trim.ToLower, UserSessionId, False)
                    'Dim _ReturnValue As Array
                    Dim _RetVal As String
                    Dim rstPassValidate As Result
                    rstPassValidate = LoginBO.ValidateIs_Pass_Reset(txtUserName.Text)
                    _RetVal = IIf(rstPassValidate.ResultSet.Tables(0).Rows(0)(0).ToString() = "False", 0, 1)
                    HttpContext.Current.Session("forceRouttoChangePassword") = _RetVal
                    If _RetVal <> 1 Then

                        Select Case objProfile.Member.User_Type
                            Case "E"
                                Response.Redirect("login.aspx")
                                Exit Select

                            Case "S"

                                Response.Redirect("login.aspx")

                                Exit Select
                            Case Else
                        End Select
                    Else
                        Response.Redirect("Users/changepassword.aspx", True)
                    End If
                End If
            Else
                isAlreadyLogin = True

                'Dim PCIP As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
                Dim PCIP As String = GetVisitorIp()

                Dim PublicIP As String = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
                'Dim LoginBO As New LoginBusinessObject(System.Configuration.ConfigurationManager.AppSettings("ConnectionString"))

                LoginBO.UserID = txtUserName.Text.Trim.ToLower
                LoginBO.IPAddress = IIf(PCIP Is Nothing, "127.0.0.1", PCIP)
                LoginBO.LogInDate = DateTime.Now
                LoginBO.LoginMessages = "Invalid Username or Password."
                LoginBO.Login_Status = False
                LoginBO.MAC_Address = GetMACAddress()

                Dim rst As Result = LoginBO.InsertUserLogDetailRecord()
                If Not rst.IsSuccessful Then
                    lblError.Text = rst.Message
                    isAlreadyLogin = True
                    Exit Sub
                End If

                lblError.Text = "Invalid Username or Password."

                lblError.Visible = True

            End If


        Catch ex As Exception
            'Response.Redirect("login.aspx")
            Dim LoginCntrl As Login = DirectCast(lgnMain.Controls(0).FindControl("LoginCntrl"), Login)
            Dim lblError = DirectCast(LoginCntrl.FindControl("FailureText"), Literal)
            lblError.Text = "Invalid Username or Password."
        End Try
    End Sub
    Public Shared Function GetVisitorIp() As String
        Dim ip As String = Nothing
        If HttpContext.Current IsNot Nothing Then
            ' ASP.NET
            ip = If(String.IsNullOrEmpty(HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")), HttpContext.Current.Request.UserHostAddress, HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR"))
        End If
        If String.IsNullOrEmpty(ip) OrElse ip.Trim() = "::1" Then
            ' still can't decide or is LAN
            Dim lan = Dns.GetHostEntry(Dns.GetHostName()).AddressList.FirstOrDefault(Function(r) r.AddressFamily = AddressFamily.InterNetwork)
            ip = If(lan Is Nothing, String.Empty, lan.ToString())
        End If
        Return ip
    End Function
    Function AuthenticateADUser(path As String, user As String, pass As String) As Boolean
        Dim de As New DirectoryEntry(path, user, pass, AuthenticationTypes.Secure)
        Try
            'run a search using those credentials.  
            'If it returns anything, then you're authenticated
            Dim ds As DirectorySearcher = New DirectorySearcher(de)
            ds.FindOne()
            Return True
        Catch
            'otherwise, it will crash out so return false
            Return False
        End Try
    End Function
    Protected Sub lstCompany_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles lstCompany.SelectedIndexChanged
        If lstCompany.SelectedIndex >= 0 Then
            AppUtility.SelectedCompanyID = lstCompany.SelectedValue
            UserProfileInfo.GetProfile.CompanyID = lstCompany.SelectedValue
            UserProfileInfo.GetProfile.SetConnectionStringByCompanyID(lstCompany.SelectedValue)
            If lstCompany.SelectedValue.ToString = (1) Then
                Session("Prefix") = "PSL"

            Else
                Session("Prefix") = "HHL"
            End If

            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))

            Dim objProfile As ProfileCommon
            objProfile = Profile.GetProfile(Context.User.Identity.Name)

            'Dim _ReturnValue As Array
            Dim _RetVal As String
            Dim rstPassValidate As Result
            rstPassValidate = LoginBO.ValidateIs_Pass_Reset(Context.User.Identity.Name)
            _RetVal = IIf(rstPassValidate.ResultSet.Tables(0).Rows(0)(0).ToString() = "False", 0, 1)
            HttpContext.Current.Session("forceRouttoChangePassword") = _RetVal
            If _RetVal <> 1 Then

                Select Case objProfile.Member.User_Type
                    Case "E"
                        Response.Redirect("~/Dashboard.aspx")
                        Exit Select

                    Case "S"
                        Response.Redirect("~/DashboardSupplier.aspx")
                        Exit Select
                    Case Else
                End Select
                'Else
                '    Response.Redirect("Users/changepassword.aspx")
            End If
        End If
    End Sub


    Protected Sub lstCompany_Switching(ByVal company_ID As Integer)

        AppUtility.SelectedCompanyID = company_ID
        UserProfileInfo.GetProfile.CompanyID = company_ID
        UserProfileInfo.GetProfile.SetConnectionStringByCompanyID(company_ID)
        If company_ID = 1 Then
            Session("Prefix") = "PSL"

        Else
            Session("Prefix") = "HHL"
        End If

        Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))

        Dim objProfile As ProfileCommon
        objProfile = Profile.GetProfile(Context.User.Identity.Name)

        'Dim _ReturnValue As Array
        Dim _RetVal As String
        Dim rstPassValidate As Result
        rstPassValidate = LoginBO.ValidateIs_Pass_Reset(Context.User.Identity.Name)
        _RetVal = IIf(rstPassValidate.ResultSet.Tables(0).Rows(0)(0).ToString() = "False", 0, 1)
        HttpContext.Current.Session("forceRouttoChangePassword") = _RetVal
        If _RetVal <> 1 Then

            Select Case objProfile.Member.User_Type
                Case "E"
                    Response.Redirect("~/Dashboard.aspx")
                    Exit Select

                Case "S"
                    Response.Redirect("~/DashboardSupplier.aspx")
                    Exit Select
                Case Else
            End Select
            'Else
            '    Response.Redirect("Users/changepassword.aspx")
        End If

    End Sub

    Protected Sub lstCompany_OnItemDataBound(sender As Object, e As ListViewItemEventArgs) Handles lstCompany.ItemCreated
        If (e.Item.ItemType = ListViewItemType.DataItem) Then
            Dim currentItem As ListViewDataItem = CType(e.Item, ListViewDataItem)
            Dim CompanyID = lstCompany.DataKeys(currentItem.DataItemIndex)("CompanyID").ToString()
            Dim DivhidenShow As System.Web.UI.Control = CType(currentItem.FindControl("DivhidenShow"), System.Web.UI.Control)

            If (CompanyID = 1) Then
                DivhidenShow.Visible = True
            Else
                DivhidenShow.Visible = False
            End If

        End If
    End Sub
    Protected Sub lstCompany_SelectedIndexChanging(sender As Object, e As System.Web.UI.WebControls.ListViewSelectEventArgs) Handles lstCompany.SelectedIndexChanging
    End Sub


    'Public Function GetMACAddress() As String
    '    Dim mc As ManagementClass = New ManagementClass("Win32_NetworkAdapterConfiguration")
    '    Dim moc As ManagementObjectCollection = mc.GetInstances()
    '    Dim MACAddress As String = String.Empty

    '    For Each mo As ManagementObject In moc

    '        If MACAddress = String.Empty Then
    '            If CBool(mo("IPEnabled")) = True Then MACAddress = mo("MacAddress").ToString()
    '        End If

    '        mo.Dispose()
    '    Next

    '    MACAddress = MACAddress.Replace(":", "")
    '    Return MACAddress
    'End Function

    'Public Function GetMACAddress() As String
    '    Dim hostName As String = Dns.GetHostName()
    '    Console.WriteLine(hostName)
    '    Dim myIP As String = Dns.GetHostByName(hostName).AddressList().ToString()
    '    Dim ss As String = Request.UserHostAddress.ToString()
    '    Console.WriteLine("My IP Address is :" & myIP)
    'End Function

    Public Function GetMACAddress() As String
        Dim host = Dns.GetHostEntry(Dns.GetHostName())

        For Each ip In host.AddressList

            If ip.AddressFamily = AddressFamily.InterNetwork Then
                Return ip.ToString()
            End If
        Next
    End Function

    'Public Shared Function GetMACAddress() As String
    '    Dim host = Dns.GetHostByAddress(Dns.GetHostByAddress())

    '    For Each ip In host.AddressList

    '        If ip.AddressFamily = AddressFamily.InterNetwork Then
    '            Return ip.ToString()
    '        End If
    '    Next

    '    Throw New Exception("No network adapters with an IPv4 address in the system!")
    'End Function

    'Public Function GetMACAddress() As String
    '    Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces
    '    Dim sMacAddress As String = String.Empty
    '    For Each adapter As NetworkInterface In nics
    '        If (sMacAddress = String.Empty) Then
    '            Dim properties As IPInterfaceProperties = adapter.GetIPProperties
    '            sMacAddress = adapter.GetPhysicalAddress.ToString
    '        End If
    '    Next
    '    Return sMacAddress
    'End Function

    Private Sub GetIPAddress()

    End Sub
End Class

