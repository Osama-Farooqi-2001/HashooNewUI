Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Procurement.ProcurementDAL

Public Class PurchaseOrderBusinessObject

#Region "Declarations"
    Private PODO As New PurchaseOrderDataObject(Connections.Procurement)
    Private saBO As New SystemActivityBusinessObject()
    ' Dim POFormID As Integer = 69

    Private _PurchaseOrderID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _Comment As String
    Private _SupplierID As Long
    Private _CurrencyID As Long
    Private _DeliveryDate As Date
    Private _Expected_Receipt_Date As Date
    Private _StatusID As Long
    Private _ReceivedDate As Date
    Private _OtherCharges As Double
    Private _TotalAmount As Double
    Private _WHTRate As Double
    Private _Import_Ref_No As String
    Private _ApprovalSequence As Integer
    Private _Deliver_To As String
    Private _CompetitiveBidding As Integer
    Private _PaymentTerms As Integer
    Private _DeliveryTerms As Integer
    Private _MCPO As Integer
    Private _RFQType As Integer
    Private _RFQDate As String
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
    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2CommitDate As Date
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
    Private _IsApprovedSupplier? As Boolean

    Private _Approved5ByID As String
    Private _Approved5Date As Date
    Private _Approved5Comment As String
    Private _IsApproved5Approved As Boolean

    Private _Approved6ByID As String
    Private _Approved6Date As Date
    Private _IsApproved6Approved As Boolean

    Private _Approved7ByID As String
    Private _Approved7Date As Date
    Private _IsApproved7Approved As Boolean

    Private _Approved8ByID As String
    Private _Approved8Date As Date
    Private _IsApproved8Approved As Boolean

    Private _Approved9ByID As String
    Private _Approved9Date As Date
    Private _IsApproved9Approved As Boolean

    Private _Approved10ByID As String
    Private _Approved10Date As Date
    Private _IsApproved10Approved As Boolean

    Private _Approved11ByID As String
    Private _Approved11Date As Date
    Private _IsApproved11Approved As Boolean

    Private _Approved12ByID As String
    Private _Approved12Date As Date
    Private _IsApproved12Approved As Boolean

    'New Columns in [PURCHASE_ORDER_MASTER]
    Private _Subject As String
    Private _Quotation_No As String
    Private _Quotation_Date As String
    'Private _Delivery_Term_note As String
    Private _Note_For_Advance_Cheque_Note As String
    'reshma
    Private _Cost_Avoidance As Integer
    Private _Cost_Reduction As Integer
    Private _IsOneTimeSupplier As Boolean
    Private _SupplierName As String
    Private _ContactPerson As String
    Private _Address As String
    Private _ContactNo As String
    Private _Email As String
    Private _SalesTaxNo As String
    Private _NTN As String
    Private _IsMCPO As Integer




    'reshma

    ' Item Detail
    Private _ItemSourceTransactionID As String
    Private _ItemID As String
    Private _Description As String
    Private _ItemCustomerID As Long
    Private _ItemSiteID As Long
    Private _ItemQuantity As Integer
    Private _ItemUnitPrice As Double
    Private _ItemTaxRate As Double

    ' Outsource service Detail
    Private _ServiceSourceTransactionID As String
    Private _OutsourceServiceID As Long
    Private _ServiceCustomerID As Long
    Private _ServiceSiteID As Long
    Private _ServiceQuantity As Integer
    Private _ServiceUnitPrice As Double

    ' Payment Detail
    Private _ExternalRefNo As String
    Private _PaymentDate As Date
    Private _PaymentAmount As Double
    Private _BankCharges As Double

    ' Payment Term Detail
    Private _PaymentTermID As Long
    Private _PaymentDueDate As Date
    Private _PaymentDueDays As Integer
    Private _PaymentPercentage As Double


    Private _STWHTRate As Double

    'Source Trans Detail
    Private _POSourceTransactionTypeID As Integer
    Private _SourceTransactionID As String

    ''-- Attachment Declarations
    Private _POAttachmentDetailID As Long
    Private _POAttachmentTypeID As Long
    Private _Attachment As String
    Private _AttachmentRefNo As String

    ''-- Accrued
    Private _IsAccrued As Boolean

    Private _IsSaveMode As Boolean
    Private _IsDraftMode As Boolean

    Private _CRC_Code As String
    Private _Order_For As Long
    Private _Send_To_Vendor As Boolean
    Private _Payment_Terms_Description As String

#End Region

#Region "Property Attachment"

    Public Property POAttachmentDetailID() As Long
        Get
            Return _POAttachmentDetailID
        End Get
        Set(ByVal value As Long)
            _POAttachmentDetailID = value
        End Set
    End Property

    Public Property ApprovalSequence() As Integer
        Get
            Return _ApprovalSequence
        End Get
        Set(ByVal value As Integer)
            _ApprovalSequence = value
        End Set
    End Property

    Public Property CompetitiveBidding() As Integer
        Get
            Return _CompetitiveBidding
        End Get
        Set(ByVal value As Integer)
            _CompetitiveBidding = value
        End Set
    End Property

    Public Property DeliveryTerms() As Integer
        Get
            Return _DeliveryTerms
        End Get
        Set(ByVal value As Integer)
            _DeliveryTerms = value
        End Set
    End Property

    Public Property IsMCPO() As Integer
        Get
            Return _MCPO
        End Get
        Set(ByVal value As Integer)
            _MCPO = value
        End Set
    End Property

    Public Property PaymentTerms() As Integer
        Get
            Return _PaymentTerms
        End Get
        Set(ByVal value As Integer)
            _PaymentTerms = value
        End Set
    End Property

    Public Property RFQType() As Integer
        Get
            Return _RFQType
        End Get
        Set(ByVal value As Integer)
            _RFQType = value
        End Set
    End Property
    Public Property POAttachmentTypeID() As Long
        Get
            Return _POAttachmentTypeID
        End Get
        Set(ByVal value As Long)
            _POAttachmentTypeID = value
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

