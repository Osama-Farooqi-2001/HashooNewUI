Imports System.Data.SqlClient
Imports Modules.Common
Imports System.Text

Public Class SetupChangeAdministratorPasswordDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ADMINISTRATOR_PASSWORD_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetChangeAdministratorPasswordMasterData(ByVal EmployeeID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = EmployeeID
            rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ADMINISTRATOR_PASSWORD_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_CHANGE_ADMINISTRATOR_PASSWORD_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteUserRights(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.ExecuteNonQuery("SP_USER_RIGHTS_DELETE", objCommand, False)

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

#End Region
End Class
