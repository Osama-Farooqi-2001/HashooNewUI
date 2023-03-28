Imports System.Data.SqlClient
Imports Modules.Common
Imports System.Text

Public Class AdministrativeMaterialRequestDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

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
    Public Function CheckSameOrderFor(ByVal ItemID As String, ByVal OrderForID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ItemID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@OrderForID", SqlDbType.BigInt).Value = OrderForID

            rst = objDataBase.FillDataSet("SP_CHECK_ORDER_FOR_WITH_SAME_ITEMID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetPRSuspendedName(ByVal Property_ID As Integer, ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID

            rst = objDataBase.FillDataSet("SP_PR_PO_REVISION_UPDATION_VALIDATE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetStartUpData(ByVal userid As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid
            rst = objDataBase.FillDataSet("SP_AMR_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


    Public Function GetPrType(ByVal Is_Catalog As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Is_Catalog", SqlDbType.Bit).Value = Is_Catalog
            rst = objDataBase.FillDataSet("SP_AMR_PR_TYPE_BY_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function
    'hussain code for cer type Aug-22
    Public Function GetCerType(Optional ByVal TypeID As Integer = 8) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@AMRTypeID", SqlDbType.Int).Value = TypeID
            rst = objDataBase.FillDataSet("SP_AMR_SUB_TYPE_BY_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function
    'end my code (hussain Aug-22)

    Public Function GET_SELECTED_ITEM_LIST(ByVal Is_Catalog As Boolean, ByVal ItemIds As String, ByVal Expenditure_Type As String, ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal SupplierIDs As String, ByVal CatalogIDs As String, ByVal CatalogItemDetailIDs As String, ByVal AddItemButtonID As Integer, ByVal AMRID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIds
            objCommand.Parameters.Add("@p_IsCatalog", SqlDbType.Bit).Value = Is_Catalog
            objCommand.Parameters.Add("@p_Expenditure_Type", SqlDbType.NVarChar).Value = Expenditure_Type
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Supplier_ID", SqlDbType.NVarChar).Value = SupplierIDs
            objCommand.Parameters.Add("@p_Catalog_ID", SqlDbType.NVarChar).Value = CatalogIDs
            objCommand.Parameters.Add("@p_Catalog_Item_Detail_ID", SqlDbType.NVarChar).Value = CatalogItemDetailIDs
            objCommand.Parameters.Add("@p_AddItemButtonID", SqlDbType.Int).Value = AddItemButtonID
            objCommand.Parameters.Add("@p_AMRID", SqlDbType.Int).Value = AMRID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAIL_ITEM_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function Getprtypeselection(ByVal RequiredForDate As DateTime) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@RequiredForDate", SqlDbType.DateTime).Value = RequiredForDate

            rst = objDataBase.FillDataSet("SP_GET_PR_TYPE_SELECTION_AS_PER_REQ_DATE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


    Public Function GET_IS_PERECIABLE_ITEM(ByVal Is_Catalog As Boolean, ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_IsCatalogue", SqlDbType.Bit).Value = Is_Catalog
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID

            rst = objDataBase.FillDataSet("SP_GET_PERISIABLE_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(ByVal PRID As Integer, ByVal Is_Catalog As Boolean, ByVal Category_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_PRID", SqlDbType.Int).Value = PRID
            objCommand.Parameters.Add("@p_CATALOG", SqlDbType.Bit).Value = Is_Catalog
            objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = Category_ID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetDetailStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            ''objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_AMR_DETAIL_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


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
            rst = objDataBase.FillDataSet("SP_GET_CHECK_USER_IN_WORK_FLOW_SETUP", objCommand)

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

    Public Function GetItemData(ByVal ItemID As String, ByVal CatalogID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@CatalogID", SqlDbType.VarChar).Value = CatalogID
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

    ''Public Function InsertAttachmentRecord(ByVal params As ArrayList) As Result
    Public Function InsertAttachmentRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_ATTACHMENT_DETAIL_INSERT", objCommand, False)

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

            rst = objDataBase.ExecuteScalar("SP_AMR_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function


    Public Function DeleteAttachmentRecord(ByVal AdministrativeMaterialRequisitionID As Integer, ByVal trans As SqlTransaction) As Result


        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AdministrativeMaterialRequisitionID
            rst = objDataBase.ExecuteNonQuery("SP_AMR_ATTACHMENT_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try


    End Function


    ''Public Function DeleteAttachmentRecord(ByVal params As ArrayList) As Result
    'Public Function DeleteAttachmentRecord(ByVal AdministrativeMaterialRequisitionID As Integer, ByVal trans As SqlTransaction) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next

    '        rst = objDataBase.ExecuteScalar("SP_AMR_ATTACHMENT_DETAIL_DELETE", objCommand, True)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function SentBackToInitiator(ByVal SentBack As Boolean, ByVal LastApproved As Boolean, ByVal User_ID As String, ByVal AMRID As Integer, ByVal SentComments As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@IsSentBack", SqlDbType.Bit).Value = SentBack
            objCommand.Parameters.Add("@IsLastApproved", SqlDbType.Bit).Value = LastApproved
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            objCommand.Parameters.Add("@AMRID", SqlDbType.Int).Value = AMRID
            objCommand.Parameters.Add("@SentComments", SqlDbType.VarChar).Value = SentComments
            rst = objDataBase.FillDataSet("SP_AMR_SENT_BACK_TO_INITIATOR", objCommand)
            Return rst
        Catch ex As SqlException
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function SentBackToInitiatorEmailAddress(ByVal SentBack As Boolean, ByVal LastApproved As Boolean, ByVal User_ID As String, ByVal AMRID As Integer, ByVal SentComments As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@IsSentBack", SqlDbType.Bit).Value = SentBack
            objCommand.Parameters.Add("@IsLastApproved", SqlDbType.Bit).Value = LastApproved
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            objCommand.Parameters.Add("@AMRID", SqlDbType.Int).Value = AMRID
            objCommand.Parameters.Add("@SentComments", SqlDbType.VarChar).Value = SentComments
            rst = objDataBase.FillDataSet("SP_GET_SENT_BACK_TO_INITIATOR_EMAIL", objCommand)
            Return rst
        Catch ex As SqlException
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function


    Public Function GetAttachmentDetailData(ByVal AMRID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Administrative_Material_Requisition_ID")
            paramValues.Add(AMRID)
            rst = objDataBase.FillDataSet("SP_AMR_Attachment_DETAIL_DATA", param, paramValues)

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

            rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function



    Public Function InsertItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_ITEM_DETAIL_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertBranchDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_BRANCH_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateBranchDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_BRANCH_DETAIL_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertOutSourceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_SERVICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateOutSourceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_SERVICE_DETAIL_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAMRListStartUpData(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_AMR_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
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
            rst = objDataBase.ExecuteScalar("SP_AMR_INVOICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertDataProcurementActivityMaster(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_INSERT_PROCUREMENT_MASTER", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_UPDATE_VERSION", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_REQUEST_ISCLOSED_UPDATE", objCommand, False)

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
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdatePRStatus(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_CHECK_UPDATE_STATUS_PR", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateStatusForCancelPR(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_AMR_UPDATE_STATUSCANCEL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function UpdateMasterRecordApproval(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_UPDATE_APPROVAL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteAMRItemDetail(ByVal AdministrativeMaterialRequisitionID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AdministrativeMaterialRequisitionID
            rst = objDataBase.ExecuteNonQuery("SP_AMR_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteAMROutSourceServiceDetail(ByVal AdministrativeMaterialRequisitionID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AdministrativeMaterialRequisitionID
            rst = objDataBase.ExecuteNonQuery("SP_AMR_SERVICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteAMRInvoiceDetail(ByVal AdministrativeMaterialRequisitionID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AdministrativeMaterialRequisitionID
            rst = objDataBase.ExecuteNonQuery("SP_AMR_INVOICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetAttachmentPR(ByVal Administrative_Material_Requisition_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.Int).Value = Administrative_Material_Requisition_ID

            rst = objDataBase.FillDataSet("SP_GET_SPECIFIC_ROLE_ATTACHMENT_PR", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetApprovalSequenceAftertheApproval(ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Major_Group_Category_ID As Integer) As Result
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
            objCommand.Parameters.Add("@Major_Group_Category_ID", SqlDbType.Int).Value = Major_Group_Category_ID
            rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetLastApproval(ByVal PR_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_PR_ID", SqlDbType.Int).Value = PR_ID

            rst = objDataBase.FillDataSet("SP_GET_PR_LAST_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetEmployeeForSecondLevelCategory(ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Category_ID As Integer, ByVal Branch_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Iscatalogue", SqlDbType.Bit).Value = Is_Catalog
            objCommand.Parameters.Add("@p_Isbudgeted", SqlDbType.Bit).Value = is_budgeted
            objCommand.Parameters.Add("@p_Expenditure_type_id", SqlDbType.Int).Value = Expence_type_ID
            objCommand.Parameters.Add("@p_Amr_Type_ID", SqlDbType.Int).Value = PR_Type_ID
            objCommand.Parameters.Add("@p_PRValue", SqlDbType.Decimal).Value = PR_Total_Value
            objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = Category_ID

            rst = objDataBase.FillDataSet("SP_GET_SECOND_LEVEL_CATEGORY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAMRData(ByVal Transaction_ID As String, ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_AMR_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function CheckApprovalHierarchy(ByVal ApprovalCount As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            'objCommand.Parameters.Add("@PR_ID", SqlDbType.Int).Value = PR_ID
            'objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = EmployeeId
            rst = objDataBase.FillDataSet("SP_GET_ACTIVITY_PROCUREMENT_MASTER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetCatalogItems(ByVal catalogID As Boolean, ByVal CategoryID As Integer, ByVal ItemIDs As String, ByVal SecondLevel As Integer, ByVal Form_Id As Integer, ByVal Row_Index As Integer, ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_IsCatalog", SqlDbType.Bit).Value = catalogID
            objCommand.Parameters.Add("@p_CategoryID", SqlDbType.Int).Value = CategoryID
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIDs
            objCommand.Parameters.Add("@p_SecondLevelCategoryID", SqlDbType.Int).Value = SecondLevel
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_Id
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_GET_MOST_FREQUENT_ITEMS_ARTICLE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSearchItemPRClone(ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Item_Name As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            'objCommand.Parameters.Add("@p_SecondLevelCategoryID", SqlDbType.Int).Value = SecondLevel
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Item_Name", SqlDbType.NVarChar).Value = Item_Name
            rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_PRCLONE_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function PRCloneByPRID(ByVal PRID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PR_ID", SqlDbType.Int).Value = PRID
            rst = objDataBase.FillDataSet("SP_GET_PRCLONE_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCategoryIDByItemSearch(ByVal Item_ID As String, ByVal Category_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@C_Id", SqlDbType.VarChar).Value = Category_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_CATEGORY_ITEM_SEARCH_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemSearchCatNonCat(ByVal Is_Catalogue As Boolean, ByVal User_ID As String, ByVal Category_Id As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Is_Catalogue", SqlDbType.Bit).Value = Is_Catalogue
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            objCommand.Parameters.Add("@Category_Id", SqlDbType.Int).Value = Convert.ToInt32(Category_Id)
            rst = objDataBase.FillDataSet("SP_AMR_GET_ITEM_CATALOG_NONCATALOG_SEARCH_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCatalogSearchItem(ByVal catalogID As Boolean, ByVal ItemID As String, ByVal SecondLevel As Integer, ByVal Branch_Id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_IsCatalog", SqlDbType.Bit).Value = catalogID
            objCommand.Parameters.Add("@p_ItemID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@p_SecondLevelCategoryID", SqlDbType.Int).Value = SecondLevel
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_Id

            rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemByPRClone(ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_BY_PRCLONE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GETITEMBYCATEGORY(ByVal catalogID As Boolean, ByVal CategoryID As Integer, ByVal ItemIDs As String, ByVal SecondLevel As Integer, ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Form_ID As Integer, ByVal Row_Index As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_IsCatalog", SqlDbType.Bit).Value = catalogID
            objCommand.Parameters.Add("@p_CategoryID", SqlDbType.Int).Value = CategoryID
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIDs
            objCommand.Parameters.Add("@p_SecondLevelCategoryID", SqlDbType.Int).Value = SecondLevel
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index
            rst = objDataBase.FillDataSet("SP_GET_ITEM_BY_CATEGORY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetCategory(ByVal SecondLevelID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Category_ID", SqlDbType.BigInt).Value = SecondLevelID
            rst = objDataBase.FillDataSet("SP_GET_THIRD_LEVEL_CATEGORY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetItemListOnGridView(ByVal IsCatalog As Boolean, ByVal ItemIds As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Bit).Value = IsCatalog
            rst = objDataBase.FillDataSet("SP_GET_THIRD_LEVEL_CATEGORY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAvailableQuan(ByVal Item_ID As String, ByVal Status_ID As Char) As Integer
        Dim rst As New Integer
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Status_ID", SqlDbType.Char).Value = Status_ID
            rst = Convert.ToInt32(objDataBase.ExecuteScalar("SP_GetAvailableQuantit", objCommand, True))

            Return rst

        Catch ex As Exception

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAMRData(ByVal AMRID As Long, ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AMRID
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_AMR_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function CheckGrade(ByVal OrderForEmp_ID As Long, ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.BigInt).Value = OrderForEmp_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_AMR_CHECK_GRADE_BY_ITEM_AND_EMPOLYEE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetSupervisor(ByVal Emp_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.NVarChar).Value = Emp_ID
            rst = objDataBase.FillDataSet("SP_AMR_INITIAL_ROUTING_TO_SUPERVISOR", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function Getvalue(ByVal Propertyid As Integer, ByVal useriD As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.NVarChar).Value = Propertyid
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = useriD
            rst = objDataBase.FillDataSet("SP_Table_Error", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetNonBudgetedApprover(ByVal Emp_ID As Long, ByVal PR_Amount As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PR_Amount", SqlDbType.BigInt).Value = PR_Amount
            objCommand.Parameters.Add("@Order_For", SqlDbType.BigInt).Value = Emp_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_NON_BUDGETED_APPROVER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetDevationApprover1(ByVal Emp_ID As Long, ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = Emp_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_DEVATION_APPROVER1", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetDevationApprover2(ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_DEVATION_APPROVER2", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSeniorFunctionalTitle(ByVal Order_For_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Order_For_ID", SqlDbType.VarChar).Value = Order_For_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_SENIOR_FUNCTIONAL_TITLE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    ''Public Function GetAMRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _Invoice_No As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _Approved As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String, ByVal _PHFID As String) As Result
    'Public Function GetAMRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _Approved As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
    '        objCommand.Parameters.Add("@AMR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_AMRTransactionID = "", DBNull.Value, _AMRTransactionID)
    '        objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
    '        objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
    '        objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
    '        objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
    '        objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
    '        objCommand.Parameters.Add("@Purpose", SqlDbType.BigInt).Value = IIf(_Purpose = "", DBNull.Value, _Purpose)
    '        objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
    '        objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
    '        objCommand.Parameters.Add("@Department", SqlDbType.BigInt).Value = IIf(_Department = "", DBNull.Value, _Department)
    '        objCommand.Parameters.Add("@Employee", SqlDbType.VarChar).Value = IIf(_Employee = "", DBNull.Value, _Employee)
    '        objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
    '        objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = IIf(_Supplier = "", DBNull.Value, _Supplier)
    '        ''objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = IIf(_Invoice_No = "", DBNull.Value, _Invoice_No)
    '        objCommand.Parameters.Add("@PO_Status", SqlDbType.VarChar).Value = IIf(_POStatus = "", DBNull.Value, _POStatus)
    '        objCommand.Parameters.Add("@AMR_Total_Amount", SqlDbType.Money).Value = IIf(_AMRTotalAmount = "", DBNull.Value, _AMRTotalAmount)
    '        objCommand.Parameters.Add("@AMRTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_AMRTotalAmtExpression = "0", DBNull.Value, _AMRTotalAmtExpression)
    '        objCommand.Parameters.Add("@Approved", SqlDbType.VarChar).Value = IIf(_Approved = "", DBNull.Value, _Approved)
    '        objCommand.Parameters.Add("@Required_Date", SqlDbType.VarChar).Value = _RequiredDate
    '        objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.Int).Value = IIf(_ExpenditureTypeID = "0", DBNull.Value, _ExpenditureTypeID)
    '        ''objCommand.Parameters.Add("@PHF_ID", SqlDbType.VarChar).Value = IIf(_PHFID = "", DBNull.Value, _PHFID)

    '        rst = objDataBase.FillDataSet("SP_AMR_LIST_DATA", objCommand, _strRecord, _maxRecord, "ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER")
    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try

    'End Function

    Public Function GetAMRApprovalList(ByVal _UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            rst = objDataBase.FillDataSet("SP_AMR_APPROVAL_LIST_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
    Public Function GetAMRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _Approved As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Budget As String, ByVal _Branch_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.Int).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@AMR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_AMRTransactionID = "", DBNull.Value, _AMRTransactionID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Purpose", SqlDbType.BigInt).Value = IIf(_Purpose = "", DBNull.Value, _Purpose)
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
            objCommand.Parameters.Add("@Department", SqlDbType.Int).Value = IIf(_Department = "", DBNull.Value, _Department)
            objCommand.Parameters.Add("@Employee", SqlDbType.BigInt).Value = IIf(_Employee = "", DBNull.Value, _Employee)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = IIf(_Supplier = "", DBNull.Value, _Supplier)
            ''objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = IIf(_Invoice_No = "", DBNull.Value, _Invoice_No)
            objCommand.Parameters.Add("@PO_Status", SqlDbType.VarChar).Value = IIf(_POStatus = "", DBNull.Value, _POStatus)
            objCommand.Parameters.Add("@AMR_Total_Amount", SqlDbType.Money).Value = IIf(_AMRTotalAmount = "", DBNull.Value, _AMRTotalAmount)
            objCommand.Parameters.Add("@AMRTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_AMRTotalAmtExpression = "0", DBNull.Value, _AMRTotalAmtExpression)
            objCommand.Parameters.Add("@Approved", SqlDbType.VarChar).Value = IIf(_Approved = "", DBNull.Value, _Approved)
            objCommand.Parameters.Add("@Required_Date", SqlDbType.VarChar).Value = _RequiredDate
            objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.Int).Value = IIf(_ExpenditureTypeID = "0", DBNull.Value, _ExpenditureTypeID)
            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = _PreparedByID
            objCommand.Parameters.Add("@CRC", SqlDbType.VarChar).Value = IIf(_CRC = String.Empty, "", _CRC)
            objCommand.Parameters.Add("@Budget", SqlDbType.VarChar).Value = IIf(_Budget = String.Empty, "", _Budget)
            'objCommand.Parameters.Add("@Branch_Id", SqlDbType.VarChar).Value = IIf(_Branch_Code = String.Empty, "", _Branch_Code)
            objCommand.Parameters.Add("@Branch_Id", SqlDbType.Int).Value = IIf(_Branch_ID = "", DBNull.Value, _Branch_ID)

            ''objCommand.Parameters.Add("@PHF_ID", SqlDbType.VarChar).Value = IIf(_PHFID = "", DBNull.Value, _PHFID)

            rst = objDataBase.FillDataSet("SP_AMR_LIST_DATA", objCommand)
            'rst = objDataBase.FillDataSet("SP_AMR_LIST_DATA", objCommand, _strRecord, _maxRecord, "ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetAMRListExcel(ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _Approved As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Budget As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@AMR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_AMRTransactionID = "", DBNull.Value, _AMRTransactionID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Purpose", SqlDbType.BigInt).Value = IIf(_Purpose = "", DBNull.Value, _Purpose)
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
            objCommand.Parameters.Add("@Department", SqlDbType.BigInt).Value = IIf(_Department = "", DBNull.Value, _Department)
            objCommand.Parameters.Add("@Employee", SqlDbType.BigInt).Value = IIf(_Employee = "", DBNull.Value, _Employee)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = IIf(_Supplier = "", DBNull.Value, _Supplier)
            ''objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = IIf(_Invoice_No = "", DBNull.Value, _Invoice_No)
            objCommand.Parameters.Add("@PO_Status", SqlDbType.VarChar).Value = IIf(_POStatus = "", DBNull.Value, _POStatus)
            objCommand.Parameters.Add("@AMR_Total_Amount", SqlDbType.Money).Value = IIf(_AMRTotalAmount = "", DBNull.Value, _AMRTotalAmount)
            objCommand.Parameters.Add("@AMRTotalAmount_Expression", SqlDbType.VarChar).Value = IIf(_AMRTotalAmtExpression = "0", DBNull.Value, _AMRTotalAmtExpression)
            objCommand.Parameters.Add("@Approved", SqlDbType.VarChar).Value = IIf(_Approved = "", DBNull.Value, _Approved)
            objCommand.Parameters.Add("@Required_Date", SqlDbType.VarChar).Value = _RequiredDate
            objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.Int).Value = IIf(_ExpenditureTypeID = "0", DBNull.Value, _ExpenditureTypeID)
            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = _PreparedByID
            objCommand.Parameters.Add("@CRC", SqlDbType.VarChar).Value = IIf(_CRC = String.Empty, "", _CRC)
            objCommand.Parameters.Add("@Budget", SqlDbType.VarChar).Value = IIf(_Budget = String.Empty, "", _Budget)
            ''objCommand.Parameters.Add("@PHF_ID", SqlDbType.VarChar).Value = IIf(_PHFID = "", DBNull.Value, _PHFID)

            rst = objDataBase.FillDataSet("SP_AMR_LIST_DATA_EXCEL", objCommand)
            'rst = objDataBase.FillDataSet("SP_AMR_LIST_DATA", objCommand, _strRecord, _maxRecord, "ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER")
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

    ''Public Function GetItemMasterData(ByVal status As String, ByVal _catalogitem As String) As DataSet
    Public Function GetItemMasterData(ByVal status As String, ByVal CategoryID As Integer) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Status")
            paramValues.Add(status)
            param.Add("@Category_ID")
            paramValues.Add(CategoryID)
            rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA_AMR", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function


    Public Function LoadItemCostEstimationDetail(ByVal PRID As Integer, ByVal Req_Dep_ID As Integer, ByVal Branch_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@AdministrativeMaterialRequestID", SqlDbType.BigInt).Value = PRID
            objCommand.Parameters.Add("@Req_Dep_ID", SqlDbType.BigInt).Value = Req_Dep_ID
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.BigInt).Value = Branch_ID
            rst = objDataBase.FillDataSet("SP_GET_COST_VALUATION_BY_ID", objCommand)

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
            rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA_AMR", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetItemCategoryData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim sql As New StringBuilder("")
            sql.Append("SELECT '' 'Category_ID','-- Select --' 'Category_Name' ")
            sql.Append("UNION ")
            sql.Append("SELECT Category_ID,Category_Name ")
            sql.Append("FROM setup_category_master ")
            sql.Append("Order by Category_Name")
            rst.ResultSet = objDataBase.Query(sql.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAMRReport(ByVal TransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID

            rst = objDataBase.FillDataSet("SP_AMR_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetExpenditureTypeData(ByVal OutsourceServiceID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.VarChar).Value = OutsourceServiceID
            rst = objDataBase.FillDataSet("SP_GET_EXPENDITURE_TYPE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function


    Public Function GetProjectOrderTransactionIDListData(ByVal _prefix As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        'Dim param As New ArrayList
        'Dim paramValues As New ArrayList
        Try

            objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            rst = objDataBase.FillDataSet("SP_GET_Project_Order_Transaction_ID_List", objCommand)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function CheckSalesOrderID(ByVal SOTransactionID As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(SOTransactionID)
            rst = objDataBase.FillDataSet("SP_AMR_CHECK_SALES_ORDER_GET_ID", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetSourcePHFItemDetailData(ByVal _PHFSourceTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PHFSourceTransactionID", SqlDbType.VarChar).Value = _PHFSourceTransactionID

            rst = objDataBase.FillDataSet("SP_ADMINISTRATIVE_MATERIAL_REQUISITION_SOURCE_SO_GET_ITEM_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSourcePHFServiceDetailData(ByVal _PHFSourceTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PHFSourceTransactionID", SqlDbType.VarChar).Value = _PHFSourceTransactionID

            rst = objDataBase.FillDataSet("SP_ADMINISTRATIVE_MATERIAL_REQUISITION_SOURCE_SO_GET_SERVICE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetDeptBudgetAmountData(ByVal AMRTransactionID As String, ByVal AMRTransactionDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@AMRTransactionID", SqlDbType.VarChar).Value = AMRTransactionID
            objCommand.Parameters.Add("@Transaction_Date", SqlDbType.VarChar).Value = AMRTransactionDate
            rst = objDataBase.FillDataSet("SP_AMR_EXPENSE_BUDGET_GET_AMOUNT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetDeptbyBudgetHead(ByVal BudgetHead As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BudgetHead_Name", SqlDbType.VarChar).Value = BudgetHead
            rst = objDataBase.FillDataSet("SP_AMR_DEPT_GET_BUDGET_HEAD", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetUserbyDept(ByVal DeptDetailID As Long, ByVal AMRTransactionDate As DateTime) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@DeptDetailID", SqlDbType.VarChar).Value = DeptDetailID
            objCommand.Parameters.Add("@AMRTransaction_Date", SqlDbType.DateTime).Value = AMRTransactionDate

            rst = objDataBase.FillDataSet("SP_AMR_USER_GET_DEPARTMENT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetDeptIDBranchIDData(ByVal DepartmentDetailID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.BigInt).Value = DepartmentDetailID
            rst = objDataBase.FillDataSet("SP_AMR_DEPTID_BRANCHID_GET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetAMRTransactionID(ByVal AMRID As Integer, ByVal Prefix As String, ByVal trans As SqlTransaction) As Result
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

    Public Function GetAMRTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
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


    Public Function GetBudgetHeadByCRCCode(ByVal CRCCode As String, ByVal AMRTransactionDate As DateTime, ByVal PR_Type As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = CRCCode
            objCommand.Parameters.Add("@AMRTransaction_Date", SqlDbType.DateTime).Value = AMRTransactionDate
            objCommand.Parameters.Add("@PR_Type", SqlDbType.BigInt).Value = PR_Type

            rst = objDataBase.FillDataSet("SP_AMR_GET_BUDGET_HEAD_BY_CRC_CODE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCRCRegion() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_AMR_GET_CRC_REGION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCRCGroupByRegionCode(ByVal RegionCode As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = RegionCode
            rst = objDataBase.FillDataSet("SP_AMR_GET_CRC_GROUP_BY_REGION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCRCDeptByGroupCode(ByVal BusinessUnitCode As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BusinessUnitCode", SqlDbType.VarChar).Value = BusinessUnitCode
            rst = objDataBase.FillDataSet("SP_AMR_GET_CRC_DEPT_BY_GROUP", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function GetItemBudgetAmount(ByVal AMRTransactionID As String, ByVal AMRTransactionDate As DateTime, ByVal BudgetHead As String, ByVal DepartmentDetailId As Long) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@AMRTransactionID", SqlDbType.VarChar).Value = AMRTransactionID
    '        objCommand.Parameters.Add("@Transaction_Date", SqlDbType.DateTime).Value = AMRTransactionDate
    '        objCommand.Parameters.Add("@BudgetHead_Name", SqlDbType.VarChar).Value = BudgetHead
    '        objCommand.Parameters.Add("@DepartmentDetailID", SqlDbType.VarChar).Value = DepartmentDetailId
    '        rst = objDataBase.FillDataSet("SP_AMR_ITEM_EXPENSE_BUDGET_GET_AMOUNT", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message

    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetItemBudgetAmount(ByVal AMRTransactionID As String, ByVal AMRTransactionDate As DateTime, ByVal BudgetHead As String, ByVal CRCCode As String, ByVal Expense_Budget_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@AMRTransactionID", SqlDbType.VarChar).Value = AMRTransactionID
            objCommand.Parameters.Add("@Transaction_Date", SqlDbType.DateTime).Value = AMRTransactionDate
            objCommand.Parameters.Add("@BudgetHead_Name", SqlDbType.VarChar).Value = BudgetHead
            objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = CRCCode
            objCommand.Parameters.Add("@Expense_Budget_ID", SqlDbType.BigInt).Value = Expense_Budget_ID

            rst = objDataBase.FillDataSet("SP_AMR_ITEM_EXPENSE_BUDGET_GET_AMOUNT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetApprovalHierarchy(ByVal OrderForEmpID As Integer,
                                         ByVal Item_ID As String,
                                         ByVal TotalVal As Decimal,
                                         ByVal PR_Type As Integer,
                                         ByVal IsBudgeted As Boolean,
                                         ByVal CRC_Code As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.BigInt).Value = OrderForEmpID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@TotalVal", SqlDbType.Money).Value = TotalVal
            objCommand.Parameters.Add("@PR_Type", SqlDbType.BigInt).Value = PR_Type
            objCommand.Parameters.Add("@IsBudgeted", SqlDbType.Bit).Value = IsBudgeted
            objCommand.Parameters.Add("@CRC", SqlDbType.VarChar).Value = CRC_Code

            rst = objDataBase.FillDataSet("SP_AMR_GET_APPROVAL_HIERARCHY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function AMRGetTAGNoData(ByVal OrderFor As Integer, ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor
            objCommand.Parameters.Add("@AMR_Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_ADMINISTRATIVE_MATERIAL_REQUISITION_GET_TAG_NO_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function AMR_Get_OrderFor_Branch(ByVal OrderFor As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor
            rst = objDataBase.FillDataSet("SP_AMR_GET_OrderFor_Branch", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCostValuationGrid(ByVal dtAMRItemDetail As DataTable, ByVal BudgetdornonBudgetd As String, ByVal Department_ID As Integer, ByVal Branch_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ItemDetails", SqlDbType.Structured).Value = dtAMRItemDetail
            objCommand.Parameters.Add("@p_Budgtedornonbudgetd", SqlDbType.NVarChar).Value = BudgetdornonBudgetd
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Branch_ID
            rst = objDataBase.FillDataSet("SP_GET_COST_VALUATION_VALUE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetDuplicateValues(ByVal dtAMRItemDetail As DataTable, ByVal isMarketValue As Integer) As Result
        Dim rst As New Result
       Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ItemDetails", SqlDbType.Structured).Value = dtAMRItemDetail
            objCommand.Parameters.Add("@isMarketValue", SqlDbType.Int).Value = isMarketValue
            rst = objDataBase.FillDataSet("SP_PR_CHECK_CATALOGUE_DUPLICATE_VALUE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function AMR_Check_Valid_Asset_Code(ByVal Asset_Code As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Asset_Code", SqlDbType.VarChar).Value = Asset_Code
            rst = objDataBase.FillDataSet("SP_AMR_Check_Valid_Asset_Code", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer, ByVal Branch_Id As Integer, ByVal Type As String, ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to
            objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor
            objCommand.Parameters.Add("@Branch_Id", SqlDbType.Int).Value = Branch_Id
            objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = Type
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


    Public Function GetNonBudgetedReport(_startRowIndex As String, _pageSize As String, _PR_ID As String, _Item_ID As String, _CRC_Code As String) As Result
        Dim rst As New Result()
        Dim objCommand As New SqlCommand()
        Try
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _startRowIndex
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _pageSize
            objCommand.Parameters.Add("@PR_ID", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_PR_ID), "", _PR_ID))
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_Item_ID), "", _Item_ID))
            objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_CRC_Code), "", _CRC_Code))
            'objCommand.Parameters.Add("@StartDate", SqlDbType.VarChar).Value = _FromDate
            'objCommand.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = _ToDate
            'objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_CRC_Code), Nothing, _CRC_Code))
            rst = objDataBase.FillDataSet("SP_NON_BUDGETED_REPORT", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetNonBudgetedReportExcel(_PR_ID As String, _Item_ID As String, _CRC_Code As String) As Result
        Dim rst As New Result()
        Dim objCommand As New SqlCommand()
        Try
            objCommand.Parameters.Add("@PR_ID", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_PR_ID), Nothing, _PR_ID))
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_Item_ID), Nothing, _Item_ID))
            objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = (If(String.IsNullOrEmpty(_CRC_Code), Nothing, _CRC_Code))
            rst = objDataBase.FillDataSet("SP_NON_BUDGETED_REPORT_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetNonBudgetedReportStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_NON_BUDGETED_REPORT_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function AMRCheckItemIsTAR(ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_AMR_CHECK_ITEM_IS_TAR", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function AMRGetBranchAndRegionByBranchCode(ByVal BranchCode As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BranchCode", SqlDbType.VarChar).Value = BranchCode
            rst = objDataBase.FillDataSet("SP_AMR_GET_BRANCH_AND_REGION_BY_BCODE", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function AMRGetDepartmentByDeptCode(ByVal DeptCode As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@DeptCode", SqlDbType.VarChar).Value = DeptCode
            rst = objDataBase.FillDataSet("SP_AMR_GET_DEPARTMENT_BY_DEPTCODE", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    'BELOW FUNCTIONS CREATED BY AHMER
    Public Function AMRGetTechnicalAssessmentDetail(ByVal Item_ID As String, ByVal IsItemTrue As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@IsItemTrue", SqlDbType.Bit).Value = IsItemTrue
            rst = objDataBase.FillDataSet("SP_AMR_GET_TECHNICAL_ASSESSMENT_DETAIL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertTechnicalAssessmentMasterInsert(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_TECHNICAL_ASSESSMENT_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateTechnicalAssessmentMaster(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_TECHNICAL_ASSESSMENT_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function
    'Ahmer Edit
    'Below SP was created by me
    'When Technical Assessment User fill Recommended Total Quantity below SP is for update it into database
    Public Function UpdateTechnicalAssessmentDetail(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_TECHNICAL_ASSESSMENT_Detail_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertTechnicalAssessmentGENERALDetail(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_TECHNICAL_ASSESSMENT_DETAIL", objCommand, False)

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
    Public Function GetCountOf4HourByUser(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.BigInt).Value = UserID
            rst = objDataBase.FillDataSet("SP_ADMINISTRATIVE_MATERIAL_REQUISITION_GET_COUNT_OF_4_HOUR_BY_USER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function Get_AMR_ATTACHMENT_ID(ByVal AMRID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@AMRID")
            paramValues.Add(AMRID)

            rst = objDataBase.FillDataSet("SP_AMR_GET_ATTACHMENT_ID", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
    Public Function GetEmployeeAddress(ByVal empid As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@empid", SqlDbType.BigInt).Value = empid
            rst = objDataBase.FillDataSet("SP_EMPLOYEE_ADDRESS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function
    Public Function Update_AMR_Approval_Removal(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_APPROVAL_REMOVAL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetEmployeeCRC(ByVal userid As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid
            rst = objDataBase.FillDataSet("SP_EMPLOYEE_CRC_CODE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetTechnicalAssessUserByItem(ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)

            rst = objDataBase.FillDataSet("SP_GET_TECHNICAL_ASSESS_USER_BY_ITEM_ID", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function


    Public Function GetAMRNonBudgetedApproverForLaptop(ByVal PR_Type As Integer, ByVal Budget_Type As Boolean, ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@PR_Type")
            paramValues.Add(PR_Type)
            param.Add("@IsBudgeted")
            paramValues.Add(Budget_Type)
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)
            rst = objDataBase.FillDataSet("SP_AMR_GET_NON_BUDGETED_APPROVER_FOR_LAPTOP", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetAMRNonBudgetedApproverForOtherDep(ByVal PR_Type As Integer, ByVal Budget_Type As Boolean, ByVal CRC As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@PR_Type")
            paramValues.Add(PR_Type)
            param.Add("@IsBudgeted")
            paramValues.Add(Budget_Type)
            param.Add("@CRC")
            paramValues.Add(CRC)
            rst = objDataBase.FillDataSet("SP_AMR_GET_NON_BUDGETED_APPROVER_FOR_OTHER_DEP", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetOrderForBranch(ByVal empid As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@empid", SqlDbType.BigInt).Value = empid
            rst = objDataBase.FillDataSet("SP_AMR_GET_ORDER_FOR_BRANCH", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetItemQuantityCount(ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ItemID", SqlDbType.VarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_GET_AMR_ITEM_QUANTITY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function InsertBudgetDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_AMR_BUDGET_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteAMRBudgetDetail(ByVal AdministrativeMaterialRequisitionID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Administrative_Material_Requisition_ID", SqlDbType.BigInt).Value = AdministrativeMaterialRequisitionID
            rst = objDataBase.ExecuteNonQuery("SP_AMR_BUDGET_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
End Class