Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports Modules.Common
Imports System.Text
Imports Procurement.ProcurementBOL

Public Class Receipt_Detail

#Region " Declaration "
    Private _ID As Long
    Private _TransactionID As String
    Private _ItemID As String
    Private _TransferItemID As String
    Private _SerialNo As String
    Private _Quantity As Double
    Private _Cost As Double
    Private _TotalValue As Double
    Private _FromSiteID As Long
    Private _ToSiteID As Long
    Private _NatureID As Long
    Private _Type As String
    Private _Status As String
    Private _TaxRate As Double
    Private _FEDRate As Double
    Private _HandlingCharges As Double
    Private _Description As String
    Private _DCNo As String
    Private _VehicleNo As String
    Private _IGPNo As String
    Private _SectionID As Integer
    Private _STRNo As String

    Private _POTransactionID As String
    Private _ReceiptAttachmentDetailID As Integer
    Private _Request_Master_ID As Integer
    Private _AttachmentRefNo As String
    Private _FromSerialNo As String
    Private _ToSerialNo As String
    Private _IsFullQtyRec As Boolean

    Private _POBalanceQty As Double

    Private objDataBase As New clsSetup()
    Private objData As SqlDataAccessLayer
    Private _cls As clsSetup
    Private saBO As New SystemActivityBusinessObject()

    Dim objTransaction As New TransactionStatusBusinessObject

#End Region

#Region "Property"

    Public Property ID() As Long
        Get
            Return _ID
        End Get
        Set(ByVal value As Long)
            _ID = value
        End Set
    End Property

    'Public Property Request_Master_ID() As Integer
    '    Get
    '        Return _Request_Master_ID
    '    End Get
    '    Set(ByVal value As Integer)
    '        _Request_Master_ID = value
    '    End Set
    'End Property

    'Public Property AttachmentRefNo() As String
    '    Get
    '        Return _AttachmentRefNo
    '    End Get
    '    Set(ByVal value As String)
    '        _AttachmentRefNo = value
    '    End Set
    'End Property

    'Public Property ReceiptAttachmentDetailID() As Integer
    '    Get
    '        Return _ReceiptAttachmentDetailID
    '    End Get
    '    Set(ByVal value As Integer)
    '        _ReceiptAttachmentDetailID = value
    '    End Set
    'End Property

    Public Property POTransactionID() As String
        Get
            Return _POTransactionID
        End Get
        Set(ByVal value As String)
            _POTransactionID = value
        End Set
    End Property

    Public Property Request_Master_ID() As Integer
        Get
            Return _Request_Master_ID
        End Get
        Set(ByVal value As Integer)
            _Request_Master_ID = value
        End Set
    End Property

    Public Property AttachmentRefNo() As String
        Get
            Return _AttachmentRefNo
        End Get
        Set(ByVal value As String)
            _AttachmentRefNo = value
        End Set
    End Property

    Public Property ReceiptAttachmentDetailID() As Integer
        Get
            Return _ReceiptAttachmentDetailID
        End Get
        Set(ByVal value As Integer)
            _ReceiptAttachmentDetailID = value
        End Set
    End Property

    Public Property TransactionID() As String
        Get
            Return _TransactionID
        End Get
        Set(ByVal value As String)
            _TransactionID = value
        End Set
    End Property

    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
        End Set
    End Property

    Public Property TransferItemID() As String
        Get
            Return _TransferItemID
        End Get
        Set(ByVal value As String)
            _TransferItemID = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property SerialNo() As String
        Get
            Return _SerialNo
        End Get
        Set(ByVal value As String)
            _SerialNo = value
        End Set
    End Property

    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Public Property Cost() As Double
        Get
            Return _Cost
        End Get
        Set(ByVal value As Double)
            _Cost = value
        End Set
    End Property

    Public Property TotalValue() As Double
        Get
            Return _TotalValue
        End Get
        Set(ByVal value As Double)
            _TotalValue = value
        End Set
    End Property

    Public Property FromSiteID() As Long
        Get
            Return _FromSiteID
        End Get
        Set(ByVal value As Long)
            _FromSiteID = value
        End Set
    End Property

    Public Property ToSiteID() As Long
        Get
            Return _ToSiteID
        End Get
        Set(ByVal value As Long)
            _ToSiteID = value
        End Set
    End Property

    Public Property NatureID() As Long
        Get
            Return _NatureID
        End Get
        Set(ByVal value As Long)
            _NatureID = value
        End Set
    End Property

    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
        End Set
    End Property

    Public Property TAXRate() As Double
        Get
            Return _TaxRate
        End Get
        Set(ByVal value As Double)
            _TaxRate = value
        End Set
    End Property

    Public Property FEDRate() As Double
        Get
            Return _FEDRate
        End Get
        Set(ByVal value As Double)
            _FEDRate = value
        End Set
    End Property

    Public Property HandlingCharges() As Double
        Get
            Return _HandlingCharges
        End Get
        Set(ByVal value As Double)
            _HandlingCharges = value
        End Set
    End Property

    Public Property DCNo() As String
        Get
            Return _DCNo
        End Get
        Set(ByVal value As String)
            _DCNo = value
        End Set
    End Property

    Public Property VehicleNo() As String
        Get
            Return _VehicleNo
        End Get
        Set(ByVal value As String)
            _VehicleNo = value
        End Set
    End Property

    Public Property IGPNo() As String
        Get
            Return _IGPNo
        End Get
        Set(ByVal value As String)
            _IGPNo = value
        End Set
    End Property

    Public Property SectionID() As Integer
        Get
            Return _SectionID
        End Get
        Set(ByVal value As Integer)
            _SectionID = value
        End Set
    End Property

    Public Property STRNo() As String
        Get
            Return _STRNo
        End Get
        Set(ByVal value As String)
            _STRNo = value
        End Set
    End Property

    Public Property FromSerialNo() As String
        Get
            Return _FromSerialNo
        End Get
        Set(ByVal value As String)
            _FromSerialNo = value
        End Set
    End Property

    Public Property ToSerialNo() As String
        Get
            Return _ToSerialNo
        End Get
        Set(ByVal value As String)
            _ToSerialNo = value
        End Set
    End Property

    Public Property IsFullQtyRec() As Boolean
        Get
            Return _IsFullQtyRec
        End Get
        Set(ByVal value As Boolean)
            _IsFullQtyRec = value
        End Set
    End Property

    Public Property POBalanceQty() As Double
        Get
            Return _POBalanceQty
        End Get
        Set(ByVal value As Double)
            _POBalanceQty = value
        End Set
    End Property


#End Region

