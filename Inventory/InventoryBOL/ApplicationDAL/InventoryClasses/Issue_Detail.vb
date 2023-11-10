Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports System.Web
Imports Modules.Common
Imports System.Text

Public Class Issue_Detail

#Region " Declaration "
    Private _ID As Long
    Private _TransactionID As String
    Private _ReceiptRef As String
    Private _MRRRef As String
    Private _DocumentTRID As String
    Private _PHFRef As String
    Private _IssueDate As Date
    Private _DocumentID As Integer
    Private _IssueType As String
    Private _IssueID As Integer
    Private _WarehouseID As Integer
    Private _PurposeID As Integer
    Private _SectionID As Integer
    Private _ServiceID As Integer
    Private _PHLinkDetailID As Integer
    Private _SentTo As String
    Private _SentBy As String
    Private _SendingReason As String
    Private _MakeID As String
    Private _MakeDate As Date
    Private _EditID As String
    Private _EditDate As Date
    Private _ReceivedID As String
    Private _ReceivedDate As Date
    Private _JobCode As String
    Private _ProjectionCode As String
    Private _BillingDate As Date
    Private _External_Ref_No2 As String
    Private _SalesOrderID As String
    Private _Is_Closed_IR As Boolean
    ''Detail
    Private _ItemID As String
    Private _SerialNo As String
    Private _Quantity As Double
    Private _FromSiteID As Long
    Private _ToSiteID As Long
    Private _NatureID As Long
    Private _Status As String
    Private _ItemType As String
    Private _ActivityType As String
    Private _ActivityDate As Date
    Private _UserID As String
    Private _UnitPrice As Double
    Private _Description As String

    Private _FromSerialNo As String
    Private _ToSerialNo As String
    Private _Transaction_ID As String
    Private _Expense_Type_ID As Integer
    Private objDataBase As New clsSetup()

#End Region

