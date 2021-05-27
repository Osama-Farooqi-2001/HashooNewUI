Imports System.Data.SqlClient
Imports Modules.Common

Public Class LaborDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetLaborMasterData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_LABOR_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertLaborMasterData(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_LABOR_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateLaborMasterData(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_LABOR_MASTER_UPDATE", objCommand, True)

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
