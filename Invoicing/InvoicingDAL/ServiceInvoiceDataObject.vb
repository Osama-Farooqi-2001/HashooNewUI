Imports System.Data.SqlClient
Imports Modules.Common

Public Class ServiceInvoiceDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetServiceInvoiceData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetServiceInvoiceData(ByVal ServiceInvoiceID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Service_Invoice_ID", SqlDbType.BigInt).Value = ServiceInvoiceID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_MASTER_GET_DATA", objCommand)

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
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_MASTER_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SERVICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceRentalDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_RENTAL_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceServiceDetail(ByVal ServiceInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_ID ", SqlDbType.BigInt).Value = ServiceInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_SERVICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceRentalDetail(ByVal ServiceInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_ID ", SqlDbType.BigInt).Value = ServiceInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_RENTAL_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function GetServiceInvoiceServiceDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_RENTAL_LINK_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    'Public Function GetServiceInvoiceRentalDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_RENTAL_LINK_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function GetSourceServiceRentalLinkDetailData(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SERVICE_RENTAL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetServiceInvoiceListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetServiceInvoiceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _ServiceInvoiceTransactionID As String, ByVal _ServiceInvoiceSourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Customer As String, ByVal _UserID As String, ByVal _TransactionStatus As String, ByVal _InvoiceTypeID As String, ByVal _BankBranchDetailID As String, ByVal _PaymentStatus As String, ByVal _Receivable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@ServiceInvoiceTransactionID", SqlDbType.VarChar).Value = IIf(_ServiceInvoiceTransactionID = "", DBNull.Value, _ServiceInvoiceTransactionID)
            objCommand.Parameters.Add("@ServiceInvoiceSourceID", SqlDbType.VarChar).Value = IIf(_ServiceInvoiceSourceRefID = "", DBNull.Value, _ServiceInvoiceSourceRefID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@Invoice_Type_ID", SqlDbType.BigInt).Value = IIf(_InvoiceTypeID = "", DBNull.Value, _InvoiceTypeID)
            objCommand.Parameters.Add("@Bank_Branch_Detail_ID", SqlDbType.BigInt).Value = IIf(_BankBranchDetailID = "", DBNull.Value, _BankBranchDetailID)
            objCommand.Parameters.Add("@Payment_Status", SqlDbType.BigInt).Value = IIf(_PaymentStatus = "", DBNull.Value, _PaymentStatus)
            objCommand.Parameters.Add("@Receivable", SqlDbType.BigInt).Value = IIf(_Receivable = "", DBNull.Value, _Receivable)

            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_LIST_DATA", objCommand, _strRecord, _maxRecord, "SERVICE_INVOICE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    'Public Function GetSIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String, ByVal ShowLinkDetail As Boolean) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
    '        objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
    '        rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_MASTER_GET_REPORT", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetSIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String, ByVal ShowLinkDetail As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
            objCommand.Parameters.Add("@Show_Link_Detail", SqlDbType.VarChar).Value = ShowLinkDetail
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_MASTER_GET_REPORT", objCommand)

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