#Region "Property"
    Public Property Expense_Type_ID() As Integer
        Get
            Return _Expense_Type_ID
        End Get
        Set(ByVal value As Integer)
            _Expense_Type_ID = value
        End Set
    End Property
    Public Property Transaction_ID() As String
        Get
            Return _Transaction_ID
        End Get
        Set(ByVal value As String)
            _Transaction_ID = value
        End Set
    End Property
    Public Property SalesOrderID() As String
        Get
            Return _SalesOrderID
        End Get
        Set(ByVal value As String)
            _SalesOrderID = value
        End Set
    End Property

    Public Property Is_Closed_IR() As Boolean
        Get
            Return _Is_Closed_IR
        End Get
        Set(ByVal value As Boolean)
            _Is_Closed_IR = value
        End Set
    End Property

    Public Property ID() As Long
        Get
            Return _ID
        End Get
        Set(ByVal value As Long)
            _ID = value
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

    Public Property ReceiptRef() As String
        Get
            Return _ReceiptRef
        End Get
        Set(ByVal value As String)
            _ReceiptRef = value
        End Set
    End Property

    Public Property MRRRef() As String
        Get
            Return _MRRRef
        End Get
        Set(ByVal value As String)
            _MRRRef = value
        End Set
    End Property

    Public Property DocumentTRID() As String
        Get
            Return _DocumentTRID
        End Get
        Set(ByVal value As String)
            _DocumentTRID = value
        End Set
    End Property

    Public Property PHFRef() As String
        Get
            Return _PHFRef
        End Get
        Set(ByVal value As String)
            _PHFRef = value
        End Set
    End Property

    Public Property IssueDate() As Date
        Get
            Return _IssueDate
        End Get
        Set(ByVal value As Date)
            _IssueDate = value
        End Set
    End Property

    Public Property DocumentID() As Integer
        Get
            Return _DocumentID
        End Get
        Set(ByVal value As Integer)
            _DocumentID = value
        End Set
    End Property

    Public Property IssueType() As String
        Get
            Return _IssueType
        End Get
        Set(ByVal value As String)
            _IssueType = value
        End Set
    End Property

    Public Property IssueID() As Integer
        Get
            Return _IssueID
        End Get
        Set(ByVal value As Integer)
            _IssueID = value
        End Set
    End Property

    Public Property WarehouseID() As Integer
        Get
            Return _WarehouseID
        End Get
        Set(ByVal value As Integer)
            _WarehouseID = value
        End Set
    End Property

    Public Property ServiceID() As Integer
        Get
            Return _ServiceID
        End Get
        Set(ByVal value As Integer)
            _ServiceID = value
        End Set
    End Property

    Public Property PurposeID() As Integer
        Get
            Return _PurposeID
        End Get
        Set(ByVal value As Integer)
            _PurposeID = value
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

    Public Property MakeID() As String
        Get
            Return _MakeID
        End Get
        Set(ByVal value As String)
            _MakeID = value
        End Set
    End Property

    Public Property MakeDate() As Date
        Get
            Return _MakeDate
        End Get
        Set(ByVal value As Date)
            _MakeDate = value
        End Set
    End Property

    Public Property EditID() As String
        Get
            Return _EditID
        End Get
        Set(ByVal value As String)
            _EditID = value
        End Set
    End Property

    Public Property EditDate() As Date
        Get
            Return _EditDate
        End Get
        Set(ByVal value As Date)
            _EditDate = value
        End Set
    End Property

    Public Property ReceivedID() As String
        Get
            Return _ReceivedID
        End Get
        Set(ByVal value As String)
            _ReceivedID = value
        End Set
    End Property

    Public Property ReceivedDate() As Date
        Get
            Return _ReceivedDate
        End Get
        Set(ByVal value As Date)
            _ReceivedDate = value
        End Set
    End Property

    Public Property SentBy() As String
        Get
            Return _SentBy
        End Get
        Set(ByVal value As String)
            _SentBy = value
        End Set
    End Property

    Public Property SentTo() As String
        Get
            Return _SentTo
        End Get
        Set(ByVal value As String)
            _SentTo = value
        End Set
    End Property

    Public Property SendingReason() As String
        Get
            Return _SendingReason
        End Get
        Set(ByVal value As String)
            _SendingReason = value
        End Set
    End Property

    Public Property PHLinkDetailID() As Integer
        Get
            Return _PHLinkDetailID
        End Get
        Set(ByVal value As Integer)
            _PHLinkDetailID = value
        End Set
    End Property

    '--------
    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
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

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
        End Set
    End Property

    Public Property ItemType() As String
        Get
            Return _ItemType
        End Get
        Set(ByVal value As String)
            _ItemType = value
        End Set
    End Property

    Public Property ActivityType() As String
        Get
            Return _ActivityType
        End Get
        Set(ByVal value As String)
            _ActivityType = value
        End Set
    End Property

    Public Property ActivityDate() As Date
        Get
            Return _ActivityDate
        End Get
        Set(ByVal value As Date)
            _ActivityDate = value
        End Set
    End Property

    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Public Property UnitPrice() As Double
        Get
            Return _UnitPrice
        End Get
        Set(ByVal value As Double)
            _UnitPrice = value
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

    Public Property JobCode() As String
        Get
            Return _JobCode
        End Get
        Set(ByVal value As String)
            _JobCode = value
        End Set
    End Property

    Public Property ProjectionCode() As String
        Get
            Return _ProjectionCode
        End Get
        Set(ByVal value As String)
            _ProjectionCode = value
        End Set
    End Property

    Public Property BillingDate() As Date
        Get
            Return _BillingDate
        End Get
        Set(ByVal value As Date)
            _BillingDate = value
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

    Public Property ExternalRefNo2() As String
        Get
            Return _External_Ref_No2
        End Get
        Set(ByVal value As String)
            _External_Ref_No2 = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function GetStartupData(ByVal _UserID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("User_ID")
            paramValues.Add(_UserID)
            _ds = objDataBase.FillDataSet("SP_ISSUE_MASTER_STARTUP_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetOnEditStartupData(ByVal _Transaction_ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_Transaction_ID)
            _ds = objDataBase.FillDataSet("SP_ISSUE_MASTER_ON_EDIT_STARTUP_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    Public Function GetReceiptData(ByVal Employeeid As Integer, ByVal SupplierID As Integer, ByVal IssueDate As DateTime) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@p_Employeeid")
            paramValues.Add(Employeeid)

            param.Add("@SupplierID")
            paramValues.Add(SupplierID)

            param.Add("@Issue_Date")
            paramValues.Add(IssueDate)

            _ds = objDataBase.FillDataSet("SP_GET_RECEIPT_ID_LIST", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    Public Function GetSupplierData(ByVal _BranchID As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@Branch_ID")
            paramValues.Add(_BranchID)
            _ds = objDataBase.FillDataSet("SP_ISSUE_PURCHASE_RETURN", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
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
    Public Function GetItemDetail(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_ISSUE_NOTE_DETAIL_FOR_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetFinancialYearReport(ByVal FinancialYearDate As String, ByVal Item_ID As String, ByVal Root_Category As Integer, ByVal Property_ID As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("@Financial_Year_Date")
            paramValues.Add(FinancialYearDate)

            param.Add("@ItemID")
            paramValues.Add(Item_ID)

            param.Add("@Root_Category_ID")
            paramValues.Add(Root_Category)

            param.Add("@Property_ID")
            paramValues.Add(Property_ID)

            _ds = objDataBase.FillDataSet("SP_GET_FINANCIAL_YEAR_REPORT", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetIssueMasterDataTransaction(ByVal transaction_ID As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("@_Transaction_ID")
            paramValues.Add(transaction_ID)
            rst = objDataBase.FillResultDataSet("SP_GET_ISSUE_TRANSACTION_ID", param, paramValues)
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
    Public Function GetReceiptMasterDate(ByVal RecDate As DateTime) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("@_issDate")
            paramValues.Add(RecDate)
            rst = objDataBase.FillResultDataSet("SP_GET_RECEIPT_MASTER_DATE", param, paramValues)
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
    Public Function GetProfileData(ByVal _IssueTypeID As String, ByVal _ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Type_ID")
            param.Add("ID")
            paramValues.Add(_IssueTypeID)
            paramValues.Add(_ID)

            _ds = objDataBase.FillDataSet("SP_MASTER_PROFILE_DATA", param, paramValues)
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
            _ds = objDataBase.FillDataSet("SP_GET_Issue_CRC_Code_List_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    'Public Function GetServiceMasterData() As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        rst.ResultSet = objDataBase.Query("select Service_ID,Name from setup_service_master order by 2")
    '        rst.IsSuccessful = True
    '        Return rst
    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetItemNatureData(ByVal _FormID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Form_ID")
            paramValues.Add(_FormID)

            _ds = objDataBase.FillDataSet("SP_FORM_ITEM_NATURE_DATA", param, paramValues)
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

    Public Function GetMRRItemData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_ISSUE_MRR_ITEM_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetSiteMasterData(ByVal _TypeID As String, ByVal _ID As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Type_ID")
            param.Add("ID")
            paramValues.Add(_TypeID)
            paramValues.Add(_ID)

            _ds = objDataBase.FillDataSet("SP_SITE_MASTER_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetMRRSiteData(ByVal _TransactionID As String, ByVal _SiteID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            param.Add("Site_ID")
            paramValues.Add(_TransactionID)
            paramValues.Add(_SiteID)

            _ds = objDataBase.FillDataSet("SP_ISSUE_MRR_SITE_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetIssueDetailData(ByVal _TransactionID As String, ByVal _Warehouse_ID As Int64, ByVal _Document_ID As Int64, ByVal Issue_Date As DateTime, ByVal _Property_ID As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)
            param.Add("Warehouse_ID")
            paramValues.Add(_Warehouse_ID)
            param.Add("Issue_Date")
            paramValues.Add(Issue_Date)
            param.Add("Document_ID")
            paramValues.Add(_Document_ID)
            param.Add("Property_ID")
            paramValues.Add(_Property_ID)
            _ds = objDataBase.FillDataSet("SP_ISSUE_DETAIL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetIssueMasterData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_ISSUE_MASTER_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetCheckDataDuplication(ByVal Item_ID As String, ByVal Transaction_ID As String) As Result
        'As Nullable(Of Date)

        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)

            param.Add("Item_ID")
            paramValues.Add(Item_ID)

            rst = objDataBase.FillResultDataSet("SP_CHECK_ISSUE_NOTE_ITEM_DETAIL_DUPLICATION", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try


    End Function

    Public Function GetMRRData(ByVal _MRRTransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_MRRTransactionID)

            _ds = objDataBase.FillDataSet("SP_ISSUE_MRR_MASTER_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function InsertMasterRecord() As String
        Dim _RetVal, _ReturnValue() As String
        Dim objCommand As New SqlCommand
        Dim con As SqlConnection = objDataBase.Connection()
        Try
            objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.NVarChar).Value = ReceiptRef
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.NVarChar).Value = MRRRef
            objCommand.Parameters.Add("@Issue_Date", SqlDbType.DateTime).Value = IssueDate
            objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DocumentID
            'objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = PurposeID
            ' objCommand.Parameters.Add("@Section_ID", SqlDbType.BigInt).Value = SectionID

            'objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = PHLinkDetailID
            objCommand.Parameters.Add("@Make_Date", SqlDbType.DateTime).Value = MakeDate
            objCommand.Parameters.Add("@Make_ID", SqlDbType.NVarChar).Value = MakeID
            objCommand.Parameters.Add("@Issue_ID", SqlDbType.BigInt).Value = IssueID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.NVarChar).Value = IssueType
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = WarehouseID
            '  objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID
            objCommand.Parameters.Add("@Sent_By", SqlDbType.NVarChar).Value = SentBy
            objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = SentTo
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.NText).Value = SendingReason
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.NVarChar).Value = ExternalRefNo2
            objCommand.Parameters.Add("@Is_Active", SqlDbType.Bit).Value = 1
            objCommand.Parameters.Add("@Expense_Type_ID", SqlDbType.Int).Value = Expense_Type_ID            
            'objCommand.Parameters.Add("@Job_Code", SqlDbType.VarChar).Value = JobCode
            'objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = ProjectionCode
            'If Not Me.BillingDate = Nothing Then
            '    objCommand.Parameters.Add("@Billing_Date", SqlDbType.DateTime).Value = BillingDate
            'End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            objCommand.Transaction = trans

            _RetVal = objDataBase.ExecuteNonQuery("SP_ISSUE_MASTER_INSERT", objCommand)

            _ReturnValue = _RetVal.Split(";")
            If _ReturnValue(0) = "0" Then
                trans.Rollback()
            Else
                trans.Commit()
            End If

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GenerateIssuanceAuto(ByVal Issue_Request_ID As Integer, ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.Int).Value = Issue_Request_ID
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            objCommand.Parameters.Add("@OutPut", SqlDbType.NVarChar, 100)
            objCommand.Parameters("@OutPut").Direction = ParameterDirection.Output
            rst = objDataBase.ExecuteScalar("SP_GENERATE_AUTO_ISSUANCE", objCommand, False)
            Dim TransactionID As String = objCommand.Parameters("@OutPut").Value.ToString()
            Transaction_ID = TransactionID
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GenerateIssuenoteforTranfer(ByVal Issue_Date As DateTime, ByVal Document_ID As Integer, ByVal Make_ID As String, ByVal Issue_ID As Integer, ByVal Warehouse_ID As Integer, ByVal Item_ID As String, ByVal issueQuantity As Decimal, ByVal IssueUnitPrice As Decimal, ByVal FromDepartmentID As Integer, ByVal GenerateTransaction_ID As String, ByVal Expense_Type_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Date", SqlDbType.DateTime).Value = Issue_Date
            objCommand.Parameters.Add("@Document_ID", SqlDbType.Int).Value = Document_ID
            objCommand.Parameters.Add("@Make_ID", SqlDbType.NVarChar).Value = Make_ID
            objCommand.Parameters.Add("@Issue_ID", SqlDbType.Int).Value = Issue_ID
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.Int).Value = Warehouse_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = issueQuantity
            objCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = IssueUnitPrice
            objCommand.Parameters.Add("@FromDepartmentID", SqlDbType.Int).Value = FromDepartmentID
            objCommand.Parameters.Add("@TransactionID", SqlDbType.NVarChar).Value = GenerateTransaction_ID
            objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.Int).Value = Expense_Type_ID
            objCommand.Parameters.Add("@OutPut", SqlDbType.NVarChar, 100)
            objCommand.Parameters("@OutPut").Direction = ParameterDirection.Output
            rst = objDataBase.ExecuteScalar("SP_TRANSFER_ISSUE_NOTE_INSERT", objCommand, False)
            Dim TransactionID As String = objCommand.Parameters("@OutPut").Value.ToString()
            Transaction_ID = TransactionID
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GenerateIssueNotePurchaseTransfer(ByVal Issue_Date As DateTime, ByVal Document_ID As Integer, ByVal Make_ID As String, ByVal Issue_ID As Integer, ByVal Warehouse_ID As Integer, ByVal Item_ID As String, ByVal issueQuantity As Decimal, ByVal IssueUnitPrice As Decimal, ByVal GenerateTransaction_ID As String, ByVal Expense_Type_ID As Integer, ByVal ReceiptID As String, ByVal Receipt_Item_Detail_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Date", SqlDbType.DateTime).Value = Issue_Date
            objCommand.Parameters.Add("@Document_ID", SqlDbType.Int).Value = Document_ID
            objCommand.Parameters.Add("@Make_ID", SqlDbType.NVarChar).Value = Make_ID
            objCommand.Parameters.Add("@Issue_ID", SqlDbType.Int).Value = Issue_ID
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.Int).Value = Warehouse_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = issueQuantity
            objCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = IssueUnitPrice
            objCommand.Parameters.Add("@TransactionID", SqlDbType.NVarChar).Value = GenerateTransaction_ID
            objCommand.Parameters.Add("@Expenditure_Type_ID", SqlDbType.Int).Value = Expense_Type_ID
            objCommand.Parameters.Add("@ReceiptID", SqlDbType.NVarChar).Value = ReceiptID
            objCommand.Parameters.Add("@Receipt_Item_ID", SqlDbType.Int).Value = Receipt_Item_Detail_ID
            objCommand.Parameters.Add("@OutPut", SqlDbType.NVarChar, 100)
            objCommand.Parameters("@OutPut").Direction = ParameterDirection.Output
            rst = objDataBase.ExecuteScalar("SP_PURCHASE_RETURN_ISSUE_NOTE_INSERT", objCommand, False)
            Dim TransactionID As String = objCommand.Parameters("@OutPut").Value.ToString()
            Transaction_ID = TransactionID
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GenerateIssuanceAutoDirectItem(ByVal Receipt_transaction_ID As String, ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Receipt_Transaction_ID", SqlDbType.NVarChar).Value = Receipt_transaction_ID
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            objCommand.Parameters.Add("@OutPut", SqlDbType.NVarChar, 100)
            objCommand.Parameters("@OutPut").Direction = ParameterDirection.Output
            rst = objDataBase.ExecuteScalar("SP_GENERATE_AUTO_ISSUANCE_BY_DIRECT_ITEMS", objCommand, False)
            Dim TransactionID As String = objCommand.Parameters("@OutPut").Value.ToString()
            Transaction_ID = TransactionID
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function


    'Public Function GenerateIssuanceAuto(ByVal Issue_Request_ID As Integer, ByVal User_ID As String) As String
    '    Dim _RetVal, _ReturnValue() As String
    '    Dim objCommand As New SqlCommand
    '    Dim con As SqlConnection = objDataBase.Connection()
    '    Try
    '        objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.Int).Value = Issue_Request_ID
    '        objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID


    '        _RetVal = objDataBase.ExecuteNonQuery("SP_GENERATE_AUTO_ISSUANCE", objCommand)

    '        _ReturnValue = _RetVal.Split(";")


    '        Return _RetVal

    '    Catch ex As Exception
    '        ex.ToString()
    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function
    Public Function UpdateMasterRecordPrepared() As String
        Dim _RetVal, _ReturnValue() As String
        Dim objCommand As New SqlCommand
        Dim con As SqlConnection = objDataBase.Connection()
        Try
            objCommand.Parameters.Add("@DocumentTR_ID", SqlDbType.NVarChar).Value = DocumentTRID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.NVarChar).Value = ReceiptRef
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.NVarChar).Value = MRRRef
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.NVarChar).Value = ExternalRefNo2
            objCommand.Parameters.Add("@Issue_Date", SqlDbType.DateTime).Value = IssueDate
            objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DocumentID
            ' objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = PurposeID
            objCommand.Parameters.Add("@Section_ID", SqlDbType.BigInt).Value = SectionID
            'objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = PHLinkDetailID
            objCommand.Parameters.Add("@Edit_Date", SqlDbType.DateTime).Value = EditDate
            objCommand.Parameters.Add("@Edit_ID", SqlDbType.NVarChar).Value = EditID
            objCommand.Parameters.Add("@Issue_ID", SqlDbType.BigInt).Value = IssueID
            objCommand.Parameters.Add("@Issue_Type", SqlDbType.NVarChar).Value = IssueType
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = WarehouseID
            ' objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID
            objCommand.Parameters.Add("@Sent_By", SqlDbType.NVarChar).Value = SentBy
            objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = SentTo
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.NText).Value = SendingReason
            objCommand.Parameters.Add("@Is_Active", SqlDbType.Bit).Value = 1
            ' objCommand.Parameters.Add("@Job_Code", SqlDbType.VarChar).Value = JobCode
            ' objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = ProjectionCode
            'If Not Me.BillingDate = Nothing Then
            '    objCommand.Parameters.Add("@Billing_Date", SqlDbType.DateTime).Value = BillingDate
            'End If

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim trans As SqlTransaction = con.BeginTransaction()
            objCommand.Transaction = trans

            _RetVal = objDataBase.ExecuteNonQuery("SP_ISSUE_MASTER_UPDATE_PREPARED", objCommand)

            _ReturnValue = _RetVal.Split(";")
            If _ReturnValue(0) = "0" Then
                trans.Rollback()
            Else
                trans.Commit()
            End If

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterRecordReceived() As String
        Dim _RetVal, _ReturnValue() As String
        Dim objCommand As New SqlCommand
        Dim con As SqlConnection = objDataBase.Connection()
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            objCommand.Parameters.Add("@Received_Date", SqlDbType.DateTime).Value = ReceivedDate
            objCommand.Parameters.Add("@Received_ID", SqlDbType.NVarChar).Value = ReceivedID
            objCommand.Parameters.Add("@Sent_By", SqlDbType.NVarChar).Value = SentBy
            objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = SentTo
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.NText).Value = SendingReason

            If con.State = ConnectionState.Closed Then
                con.Open()
            End If

            Dim trans As SqlTransaction = con.BeginTransaction()
            objCommand.Transaction = trans

            _RetVal = objDataBase.ExecuteNonQuery("SP_ISSUE_MASTER_UPDATE_RECEIVED", objCommand)

            _ReturnValue = _RetVal.Split(";")
            If _ReturnValue(0) = "0" Then
                trans.Rollback()
            Else
                trans.Commit()
            End If

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterRecordViewed() As String
        Dim _RetVal, _ReturnValue() As String
        Dim objCommand As New SqlCommand
        Dim con As SqlConnection = objDataBase.Connection()
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            objCommand.Parameters.Add("@Sent_By", SqlDbType.NVarChar).Value = SentBy
            objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = SentTo
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.NText).Value = SendingReason

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            objCommand.Transaction = trans

            _RetVal = objDataBase.ExecuteNonQuery("SP_ISSUE_MASTER_UPDATE_VIEWED", objCommand)

            _ReturnValue = _RetVal.Split(";")
            If _ReturnValue(0) = "0" Then
                trans.Rollback()
            Else
                trans.Commit()
            End If

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetTransactionID(ByVal _MakeID As String, ByVal DocumentId As Integer) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Make_ID")
            paramValues.Add(_MakeID)

            param.Add("DocumentId")
            paramValues.Add(DocumentId)

            _ds = objDataBase.FillDataSet("SP_INVENTORY_TRANSACTION_MASTER_GET_TRANSACTION_NO", param, paramValues)
            Return _ds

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

    'Public Function GetDocumentID(ByVal _IssTransID As String) As DataSet
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try
    '        param.Add("IssTransID")
    '        paramValues.Add(_IssTransID)


    '        _ds = objDataBase.FillDataSet("SP_INVENTORY_TRANSACTION_MASTER_GET_DOCUMENT_NO", param, paramValues)
    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function InsertActivityRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserID
            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = DocumentID
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = ActivityDate
            objCommand.Parameters.Add("@Activity_Type", SqlDbType.NVarChar).Value = ActivityType
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID

            _RetVal = objDataBase.ExecuteNonQuery("SP_USER_ACTIVITY_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertDetailRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = SerialNo
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            'objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = FromSiteID
            'objCommand.Parameters.Add("@To_Site_ID", SqlDbType.BigInt).Value = ToSiteID
            objCommand.Parameters.Add("@Nature_ID", SqlDbType.BigInt).Value = 1
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = "O"
            objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = ""
            objCommand.Parameters.Add("@UnitPrice", SqlDbType.Money).Value = UnitPrice
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            'objCommand.Parameters.Add("@From_Serial_No", SqlDbType.VarChar).Value = FromSerialNo
            'objCommand.Parameters.Add("@To_Serial_No", SqlDbType.VarChar).Value = ToSerialNo
            _RetVal = objDataBase.ExecuteNonQuery("sp_issue_detail_insert", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateDetailRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            'objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            'objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            'objCommand.Parameters.Add("@Serial_No", SqlDbType.NVarChar).Value = SerialNo
            'objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            'objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = FromSiteID
            'objCommand.Parameters.Add("@To_Site_ID", SqlDbType.BigInt).Value = ToSiteID
            '  objCommand.Parameters.Add("@Nature_ID", SqlDbType.BigInt).Value = NatureID
            'objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = ItemType
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@From_Serial_No", SqlDbType.VarChar).Value = FromSerialNo
            objCommand.Parameters.Add("@To_Serial_No", SqlDbType.VarChar).Value = ToSerialNo

            _RetVal = objDataBase.ExecuteNonQuery("sp_issue_detail_update", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteDetailRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            _RetVal = objDataBase.ExecuteNonQuery("sp_issue_detail_delete", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectCountRecord(ByVal _TransactionID As String, ByVal _ItemID As String, ByVal _SerialNo As String, ByVal _ID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Dim _SqlWhere As String = Nothing
        Try
            If Not _ID = 0 Then _SqlWhere = " And ID <> '" & _ID & "'"

            tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Issue_Detail Where Transaction_ID='" & _TransactionID & "'" & _SqlWhere & " And Item_ID = '" & _ItemID & "' And Serial_No='" & _SerialNo & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectMRRRecord(ByVal _MRRRef As String, ByVal _ItemID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select Sum(Quantity) from mrr_detail1 where Transaction_ID='" & _MRRRef & "' and Item_ID='" & _ItemID & "'")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectIssueHistoryRecord(ByVal _MRRRef As String, ByVal _ItemID As String, ByVal _ID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Dim _SqlWhere As String = Nothing
        Try
            If Not _ID = 0 Then _SqlWhere = " And ID.ID <> '" & _ID & "'"
            tempDataTable = objDataBase.QueryTable("select Sum(ID.Quantity) from Issue_detail ID where ID.Transaction_ID IN (Select IM.Transaction_ID from Issue_Master IM Where IM.External_Ref_No1='" & _MRRRef & "') " & _SqlWhere & " and ID.Item_ID='" & _ItemID & "'")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectIssueRecord(ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select id.Item_ID,id.Serial_No,id.Quantity,id.Nature_ID,id.Status,im.Name,id.From_Site_ID,id.To_Site_ID from issue_detail id, inventory_setup_item_master im Where im.Item_ID=id.Item_ID and id.Transaction_ID = '" & _TransactionID & "' order by im.Name,id.Serial_No")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectCurrentBalanceRecord(ByVal _ItemID As String, ByVal _SerialNo As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select CB1.Warehouse_ID, CB1.Nature_ID,CB1.Status_ID from Current_Balance_Detail1 CBD,Current_Balance CB1 Where CB1.Current_Balance_ID=CBD.Current_Balance_ID And CBD.Serial_No='" & _SerialNo & "' And CBD.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance CB Where CB.Item_ID='" & _ItemID & "' Group By CB.Warehouse_ID, CB.Nature_ID, CB.Status_ID)")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetAllNature() As DataTable
        Dim dt As DataTable
        Try
            dt = objDataBase.QueryTable("select * from setup_Nature_master order by Nature")
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function SelectCurrentBalanceNonSerialNoNatureRecord(ByVal _ItemID As String, ByVal _Quantity As Long, ByVal _NatureID As Long, ByVal _WarehouseID As Long, ByVal _StatusID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Current_Balance CB Where CB.Balance_Quantity >= " & _Quantity & " And CB.Item_ID Not IN (select distinct Item_ID from Current_Balance_Detail1) And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _ItemID & "' And Warehouse_ID=" & _WarehouseID & " and Nature_ID=" & _NatureID & " and Status_ID='" & _StatusID & "')")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectCurrentBalanceNonSerialNoRecord(ByVal _ItemID As String, ByVal _Quantity As Long, ByVal _NatureID As String, ByVal _WarehouseID As Long, ByVal _StatusID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            'And CB.Item_ID Not IN (select distinct Item_ID from Current_Balance_Detail1) = is required to ensure that the item entered in issue note is non serialized item
            'tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Current_Balance CB Where CB.Balance_Quantity >= " & _Quantity & " And CB.Item_ID Not IN (select distinct Item_ID from Current_Balance_Detail1) And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _ItemID & "' And Warehouse_ID=" & _WarehouseID & " and Nature_ID Not In (" & _NatureID & ") and Status_ID='" & _StatusID & "')")
            tempDataTable = objDataBase.QueryTable("Select Count(*) Count1 from Current_Balance CB Where CB.Balance_Quantity >= " & _Quantity & " And CB.Item_ID Not IN (select distinct Item_ID from Current_Balance_Detail1) And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _ItemID & "' And Warehouse_ID=" & _WarehouseID & " and Nature_ID Not In (" & _NatureID & ") and Status_ID='" & _StatusID & "' Group by Nature_ID)")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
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

    Public Function GetLastTransactionDate(ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal DocumentType As Integer) As Result
        'As Nullable(Of Date)

        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            param.Add("Warehouse_ID")
            paramValues.Add(Warehouse_ID)
            param.Add("@DocumentType")
            paramValues.Add(DocumentID)
            rst = objDataBase.FillResultDataSet("SP_ISSUE_LAST_TRANSACTION_GET_DATE", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try


    End Function

    Public Function GetUnCheckedTransaction(ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Issue_Date As DateTime, ByVal DocumentType As Integer) As String
        Dim dt As New DataTable
        Try
            Dim Transactions As String = ""
            Dim SQL As String = String.Concat("select dbo.[GET_ISSUE_PENDING_CHECKED_BY]('" & Transaction_ID & "'," & Warehouse_ID & ",'" & Issue_Date & "', '" & DocumentType & "') as Unchecked_Transactions")
            dt = objDataBase.QueryTable(SQL)
            If Not dt.Rows(0).IsNull("Unchecked_Transactions") Then
                Transactions = dt.Rows(0)("Unchecked_Transactions")
            End If
            Return Transactions
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function GetUnApproved2Transaction(ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Issue_Date As DateTime) As String
        Dim dt As New DataTable
        Try
            Dim Transactions As String = ""
            Dim SQL As String = String.Concat("select dbo.[GET_ISSUE_PENDING_UNAPPROVED2]('" & Transaction_ID & "'," & Warehouse_ID & ",'" & Issue_Date & "') as UnApproved2_Transactions")
            dt = objDataBase.QueryTable(SQL)
            If Not dt.Rows(0).IsNull("UnApproved2_Transactions") Then
                Transactions = dt.Rows(0)("UnApproved2_Transactions")
            End If
            Return Transactions
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Public Function ProcessIssue(ByRef Conn As SqlConnection, ByRef Trans As SqlTransaction, ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Transaction_Date As DateTime, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            param.Add("UserName")
            paramValues.Add(UserProfileInfo.GetProfile.UserName)
            param.Add("Warehouse_ID")
            paramValues.Add(Warehouse_ID)
            param.Add("Issue_Date")
            paramValues.Add(Transaction_Date)
            param.Add("Property_ID")
            paramValues.Add(Property_ID)
            rst = objDataBase.FillResultDataSet(Conn, Trans, "[SP_ISSUE_CHECKED_INSERT]", param, paramValues)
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



    Public Function GenerateIssueNoteAndReceipt(ByVal User_ID As String, ByVal IssueTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            objCommand.Parameters.Add("@IssueTransactionID", SqlDbType.NVarChar).Value = IssueTransactionID

            rst = objDataBase.ExecuteScalar("SP_TRANSFER_ISSUANCE_RECEIPT_INSERT", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function


    Public Function UpdateIssueMaster(ByRef Conn As SqlConnection, ByRef Trans As SqlTransaction, ByVal Transaction_ID As String, ByVal Source_Ref_No As String, ByVal External_Ref_No1 As String, ByVal Issue_Date As DateTime, ByVal Document_ID As Integer, ByVal Issue_Type As String, ByVal Issue_ID As String, ByVal warehouse_ID As String, ByVal Edit_By As String, ByVal Expense_Type_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)

            param.Add("@Source_Ref_No")
            paramValues.Add(Source_Ref_No)

            param.Add("@External_Ref_No1")
            paramValues.Add(External_Ref_No1)

            param.Add("@Issue_Date")
            paramValues.Add(Issue_Date)

            param.Add("@Document_ID")
            paramValues.Add(Document_ID)

            param.Add("@Issue_Type")
            paramValues.Add(Issue_Type)


            param.Add("@Issue_ID")
            paramValues.Add(Issue_ID)


            param.Add("@Warehouse_ID")
            paramValues.Add(warehouse_ID)

            param.Add("@Edit_By")
            paramValues.Add(Edit_By)

            param.Add("@IsClosed_IR")
            paramValues.Add(Is_Closed_IR)
            param.Add("@Expense_Type_ID")
            paramValues.Add(Expense_Type_ID)
            rst = objDataBase.FillResultDataSet(Conn, Trans, "[SP_UPD_ISSUE_MASTER]", param, paramValues)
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

    Public Function POUnclosedPurchaseReturn(ByRef Conn As SqlConnection, ByRef Trans As SqlTransaction, ByVal Transaction_ID As String, ByVal Source_Ref_No As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Transaction_ID")
            paramValues.Add(Transaction_ID)

            param.Add("@Source_Ref_No")
            paramValues.Add(Source_Ref_No)

            rst = objDataBase.FillResultDataSet(Conn, Trans, "SP_UPD_PO_UNCLOSED_PURCHASE_RETURN", param, paramValues)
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

    Public Function ValidateIssue(ByVal Transaction_ID As String, ByVal Item_ID As String, ByVal Serial_No As String, ByVal Nature_ID As String, ByVal Status_ID As Char, ByVal Quantity As Double, ByVal Warehouse_ID As Int64, ByVal Trans_Date As DateTime) As Result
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
            param.Add("Warehouse_ID")
            param.Add("Transaction_Date")
            paramValues.Add(Transaction_ID)
            paramValues.Add(Item_ID)
            paramValues.Add(Serial_No)
            paramValues.Add(Nature_ID)
            paramValues.Add(Status_ID)
            paramValues.Add(Quantity)
            paramValues.Add(Warehouse_ID)
            paramValues.Add(Trans_Date)
            rst = objDataBase.FillResultDataSet("[SP_Issue_Validation]", param, paramValues)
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

    Public Function IssueTemplateDetail(ByVal Document_ID As Int64, ByVal Nature_ID As Int64, ByVal Transaction_ID As String, ByVal Warehouse_ID As Int64, ByVal Status_ID As Char, ByVal Item_ID As String, ByVal IssueDate As Nullable(Of Date), ByVal Issue_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            'param.Add("Document_ID")
            'paramValues.Add(Document_ID)
            param.Add("Nature_ID")
            paramValues.Add(Nature_ID)
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            param.Add("Warehouse_ID")
            paramValues.Add(Warehouse_ID)
            param.Add("Status_ID")
            paramValues.Add(Status_ID)
            param.Add("Item_ID")
            paramValues.Add(Item_ID)
            If IssueDate.HasValue Then
                param.Add("IssueDate")
                paramValues.Add(IssueDate)
            End If
            'param.Add("Issue_Transaction_ID")
            'paramValues.Add(Issue_Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_ISSUE_TEMPLATE_DETAIL]", param, paramValues)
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

    Public Function GetIssuanceDetailPurchaseReturnbyItemID(ByVal Item_ID As String, ByVal WareHouse_ID As Integer, ByVal Issue_Date As DateTime, ByVal Employee_ID As Integer, ByVal RecevingID As String, ByVal ReceiptItemDetailID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@WareHouse_ID")
            paramValues.Add(WareHouse_ID)

            param.Add("@Issue_Date")
            paramValues.Add(Issue_Date)

            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)
            param.Add("@Item_ID")
            paramValues.Add(Item_ID)

            param.Add("@ReceiptID")
            paramValues.Add(RecevingID)

            param.Add("@Receipt_Item_Detail_ID")
            paramValues.Add(ReceiptItemDetailID)

            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE_BY_ITEM_ID", param, paramValues)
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

    Public Function GetIssuanceDetailasperDeparmentbyItemID(ByVal Item_ID As String, ByVal WareHouse_ID As Integer, ByVal Issue_Date As DateTime, ByVal Department_ID As Integer, ByVal Employee_ID As Integer, ByVal Receipt_Item_Detail_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@WareHouse_ID")
            paramValues.Add(WareHouse_ID)

            param.Add("@Issue_Date")
            paramValues.Add(Issue_Date)

            param.Add("@Department_ID")
            paramValues.Add(Department_ID)


            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)

            param.Add("@Item_ID")
            paramValues.Add(Item_ID)

            param.Add("@Receipt_Item_Detail_ID")
            paramValues.Add(Receipt_Item_Detail_ID)

            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE_BY_ITEM_ID", param, paramValues)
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
    Public Function GetIssuanceDetailasperDeparment(ByVal WareHouse_ID As Integer, ByVal Issue_Date As DateTime, ByVal Department_ID As Integer, ByVal Employee_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@WareHouse_ID")
            paramValues.Add(WareHouse_ID)

            param.Add("@Issue_Date")
            paramValues.Add(Issue_Date)

            param.Add("@Department_ID")
            paramValues.Add(Department_ID)


            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)
            rst = objDataBase.FillResultDataSet("[SP_GET_ITEM_AS_PER_DEPARTMENT_ISSUANCE]", param, paramValues)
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

    Public Function GetIssuanceDetailPurchaseReturn(ByVal Issue_Date As DateTime, ByVal Employee_ID As Integer, ByVal ReceipttransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try

            param.Add("@Issue_Date")
            paramValues.Add(Issue_Date)

            param.Add("@Employee_ID")
            paramValues.Add(Employee_ID)

            param.Add("@ReceiptTransactionID")
            paramValues.Add(ReceipttransactionID)

            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_AS_PER_PURCHASE_RETURN_ISSUANCE", param, paramValues)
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

    Public Function IssueTemplateMaster(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_ISSUE_TEMPLATE_MASTER]", param, paramValues)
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

    Public Function IssueFinancialSummary(ByVal Issue_Date As DateTime, ByVal Transaction_ID As String) As DataTable
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            param.Add("Issue_Date")
            paramValues.Add(Issue_Date)
            rst = objDataBase.FillResultDataSet("[SP_ISSUE_FINANCIAL_SUMMARY]", param, paramValues)
            Return rst.ResultSet.Tables(0)

        Catch exs As SqlException
            Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
            objCommand = Nothing
        End Try


    End Function

    Public Function getIssueRequestSourceDetail(ByVal User_ID As Integer, ByVal Transaction_ID As String) As DataTable
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@login_User_ID")
            paramValues.Add(User_ID)

            param.Add("@Issue_Transaction_ID")
            paramValues.Add(Transaction_ID)

            rst = objDataBase.FillResultDataSet("[SP_GET_ISSUE_SOURCE_VALIDATION]", param, paramValues)
            Return rst.ResultSet.Tables(0)

        Catch exs As SqlException
            Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
            objCommand = Nothing
        End Try


    End Function

    Public Function UpdateIssueFinancialSummary(ByVal Transaction_ID As String, ByVal Item_ID As String, ByVal Unit_Price As Double) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID
            objCommand.Parameters.Add("@Unit_Price", SqlDbType.Money).Value = Unit_Price
            _RetVal = objDataBase.ExecuteNonQuery("[sp_issue_detail_financial_summary_update]", objCommand)
            Return _RetVal
        Catch exs As SqlException
            Return exs.Message.ToString
        Catch ex As Exception
            Return ex.Message.ToString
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
            ' objCommand.Parameters.Add("@Item_ID", SqlDbType.BigInt).Value = _Item_ID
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

    Public Function GetReceiptTransactionDateMax(CurrentIssueDate As String) As DataTable
        ''Dim _myDt As New DataTable
        Dim _myDt As New DataTable
        Try

            _myDt = objDataBase.QueryTable("Select MAX(Receipt_Date) from Receipt_Master Where Is_Active = 1 And CONVERT(date, receipt_date) = '" & CurrentIssueDate & "' ")

            Return _myDt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    'Public Function GetReport(ByVal From_Transaction_ID As String, ByVal To_Transaction_ID As String) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Try
    '        param.Add("From_Transaction_ID")
    '        param.Add("To_Transaction_ID")
    '        paramValues.Add(From_Transaction_ID)
    '        paramValues.Add(To_Transaction_ID)
    '        rst = objDataBase.FillResultDataSet("SP_ISSUE_MASTER_GET_REPORT", param, paramValues)
    '        Return rst
    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function GetReport(ByVal IssTransactionID As String) As Result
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
            paramValues.Add(IssTransactionID)
            rst = objDataBase.FillResultDataSet("SP_ISSUE_MASTER_GET_REPORT", param, paramValues)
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

    'Public Function getFinancialDate(ByVal IssueDate As Date) As DataSet
    '    Dim _ds As DataSet
    '    Try

    '        _ds = objDataBase.FillDataSet("SP_FINANCIAL_YEAR_MASTER_GET")
    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function getFinancialDate(ByVal IssueDate As Date) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("IssueDate")
            paramValues.Add(IssueDate)
            rst = objDataBase.FillResultDataSet("SP_FINANCIAL_YEAR_MASTER_GET", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetExpenseType(ByVal OriginID As String, ByVal Origin_Type As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@OriginID")
            paramValues.Add(OriginID)
            param.Add("@Origin_Type")
            paramValues.Add(Origin_Type)
            rst = objDataBase.FillResultDataSet("SP_GET_EXPENSE_TYPE_ISSUE_NOTE", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
  

    Public Function GetTransactionDateMax(ByVal Warehouse_ID As String, ByVal DocumentType As Integer) As DataTable
        Dim _myDt As New DataTable
        Try

            _myDt = objDataBase.QueryTable("Select MAX(Issue_Date) from Issue_Master Where Is_Active = 1 AND Warehouse_ID = '" & Warehouse_ID & "' AND Document_ID = '" & DocumentID & "' ")


            Return _myDt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
    Public Function GetTransactionDate(ByVal _TransDate As DateTime, ByVal Warehouse_ID As String, ByVal DocumentType As Integer) As DataTable
        Dim _myDt As New DataTable
        Try

            _myDt = objDataBase.QueryTable("SELECT LastIssueDate = (Select max(issue_Date) From ISSUE_MASTER Where Is_Active=1 and Issue_Date < '" & _TransDate & "' and Warehouse_ID = '" & Warehouse_ID & "' AND Document_ID = '" & DocumentType & "') ,NextIssueDate = (Select min(issue_Date) From ISSUE_MASTER Where Is_Active=1 and Issue_Date > '" & _TransDate & "' and Warehouse_ID = '" & Warehouse_ID & "' AND Document_ID = '" & DocumentType & "')")

            Return _myDt

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
    'Public Function GetTransactionDate(ByVal _TransDate As DateTime) As DataTable
    '    Dim _myDt As New DataTable
    '    Try

    '        _myDt = objDataBase.QueryTable("SELECT LastIssueDate = (Select max(issue_Date) From ISSUE_MASTER Where Is_Active=1 and Issue_Date < '" & _TransDate & "') ,NextIssueDate = (Select min(issue_Date) From ISSUE_MASTER Where Is_Active=1 and Issue_Date > '" & _TransDate & "')")

    '        Return _myDt

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function GetAMRTransactionIDListData(ByVal _prefix As String) As DataSet
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Prefix")
            paramValues.Add(_prefix)
            rst = objDataBase.FillResultDataSet("SP_ISSUE_GET_AMR_Transaction_ID_List", param, paramValues)
            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet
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
    Public Function GetIssueListStartupData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_ISSUE_LIST_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetTransHistoryStartUpData(ByVal User_ID As String, Optional ByVal Transaction As String = "") As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Trasnaction", SqlDbType.NVarChar).Value = Transaction
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_GET_TRANSCATION_HISTORY_REPORT_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetExpType() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_GET_STOCK_EXP_TYPE", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetProperty(ByVal User_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_GET_PROPERTY", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

#End Region

End Class
