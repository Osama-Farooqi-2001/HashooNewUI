Imports System.Data.SqlClient
Imports Modules.Common

Public Class CommercialInvoiceDataObject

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
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetCommercialInvoiceData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCommercialInvoiceData(ByVal CommercialInvoiceID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Commercial_Invoice_ID", SqlDbType.BigInt).Value = CommercialInvoiceID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCommercialInvoiceCustomerData(ByVal CustomerID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CustomerID", SqlDbType.BigInt).Value = CustomerID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_CUSTOMER_GET_DATA", objCommand)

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
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_MASTER_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertCommercialInvoiceSourceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_SOURCE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteCommercialInvoiceSourceDetail(ByVal CommercialInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Commercial_Invoice_ID", SqlDbType.BigInt).Value = CommercialInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_COMMERCIAL_INVOICE_SOURCE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertCommercialInvoiceItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteCommercialInvoiceItemDetail(ByVal CommercialInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Commercial_Invoice_ID", SqlDbType.BigInt).Value = CommercialInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_COMMERCIAL_INVOICE_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function GetCommercialSourceInvoicesDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_SOURCE_DETAIL_GET_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    'Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_MEMORANDUM_INVOICE_ITEM_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function


    'Public Function GetSourceRentalServiceLinkDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_MEMORANDUM_INVOICE_RENTAL_LINK_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    'Public Function GetSourceRentalServiceDetailData(ByVal SourceRefID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
    '        rst = objDataBase.FillDataSet("SP_MEMORANDUM_INVOICE_RENTAL_SERVICE_DETAIL_GET_SOURCE_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function GetCommercialInvoiceListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetCommercialInvoiceList(ByVal _strRecord As Integer,
                                             ByVal _maxRecord As Integer,
                                             ByVal _Status As String,
                                             ByVal _CITransactionID As String,
                                             ByVal _SourceRefID As String,
                                             ByVal _SentTo As String,
                                             ByVal _FromDate As String,
                                             ByVal _ToDate As String,
                                             ByVal _Customer As String,
                                             ByVal _UserID As String,
                                             ByVal _InvoiceTypeID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@CI_Transaction_ID", SqlDbType.VarChar).Value = IIf(_CITransactionID = "", DBNull.Value, _CITransactionID)
            objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = IIf(_SourceRefID = "", DBNull.Value, _SourceRefID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Invoice_Type_ID", SqlDbType.BigInt).Value = IIf(_InvoiceTypeID = "", DBNull.Value, _InvoiceTypeID)

            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_LIST_DATA", objCommand, _strRecord, _maxRecord, "COMMERCIAL_INVOICE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetCOIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Transaction_ID", SqlDbType.VarChar).Value = FromTransactionID
            objCommand.Parameters.Add("@To_Transaction_ID", SqlDbType.VarChar).Value = ToTransactionID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_MASTER_GET_REPORT", objCommand)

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
            'objCommand.Parameters.Add("@Item_Type", SqlDbType.VarChar).Value = ItemType
            'objCommand.Parameters.Add("@LinkID", SqlDbType.BigInt).Value = LinkID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_ITEM_DETAIL_GET_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertCommercialInvoiceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_SERVICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteCommercialInvoiceServiceDetail(ByVal SalesTaxInvoiceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Commercial_Invoice_ID ", SqlDbType.BigInt).Value = SalesTaxInvoiceID
            rst = objDataBase.ExecuteNonQuery("SP_COMMERCIAL_INVOICE_SERVICE_DETAIL_DELETE", objCommand, False)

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

    Public Function GetSourceServicesDetailData(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_SERVICES_DETAIL_GET_SOURCE_DATA", objCommand)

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

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function VerifySourceRefNo(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            ''rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_VERIFY_IGR_CUSTOMER", objCommand)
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

    ''fawad added
    Public Function GetEmailIDByEmployeeID(UserID As String) As Result
        Dim rst As New Result()
        Dim objCommand As New SqlCommand()
        objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
        rst = objDataBase.FillDataSet("SP_GET_EMAIL_ID_BY_EMPLOYEE_ID", objCommand)
        Return rst
    End Function


    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_Commercial_INVOICE_VERIFY_SOURCE_REF", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourceServicesDetailDataSOF(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_SERVICES_DETAIL_GET_SOURCE_SOF_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function VerifySourceCustomerSOF(ByVal SourceRefID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceRefID", SqlDbType.VarChar).Value = SourceRefID
            rst = objDataBase.FillDataSet("SP_SALES_TAX_INVOICE_VERIFY_SOURCE_SOF_REF", objCommand)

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
