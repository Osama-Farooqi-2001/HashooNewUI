Imports System.Data.SqlClient
Imports Modules.Common

Public Class PurchaseOrderDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function DualApprovalCheck(ByVal Transaction_ID As String, ByVal ApprovalSequence As Integer, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID
            rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK", objCommand)
            Return rst
        Catch ex As SqlException
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetStartUpData(ByVal Employee_ID As Integer, ByVal POID As Integer, ByVal OperationMode As String, ByVal UserType As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_id", SqlDbType.Int).Value = Employee_ID
            objCommand.Parameters.Add("@POID", SqlDbType.Int).Value = POID
            objCommand.Parameters.Add("@OperationMode", SqlDbType.VarChar).Value = OperationMode
            objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = UserType
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetPOItemDetailData(ByVal SupplierID As Long, ByVal sourceTransactionID As String, ByVal IsCatalogue As Boolean, ByVal PO_ID As Integer, ByVal On_TimeSupplier As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.Int).Value = SupplierID
            objCommand.Parameters.Add("@Trunsaction_IDs", SqlDbType.NVarChar).Value = sourceTransactionID
            objCommand.Parameters.Add("@p_Catalogue", SqlDbType.Bit).Value = IsCatalogue
            objCommand.Parameters.Add("@p_PO_ID", SqlDbType.Int).Value = PO_ID
            objCommand.Parameters.Add("@On_TimeSupplier", SqlDbType.Bit).Value = On_TimeSupplier
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_ITEM_DETAIL_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetCheckpoParameter(ByVal Expense_Types As String, ByVal Budgeted As String, ByVal Catalogue As String, ByVal PRType As String, ByVal OverGroupCategory As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Expense_Types", SqlDbType.NVarChar).Value = Expense_Types
            objCommand.Parameters.Add("@p_Budgeted", SqlDbType.NVarChar).Value = Budgeted
            objCommand.Parameters.Add("@p_Catalogue", SqlDbType.NVarChar).Value = Catalogue
            objCommand.Parameters.Add("@p_PRType", SqlDbType.NVarChar).Value = PRType
            objCommand.Parameters.Add("@p_OverGroupCategory", SqlDbType.NVarChar).Value = OverGroupCategory
            rst = objDataBase.FillDataSet("SP_CHECK_VALID_PO_PARAMETERS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPOEmailPdfReport(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function



    Public Function GetCheckSameNTN(ByVal NTN As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@NTN", SqlDbType.NVarChar).Value = NTN

            rst = objDataBase.FillDataSet("SP_SAME_NTN_SUPPLIER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GetCheckSameDepartments(ByVal Transaction_ID As String, ByVal Department_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Transaction_IDs", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@p_Department_IDs", SqlDbType.NVarChar).Value = Department_ID
            rst = objDataBase.FillDataSet("SP_CHECK_VALID_SAME_DEPARTMENTS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetCheckSamePRBranch(ByVal Transaction_ID As String, ByVal BranchId As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Transaction_IDs", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@p_BranchIds", SqlDbType.NVarChar).Value = BranchId
            rst = objDataBase.FillDataSet("SP_CHECK_VALID_SAME_PR_BRANCH", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    ' Public Function GetPOServiceDetailData(ByVal sourceTransactionID As String, ByVal ServiceCustomerInfo As Byte, ByVal POSourceTransactionTypeID As String) As Result
    Public Function GetPOServiceDetailData(ByVal sourceTransactionID As String, ByVal POSourceTransactionTypeID As Nullable, ByVal SupplierID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SourceTransactionID", SqlDbType.VarChar).Value = sourceTransactionID
            'objCommand.Parameters.Add("@LoadCustomer", SqlDbType.Bit).Value = ServiceCustomerInfo
            objCommand.Parameters.Add("@POSourceTransactionTypeID", SqlDbType.BigInt).Value = POSourceTransactionTypeID
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = SupplierID

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL_SOURCE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetPaymentTerms() As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        rst = objDataBase.FillDataSet("SP_GET_PAYMENT_TERMS", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    End Try

    'End Function
    Public Function GetExistsUserInApprovalWorkflowSetup(ByVal Branch_ID As Integer, ByVal Iscatalogue As Boolean, ByVal Isbudgeted As Boolean, ByVal Expenditure_type_id As Integer, ByVal Amr_Type_ID As Integer, ByVal Employee_ID As Integer, ByVal Prepared_By_ID As String, ByVal PR_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Iscatalogue", SqlDbType.Bit).Value = Iscatalogue
            objCommand.Parameters.Add("@p_Isbudgeted", SqlDbType.Bit).Value = Isbudgeted
            objCommand.Parameters.Add("@p_Expenditure_type_id", SqlDbType.Int).Value = Expenditure_type_id
            objCommand.Parameters.Add("@p_Amr_Type_ID", SqlDbType.Int).Value = Amr_Type_ID
            objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = Employee_ID
            objCommand.Parameters.Add("@p_Prepared_By_ID", SqlDbType.NVarChar).Value = Prepared_By_ID
            objCommand.Parameters.Add("@p_PR_ID", SqlDbType.Int).Value = PR_ID
            rst = objDataBase.FillDataSet("SP_GET_CHECK_USER_IN_WORK_FLOW_PO_SETUP", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function
    Public Function InsertMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertPOSourceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_SOURCE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertPOPaymentTermsDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_PAYMENT_TERMS_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertPOPaymentDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_PAYMENT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertPOItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertPOServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOSourceDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_SOURCE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOPaymentTermsDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_PAYMENT_TERMS_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOPaymentDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_PAYMENT_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOItemDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOServiceDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateMasterRecordVersion(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_MASTER_UPDATE_VERSION", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateDraftRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_MASTER_UPDATE_DRAFT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateStatusForCancelPO(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PO_UPDATE_STATUSCANCEL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function UpdateStatusForCancelPO(ByVal POID As Long, ByVal User_To As String) As Result
    '    Dim data As New ArrayList
    '    Dim objCommand As New SqlCommand

    '    data.Add(New SqlParameter("@PO_ID", POID))
    '    data.Add(New SqlParameter("@User_Id", User_To))

    '    Return UpdateStatusForCancelPO(data)

    'End Function


    'Public Function UpdateStatusForCancelPO(ByVal params As ArrayList) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next

    '        rst = objDataBase.ExecuteScalar("SP_PO_UPDATE_STATUSCANCEL", objCommand, True)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function UpdateMasterAccrued(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_MASTER_UPDATE_ACCRUED", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOSpecialPaymentTermDetailData(ByVal POID As Integer) As Result
        Dim rst As Result = New Result
        Dim param As ArrayList = New ArrayList
        Dim paramValues As ArrayList = New ArrayList
        Try
            param.Add("@PO_ID")
            paramValues.Add(POID)
            rst = objDataBase.FillDataSet("SP_GET_PO_SPECIAL_PAYMENT_TERMS_DETAIL", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function


    Public Function DualApprovalCheckFromSupplier(ByVal POID As Integer) As Result
        Dim rst As Result = New Result
        Dim param As ArrayList = New ArrayList
        Dim paramValues As ArrayList = New ArrayList
        Try
            param.Add("@p_POID")
            paramValues.Add(POID)
            rst = objDataBase.FillDataSet("SP_CHECK_DUAL_APPROVALS_FROM_SUPPLIER", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetPOData(ByVal Transaction_ID As String, ByVal User_name As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = User_name
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOData(ByVal POID As Long, ByVal User_name As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.BigInt).Value = POID
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = User_name
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOCostHistoryReportStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_COST_HISTORY_REPORT_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPOListStartUpData(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@USER_ID", SqlDbType.NVarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetPOList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _ItemServiceID As String, ByVal _PaymentID As String, ByVal _DeliveryDate As String, ByVal _PaymentTermID As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _Approved As String, ByVal _CurrnecyID As String, _IsAccrued As String) As Result
    'Public Function GetPOList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _ItemServiceID As String, ByVal _DeliveryDate As String, ByVal _PaymentTermID As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _Approved As String, ByVal _CurrnecyID As String, _IsAccrued As String) As Result

    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
    '        objCommand.Parameters.Add("@MPR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_MPRTransactionID = "", DBNull.Value, _MPRTransactionID)
    '        objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
    '        objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
    '        objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
    '        objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
    '        objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
    '        objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier
    '        objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
    '        objCommand.Parameters.Add("@Delivery_Date", SqlDbType.VarChar).Value = _DeliveryDate
    '        objCommand.Parameters.Add("@Payment_Term_ID", SqlDbType.BigInt).Value = IIf(_PaymentTermID = "", DBNull.Value, _PaymentTermID)
    '        objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
    '        objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
    '        'objCommand.Parameters.Add("@Payment", SqlDbType.VarChar).Value = IIf(_PaymentID = "", DBNull.Value, _PaymentID)
    '        objCommand.Parameters.Add("@ItemService", SqlDbType.VarChar).Value = IIf(_ItemServiceID = "", DBNull.Value, _ItemServiceID)
    '        objCommand.Parameters.Add("@PO_Total_Amount", SqlDbType.Money).Value = IIf(_POTotalAmount = "", DBNull.Value, _POTotalAmount)
    '        objCommand.Parameters.Add("@POTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_POTotalAmtExpression = "0", DBNull.Value, _POTotalAmtExpression)
    '        objCommand.Parameters.Add("@Approved", SqlDbType.VarChar).Value = IIf(_Approved = "", DBNull.Value, _Approved)
    '        objCommand.Parameters.Add("@CurrencyID", SqlDbType.BigInt).Value = IIf(_CurrnecyID = "", DBNull.Value, _CurrnecyID)
    '        objCommand.Parameters.Add("@IsAccrued", SqlDbType.Bit).Value = IIf(_IsAccrued = "", DBNull.Value, _IsAccrued)
    '        rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LIST_DATA", objCommand, _strRecord, _maxRecord, "PURCHASE_ORDER_MASTER")
    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try
    'End Function
    Public Function GetPOList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _DeliveryDate As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _PreparedByID As String, ByVal _ExpenditureType As String, ByVal _BranchId As String) As Result

        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@MPR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_MPRTransactionID = "", DBNull.Value, _MPRTransactionID)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@Delivery_Date", SqlDbType.VarChar).Value = _DeliveryDate
            objCommand.Parameters.Add("@PO_Total_Amount", SqlDbType.Money).Value = IIf(_POTotalAmount = "", DBNull.Value, _POTotalAmount)
            objCommand.Parameters.Add("@POTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_POTotalAmtExpression = "0", DBNull.Value, _POTotalAmtExpression)
            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = _PreparedByID
            objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.VarChar).Value = IIf(_ExpenditureType = "", DBNull.Value, _ExpenditureType)
            objCommand.Parameters.Add("@Branch_Id", SqlDbType.VarChar).Value = IIf(_BranchId = "", DBNull.Value, _BranchId)

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LIST_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPOListExcel(ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _ItemServiceID As String, ByVal _DeliveryDate As String, ByVal _PaymentTermID As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _Approved As String, ByVal _CurrnecyID As String, _IsAccrued As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Employee As String, ByVal _Supplier_ID As Long) As Result

        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@MPR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_MPRTransactionID = "", DBNull.Value, _MPRTransactionID)
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@Delivery_Date", SqlDbType.VarChar).Value = _DeliveryDate
            objCommand.Parameters.Add("@Payment_Term_ID", SqlDbType.BigInt).Value = IIf(_PaymentTermID = "", DBNull.Value, _PaymentTermID)
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            'objCommand.Parameters.Add("@Payment", SqlDbType.VarChar).Value = IIf(_PaymentID = "", DBNull.Value, _PaymentID)
            objCommand.Parameters.Add("@ItemService", SqlDbType.VarChar).Value = IIf(_ItemServiceID = "", DBNull.Value, _ItemServiceID)
            objCommand.Parameters.Add("@PO_Total_Amount", SqlDbType.Money).Value = IIf(_POTotalAmount = "", DBNull.Value, _POTotalAmount)
            objCommand.Parameters.Add("@POTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_POTotalAmtExpression = "0", DBNull.Value, _POTotalAmtExpression)
            objCommand.Parameters.Add("@Approved", SqlDbType.VarChar).Value = IIf(_Approved = "", DBNull.Value, _Approved)
            objCommand.Parameters.Add("@CurrencyID", SqlDbType.BigInt).Value = IIf(_CurrnecyID = "", DBNull.Value, _CurrnecyID)
            objCommand.Parameters.Add("@IsAccrued", SqlDbType.Bit).Value = IIf(_IsAccrued = "", DBNull.Value, _IsAccrued)
            objCommand.Parameters.Add("@Employee", SqlDbType.BigInt).Value = IIf(_Employee = "", DBNull.Value, _Employee)
            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = _PreparedByID
            objCommand.Parameters.Add("@CRC", SqlDbType.VarChar).Value = IIf(_CRC = String.Empty, "", _CRC)
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = IIf(_Supplier_ID = 0, DBNull.Value, _Supplier_ID)
            'rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LIST_DATA", objCommand, _strRecord, _maxRecord, "PURCHASE_ORDER_MASTER")
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LIST_DATA_EXCEL", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function


    Public Function GetPOCostHistoryReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _itemID As String, ByVal _outsourceServiceID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = _itemID
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_outsourceServiceID = "", DBNull.Value, _outsourceServiceID)

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_COST_HISTORY_REPORT_DATA", objCommand, _strRecord, _maxRecord, "PURCHASE_ORDER_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetItemData(ByVal CategoryID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = CategoryID
            rst = objDataBase.FillDataSet("SP_PROCUREMENT_GET_CATEGORY_ITEM_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAttachmentDetailData(ByVal POID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Purchase_Order_ID")
            paramValues.Add(POID)
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_ATTACHMENT_DETAIL_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetPopaymentTermDetailData(ByVal POID As Integer, ByVal Supplier_ID As Integer, ByVal CatNonCatChecked As Boolean, ByVal OnTimeSupplier As Boolean) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@p_PO_ID")
            paramValues.Add(POID)
            param.Add("@p_Supplier_ID")
            paramValues.Add(Supplier_ID)
            param.Add("@p_CatalogueNonCatalogueChecked")
            paramValues.Add(CatNonCatChecked)
            param.Add("@p_OnTimeSupplier")
            paramValues.Add(OnTimeSupplier)
            rst = objDataBase.FillDataSet("SP_GET_PAYMENT_TERM_DETAIL", param, paramValues)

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

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ATTACHMENT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdatePRClosed(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ISCLOSED_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateUnClosedPR(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_UPDATE_UNCLOSED_PR", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateClosedPR(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_GET_AUTO_CLOSED_PR", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetApprovalSequenceAftertheApproval(ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Category_Name As String, ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Iscatalogue", SqlDbType.Bit).Value = Is_Catalog
            objCommand.Parameters.Add("@p_Isbudgeted", SqlDbType.Bit).Value = is_budgeted
            objCommand.Parameters.Add("@p_Expenditure_type_id", SqlDbType.Int).Value = Expence_type_ID
            objCommand.Parameters.Add("@p_Amr_Type_ID", SqlDbType.Int).Value = PR_Type_ID
            objCommand.Parameters.Add("@p_PRValue", SqlDbType.Decimal).Value = PR_Total_Value
            objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence
            objCommand.Parameters.Add("@Category_Name", SqlDbType.NVarChar).Value = Category_Name
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_PO_APPROVAL", objCommand)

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

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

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

            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ATTACHMENT_DETAIL_DELETE", objCommand, True)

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

    Public Function GetPOReport(ByVal TransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPODateComparisonReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_DATE_COMPARISON_REPORT_DATA", objCommand, _strRecord, _maxRecord, "MATERIAL_PROCUREMENT_REQUEST_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertPOItemCostDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_ITEM_COST_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function DeletePOItemCostDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_ITEM_COST_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    ''Public Function GetPOItemCostDetailReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _itemID As String, ByVal _POTransactionID As String) As Result
    ''    Dim rst As New Result
    ''    Dim objCommand As New SqlCommand
    ''    Try
    ''        objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = IIf(_itemID = "", DBNull.Value, _itemID)
    ''        objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
    ''        rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_ITEM_COST_DETAIL_REPORT_DATA", objCommand, _strRecord, _maxRecord, "PURCHASE_ORDER_ITEM_COST_DETAIL")
    ''        Return rst

    ''    Catch ex As Exception
    ''        rst.IsSuccessful = False
    ''        rst.Message = ex.Message
    ''        Return rst
    ''    End Try
    ''End Function

    Public Function GetPOItemCostDetailReport(ByVal _itemID As String, ByVal _POTransactionID As String, ByVal _Supplier As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = IIf(_itemID = "", DBNull.Value, _itemID)
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = IIf(_Supplier = "", DBNull.Value, _Supplier)
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_ITEM_COST_DETAIL_REPORT_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertInvoiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_INVOICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOInvoiceDetail(ByVal PurchaseOrderID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.BigInt).Value = PurchaseOrderID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_INVOICE_DETAIL_DELETE", objCommand, False)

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

    Public Function GetPOPaymentReport(ByVal PO_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = PO_Transaction_ID
            'objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_PAYMENT_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertPOOutsourceServiceCostDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        ''Added By Hasan 
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_COST_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePOOutsourceServiceCostDetail(ByVal POID As Integer, ByVal trans As SqlTransaction) As Result
        ''Added By Hasan 
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.BigInt).Value = POID
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_COST_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPOInvoiceDetailReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier

            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_INVOICE_DETAIL_REPORT_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPOItemRateCardReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String, ByVal _itemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = IIf(_itemID = "", DBNull.Value, _itemID)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_LOCAL_RATE_CARD_REPORT_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPOForeignItemRateCardReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String, ByVal _itemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = IIf(_itemID = "", DBNull.Value, _itemID)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_FOREIGN_RATE_CARD_REPORT_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetAMRTransactionIDListData(ByVal _prefix As String, ByVal _supplierid As Integer) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        'Dim param As New ArrayList
        'Dim paramValues As New ArrayList
        Try

            objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            objCommand.Parameters.Add("@SupplierID", SqlDbType.BigInt).Value = _supplierid
            rst = objDataBase.FillDataSet("SP_GET_AMR_Transaction_ID_List", objCommand)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetPOSourceTransactionData(ByVal Supplier_ID As String, ByVal Employee_ID As Integer, ByVal Is_non_Catalogue As Boolean, ByVal User_ID As String, ByVal PO_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID
            objCommand.Parameters.Add("@login_User_ID", SqlDbType.Int).Value = Employee_ID
            objCommand.Parameters.Add("@Is_non_Catalogue", SqlDbType.Bit).Value = Is_non_Catalogue
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            objCommand.Parameters.Add("@p_PO_ID", SqlDbType.Int).Value = PO_ID
            rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_SOURCE_VALIDATION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSUpplierDetail() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_LIST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GetSUpplierDetailbyID(ByVal Supplier_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Supplier_ID", SqlDbType.Int).Value = Supplier_ID

            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_LIST_BY_ID", objCommand)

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

    Public Function GetPRGenerated(ByVal PR_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_ID", SqlDbType.VarChar).Value = PR_ID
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

    Public Function UploadedByBravo(ByVal POID As String, ByVal isUploaded As Boolean, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Purchase_Order_ID ", SqlDbType.VarChar).Value = POID
            objCommand.Parameters.Add("@IsBravoUploaded", SqlDbType.Bit).Value = isUploaded
            rst = objDataBase.ExecuteNonQuery("SP_PURCHASE_ORDER_MASTER_ISBRAVOUPLOADED", objCommand, False)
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

