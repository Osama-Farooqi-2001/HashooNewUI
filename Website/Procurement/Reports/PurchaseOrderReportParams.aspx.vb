Imports Modules.Common
Imports Procurement.ProcurementBOL
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class PurchaseOrderReportParams
    Inherits System.Web.UI.Page

#Region "Declarations"
    'Dim POReportID As Integer = 84
    Dim POReportID As Integer = 82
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
            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Procurement)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If



            If UtilityMethods.IsRightAllowed(Session("UserRights"), POReportID, "CanView") = False Then
                Alert.Show("You aren't allowed to access the page!")
                Response.Redirect("../default.aspx", True)
            End If
        End If
    End Sub

    Protected Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try

            Me.rfvTransactionID.Enabled = True

            If Page.IsValid Then
                Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel2, Me.GetType(), "click", "window.open('PurchaseOrderReport.aspx?POTransID='" & Me.txtTransactionID.Text.Trim & "','','resizable=yes,scrollbars,status=yes')", True)
            End If

        Catch ex As Exception
            Me.lblerror.Visible = True
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

#End Region

End Class
