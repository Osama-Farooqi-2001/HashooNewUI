Imports System.Xml
Imports System.Drawing
Imports System.Data
Imports Modules.Common
Imports Security.SecurityBOL
Imports SecurityCS.BAL
Imports System.Globalization


Partial Class MasterHome
    Inherits System.Web.UI.MasterPage
#Region "Declaration"
    Private AntiXsrfTokenKey As String = "__AntiXsrfToken"
    Private AntiXsrfUserNameKey As String = "__AntiXsrfUserName"
    Private _antiXsrfTokenValue As String
    Private Shared tokengenerated As Boolean = False
    Private Shared UserIsAuthentic As Boolean = True
    Dim currentuser As MembershipUser
    Dim CVBO As CatalogViewBO
#End Region

#Region "Procedure"
    Private Shared Function UppercaseFirst(value As String) As String
        Return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(value.ToLower())
    End Function

    Private Sub loadStatupdata()
        Dim rst As New Result()
        rst = CVBO.CatalogViewStartUpData()

        ddlList.DataSource = rst.ResultSet.Tables(0)
        ddlList.DataTextField = "Category_Name"
        ddlList.DataValueField = "Category_ID"
        ddlList.DataBind()
        ddlList.Items.Insert(0, New ListItem("---Select---", "0"))
    End Sub
#End Region