#Region "Procedure"

    'Public Function GetReceiptTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As DataSet
    '    Dim rst As New Result
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try
    '        param.Add("@AMRID")
    '        paramValues.Add(AMRID)
    '        param.Add("@Prefix")
    '        paramValues.Add(Prefix)

    '        _ds = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)

    '        Return _ds

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return _ds
    '    End Try

    'End Function

    'Public Function UpdateAttachmentRecordBO() As Result
    '    Dim params As New ArrayList

    '    params.Add(New SqlParameter("@Receipt_Attachment_Detail_ID", Me.ReceiptAttachmentDetailID))
    '    params.Add(New SqlParameter("@Request_Master_ID", Me.Request_Master_ID))
    '    params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

    '    Return UpdateAttachmentRecord(params)

    'End Function

    'Public Function UpdateAttachmentRecord(ByVal params As ArrayList) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        Dim param As Object
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next

    '        rst = objDataBase.ExecuteScalar("SP_RECEIPT_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    'Public Function GetAttachmentDetailDataBO(ByVal Request_Master_ID As Integer) As Result
    '    Return GetAttachmentDetailData(Request_Master_ID)
    'End Function

    'Public Function GetAttachmentDetailData(ByVal Request_Master_ID As Integer) As Result
    '    Dim rst As New Result
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Try
    '        param.Add("@Request_Master_ID")
    '        paramValues.Add(Request_Master_ID)
    '        rst = objData.FillDataSet("SP_RECEIPT_ATTACHMENT_DETAIL_DATA", param, paramValues)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try

    'End Function

    Public Function GetReceiptTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As DataSet
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@AMRID")
            paramValues.Add(AMRID)
            param.Add("@Prefix")
            paramValues.Add(Prefix)

            _ds = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)

            Return _ds

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return _ds
        End Try

    End Function

    Public Function UpdateAttachmentRecordBO() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Receipt_Attachment_Detail_ID", Me.ReceiptAttachmentDetailID))
        params.Add(New SqlParameter("@Request_Master_ID", Me.Request_Master_ID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return UpdateAttachmentRecord(params)

    End Function

    Public Function UpdateAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_RECEIPT_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAttachmentDetailDataBO(ByVal Request_Master_ID As Integer) As Result
        Return GetAttachmentDetailData(Request_Master_ID)
    End Function

    Public Function GetAttachmentDetailData(ByVal Request_Master_ID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Request_Master_ID")
            paramValues.Add(Request_Master_ID)
            rst = objData.FillDataSet("SP_RECEIPT_ATTACHMENT_DETAIL_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetUnCheckedTransaction(ByVal _TransactionID As String, ByVal _WarehouseID As Int64, ByVal _ReceiptDate As String) As String
        Dim dt As New DataTable
        Try
            Dim Transactions As String = ""
            Dim SQL As String = String.Concat("select dbo.[GET_RECEIPT_PENDING_CHECKED_BY]('", _TransactionID, "',", _WarehouseID, ",'", _ReceiptDate, "') as Unchecked_Transactions")
            dt = objDataBase.QueryTable(SQL)
            If Not dt.Rows(0).IsNull("Unchecked_Transactions") Then
                Transactions = dt.Rows(0)("Unchecked_Transactions")
            End If

            Return Transactions
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function GetUnApproved2Transaction(ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Receipt_Date As DateTime) As String
        Dim dt As New DataTable
        Try
            Dim Transactions As String = ""
            Dim SQL As String = String.Concat("select dbo.[GET_RECEIPT_PENDING_UNAPPROVED2]('" & Transaction_ID & "'," & Warehouse_ID & ",'" & Receipt_Date & "') as UnApproved2_Transactions")
            dt = objDataBase.QueryTable(SQL)
            If Not dt.Rows(0).IsNull("UnApproved2_Transactions") Then
                Transactions = dt.Rows(0)("UnApproved2_Transactions")
            End If
            Return Transactions
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function GetLastTransactionDate(ByVal _Transaction_ID As String, ByVal _Warehouse_ID As Int64) As Nullable(Of Date)
        Dim dt As New DataTable
        Try
            Dim LTDate As Nullable(Of Date)
            Dim SQL As String = String.Concat("select dbo.[GET_RECEIPT_LAST_TRANSACTION_DATE]('", _Transaction_ID, "',", _Warehouse_ID, ") as Last_Transaction_Date")
            dt = objDataBase.QueryTable(SQL)
            If dt.Rows(0).IsNull("Last_Transaction_Date") Then
                LTDate = Nothing
            Else
                LTDate = dt.Rows(0)("Last_Transaction_Date")
            End If
            Return LTDate
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function GetStartupData(ByVal _UserID As String, ByVal _Transaction_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("User_ID")
            paramValues.Add(_UserID)

            param.Add("Transaction_ID")
            paramValues.Add(_Transaction_ID)

            _ds = objDataBase.FillDataSet("SP_RECEIPT_MASTER_STARTUP_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    'Work By ZA: For Store Return Items Loading
    Public Function GetFillStoreReturnItems(ByVal Receipt_Date As DateTime, ByVal Department_ID As Integer, ByVal Employee_ID As String, ByVal Transaction_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@Receipt_Date")
            paramValues.Add(Receipt_Date)
            param.Add("@Department_ID")
            paramValues.Add(Department_ID)
            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)

            _ds = objDataBase.FillDataSet("SP_GET_ITEM_AS_PER_STORE_RETURN", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    'Work By ZA: For Store Return Items Fill On The Basis of Item ID
    Public Function GetFillStoreReturnItemsByItemID(ByVal Warehouse_ID As Integer, ByVal Receipt_Date As DateTime, ByVal Department_ID As Integer, ByVal Employee_ID As String, ByVal Item_ID As String, ByVal Transaction_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@WareHouse_ID")
            paramValues.Add(Warehouse_ID)
            param.Add("@Receipt_Date")
            paramValues.Add(Receipt_Date)
            param.Add("@Department_ID")
            paramValues.Add(Department_ID)
            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)
            _ds = objDataBase.FillDataSet("SP_GET_ITEM_AS_PER_STORE_RETURN_BY_ITEM_ID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetIssueNoteList(ByVal Origin_Type_ID As Integer, ByVal Property_ID As Integer, ByVal ReturnDate As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@OriginTypeID")
            paramValues.Add(Origin_Type_ID)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            param.Add("@Return_Date")
            paramValues.Add(ReturnDate)

            _ds = objDataBase.FillDataSet("SP_STORE_RETURN_GET_ISSUE_NOTE_WEB_METHOD_LIST", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetFillPOSourceGrid(ByVal Supplier_ID As Integer, ByVal Property_ID As Integer, ByVal User_ID As String, ByVal Item_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@Supplier_ID")
            paramValues.Add(Supplier_ID)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            param.Add("@User_ID")
            paramValues.Add(User_ID)
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)

            _ds = objDataBase.FillDataSet("SP_GET_PURCHAE_ORDER_BY_SUPPLIER_ID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
    Public Function GetCategoryData(ByVal Root_Category_ID As Int64) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("Root_Category_ID")
            paramValues.Add(Root_Category_ID)

            rst = objDataBase.FillResultDataSet("SP_SETUP_CATEGORY_MASTER_GET", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetReceiptReportCategoryData() As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillResultDataSet("SP_SETUP_CATEGORY_RECEIPT_GET", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    'Public Function CheckIssueNoteCheckBoxDirectItem(ByVal TransactionID As String) As DataSet
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try
    '        param.Add("@TransactionID")
    '        paramValues.Add(TransactionID) 
    '        _ds = objDataBase.FillDataSet("SP_AUTO_ISSUANCE_DIRECT_ITEM", param, paramValues)
    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function CheckIssueNoteCheckBoxDirectItem(ByVal TransactionID As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("@Transaction_ID")
            paramValues.Add(TransactionID)

            rst = objDataBase.FillResultDataSet("SP_AUTO_ISSUANCE_DIRECT_ITEM", param, paramValues)
            Return rst

        
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function CheckPurchasedirectItem(ByVal dtReceiptSourceDetail As DataTable) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try

            Dim ItemDetail = New SqlParameter("@p_RECEIPT_DETAIL", dtReceiptSourceDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured

            param.Add(ItemDetail)
            paramValues.Add(dtReceiptSourceDetail)

            rst = objDataBase.FillResultDataSet("SP_CHECK_DIRECT_ITEM", param, paramValues)
            Return rst


        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function TRANSACTIONEXISTINGCHECKING(ByVal TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@TransactionID")
            paramValues.Add(TransactionID)



            _ds = objDataBase.FillDataSet("SP_TRANSACTION_EXISTING_CHECKING", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetFillPOSourceGridByTransactionID(ByVal Supplier_ID As Integer, ByVal Property_ID As Integer, ByVal User_ID As String, ByVal Transaction_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@Supplier_ID")
            paramValues.Add(Supplier_ID)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            param.Add("@User_ID")
            paramValues.Add(User_ID)
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)

            _ds = objDataBase.FillDataSet("SP_GET_PURCHAE_ORDER_BY_TRANSACTION_ID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetOrginTypeID(ByVal OriginTypeID As String, ByVal ID As String, ByVal Company_ID As Integer, ByVal Property_ID As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@OriginTypeID")
            paramValues.Add(OriginTypeID)
            param.Add("@ID")
            paramValues.Add(ID)

            param.Add("@Company_ID")
            paramValues.Add(Company_ID)

            param.Add("@Property_ID")
            paramValues.Add(Property_ID)

            _ds = objDataBase.FillDataSet("SP_GET_ORGIN_TYPE_ID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetItemMasterData(ByVal Status As String) As DataSet
        Dim _ds As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Status")
            paramValues.Add(Status)
            _ds = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetCRCCodeListData(ByVal makeid As String) As DataSet
        Dim _ds As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("makeid")
            paramValues.Add(makeid)
            _ds = objDataBase.FillDataSet("SP_GET_Receipt_CRC_Code_List_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetDetailData(ByVal _TransactionID As String, ByVal _POTransactionID As String, ByVal Rec_Quantitys As String, ByVal Item_Ids As String, ByVal Item_Description As String, ByVal Item_Serial_No As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)


            param.Add("POTransaction_ID")
            paramValues.Add(_POTransactionID)
            param.Add("Rec_Qty")
            paramValues.Add(Rec_Quantitys)
            param.Add("@Item_IDs")
            paramValues.Add(Item_Ids)

            param.Add("@Item_Descriptions")
            paramValues.Add(Item_Description)

            param.Add("@Item_SerialNo")
            paramValues.Add(Item_Serial_No)
            _ds = objDataBase.FillDataSet("SP_RECEIPT_DETAIL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetMasterData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_RECEIPT_MASTER_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetIssueData(ByVal _IssueTransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Issue_Trans_ID")
            paramValues.Add(_IssueTransactionID)

            _ds = objDataBase.FillDataSet("SP_RECEIPT_ISSUE_REF_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetNextLevelEmployeeData(ByVal Form_ID As Integer, ByVal Property_ID As Integer, ByVal Store_ID As Integer, ByVal Approval_Sequence As Integer, ByVal Last_Approval As Boolean) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@p_Form_ID")
            paramValues.Add(Form_ID)
            param.Add("@p_Property_ID")
            paramValues.Add(Property_ID)
            param.Add("@p_Store_ID")
            paramValues.Add(Store_ID)
            param.Add("@p_Approval_Sequence")
            paramValues.Add(Approval_Sequence)
            param.Add("@p_Is_LastApproval")
            paramValues.Add(Last_Approval)
            _ds = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_RECEIPT_APPROVAL", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function InsertStoreReturnRecord(ByVal Receipt_Date As Date, ByVal DocumentTR_ID As String, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer, ByVal Store_ID As Integer, ByVal Orgin_Type As String, ByVal Orgin_Type_ID As Integer, ByVal dtReceiptSourceDetail As DataTable, ByVal dtAttachmentDetail As DataTable, ByVal Transaction_ID As String) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Receipt_Date", Receipt_Date))
            params.Add(New SqlParameter("@DocumentTR_ID", DocumentTR_ID))
            params.Add(New SqlParameter("@Branch_ID", Branch_ID))
            params.Add(New SqlParameter("@User_ID", Employee_ID))
            params.Add(New SqlParameter("@Warehouse_ID", Store_ID))
            params.Add(New SqlParameter("@Origin_Type", Orgin_Type))
            params.Add(New SqlParameter("@Origin_ID", Orgin_Type_ID))
            params.Add(New SqlParameter("@Transaction_ID", Transaction_ID))

            Dim ItemDetail = New SqlParameter("@p_RECEIPT_DETAIL", dtReceiptSourceDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@p_RECEIPT_ATTACHMENT_DETAIL", dtAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured
            params.Add(ItemDetail)
            params.Add(AttachmentDetail)

            RetVal = InsertMasterStoreReturnRecord(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertRecord(ByVal Receipt_Date As Date, ByVal DocumentTR_ID As String, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer, ByVal Store_ID As Integer, ByVal Orgin_Type As String, ByVal Orgin_Type_ID As Integer, ByVal Import_Ref_no As String, ByVal Purchase_Order_Ids As String, ByVal Rec_Quantities As String, ByVal Item_Ids As String, ByVal Item_Descriptions As String, ByVal item_Serial_no As String, ByVal deliverychallanNo As String, ByVal InvoiceNo As String, ByVal InvoiceDate As DateTime, ByVal dtReceiptSourceDetail As DataTable, ByVal dtAttachmentDetail As DataTable, ByVal Direct_Department_ID As Integer) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Receipt_Date", Receipt_Date))
            params.Add(New SqlParameter("@DocumentTR_ID", DocumentTR_ID))
            params.Add(New SqlParameter("@Branch_ID", Branch_ID))
            params.Add(New SqlParameter("@User_ID", Employee_ID))
            params.Add(New SqlParameter("@Warehouse_ID", Store_ID))
            params.Add(New SqlParameter("@Origin_Type", Orgin_Type))
            params.Add(New SqlParameter("@Origin_ID", Orgin_Type_ID))
            params.Add(New SqlParameter("@Source_Ref_No", Import_Ref_no))
            params.Add(New SqlParameter("@POTransaction_ID", Purchase_Order_Ids))
            params.Add(New SqlParameter("@Rec_Qty", Rec_Quantities))
            params.Add(New SqlParameter("@Item_IDs", Item_Ids))
            params.Add(New SqlParameter("@Item_Descriptions", Item_Descriptions))
            params.Add(New SqlParameter("@Item_SerialNo", item_Serial_no))
            params.Add(New SqlParameter("@DeliveryChallanNo", deliverychallanNo))
            params.Add(New SqlParameter("@InvoiceNo", InvoiceNo))

            If (InvoiceDate = Nothing) Then

                params.Add(New SqlParameter("@InvoiceDate", Nothing))
            Else
                params.Add(New SqlParameter("@InvoiceDate", InvoiceDate))

            End If

            params.Add(New SqlParameter("@Direct_Department_ID", Direct_Department_ID))

            Dim ItemDetail = New SqlParameter("@p_RECEIPT_DETAIL", dtReceiptSourceDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@p_RECEIPT_ATTACHMENT_DETAIL", dtAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured
            params.Add(ItemDetail)
            params.Add(AttachmentDetail)

            RetVal = InsertMasterRecord(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetComConfigValue(ByVal Config_Parameter As String) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Config_Parameter", Config_Parameter))

            RetVal = GetComConfigRecord(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetComConfigRecord(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_GET_COM_CONFIG_VALUE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_RECEIPT_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function OverReceivingValue(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SETUP_VALIDATE_OVER_RECEIVING", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertMasterStoreReturnRecord(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_INSERT_STORE_RETURN_MASTER_DETAIL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            'objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            'objCommand.Parameters.Add("@Serial_No", SqlDbType.NVarChar).Value = SerialNo
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            'objCommand.Parameters.Add("@Cost", SqlDbType.BigInt).Value = Cost
            'objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = FromSiteID
            'objCommand.Parameters.Add("@To_Site_ID", SqlDbType.BigInt).Value = ToSiteID
            objCommand.Parameters.Add("@Nature_ID", SqlDbType.BigInt).Value = NatureID
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@Type", SqlDbType.NVarChar).Value = Type
            'objCommand.Parameters.Add("@Transfer_Item_ID", SqlDbType.VarChar).Value = TransferItemID
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            'objCommand.Parameters.Add("@From_Serial_No", SqlDbType.VarChar).Value = FromSerialNo
            'objCommand.Parameters.Add("@To_Serial_No", SqlDbType.VarChar).Value = ToSerialNo
            objCommand.Parameters.Add("@POBalanceQty", SqlDbType.VarChar).Value = POBalanceQty


            _RetVal = objDataBase.ExecuteNonQuery("sp_receipt_detail_update", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            _RetVal = objDataBase.ExecuteNonQuery("sp_receipt_detail_delete", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateReceiptFinancialSummary(ByVal Receipt_Detail_ID As String, ByVal Unit_Price As Double, ByVal Total_Value As Double, ByVal Tax_Rate As Double, ByVal Fed_Rate As Double, ByVal Handling_Charges As Double) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            'objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            'objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID
            objCommand.Parameters.Add("@ID", SqlDbType.NVarChar).Value = Receipt_Detail_ID
            objCommand.Parameters.Add("@Unit_Price", SqlDbType.Money).Value = Unit_Price
            objCommand.Parameters.Add("@Total_Value", SqlDbType.Money).Value = Total_Value
            objCommand.Parameters.Add("@Tax_Rate", SqlDbType.Money).Value = Tax_Rate
            objCommand.Parameters.Add("@Fed_Rate", SqlDbType.Money).Value = Fed_Rate
            objCommand.Parameters.Add("@Handling_Charges", SqlDbType.Money).Value = Handling_Charges
            _RetVal = objDataBase.ExecuteNonQuery("[sp_receipt_detail_financial_summary_update]", objCommand)
            Return _RetVal
        Catch exs As SqlException
            Return exs.Message.ToString
        Catch ex As Exception
            Return ex.Message.ToString
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectCountRecord(ByVal _TransactionID As String, ByVal _ItemID As String, ByVal _SerialNo As String, ByVal _ID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Dim _SqlWhere As String = Nothing
        Try
            If Not _ID = 0 Then _SqlWhere = " And ID <> '" & _ID & "'"

            tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Receipt_Detail Where Transaction_ID='" & _TransactionID & "'" & _SqlWhere & " And Item_ID = '" & _ItemID & "' And Serial_No='" & _SerialNo & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectReceiptRecord(ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select rd.Item_ID,rd.Serial_No,rd.Quantity,rd.Item_Nature_ID,rd.Status from receipt_detail rd,inventory_setup_item_master im Where rd.Item_ID=im.Item_ID and rd.Transaction_ID ='" & _TransactionID & "' order by im.Name,rd.Serial_No")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    'Public Function SelectCurrentBalanceRecord(ByVal _ItemID As String, ByVal _SerialNo As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("Select CB1.Warehouse_ID, CB1.Item_Nature_ID,CB1.Status_ID  from Current_Balance_Detail1 CBD,Current_Balance CB1 Where CB1.Current_Balance_ID=CBD.Current_Balance_ID And CBD.Serial_No='" & _SerialNo & "' And CBD.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance CB Where CB.Item_ID='" & _ItemID & "' Group By CB.Warehouse_ID, CB.Item_Nature_ID, CB.Status_ID)")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    'Public Function SelectCurrentBalanceNonSerialNoRecord(ByVal _ItemID As String, ByVal _Quantity As Long, ByVal _NatureID As Long, ByVal _OriginID As Long, ByVal _StatusID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Current_Balance CB Where CB.Balance_Quantity >= " & _Quantity & " And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _ItemID & "' And Warehouse_ID=" & _OriginID & " and Item_Nature_ID=" & _NatureID & " and Status_ID='" & _StatusID & "')")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function ValidatePO(ByVal Transaction_ID As String, ByRef ReturnVal As String) As DataTable
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")
            sql.Append("select Transaction_ID,Supplier_ID,CRC_No from dbo.PURCHASE_ORDER_MASTER")
            sql.Append(" Where transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    Return dt ''ReturnVal = dt.Rows(0)("Supplier_ID").ToString
                Else
                    Return dt
                End If
            Else
                Return dt
            End If

        Catch ex As Exception

        End Try
    End Function

    Public Function ValidateMPR(ByVal Transaction_ID As String) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select Transaction_ID from dbo.MATERIAL_PROCUREMENT_REQUEST_MASTER ")
            sql.Append(" Where transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function ValidateAMR(ByVal Transaction_ID As String) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select Transaction_ID from dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER ")
            sql.Append(" Where transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function ValidateInspection(ByVal Transaction_ID As String, ByRef POTransactionID As String, ByRef MPRTransactionID As String) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select PO_Transaction_ID,MPR_Transaction_ID from dbo.INSPECTION_MASTER")
            sql.Append(" Where transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and Is_Active=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    POTransactionID = dt.Rows(0)("PO_Transaction_ID")
                    MPRTransactionID = dt.Rows(0)("MPR_Transaction_ID")
                Else
                    Return False
                End If
            Else
                Return False
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function ItemPriceByIssueRef(ByVal Transaction_ID As String, ByVal Item_ID As String, ByRef ReturnVal As Double) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select TOP 1 UnitPrice from issue_detail  ")
            sql.Append("where transaction_ID='").Append(Transaction_ID).Append("' ")
            sql.Append("and Item_ID='").Append(Item_ID).Append("' ORDER BY UnitPrice DESC")
            dt = objDataBase.QueryTable(sql.ToString)
            ReturnVal = 0
            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    ReturnVal = dt.Rows(0)("UnitPrice")
                Else
                    Return False
                End If
            Else
                Return False
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function SelectAvgPrice(ByVal _TransDate As DateTime, ByVal _ItemID As String, ByVal _WarehouseID As Integer, ByVal _CheckedDate As DateTime) As Double
        Dim dt As New DataTable
        Try

            Dim SQL As String = "select dbo.[GET_AVG_UNIT_PRICE]('" & _ItemID & "','" & _TransDate & "'," & _WarehouseID & ",'" & _CheckedDate & "') as Average_Price"

            dt = objDataBase.QueryTable(SQL)
            Return dt.Rows(0)("Average_Price")
        Catch ex As Exception
            Return 0
        End Try
    End Function

    'Public Function ItemPriceByLastBalance(ByVal Item_ID As String, ByVal Warehouse_ID As Integer, ByVal Nature_ID As Integer, ByVal Status_ID As String, ByRef ReturnVal As Double) As Boolean
    '    Dim dt As DataTable
    '    Try
    '        Dim sql As New StringBuilder("")

    '        sql.Append("select TOP 1 Unit_Price from Current_Balance ")
    '        sql.Append("where Warehouse_ID=").Append(Warehouse_ID).Append(" ")
    '        sql.Append("and Item_ID='").Append(Item_ID).Append("' ")
    '        sql.Append("and Nature_ID=").Append(Nature_ID).Append(" ")
    '        sql.Append("and Status_ID='").Append(Status_ID).Append("' ORDER BY Created_Date DESC")
    '        dt = objDataBase.QueryTable(sql.ToString)
    '        ReturnVal = 0
    '        If Not dt Is Nothing Then
    '            If dt.Rows.Count > 0 Then
    '                ReturnVal = dt.Rows(0)("Unit_Price")
    '            Else
    '                Return False
    '            End If
    '        Else
    '            Return False
    '        End If
    '        Return True
    '    Catch ex As Exception
    '        Return False
    '    End Try
    'End Function

    Public Function SelectExistingCurrentBalanceRecord(ByVal _ItemID As String, ByVal _WarehouseID As Long, ByVal _NatureID As Long, ByVal _StatusID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select CB.Current_Balance_ID, CB.Balance_Quantity, COUNT(CBD.Serial_No) 'Count_Serial_No' from Current_Balance CB Left Outer Join Current_Balance_Detail1 CBD on CB.Current_Balance_ID=CBD.Current_Balance_ID And CB.Item_ID=CBD.Item_ID Where CB.Current_Balance_ID = (Select Max(Current_Balance_ID) from Current_Balance where Item_ID='" & _ItemID & "' and Warehouse_ID=" & _WarehouseID & " and Item_Nature_ID=" & _NatureID & " and Status_ID='" & _StatusID & "') GROUP BY CB.Current_Balance_ID, CB.Balance_Quantity")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectMaxCurrentBalanceRecord(ByVal _ItemID As String, ByVal _WarehouseID As Long, ByVal _NatureID As Long, ByVal _StatusID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select Max(Current_Balance_ID) from Current_Balance where Item_ID='" & _ItemID & "' and Warehouse_ID=" & _WarehouseID & " and Item_Nature_ID=" & _NatureID & " and Status_ID='" & _StatusID & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function ProcessReceipt(ByRef Conn As SqlConnection, ByRef Trans As SqlTransaction, ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Origin_Type As String, ByVal Origin_ID As Int64, ByVal Document_ID As Int64, ByVal Transaction_Date As DateTime, ByVal Property_ID As Integer) As String


        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserProfileInfo.GetProfile.UserName
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            objCommand.Parameters.Add("@Receipt_Date", SqlDbType.DateTime).Value = Transaction_Date
            objCommand.Parameters.Add("@Origin_Type", SqlDbType.NVarChar).Value = Origin_Type
            objCommand.Parameters.Add("@Origin_ID", SqlDbType.NVarChar).Value = Origin_ID
            objCommand.Parameters.Add("@Document_ID", SqlDbType.VarChar).Value = Document_ID
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID

            _RetVal = objDataBase.ExecuteNonQuery("SP_RECEIPT_CHECKED_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateReceiptMaster(ByVal Receipt_Master_ID As Integer) As String

        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Receipt_Master_ID", SqlDbType.BigInt).Value = Receipt_Master_ID
            objCommand.Parameters.Add("@Checked_By", SqlDbType.NVarChar).Value = UserProfileInfo.GetProfile.UserName
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.NVarChar).Value = UserProfileInfo.GetProfile.UserName

            _RetVal = objDataBase.ExecuteNonQuery("SP_RECEIPT_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateReceiptMasterApproved(ByVal Receipt_Master_ID As Integer) As String


        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Receipt_Master_ID", SqlDbType.BigInt).Value = Receipt_Master_ID
            objCommand.Parameters.Add("@Approved_By", SqlDbType.NVarChar).Value = UserProfileInfo.GetProfile.UserName
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.NVarChar).Value = UserProfileInfo.GetProfile.UserName

            _RetVal = objDataBase.ExecuteNonQuery("SP_RECEIPT_MASTER_UPDATE_APPROVED", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try


    End Function

    Public Function ReceiptTemplateByPO(ByVal Purchase_Order_IDs As String, ByVal Ware_House_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Purchase_Order_IDs")
            paramValues.Add(Purchase_Order_IDs)

            param.Add("@Ware_House_ID")
            paramValues.Add(Ware_House_ID)

            rst = objDataBase.FillResultDataSet("[SP_PURCHAE_ORDER_ITEM_DETAIL_bY_RECEIPT]", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function AddStoreReturnItem(ByVal Item_ID As String, ByVal Return_Qty As Decimal, ByVal Unit_Price As Decimal, ByVal dt As DataTable) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)

            param.Add("@Return_Qty")
            paramValues.Add(Return_Qty)

            param.Add("@Unit_Price")
            paramValues.Add(Unit_Price)

            rst = objDataBase.FillResultDataSet("SP_ADD_ITEM_STORE_RETURN", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ReceiptTemplateByAMR(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_RECEIPT_TEMPLATE_BY_AMR]", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ReceiptTemplateByMPR(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_RECEIPT_TEMPLATE_BY_MPR]", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ReceiptTemplateByISSUE(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_RECEIPT_TEMPLATE_BY_ISSUE]", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ReceiptTemplateByInspection(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_RECEIPT_TEMPLATE_BY_INSPECTION]", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ReceiptFinancialSummary(ByVal Transaction_ID As String) As DataTable
        Dim dt As DataTable
        Try

            Dim sql As New StringBuilder("")
            sql.Append("WITH Data AS (")
            sql.Append("select ID, RD.transaction_ID,RD.Item_ID,IM.Name,RD.Quantity Receive_Quantity, Unit_Price, Total_Value, Tax_Rate, Fed_Rate,handling_Charges, IM.Measurement_Type, RD.Description from receipt_detail RD  ")
            sql.Append("JOIN inventory_setup_item_master IM on RD.Item_ID=IM.Item_ID ")
            sql.Append("and RD.transaction_id='").Append(Transaction_ID).Append("' ")
            'sql.Append("group by RD.transaction_ID,RD.Item_ID,IM.Name ")
            sql.Append(")select ROW_NUMBER() OVER(ORDER BY Item_ID) as SNO,D.*, Unit_Price,Total_Value, Tax_Rate, Fed_Rate,handling_Charges, Measurement_Type, Handling_Charges FROM DATA D Order by Item_ID")

            'sql.Append("WITH Data AS (")
            'sql.Append("select RD.transaction_ID,RD.Item_ID,IM.Name,Sum(RD.Quantity)Receive_Quantity from receipt_detail RD  ")
            'sql.Append("JOIN inventory_setup_item_master IM on RD.Item_ID=IM.Item_ID ")
            'sql.Append("and RD.transaction_id='").Append(Transaction_ID).Append("' ")
            'sql.Append("group by RD.transaction_ID,RD.Item_ID,IM.Name ")
            'sql.Append(")select ROW_NUMBER() OVER(ORDER BY Item_ID) as SNO,D.*,convert(money,0)as Unit_Price,convert(money,0)as Tax_Rate,convert(money,0)as FED_Rate FROM DATA D Order by Item_ID")
            dt = objDataBase.QueryTable(sql.ToString)
            Return dt
        Catch exs As SqlException
            Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
        End Try

    End Function

    Public Function ReceiptPayments(ByVal Transaction_ID As String) As DataTable
        Dim dt As DataTable
        Try

            Dim sql As New StringBuilder("")
            sql.Append("Select ")
            sql.Append("rpm.Transaction_Id, ")
            sql.Append("rpd.Invoice_No, ")
            sql.Append("rpm.Voucher_No, ")
            sql.Append("rpm.Voucher_Date, ")
            sql.Append("rpm.Cheque_No, ")
            sql.Append("setm.Expense_Type_Name, ")
            sql.Append("rpd.Payment_Amount, ")
            sql.Append("rpd.Advance_Amount ")
            sql.Append("from Receipt_Payment_Detail rpd ")
            sql.Append("INNER JOIN Receipt_Payment_Master rpm ON rpd.Receipt_Payment_Id = rpm.Receipt_Payment_id ")
            sql.Append("INNER JOIN Setup_Expense_Type_Master setm ON rpd.Expense_Type_Id = setm.Expense_Type_Id ")
            sql.Append("INNER JOIN Receipt_Master rm ON rm.DocumentTr_Id = rpd.DocumentTr_Id ")
            sql.Append("Where rm.Transaction_Id='").Append(Transaction_ID).Append("' ")
            sql.Append("AND rpm.Is_Active=1")

            'sql.Append("WITH Data AS (")
            'sql.Append("select RD.transaction_ID,RD.Item_ID,IM.Name,Sum(RD.Quantity)Receive_Quantity from receipt_detail RD  ")
            'sql.Append("JOIN inventory_setup_item_master IM on RD.Item_ID=IM.Item_ID ")
            'sql.Append("and RD.transaction_id='").Append(Transaction_ID).Append("' ")
            'sql.Append("group by RD.transaction_ID,RD.Item_ID,IM.Name ")
            'sql.Append(")select ROW_NUMBER() OVER(ORDER BY Item_ID) as SNO,D.*,convert(money,0)as Unit_Price,convert(money,0)as Tax_Rate,convert(money,0)as FED_Rate FROM DATA D Order by Item_ID")
            dt = objDataBase.QueryTable(sql.ToString)
            Return dt
        Catch exs As SqlException
            Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
        End Try

    End Function

    Public Function ValidateReceipt(ByVal Transaction_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Nature_ID As String, ByVal Status_ID As Char, ByVal Quantity As Double, ByVal Transaction_Date As DateTime, ByVal Origin_Type As String, ByVal Origin_ID As Int64, ByVal Document_ID As Int64, ByVal Warehouse_ID As Int64) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            param.Add("Item_ID")
            param.Add("Serial_No")
            param.Add("Nature_ID")
            param.Add("Status_ID")
            param.Add("Quantity")
            param.Add("Transaction_Date")
            param.Add("Origin_Type")
            param.Add("Origin_ID")
            param.Add("Document_ID")
            param.Add("Warehouse_ID")

            paramValues.Add(Transaction_ID)
            paramValues.Add(Item_ID)
            paramValues.Add(Serial_No)
            paramValues.Add(Nature_ID)
            paramValues.Add(Status_ID)
            paramValues.Add(Quantity)
            paramValues.Add(Transaction_Date)
            paramValues.Add(Origin_Type)
            paramValues.Add(Origin_ID)
            paramValues.Add(Document_ID)
            paramValues.Add(Warehouse_ID)

            rst = objDataBase.FillResultDataSet("SP_RECEIPT_Validation", param, paramValues)
            Return rst
        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateAveragePrice(ByVal _TransactionID As String, ByVal _TransDate As DateTime, ByVal _WarehouseID As Integer, ByVal _CheckedDate As DateTime) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = _TransactionID
            objCommand.Parameters.Add("@Trans_Date", SqlDbType.DateTime).Value = _TransDate
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = _WarehouseID
            objCommand.Parameters.Add("@Checked_Date", SqlDbType.DateTime).Value = _CheckedDate
            _RetVal = objDataBase.ExecuteNonQuery("SP_ISSUE_AVG_PRICE_UPDATE", objCommand)

            Return _RetVal

        Catch exs As SqlException
            Return exs.Message.ToString
        Catch ex As Exception
            Return ex.Message.ToString
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdatePriceFromIssue(ByVal RecTransactionID As String, ByVal IssTransactionID As String) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@RecTransaction_ID", SqlDbType.NVarChar).Value = RecTransactionID
            objCommand.Parameters.Add("@IssTransaction_ID", SqlDbType.NVarChar).Value = IssTransactionID
            _RetVal = objDataBase.ExecuteNonQuery("SP_RECEIPT_PRICE_UPDATE_FROM_ISSUE", objCommand)

            Return _RetVal

        Catch exs As SqlException
            Return exs.Message.ToString
        Catch ex As Exception
            Return ex.Message.ToString
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function GetReport(ByVal From_Transaction_ID As String, ByVal To_Transaction_ID As String, ByVal RRType As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Try
    '        param.Add("From_Transaction_ID")
    '        param.Add("To_Transaction_ID")
    '        param.Add("RRType")
    '        paramValues.Add(From_Transaction_ID)
    '        paramValues.Add(To_Transaction_ID)
    '        paramValues.Add(RRType)
    '        rst = objDataBase.FillResultDataSet("SP_RECEIPT_MASTER_GET_REPORT", param, paramValues)
    '        Return rst
    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function GetReport(ByVal RssTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            ''param.Add("From_Transaction_ID")
            ''param.Add("To_Transaction_ID")
            param.Add("@Transaction_ID")
            ''paramValues.Add(From_Transaction_ID)
            ''paramValues.Add(To_Transaction_ID)
            paramValues.Add(RssTransactionID)
            rst = objDataBase.FillResultDataSet("SP_RECEIPT_MASTER_GET_REPORT", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Item_ID")
            paramValues.Add(ItemID)
            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_DATA", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function getFinancialDate() As DataSet
        Dim _ds As DataSet
        Try

            _ds = objDataBase.FillDataSet("SP_FINANCIAL_YEAR_MASTER_GET")
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetDocumentID(ByVal DocID As Integer) As DataTable
        Dim _dt As DataTable
        Try

            Dim sql As New StringBuilder("")

            sql.Append("select dbo.GET_INVENTORY_TRANSACTION_DOCUMENT_ID('" & DocID & "')   ")
            'sql.Append("JOIN inventory_setup_item_master IM on RD.Item_ID=IM.Item_ID ")
            'sql.Append("and RD.transaction_id='").Append(Transaction_ID).Append("' ")
            ''sql.Append("group by RD.transaction_ID,RD.Item_ID,IM.Name ")
            'sql.Append(")select ROW_NUMBER() OVER(ORDER BY Item_ID) as SNO,D.*, Unit_Price,Total_Value, Tax_Rate, Fed_Rate,handling_Charges, Measurement_Type, Handling_Charges FROM DATA D Order by Item_ID")


            ''_dt = objDataBase.QueryTable("GET_INVENTORY_TRANSACTION_DOCUMENT_ID('" & DocID & "')")
            _dt = objDataBase.QueryTable(sql.ToString())


            Return _dt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetTransactionDateMax(ByVal WareHouse_ID As Integer) As DataTable
        Dim _myDt As New DataTable
        Try

            '_myDt = objDataBase.QueryTable("Select MAX(Receipt_Date) from Receipt_Master Where Is_Active = 1 and Warehouse_ID '" & WareHouse_ID & "'")
            _myDt = objDataBase.QueryTable("Select MAX(Receipt_Date) from Receipt_Master Where Is_Active = 1 AND Warehouse_ID = '" & WareHouse_ID & "' ")
            Return _myDt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetTransactionDate(ByVal _TransDate As DateTime, ByVal WareHouse_ID As Integer) As DataTable
        Dim _myDt As New DataTable
        Try

            _myDt = objDataBase.QueryTable("SELECT LastReceiptDate = (Select max(Receipt_Date) From Receipt_MASTER Where Is_Active=1 and Receipt_Date < '" & _TransDate & "' and Warehouse_ID = '" & WareHouse_ID & "' ) ,NextReceiptDate = (Select min(Receipt_Date) From Receipt_MASTER Where Is_Active=1 and Receipt_Date > '" & _TransDate & "' and Warehouse_ID ='" & WareHouse_ID & "' )")

            Return _myDt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function MONTHCHECKBYUSERDETAIL(ByVal BalanceDate As DateTime, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Date")
            paramValues.Add(BalanceDate)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            rst = objDataBase.FillResultDataSet("SP_MONTH_CHECK_BY_USER_DETAIL", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function OverReceiving1(ByVal POTransaction_ID As String, ByVal Property_ID As Integer, ByVal Detail As DataTable) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@PO_Transaction_ID", POTransaction_ID))
            params.Add(New SqlParameter("@Branchid", Property_ID))


            Dim ItemDetail = New SqlParameter("@ReceiptDetail", Detail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            params.Add(ItemDetail)


            RetVal = OverReceivingValue(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function OverReceiving(ByVal POTransaction_ID As String, ByVal Property_ID As Integer, ByVal Detail As DataTable) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@PO_Transaction_ID")
            paramValues.Add(POTransaction_ID)
            param.Add("@Branchid")
            paramValues.Add(Property_ID)
            Dim ItemDetail = New SqlParameter("@ReceiptDetail", Detail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            param.Add(ItemDetail)
            paramValues.Add(Detail)
            paramValues.Add("@ReceiptDetail")
            rst = objDataBase.FillResultDataSet("SETUP_VALIDATE_OVER_RECEIVING", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function CHECKISSUENOTEDATE(ByVal IssueNoteID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@IssueNoteID")
            paramValues.Add(IssueNoteID)
            rst = objDataBase.FillResultDataSet("SP_GET_ISSUE_NOTE_DATE", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
   
    Public Function CHECKCLOSINGSTORESTATUS(ByVal BalanceDate As DateTime, ByVal Warehouse_id As Integer, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@BalanceDate")
            paramValues.Add(BalanceDate)
            param.Add("@Warehouse_id")
            paramValues.Add(Warehouse_id)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            rst = objDataBase.FillResultDataSet("SP_CHECK_CLOSING_STORE_STATUS", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
     
    Private Function GetReceiptSourceDetailParams(ByVal ReceiptTransactionID As String, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Transaction_ID", ReceiptTransactionID))
        params.Add(New SqlParameter("@IR_ID", dr("IR_ID")))
        params.Add(New SqlParameter("@AMR_ID", dr("PR_ID")))
        params.Add(New SqlParameter("@MPR_ID", dr("MPR_ID")))
        params.Add(New SqlParameter("@PO_ID", dr("PO_ID")))

        Return params
    End Function

    Public Function InsertReceiptSourceDetailRecords(ByVal con As SqlConnection, ByVal dtReceiptSourceDetail As DataTable, ByVal ReceiptTransactionID As String) As Result
        Dim rst2 As New Result
        Dim detailParams As ArrayList
        Dim dr As DataRow
        Try
            rst2.IsSuccessful = True
            rst2 = objTransaction.DeleteReceiptSourceDetail(ReceiptTransactionID, con)

            If Not rst2.IsSuccessful Then
                ' trans.Rollback()
                ''con.Close()
                Return rst2
                Exit Function
            End If

            For Each dr In dtReceiptSourceDetail.Rows
                If Not dr(0) Is System.DBNull.Value Then
                    detailParams = Me.GetReceiptSourceDetailParams(ReceiptTransactionID, dr)
                    rst2 = objTransaction.InsertReceiptSourceDetailRecord(detailParams, con)

                    If Not rst2.IsSuccessful Then
                        '        trans.Rollback()
                        '' con.Close()
                        Return rst2
                        Exit Function
                    End If
                End If
            Next

            Return rst2

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        End Try

    End Function

    Public Function GetReceiptSourceDetailData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_RECEIPT_SOURCE_DETAIL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetProjectOrderTransactionIDListData(ByVal _prefix As String, ByVal _UserID As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try

            param.Add("@Prefix")
            paramValues.Add(_prefix)
            param.Add("@UserID")
            paramValues.Add(_UserID)

            ''objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            _ds = objDataBase.FillDataSet("SP_GET_Purchase_Order_Transaction_ID_List", param, paramValues)

            Return _ds.Tables(0).DataSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetPOIDListforIssue(ByVal _prefix As String, ByVal _UserID As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try

            param.Add("@Prefix")
            paramValues.Add(_prefix)
            param.Add("@UserID")
            paramValues.Add(_UserID)


            ''objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            _ds = objDataBase.FillDataSet("SP_ISSUE_GET_PO_LIST", param, paramValues)

            Return _ds.Tables(0).DataSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetSupplierIDByPOTransactionID(ByVal _POTransID As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try

            param.Add("@POTransID")
            paramValues.Add(_POTransID)

            ''objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            _ds = objDataBase.FillDataSet("SP_GET_Supplier_ID_By_PO_Transaction_ID", param, paramValues)

            Return _ds.Tables(0).DataSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function InsertSysActRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTO As Integer, ByVal sentComments As String, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@User_ID", userID))
        data.Add(New SqlParameter("@Transaction_ID", transactionID))
        data.Add(New SqlParameter("@Form_ID", formID))
        data.Add(New SqlParameter("@Activity_Type_ID", activityType))
        data.Add(New SqlParameter("@Sent_To", sentTO))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))
        data.Add(New SqlParameter("@Activity_Date", DateTime.Now))
        data.Add(New SqlParameter("@Send_Date", DateTime.Now))
        data.Add(New SqlParameter("@RoutingReason", RoutingReason))
        data.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))

        Return InsertSysActRecord(data)

    End Function

    Public Function InsertSysActRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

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

    Public Function UpdateCancelReceiptLastApproval(ByVal TransactionID As String, ByVal ModifiedBy As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = ModifiedBy
            objCommand.Parameters.Add("@TransactionID", SqlDbType.VarChar).Value = TransactionID

            rst = objDataBase.ExecuteScalar("SP_RECEIPT_UPDATE_CANCEL_LAST_APPROVAL", objCommand, False)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function


    'Public Function VerifyReceiptSourceRefTransactionID(ByVal _MPRTransactionID As String, ByVal _IRTransactionID As String, ByVal _POTransactionID As String) As DataSet
    '    ''Dim rst As New Result
    '    ''Dim objCommand As New SqlCommand
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try
    '        param.Add("@MPRSourceRefID")
    '        paramValues.Add(_MPRTransactionID)

    '        param.Add("@POSourceRefID")
    '        paramValues.Add(_POTransactionID)

    '        param.Add("@IRSourceRefID")
    '        paramValues.Add(_IRTransactionID)

    '        _ds = objDataBase.FillDataSet("SP_RECEIPT_VERIFY_SOURCE_REF_TRANSACION_ID", param, paramValues)

    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    'Public Function GetProjectOrderTransactionIDListData(ByVal _prefix As String) As DataSet
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try

    '        param.Add("@Prefix")
    '        paramValues.Add(_prefix)

    '        ''objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
    '        _ds = objDataBase.FillDataSet("SP_GET_Project_Order_Transaction_ID_List", param, paramValues)

    '        Return _ds.Tables(0).DataSet

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst.ResultSet

    '    End Try

    'End Function

    Public Function GetPOReceiptItemQty(ByVal _POTransID As String, ByVal _ItemID As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try

            param.Add("@POTransID")
            paramValues.Add(_POTransID)
            param.Add("@Item_ID")
            paramValues.Add(_ItemID)

            ''objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _prefix
            _ds = objDataBase.FillDataSet("SP_GET_Item_Total_PO_Qty_Received", param, paramValues)


            Return _ds

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function




    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            'objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = Company_Name
            param.Add("@Company_Name")
            paramValues.Add(Company_Name)
            rst = objDataBase.FillResultDataSet("SP_COMPANY_PROFILE_GET", param, paramValues)
            'rst = objDataBase.FillResultDataSet("SP_COMPANY_PROFILE_GET", objCommand)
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
            rst = objDataBase.FillResultDataSet("SP_SUPPLIER_PROFILE_GET", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = FormID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID
            objCommand.Parameters.Add("@Sent_By_ID", SqlDbType.BigInt).Value = Sent_By_ID
            objCommand.Parameters.Add("@Sent_By_Email", SqlDbType.VarChar).Value = Email
            objCommand.Parameters.Add("@Sent_By_Type", SqlDbType.VarChar).Value = Sent_By_Type
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = Sent_To_Type
            _RetVal = objDataBase.ExecuteNonQuery("SP_SYSTEM_EMAIL_ROUTING_LOGS_INSERT", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetOrginData(ByVal _OriginTypeID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Type_ID", SqlDbType.VarChar).Value = _OriginTypeID
            rst = objDataBase.FillDataSet("SP_MASTER_PROFILE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try
    End Function

    Public Function GetIssueRequestListStartupData(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_ISSUE_REQUEST_LIST_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetIssueNoteListStartupData(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_ISSUE_NOTE_LIST_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPurchaseReturnListStartupData(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_PURCHASE_RETURN_LIST_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetTaxValuesData(ByVal Branchid As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Branchid", SqlDbType.VarChar).Value = Branchid
            rst = objDataBase.FillDataSet("SP_GET_TAX_MAPPING_RECEIPT_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetReceiptListStartupData(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_RECEIPT_LIST_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetIssueNoteReport(ByVal Property_ID As String, ByVal Issue_Note_ID As String, ByVal Required_For As String, ByVal Serial_No As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Issue_Request_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal StartRecord As Integer, ByVal ShowItems As Integer, ByVal IssueTo As String, ByVal Segment As String, ByVal Stock As String, ByVal ExpType As String, ByVal post As String, ByVal Status As String, ByVal MajorGroupCategory As String, ByVal IDsPost As String, ByVal ByMajorGroup As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Note_ID", SqlDbType.VarChar).Value = Issue_Note_ID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = IssueTo
            objCommand.Parameters.Add("@Issue_To_Depart", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            'objCommand.Parameters.Add("@Checked", SqlDbType.VarChar).Value = Checked
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            objCommand.Parameters.Add("@IDsPost", SqlDbType.VarChar).Value = IDsPost
            objCommand.Parameters.Add("@ByMajorGroup", SqlDbType.Bit).Value = ByMajorGroup
            rst = objDataBase.FillDataSet("SP_GET_REPORT_ISSUE_NOTE_LIST", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPurchaseReturnReport(ByVal Property_ID As String, ByVal Issue_Note_ID As String, ByVal Required_For As String, ByVal Serial_No As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Issue_Request_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal StartRecord As Integer, ByVal ShowItems As Integer, ByVal IssueTo As String, ByVal Segment As String, ByVal Stock As String, ByVal ExpType As String, ByVal post As String, ByVal Status As String, ByVal MajorGroupCategory As String, ByVal IDsPost As String, ByVal ByMajorGroup As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Note_ID", SqlDbType.VarChar).Value = Issue_Note_ID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = IssueTo
            objCommand.Parameters.Add("@Issue_To_Depart", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            'objCommand.Parameters.Add("@Checked", SqlDbType.VarChar).Value = Checked
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            objCommand.Parameters.Add("@IDsPost", SqlDbType.VarChar).Value = IDsPost
            objCommand.Parameters.Add("@ByMajorGroup", SqlDbType.Bit).Value = ByMajorGroup
            rst = objDataBase.FillDataSet("SP_GET_REPORT_PURCHASE_RETURN_LIST", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    

    Public Function GetIssueNoteReportExcel(ByVal Property_ID As String, ByVal Issue_Note_ID As String, ByVal Required_For As String, ByVal Serial_No As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Issue_Request_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal ShowItems As Integer, ByVal IssueTo As String, ByVal Segment As String, ByVal Stock As String, ByVal ExpType As String, ByVal post As String, ByVal Status As String, ByVal MajorGroupCategory As String, ByVal IDsPost As String, ByVal ByMajorGroup As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Note_ID", SqlDbType.VarChar).Value = Issue_Note_ID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = IssueTo
            objCommand.Parameters.Add("@Issue_To_Depart", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            'objCommand.Parameters.Add("@Checked", SqlDbType.VarChar).Value = Checked
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            objCommand.Parameters.Add("@IDsPost", SqlDbType.VarChar).Value = IDsPost
            objCommand.Parameters.Add("@ByMajorGroup", SqlDbType.Bit).Value = ByMajorGroup
            rst = objDataBase.FillDataSet("SP_GET_REPORT_ISSUE_NOTE_LIST_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetPurchaseReturnReportExcel(ByVal Property_ID As String, ByVal Issue_Note_ID As String, ByVal Required_For As String, ByVal Serial_No As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Issue_Request_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal ShowItems As Integer, ByVal IssueTo As String, ByVal Segment As String, ByVal Stock As String, ByVal ExpType As String, ByVal post As String, ByVal Status As String, ByVal MajorGroupCategory As String, ByVal IDsPost As String, ByVal ByMajorGroup As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Note_ID", SqlDbType.VarChar).Value = Issue_Note_ID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_To", SqlDbType.VarChar).Value = IssueTo
            objCommand.Parameters.Add("@Issue_To_Depart", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            'objCommand.Parameters.Add("@Checked", SqlDbType.VarChar).Value = Checked
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            objCommand.Parameters.Add("@IDsPost", SqlDbType.VarChar).Value = IDsPost
            objCommand.Parameters.Add("@ByMajorGroup", SqlDbType.Bit).Value = ByMajorGroup
            rst = objDataBase.FillDataSet("SP_GET_REPORT_PURCHASE_RETURN_LIST_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetIssueRequestReport(ByVal Property_ID As String, ByVal Issue_Request_ID As String, ByVal Request_For_Department As String, ByVal Required_For As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal ShowItems As Integer, ByVal Closed As String, ByVal Pending_Action As String, ByVal Segment As String, ByVal Status As String, ByVal Stock As String, ByVal ExpType As String, ByVal MajorGroupCategory As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Request_By_Depart", SqlDbType.VarChar).Value = Request_For_Department
            objCommand.Parameters.Add("@Required_For", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@LastApproved", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@Closed", SqlDbType.VarChar).Value = Closed
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            rst = objDataBase.FillDataSet("SP_GET_REPORT_ISSUE_REQUEST_LIST", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetIssueRequestReportExcel(ByVal Property_ID As String, ByVal Issue_Request_ID As String, ByVal Request_For_Department As String, ByVal Required_For As String, ByVal Store_ID As String, ByVal Category_ID As String, ByVal Item_ID As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal ShowItems As Integer, ByVal Closed As String, ByVal Pending_Action As String, ByVal Segment As String, ByVal Status As String, ByVal Stock As String, ByVal ExpType As String, ByVal MajorGroupCategory As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.VarChar).Value = Issue_Request_ID
            objCommand.Parameters.Add("@Request_By_Depart", SqlDbType.VarChar).Value = Request_For_Department
            objCommand.Parameters.Add("@Required_For", SqlDbType.VarChar).Value = Required_For
            objCommand.Parameters.Add("@Store", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_ID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@LastApproved", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Meal_Period", SqlDbType.VarChar).Value = Segment
            objCommand.Parameters.Add("@Closed", SqlDbType.VarChar).Value = Closed
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.VarChar).Value = MajorGroupCategory
            rst = objDataBase.FillDataSet("SP_GET_REPORT_ISSUE_REQUEST_LIST_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetReceiptReport(ByVal Property_ID As String, ByVal Receipt_ID As String, ByVal Receipt_Type As String, ByVal Inv_Generated As String, ByVal Store_ID As String, ByVal Origin_Type_ID As String, ByVal Origin As String, ByVal Purchase_Order_ID As String, ByVal Root_Category_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal Pending_Action As String, ByVal StartRecord As Integer, ByVal ShowItems As Integer, ByVal Stock As String, ByVal ExpType As String, ByVal DeliveryStatus As String, ByVal post As String, ByVal Status As String, ByVal IDsPosted As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.VarChar).Value = Receipt_ID
            objCommand.Parameters.Add("@Receipt_Type", SqlDbType.VarChar).Value = Receipt_Type
            objCommand.Parameters.Add("@Inv_Generated", SqlDbType.NVarChar).Value = Inv_Generated
            objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Origin_Type_ID", SqlDbType.VarChar).Value = Origin_Type_ID
            objCommand.Parameters.Add("@Origin", SqlDbType.VarChar).Value = Origin
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.VarChar).Value = Purchase_Order_ID
            objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.VarChar).Value = Root_Category_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Last_Approved_ID", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Delivery_Status", SqlDbType.VarChar).Value = DeliveryStatus
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@IDsPosted", SqlDbType.NVarChar).Value = IDsPosted
            rst = objDataBase.FillDataSet("SP_GET_REPORT_RECEIPT_LIST", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetStoreReturnReport(ByVal Property_ID As String, ByVal Receipt_ID As String, ByVal Receipt_Type As String, ByVal Inv_Generated As String, ByVal Store_ID As String, ByVal Origin_Type_ID As String, ByVal Origin As String, ByVal Purchase_Order_ID As String, ByVal Root_Category_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal Pending_Action As String, ByVal StartRecord As Integer, ByVal ShowItems As Integer, ByVal Stock As String, ByVal ExpType As String, ByVal DeliveryStatus As String, ByVal post As String, ByVal Status As String, ByVal IDsPosted As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.VarChar).Value = Receipt_ID
            objCommand.Parameters.Add("@Receipt_Type", SqlDbType.VarChar).Value = Receipt_Type
            objCommand.Parameters.Add("@Inv_Generated", SqlDbType.NVarChar).Value = Inv_Generated
            objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Origin_Type_ID", SqlDbType.VarChar).Value = Origin_Type_ID
            objCommand.Parameters.Add("@Origin", SqlDbType.VarChar).Value = Origin
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.VarChar).Value = Purchase_Order_ID
            objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.VarChar).Value = Root_Category_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Last_Approved_ID", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Delivery_Status", SqlDbType.VarChar).Value = DeliveryStatus
            objCommand.Parameters.Add("@Post", SqlDbType.VarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@IDsPosted", SqlDbType.NVarChar).Value = IDsPosted
            rst = objDataBase.FillDataSet("SP_GET_REPORT_STORE_RETURN_LIST", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetReceiptReportExcel(ByVal Property_ID As String, ByVal Receipt_ID As String, ByVal Receipt_Type As String, ByVal Inv_Generated As String, ByVal Store_ID As String, ByVal Origin_Type_ID As String, ByVal Origin As String, ByVal Purchase_Order_ID As String, ByVal Root_Category_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal Pending_Action As String, ByVal ShowItems As Integer, ByVal Stock As String, ByVal ExpType As String, ByVal Delivery_Status As String, ByVal post As String, ByVal Status As String, ByVal IDsPosted As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.VarChar).Value = Receipt_ID
            objCommand.Parameters.Add("@Receipt_Type", SqlDbType.VarChar).Value = Receipt_Type
            objCommand.Parameters.Add("@Inv_Generated", SqlDbType.NVarChar).Value = Inv_Generated
            objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Origin_Type_ID", SqlDbType.VarChar).Value = Origin_Type_ID
            objCommand.Parameters.Add("@Origin", SqlDbType.VarChar).Value = Origin
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.VarChar).Value = Purchase_Order_ID
            objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.VarChar).Value = Root_Category_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Last_Approved_ID", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Delivery_Status", SqlDbType.NVarChar).Value = Delivery_Status
            objCommand.Parameters.Add("@Post", SqlDbType.NVarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@IDsPosted", SqlDbType.NVarChar).Value = IDsPosted
            rst = objDataBase.FillDataSet("SP_GET_REPORT_RECEIPT_LIST_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetStoreReturnReportExcel(ByVal Property_ID As String, ByVal Receipt_ID As String, ByVal Receipt_Type As String, ByVal Inv_Generated As String, ByVal Store_ID As String, ByVal Origin_Type_ID As String, ByVal Origin As String, ByVal Purchase_Order_ID As String, ByVal Root_Category_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Last_Approved_ID As String, ByVal Start_Date As String, ByVal End_Date As String, ByVal Pending_Action As String, ByVal ShowItems As Integer, ByVal Stock As String, ByVal ExpType As String, ByVal Delivery_Status As String, ByVal post As String, ByVal Status As String, ByVal IDsPosted As String) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            objCommand.Parameters.Add("@Receipt_ID", SqlDbType.VarChar).Value = Receipt_ID
            objCommand.Parameters.Add("@Receipt_Type", SqlDbType.VarChar).Value = Receipt_Type
            objCommand.Parameters.Add("@Inv_Generated", SqlDbType.NVarChar).Value = Inv_Generated
            objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = Store_ID
            objCommand.Parameters.Add("@Origin_Type_ID", SqlDbType.VarChar).Value = Origin_Type_ID
            objCommand.Parameters.Add("@Origin", SqlDbType.VarChar).Value = Origin
            objCommand.Parameters.Add("@Purchase_Order_ID", SqlDbType.VarChar).Value = Purchase_Order_ID
            objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.VarChar).Value = Root_Category_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = Serial_No
            objCommand.Parameters.Add("@Last_Approved_ID", SqlDbType.VarChar).Value = Last_Approved_ID
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = Start_Date
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = End_Date
            objCommand.Parameters.Add("@Pending_Action", SqlDbType.NVarChar).Value = Pending_Action
            objCommand.Parameters.Add("@ShowItems", SqlDbType.Bit).Value = ShowItems
            objCommand.Parameters.Add("@Stock", SqlDbType.VarChar).Value = Stock
            objCommand.Parameters.Add("@ExpType", SqlDbType.VarChar).Value = ExpType
            objCommand.Parameters.Add("@Delivery_Status", SqlDbType.NVarChar).Value = Delivery_Status
            objCommand.Parameters.Add("@Post", SqlDbType.NVarChar).Value = post
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@IDsPosted", SqlDbType.NVarChar).Value = IDsPosted
            rst = objDataBase.FillDataSet("SP_GET_REPORT_STORE_RETURN_LIST_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim rst As Result
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type, Comments)
        Return rst
    End Function

    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to
            objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor

            rst = objDataBase.FillDataSet("SP_IR_GET_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetReceiptList(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_RECEIPT_GET_LIST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function StoreReturnList(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_PURCHASE_RETURN_GET_LIST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function
    Public Function GetReceiptAutoBind(ByVal Branch_ID As Integer, ByVal Origintype As String, ByVal CompanyID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Origin_Type", SqlDbType.NVarChar).Value = Origintype
            objCommand.Parameters.Add("@p_Company_ID", SqlDbType.Int).Value = CompanyID
            rst = objDataBase.FillDataSet("SP_RECEIPT_GET_ALL_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function



#End Region

#Region "Stock On Hand Report"

    Public Function GetStockOnHandStartUp(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Userid", SqlDbType.NVarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_STOCK_DETAILS_MASTER_STARTUP_DATA_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GetStockOnHand(ByVal fromDate As String, ByVal toDate As String, ByVal warehouesID As String, ByVal isStockItem As String, ByVal startIndex As Integer, ByVal CategoryID As String, ByVal ItemID As String, ByVal ExpType As String, ByVal Property_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = fromDate
            objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = toDate
            objCommand.Parameters.Add("@WareHouse_ID", SqlDbType.NVarChar).Value = warehouesID
            objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = CategoryID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@Stock_Item", SqlDbType.NVarChar).Value = isStockItem
            objCommand.Parameters.Add("@Exp_Type", SqlDbType.NVarChar).Value = ExpType
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = startIndex
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_GET_DATA_STOCK_ON_HAND_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetStockOnHandExcel(ByVal fromDate As String, ByVal toDate As String, ByVal warehouesID As String, ByVal isStockItem As String, ByVal CategoryID As String, ByVal ItemID As String, ByVal ExpType As String, ByVal Property_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate
            objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate
            objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = CategoryID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@WareHouse_ID", SqlDbType.NVarChar).Value = warehouesID
            objCommand.Parameters.Add("@Stock_Item", SqlDbType.NVarChar).Value = isStockItem
            objCommand.Parameters.Add("@Exp_Type", SqlDbType.NVarChar).Value = ExpType
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_GET_DATA_STOCK_ON_HAND_EXCEL_REPORT", objCommand)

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
#Region "Inventory Monthly Closing"

    Public Function MonthlyClosingStartupData(ByVal UserName As String) As Result
        Dim rst As New Result
         Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName
           
            rst = objDataBase.FillDataSet("SP_MONTHLY_CLOSING_INVENTORY_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertMonthlyClosingRecord(ByVal Warehouse_ID As Integer, ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Closing_By_ID As Integer) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Warehouse_id", Warehouse_ID))
            params.Add(New SqlParameter("@BalanceDate", BalanceDate))
            params.Add(New SqlParameter("@Property_ID", Property_ID))
            params.Add(New SqlParameter("@Closing_By_ID", Closing_By_ID))


            RetVal = InsertMonthlyClosingMasterRecord(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertCLosingBalanceintoTable(ByVal Warehouse_ID As Integer, ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Closing_By_ID As Integer, ByVal Is_Closed As Boolean) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Warehouse_id", Warehouse_ID))
            params.Add(New SqlParameter("@BalanceDate", BalanceDate))
            params.Add(New SqlParameter("@Property_ID", Property_ID))
            params.Add(New SqlParameter("@Created_by_ID", Closing_By_ID))
            params.Add(New SqlParameter("@Is_Closed", Is_Closed))

            RetVal = InsertCLosingBalanceintoTable(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertMonthlyClosingMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function InsertCLosingBalanceintoTable(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("INSERT_MONTHLY_STOCK_CLOSING_BALANCE_DETAIL_BY_PROPERTY", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function ClosingGrid(ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Warehouse_id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BalanceDate", SqlDbType.DateTime).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Warehouse_id", SqlDbType.Int).Value = Warehouse_id
            rst = objDataBase.FillDataSet("SP_CHECK_RN_IN_CHECKED_BY_CHECKING", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function ClosingGridExcel(ByVal BalanceDate As String, ByVal Property_ID As Integer, ByVal Warehouse_id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BalanceDate", SqlDbType.VarChar).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Warehouse_id", SqlDbType.Int).Value = Warehouse_id
            rst = objDataBase.FillDataSet("SP_CHECK_RN_IN_CHECKED_BY_CHECKING_EXCEL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
#End Region
End Class
