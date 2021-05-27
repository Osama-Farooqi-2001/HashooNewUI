Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class UserActivityReportDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetUserActivityStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_GeneralLedger_USER_ACTIVITY_REPORT_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetUserActivityReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _UserID As String, ByVal _ActivityType As String, ByVal _TransactionID As String, ByVal _FormID As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(_UserID = "", DBNull.Value, _UserID)
            objCommand.Parameters.Add("@Activity_Type", SqlDbType.VarChar).Value = IIf(_ActivityType = "", DBNull.Value, _ActivityType)

            If _TransactionID.Trim = String.Empty Then
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = _TransactionID
            End If

            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = IIf(_FormID = "", DBNull.Value, _FormID)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate

            rst = objDataBase.FillDataSet("SP_GeneralLedger_USER_ACTIVITY_REPORT_DATA", objCommand, _strRecord, _maxRecord, "SYSTEM_ACTIVITIES_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function


#End Region

End Class