#Region "Events"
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

    'Protected Sub LoggedInMenu_MenuItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs)
    '    If e.Item.NavigateUrl().StartsWith("#") Then
    '        e.Item.NavigateUrl = String.Concat(Request.Url.AbsoluteUri, "#", Now.Ticks)
    '    End If

    '    Dim myMenu As Menu = CType(sender, Menu)
    '    Dim blmRemoveRole As Boolean = False
    '    Dim formid As Object
    '    Dim role = CType(e.Item.DataItem, System.Web.SiteMapNode).Roles
    '    formid = CType(e.Item.DataItem, System.Web.SiteMapNode).Item("formid")
    '    If Not formid Is Nothing Then
    '        Dim r As String = ""
    '        If role.Count > 0 Then
    '            r = role.Item(0).ToString()
    '        End If
    '        If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), CInt(formid), "CanView") = False Then
    '            blmRemoveRole = True
    '        ElseIf r = "conditional" And Session("UserType") = "S" And UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), CInt(formid), "CanView") <> False Then
    '            blmRemoveRole = True
    '        End If
    '        If blmRemoveRole Then
    '            If e.Item.Parent Is Nothing Then
    '                myMenu.Items.Remove(e.Item)
    '            Else
    '                e.Item.Parent.ChildItems.Remove(e.Item)
    '                Count += 1
    '            End If
    '        End If
    '    End If
    'End Sub

    Protected Sub LoggedInMenu_MenuItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs)
        If e.Item.NavigateUrl().StartsWith("#") Then
            e.Item.NavigateUrl = String.Concat(Request.Url.AbsoluteUri, "#", Now.Ticks)
        End If
        Dim userBO As New LoginBusinessObject()
        Dim rst As Result = userBO.GetUserRightsNew(Context.User.Identity.Name)

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Session("UserRights") = rst.ResultSet.Tables(0)
                'Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                Session("UserType") = rst.ResultSet.Tables(1).Rows(0)("UserType")
            Else
                'Response.Redirect("../../default4.aspx", True)
            End If
        End If

        Dim myMenu As Menu = CType(sender, Menu)
        Dim blmRemoveRole As Boolean = False
        Dim formid As Object
        formid = CType(e.Item.DataItem, System.Web.SiteMapNode).Item("formid")
        If Not formid Is Nothing Then
            If Session("UserType") = "E" And UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), CInt(formid), "CanView") = False Then
                blmRemoveRole = True
            ElseIf Session("UserType") = "S" And UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), CInt(formid), "CanPrepare") = False Then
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
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As EventArgs)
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


                Page.ViewStateUserKey = _antiXsrfTokenValue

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
            'Response.Write(e.ToString())
            Response.Redirect("login.aspx")
        End Try


    End Sub
    Protected Sub master_Page_PreLoad(sender As Object, e As EventArgs)

        If Not IsPostBack Then

            Session(AntiXsrfTokenKey) = Page.ViewStateUserKey


            Session(AntiXsrfUserNameKey) = If(Context.User.Identity.Name, [String].Empty)

        Else

            If (Session(AntiXsrfTokenKey) <> _antiXsrfTokenValue Or Session(AntiXsrfUserNameKey) <> (If(Context.User.Identity.Name, [String].Empty))) Then
                If tokengenerated = False Then
                    Throw New InvalidOperationException("Validation of Anti-XSRF token failed.")
                    'Response.Redirect("~/login.aspx")
                Else
                    Response.Redirect("~/Dashboard.aspx")
                End If
            End If

        End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If AppUtility.SelectedCompanyID = 1 Then
                HyperLink1.Visible = True
                Image1.ImageUrl = "~/Images/newImageAssets/layout_01.png"

            Else
                'HyperLink2.Visible = False
                HyperLink1.Visible = True
                Image1.ImageUrl = "~/Images/newImageAssets/header_01.jpg"
                Image1.Width = "80"

            End If

            Dim blnLogin As Boolean = False
            Dim LoginBO As New LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
            CVBO = New CatalogViewBO()
            Dim rst1 As Result = LoginBO.GetUserSessionId(Context.User.Identity.Name)
            Dim getusersession As String = rst1.ResultSet.Tables(0).Rows(0)(0).ToString()
            getusersession = CryptorEngine.Decrypt(getusersession, True)



            Dim UserSessionId As String = Request.Cookies("UserSessionId").Value
            If getusersession <> UserSessionId Then
                'UserIsAuthentic = False
                'Session.Clear()
                'Session.Abandon()
                'Session.RemoveAll()
                ''ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Someone is already logged in with same User ID or Your session may be expired, please try to re-login!')", True)
                'Response.Cookies("UserSessionId").Expires = DateTime.Now.AddMonths(-20)
                'Response.Cookies("ERPSystem.ASPXAUTH").Expires = DateTime.Now.AddMonths(-20)
                'Response.Cookies(AntiXsrfTokenKey).Value = String.Empty
                'Response.Cookies(AntiXsrfTokenKey).Expires = DateTime.Now.AddMonths(-20)
                'Response.Redirect("~/login.aspx")
                Dim userBOA As New LoginBusinessObject()
                Dim rst2 As Result = userBOA.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                If rst2.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                    'CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + "</u>  to P2P <br/> Vendor Module"
                    CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                    CType(LoginView3.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                    Dim userCom = LoginBO.GetUserCompaniesDetailData(HttpContext.Current.User.Identity.Name, AppUtility.SelectedCompanyID)
                    Dim LinkLogout As HtmlAnchor
                    LinkLogout = CType(Master.FindControl("viewprofile"), HtmlAnchor)
                    LinkLogout.Attributes.Add("onclick", "return false;")
                    If (userCom.ResultSet.Tables(0).Rows.Count > 1) Then
                        LblCompanyName.Visible = True
                        LinkCompany.Visible = True
                        LblCompanyName.Text = "Switch to" + " " + userCom.ResultSet.Tables(1).Rows(0)(1) '"Hashwani Hotels Limited"
                        txtCompany_ID.Text = userCom.ResultSet.Tables(1).Rows(0)(0)
                        Session("Company_ID") = userCom.ResultSet.Tables(1).Rows(0)(0)
                    End If
                    'lblUsrName.Text = strEmpName
                Else
                    'CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + " </u>  to P2P <br/> Buyer Module"
                    CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                    CType(LoginView3.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                    Dim userCom = LoginBO.GetUserCompaniesDetailData(HttpContext.Current.User.Identity.Name, AppUtility.SelectedCompanyID)

                    If (userCom.ResultSet.Tables(0).Rows.Count > 1) Then
                        LblCompanyName.Visible = True
                        LinkCompany.Visible = True
                        LblCompanyName.Text = "Switch to" + " " + userCom.ResultSet.Tables(1).Rows(0)(1) '"Hashwani Hotels Limited"
                        txtCompany_ID.Text = userCom.ResultSet.Tables(1).Rows(0)(0)
                        Session("Company_ID") = userCom.ResultSet.Tables(1).Rows(0)(0)
                    End If
                    'lblUsrName.Text = strEmpName
                End If
                Exit Sub

            Else
                UserIsAuthentic = True
                If Not Page.IsPostBack Then
                    Me.Page.Title = "..:: Procure-To-Pay ::.."
                    If Not LoginView2 Is Nothing Then
                        If Context.User.Identity.IsAuthenticated Then
                            loadStatupdata()

                            Dim userBOA As New LoginBusinessObject()
                            Dim rst2 As Result = userBOA.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                            If rst2.IsSuccessful Then

                                If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                                    Dim strEmpName As String


                                    strEmpName = rst2.ResultSet.Tables(1).Rows(0)(0).ToString()

                                    strEmpName = UppercaseFirst(strEmpName)


                                    If rst2.ResultSet.Tables(1).Rows(0)("UserType") = "S" Then
                                        'CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + "</u>  to P2P <br/> Vendor Module"
                                        CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                                        CType(LoginView3.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                                        viewProfile.Attributes.Add("style", "display:none;")

                                        'lblUsrName.Text = strEmpName
                                    Else
                                        'CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome <u> " + strEmpName + " </u>  to P2P <br/> Buyer Module"
                                        CType(LoginView2.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                                        CType(LoginView3.FindControl("lblLoginEmployeeName"), Label).Text = "Welcome " + HttpContext.Current.User.Identity.Name
                                        'lblUsrName.Text = strEmpName
                                    End If
                                End If

                                'Added By Ahmer, Check If User haven't change password till 45 Days?
                                Dim Days As Integer = ConfigurationManager.AppSettings("PasswordExpiryDays")
                                Dim LastPassChangeDate As Date = currentuser.LastPasswordChangedDate.Date
                                Dim PasswordExpiry As Integer = (DateTime.Now.Date - LastPassChangeDate).TotalDays

                                If PasswordExpiry = Days Or PasswordExpiry > Days Then
                                    Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "click1", "alert('Your password has expired! You must change your password.')", True)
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

                                If HttpContext.Current.Session("forceRouttoChangePassword") = "1" Then
                                    Dim path As String = HttpContext.Current.Request.Url.AbsolutePath
                                    ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "click1", "alert('Your password has expired! You must change your password.')", True)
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
                                rst = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
                                If rst.IsSuccessful Then
                                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                                        blnLogin = True
                                    Else
                                        blnLogin = False
                                    End If
                                End If
                                If blnLogin = False Then
                                    Response.Write("<Script Language=JavaScript>alert('Access restricted or your session has expired!')</Script>")
                                    Exit Sub
                                End If
                            End If
                            Me.FillCatalogView()
                        End If
                    End If

                    Dim userCom = LoginBO.GetUserCompaniesDetailData(HttpContext.Current.User.Identity.Name, AppUtility.SelectedCompanyID)

                    If (userCom.ResultSet.Tables(0).Rows.Count > 1) Then
                        LblCompanyName.Visible = True
                        LinkCompany.Visible = True
                        LblCompanyName.Text = "Switch to" + " " + userCom.ResultSet.Tables(1).Rows(0)(1) '"Hashwani Hotels Limited"
                        txtCompany_ID.Text = userCom.ResultSet.Tables(1).Rows(0)(0)
                        Session("Company_ID") = userCom.ResultSet.Tables(1).Rows(0)(0)
                    End If
                    If AppUtility.SelectedCompanyID = String.Empty Then
                        FormsAuthentication.RedirectToLoginPage()
                    End If
                    'Dim ddlCompany As DropDownList = CType(LoginView2.FindControl("ddlCompany"), DropDownList)
                    If ddlCompany.Items.Count = 0 Then
                        Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
                        Dim rstUser As New Result
                        rstUser = CUBO.GetUserCompaniesData(HttpContext.Current.User.Identity.Name)
                        If rstUser.IsSuccessful Then
                            ddlCompany.DataSource = rstUser.ResultSet.Tables(0)
                            ddlCompany.DataTextField = "CompanyName"
                            ddlCompany.DataValueField = "CompanyID"
                            ddlCompany.DataBind()
                            ddlCompany.SelectedValue = AppUtility.SelectedCompanyID
                        End If
                    End If


                End If
            End If
        Catch ex As Exception
            Alert.Show(ex.ToString())

        End Try
    End Sub

    Protected Sub ddlList_SelectedIndexChanged(sender As Object, e As EventArgs)
        Me.FillCatalogView()
    End Sub

    Protected Sub FillCatalogView()
        Dim value As Integer = ddlList.SelectedValue.Trim()
        Dim employee_id As Integer = AppUtility.GetEmployeeID
        rptddllist.DataSource = CVBO.CatalogViewGETITEMS(value, employee_id).ResultSet.Tables(0)
        rptddllist.DataBind()
    End Sub

    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As System.EventArgs)
        Dim ddlCompany As DropDownList = CType(sender, DropDownList)
        UserProfileInfo.GetProfile.SetConnectionStringByCompanyID(ddlCompany.SelectedValue)
        AppUtility.SelectedCompanyID = ddlCompany.SelectedValue
        Response.Redirect("~/Dashboard.aspx")
    End Sub
#End Region


End Class

