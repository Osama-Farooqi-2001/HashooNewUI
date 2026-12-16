Imports Security.SecurityBOL
Imports Modules.Common
Imports System.Data

Partial Class Inventory_Default
    Inherits System.Web.UI.Page
    Private objDataBase As SqlDataAccessLayer

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            objDataBase = New SqlDataAccessLayer(Connections.Inventory)
            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Inventory)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                    End If
                End If
                setDSApplication()
                'rst = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                'If rst.IsSuccessful Then
                '    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                '        Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                '    End If
                'End If
            End If
        Catch ex As Exception
            Response.Write(ex.ToString)
        End Try
    End Sub

    Private Sub setDSApplication()
        If HttpContext.Current.Session("DSOriginType") Is Nothing Then
            HttpContext.Current.Session("DSOriginType") = getDSOriginType()
        End If
        If HttpContext.Current.Session("DSFinancialDate") Is Nothing Then
            HttpContext.Current.Session("DSFinancialDate") = getDSFinancialDate()
        End If
    End Sub

    Private Function getDSFinancialDate() As DataTable
        Dim _myTable As DataTable
        Try
            _myTable = objDataBase.QueryTable("select top 1 convert(varchar,Start_Date,101) 'Start_Date', convert(varchar,End_Date,101) 'End_Date'  from SETUP_FINANCIAL_YEAR_MASTER order by start_date desc")
            Return _myTable

        Catch ex As Exception
            Response.Write(ex.ToString)
            Return Nothing
        End Try
    End Function

    Private Function getDSOriginType() As DataSet
        Dim _ds As New DataSet
        Try
            _ds.ReadXml(Request.PhysicalApplicationPath & "inventory\xml\OriginType.xml")
            Return _ds

        Catch ex As Exception
            Response.Write(ex.ToString)
            Return Nothing
        End Try
    End Function
End Class
