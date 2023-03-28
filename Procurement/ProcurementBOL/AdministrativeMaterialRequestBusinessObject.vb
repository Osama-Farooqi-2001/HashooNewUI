Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Procurement.ProcurementDAL

Public Class AdministrativeMaterialRequestBusinessObject

#Region "Declarations"

    Private saBO As New SystemActivityBusinessObject()
    Private AMRDO As New AdministrativeMaterialRequestDataObject(Connections.Procurement)

    Private _AdministrativeMaterialRequisitionID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _MaterialRequiredDate As Nullable(Of Date)
    'Private _SourceRefNo As String
    'Private _Comment As String
    'Private _CurrencyID As Long
    Private _StatusID As Integer
    Private _Expenditure_Type_ID As Nullable(Of Integer)
    'Private _TotalPrice As Double
    'Private _IsBudgeted As Boolean
    Private _Department_For_Req As Integer
    Private _IsCatalogItem As Boolean
    'Private _IsOwnCRC As Boolean
    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _PreparedComment As String
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _StatusChangedByID As String
    Private _StatusChangedDate As Date
    Private _Approved1ByID As String
    Private _Approved1Date As Date
    Private _Approved1Comment As String
    Private _IsApproved1Approved As Boolean

    Private _IsDraftMode As Boolean
    Private _IsSaveMode As Boolean

    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2Comment As String
    Private _IsApproved2Approved As Boolean

    Private _Approved3ByID As String
    Private _Approved3Date As Date
    Private _Approved3Comment As String
    Private _IsApproved3Approved As Boolean

    Private _Approved4ByID As String
    Private _Approved4Date As Date
    Private _Approved4Comment As String
    Private _IsApproved4Approved As Boolean

    Private _Approved5ByID As String
    Private _Approved5Date As Date
    Private _Approved5Comment As String
    Private _IsApproved5Approved As Boolean

    Private _Approved6ByID As String
    Private _Approved6Date As Date
    Private _Approved6Comment As String
    Private _IsApproved6Approved As Boolean

    Private _Approved7ByID As String
    Private _Approved7Date As Date
    Private _Approved7Comment As String
    Private _IsApproved7Approved As Boolean

    Private _Approved8ByID As String
    Private _Approved8Date As Date
    Private _Approved8Comment As String
    Private _IsApproved8Approved As Boolean

    Private _Approved9ByID As String
    Private _Approved9Date As Date
    Private _Approved9Comment As String
    Private _IsApproved9Approved As Boolean

    Private _Approved10ByID As String
    Private _Approved10Date As Date
    Private _Approved10Comment As String
    Private _IsApproved10Approved As Boolean

    Private _Approved11ByID As String
    Private _Approved11Date As Date
    Private _IsApproved11Approved As Boolean

    Private _Approved12ByID As String
    Private _Approved12Date As Date
    Private _IsApproved12Approved As Boolean

    'Private _ReceivedByID As String
    'Private _ReceivedDate As Date
    'Private _ReceivedComment As String
    'Private _IsReceivedApproved As Boolean
    'Private _CRC_Code As String
    'Private _Deliver_To As String
    'Private _Sales_Tax_WH_Perc As Decimal
    'Private _Income_Tax_WH_Perc As Decimal
    Private _AMR_Type_ID As Integer
    Private _Employee_ID As Long
    ''-- Attachment Declarations
    Private _AMRAttachmentDetailID As Long
    Private _AMRAttachmentTypeID As Long
    Private _Attachment As String
    Private _AttachmentRefNo As String
    'Private _Justification As String
    Private _Category_Id As Long
    Private _ApprovalSequence As Integer
    Private _IsLastApproval As Boolean
    Private _SentTo As String
#End Region

#Region "Property AMRMaster"


#Region "Approval 12"

    Public Property Approved12ByID() As String
        Get
            Return _Approved12ByID
        End Get
        Set(ByVal value As String)
            _Approved12ByID = value
        End Set
    End Property

    Public Property Approved12Date() As Date
        Get
            Return _Approved12Date
        End Get
        Set(ByVal value As Date)
            _Approved12Date = value
        End Set
    End Property

    Public Property IsApproved12Approved() As Boolean
        Get
            Return Me._IsApproved12Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved12Approved = value
        End Set
    End Property

#End Region

#Region "Approval 11"

    Public Property Approved11ByID() As String
        Get
            Return _Approved11ByID
        End Get
        Set(ByVal value As String)
            _Approved11ByID = value
        End Set
    End Property

    Public Property Approved11Date() As Date
        Get
            Return _Approved11Date
        End Get
        Set(ByVal value As Date)
            _Approved11Date = value
        End Set
    End Property

    Public Property IsApproved11Approved() As Boolean
        Get
            Return Me._IsApproved11Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved11Approved = value
        End Set
    End Property

#End Region

#Region "Approval 10"

    Public Property Approved10ByID() As String
        Get
            Return _Approved10ByID
        End Get
        Set(ByVal value As String)
            _Approved10ByID = value
        End Set
    End Property

    Public Property Approved10Date() As Date
        Get
            Return _Approved10Date
        End Get
        Set(ByVal value As Date)
            _Approved10Date = value
        End Set
    End Property

    Public Property Approved10Comment() As String
        Get
            Return _Approved10Comment
        End Get
        Set(ByVal value As String)
            _Approved10Comment = value
        End Set
    End Property

    Public Property IsApproved10Approved() As Boolean
        Get
            Return Me._IsApproved10Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved10Approved = value
        End Set
    End Property

