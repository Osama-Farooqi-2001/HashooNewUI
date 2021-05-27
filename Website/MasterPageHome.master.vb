Imports System.Xml
Imports System.Drawing
Imports System.Data
Imports Modules.Common
Imports Security.SecurityBOL
Imports SecurityCS.BAL
Imports System.Web.UI.WebControls
Partial Class MasterPageHome
    Inherits System.Web.UI.MasterPage

#Region "Declaration"
    Private AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String
    Private Shared tokengenerated As Boolean = False
    Private Shared UserIsAuthentic As Boolean = True
    Dim currentuser As MembershipUser
#End Region

#Region "Events"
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
        Response.Cookies(AntiXsrfTokenKey).Value = String.Empty
        Response.Cookies(AntiXsrfTokenKey).Expires = DateTime.Now.AddMonths(-20)
        If Request.Cookies("ASP.NET_SessionId") IsNot Nothing Then
            Response.Cookies("ASP.NET_SessionId").Value = String.Empty
            Response.Cookies("ASP.NET_SessionId").Expires = DateTime.Now.AddMonths(-20)
        End If
    End Sub

    Protected Sub LoggedInMenu_MenuItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs)

        If e.Item.NavigateUrl().StartsWith("#") Then
            e.Item.NavigateUrl = String.Concat(Request.Url.AbsoluteUri, "#", Now.Ticks)
        End If

        Dim myMenu As Menu = CType(sender, Menu)
        Dim blmRemoveRole As Boolean = False
        Dim formid As Object
        formid = CType(e.Item.DataItem, System.Web.SiteMapNode).Item("formid")
        If Not formid Is Nothing Then
            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), CInt(formid), "CanView") = False Then
                blmRemoveRole = True
            End If
            If blmRemoveRole Then
                If e.Item.Parent Is Nothing Then
                    myMenu.Items.Remove(e.Item)
                Else
                    e.Item.Parent.ChildItems.Remove(e.Item)
                End If
            End If
        End If

    End Sub
    Protected Sub Page_Init(sender As Object, e As EventArgs)
        Try
            currentuser = Membership.GetUser(Context.User.Identity.Name)
            'First, check for the existence of the Anti-XSS cookie
            Dim requestCookie = Request.Cookies(AntiXsrfTokenKey)
            Dim requestCookieGuidValue As Guid
            'If the CSRF cookie is found, parse the token from the cookie.
            'Then, set the global page variable and view state user
            'key. The global variable will be used to validate that it matches in the view state form field in the Page.PreLoad
            'method.
            If requestCookie IsNot Nothing AndAlso Guid.TryParse(requestCookie.Value, requestCookieGuidValue) Then
                'Set the global token variable so the cookie value can be
                'validated against the value in the view state form field in
                'the Page.PreLoad method.
                _antiXsrfTokenValue = requestCookie.Value

                'Set the view state user key, which will be validated by the
                'framework during each request
                Page.ViewStateUserKey = _antiXsrfTokenValue
            Else
                'Generate a new Anti-XSRF token
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N")

                'Set the view state user key, which will be validated by the
                'framework during each request
                Page.ViewStateUserKey = _antiXsrfTokenValue

                'Create the non-persistent CSRF cookie
                'Set the HttpOnly property to prevent the cookie from
                'being accessed by client side script

                'Add the Anti-XSRF token to the cookie value
                Dim responseCookie = New HttpCookie(AntiXsrfTokenKey) With {
                    .HttpOnly = True,
                    .Value = _antiXsrfTokenValue
                }

                'If we are using SSL, the cookie should be set to secure to
                'prevent it from being sent over HTTP connections
                If FormsAuthentication.RequireSSL AndAlso Request.IsSecureConnection Then
                    responseCookie.Secure = True
                End If

                'Add the CSRF cookie to the response
                Response.Cookies.[Set](responseCookie)

            End If
            master_Page_PreLoad(sender, e)
        Catch ex As Exception
            Response.Write(e.ToString())
        End Try
        
    End Sub
    Protected Sub master_Page_PreLoad(sender As Object, e As EventArgs)
        'If Not Request.IsSecureConnection Then
        '    Dim redirectUrl As String = Request.Url.ToString().Replace("http:", "https:")
        '    Response.Redirect(redirectUrl)
        'End If
        'During the initial page load, add the Anti-XSRF token and user
        'name to the ViewState
        If Not IsPostBack Then
            'Set Anti-XSRF token
            'ViewState(AntiXsrfTokenKey) = Page.ViewStateUserKey
            Session(AntiXsrfTokenKey) = Page.ViewStateUserKey

            'If a user name is assigned, set the user name
            'ViewState(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, [String].Empty)
            Session(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, [String].Empty)
            'During all subsequent post backs to the page, the token value from
            'the cookie should be validated against the token in the view state
            'form field. Additionally user name should be compared to the
            'authenticated users name
        Else
            'Validate the Anti-XSRF token
            'If (ViewState(AntiXsrfTokenKey) <> _antiXsrfTokenValue Or ViewState(AntiXsrfUserNameKey) <> (If(Context.User.Identity.Name, [String].Empty))) Then
            If (Session(AntiXsrfTokenKey) <> _antiXsrfTokenValue Or Session(AntiXsrfUserNameKey) <> (If(Context.User.Identity.Name, [String].Empty))) Then
                Throw New InvalidOperationException("Validation of Anti-XSRF token failed.")
            End If

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Response.Redirect("~/default4.aspx", True)

            'If Not Request.IsLocal And Not Request.IsSecureConnection Then
            '    Dim redirectUrl As String = Request.Url.ToString().Replace("http:", "https:")
            '    Response.Redirect(redirectUrl, False)
            'End If

            Dim blnLogin As Boolean = False

            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
            Dim rst1 As Result = LoginBO.GetUserSessionId(Context.User.Identity.Name)
            Dim getusersession As String = rst1.ResultSet.Tables(0).Rows(0)(0).ToString()
            getusersession = CryptorEngine.Decrypt(getusersession, True)
            Dim UserSessionId As String = Request.Cookies("UserSessionId").Value

            If getusersession <> UserSessionId Then
                UserIsAuthentic = False
                Session.Clear()
                Session.Abandon()
                Session.RemoveAll()
                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('You were already logged in and didn’t sign-out properly or your session may be expired, please try to re-login!')", True)
                Response.Cookies("UserSessionId").Expires = DateTime.Now.AddMonths(-20)
                Response.Cookies("ERPSystem.ASPXAUTH").Expires = DateTime.Now.AddMonths(-20)
                Response.Cookies(AntiXsrfTokenKey).Value = String.Empty
                Response.Cookies(AntiXsrfTokenKey).Expires = DateTime.Now.AddMonths(-20)
                Response.Redirect("~/login.aspx")
                Exit Sub
            Else
                UserIsAuthentic = True
                cview.Attributes.Add("style", "display:none")
                If Not Page.IsPostBack Then
                    Me.Page.Title = "..:: Procure-To-Pay ::.."
                    If Not LoginView2 Is Nothing Then
                        If Context.User.Identity.IsAuthenticated Then
                            CType(LoginView2.FindControl("lblCompanyName"), Label).Text = UserProfileInfo.GetProfile.CompanyName

                            Dim userBOA As New LoginBusinessObject()
                            ''Dim rst2 As Result = userBOA.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                            ''Dim rst2 As Result = userBOA.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Security)
                            Dim rst2 As Result = userBOA.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                            If rst2.IsSuccessful Then
                                cview.Attributes.Add("style", "display:block")
                                If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                                    Dim strEmpName As String

                                    strEmpName = rst2.ResultSet.Tables(1).Rows(0)(0).ToString()

                                    If rst2.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                                        CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + "</u>  to P2P <br/> Vendor Module"
                                        cview.Visible = False
                                    Else
                                        CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + " </u>  to P2P <br/> Buyer Module"
                                    End If

                                    ''CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = rst2.ResultSet.Tables(1).Rows(0)(0)
                                    ''CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "test"
                                End If

                                'If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                                '    CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = rst2.ResultSet.Tables(1).Rows(0)(0)
                                'End If

                                'Added By Ahmer, Check If User haven't change password till 45 Days?
                                Dim Days As Integer = ConfigurationManager.AppSettings("PasswordExpiryDays")
                                Dim LastPassChangeDate As Date = currentuser.LastPasswordChangedDate.Date
                                Dim PasswordExpiry As Integer = (DateTime.Now.Date - LastPassChangeDate).TotalDays

                                If PasswordExpiry = Days Or PasswordExpiry > Days Then
                                    Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                    'Response.Write("<Script Language=JavaScript>alert('Your password has expired! You must change your password.')</Script>")
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Your password has expired! You must change your password.')", True)
                                    If path <> "/Users/changepassword.aspx" Then
                                        Response.Redirect("~/Users/changepassword.aspx")
                                    End If
                                End If

                                If HttpContext.Current.Session("forceRouttoChangePassword") = Nothing Then
                                    Dim LoginBO1 As New LoginBusinessObject()
                                    Dim rstPassValidate As Result
                                    rstPassValidate = LoginBO1.ValidateIs_Pass_Reset(Context.User.Identity.Name)
                                    HttpContext.Current.Session("forceRouttoChangePassword") = IIf(rstPassValidate.ResultSet.Tables(0).Rows(0)(0).ToString() = "False", 0, 1)
                                End If
                                'If HttpContext.Current.Session("forceRouttoChangePassword") = "0" Then
                                'End If
                                If HttpContext.Current.Session("forceRouttoChangePassword") = "1" Then
                                    Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                    'Response.Write("<Script Language=JavaScript>alert('Your password has expired! You must change your password.')</Script>")
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Your password has expired! You must change your password.')", True)
                                    If path <> "/Users/changepassword.aspx" Then
                                        Response.Redirect("~/Users/changepassword.aspx")
                                    End If
                                End If

                            End If

                            If Session("SecurityUserRights") Is Nothing Then
                                Session("UserName") = HttpContext.Current.User.Identity.Name
                                'Dim blnLogin As Boolean = False
                                Dim userBO As New LoginBusinessObject()
                                Dim rst As Result
                                ''rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Security)
                                rst = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                                If rst.IsSuccessful Then
                                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                                        blnLogin = True
                                        ''CType(LoginView2.FindControl("Label1"), Label).Text = rst.ResultSet.Tables(2).Rows(0)(0)
                                    Else
                                        blnLogin = False
                                    End If
                                End If
                                If blnLogin = False Then
                                    Response.Write("<Script Language=JavaScript>alert('Access restricted or your session has expired!')</Script>")
                                    Exit Sub
                                End If
                            End If

                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            Alert.Show(ex.ToString())
            'Response.Redirect("~/login.aspx")
        End Try
    End Sub
#End Region



End Class

