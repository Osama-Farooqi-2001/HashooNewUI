Imports System.Data.SqlClient
Imports Modules.Common

Public Class TransactionsApprovalStatusChangeDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetTransactionsStatusData(ByVal TransactionID As String, ByVal Prefix As String, ByVal User_ID As String) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand

        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = Prefix
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(User_ID = String.Empty, Nothing, User_ID)
            rst = objDataBase.FillDataSet("SP_SETUP_TRANSACTIONS_STATUS_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateTransactionsStatusMaster(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SETUP_TRANSACTIONS_STATUS_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPostStatus(ByVal TransactionID As String, ByVal Prefix As String) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand

        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = Prefix
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_POST_STATUS_GET_DATA]", objCommand)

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
