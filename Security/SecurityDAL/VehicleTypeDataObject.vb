Imports System.Data.SqlClient
Imports Modules.Common

Public Class VehicleTypeDataObject
#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetTravelModeData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_TRAVEL_MODE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetVehicleTypeData(ByVal TravelModeID As Integer) As Result
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Travel_Mode_ID")
            paramValues.Add(TravelModeID)
            rst = objDataBase.FillDataSet("SP_SETUP_Vehicle_Type_MASTER_GET_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertVehicleTypeRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_Vehicle_Type_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateVehicleTypeRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_Vehicle_Type_MASTER_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

End Class
