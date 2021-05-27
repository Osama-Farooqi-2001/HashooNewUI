Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class UserPendingCountReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim TransactionPendingCountReportID As Integer = 131
    Private LoginBO As LoginBusinessObject
#End Region

#Region "Procedure"

    Public Sub LoadStartupData()
        LoginBO = New LoginBusinessObject
        Dim rst As Result = LoginBO.GetUserLoginReportStartUpData()

        If rst.IsSuccessful Then

            Me.ddlUserID.DataSource = rst.ResultSet.Tables(0)
            Me.ddlUserID.DataTextField = "Emp_Name"
            Me.ddlUserID.DataValueField = "User_ID"
            Me.ddlUserID.DataBind()
            Me.ddlUserID.Items.Insert(0, New ListItem("-- All Working --", ""))

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub

    Public Sub fillGVList()
        LoginBO = New LoginBusinessObject
        Dim rst As Result = LoginBO.GetPendingCount(Me.ddlUserID.SelectedValue)

        If rst.IsSuccessful Then
            Me.gvList.Visible = True
            Me.gvList.Caption = "Report for User: " & Me.ddlUserID.SelectedItem.Text
            Me.gvList.DataSource = rst.ResultSet.Tables(0)
            Me.gvList.DataBind()

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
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

        Master.FindControl("MenuPlaceHolder").Visible = True
        If Not Page.IsPostBack Then

            Session("UserName") = User.Identity.Name
            Dim blnLogin As Boolean = False
            Dim userBO As New LoginBusinessObject()
            Dim rst As Result
            If Session("SecurityUserRights") Is Nothing Then
                rst = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                        blnLogin = True
                    Else
                        blnLogin = False
                    End If
                End If
            Else
                blnLogin = True
            End If
            If Not blnLogin Then
                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                Exit Sub
            End If

            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), TransactionPendingCountReportID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                Response.Redirect("../default.aspx", True)
            End If

            Me.LoadStartupData()
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.fillGVList()
    End Sub

#End Region

End Class