#End Region
    

    Public Property SentToID() As String
        Get
            Return _SentTo
        End Get
        Set(ByVal value As String)
            _SentTo = value
        End Set
    End Property
    Public Property Department_For_Req() As String
        Get
            Return _Department_For_Req
        End Get
        Set(ByVal value As String)
            _Department_For_Req = value
        End Set
    End Property
    Public Property Approved2ByID() As String
        Get
            Return _Approved2ByID
        End Get
        Set(ByVal value As String)
            _Approved2ByID = value
        End Set
    End Property

    Public Property IsLastApproval() As Boolean
        Get
            Return _IsLastApproval
        End Get
        Set(ByVal value As Boolean)
            _IsLastApproval = value
        End Set
    End Property

    Public Property IsDraftMode() As Boolean
        Get
            Return _IsDraftMode
        End Get
        Set(ByVal value As Boolean)
            _IsDraftMode = value
        End Set
    End Property

    Public Property IsSaveMode() As Boolean
        Get
            Return _IsSaveMode
        End Get
        Set(ByVal value As Boolean)
            _IsSaveMode = value
        End Set
    End Property

    Public Property Approved2Date() As Date
        Get
            Return _Approved2Date
        End Get
        Set(ByVal value As Date)
            _Approved2Date = value
        End Set
    End Property

    Public Property Approved2Comment() As String
        Get
            Return _Approved2Comment
        End Get
        Set(ByVal value As String)
            _Approved2Comment = value
        End Set
    End Property

    Public Property IsApproved2Approved() As Boolean
        Get
            Return Me._IsApproved2Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved2Approved = value
        End Set
    End Property

    Public Property Approved3ByID() As String
        Get
            Return _Approved3ByID
        End Get
        Set(ByVal value As String)
            _Approved3ByID = value
        End Set
    End Property

    Public Property Approved3Date() As Date
        Get
            Return _Approved3Date
        End Get
        Set(ByVal value As Date)
            _Approved3Date = value
        End Set
    End Property

    Public Property Approved3Comment() As String
        Get
            Return _Approved3Comment
        End Get
        Set(ByVal value As String)
            _Approved3Comment = value
        End Set
    End Property

    Public Property IsApproved3Approved() As Boolean
        Get
            Return Me._IsApproved3Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved3Approved = value
        End Set
    End Property

    Public Property Approved4ByID() As String
        Get
            Return _Approved4ByID
        End Get
        Set(ByVal value As String)
            _Approved4ByID = value
        End Set
    End Property

    Public Property Approved4Date() As Date
        Get
            Return _Approved4Date
        End Get
        Set(ByVal value As Date)
            _Approved4Date = value
        End Set
    End Property

    Public Property Approved4Comment() As String
        Get
            Return _Approved4Comment
        End Get
        Set(ByVal value As String)
            _Approved4Comment = value
        End Set
    End Property

    Public Property IsApproved4Approved() As Boolean
        Get
            Return Me._IsApproved4Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved4Approved = value
        End Set
    End Property

    Public Property Approved5ByID() As String
        Get
            Return _Approved5ByID
        End Get
        Set(ByVal value As String)
            _Approved5ByID = value
        End Set
    End Property

    Public Property Approved5Date() As Date
        Get
            Return _Approved5Date
        End Get
        Set(ByVal value As Date)
            _Approved5Date = value
        End Set
    End Property

    Public Property Approved5Comment() As String
        Get
            Return _Approved5Comment
        End Get
        Set(ByVal value As String)
            _Approved5Comment = value
        End Set
    End Property

    Public Property IsApproved5Approved() As Boolean
        Get
            Return Me._IsApproved5Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved5Approved = value
        End Set
    End Property

    Public Property Approved6ByID() As String
        Get
            Return _Approved6ByID
        End Get
        Set(ByVal value As String)
            _Approved6ByID = value
        End Set
    End Property

    Public Property Approved6Date() As Date
        Get
            Return _Approved6Date
        End Get
        Set(ByVal value As Date)
            _Approved6Date = value
        End Set
    End Property

    Public Property Approved6Comment() As String
        Get
            Return _Approved6Comment
        End Get
        Set(ByVal value As String)
            _Approved6Comment = value
        End Set
    End Property

    Public Property IsApproved6Approved() As Boolean
        Get
            Return Me._IsApproved6Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved6Approved = value
        End Set
    End Property

    Public Property Approved7ByID() As String
        Get
            Return _Approved7ByID
        End Get
        Set(ByVal value As String)
            _Approved7ByID = value
        End Set
    End Property

    Public Property Approved7Date() As Date
        Get
            Return _Approved7Date
        End Get
        Set(ByVal value As Date)
            _Approved7Date = value
        End Set
    End Property

    Public Property Approved7Comment() As String
        Get
            Return _Approved7Comment
        End Get
        Set(ByVal value As String)
            _Approved7Comment = value
        End Set
    End Property

    Public Property IsApproved7Approved() As Boolean
        Get
            Return Me._IsApproved7Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved7Approved = value
        End Set
    End Property

    Public Property Approved8ByID() As String
        Get
            Return _Approved8ByID
        End Get
        Set(ByVal value As String)
            _Approved8ByID = value
        End Set
    End Property

    Public Property Approved8Date() As Date
        Get
            Return _Approved8Date
        End Get
        Set(ByVal value As Date)
            _Approved8Date = value
        End Set
    End Property

    Public Property Approved8Comment() As String
        Get
            Return _Approved8Comment
        End Get
        Set(ByVal value As String)
            _Approved8Comment = value
        End Set
    End Property

    Public Property IsApproved8Approved() As Boolean
        Get
            Return Me._IsApproved8Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved8Approved = value
        End Set
    End Property

    Public Property Approved9ByID() As String
        Get
            Return _Approved9ByID
        End Get
        Set(ByVal value As String)
            _Approved9ByID = value
        End Set
    End Property

    Public Property Approved9Date() As Date
        Get
            Return _Approved9Date
        End Get
        Set(ByVal value As Date)
            _Approved9Date = value
        End Set
    End Property

    Public Property Approved9Comment() As String
        Get
            Return _Approved9Comment
        End Get
        Set(ByVal value As String)
            _Approved9Comment = value
        End Set
    End Property

    Public Property IsApproved9Approved() As Boolean
        Get
            Return Me._IsApproved9Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved9Approved = value
        End Set
    End Property



    Public Property AdministrativeMaterialRequisitionID() As Long
        Get
            Return _AdministrativeMaterialRequisitionID
        End Get
        Set(ByVal value As Long)
            _AdministrativeMaterialRequisitionID = value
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

    Public Property TransactionDate() As Date
        Get
            Return _TransactionDate
        End Get
        Set(ByVal value As Date)
            _TransactionDate = value
        End Set
    End Property

    Public Property MaterialRequiredDate() As Nullable(Of Date)
        Get
            Return _MaterialRequiredDate
        End Get
        Set(ByVal value As Nullable(Of Date))
            _MaterialRequiredDate = value
        End Set
    End Property

    'Public Property SourceRefNo() As String
    '    Get
    '        Return _SourceRefNo
    '    End Get
    '    Set(ByVal value As String)
    '        _SourceRefNo = value
    '    End Set
    'End Property

    'Public Property Comment() As String
    '    Get
    '        Return _Comment
    '    End Get
    '    Set(ByVal value As String)
    '        _Comment = value
    '    End Set
    'End Property

    'Public Property CurrencyID() As Long
    '    Get
    '        Return _CurrencyID
    '    End Get
    '    Set(ByVal value As Long)
    '        _CurrencyID = value
    '    End Set
    'End Property

    'Public Property TotalPrice() As Double
    '    Get
    '        Return _TotalPrice
    '    End Get
    '    Set(ByVal value As Double)
    '        _TotalPrice = value
    '    End Set
    'End Property

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
        End Set
    End Property

    Public Property ExpenditureTypeID() As Nullable(Of Integer)
        Get
            Return _Expenditure_Type_ID
        End Get
        Set(ByVal value As Nullable(Of Integer))
            _Expenditure_Type_ID = value
        End Set
    End Property

    Public Property PreparedByID() As String
        Get
            Return _PreparedByID
        End Get
        Set(ByVal value As String)
            _PreparedByID = value
        End Set
    End Property

    Public Property PreparedDate() As Date
        Get
            Return _PreparedDate
        End Get
        Set(ByVal value As Date)
            _PreparedDate = value
        End Set
    End Property

    Public Property PreparedComment() As String
        Get
            Return _PreparedComment
        End Get
        Set(ByVal value As String)
            _PreparedComment = value
        End Set
    End Property

    Public Property ModifiedByID() As String
        Get
            Return _ModifiedByID
        End Get
        Set(ByVal value As String)
            _ModifiedByID = value
        End Set
    End Property

    Public Property ModifiedDate() As Date
        Get
            Return _ModifiedDate
        End Get
        Set(ByVal value As Date)
            _ModifiedDate = value
        End Set
    End Property

    Public Property StatusChangedByID() As String
        Get
            Return _StatusChangedByID
        End Get
        Set(ByVal value As String)
            _StatusChangedByID = value
        End Set
    End Property

    Public Property StatusChangedDate() As Date
        Get
            Return _StatusChangedDate
        End Get
        Set(ByVal value As Date)
            _StatusChangedDate = value
        End Set
    End Property

    Public Property Approved1ByID() As String
        Get
            Return _Approved1ByID
        End Get
        Set(ByVal value As String)
            _Approved1ByID = value
        End Set
    End Property

    Public Property Approved1Date() As Date
        Get
            Return _Approved1Date
        End Get
        Set(ByVal value As Date)
            _Approved1Date = value
        End Set
    End Property

    Public Property Approved1Comment() As String
        Get
            Return _Approved1Comment
        End Get
        Set(ByVal value As String)
            _Approved1Comment = value
        End Set
    End Property

    Public Property IsApproved1Approved() As Boolean
        Get
            Return Me._IsApproved1Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved1Approved = value
        End Set
    End Property


    'Public Property IsBudgeted() As Boolean
    '    Get
    '        Return Me._IsBudgeted
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _IsBudgeted = value
    '    End Set
    'End Property

    Public Property IsCatalogItem() As Boolean
        Get
            Return Me._IsCatalogItem
        End Get
        Set(ByVal value As Boolean)
            _IsCatalogItem = value
        End Set
    End Property


    'Public Property IsOwnCRC() As Boolean
    '    Get
    '        Return Me._IsOwnCRC
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _IsOwnCRC = value
    '    End Set
    'End Property

    'Public Property CRCCode() As String
    '    Get
    '        Return _CRC_Code
    '    End Get
    '    Set(ByVal value As String)
    '        _CRC_Code = value
    '    End Set
    'End Property

    'Public Property DeliverTo() As String
    '    Get
    '        Return _Deliver_To
    '    End Get
    '    Set(ByVal value As String)
    '        _Deliver_To = value
    '    End Set
    'End Property


    Public Property EmployeeID() As Long
        Get
            Return _Employee_ID
        End Get
        Set(ByVal value As Long)
            _Employee_ID = value
        End Set
    End Property

    'Public Property Sales_Tax_WH_Perc As Decimal
    '    Get
    '        Return _Sales_Tax_WH_Perc
    '    End Get
    '    Set(ByVal value As Decimal)
    '        _Sales_Tax_WH_Perc = value
    '    End Set
    'End Property
    'Public Property Income_Tax_WH_Perc As Decimal
    '    Get
    '        Return _Income_Tax_WH_Perc
    '    End Get
    '    Set(ByVal value As Decimal)
    '        _Income_Tax_WH_Perc = value
    '    End Set
    'End Property

    Public Property AMR_Type_ID As Integer
        Get
            Return _AMR_Type_ID
        End Get
        Set(ByVal value As Integer)
            _AMR_Type_ID = value
        End Set
    End Property

    Public Property ApprovalSequence As Integer
        Get
            Return _ApprovalSequence
        End Get
        Set(ByVal value As Integer)
            _ApprovalSequence = value
        End Set
    End Property

    'Public Property Justification As String
    '    Get
    '        Return _Justification
    '    End Get
    '    Set(ByVal value As String)
    '        _Justification = value
    '    End Set
    'End Property

    Public Property Category_Id As Long
        Get
            Return _Category_Id
        End Get
        Set(ByVal value As Long)
            _Category_Id = value
        End Set
    End Property
    'Public Property Is_TechnicalAssessment As Boolean
    '    Get
    '        Return _Is_TechnicalAssessment
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _Is_TechnicalAssessment = value
    '    End Set
    'End Property

    'Public Property Is_Initiator_Reviewed_TA As Boolean
    '    Get
    '        Return _Is_Initiator_Reviewed_TA
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _Is_Initiator_Reviewed_TA = value
    '    End Set
    'End Property

    'Public Property IsVerified() As Boolean
    '    Get
    '        Return _IsVerified
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _IsVerified = value
    '    End Set
    'End Property
    'Public Property IsRejected() As Boolean
    '    Get
    '        Return _Rejected
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _Rejected = value
    '    End Set
    'End Property

