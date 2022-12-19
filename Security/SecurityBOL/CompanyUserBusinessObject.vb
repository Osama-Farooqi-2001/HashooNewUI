Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class CompanyUserBusinessObject

#Region "Declarations"
    Private CompanyUserDO As CompanyUserDataObject
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        If Not String.IsNullOrEmpty(connectionString) Then
            'CompanyUserDO.SetConnection(connectionString)
            CompanyUserDO = New CompanyUserDataObject(connectionString)
        Else
            CompanyUserDO = New CompanyUserDataObject(Connections.MASTER_SETUP)
        End If
    End Sub

    Public Function GetCompany(ByVal CompanyId As Integer) As Result
        Return CompanyUserDO.GetCompany(CompanyId)
    End Function

    Public Function GetUserCompaniesData(UserName As String) As Result
        Return CompanyUserDO.GetUserCompaniesData(UserName)
    End Function

   
    Public Function GetUser(CompanyID As Integer) As Result
        Return CompanyUserDO.GetUser(CompanyID)
    End Function

    Public Function GetUserSearchDataById(ByVal CompanyID As Integer, ByVal UserID As String, ByVal PropertyId As Integer, ByVal DepartmentId As Integer) As Result
        Return CompanyUserDO.GetUserSearchDataById(CompanyID, UserID, PropertyId, DepartmentId)
    End Function

    Public Function InsertCompanyUser(ByVal UserNames As String, CompanyID As String, ByVal CheckingValue As String) As Result

        Dim con As SqlConnection = CompanyUserDO.GetConnection()
        Try
            con.Open()

            Dim rst2 As Result = Nothing
            Dim params As New ArrayList

            params.Add(New SqlParameter("@UserName", UserNames))
            params.Add(New SqlParameter("@CompanyID", CompanyID))
            params.Add(New SqlParameter("@CheckValue", CheckingValue))
            rst2 = CompanyUserDO.InsertCompanyUser(params)

            If Not rst2.IsSuccessful Then
                Return rst2
            Else
                params.Clear()
                Return rst2
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try
    End Function
    Public Function AssignCompanyUserManually(ByVal UserNames As String, CompanyID As Integer) As Result

        Dim con As SqlConnection = CompanyUserDO.GetConnection()
        Try
            con.Open()

            Dim rst2 As Result = Nothing
            Dim params As New ArrayList

            params.Add(New SqlParameter("@CompanyID", CompanyID))
            params.Add(New SqlParameter("@UserName", UserNames))
            rst2 = CompanyUserDO.AssignCompanyUserManually(params)

            If Not rst2.IsSuccessful Then
                Return rst2
            Else
                params.Clear()
                Return rst2
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try
    End Function
#End Region

End Class
