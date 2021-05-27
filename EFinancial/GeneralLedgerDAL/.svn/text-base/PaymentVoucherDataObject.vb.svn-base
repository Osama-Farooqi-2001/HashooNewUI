Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class PaymentVoucherDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_PAYMENT_VOUCHER_MASTER_STARTUP_DATA", objCommand)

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
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_VOUCHER_MASTER_UPDATE", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_VOUCHER_MASTER_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_VOUCHER_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteVoucherDetail(ByVal paymentVoucherID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Payment_Voucher_ID", SqlDbType.VarChar).Value = paymentVoucherID
            rst = objDataBase.ExecuteNonQuery("SP_PAYMENT_VOUCHER_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPVList(ByVal pvStatus As String, ByVal transactionID As String, ByVal startDate As String, ByVal endDate As String, ByVal userID As String, ByVal fiscalYearID As Integer, ByVal preparedByID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PV_STATUS", SqlDbType.VarChar).Value = pvStatus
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

            objCommand.Parameters.Add("@PV_START_DATE", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@PV_END_DATE", SqlDbType.VarChar).Value = endDate
            objCommand.Parameters.Add("@USER_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = fiscalYearID
            rst = objDataBase.FillDataSet("SP_PAYLMENT_VOUCHER_MASTER_GET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAccountsList(ByVal bankBranchID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BANK_BRANCH_ID", SqlDbType.BigInt).Value = bankBranchID
            rst = objDataBase.FillDataSet("SP_SETUP_BANK_BRANCH_DETAIL_GET_ACCOUNTS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetChequesList(ByVal accountNo As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = accountNo
            rst = objDataBase.FillDataSet("SP_SETUP_CHEQUE_BOOK_DETAIL_GET_UNUSED_CHEQUES", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetVoucherReport(ByVal payment_Vourcher_ID As Long) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Payment_Voucher_ID", SqlDbType.BigInt).Value = payment_Vourcher_ID
    '        rst = objDataBase.FillDataSet("[SP_PAYMENT_VOUCHER_MASTER_GET_REPORT]", objCommand)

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
            rst = objDataBase.FillDataSet("[SP_PAYMENT_VOUCHER_MASTER_GET_REPORT]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetVoucherDetail(ByVal payment_Vourcher_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Payment_Voucher_ID", SqlDbType.BigInt).Value = payment_Vourcher_ID
            rst = objDataBase.FillDataSet("[SP_PAYMENT_VOUCHER_MASTER_GET_PV_DATA]", objCommand)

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
            rst = objDataBase.FillDataSet("[SP_PAYMENT_VOUCHER_MASTER_GET_PV_DATA_BY_TRANSACTION]", objCommand)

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
            objCommand.Parameters.Add("@Voucher_Type", SqlDbType.VarChar).Value = "PV"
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

    Public Function InsertAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PAYMENT_VOUCHER_ATTACHMENT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PAYMENT_VOUCHER_ATTACHMENT_DETAIL_DELETE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAttachmentDetailData(ByVal PVID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Payment_Voucher_ID")
            paramValues.Add(PVID)
            rst = objDataBase.FillDataSet("SP_PAYMENT_VOUCHER_Attachment_DETAIL_DATA", param, paramValues)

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