#Region "Property Master"

    Public Property PurchaseOrderID() As Long
        Get
            Return _PurchaseOrderID
        End Get
        Set(ByVal value As Long)
            _PurchaseOrderID = value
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

    Public Property RFQDate() As String
        Get
            Return _RFQDate
        End Get
        Set(ByVal value As String)
            _RFQDate = value
        End Set
    End Property

    Public Property Comment() As String
        Get
            Return _Comment
        End Get
        Set(ByVal value As String)
            _Comment = value
        End Set
    End Property

    Public Property DeliverTo() As String
        Get
            Return _Deliver_To
        End Get
        Set(ByVal value As String)
            _Deliver_To = value
        End Set
    End Property

    Public Property SupplierID() As Long
        Get
            Return _SupplierID
        End Get
        Set(ByVal value As Long)
            _SupplierID = value
        End Set
    End Property

    Public Property CurrencyID() As Long
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As Long)
            _CurrencyID = value
        End Set
    End Property

    Public Property DeliveryDate() As DateTime
        Get
            Return _DeliveryDate
        End Get
        Set(ByVal value As DateTime)
            _DeliveryDate = value
        End Set
    End Property

    Public Property ExpectedReceiptDate() As Date
        Get
            Return _Expected_Receipt_Date
        End Get
        Set(ByVal value As Date)
            _Expected_Receipt_Date = value
        End Set
    End Property

    Public Property StatusID() As Long
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Long)
            _StatusID = value
        End Set
    End Property

    Public Property OtherCharges() As Double
        Get
            Return _OtherCharges
        End Get
        Set(ByVal value As Double)
            _OtherCharges = value
        End Set
    End Property

    Public Property ImportRefNo() As String
        Get
            Return _Import_Ref_No
        End Get
        Set(ByVal value As String)
            _Import_Ref_No = value
        End Set
    End Property

    Public Property TotalAmount() As Double
        Get
            Return _TotalAmount
        End Get
        Set(ByVal value As Double)
            _TotalAmount = value
        End Set
    End Property
    Public Property WHTRate() As Double
        Get
            Return _WHTRate

        End Get
        Set(ByVal value As Double)
            _WHTRate = value
        End Set
    End Property

    Public Property STWHTRate() As Double
        Get
            Return _STWHTRate

        End Get
        Set(ByVal value As Double)
            _STWHTRate = value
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

    Public Property Approved2ByID() As String
        Get
            Return _Approved2ByID
        End Get
        Set(ByVal value As String)
            _Approved2ByID = value
        End Set
    End Property

    Public Property Approved2CommitDate() As Date
        Get
            Return _Approved2CommitDate
        End Get
        Set(ByVal value As Date)
            _Approved2CommitDate = value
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

    Public Property IsApproved9Approved() As Boolean
        Get
            Return Me._IsApproved9Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved9Approved = value
        End Set
    End Property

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

    Public Property IsApproved10Approved() As Boolean
        Get
            Return Me._IsApproved10Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved10Approved = value
        End Set
    End Property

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

    Public Property IsApprovedSupplier As Boolean?
        Get
            Return _IsApprovedSupplier
        End Get
        Set(ByVal value As Boolean?)
            _IsApprovedSupplier = value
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

    ' Item Detail
    Public Property ItemSourceTransactionID() As String
        Get
            Return _ItemSourceTransactionID
        End Get
        Set(ByVal value As String)
            _ItemSourceTransactionID = value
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

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property ItemCustomerID() As Long
        Get
            Return _ItemCustomerID
        End Get
        Set(ByVal value As Long)
            _ItemCustomerID = value
        End Set
    End Property

    Public Property ItemSiteID() As Long
        Get
            Return _ItemSiteID
        End Get
        Set(ByVal value As Long)
            _ItemSiteID = value
        End Set
    End Property

    Public Property ItemQuantity() As Integer
        Get
            Return _ItemQuantity
        End Get
        Set(ByVal value As Integer)
            _ItemQuantity = value
        End Set
    End Property

    Public Property ItemUnitPrice() As Double
        Get
            Return _ItemUnitPrice
        End Get
        Set(ByVal value As Double)
            _ItemUnitPrice = value
        End Set
    End Property

    Public Property ItemTaxRate() As Double
        Get
            Return _ItemTaxRate
        End Get
        Set(ByVal value As Double)
            _ItemTaxRate = value
        End Set
    End Property

    ' Service Detail
    Public Property ServiceSourceTransactionID() As String
        Get
            Return _ServiceSourceTransactionID
        End Get
        Set(ByVal value As String)
            _ServiceSourceTransactionID = value
        End Set
    End Property

    Public Property OutsourceServiceID() As Long
        Get
            Return _OutsourceServiceID
        End Get
        Set(ByVal value As Long)
            _OutsourceServiceID = value
        End Set
    End Property

    Public Property ServiceCustomerID() As Long
        Get
            Return _ServiceCustomerID
        End Get
        Set(ByVal value As Long)
            _ServiceCustomerID = value
        End Set
    End Property

    Public Property ServiceSiteID() As Long
        Get
            Return _ServiceSiteID
        End Get
        Set(ByVal value As Long)
            _ServiceSiteID = value
        End Set
    End Property

    Public Property ServiceQuantity() As Integer
        Get
            Return _ServiceQuantity
        End Get
        Set(ByVal value As Integer)
            _ServiceQuantity = value
        End Set
    End Property

    Public Property ServiceUnitPrice() As Double
        Get
            Return _ServiceUnitPrice
        End Get
        Set(ByVal value As Double)
            _ServiceUnitPrice = value
        End Set
    End Property

    ' Payment Detail
    Public Property ExternalRefNo() As String
        Get
            Return _ExternalRefNo
        End Get
        Set(ByVal value As String)
            _ExternalRefNo = value
        End Set
    End Property

    Public Property PaymentDate() As Date
        Get
            Return _PaymentDate
        End Get
        Set(ByVal value As Date)
            _PaymentDate = value
        End Set
    End Property

    Public Property PaymentAmount() As Double
        Get
            Return _PaymentAmount
        End Get
        Set(ByVal value As Double)
            _PaymentAmount = value
        End Set
    End Property

    Public Property BankCharges() As Double
        Get
            Return _BankCharges
        End Get
        Set(ByVal value As Double)
            _BankCharges = value
        End Set
    End Property


    ' Payment term Detail
    Public Property PaymentTermID() As Long
        Get
            Return _PaymentTermID
        End Get
        Set(ByVal value As Long)
            _PaymentTermID = value
        End Set
    End Property

    Public Property PaymentDueDate() As Date
        Get
            Return _PaymentDueDate
        End Get
        Set(ByVal value As Date)
            _PaymentDueDate = value
        End Set
    End Property

    Public Property PaymentDueDays() As Integer
        Get
            Return _PaymentDueDays
        End Get
        Set(ByVal value As Integer)
            _PaymentDueDays = value
        End Set
    End Property

    Public Property PaymentPercentage() As Double
        Get
            Return _PaymentPercentage
        End Get
        Set(ByVal value As Double)
            _PaymentPercentage = value
        End Set
    End Property


    ' PO Source Detail
    Public Property POSourceTransactionTypeID() As Integer
        Get
            Return _POSourceTransactionTypeID
        End Get
        Set(ByVal value As Integer)
            _POSourceTransactionTypeID = value
        End Set
    End Property

    Public Property SourceTransactionID() As String
        Get
            Return _SourceTransactionID
        End Get
        Set(ByVal value As String)
            _SourceTransactionID = value
        End Set
    End Property

    Public Property Subject() As String
        Get
            Return _Subject
        End Get
        Set(ByVal value As String)
            _Subject = value
        End Set
    End Property

    Public Property Quotation_No() As String
        Get
            Return _Quotation_No
        End Get
        Set(ByVal value As String)
            _Quotation_No = value
        End Set
    End Property
    Public Property Quotation_Date() As String
        Get
            Return _Quotation_Date
        End Get
        Set(ByVal value As String)
            _Quotation_Date = value
        End Set
    End Property
    'Public Property Delivery_Term_note() As String
    '    Get
    '        Return _Delivery_Term_note
    '    End Get
    '    Set(ByVal value As String)
    '        _Delivery_Term_note = value
    '    End Set
    'End Property
    Public Property Note_For_Advance_Cheque_Note() As String
        Get
            Return _Note_For_Advance_Cheque_Note
        End Get
        Set(ByVal value As String)
            _Note_For_Advance_Cheque_Note = value
        End Set
    End Property

    ' Accured
    Public Property IsAccrued() As Boolean
        Get
            Return _IsAccrued
        End Get
        Set(ByVal value As Boolean)
            _IsAccrued = value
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

    Public Property IsDraftMode() As Boolean
        Get
            Return _IsDraftMode
        End Get
        Set(ByVal value As Boolean)
            _IsDraftMode = value
        End Set
    End Property

    Public Property OrderFor() As Long
        Get
            Return _Order_For
        End Get
        Set(ByVal value As Long)
            _Order_For = value
        End Set
    End Property

    Public Property CRCCode() As String
        Get
            Return _CRC_Code
        End Get
        Set(ByVal value As String)
            _CRC_Code = value
        End Set
    End Property

    Public Property SendToVendor() As Boolean
        Get
            Return _Send_To_Vendor
        End Get
        Set(ByVal value As Boolean)
            _Send_To_Vendor = value
        End Set
    End Property

    Public Property Payment_Terms_Description() As String
        Get
            Return _Payment_Terms_Description
        End Get
        Set(ByVal value As String)
            _Payment_Terms_Description = value
        End Set
    End Property

    'reshma
    Public Property Cost_Avoidance() As Integer
        Get
            Return _Cost_Avoidance
        End Get
        Set(ByVal value As Integer)
            _Cost_Avoidance = value
        End Set
    End Property
    Public Property Cost_Reduction() As Integer
        Get
            Return _Cost_Reduction
        End Get
        Set(ByVal value As Integer)
            _Cost_Reduction = value
        End Set
    End Property


    Public Property IsOneTimeSupplier() As Boolean
        Get
            Return _IsOneTimeSupplier
        End Get
        Set(ByVal value As Boolean)
            _IsOneTimeSupplier = value
        End Set
    End Property

    Public Property SupplierName() As String
        Get
            Return _SupplierName
        End Get
        Set(ByVal value As String)
            _SupplierName = value
        End Set
    End Property


    Public Property ContactPerson() As String
        Get
            Return _ContactPerson
        End Get
        Set(ByVal value As String)
            _ContactPerson = value
        End Set
    End Property


    Public Property Address() As String
        Get
            Return _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property


    Public Property ContactNo() As String
        Get
            Return _ContactNo
        End Get
        Set(ByVal value As String)
            _ContactNo = value
        End Set
    End Property


    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property


    Public Property SalesTaxNo() As String
        Get
            Return _SalesTaxNo
        End Get
        Set(ByVal value As String)
            _SalesTaxNo = value
        End Set
    End Property


    Public Property NTN() As String
        Get
            Return _NTN
        End Get
        Set(ByVal value As String)
            _NTN = value
        End Set
    End Property


    'reshma