#End Region

#Region "Property Attachment"

    Public Property AMRAttachmentDetailID() As Long
        Get
            Return _AMRAttachmentDetailID
        End Get
        Set(ByVal value As Long)
            _AMRAttachmentDetailID = value
        End Set
    End Property

    Public Property AMRAttachmentTypeID() As Long
        Get
            Return _AMRAttachmentTypeID
        End Get
        Set(ByVal value As Long)
            _AMRAttachmentTypeID = value
        End Set
    End Property

    Public Property Attachment() As String
        Get
            Return _Attachment
        End Get
        Set(ByVal value As String)
            _Attachment = value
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

#End Region

#Region "Procedure"

    Public Function DualApprovalCheck(ByVal Transaction_ID As String, ByVal ApprovalSequence As Integer, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer) As Result
        Return AMRDO.DualApprovalCheck(Transaction_ID, ApprovalSequence, Branch_ID, Employee_ID)
    End Function

    Public Function CheckSameOrderFor(ByVal ItemID As String, ByVal OrderForID As Long) As Result
        Return AMRDO.CheckSameOrderFor(ItemID, OrderForID)
    End Function

    Public Function GetStartUpData(ByVal userid As String) As Result
        Return AMRDO.GetStartUpData(userid)
    End Function

    Public Function GetPrType(ByVal is_Catalog As Boolean) As Result
        Return AMRDO.GetPrType(is_Catalog)
    End Function
    'hussain code for cer type Aug-22
    Public Function GetCerType(Optional ByVal TypeID As Integer = 8) As Result
        Return AMRDO.GetCerType(TypeID)
    End Function
    'end my code (hussain Aug-22)

    Public Function GET_SELECTED_ITEM_LIST(ByVal is_Catalog As Boolean, ByVal ItemIds As String, ByVal Expenditure_type As String, ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal SupplierIDs As String, ByVal CatalogIDs As String, ByVal Catalog_Item_Detail_ID As String, ByVal AddItemButtonID As Integer, ByVal AMRID As Integer) As Result
        Return AMRDO.GET_SELECTED_ITEM_LIST(is_Catalog, ItemIds, Expenditure_type, Property_ID, Department_ID, SupplierIDs, CatalogIDs, Catalog_Item_Detail_ID, AddItemButtonID, AMRID)
    End Function

    Public Function GetPRSuspendedName(ByVal Property_ID As Integer, ByVal Transaction_ID As String) As Result

        Return AMRDO.GetPRSuspendedName(Property_ID, Transaction_ID)

    End Function

    Public Function Getprtypeselection(ByVal RequiredForDate As DateTime) As Result
        Return AMRDO.Getprtypeselection(RequiredForDate)
    End Function

    Public Function GET_IS_PERECIABLE_ITEM(ByVal Is_Catalog As Boolean, ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Return AMRDO.GET_IS_PERECIABLE_ITEM(Is_Catalog, Property_ID, Department_ID)
    End Function
    Public Function SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(ByVal PRID As Integer, ByVal Is_Catalog As Boolean, ByVal Category_ID As Integer) As Result
        Return AMRDO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(PRID, Is_Catalog, Category_ID)
    End Function
    Public Function GetDetailStartUpData() As Result
        Return AMRDO.GetDetailStartUpData()
    End Function

    Public Function GetExistsUserInApprovalWorkflowSetup(ByVal Branch_ID As Integer, ByVal Iscatalogue As Boolean, ByVal Isbudgeted As Boolean, ByVal Expenditure_type_id As Integer, ByVal Amr_Type_ID As Integer, ByVal Employee_ID As Integer, ByVal PR_ID As Integer, ByVal Prepared_By_ID As String) As Result
        Return AMRDO.GetExistsUserInApprovalWorkflowSetup(Branch_ID, Iscatalogue, Isbudgeted, Expenditure_type_id, Amr_Type_ID, Employee_ID, Prepared_By_ID, PR_ID)
    End Function

    Public Function GetItemData(ByVal CategoryID As Long) As Result
        Return AMRDO.GetItemData(CategoryID)
    End Function

    Public Function GetItemData(ByVal ItemID As String, ByVal CatalogID As Long) As Result
        Return AMRDO.GetItemData(ItemID, CatalogID)
    End Function

    'Public Function InsertAttachmentRecord() As Result
    '    Dim params As New ArrayList

    '    params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", Me.AdministrativeMaterialRequisitionID))
    '    params.Add(New SqlParameter("@AMR_Attachment_Type_ID", Me.AMRAttachmentTypeID))
    '    params.Add(New SqlParameter("@Attachment", Me.Attachment))
    '    params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))
    '    params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))

    '    Return AMRDO.InsertAttachmentRecord(params)

    'End Function

    Public Function SentBackToInitiator(ByVal SentBack As Boolean, ByVal LastApproved As Boolean, ByVal User_ID As String, ByVal AMRID As Integer, ByVal SentComments As String) As Result
        Return AMRDO.SentBackToInitiator(SentBack, LastApproved, User_ID, AMRID, SentComments)
    End Function

    Public Function SentBackToInitiatorEmailAddress(ByVal SentBack As Boolean, ByVal LastApproved As Boolean, ByVal User_ID As String, ByVal AMRID As Integer, ByVal SentComments As String) As Result
        Return AMRDO.SentBackToInitiatorEmailAddress(SentBack, LastApproved, User_ID, AMRID, SentComments)
    End Function


    Public Function GetAttachmentDetailData(ByVal AMRID As Integer) As Result
        Return AMRDO.GetAttachmentDetailData(AMRID)
    End Function

    Public Function UpdateAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@AMR_Attachment_Detail_ID", Me.AMRAttachmentDetailID))
        params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", Me.AdministrativeMaterialRequisitionID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return AMRDO.UpdateAttachmentRecord(params)

    End Function

    ''Public Function InsertRecord(ByVal dtAMRItemDetail As DataTable, ByVal dtOutsourceServiceDetail As DataTable, ByVal userID As String, ByVal AMRFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
    Public Function InsertRecord(ByVal dtAMRItemDetail As DataTable, ByVal dtAMRAttachmentDetail As DataTable, ByVal userID As String, ByVal AMRFormID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal BranchID As Integer, ByVal isCatalog As Boolean, ByVal Expense_Type_ID As Integer, ByVal is_Budgeted As Boolean, ByVal Total_Price As Decimal, ByVal Activity_Type_ID As Integer, ByVal Department_Id As String, ByVal Comments As String, Optional ByVal CER_Type_ID As Integer = 0) As Result

        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try
            Dim ItemDetail = New SqlParameter("@ItemDetails", dtAMRItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@AttachmentDetail", dtAMRAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@AMR_Type_ID", Me.AMR_Type_ID))
            params.Add(New SqlParameter("@Material_Required_Date", IIf(Not Me.MaterialRequiredDate Is Nothing, MaterialRequiredDate, Nothing)))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))
            params.Add(New SqlParameter("@Is_CatalogItem", Me.IsCatalogItem))
            params.Add(New SqlParameter("@Category_Id", Me.Category_Id))
            params.Add(New SqlParameter("@Budgeted_Value", 0))
            params.Add(New SqlParameter("@Branch_ID", BranchID))
            params.Add(New SqlParameter("@IsCatalog", isCatalog))
            params.Add(New SqlParameter("@Expense_Type", Expense_Type_ID))
            params.Add(New SqlParameter("@p_isbudgted", is_Budgeted))
            params.Add(New SqlParameter("@p_Total_Price", Total_Price))
            params.Add(New SqlParameter("@p_Department_ID", Department_Id))
            params.Add(New SqlParameter("@p_Department_Req_ID", Department_For_Req))
            params.Add(New SqlParameter("@Comments", Comments))
            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))
            params.Add(New SqlParameter("@cerTypeId", CER_Type_ID)) 'hussain code for cer type Aug-22
            params.Add(ItemDetail)
            params.Add(AttachmentDetail)
            Dim rst As Result = AMRDO.InsertMasterRecord(params)

            If rst.IsSuccessful Then
                Dim rst1 As Result
                rst1 = saBO.InsertRecord(userID, rst.Identity, AMRFormID, Activity_Type_ID, sentTo, sentComments, "E", RoutingReason)
                If Not rst1.IsSuccessful Then
                    con.Close()
                    Return rst
                End If
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Private Function GetAMRBudgetDetailParams(ByVal AMRID As Long, ByVal Budget_Balance_Amount As Decimal) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", AMRID))
        params.Add(New SqlParameter("@Budget_Balance_Amount", Budget_Balance_Amount))
        Return params
    End Function

    Public Function UpdateRecordVersion(ByVal dtAMRItemDetail As DataTable, ByVal dtAMRAttachmentDetail As DataTable, ByVal userID As String, ByVal AMRFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Is_lastApproval As Boolean, ByVal Activity_Type_ID As Integer, ByVal Comments As String, ByVal CERType As Integer) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try
            Dim ItemDetail = New SqlParameter("@ItemDetails", dtAMRItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@AttachmentDetail", dtAMRAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured
            params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", Me.AdministrativeMaterialRequisitionID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@AMR_Type_ID", Me.AMR_Type_ID))
            params.Add(New SqlParameter("@Material_Required_Date", IIf(Not Me.MaterialRequiredDate Is Nothing, MaterialRequiredDate, Nothing)))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Is_CatalogItem", Me.IsCatalogItem))

            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            End If

            If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
                params.Add(New SqlParameter("@IsApproved1Approved", Me.IsApproved1Approved))
            End If

            If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
                params.Add(New SqlParameter("@IsApproved2Approved", Me.IsApproved2Approved))
            End If

            If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.Approved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.Approved3Date))
                params.Add(New SqlParameter("@Approved3_Comment", Me.Approved3Comment))
                params.Add(New SqlParameter("@IsApproved3Approved", Me.IsApproved3Approved))
            End If
            params.Add(New SqlParameter("@Category_Id", Me.Category_Id))
            params.Add(New SqlParameter("@p_Department_Req_ID", Department_For_Req))
            params.Add(New SqlParameter("@p_Expense_type_id", Expence_type_ID))
            params.Add(New SqlParameter("@p_Is_Budgeted", is_budgeted))
            params.Add(New SqlParameter("@p_Total_Price", PR_Total_Value))
            params.Add(New SqlParameter("@Comments", Comments))
            params.Add(New SqlParameter("@CERType", CERType))
            params.Add(ItemDetail)
            params.Add(AttachmentDetail)

            con.Open()
            Dim rst As Result = AMRDO.UpdateMasterRecordVersion(params)

            If rst.IsSuccessful Then

                Dim rst1 As Result
                rst1 = saBO.InsertRecord(userID, AdministrativeMaterialRequisitionID, AMRFormID, Activity_Type_ID, sentTo, sentComments, "E", RoutingReason)
                If Not rst1.IsSuccessful Then
                    con.Close()
                    Return rst
                End If

                con.Close()
                Return rst

            End If

            If Not rst.IsSuccessful Then

                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdatePRClosed(ByVal PR_ID As Integer, ByVal Emplyee_ID As Integer, ByVal is_Closed As Boolean, ByVal dtClosureAMRItemDetail As DataTable) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try

            con.Open()

            Dim AttachmentDetail = New SqlParameter("@AttachmentDetail", dtClosureAMRItemDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured

            params.Add(New SqlParameter("@PR_ID", PR_ID))
            params.Add(New SqlParameter("@p_IsClosed", is_Closed))
            params.Add(New SqlParameter("@p_LoginUser_ID", Emplyee_ID))
            params.Add(AttachmentDetail)

            Dim rst As Result = AMRDO.UpdatePRClosed(params)

            If rst.IsSuccessful Then

                con.Close()
                Return rst

            End If

            If Not rst.IsSuccessful Then

                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateRecord(ByVal userID As String, ByVal AMRFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Is_lastApproval As Boolean, ByVal Activity_Type_ID As Integer, ByVal Major_Group_Category_ID As Integer, ByVal dtAMRItemDetail As DataTable, ByVal dtAMRAttachmentDetail As DataTable) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try
            Dim ItemDetail = New SqlParameter("@ItemDetails", dtAMRItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@AttachmentDetail", dtAMRAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured
            params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", Me.AdministrativeMaterialRequisitionID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@AMR_Type_ID", Me.AMR_Type_ID))
            params.Add(New SqlParameter("@Material_Required_Date", IIf(Not Me.MaterialRequiredDate Is Nothing, MaterialRequiredDate, Nothing)))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Is_CatalogItem", Me.IsCatalogItem))
            params.Add(New SqlParameter("@IsDraftMode", Me.IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", Me.IsSaveMode))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            End If

            If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
                params.Add(New SqlParameter("@IsApproved1Approved", Me.IsApproved1Approved))
            End If

            If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
                params.Add(New SqlParameter("@IsApproved2Approved", Me.IsApproved2Approved))
            End If

            If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.Approved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.Approved3Date))
                params.Add(New SqlParameter("@Approved3_Comment", Me.Approved3Comment))
                params.Add(New SqlParameter("@IsApproved3Approved", Me.IsApproved3Approved))
            End If

            If Me.Approved4ByID <> String.Empty And Me.Approved4ByID <> "" Then
                params.Add(New SqlParameter("@Approved4_By_ID", Me.Approved4ByID))
                params.Add(New SqlParameter("@Approved4_Date", Me.Approved4Date))
                params.Add(New SqlParameter("@Approved4_Comment", Me.Approved4Comment))
                params.Add(New SqlParameter("@IsApproved4Approved", Me.IsApproved4Approved))
            End If

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@Approved5_Comment", Me.Approved5Comment))
                params.Add(New SqlParameter("@IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@Approved6_Comment", Me.Approved6Comment))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@Approved7_Comment", Me.Approved7Comment))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@Approved8_Comment", Me.Approved8Comment))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@Approved9_Comment", Me.Approved9Comment))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
                params.Add(New SqlParameter("@Approved10_Comment", Me.Approved10Comment))
                params.Add(New SqlParameter("@IsApproved10Approved", Me.IsApproved10Approved))
            End If

            If Me.Approved11ByID <> String.Empty And Me.Approved11ByID <> "" Then
                params.Add(New SqlParameter("@Approved11_By_ID", Me.Approved11ByID))
                params.Add(New SqlParameter("@Approved11_Date", Me.Approved11Date))
                params.Add(New SqlParameter("@IsApproved11Approved", Me.IsApproved11Approved))
            End If

            If Me.Approved12ByID <> String.Empty And Me.Approved12ByID <> "" Then
                params.Add(New SqlParameter("@Approved12_By_ID", Me.Approved12ByID))
                params.Add(New SqlParameter("@Approved12_Date", Me.Approved12Date))
                params.Add(New SqlParameter("@IsApproved12Approved", Me.IsApproved12Approved))
            End If

            params.Add(New SqlParameter("@Total_price", PR_Total_Value))
            params.Add(ItemDetail)
            params.Add(AttachmentDetail)

            con.Open()

            Dim rst As Result = AMRDO.UpdateMasterRecord(params)

            Dim LastApproval As Boolean
            If rst.IsSuccessful Then

                rst = GetApprovalSequenceAftertheApproval(Branch_ID, Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, (Approval_Sequence + 1), Major_Group_Category_ID)

                Dim rst1 As Result = GetApprovalSequenceAftertheApproval(Branch_ID, Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, (Approval_Sequence), Major_Group_Category_ID)

                If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                    LastApproval = rst1.ResultSet.Tables(0).Rows(0)(1)
                End If

                Dim ApprovaSeque As Integer
                Dim AmrID As Integer
                If (LastApproval = False) Then

                    Dim Employee_ID As Integer

                    If IsDraftMode = True Then
                        Employee_ID = sentTo
                    ElseIf IsSaveMode = True Then
                        Employee_ID = rst.ResultSet.Tables(0).Rows(0)(2)
                        SentToID = Employee_ID
                    End If

                    If (ApprovaSeque <> Approval_Sequence And AmrID <> AdministrativeMaterialRequisitionID) Then
                        rst = ForwardByUserSelection(userID, Me.AdministrativeMaterialRequisitionID, AMRFormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, "E", RoutingReason)
                        ApprovaSeque = Approval_Sequence
                        AmrID = AdministrativeMaterialRequisitionID
                    End If

                Else
                    rst = GetEmployeeForSecondLevelCategory(Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, Category_Id, Branch_ID)
                    Dim EmployeeID As Integer = rst.ResultSet.Tables(0).Rows(0)(1)
                    SentToID = EmployeeID
                    rst = ForwardByUserSelection(userID, Me.AdministrativeMaterialRequisitionID, AMRFormID, sentTo, sentComments, EmployeeID, 23, "E", 12)
                    Return saBO.UpdateIsLastApproval(AdministrativeMaterialRequisitionID, LastApproval)

                End If

                If Not rst.IsSuccessful Then
                    con.Close()
                    Return rst
                Else
                    con.Close()
                    Return rst
                End If
            End If
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdatePRStatus(ByVal PO_ID As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try
            params.Add(New SqlParameter("@PO_ID", PO_ID))

            con.Open()

            Dim rst As Result = AMRDO.UpdatePRStatus(params)
            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateStatusForCancelPR(ByVal AMRID As Long, ByVal User_To As String, ByVal Comments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Administrative_Material_Requisition_ID", AMRID))
            params.Add(New SqlParameter("@User_Id", User_To))


            If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
                params.Add(New SqlParameter("@IsApproved1Approved", Me.IsApproved1Approved))
            End If

            If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
                params.Add(New SqlParameter("@IsApproved2Approved", Me.IsApproved2Approved))
            End If

            If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.Approved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.Approved3Date))
                params.Add(New SqlParameter("@Approved3_Comment", Me.Approved3Comment))
                params.Add(New SqlParameter("@IsApproved3Approved", Me.IsApproved3Approved))
            End If

            If Me.Approved4ByID <> String.Empty And Me.Approved4ByID <> "" Then
                params.Add(New SqlParameter("@Approved4_By_ID", Me.Approved4ByID))
                params.Add(New SqlParameter("@Approved4_Date", Me.Approved4Date))
                params.Add(New SqlParameter("@Approved4_Comment", Me.Approved4Comment))
                params.Add(New SqlParameter("@IsApproved4Approved", Me.IsApproved4Approved))
            End If

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@Approved5_Comment", Me.Approved5Comment))
                params.Add(New SqlParameter("@IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@Approved6_Comment", Me.Approved6Comment))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@Approved7_Comment", Me.Approved7Comment))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@Approved8_Comment", Me.Approved8Comment))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@Approved9_Comment", Me.Approved9Comment))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
                params.Add(New SqlParameter("@Approved10_Comment", Me.Approved10Comment))
                params.Add(New SqlParameter("@IsApproved10Approved", Me.IsApproved10Approved))
            End If

            If Me.Approved11ByID <> String.Empty And Me.Approved11ByID <> "" Then
                params.Add(New SqlParameter("@Approved11_By_ID", Me.Approved11ByID))
                params.Add(New SqlParameter("@Approved11_Date", Me.Approved11Date))
                params.Add(New SqlParameter("@IsApproved11Approved", Me.IsApproved11Approved))
            End If

            If Me.Approved12ByID <> String.Empty And Me.Approved12ByID <> "" Then
                params.Add(New SqlParameter("@Approved12_By_ID", Me.Approved12ByID))
                params.Add(New SqlParameter("@Approved12_Date", Me.Approved12Date))
                params.Add(New SqlParameter("@IsApproved12Approved", Me.IsApproved12Approved))
            End If

            params.Add(New SqlParameter("@Sent_Comments", Comments))
            con.Open()

            Dim rst As Result = AMRDO.UpdateStatusForCancelPR(params)
            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function SentBackForInitiator(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result

        Return saBO.SentBackForInitiator(AMRID, User_To, sentTo, sentComments)

    End Function

    'Public Function UpdateStatusForCancelPR(ByVal AMRID As Long, ByVal User_To As String) As Result

    '    Return saBO.UpdateStatusForCancelPR(AMRID, User_To)

    'End Function

    Public Function GetDesignation(ByVal User_Id As String) As Result

        Return saBO.GetDesignation(User_Id)

    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal AMRID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal Employee_ID As String, ByVal Activity_Type_ID As Integer, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result

        Return saBO.InsertRecord(UserID, AMRID, FormID, Activity_Type_ID, Employee_ID, sentComments, Sent_To_Type, RoutingReason)

    End Function

    Public Function GetApprovalSequenceAftertheApproval(ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Major_Group_Category_ID As Integer) As Result
        Return AMRDO.GetApprovalSequenceAftertheApproval(Branch_ID, Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, Approval_Sequence, Major_Group_Category_ID)
    End Function
    Public Function GetAttachmentPR(ByVal Administrative_Material_Requisition_ID As Integer) As Result
        Return AMRDO.GetAttachmentPR(Administrative_Material_Requisition_ID)
    End Function

    Public Function GetLastApproval(ByVal PR_ID As Integer) As Result
        Return AMRDO.GetLastApproval(PR_ID)
    End Function

    Public Function GetEmployeeForSecondLevelCategory(ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Branch_ID As Integer) As Result
        Return AMRDO.GetEmployeeForSecondLevelCategory(Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, Approval_Sequence, Branch_ID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, 2, sentTo, sentComments, "E")
    End Function

    Public Function InsertDataProcurementActivityMaster(ByVal PO_Transaction_ID As String, ByVal user_ID As String, ByVal ActivityType_ID As Integer, ByVal Reason_ID As Integer, ByVal Sent_Comments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = AMRDO.GetConnection()
        Try

            con.Open()
            params.Add(New SqlParameter("@Transaction_ID", PO_Transaction_ID))
            params.Add(New SqlParameter("@User_ID", user_ID))
            params.Add(New SqlParameter("@ActivityType_ID", ActivityType_ID))
            params.Add(New SqlParameter("@Reason_ID", Reason_ID))
            params.Add(New SqlParameter("@Sent_Comments", Sent_Comments))
            Dim rst As Result = AMRDO.InsertDataProcurementActivityMaster(params)

            If rst.IsSuccessful Then

                con.Close()
                Return rst

            End If

            If Not rst.IsSuccessful Then

                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments, "E")
    End Function

    Public Function GetAMRData(ByVal Transaction_ID As String, ByVal User_ID As String) As Result
        Return AMRDO.GetAMRData(Transaction_ID, User_ID)
    End Function
    Public Function CheckApprovalHierarchy(ByVal ApprovalCount As String) As Result
        Return AMRDO.CheckApprovalHierarchy(ApprovalCount)
    End Function
    Public Function GetCatalogItems(ByVal Checked As Boolean, ByVal CategoryID As Integer, ByVal Itemids As String, ByVal SecondLevel As Integer, ByVal Form_Id As Integer, ByVal Row_Index As Integer, ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Return AMRDO.GetCatalogItems(Checked, CategoryID, Itemids, SecondLevel, Form_Id, Row_Index, Property_ID, Department_ID)
    End Function

    Public Function GetSearchItemPRClone(ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Item_Name As String) As Result
        Return AMRDO.GetSearchItemPRClone(Property_ID, Department_ID, Item_Name)
    End Function

    Public Function GetCategoryIDByItemSearch(ByVal Item_ID As String, ByVal Category_ID As String) As Result
        Return AMRDO.GetCategoryIDByItemSearch(Item_ID, Category_ID)
    End Function

    Public Function GetItemSearchCatNonCat(ByVal Is_Catalogue As Boolean, ByVal User_ID As String, ByVal Category_Id As String) As Result
        Return AMRDO.GetItemSearchCatNonCat(Is_Catalogue, User_ID, Category_Id)
    End Function

    Public Function PRCloneByPRID(ByVal PRID As Integer) As Result
        Return AMRDO.PRCloneByPRID(PRID)
    End Function

    Public Function GetCatalogSearchItem(ByVal catalogID As Boolean, ByVal ItemID As String, ByVal SecondLevel As Integer, ByVal Branch_Id As Integer) As Result
        Return AMRDO.GetCatalogSearchItem(catalogID, ItemID, SecondLevel, Branch_Id)
    End Function

    Public Function GetItemByPRClone(ByVal Property_ID As Integer, ByVal Department_ID As Integer) As Result
        Return AMRDO.GetItemByPRClone(Property_ID, Department_ID)
    End Function

    Public Function GETITEMBYCATEGORY(ByVal Checked As Boolean, ByVal CategoryID As Integer, ByVal Itemids As String, ByVal SecondLevel As Integer, ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Form_ID As Integer, ByVal Row_Index As Integer) As Result
        Return AMRDO.GETITEMBYCATEGORY(Checked, CategoryID, Itemids, SecondLevel, Property_ID, Department_ID, Form_ID, Row_Index)
    End Function
    Public Function GetCategory(ByVal secondlevel As Integer) As Result
        Return AMRDO.GetCategory(secondlevel)
    End Function

    Public Function GetItemListOnGridView(ByVal isCatalog As Boolean, ByVal ItemIDs As String) As Result
        Return AMRDO.GetItemListOnGridView(isCatalog, ItemIDs)
    End Function

    Public Function GetAMRData(ByVal AMRID As Long, ByVal User_ID As String) As Result
        Return AMRDO.GetAMRData(AMRID, User_ID)
    End Function

    Public Function GetSupervisor(ByVal Emp_ID As String) As Result
        Return AMRDO.GetSupervisor(Emp_ID)
    End Function

    Public Function Getvalue(ByVal propertyid As Integer, ByVal userID As String) As Result
        Return AMRDO.Getvalue(propertyid, userID)
    End Function
    Public Function GetItemCategoryData() As Result
        Return AMRDO.GetItemCategoryData()
    End Function

    Public Function LoadItemCostEstimationDetail(ByVal PRID As Integer, ByVal Branch_ID As Integer, ByVal Req_Dep_ID As Integer) As Result

        Return AMRDO.LoadItemCostEstimationDetail(PRID, Req_Dep_ID, Branch_ID)
    End Function

    Public Function GetAMRReport(ByVal TransactionID As String) As Result
        Return AMRDO.GetAMRReport(TransactionID)
    End Function

    Public Function GetAMRTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
        Return AMRDO.GetAMRTransactionID(AMRID, Prefix)
    End Function

    Public Function GetCostValuationGrid(ByVal dtAMRItemDetail As DataTable, ByVal BudgetdornonBudgetd As String, ByVal Property_ID As String, ByVal Department_ID As String) As Result
        Return AMRDO.GetCostValuationGrid(dtAMRItemDetail, BudgetdornonBudgetd, Property_ID, Department_ID)
    End Function

    Public Function GetDuplicateValues(ByVal dtAMRItemDetail As DataTable, ByVal isMarketValue As Integer) As Result

        Return AMRDO.GetDuplicateValues(dtAMRItemDetail, isMarketValue)

    End Function

    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer, ByVal Branch_Id As Integer, ByVal Type As String, ByVal Transaction_ID As String) As Result
        Return AMRDO.GetEmailtable(Send_to, Prepared_By, OrderFor, Branch_Id, Type, Transaction_ID)
    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim rst As Result
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type, Comments)
        Return rst
    End Function

    Public Function Get_AMR_ATTACHMENT_ID(ByVal AMRID As Integer) As Result
        Return AMRDO.Get_AMR_ATTACHMENT_ID(AMRID)
    End Function

