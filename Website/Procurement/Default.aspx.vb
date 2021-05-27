Imports Security.SecurityBOL
Imports Modules.Common
Imports Procurement.ProcurementBOL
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
        Try
            'System.Web.HttpContext.Current.Response.Write("<SCRIPT LANGUAGE=""JavaScript"">alert('You aren't authenticated!')</SCRIPT>")

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name

                'If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Procurement)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Response.Redirect("../default.aspx")
                        Exit Sub
                        'System.Web.HttpContext.Current.Response.Write("<SCRIPT LANGUAGE=""JavaScript"">alert('You aren't allowed to access the page!')</SCRIPT>")
                        'Alert.Show("You aren't allowed to access the page!")
                        'Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    End If
                End If

                'End If



            End If

        Catch ex As Exception
            Response.Write(ex.ToString)
        End Try

    End Sub
End Class
