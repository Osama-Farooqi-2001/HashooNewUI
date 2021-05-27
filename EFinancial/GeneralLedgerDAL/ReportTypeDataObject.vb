Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Public Class ReportTypeDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function SelectReportTypes() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_REPORT_TYPE_GET", objCommand)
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
