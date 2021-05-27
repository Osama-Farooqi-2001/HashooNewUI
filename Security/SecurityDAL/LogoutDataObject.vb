Imports System.Data.SqlClient
Imports Modules.Common

Public Class LogoutDataObject
#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function UpdateUserLogDetailRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_USER_LOG_DETAIL_UPDATE", objCommand, True)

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
