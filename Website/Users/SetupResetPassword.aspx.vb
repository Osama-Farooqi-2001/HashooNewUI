Imports System.Security.Cryptography
Imports Security.SecurityBOL
Imports System.Data

Partial Class SetupResetPassword
    Inherits System.Web.UI.Page

#Region "Declaration"
    Public MU As MembershipUser
    Dim SRPB As SetupResetPasswordBO
    Dim ChangeUserPasswordBO As SetupChangeUserPasswordBusinessObject
    Dim FormID As Integer = 298
#End Region

#Region "Procedure"
    Sub LoadStartupData()
        Dim rst As Result
        rst = SRPB.GetStartupData()
        If rst.ResultSet.Tables.Count > 0 Then
            HttpContext.Current.Session("UserID") = rst.ResultSet.Tables(0)
        End If
    End Sub
#End Region

#Region "Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        SRPB = New SetupResetPasswordBO
        ChangeUserPasswordBO = New SetupChangeUserPasswordBusinessObject
        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            If Session("SecurityUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                End If
            End If
            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = False Then
                Me.btnSave.Enabled = False

                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
            Else
                Me.btnSave.Enabled = True
                LoadStartupData()
            End If
        End If

    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim blnValid As Boolean = True
            Dim objUser As MembershipUser = Nothing
            objUser = Membership.GetUser(txtUserID.Text)

            ChangeUserPasswordBO.UnlockAccount(txtUserID.Text)

            Dim str As String = objUser.GetPassword()
            MU = Membership.GetUser(txtUserID.Text)

            Dim TempPassword As String
            TempPassword = System.Guid.NewGuid.ToString("N").Substring(0, 8)

            MU.ChangePassword(str, TempPassword)
            Membership.UpdateUser(MU)
            ChangeUserPasswordBO.UpdatePassword(txtUserID.Text)
            SendEmail()
            Alert.Show(txtUserID.Text + " password had been reset.")
            'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert(' Password changed successfully!'); window.location.href='../../default4.aspx'", True)
        Catch ex As Exception
            Alert.Show(ex.Message)
        End Try
    End Sub

    Protected Sub SendEmail()
        Try
            Dim statements(12) As String
            Dim objProfile As UserProfileProperties
            objProfile = UserProfileInfo.ProfileObject(txtUserID.Text)

            Dim objUser As MembershipUser = Nothing
            objUser = Membership.GetUser(txtUserID.Text)

            Dim Subject As String = "P2P-Reset Password"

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
                'Alert.Show("Your password has been emailed to you.")
            Catch ex As Exception
                'Me.lblError.Text = " error while sending an email : " & ex.Message
                Exit Sub
            End Try

        Catch ex As Exception
            'Me.lblError.Text = " error while making email construction  : " & ex.Message
            Exit Sub
        End Try

    End Sub

#End Region

#Region "Web Methods"
    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetList(prefixText As String, count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As New List(Of String)()
        dt = DirectCast(HttpContext.Current.Session("UserID"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Employee_ID Like  '%" & prefixText & "%' OR User_ID Like '%" & prefixText & "%' OR Full_Name Like '%" & prefixText & "%'"
            'dv.RowFilter = "CRC like  '%" & prefixText & "%' "
            dv.Sort = "Full_Name Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv
                If indx <= count Then
                    'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("CRC").ToString(), dvr("CRC").ToString()))
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Employee_ID") + "  |  " + dvr.Item("User_ID") + " | " + dvr.Item("Full_Name").ToString(), dvr.Item("User_ID")))
                    indx += 1
                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function
#End Region

End Class