#End Region

#Region "Procedure"
    Public Function DualApprovalCheck(ByVal Transaction_ID As String, ByVal ApprovalSequence As Integer, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer) As Result
        Return PODO.DualApprovalCheck(Transaction_ID, ApprovalSequence, Branch_ID, Employee_ID)
    End Function

    Public Function GetStartUpData(ByVal Employee_ID As Integer, ByVal POID As Integer, ByVal OperationMode As String, ByVal UserType As String) As Result
        Return PODO.GetStartUpData(Employee_ID, POID, OperationMode, UserType)
    End Function

    ' Public Function GetPOItemDetailData(ByVal sourceTransactionID As String, ByVal CustomerInfo As Byte, ByVal POSourceTransactionTypeID As String) As Result
    ''Public Function GetPOItemDetailData(ByVal sourceTransactionID As String, ByVal POSourceTransactionTypeID As Nullable) As Result
    Public Function GetPOItemDetailData(ByVal SupplierID As Long, ByVal sourceTransactionID As String, ByVal isCatalogue As Boolean, ByVal PO_ID As Integer, ByVal On_TimeSupplier As Boolean) As Result
        Return PODO.GetPOItemDetailData(SupplierID, sourceTransactionID, isCatalogue, PO_ID, On_TimeSupplier)
    End Function

    Public Function GetCheckpoParameter(ByVal Expense_Types As String, ByVal Budgeted As String, ByVal Catalogue As String, ByVal PRType As String, ByVal overGroupCategory As String) As Result
        Return PODO.GetCheckpoParameter(Expense_Types, Budgeted, Catalogue, PRType, overGroupCategory)
    End Function

    Public Function GetPOEmailPdfReport(ByVal Transaction_ID As String) As Result
        Return PODO.GetPOEmailPdfReport(Transaction_ID)
    End Function

    Public Function GetCheckSameDepartments(ByVal Transaction_ID As String, ByVal Department_ID As String) As Result
        Return PODO.GetCheckSameDepartments(Transaction_ID, Department_ID)
    End Function


    Public Function GetCheckSameNTN(ByVal NTN As String) As Result
        Return PODO.GetCheckSameNTN(NTN)
    End Function


    Public Function GetCheckSamePRBranch(ByVal Transaction_ID As String, ByVal BranchId As String) As Result
        Return PODO.GetCheckSamePRBranch(Transaction_ID, BranchId)
    End Function

    ' Public Function GetPOServiceDetailData(ByVal sourceTransactionID As String, ByVal ServiceCustomerInfo As Byte, ByVal POSourceTransactionTypeID As String) As Result
    Public Function GetPOServiceDetailData(ByVal sourceTransactionID As String, ByVal POSourceTransactionTypeID As Nullable, ByVal SupplierID As Long) As Result
        Return PODO.GetPOServiceDetailData(sourceTransactionID, POSourceTransactionTypeID, SupplierID)
    End Function

    Private Function GetPOSourceDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@PO_Source_Transaction_Type_ID", dr("PO_Source_Transaction_Type_ID")))
        params.Add(New SqlParameter("@Source_Transaction_ID", dr("Source_Transaction_ID")))

        Return params
    End Function

    Private Function GetPOPaymentTermsDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Payment_Term_ID", dr("Payment_Term_ID")))

        If Not IsDBNull(dr("Payment_Due_Date")) Then
            params.Add(New SqlParameter("@Payment_Due_Date", dr("Payment_Due_Date")))
        End If

        params.Add(New SqlParameter("@Payment_Due_Days", dr("Payment_Due_Days")))
        params.Add(New SqlParameter("@Payment_Percentage", dr("Payment_Percentage")))

        Return params
    End Function

    Private Function GetPOItemDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Source_Transaction_ID", dr("Source_Transaction_ID")))
        params.Add(New SqlParameter("@MPR_Item_Detail_ID", dr("MPR_Item_Detail_ID")))
        params.Add(New SqlParameter("@AMR_Item_Detail_ID", dr("AMR_Item_Detail_ID")))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Item_Description", dr("Item_Description")))
        'fawad' params.Add(New SqlParameter("@Customer_ID", dr("Customer_ID")))
        'fawad' params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))
        params.Add(New SqlParameter("@Quantity", dr("Ordered_Quantity")))
        params.Add(New SqlParameter("@Unit_Price", dr("Unit_Price")))
        params.Add(New SqlParameter("@Tax_Rate", dr("Tax_Rate")))
        params.Add(New SqlParameter("@FED_Rate", dr("Fed_Rate")))
        params.Add(New SqlParameter("@Department_Detail_ID", dr("Department_Detail_ID")))
        'params.Add(New SqlParameter("@From_Series", dr("From_Series")))
        'params.Add(New SqlParameter("@To_Series", dr("To_Series")))
        'fawad ' params.Add(New SqlParameter("@Estimated_Landed_Cost", dr("Estimated_Landed_Cost")))

        Return params
    End Function

    Private Function GetPOServiceDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Source_Transaction_ID", dr("Source_Transaction_ID")))
        params.Add(New SqlParameter("@MPR_Outsource_Service_Detail_ID", dr("MPR_Outsource_Service_Detail_ID")))
        params.Add(New SqlParameter("@AMR_Service_Detail_ID", dr("AMR_Service_Detail_ID")))
        params.Add(New SqlParameter("@Outsource_Service_ID", dr("Outsource_Service_ID")))
        params.Add(New SqlParameter("@Service_Description", dr("Service_Description")))
        'fawad' params.Add(New SqlParameter("@Customer_ID", dr("Customer_ID")))
        'fawad' params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        ''params.Add(New SqlParameter("@Total_Amount", dr("Total_Amount")))
        params.Add(New SqlParameter("@Total_Amount", dr("Total_Amount")))
        params.Add(New SqlParameter("@One_Time_Charges", dr("One_Time_Charges")))
        params.Add(New SqlParameter("@Department_Detail_ID", dr("Department_Detail_ID")))
        params.Add(New SqlParameter("@Tax_Rate", dr("Tax_Rate")))

        Return params
    End Function

    Private Function GetPOPaymentDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@External_Ref_No", dr("External_Ref_No")))
        params.Add(New SqlParameter("@Payment_Date", dr("Payment_Date")))
        params.Add(New SqlParameter("@Payment_Amount", dr("Payment_Amount")))
        params.Add(New SqlParameter("@Bank_Charges", dr("Bank_Charges")))

        Return params
    End Function
    Public Function GetExistsUserInApprovalWorkflowSetup(ByVal Branch_ID As Integer, ByVal Iscatalogue As Boolean, ByVal Isbudgeted As Boolean, ByVal Expenditure_type_id As Integer, ByVal Amr_Type_ID As Integer, ByVal Employee_ID As Integer, ByVal PR_ID As Integer, ByVal Prepared_By_ID As String) As Result
        Return PODO.GetExistsUserInApprovalWorkflowSetup(Branch_ID, Iscatalogue, Isbudgeted, Expenditure_type_id, Amr_Type_ID, Employee_ID, Prepared_By_ID, PR_ID)
    End Function
    Public Function InsertRecord(ByVal dtPOItemDetail As DataTable, ByVal dtPOAttachmentDetail As DataTable, ByVal userID As String, ByVal POFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal dtPOTermsDetail As DataTable, ByVal Transaction_ID As String, ByVal LoginUser_ID As Integer, ByVal AMRTYPE_ID As Integer, ByVal Expensetype_ID As Integer, ByVal Budgeted As Boolean, ByVal is_Catalog As Boolean, ByVal RoutingReason As Integer, ByVal PO_Total_Value As Decimal, ByVal Branch_ID As Integer, ByVal Activity_Type_ID As Integer, ByVal OverGroupCategory_ID As Integer, ByVal Category_name As String, ByVal Source_Transaction_ID As String, ByVal Department_ID As Integer, ByVal dtSpecialPODetail As DataTable, Optional ByVal cerType As Integer = 0) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = PODO.GetConnection()
        Try
            Dim ItemDetail = New SqlParameter("@p_PURCHASE_ORDER_ITEM_DETAIL", dtPOItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured

            Dim AttachmentDetail = New SqlParameter("@p_PURCHASE_ORDER_ATTACHMENT_DETAIL", dtPOAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured

            Dim SpecialTermsDetail = New SqlParameter("@p_PURCHASE_ORDER_SPECIAL_TERMS_DETAIL", dtSpecialPODetail)
            SpecialTermsDetail.SqlDbType = SqlDbType.Structured

            Dim POTermsDetail = New SqlParameter("@Payment_Term_Details", dtPOTermsDetail)
            POTermsDetail.SqlDbType = SqlDbType.Structured

            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Supplier_ID", Me.SupplierID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Delivery_Date", Me.DeliveryDate))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Other_Charges", Me.OtherCharges))
            params.Add(New SqlParameter("@Import_Ref_No", Me.ImportRefNo))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))
            params.Add(New SqlParameter("@Subject", Me.Subject))
            params.Add(New SqlParameter("@RFQDate", Me.RFQDate))
            params.Add(New SqlParameter("@RFQType", Me.RFQType))
            params.Add(New SqlParameter("@DeliveryTerms", Me.DeliveryTerms))
            params.Add(New SqlParameter("@PaymentTerms", Me.PaymentTerms))
            params.Add(New SqlParameter("@CompetitiveBidding", Me.CompetitiveBidding))
            params.Add(New SqlParameter("@IsMCPO", Me.IsMCPO))
            params.Add(New SqlParameter("@Transaction_IDs", Transaction_ID))
            params.Add(New SqlParameter("@p_LoginUser_ID", LoginUser_ID))
            params.Add(New SqlParameter("@p_AMR_TYPE_ID", AMRTYPE_ID))
            params.Add(New SqlParameter("@p_Expenditure_Type_ID", Expensetype_ID))
            params.Add(New SqlParameter("@p_Is_Catalogue", is_Catalog))
            params.Add(New SqlParameter("@p_Is_Budgeted", Budgeted))
            params.Add(New SqlParameter("@p_Branch_ID", Branch_ID))
            params.Add(New SqlParameter("@p_OverGroupCategory_ID", OverGroupCategory_ID))
            params.Add(New SqlParameter("@Department_ID", Department_ID))
            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))
            params.Add(New SqlParameter("@cerType", cerType)) 'hussain code for cer type Aug-22
            params.Add(New SqlParameter("@PaymentTermsDescription", Me.Payment_Terms_Description)) 'hussain code for Payment_Terms_Description Aug-22'reshma
            params.Add(New SqlParameter("@CostAvoidance", Me.Cost_Avoidance))
            params.Add(New SqlParameter("@CostReduction", Me.Cost_Reduction))

            params.Add(New SqlParameter("@IsOneTimeSupplier", Me.IsOneTimeSupplier))
            params.Add(New SqlParameter("@SupplierName", Me.SupplierName))
            params.Add(New SqlParameter("@ContactPerson", Me.ContactPerson))
            params.Add(New SqlParameter("@Address", Me.Address))
            params.Add(New SqlParameter("@ContactNo", Me.ContactNo))
            params.Add(New SqlParameter("@Email", Me.Email))
            params.Add(New SqlParameter("@SalesTaxNo", Me.SalesTaxNo))
            params.Add(New SqlParameter("@NTN", Me.NTN))

            params.Add(ItemDetail)
            params.Add(AttachmentDetail)
            params.Add(POTermsDetail)
            params.Add(SpecialTermsDetail)

            con.Open()

            Dim rst As Result = PODO.InsertMasterRecord(params)

            If rst.IsSuccessful Then
                Dim rst1 As Result
                rst1 = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, (ApprovalSequence), Category_name, Source_Transaction_ID)

                Dim Employee_ID As Integer

                If IsDraftMode = True Then
                    Employee_ID = sentTo
                ElseIf IsSaveMode = True Then
                    Employee_ID = rst1.ResultSet.Tables(0).Rows(0)(2)
                End If

                rst1 = ForwardByUserSelection(userID, rst.Identity, POFormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, "E", RoutingReason)

            End If

            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If



            'If rst.IsSuccessful Then
            '    Dim rst2 As Result
            '    rst2 = saBO.InsertRecord(userID, rst.Identity, POFormID, ActivityTypes.PREPARED, sentTo, sentComments, "E")
            '    If Not rst2.IsSuccessful Then
            '        con.Close()
            '        Return rst2
            '    End If
            '    con.Close()
            '    Return rst
            'Else

            '    con.Close()
            '    Return rst
            'End If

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

    Public Function UpdateRecordVersion(ByVal dtPOItemDetail As DataTable, ByVal dtPOAttachmentDetail As DataTable, ByVal userID As String, ByVal POFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal LoginUser_ID As Integer, ByVal AMRTYPE_ID As Integer, ByVal Expensetype_ID As Integer, ByVal Budgeted As Boolean, ByVal is_Catalog As Boolean, ByVal RoutingReason As Integer, ByVal PO_Total_Value As Decimal, ByVal Branch_ID As Integer, ByVal Activity_Type_ID As Integer, ByVal Transaction_IDs As String, ByVal dtPOTermsDetail As DataTable, ByVal Over_Group_Category_ID As String, ByVal Category_Name As String, ByVal Source_transaction_ID As String, ByVal Department_ID As Integer, ByVal dtSpecialPODetail As DataTable, Optional ByVal cerType As Integer = 0) As Result
        '' Above  ByVal dtPOOutsourceServiceCostDetail As DataTable Pass 
        Dim params As New ArrayList
        Dim con As SqlConnection = PODO.GetConnection()
        Try
            Dim ItemDetail = New SqlParameter("@p_PURCHASE_ORDER_ITEM_DETAIL", dtPOItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured
            Dim AttachmentDetail = New SqlParameter("@p_PURCHASE_ORDER_ATTACHMENT_DETAIL", dtPOAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured

            params.Add(New SqlParameter("@Purchase_Order_ID", Me.PurchaseOrderID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Supplier_ID", Me.SupplierID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Delivery_Date", Me.DeliveryDate))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Other_Charges", Me.OtherCharges))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@WHT_Rate", Me.WHTRate))
            params.Add(New SqlParameter("@STWHT_Rate", Me.STWHTRate))
            params.Add(New SqlParameter("@Deliver_To", Me.DeliverTo))
            params.Add(New SqlParameter("@Import_Ref_No", Me.ImportRefNo))
            params.Add(New SqlParameter("@RFQDate", IIf(Me.RFQDate Is Nothing, DBNull.Value, Me.RFQDate)))
            params.Add(New SqlParameter("@RFQType", Me.RFQType))
            params.Add(New SqlParameter("@DeliveryTerms", Me.DeliveryTerms))
            params.Add(New SqlParameter("@PaymentTerms", Me.PaymentTerms))
            params.Add(New SqlParameter("@CompetitiveBidding", Me.CompetitiveBidding))
            params.Add(New SqlParameter("@IsMCPO", Me.IsMCPO))
            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))
            params.Add(New SqlParameter("@PaymentTermsDescription", Me.Payment_Terms_Description))

            'HA for update expType,Potype and cerType
            params.Add(New SqlParameter("@ExpenditureTypeID", Expensetype_ID))
            params.Add(New SqlParameter("@POTypeId", AMRTYPE_ID))
            params.Add(New SqlParameter("@CERTypeId", cerType))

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
                If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                    params.Add(New SqlParameter("@Approved2_Commit_Date", Me.Approved2CommitDate))
                End If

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
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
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

            params.Add(New SqlParameter("@Subject", Me.Subject))
            params.Add(New SqlParameter("@Transaction_IDs", Transaction_IDs))
            params.Add(New SqlParameter("@Over_Group_Category_ID", Over_Group_Category_ID))
            params.Add(New SqlParameter("@Department_ID", Department_ID))

            params.Add(New SqlParameter("@CostAvoidance", Me.Cost_Avoidance))
            params.Add(New SqlParameter("@CostReduction", Me.Cost_Reduction))


            'params.Add(New SqlParameter("@IsOneTimeSupplier", Me.IsOneTimeSupplier))
            params.Add(New SqlParameter("@SupplierName", Me.SupplierName))
            params.Add(New SqlParameter("@ContactPerson", Me.ContactPerson))
            params.Add(New SqlParameter("@Address", Me.Address))
            params.Add(New SqlParameter("@ContactNo", Me.ContactNo))
            params.Add(New SqlParameter("@Email", Me.Email))
            params.Add(New SqlParameter("@SalesTaxNo", Me.SalesTaxNo))
            params.Add(New SqlParameter("@NTN", Me.NTN))


            Dim POTermsDetail = New SqlParameter("@Payment_Term_Details", dtPOTermsDetail)
            POTermsDetail.SqlDbType = SqlDbType.Structured

            Dim SpecialTermsDetail = New SqlParameter("@p_PURCHASE_ORDER_SPECIAL_TERMS_DETAIL", dtSpecialPODetail)
            SpecialTermsDetail.SqlDbType = SqlDbType.Structured

            params.Add(ItemDetail)
            params.Add(AttachmentDetail)
            params.Add(POTermsDetail)
            params.Add(SpecialTermsDetail)
            con.Open()

            Dim rst As Result = PODO.UpdateMasterRecordVersion(params)
            If rst.IsSuccessful Then

                If rst.IsSuccessful Then
                    Dim rst1 As Result
                    rst1 = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, (ApprovalSequence), Category_Name, Source_transaction_ID)

                    Dim Employee_ID As Integer = rst1.ResultSet.Tables(0).Rows(0)(2)
                    rst1 = ForwardByUserSelection(userID, PurchaseOrderID, POFormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, "E", RoutingReason)

                End If

                'Dim rst2 As Result
                'rst2 = saBO.InsertRecord(userID, PurchaseOrderID, POFormID, Activity_Type_ID, sentTo, sentComments, RoutingReason)
                'If Not rst2.IsSuccessful Then
                '    con.Close()
                '    Return rst
                'End If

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

    Public Function UpdateRecord(ByVal userID As String, ByVal POFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal LoginUser_ID As Integer, ByVal AMRTYPE_ID As Integer, ByVal Expensetype_ID As Integer, ByVal Budgeted As Boolean, ByVal is_Catalog As Boolean, ByVal RoutingReason As Integer, ByVal PO_Total_Value As Decimal, ByVal Branch_ID As Integer, ByVal Activity_Type_ID As Integer, ByVal UserType As String, ByVal Category_Name As String, ByVal Transaction_ID As String, ByVal Department_ID As Integer, Optional ByVal cerType As Integer = 0) As Result
        '' Above  ByVal dtPOOutsourceServiceCostDetail As DataTable Pass 
        Dim params As New ArrayList
        Dim con As SqlConnection = PODO.GetConnection()
        Try

            params.Add(New SqlParameter("@Purchase_Order_ID", Me.PurchaseOrderID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Supplier_ID", Me.SupplierID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Delivery_Date", Me.DeliveryDate))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Other_Charges", Me.OtherCharges))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@WHT_Rate", Me.WHTRate))
            params.Add(New SqlParameter("@STWHT_Rate", Me.STWHTRate))
            params.Add(New SqlParameter("@Deliver_To", Me.DeliverTo))
            params.Add(New SqlParameter("@Import_Ref_No", Me.ImportRefNo))
            params.Add(New SqlParameter("@RFQDate", IIf(Me.RFQDate Is Nothing, DBNull.Value, Me.RFQDate)))
            params.Add(New SqlParameter("@RFQType", Me.RFQType))
            params.Add(New SqlParameter("@DeliveryTerms", Me.DeliveryTerms))
            params.Add(New SqlParameter("@PaymentTerms", Me.PaymentTerms))
            params.Add(New SqlParameter("@CompetitiveBidding", Me.CompetitiveBidding))
            params.Add(New SqlParameter("@IsMCPO", Me.IsMCPO))
            'If Not IsApprovedSupplier Is Nothing And IsApprovedSupplier <> False Then
            params.Add(New SqlParameter("@IsSupplierApproved", Me.IsApprovedSupplier))
            params.Add(New SqlParameter("@Department_ID", Department_ID))
            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))
            'End If
            params.Add(New SqlParameter("@PaymentTermsDescription", Me.Payment_Terms_Description))

            'HA for update expType,Potype and cerType
            params.Add(New SqlParameter("@ExpenditureTypeID", Expensetype_ID))
            params.Add(New SqlParameter("@POTypeId", AMRTYPE_ID))
            params.Add(New SqlParameter("@CERTypeId", cerType))

            params.Add(New SqlParameter("@CostAvoidance", Me.Cost_Avoidance))
            params.Add(New SqlParameter("@CostReduction", Me.Cost_Reduction))

            params.Add(New SqlParameter("@SupplierName", Me.SupplierName))
            params.Add(New SqlParameter("@ContactPerson", Me.ContactPerson))
            params.Add(New SqlParameter("@Address", Me.Address))
            params.Add(New SqlParameter("@ContactNo", Me.ContactNo))
            params.Add(New SqlParameter("@Email", Me.Email))
            params.Add(New SqlParameter("@SalesTaxNo", Me.SalesTaxNo))
            params.Add(New SqlParameter("@NTN", Me.NTN))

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
                If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                    params.Add(New SqlParameter("@Approved2_Commit_Date", DateTime.Now))
                End If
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

            params.Add(New SqlParameter("@Subject", Me.Subject))

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@Approved5_Comment", Me.Approved5Comment))
                params.Add(New SqlParameter("@p_IsApproved5Approved", Me.IsApproved5Approved))
            End If


            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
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

            con.Open()
            Dim LastApproval As Boolean
            Dim rst As Result = PODO.UpdateMasterRecord(params)
            If rst.IsSuccessful Then
                If IsApprovedSupplier Is Nothing Then
                    Dim rst2 As Result
                    rst2 = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, (ApprovalSequence + 1), Category_Name, Transaction_ID)

                    Dim rst1 As Result = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, ApprovalSequence, Category_Name, Transaction_ID)
                    If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                        LastApproval = rst1.ResultSet.Tables(0).Rows(0)(1)
                    End If
                    If (LastApproval = False) Then

                        Dim Employee_ID As Integer

                        If IsDraftMode = True Then
                            Employee_ID = sentTo
                        ElseIf IsSaveMode = True Then
                            Employee_ID = rst2.ResultSet.Tables(0).Rows(0)(2)
                        End If

                        rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, "E", RoutingReason)
                        If Not rst2.IsSuccessful Then

                            con.Close()
                            Return rst2
                        End If

                        con.Close()
                        Return rst

                    Else
                        rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, SupplierID, Activity_Type_ID, "S", 13)
                        Return saBO.UpdateIsLastApprovalPO(PurchaseOrderID, LastApproval)

                    End If
                ElseIf IsApprovedSupplier <> True Then
                    rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, sentTo, Activity_Type_ID, "E", 15)
                ElseIf IsApprovedSupplier = True Then
                    rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, sentTo, Activity_Type_ID, "S", 16)
                End If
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

    Public Function UpdateDraftRecord(ByVal dtPOItemDetail As DataTable, ByVal dtPOAttachmentDetail As DataTable, ByVal dtPOTermsDetail As DataTable, ByVal userID As String, ByVal POFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal LoginUser_ID As Integer, ByVal AMRTYPE_ID As Integer, ByVal Expensetype_ID As Integer, ByVal Budgeted As Boolean, ByVal is_Catalog As Boolean, ByVal RoutingReason As Integer, ByVal PO_Total_Value As Decimal, ByVal Branch_ID As Integer, ByVal Activity_Type_ID As Integer, ByVal UserType As String, ByVal Category_Name As String, ByVal Transaction_ID As String, ByVal Department_ID As Integer, ByVal SourceDetailIDs As String, ByVal dtSpecialPODetail As DataTable, Optional ByVal cerType As Integer = 0) As Result
        '' Above  ByVal dtPOOutsourceServiceCostDetail As DataTable Pass 
        Dim params As New ArrayList
        Dim con As SqlConnection = PODO.GetConnection()
        Try

            params.Add(New SqlParameter("@Purchase_Order_ID", Me.PurchaseOrderID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Supplier_ID", Me.SupplierID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Delivery_Date", Me.DeliveryDate))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Other_Charges", Me.OtherCharges))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@WHT_Rate", Me.WHTRate))
            params.Add(New SqlParameter("@STWHT_Rate", Me.STWHTRate))
            params.Add(New SqlParameter("@Deliver_To", Me.DeliverTo))
            params.Add(New SqlParameter("@Import_Ref_No", Me.ImportRefNo))
            params.Add(New SqlParameter("@RFQDate", IIf(Me.RFQDate Is Nothing, DBNull.Value, Me.RFQDate)))
            params.Add(New SqlParameter("@RFQType", Me.RFQType))
            params.Add(New SqlParameter("@DeliveryTerms", Me.DeliveryTerms))
            params.Add(New SqlParameter("@PaymentTerms", Me.PaymentTerms))
            params.Add(New SqlParameter("@CompetitiveBidding", Me.CompetitiveBidding))
            params.Add(New SqlParameter("@IsMCPO", Me.IsMCPO))
            'If Not IsApprovedSupplier Is Nothing And IsApprovedSupplier <> False Then
            params.Add(New SqlParameter("@IsSupplierApproved", Me.IsApprovedSupplier))
            params.Add(New SqlParameter("@Department_ID", Department_ID))
            params.Add(New SqlParameter("@IsDraftMode", IsDraftMode))
            params.Add(New SqlParameter("@IsSaveMode", IsSaveMode))
            params.Add(New SqlParameter("@Transaction_IDs", SourceDetailIDs))
            'End If
            params.Add(New SqlParameter("@PaymentTermsDescription", Me.Payment_Terms_Description))

            'HA for update expType,Potype and cerType
            params.Add(New SqlParameter("@ExpenditureTypeID", Expensetype_ID))
            params.Add(New SqlParameter("@POTypeId", AMRTYPE_ID))
            params.Add(New SqlParameter("@CERTypeId", cerType))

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
                If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                    params.Add(New SqlParameter("@Approved2_Commit_Date", DateTime.Now))
                End If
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

            params.Add(New SqlParameter("@Subject", Me.Subject))

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@Approved5_Comment", Me.Approved5Comment))
                params.Add(New SqlParameter("@p_IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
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

            params.Add(New SqlParameter("@CostAvoidance", Me.Cost_Avoidance))
            params.Add(New SqlParameter("@CostReduction", Me.Cost_Reduction))
            params.Add(New SqlParameter("@SupplierName", Me.SupplierName))
            params.Add(New SqlParameter("@ContactPerson", Me.ContactPerson))
            params.Add(New SqlParameter("@Address", Me.Address))
            params.Add(New SqlParameter("@ContactNo", Me.ContactNo))
            params.Add(New SqlParameter("@Email", Me.Email))
            params.Add(New SqlParameter("@SalesTaxNo", Me.SalesTaxNo))
            params.Add(New SqlParameter("@NTN", Me.NTN))

            Dim ItemDetail = New SqlParameter("@p_PURCHASE_ORDER_ITEM_DETAIL", dtPOItemDetail)
            ItemDetail.SqlDbType = SqlDbType.Structured

            Dim AttachmentDetail = New SqlParameter("@p_PURCHASE_ORDER_ATTACHMENT_DETAIL", dtPOAttachmentDetail)
            AttachmentDetail.SqlDbType = SqlDbType.Structured

            Dim POTermsDetail = New SqlParameter("@Payment_Term_Details", dtPOTermsDetail)
            POTermsDetail.SqlDbType = SqlDbType.Structured

            Dim SpecialTermsDetail = New SqlParameter("@p_PURCHASE_ORDER_SPECIAL_TERMS_DETAIL", dtSpecialPODetail)
            SpecialTermsDetail.SqlDbType = SqlDbType.Structured

            params.Add(ItemDetail)
            params.Add(AttachmentDetail)
            params.Add(POTermsDetail)
            params.Add(SpecialTermsDetail)

            con.Open()
            Dim LastApproval As Boolean
            Dim rst As Result = PODO.UpdateDraftRecord(params)
            If rst.IsSuccessful Then
                If IsApprovedSupplier Is Nothing Then
                    Dim rst2 As Result
                    rst2 = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, (ApprovalSequence + 1), Category_Name, Transaction_ID)

                    Dim rst1 As Result = GetApprovalSequenceAftertheApproval(Branch_ID, is_Catalog, Budgeted, Expensetype_ID, AMRTYPE_ID, PO_Total_Value, ApprovalSequence, Category_Name, Transaction_ID)
                    If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                        LastApproval = rst1.ResultSet.Tables(0).Rows(0)(1)
                    End If
                    If (LastApproval = False) Then

                        Dim Employee_ID As Integer

                        If IsDraftMode = True Then
                            Employee_ID = sentTo
                        ElseIf IsSaveMode = True Then
                            Employee_ID = rst2.ResultSet.Tables(0).Rows(0)(2)
                        End If

                        rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, "E", RoutingReason)
                        If Not rst2.IsSuccessful Then

                            con.Close()
                            Return rst2
                        End If

                        con.Close()
                        Return rst

                    Else
                        rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, SupplierID, Activity_Type_ID, "S", 13)
                        Return saBO.UpdateIsLastApprovalPO(PurchaseOrderID, LastApproval)

                    End If
                ElseIf IsApprovedSupplier <> True Then
                    rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, sentTo, Activity_Type_ID, "E", 15)
                ElseIf IsApprovedSupplier = True Then
                    rst = ForwardByUserSelection(userID, Me.PurchaseOrderID, POFormID, sentTo, sentComments, sentTo, Activity_Type_ID, "S", 16)
                End If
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

    Public Function UpdateClosedPR(ByVal User_ID As Integer, ByVal Purchase_Order_ID As Integer) As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@User_ID", User_ID))
        params.Add(New SqlParameter("@p_POID", Purchase_Order_ID))

        Return PODO.UpdateClosedPR(params)
    End Function

    Public Function UpdateUnClosedPR(ByVal Transaction_ID As String, ByVal User_ID As String, ByVal Comments As String) As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Transaction_ID", Transaction_ID))
        params.Add(New SqlParameter("@User_ID", User_ID))
        params.Add(New SqlParameter("@Sent_Comments", Comments))


        Return PODO.UpdateUnClosedPR(params)
    End Function

    Public Function DualApprovalCheckFromSupplier(ByVal POID As Integer) As Result

        Return PODO.DualApprovalCheckFromSupplier(POID)

    End Function

    Public Function UpdateMasterAccrued(ByVal arrAccrued As Dictionary(Of String, Boolean)) As Result
        Dim rst As Result
        Dim PODO As New PurchaseOrderDataObject(Connections.Procurement)
        Dim con As SqlConnection = PODO.GetConnection()

        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()

        For Each kvp As KeyValuePair(Of String, Boolean) In arrAccrued
            Dim params As New ArrayList
            params.Add(New SqlParameter("@PO_Transaction_ID", kvp.Key))
            params.Add(New SqlParameter("@IsAccrued", kvp.Value))
            rst = PODO.UpdateMasterAccrued(params, trans)
            If Not rst.IsSuccessful Then
                trans.Rollback()
                con.Close()
                Return rst
            End If
        Next
        If Not rst.IsSuccessful Then
            trans.Rollback()
            con.Close()
            Return rst
        Else
            trans.Commit()
            con.Close()
            Return rst
        End If

    End Function

    Public Function SentBackForPOInitiator(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result

        Return saBO.SentBackForPOInitiator(AMRID, User_To, sentTo, sentComments)

    End Function

    Public Function SentBackToPOInitiatorFromSupplier(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result

        Return saBO.SentBackToPOInitiatorFromSupplier(AMRID, User_To, sentTo, sentComments)

    End Function

    'Public Function UpdateStatusForCancelPO(ByVal PO_ID As Long, ByVal User_To As String) As Result

    '    Return PODO.UpdateStatusForCancelPO(PO_ID, User_To)

    'End Function

    Public Function UpdateStatusForCancelPO(ByVal PO_ID As Long, ByVal User_To As String, ByVal Sent_Comments As String) As Result

        Dim params As New ArrayList
        Dim con As SqlConnection = PODO.GetConnection()
        Try

            params.Add(New SqlParameter("@PO_ID", PO_ID))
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
                If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                    params.Add(New SqlParameter("@Approved2_Commit_Date", DateTime.Now))
                End If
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
                params.Add(New SqlParameter("@p_IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            If Me.Approved7ByID <> String.Empty And Me.Approved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.Approved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.Approved7Date))
                params.Add(New SqlParameter("@IsApproved7Approved", Me.IsApproved7Approved))
            End If

            If Me.Approved8ByID <> String.Empty And Me.Approved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.Approved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.Approved8Date))
                params.Add(New SqlParameter("@IsApproved8Approved", Me.IsApproved8Approved))
            End If

            If Me.Approved9ByID <> String.Empty And Me.Approved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.Approved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.Approved9Date))
                params.Add(New SqlParameter("@IsApproved9Approved", Me.IsApproved9Approved))
            End If

            If Me.Approved10ByID <> String.Empty And Me.Approved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.Approved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.Approved10Date))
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

            params.Add(New SqlParameter("@Sent_Comments", Sent_Comments))
            con.Open()

            Dim rst As Result = PODO.UpdateStatusForCancelPO(params)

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

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal AMRID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal Employee_ID As Integer, ByVal Activity_Type_ID As Integer, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result
        'If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
        Return saBO.InsertRecord(UserID, AMRID, FormID, Activity_Type_ID, Employee_ID, sentComments, Sent_To_Type, RoutingReason)
        'Else
        'Return saBO.InsertRecord(UserID, AMRID, FormID, ActivityTypes.UPDATED, sentTo, sentComments, RoutingReason)
        'End If
    End Function
    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments, "E")
    End Function
    Public Function GetApprovalSequenceAftertheApproval(ByVal Branch_ID As Integer, ByVal Is_Catalog As Boolean, ByVal is_budgeted As Boolean, ByVal Expence_type_ID As Integer, ByVal PR_Type_ID As Integer, ByVal PR_Total_Value As Decimal, ByVal Approval_Sequence As Integer, ByVal Category_Name As String, ByVal Transaction_ID As String) As Result
        Return PODO.GetApprovalSequenceAftertheApproval(Branch_ID, Is_Catalog, is_budgeted, Expence_type_ID, PR_Type_ID, PR_Total_Value, Approval_Sequence, Category_Name, Transaction_ID)
    End Function
    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal Sent_Type As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments, Sent_Type)
    End Function

    Public Function UpdatePRClosed(ByVal Purchase_Order_ID As Integer, ByVal Is_Closed As Boolean, ByVal Employee_ID As Integer, ByVal dtClosureAMRItemDetail As DataTable) As Result

        Dim params As New ArrayList

        Dim AttachmentDetail = New SqlParameter("@AttachmentDetail", dtClosureAMRItemDetail)
        AttachmentDetail.SqlDbType = SqlDbType.Structured

        params.Add(New SqlParameter("@Purchase_Order_ID", Purchase_Order_ID))
        params.Add(New SqlParameter("@p_IsClosed", Is_Closed))
        params.Add(New SqlParameter("@p_LoginUser_ID", Employee_ID))

        params.Add(AttachmentDetail)

        Return PODO.UpdatePRClosed(params)

    End Function

    Public Function InsertAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Purchase_Order_ID", Me.PurchaseOrderID))
        params.Add(New SqlParameter("@PO_Attachment_Type_ID", Me.POAttachmentTypeID))
        params.Add(New SqlParameter("@Attachment", Me.Attachment))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))
        params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))

        Return PODO.InsertAttachmentRecord(params)

    End Function

    Public Function UpdateAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@PO_Attachment_Detail_ID", Me.POAttachmentDetailID))
        params.Add(New SqlParameter("@Purchase_Order_ID", Me.PurchaseOrderID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return PODO.UpdateAttachmentRecord(params)

    End Function

    Public Function DeleteAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@PO_Attachment_Detail_ID", Me.POAttachmentDetailID))

        Return PODO.DeleteAttachmentRecord(params)

    End Function

    Public Function GetAttachmentDetailData(ByVal POID As Integer) As Result
        Return PODO.GetAttachmentDetailData(POID)
    End Function

    Public Function GetPopaymentTermDetailData(ByVal POID As Integer, ByVal Supplier_ID As Integer, ByVal CatNonCatChecked As Boolean, ByVal OnTimeSupplier As Boolean) As Result
        Return PODO.GetPopaymentTermDetailData(POID, Supplier_ID, CatNonCatChecked, OnTimeSupplier)
    End Function

    Public Function GetPOSpecialPaymentTermDetailData(ByVal POID As Integer) As Result
        Return PODO.GetPOSpecialPaymentTermDetailData(POID)
    End Function

    Public Function GetPOData(ByVal Transaction_ID As String, ByVal User_name As String) As Result
        Return PODO.GetPOData(Transaction_ID, User_name)
    End Function

    Public Function GetPOData(ByVal POID As Long, ByVal User_name As String) As Result
        Return PODO.GetPOData(POID, User_name)
    End Function

    Public Function GetPOListStartUpData(ByVal User_ID As String) As Result
        Return PODO.GetPOListStartUpData(User_ID)
    End Function

    Public Function GetPOList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _DeliveryDate As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _PreparedByID As String, ByVal _ExpenditureType As String, ByVal _BranchId As String) As Result
        Return PODO.GetPOList(_strRecord, _maxRecord, _Status, _POTransactionID, _MPRTransactionID, _SentTo, _FromDate, _ToDate, _TransactionStatus, _Supplier, _DeliveryDate, _UserID, _Item, _POTotalAmtExpression, _POTotalAmount, _PreparedByID, _ExpenditureType, _BranchId)
    End Function

    Public Function GetPOListExcel(ByVal _Status As String, ByVal _POTransactionID As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Supplier As String, ByVal _ItemServiceID As String, ByVal _DeliveryDate As String, ByVal _PaymentTermID As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _Item As String, ByVal _POTotalAmtExpression As String, ByVal _POTotalAmount As String, ByVal _Approved As String, ByVal _CurrnecyID As String, ByVal _IsAccrued As String, ByVal _PreparedByID As String, ByVal _CRC As String, ByVal _Employee As String, ByVal _Supplier_ID As Long) As Result
        Return PODO.GetPOListExcel(_Status, _POTransactionID, _MPRTransactionID, _SentTo, _FromDate, _ToDate, _TransactionStatus, _Supplier, _ItemServiceID, _DeliveryDate, _PaymentTermID, _OutsourceServiceID, _UserID, _Item, _POTotalAmtExpression, _POTotalAmount, _Approved, _CurrnecyID, _IsAccrued, _PreparedByID, _CRC, _Employee, _Supplier_ID)
    End Function

    Public Function GetPOCostHistoryReportStartUpData() As Result
        Return PODO.GetPOCostHistoryReportStartUpData()
    End Function

    Public Function GetPOCostHistoryReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _itemID As String, ByVal _outsourceServiceID As String) As Result
        Return PODO.GetPOCostHistoryReport(_strRecord, _maxRecord, _itemID, _outsourceServiceID)
    End Function

    Public Function GetItemData(ByVal CategoryID As Long) As Result
        Return PODO.GetItemData(CategoryID)
    End Function

    Public Function GetPOReport(ByVal TransactionID As String) As Result
        Return PODO.GetPOReport(TransactionID)
    End Function

    Public Function GetPODateComparisonReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Return PODO.GetPODateComparisonReport(_strRecord, _maxRecord, _FromDate, _ToDate)
    End Function

    Private Function GetPOItemCostDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Received_Quantity", dr("Received_Quantity")))
        params.Add(New SqlParameter("@Currency_Exchange_Rate", dr("Currency_Exchange_Rate")))
        params.Add(New SqlParameter("@Total_Price_Currency", dr("Total_Price_Currency")))
        params.Add(New SqlParameter("@Assessible_Amount", dr("Assessible_Amount")))
        params.Add(New SqlParameter("@Custom_Duty_Rate", dr("Custom_Duty_Rate")))
        params.Add(New SqlParameter("@Custom_Duty_Amount", dr("Custom_Duty_Amount")))
        params.Add(New SqlParameter("@Federal_Excise_Duty_Rate", dr("Federal_Excise_Duty_Rate")))
        params.Add(New SqlParameter("@Federal_Excise_Duty_Amount", dr("Federal_Excise_Duty_Amount")))
        params.Add(New SqlParameter("@Sales_Tax_Rate", dr("Sales_Tax_Rate")))
        params.Add(New SqlParameter("@Sales_Tax_Amount", dr("Sales_Tax_Amount")))
        params.Add(New SqlParameter("@Income_Tax_Rate", dr("Income_Tax_Rate")))
        params.Add(New SqlParameter("@Income_Tax_Amount", dr("Income_Tax_Amount")))
        params.Add(New SqlParameter("@CAA_Charges", dr("CAA_Charges")))
        params.Add(New SqlParameter("@Excise_Taxation_Charges", dr("Excise_Taxation_Charges")))
        params.Add(New SqlParameter("@Bank_LC_Charges", dr("Bank_LC_Charges")))
        params.Add(New SqlParameter("@Clearing_Charges", dr("Clearing_Charges")))
        params.Add(New SqlParameter("@Insurance_Charges", dr("Insurance_Charges")))
        params.Add(New SqlParameter("@Freight_Charges", dr("Freight_Charges")))
        params.Add(New SqlParameter("@Other_Charges", dr("Other_Charges")))
        params.Add(New SqlParameter("@Total_Landed_Cost", dr("Total_Landed_Cost")))
        params.Add(New SqlParameter("@Unit_Landed_Cost", dr("Unit_Landed_Cost")))


        Return params
    End Function

    Private Function GetPOOutsourceServiceCostDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList
        '''Added By Hasan
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Outsource_Service_ID", dr("Outsource_Service_ID")))
        params.Add(New SqlParameter("@OutsourceService_Received_Quantity", dr("OutsourceService_Received_Quantity")))
        params.Add(New SqlParameter("@OutsourceService_Currency_Exchange_Rate", dr("OutsourceService_Currency_Exchange_Rate")))
        params.Add(New SqlParameter("@OutsourceService_Total_Price_Currency", dr("OutsourceService_Total_Price_Currency")))
        params.Add(New SqlParameter("@OutsourceService_Assessible_Amount", dr("OutsourceService_Assessible_Amount")))
        params.Add(New SqlParameter("@OutsourceService_Custom_Duty_Rate", dr("OutsourceService_Custom_Duty_Rate")))
        params.Add(New SqlParameter("@OutsourceService_Custom_Duty_Amount", dr("OutsourceService_Custom_Duty_Amount")))
        params.Add(New SqlParameter("@OutsourceService_Federal_Excise_Duty_Rate", dr("OutsourceService_Federal_Excise_Duty_Rate")))
        params.Add(New SqlParameter("@OutsourceService_Federal_Excise_Duty_Amount", dr("OutsourceService_Federal_Excise_Duty_Amount")))
        params.Add(New SqlParameter("@OutsourceService_Sales_Tax_Rate", dr("OutsourceService_Sales_Tax_Rate")))
        params.Add(New SqlParameter("@OutsourceService_Sales_Tax_Amount", dr("OutsourceService_Sales_Tax_Amount")))
        params.Add(New SqlParameter("@OutsourceService_Income_Tax_Rate", dr("OutsourceService_Income_Tax_Rate")))
        params.Add(New SqlParameter("@OutsourceService_Income_Tax_Amount", dr("OutsourceService_Income_Tax_Amount")))
        params.Add(New SqlParameter("@OutsourceService_CAA_Charges", dr("OutsourceService_CAA_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Excise_Taxation_Charges", dr("OutsourceService_Excise_Taxation_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Bank_LC_Charges", dr("OutsourceService_Bank_LC_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Clearing_Charges", dr("OutsourceService_Clearing_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Insurance_Charges", dr("OutsourceService_Insurance_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Freight_Charges", dr("OutsourceService_Freight_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Other_Charges", dr("OutsourceService_Other_Charges")))
        params.Add(New SqlParameter("@OutsourceService_Total_Landed_Cost", dr("OutsourceService_Total_Landed_Cost")))
        params.Add(New SqlParameter("@OutsourceService_Unit_Landed_Cost", dr("OutsourceService_Unit_Landed_Cost")))


        Return params
    End Function


    ''Public Function GetPOItemCostDetailReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _itemID As String, ByVal _POTransactionID As String) As Result
    ''    Return PODO.GetPOItemCostDetailReport(_strRecord, _maxRecord, _itemID, _POTransactionID)
    ''End Function

    Public Function GetPOItemCostDetailReport(ByVal _itemID As String, ByVal _POTransactionID As String, ByVal _Supplier As String) As Result
        Return PODO.GetPOItemCostDetailReport(_itemID, _POTransactionID, _Supplier)
    End Function

    Private Function GetInvoiceDetailParams(ByVal POID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Purchase_Order_ID", POID))
        params.Add(New SqlParameter("@Invoice_No", dr("Invoice_No")))
        params.Add(New SqlParameter("@Invoice_Date", dr("Invoice_Date")))
        params.Add(New SqlParameter("@Invoice_Receipt_Date", dr("Invoice_Receipt_Date")))
        params.Add(New SqlParameter("@Invoice_Submission_Accounts_Date", dr("Invoice_Submission_Accounts_Date")))
        params.Add(New SqlParameter("@Invoice_Amount", dr("Invoice_Amount")))

        Return params
    End Function

    Public Function GetPOPaymentReport(ByVal PO_Transaction_ID As String) As Result
        Return PODO.GetPOPaymentReport(PO_Transaction_ID)
    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Return PODO.GetItemMasterData(status)
    End Function

    Public Function GetPOInvoiceDetailReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String) As Result
        Return PODO.GetPOInvoiceDetailReport(_FromDate, _ToDate, _Supplier)
    End Function

    Public Function GetPOItemRateCardReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String, ByVal _itemID As String) As Result
        Return PODO.GetPOItemRateCardReport(_FromDate, _ToDate, _Supplier, _itemID)
    End Function

    Public Function GetPOForeignItemRateCardReport(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Supplier As String, ByVal _itemID As String) As Result
        Return PODO.GetPOForeignItemRateCardReport(_FromDate, _ToDate, _Supplier, _itemID)
    End Function

    Public Function GetAMRTransactionIDListData(ByVal _prefix As String, ByVal _supplierid As Integer) As DataSet
        Return PODO.GetAMRTransactionIDListData(_prefix, _supplierid)
    End Function

    Public Function GetPOSourceTransactionData(ByVal Supplier_ID As String, ByVal Employee_ID As Integer, ByVal Is_non_Catalogue As Boolean, ByVal User_ID As String, ByVal PO_ID As Integer) As Result
        Return PODO.GetPOSourceTransactionData(Supplier_ID, Employee_ID, Is_non_Catalogue, User_ID, PO_ID)
    End Function
    Public Function GetSUpplierDetail() As Result
        Return PODO.GetSUpplierDetail()
    End Function

    Public Function GetSUpplierDetailbyID(ByVal Supplier_ID As Integer) As Result
        Return PODO.GetSUpplierDetailbyID(Supplier_ID)
    End Function
    Public Function GetTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
        Return PODO.GetTransactionID(AMRID, Prefix)
    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char) As Result
        Dim rst As Result
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type)
        Return rst
    End Function

    Public Function GetPRGenerated(ByVal PR_ID As String) As Result
        Return PODO.GetPRGenerated(PR_ID)
    End Function

    Public Function IsBravoUploaded(ByVal POID As String, ByVal isUploaded As Boolean) As Result
        Dim con As SqlConnection = PODO.GetConnection()
        Try
            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = PODO.UploadedByBravo(POID, isUploaded, trans)
            If rst.IsSuccessful Then
                trans.Commit()
            Else
                trans.Rollback()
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

#End Region

End Class
