Imports Security.SecurityBOL
Imports Modules.Common
Imports Invoicing.InvoicingBOL

Imports System.Data

Partial Class _Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Try
                Session("UserName") = User.Identity.Name
                'If Session("InvoicingUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Invoicing)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InvoicingUserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Response.Redirect("../default.aspx", True)
                    End If
                End If

                'End If
            Catch ex As Exception
                Response.Write(ex.ToString)
            End Try
        End If
    End Sub

End Class
