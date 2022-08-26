Imports System.Data.SqlClient
Imports Modules.Common

Public Class SalesTaxInvoiceDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetStartUpData(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetSalesTaxInvoiceData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetValidUserID(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_Get_Valid_User_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOPreparedBy(ByVal PO_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_ID", SqlDbType.VarChar).Value = PO_ID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_GET_PO_PREPARED_BY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSalesTaxInvoiceData(ByVal SalesTaxInvoiceID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Sales_Tax_Invoice_ID", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAttachmentDetailData(ByVal SalesTaxInvoiceID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Sales_Tax_Invoice_ID")
            paramValues.Add(SalesTaxInvoiceID)
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_ATTACHMENT_DETAIL_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertAttachmentRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_ATTACHMENT_DETAIL_INSERT", objCommand, False)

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

            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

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

            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_ATTACHMENT_DELETE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_ITEM_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourceServicesDetailData(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_SERVICES_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSalesTaxSiteAndServiceByCustomer(ByVal Customer_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Customer_ID", SqlDbType.BigInt).Value = Customer_ID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_GET_SITE_AND_SERVICE_BY_CUSTOMER", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function



    'Public Function GetSourceOtherItemDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_OTHER_ITEM_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_VERIFY_SOURCE_REF", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function InsertMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next

    '        objCommand.Transaction = trans
    '        rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_MASTER_INSERT", objCommand, False)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function


    Public Function AutoInsertRecord(ByVal TransactionID As String, ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Receipt_Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@PreParedbyID", SqlDbType.VarChar).Value = UserID

            objCommand.Parameters.Add("@OutPut", SqlDbType.NVarChar, 100)
            objCommand.Parameters("@OutPut").Direction = ParameterDirection.Output

            rst = objDataBase.ExecuteScalar("SP_MANUAL_PAYMENT_ADVICE", objCommand, False)
            Dim PaymentAdvTransaction_ID As String = objCommand.Parameters("@OutPut").Value.ToString()
            rst.Message = PaymentAdvTransaction_ID

            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function InsertMasterRecord(ByVal TransactionDate As DateTime, ByVal Comment As String, Customer_ID As Integer, ByVal SalesTaxNo As String, ByVal NTNNo As String, ByVal PaymentDueDuration As Integer, ByVal TotalSaleAmount As Double, ByVal WthHoldingTax As Decimal, ByVal CRC_No As String, ByVal Ordered_For_Employee_ID As Long, ByVal Delivery_Date As DateTime, Received_By_Employee_ID As Integer, ByVal STax_Wth_Hold As Decimal, ByVal CurrencyID As Integer, ByVal StatusID As Integer, ByVal PreparedByID As String, ByVal PreparedDate As Date, ByVal PreparedComment As String, ByVal Property_ID As Integer, ByVal PaymentDueDate As Date, ByVal Department_ID As Integer, ByVal currency_ID As Integer, ByVal userID As String, ByVal Activity_Type_ID As Integer, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal requiredType As String, ByVal RoutingReason As Integer, ByVal dtSalesTaxInvoiceSourceDetail As DataTable, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceServiceDetail As DataTable, ByVal dtSalesTaxInvoiceAttachmentDetail As DataTable, ByVal Supplier_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_Date", SqlDbType.DateTime).Value = TransactionDate
            objCommand.Parameters.Add("@Comment", SqlDbType.Text).Value = Comment
            objCommand.Parameters.Add("@Customer_ID", SqlDbType.BigInt).Value = Supplier_ID
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.Text).Value = SalesTaxNo
            objCommand.Parameters.Add("@NTN_No", SqlDbType.Text).Value = NTNNo
            objCommand.Parameters.Add("@Payment_Due_Duration", SqlDbType.Int).Value = PaymentDueDuration
            objCommand.Parameters.Add("@Total_Sale_Amount", SqlDbType.Money).Value = TotalSaleAmount
            objCommand.Parameters.Add("@WthHoldingTax", SqlDbType.Money).Value = WthHoldingTax

            objCommand.Parameters.Add("@CRC_No", SqlDbType.VarChar).Value = CRC_No
            objCommand.Parameters.Add("@Ordered_For_Employee_ID", SqlDbType.BigInt).Value = Ordered_For_Employee_ID
            objCommand.Parameters.Add("@Delivery_Date", SqlDbType.DateTime).Value = Delivery_Date
            objCommand.Parameters.Add("@Received_By_Employee_ID", SqlDbType.BigInt).Value = Received_By_Employee_ID
            objCommand.Parameters.Add("@STax_Wth_Hold", SqlDbType.Money).Value = STax_Wth_Hold
            objCommand.Parameters.Add("@Currency_ID", SqlDbType.BigInt).Value = currency_ID
            objCommand.Parameters.Add("@Status_ID", SqlDbType.BigInt).Value = StatusID
            objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Prepared_Date", SqlDbType.DateTime).Value = PreparedDate
            objCommand.Parameters.Add("@Prepared_Comment", SqlDbType.VarChar).Value = PreparedComment
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@PaymentDueDate", SqlDbType.Date).Value = PaymentDueDate
            objCommand.Parameters.Add("@Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@PASourceDetail", SqlDbType.Structured).Value = dtSalesTaxInvoiceSourceDetail
            'objCommand.Parameters.Add("@PAAttachmentDetail", SqlDbType.Structured).Value = dtSalesTaxInvoiceAttachmentDetail
            objCommand.Parameters.Add("@PAItemDetail", SqlDbType.Structured).Value = dtSalesTaxInvoiceItemDetail

            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_MASTER_INSERT", objCommand, False)

            If rst.IsSuccessful Then
                Dim rst1 As Result

                rst1 = InsertRecord(userID, rst.Identity, SalesTaxInvoiceFormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal sentToType As String, Optional ByVal RoutingReason As Integer = 0) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID
            objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID
            objCommand.Parameters.Add("@Activity_Type_ID", SqlDbType.Int).Value = activityType
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = sentTo
            objCommand.Parameters.Add("@Sent_Comments", SqlDbType.Text).Value = sentComments
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@Send_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@RoutingReason", SqlDbType.Int).Value = RoutingReason
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = sentToType

            rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterRecord(ByVal SalesTaxInvID As Long, ByVal StatusID As Integer, ByVal TotalSaleAmount As Double, ByVal ModifiedByID As String, ByVal Approved1ByID As String, ByVal Approved1Date As DateTime, ByVal Approved1Comment As String, ByVal Approved2ByID As String, ByVal Approved2Date As DateTime, ByVal Approved2Coment As String, ByVal Approved3ByID As String, ByVal Approved3Date As DateTime, ByVal Closed_By As String, ByVal WthHoldingTax As Double, ByVal STax_Wth_Hold As Double, VendorInvNo As String, ByVal userID As String, ByVal Activity_Type_ID As Integer, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal requiredType As String, ByVal RoutingReason As Integer, ByVal IsLastApproval As Boolean, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceAttachmentDetail As DataTable, ByVal PreparedByEmpID As Integer, ByVal InvoiceDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Sales_Tax_Invoice_ID", SqlDbType.BigInt).Value = SalesTaxInvID
            objCommand.Parameters.Add("@Status_ID", SqlDbType.BigInt).Value = StatusID
            objCommand.Parameters.Add("@Total_Sale_Amount", SqlDbType.Money).Value = TotalSaleAmount
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Approved1_By_ID", SqlDbType.VarChar).Value = Approved1ByID
            'objCommand.Parameters.Add("@Approved1_Date", SqlDbType.DateTime).Value = Approved1Date
            objCommand.Parameters.Add("@Approved1_Comment", SqlDbType.VarChar).Value = Approved1Comment
            objCommand.Parameters.Add("@Approved2_By_ID", SqlDbType.VarChar).Value = Approved2ByID
            'objCommand.Parameters.Add("@Approved2_Date", SqlDbType.DateTime).Value = Approved2Date
            objCommand.Parameters.Add("@Approved2_Comment", SqlDbType.VarChar).Value = Approved2Coment
            objCommand.Parameters.Add("@Approved3_By_ID", SqlDbType.VarChar).Value = Approved3ByID
            objCommand.Parameters.Add("@Close_By_ID", SqlDbType.VarChar).Value = Closed_By
            'objCommand.Parameters.Add("@Approved3_Date", SqlDbType.DateTime).Value = Approved3Date
            objCommand.Parameters.Add("@WthHoldingTax", SqlDbType.Money).Value = WthHoldingTax
            objCommand.Parameters.Add("@STax_Wth_Hold", SqlDbType.Money).Value = STax_Wth_Hold
            objCommand.Parameters.Add("@VendorInvoiceNo", SqlDbType.VarChar).Value = VendorInvNo
            objCommand.Parameters.Add("@Invoice_Date", SqlDbType.DateTime).Value = InvoiceDate
            objCommand.Parameters.Add("@PAAttachmentDetail", SqlDbType.Structured).Value = dtSalesTaxInvoiceAttachmentDetail
            objCommand.Parameters.Add("@PAItemDetail", SqlDbType.Structured).Value = dtSalesTaxInvoiceItemDetail

            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_MASTER_UPDATE", objCommand, False)

            If rst.IsSuccessful Then
                If IsLastApproval = False Then
                    Dim rst1 As Result

                    rst1 = InsertRecord(userID, SalesTaxInvID, SalesTaxInvoiceFormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                    If Not rst1.IsSuccessful Then
                        Return rst
                    End If
                Else
                    Dim rst1 As Result

                    rst1 = InsertRecord(userID, SalesTaxInvID, SalesTaxInvoiceFormID, Activity_Type_ID, PreparedByEmpID, sentComments, requiredType, RoutingReason)
                    If Not rst1.IsSuccessful Then
                        Return rst
                    End If
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function UpdateMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next

    '        objCommand.Transaction = trans
    '        rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_MASTER_UPDATE", objCommand, False)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function InsertSalesTaxInvoiceSourceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_SOURCE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertSalesTaxInvoiceItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertSalesTaxInvoiceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_SERVICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function InsertSalesTaxInvoiceOtherItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next
    '        objCommand.Transaction = trans
    '        rst = objDataBase.ExecuteScalar("SP_SALES_TAX_INVOICE_OTHER_ITEM_DETAIL_INSERT", objCommand, False)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function DeleteSalesTaxInvoiceSourceDetail(ByVal SalesTaxInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Sales_Tax_Invoice_ID", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_SALES_TAX_INVOICE_SOURCE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteSalesTaxInvoiceItemDetail(ByVal SalesTaxInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Sales_Tax_Invoice_ID ", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_SALES_TAX_INVOICE_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function DeleteSalesTaxInvoiceServiceDetail(ByVal SalesTaxInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Sales_Tax_Invoice_ID ", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_SALES_TAX_INVOICE_SERVICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function DeleteSalesTaxInvoiceOtherItemDetail(ByVal SalesTaxInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Transaction = trans
    '        objCommand.Parameters.Add("@Sales_Tax_Invoice_ID ", SqlDbType.BigInt).Value = SalesTaxInvoiceID
    '        rst = objDataBase.ExecuteNonQuery("SP_SALES_TAX_INVOICE_OTHER_ITEM_DETAIL_DELETE", objCommand, False)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function GetSalesTaxInvoiceListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSalesTaxInvoiceList(ByVal _strRecord As Integer,
                                           ByVal _maxRecord As Integer,
                                           ByVal _Status As String,
                                           ByVal _SalesTaxInvoiceTransactionID As String,
                                           ByVal _SourceRefID As String,
                                           ByVal _FromDate As String,
                                           ByVal _ToDate As String,
                                           ByVal _Customer As String,
                                           ByVal _Item As String,
                                           ByVal _UserID As String,
                                           ByVal _User_Supplier_ID As String,
                                           ByVal _Supplier_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@SalesTaxInvoice_Transaction_ID", SqlDbType.VarChar).Value = IIf(_SalesTaxInvoiceTransactionID = "", DBNull.Value, _SalesTaxInvoiceTransactionID)
            objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = IIf(_SourceRefID = "", DBNull.Value, _SourceRefID)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@User_Supplier_ID", SqlDbType.BigInt).Value = IIf(_User_Supplier_ID = "", DBNull.Value, _User_Supplier_ID)
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = IIf(_Supplier_ID = 0, DBNull.Value, _Supplier_ID)

            'rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_LIST_DATA", objCommand, _strRecord, _maxRecord, "SALES_TAX_INVOICE_MASTER")
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_LIST_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetSalesTaxInvoiceListExcel(
                                           ByVal _Status As String,
                                           ByVal _SalesTaxInvoiceTransactionID As String,
                                           ByVal _SourceRefID As String,
                                           ByVal _FromDate As String,
                                           ByVal _ToDate As String,
                                           ByVal _Customer As String,
                                           ByVal _Item As String,
                                           ByVal _UserID As String,
                                           ByVal _User_Supplier_ID As String,
                                           ByVal _Supplier_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@SalesTaxInvoice_Transaction_ID", SqlDbType.VarChar).Value = IIf(_SalesTaxInvoiceTransactionID = "", DBNull.Value, _SalesTaxInvoiceTransactionID)
            objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = IIf(_SourceRefID = "", DBNull.Value, _SourceRefID)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@User_Supplier_ID", SqlDbType.BigInt).Value = IIf(_User_Supplier_ID = "", DBNull.Value, _User_Supplier_ID)
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = IIf(_Supplier_ID = 0, DBNull.Value, _Supplier_ID)

            'rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_LIST_DATA", objCommand, _strRecord, _maxRecord, "SALES_TAX_INVOICE_MASTER")
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_LIST_DATA_Excel", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetValidSupplierID(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_Get_Valid_Supplier_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetSTIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSTIItemTaxReport(ByVal FromDate As Date, ByVal ToDate As Date) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = ToDate
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_ITEM_TAX_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Status")
            paramValues.Add(status)
            rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSalesTaxInvoiceCustomerData(ByVal CustomerID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CustomerID", SqlDbType.BigInt).Value = CustomerID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_CUSTOMER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@AMRID")
            param.Add("@Prefix")
            paramValues.Add(AMRID)
            paramValues.Add(Prefix)
            rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
    Public Function GetTransactionID(ByVal AMRID As Integer, ByVal Prefix As String, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@AMRID", SqlDbType.BigInt).Value = AMRID
            objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = Prefix
            objCommand.Transaction = trans
            rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = Company_Name
            rst = objDataBase.FillDataSet("SP_COMPANY_PROFILE_GET", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function SupplierProfile(ByVal Supplier_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Supplier_ID")
            paramValues.Add(Supplier_ID)
            rst = objDataBase.FillDataSet("SP_SUPPLIER_PROFILE_GET", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOGenerated(ByVal PO_ID As String, ByVal RN_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_ID", SqlDbType.VarChar).Value = PO_ID
            objCommand.Parameters.Add("@RN_ID", SqlDbType.VarChar).Value = RN_ID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_CHECK_PO_GENERATED", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function Get_Supplier_UserID(ByVal SupplierID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SupplierID", SqlDbType.BigInt).Value = SupplierID
            rst = objDataBase.FillDataSet("SP_SUPPLIER_USERID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    ''Ahmer Add inline Queries
    Public Function Get_Employee_Email(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_EMPLOYEE_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    ''Ahmer Add inline Queries
    Public Function Get_Supplier_Email(ByVal SupplierId As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SupplierID", SqlDbType.BigInt).Value = SupplierId
            rst = objDataBase.FillDataSet("SP_SUPPLIER_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetApprovalSequence(ByVal Form_ID As Integer, ByVal Branch_ID As Integer, ByVal Approval_Sequence As Integer)
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@p_Form_ID", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence

            rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_PAYMENT_ADVICE_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPRIDByPOID(ByVal POID As String, ByVal ReceiptID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_ID", SqlDbType.VarChar).Value = POID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.VarChar).Value = ReceiptID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_GET_PR_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    ''Ahmer Add inline Queries
    Public Function Get_SALES_TAX_INVOICE_ATTACHMENT_ID(ByVal SalesTaxInvoiceID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SalesTaxInvoiceID", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_ATTACHMENT_ID", objCommand)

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

#Region "ReportProcedures"
    Public Function GetStartUpDataReport(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_REPORT_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetSalesTaxInvoiceReport(ByVal _strRecord As Integer,
                                          ByVal _SalesTaxInvoiceTransactionID As String,
                                          ByVal _POID As String,
                                          ByVal _ReceiptID As String,
                                          ByVal _Property As String,
                                          ByVal _ItemGroup As String,
                                          ByVal _Item As String,
                                          ByVal _Supplier_ID As String,
                                          ByVal _Pendingaction As String,
                                          ByVal _Payment_Status As String,
                                          ByVal _FromDate As String,
                                          ByVal _ToDate As String,
                                          ByVal _Status As Integer,
                                          ByVal _User_ID As String,
                                          ByVal _Store_ID As String,
                                          ByVal _ShowArticles As Integer,
                                          ByVal _FromDueDate As String,
                                          ByVal _ToDueDate As String,
                                          ByVal _InvoiceNo As String,
                                          ByVal _LastSentTo As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord
            objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = _Property
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = _SalesTaxInvoiceTransactionID
            objCommand.Parameters.Add("@PO_ID", SqlDbType.NVarChar).Value = _POID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.NVarChar).Value = _ReceiptID
            objCommand.Parameters.Add("@Item_Group", SqlDbType.NVarChar).Value = _ItemGroup
            objCommand.Parameters.Add("@Item", SqlDbType.NVarChar).Value = _Item
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.NVarChar).Value = _Supplier_ID
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = _Pendingaction
            objCommand.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar).Value = _Payment_Status
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@status", SqlDbType.Bit).Value = _Status
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _User_ID
            objCommand.Parameters.Add("@Store_ID", SqlDbType.NVarChar).Value = _Store_ID
            objCommand.Parameters.Add("@Show_Article", SqlDbType.Bit).Value = _ShowArticles
            objCommand.Parameters.Add("@From_Due_Date", SqlDbType.VarChar).Value = _FromDueDate
            objCommand.Parameters.Add("@To_Due_Date", SqlDbType.VarChar).Value = _ToDueDate
            objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = _InvoiceNo
            objCommand.Parameters.Add("@LastSentTo", SqlDbType.VarChar).Value = _LastSentTo
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_REPORT", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetSalesTaxInvoiceReportExcel(ByVal _SalesTaxInvoiceTransactionID As String,
                                          ByVal _POID As String,
                                          ByVal _ReceiptID As String,
                                          ByVal _Property As String,
                                          ByVal _ItemGroup As String,
                                          ByVal _Item As String,
                                          ByVal _Supplier_ID As String,
                                          ByVal _Pendingaction As String,
                                          ByVal _Payment_Status As String,
                                          ByVal _FromDate As String,
                                          ByVal _ToDate As String,
                                          ByVal _Status As Integer,
                                          ByVal _User_ID As String,
                                          ByVal _ShowArticles As Integer,
                                          ByVal _Store_ID As String,
                                          ByVal _FromDueDate As String,
                                          ByVal _ToDueDate As String,
                                          ByVal _InvoiceNo As String,
                                          ByVal _LastSentTo As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = _Property
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = _SalesTaxInvoiceTransactionID
            objCommand.Parameters.Add("@PO_ID", SqlDbType.NVarChar).Value = _POID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.NVarChar).Value = _ReceiptID
            objCommand.Parameters.Add("@Item_Group", SqlDbType.NVarChar).Value = _ItemGroup
            objCommand.Parameters.Add("@Item", SqlDbType.NVarChar).Value = _Item
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.NVarChar).Value = _Supplier_ID
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = _Pendingaction
            objCommand.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar).Value = _Payment_Status
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@status", SqlDbType.Bit).Value = _Status
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _User_ID
            objCommand.Parameters.Add("@Store_ID", SqlDbType.NVarChar).Value = _Store_ID
            objCommand.Parameters.Add("@Show_Article", SqlDbType.Bit).Value = _ShowArticles
            objCommand.Parameters.Add("@From_Due_Date", SqlDbType.VarChar).Value = _FromDueDate
            objCommand.Parameters.Add("@To_Due_Date", SqlDbType.VarChar).Value = _ToDueDate
            objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = _InvoiceNo
            objCommand.Parameters.Add("@LastSentTo", SqlDbType.VarChar).Value = _LastSentTo

            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_REPORT_EXCEL", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function




#End Region


End Class
