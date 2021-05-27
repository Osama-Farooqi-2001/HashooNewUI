Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class ReceiptVoucherDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[SP_RECEIPT_VOUCHER_MASTER_STARTUP_DATA]", objCommand)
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
            rst = objDataBase.ExecuteScalar("SP_RECEIPT_VOUCHER_MASTER_UPDATE", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_RECEIPT_VOUCHER_MASTER_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_RECEIPT_VOUCHER_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteVoucherDetail(ByVal receiptVoucherID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Receipt_Voucher_ID", SqlDbType.BigInt).Value = receiptVoucherID
            'rst = objDataBase.ExecuteNonQuery("SP_RECEIPT_VOUCHER_DETAIL_DELETE", objCommand, False)
            rst = objDataBase.ExecuteScalar("SP_RECEIPT_VOUCHER_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SetChallanDetail(ByVal receiptVoucherID As Long, ByVal includeChallan As Boolean, ByVal challanDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Receipt_Voucher_ID", SqlDbType.VarChar).Value = receiptVoucherID
            objCommand.Parameters.Add("@Is_Tax_Payment_Chalan_Received", SqlDbType.Bit).Value = includeChallan
            If challanDate.Trim() = String.Empty Then
                objCommand.Parameters.Add("@Tax_Callan_Date", SqlDbType.DateTime).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@Tax_Callan_Date", SqlDbType.DateTime).Value = challanDate
            End If

            rst = objDataBase.ExecuteScalar("[SP_RECEIPT_VOUCHER_MASTER_UPDATE_TAX_CHALLAN_DETAIL]", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetRVList(ByVal rvStatus As String, ByVal transactionID As String, ByVal startDate As String, ByVal endDate As String, ByVal userID As String, ByVal fiscalYearID As Integer, ByVal preparedByID As String, ByVal COAName As String, ByVal InvoiceNo As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@RV_STATUS", SqlDbType.VarChar).Value = rvStatus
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

            objCommand.Parameters.Add("@RV_START_DATE", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@RV_END_DATE", SqlDbType.VarChar).Value = endDate
            objCommand.Parameters.Add("@USER_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = fiscalYearID
            objCommand.Parameters.Add("@COA_Name", SqlDbType.VarChar).Value = IIf(COAName = "", DBNull.Value, COAName)
            objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = IIf(InvoiceNo = "", DBNull.Value, InvoiceNo)

            rst = objDataBase.FillDataSet("SP_RECEIPT_VOUCHER_MASTER_GET", objCommand)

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

    'Public Function GetVoucherReport(ByVal receipt_Vourcher_ID As Long) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Receipt_Voucher_ID", SqlDbType.BigInt).Value = receipt_Vourcher_ID
    '        rst = objDataBase.FillDataSet("[SP_RECEIPT_VOUCHER_MASTER_GET_REPORT]", objCommand)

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
            rst = objDataBase.FillDataSet("[SP_RECEIPT_VOUCHER_MASTER_GET_REPORT]", objCommand)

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
            objCommand.Parameters.Add("@Receipt_Voucher_ID", SqlDbType.BigInt).Value = payment_Vourcher_ID
            rst = objDataBase.FillDataSet("[SP_RECEIPT_VOUCHER_MASTER_GET_RV_DATA]", objCommand)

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
            rst = objDataBase.FillDataSet("[SP_RECEIPT_VOUCHER_MASTER_GET_RV_DATA_BY_TRANSACTION]", objCommand)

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
            objCommand.Parameters.Add("@Voucher_Type", SqlDbType.VarChar).Value = "RV"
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

#End Region

End Class
