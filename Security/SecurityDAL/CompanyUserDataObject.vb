Imports System.Data.SqlClient
Imports Modules.Common

Public Class CompanyUserDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetCompany(ByVal CompanyId As Integer) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Dim param As New SqlParameter

        Try
            objCommand.Parameters.Add("@CompanyId", SqlDbType.VarChar).Value = CompanyId
            rst = objDataBase.FillDataSet("SP_GET_COMPANY", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetUserCompaniesData(UserName As String) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Dim param As New SqlParameter

        param.ParameterName = "UserName"
        param.Value = UserName

        objCommand.Parameters.Add(param)
        Try
            rst = objDataBase.FillDataSet("SP_GET_USER_COMPANY", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
  

    Public Function GetUser(CompanyID As Integer) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Dim param As New SqlParameter

        param.ParameterName = "CompanyID"
        param.Value = CompanyID

        objCommand.Parameters.Add(param)
        Try
            rst = objDataBase.FillDataSet("SP_GET_USER", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetUserSearchDataById(ByVal CompanyID As Integer, ByVal UserID As String, ByVal PropertyId As Integer, ByVal DepartmentId As Integer) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand

        Try

            objCommand.Parameters.Add("@CompanyID", SqlDbType.BigInt).Value = CompanyID
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            objCommand.Parameters.Add("@PropertyId", SqlDbType.Int).Value = PropertyId
            objCommand.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = DepartmentId
            rst = objDataBase.FillDataSet("SP_GET_USER_BY_ID", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertCompanyUser(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_COMPANY_USER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteCompanyUser(ByVal CompanyID As String, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@CompanyID", SqlDbType.VarChar).Value = CompanyID
            rst = objDataBase.ExecuteNonQuery("SP_COMPANY_USER_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function SetConnection(connStr As String) As SqlConnection
        objDataBase = New SqlDataAccessLayer(connStr)
    End Function
    Public Function AssignCompanyUserManually(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_ASSIGN_COMPANY_USER_MANUALLY", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function
#End Region

End Class
