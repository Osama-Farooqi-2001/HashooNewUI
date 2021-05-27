Imports System.Data.SqlClient
Imports Modules.Common
Imports System.Text

Public Class CapexReportDO

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub
    Public Function GetCapexReport(ByVal FromTransactionID As String, ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PR_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            'objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
            rst = objDataBase.FillDataSet("SP_GET_CAPEX_REPORT", objCommand)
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
