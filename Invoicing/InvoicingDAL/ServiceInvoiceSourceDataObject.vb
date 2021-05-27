Imports System.Data.SqlClient
Imports Modules.Common

Public Class ServiceInvoiceSourceDataObject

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
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetServiceInvoiceSourceData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetServiceInvoiceSourceData(ByVal ServiceInvoiceSourceID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Service_Invoice_Source_ID", SqlDbType.BigInt).Value = ServiceInvoiceSourceID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_VERIFY_IGR_CUSTOMER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAttachmentDetailData(ByVal ServiceInvoiceSourceID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Service_Invoice_Source_ID")
            paramValues.Add(ServiceInvoiceSourceID)
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_ATTACHMENT_DETAIL_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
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

            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_ATTACHMENT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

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

            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_ATTACHMENT_DETAIL_DELETE", objCommand, True)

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
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_MASTER_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceSourceSourceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_SOURCE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceSourceRentalItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_RENTAL_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceSourceRentalLinkDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_RENTAL_LINK_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertServiceInvoiceSourceServiceLinkDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SERVICE_INVOICE_SOURCE_SERVICE_LINK_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceSourceSourceDetail(ByVal ServiceInvoiceSourceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_Source_ID", SqlDbType.BigInt).Value = ServiceInvoiceSourceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_SOURCE_SOURCE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceSourceRentalItemDetail(ByVal ServiceInvoiceSourceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_Source_ID", SqlDbType.BigInt).Value = ServiceInvoiceSourceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_SOURCE_RENTAL_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceSourceRentalLinkDetail(ByVal ServiceInvoiceSourceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_Source_ID", SqlDbType.BigInt).Value = ServiceInvoiceSourceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_SOURCE_RENTAL_LINK_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteServiceInvoiceSourceServiceLinkDetail(ByVal ServiceInvoiceSourceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Service_Invoice_Source_ID", SqlDbType.BigInt).Value = ServiceInvoiceSourceID
            rst = objDataBase.ExecuteNonQuery("SP_SERVICE_INVOICE_SOURCE_SERVICE_LINK_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSourceRentalItemDetailData(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.Text).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_RENTAL_ITEM_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourceRentalLinkDetailData(ByVal SourceRefID As String, ByVal LinkID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.Text).Value = SourceRefID
            objCommand.Parameters.Add("@LinkID", SqlDbType.BigInt).Value = LinkID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_RENTAL_LINK_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourceServiceLinkDetailData(ByVal SourceRefID As String, ByVal LinkID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.Text).Value = SourceRefID
            objCommand.Parameters.Add("@LinkID", SqlDbType.BigInt).Value = LinkID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_SERVICE_LINK_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourcePreviousInvoiceTransactionData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_GET_PREVIOUS_INVOICE_TRANSACTION_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetTaskRecurrenceData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_GET_TASK_RECURRENCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function VerifyRentalLinkPeriod(ByVal _TransactionID As String, ByVal _SISRentalLinkDetailID As String, ByVal _InvoiceGenerationRequestID As String, ByVal _RentalInvoiceStartDate As Date, ByVal _RentalInvoiceEndDate As Date, ByVal _PHLinkDetailID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = _TransactionID
            objCommand.Parameters.Add("@Service_Invoice_Source_Rental_Link_Detail_ID", SqlDbType.BigInt).Value = IIf(_SISRentalLinkDetailID = "", DBNull.Value, _SISRentalLinkDetailID)
            objCommand.Parameters.Add("@Invoice_Generation_Request_ID", SqlDbType.BigInt).Value = IIf(_InvoiceGenerationRequestID = "", DBNull.Value, _InvoiceGenerationRequestID)
            objCommand.Parameters.Add("@Rental_Invoice_Start_Date", SqlDbType.DateTime).Value = _RentalInvoiceStartDate
            objCommand.Parameters.Add("@Rental_Invoice_End_Date", SqlDbType.DateTime).Value = _RentalInvoiceEndDate
            objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = IIf(_PHLinkDetailID = "", DBNull.Value, _PHLinkDetailID)
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_VERIFY_RENTAL_LINK_PERIOD", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function VerifyServiceLinkPeriod(ByVal _TransactionID As String, ByVal _SISServiceLinkDetailID As String, ByVal _InvoiceGenerationRequestID As String, ByVal _ServiceInvoiceStartDate As Date, ByVal _ServiceInvoiceEndDate As Date, ByVal OtherServiceID As Integer, ByVal _PHLinkDetailID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = _TransactionID
            objCommand.Parameters.Add("@Service_Invoice_Source_Service_Link_Detail_ID", SqlDbType.BigInt).Value = IIf(_SISServiceLinkDetailID = "", DBNull.Value, _SISServiceLinkDetailID)
            objCommand.Parameters.Add("@Invoice_Generation_Request_ID", SqlDbType.BigInt).Value = IIf(_InvoiceGenerationRequestID = "", DBNull.Value, _InvoiceGenerationRequestID)
            objCommand.Parameters.Add("@Service_Invoice_Start_Date", SqlDbType.DateTime).Value = _ServiceInvoiceStartDate
            objCommand.Parameters.Add("@Service_Invoice_End_Date", SqlDbType.DateTime).Value = _ServiceInvoiceEndDate
            objCommand.Parameters.Add("@Other_Service_ID", SqlDbType.BigInt).Value = OtherServiceID
            objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = IIf(_PHLinkDetailID = "", DBNull.Value, _PHLinkDetailID)
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_VERIFY_SERVICE_LINK_PERIOD", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetServiceInvoiceSourceListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetServiceInvoiceSourceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _ServiceInvoiceSourceTransactionID As String, ByVal _SourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Customer As String, ByVal _UserID As String, ByVal _TransactionStatus As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@SIS_Transaction_ID", SqlDbType.VarChar).Value = IIf(_ServiceInvoiceSourceTransactionID = "", DBNull.Value, _ServiceInvoiceSourceTransactionID)
            objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = IIf(_SourceRefID = "", DBNull.Value, _SourceRefID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)

            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_LIST_DATA", objCommand, _strRecord, _maxRecord, "SERVICE_INVOICE_SOURCE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetSISReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID

            rst = objDataBase.FillDataSet("SP_SERVICE_INVOICE_SOURCE_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetBillingHistoryReport(ByVal IGR_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@IGR_Transaction_ID", SqlDbType.VarChar).Value = IGR_Transaction_ID
            rst = objDataBase.FillDataSet("SP_BILLING_HISTORY_GET_DATA", objCommand)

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
