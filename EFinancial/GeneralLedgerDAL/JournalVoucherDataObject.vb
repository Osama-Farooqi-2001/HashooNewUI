
Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class JournalVoucherDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_JOURNAL_VOUCHER_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_JOURNAL_VOUCHER_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_JOURNAL_VOUCHER_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_JOURNAL_VOUCHER_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteVoucherDetail(ByVal journalVoucherID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Journal_Voucher_ID", SqlDbType.VarChar).Value = journalVoucherID
            rst = objDataBase.ExecuteNonQuery("SP_JOURNAL_VOUCHER_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetJVList(ByVal jvStatus As String, ByVal transactionID As String, ByVal startDate As String, ByVal endDate As String, ByVal userID As String, ByVal fiscalYearID As Integer, ByVal preparedByID As String, ByVal COAName As String, ByVal InvoiceNo As String) As Result
        'ByVal postDate As String, 
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@JV_STATUS", SqlDbType.VarChar).Value = jvStatus
            If transactionID.Trim = String.Empty Then
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID
            End If

            If preparedByID.Trim = String.Empty Then
                objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = preparedByID
            End If

            objCommand.Parameters.Add("@JV_START_DATE", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@JV_END_DATE", SqlDbType.VarChar).Value = endDate
            'objCommand.Parameters.Add("@JV_POST_DATE", SqlDbType.VarChar).Value = postDate

            objCommand.Parameters.Add("@USER_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = fiscalYearID
            objCommand.Parameters.Add("@COA_Name", SqlDbType.VarChar).Value = IIf(COAName = "", DBNull.Value, COAName)
            objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = IIf(InvoiceNo = "", DBNull.Value, InvoiceNo)
            rst = objDataBase.FillDataSet("SP_JOURNAL_VOUCHER_MASTER_GET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetVoucherReport(ByVal journal_Vourcher_ID As Long) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Journal_Voucher_ID", SqlDbType.BigInt).Value = journal_Vourcher_ID
    '        rst = objDataBase.FillDataSet("[SP_JOURNAL_VOUCHER_MASTER_GET_REPORT]", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetVoucherReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
            rst = objDataBase.FillDataSet("[SP_JOURNAL_VOUCHER_MASTER_GET_REPORT]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetVoucherDetail(ByVal journal_Vourcher_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Journal_Voucher_ID", SqlDbType.BigInt).Value = journal_Vourcher_ID
            rst = objDataBase.FillDataSet("SP_JOURNAL_VOUCHER_MASTER_GET_JV_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetVoucherDetail(ByVal transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transaction_ID
            rst = objDataBase.FillDataSet("SP_JOURNAL_VOUCHER_MASTER_GET_JV_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetTransactionNo(ByVal vourcher_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Voucher_ID", SqlDbType.BigInt).Value = vourcher_ID
            objCommand.Parameters.Add("@Voucher_Type", SqlDbType.VarChar).Value = "JV"
            rst = objDataBase.FillDataSet("[SP_VOUCHER_MASTER_GET_TRANSACTION_NO]", objCommand)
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

    Public Function GetECFDetail(ByVal transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transaction_ID
            rst = objDataBase.FillDataSet("GET_ECF_INTO_JV", objCommand)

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