#End Region

#Region "CAPEX Report Func "
    Public Function GetCapexReport(ByVal FromTransactionID As String, ByVal UserID As String) As Result
        Return AMRDO.GetCapexReport(FromTransactionID, UserID)
    End Function
#End Region

#Region "AMR List Func"

    Public Function GetAMRListStartUpData(ByVal UserID As String) As Result
        Return AMRDO.GetAMRListStartUpData(UserID)
    End Function
    Public Function GetAMRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _ApprovedBy As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Budget As String, ByVal _Branch_Id As String) As Result
        ''Return AMRDO.GetAMRList(_strRecord, _maxRecord, _Status, _AMRTransactionID, _SentTo, _FromDate, _ToDate, _Purpose, _OutsourceServiceID, _UserID, _Item, _POStatus, _POTransactionID, _Department, _Employee, _Supplier, _Invoice_No, _TransactionStatus, _AMRTotalAmtExpression, _AMRTotalAmount, _ApprovedBy, _RequiredDate, _ExpenditureTypeID, _PHFID)
        Return AMRDO.GetAMRList(_strRecord, _maxRecord, _Status, _AMRTransactionID, _SentTo, _FromDate, _ToDate, _Purpose, _OutsourceServiceID, _UserID, _Item, _POStatus, _POTransactionID, _Department, _Employee, _Supplier, _TransactionStatus, _AMRTotalAmtExpression, _AMRTotalAmount, _ApprovedBy, _RequiredDate, _ExpenditureTypeID, _PreparedByID, _CRC, _Budget, _Branch_Id)
    End Function
    Public Function GetAMRListExcel(ByVal _Status As String, ByVal _AMRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Purpose As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _Department As String, ByVal _Employee As String, ByVal _Supplier As String, ByVal _TransactionStatus As String, ByVal _AMRTotalAmtExpression As String, ByVal _AMRTotalAmount As String, ByVal _ApprovedBy As String, ByVal _RequiredDate As String, ByVal _ExpenditureTypeID As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Budget As String) As Result
        ''Return AMRDO.GetAMRList(_strRecord, _maxRecord, _Status, _AMRTransactionID, _SentTo, _FromDate, _ToDate, _Purpose, _OutsourceServiceID, _UserID, _Item, _POStatus, _POTransactionID, _Department, _Employee, _Supplier, _Invoice_No, _TransactionStatus, _AMRTotalAmtExpression, _AMRTotalAmount, _ApprovedBy, _RequiredDate, _ExpenditureTypeID, _PHFID)
        Return AMRDO.GetAMRListExcel(_Status, _AMRTransactionID, _SentTo, _FromDate, _ToDate, _Purpose, _OutsourceServiceID, _UserID, _Item, _POStatus, _POTransactionID, _Department, _Employee, _Supplier, _TransactionStatus, _AMRTotalAmtExpression, _AMRTotalAmount, _ApprovedBy, _RequiredDate, _ExpenditureTypeID, _PreparedByID, _CRC, _Budget)
    End Function
#End Region

#Region "Non-Budgeted Report Func"

    Public Function GetNonBudgetedReport(_startRowIndex As String, _pageSize As String, _PR_ID As String, _Item_ID As String, _CRC_Code As String) As Result
        Return AMRDO.GetNonBudgetedReport(_startRowIndex, _pageSize, _PR_ID, _Item_ID, _CRC_Code)
    End Function

    Public Function GetNonBudgetedReportExcel(_PR_ID As String, _Item_ID As String, _CRC_Code As String) As Result
        Return AMRDO.GetNonBudgetedReportExcel(_PR_ID, _Item_ID, _CRC_Code)
    End Function

    Public Function GetNonBudgetedReportStartUpData()
        Return AMRDO.GetNonBudgetedReportStartUpData()
    End Function
#End Region

End Class
