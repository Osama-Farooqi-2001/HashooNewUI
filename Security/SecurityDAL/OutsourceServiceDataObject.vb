Imports System.Data.SqlClient
Imports Modules.Common

Public Class OutsourceServiceDataObject
#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetMasterData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_OUTSOURCE_SERVICE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertMasterData(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_OUTSOURCE_SERVICE_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterData(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_OUTSOURCE_SERVICE_MASTER_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function


    Public Function GetOutSourceService(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand


        Dim param As Object
        For Each param In params
            objCommand.Parameters.Add(param)
        Next

        Try
            rst = objDataBase.FillDataSet("SP_GET_OUTSOURCE_SERVICE", objCommand)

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
