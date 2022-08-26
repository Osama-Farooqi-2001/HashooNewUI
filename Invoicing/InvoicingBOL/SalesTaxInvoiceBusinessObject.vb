Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class SalesTaxInvoiceBusinessObject

#Region "Declarations"
    Private SalesTaxInvoiceDO As New SalesTaxInvoiceDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    '' Master Data     
    Private _SalesTaxInvoiceID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _Comment As String
    Private _CustomerID As Long
    Private _CustomerPORef As String
    Private _BankBranchDetailID As String
    Private _AdvanceInvoiceID As String
    Private _CurrencyID As Integer
    Private _StatusID As Integer
    Private _TotalSaleAmount As Double
    Private _PaymentDueDuration As Integer
    Private _SalesTaxNo As String
    Private _NTNNo As String
    Private _WthHoldingTax As Decimal
    Private _STax_Wth_Hold As Decimal
    Private _PaymentDueDate As Date
    Private _PropertyID As Integer
    Private _DepartmentID As Integer
    Private _PaymentAdvTransactionID As String


    Private _CRC_No As String
    Private _Ordered_For_Employee_ID As Long
    Private _Delivery_Date As DateTime
    Private _Received_By_Employee_ID As Long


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
    ''Changes by Owais 9-1-2018
    Private _ITSMNo As String
    ''

    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2Comment As String
    Private _Approved3ByID As String
    Private _Approved3Date As Date

    Private _IsApproved2Approved As Boolean
    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _IsReceivedApproved As Boolean
    Private _ReceivedByCustomer As String
    Private _ReceivedDateCustomer As Date


    ''-- Attachment Declarations
    Private _SalesTaxInvoiceAttachmentDetailID As Long
    Private _Attachment As String
    Private _AttachmentRefNo As String
    Private _SupplierInvoiceNo As String

    ''Source Trans Detail
    'Private _SourceRefID As String

    '' Item Detail
    'Private _ItemIGRID As Long
    'Private _ItemID As String
    'Private _SerialNo As String
    'Private _ItemQuantity As Integer
    'Private _ItemType As String
    'Private _ItemPHLinkDetailID As Long
    'Private _ItemSaleAmount As Double
    'Private _ItemSaleTaxRate As Double
    'Private _ItemSaleTaxAmount As Double
    'Private _ItemTotalSaleAmount As Double

    '' Other Item Detail
    'Private _OtherItemIGRID As Long
    'Private _OtherItemDescription As String
    'Private _OtherItemQuantity As Integer
    'Private _OtherItemPHLinkDetailID As Long
    'Private _OtherItemSaleAmount As Double
    'Private _OtherItemSaleTaxRate As Double
    'Private _OtherItemSaleTaxAmount As Double
    'Private _OtherItemTotalSaleAmount As Double

    ' ''-- Sales Tax Invoice Duplicate Detail Declarations 
    'Private _SalesTaxInvoiceDuplicateDetailID As Long
    'Private _InvoiceDate As Date
    'Private _InvoiceTypeID As Integer
#End Region

#Region "Property Attachment"
    Public Property PaymentAdvTransactionID() As String
        Get
            Return _PaymentAdvTransactionID
        End Get
        Set(ByVal value As String)
            _PaymentAdvTransactionID = value
        End Set
    End Property
    Public Property SalesTaxInvoiceAttachmentDetailID() As Long
        Get
            Return _SalesTaxInvoiceAttachmentDetailID
        End Get
        Set(ByVal value As Long)
            _SalesTaxInvoiceAttachmentDetailID = value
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

    Public Property SupplierInvoiceNo() As String
        Get
            Return _SupplierInvoiceNo
        End Get
        Set(ByVal value As String)
            _SupplierInvoiceNo = value
        End Set
    End Property

#End Region

#Region "Property Master"

    Public Property SalesTaxInvoiceID() As Long
        Get
            Return _SalesTaxInvoiceID
        End Get
        Set(ByVal value As Long)
            _SalesTaxInvoiceID = value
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

    Public Property Comment() As String
        Get
            Return _Comment
        End Get
        Set(ByVal value As String)
            _Comment = value
        End Set
    End Property

    Public Property CustomerID() As Long
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Long)
            _CustomerID = value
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

    Public Property NTNNo() As String
        Get
            Return _NTNNo
        End Get
        Set(ByVal value As String)
            _NTNNo = value
        End Set
    End Property

    Public Property WthHoldingTax As Decimal
        Get
            Return _WthHoldingTax
        End Get
        Set(ByVal value As Decimal)
            _WthHoldingTax = value
        End Set
    End Property

    Public Property STax_Wth_Hold As Decimal
        Get
            Return _STax_Wth_Hold
        End Get
        Set(ByVal value As Decimal)
            _STax_Wth_Hold = value
        End Set
    End Property
    Public Property CRC_No() As String
        Get
            Return _CRC_No
        End Get
        Set(ByVal value As String)
            _CRC_No = value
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
    Public Property PropertyID() As Integer
        Get
            Return _PropertyID
        End Get
        Set(ByVal value As Integer)
            _PropertyID = value
        End Set
    End Property
    Public Property DepartmentID() As Integer
        Get
            Return _DepartmentID
        End Get
        Set(ByVal value As Integer)
            _DepartmentID = value
        End Set
    End Property
    Public Property Ordered_For_Employee_ID() As Long
        Get
            Return _Ordered_For_Employee_ID
        End Get
        Set(ByVal value As Long)
            _Ordered_For_Employee_ID = value
        End Set
    End Property
    Public Property Delivery_Date() As DateTime
        Get
            Return _Delivery_Date
        End Get
        Set(ByVal value As DateTime)
            _Delivery_Date = value
        End Set
    End Property
    Public Property Received_By_Employee_ID() As Long
        Get
            Return _Received_By_Employee_ID
        End Get
        Set(ByVal value As Long)
            _Received_By_Employee_ID = value
        End Set
    End Property


    Public Property CustomerPORef() As String
        Get
            Return _CustomerPORef
        End Get
        Set(ByVal value As String)
            _CustomerPORef = value
        End Set
    End Property

    Public Property BankBranchDetailID() As String
        Get
            Return _BankBranchDetailID
        End Get
        Set(ByVal value As String)
            _BankBranchDetailID = value
        End Set
    End Property

    Public Property AdvanceInvoiceID() As String
        Get
            Return _AdvanceInvoiceID
        End Get
        Set(ByVal value As String)
            _AdvanceInvoiceID = value
        End Set
    End Property

    Public Property CurrencyID() As Integer
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As Integer)
            _CurrencyID = value
        End Set
    End Property

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
        End Set
    End Property

    Public Property TotalSaleAmount() As Double
        Get
            Return _TotalSaleAmount
        End Get
        Set(ByVal value As Double)
            _TotalSaleAmount = value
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

    ''Changes by Owais 9-1-2018
    Public Property ITSMNo() As String
        Get
            Return _ITSMNo
        End Get
        Set(ByVal value As String)
            _ITSMNo = value
        End Set
    End Property
    ''

    Public Property Approved2ByID() As String
        Get
            Return _Approved2ByID
        End Get
        Set(ByVal value As String)
            _Approved2ByID = value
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

    Public Property IsApproved2Approved() As Boolean
        Get
            Return Me._IsApproved2Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved2Approved = value
        End Set
    End Property

    Public Property ReceivedByID() As String
        Get
            Return _ReceivedByID
        End Get
        Set(ByVal value As String)
            _ReceivedByID = value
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

    Public Property ReceivedComment() As String
        Get
            Return _ReceivedComment
        End Get
        Set(ByVal value As String)
            _ReceivedComment = value
        End Set
    End Property

    Public Property IsReceivedApproved() As Boolean
        Get
            Return Me._IsReceivedApproved
        End Get
        Set(ByVal value As Boolean)
            _IsReceivedApproved = value
        End Set
    End Property

    Public Property ReceivedByCustomer() As String
        Get
            Return _ReceivedByCustomer
        End Get
        Set(ByVal value As String)
            _ReceivedByCustomer = value
        End Set
    End Property

    Public Property ReceivedDateCustomer() As Date
        Get
            Return _ReceivedDateCustomer
        End Get
        Set(ByVal value As Date)
            _ReceivedDateCustomer = value
        End Set
    End Property
    Public Property PaymentDueDuration() As Integer
        Get
            Return _PaymentDueDuration
        End Get
        Set(ByVal value As Integer)
            _PaymentDueDuration = value
        End Set
    End Property
    '' Sales Tex Invoice Source Detail
    'Public Property SourceRefID() As String
    '    Get
    '        Return _SourceRefID
    '    End Get
    '    Set(ByVal value As String)
    '        _SourceRefID = value
    '    End Set
    'End Property

    '' Item Detail
    'Public Property ItemIGRID() As Long
    '    Get
    '        Return _ItemIGRID
    '    End Get
    '    Set(ByVal value As Long)
    '        _ItemIGRID = value
    '    End Set
    'End Property

    'Public Property ItemPHLinkDetailID() As Long
    '    Get
    '        Return _ItemPHLinkDetailID
    '    End Get
    '    Set(ByVal value As Long)
    '        _ItemPHLinkDetailID = value
    '    End Set
    'End Property

    'Public Property ItemID() As String
    '    Get
    '        Return _ItemID
    '    End Get
    '    Set(ByVal value As String)
    '        _ItemID = value
    '    End Set
    'End Property

    'Public Property SerialNo() As String
    '    Get
    '        Return _SerialNo
    '    End Get
    '    Set(ByVal value As String)
    '        _SerialNo = value
    '    End Set
    'End Property

    'Public Property ItemType() As String
    '    Get
    '        Return _ItemType
    '    End Get
    '    Set(ByVal value As String)
    '        _ItemType = value
    '    End Set
    'End Property

    'Public Property ItemQuantity() As Integer
    '    Get
    '        Return _ItemQuantity
    '    End Get
    '    Set(ByVal value As Integer)
    '        _ItemQuantity = value
    '    End Set
    'End Property

    'Public Property ItemSaleAmount() As Double
    '    Get
    '        Return _ItemSaleAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _ItemSaleAmount = value
    '    End Set
    'End Property

    'Public Property ItemSaleTaxRate() As Double
    '    Get
    '        Return _ItemSaleTaxRate
    '    End Get
    '    Set(ByVal value As Double)
    '        _ItemSaleTaxRate = value
    '    End Set
    'End Property

    'Public Property ItemSaleTaxAmount() As Double
    '    Get
    '        Return _ItemSaleTaxAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _ItemSaleTaxAmount = value
    '    End Set
    'End Property

    'Public Property ItemTotalSaleAmount() As Double
    '    Get
    '        Return _ItemTotalSaleAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _ItemTotalSaleAmount = value
    '    End Set
    'End Property

    '' Other Item Detail
    'Public Property OtherItemIGRID() As Long
    '    Get
    '        Return _OtherItemIGRID
    '    End Get
    '    Set(ByVal value As Long)
    '        _OtherItemIGRID = value
    '    End Set
    'End Property

    'Public Property OtherItemPHLinkDetailID() As Long
    '    Get
    '        Return _OtherItemPHLinkDetailID
    '    End Get
    '    Set(ByVal value As Long)
    '        _OtherItemPHLinkDetailID = value
    '    End Set
    'End Property

    'Public Property OtherItemDescription() As String
    '    Get
    '        Return _OtherItemDescription
    '    End Get
    '    Set(ByVal value As String)
    '        _OtherItemDescription = value
    '    End Set
    'End Property

    'Public Property OtherItemQuantity() As Integer
    '    Get
    '        Return _OtherItemQuantity
    '    End Get
    '    Set(ByVal value As Integer)
    '        _OtherItemQuantity = value
    '    End Set
    'End Property

    'Public Property OtherItemSaleAmount() As Double
    '    Get
    '        Return _OtherItemSaleAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _OtherItemSaleAmount = value
    '    End Set
    'End Property

    'Public Property OtherItemSaleTaxRate() As Double
    '    Get
    '        Return _OtherItemSaleTaxRate
    '    End Get
    '    Set(ByVal value As Double)
    '        _OtherItemSaleTaxRate = value
    '    End Set
    'End Property

    'Public Property OtherItemSaleTaxAmount() As Double
    '    Get
    '        Return _OtherItemSaleTaxAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _OtherItemSaleTaxAmount = value
    '    End Set
    'End Property

    'Public Property OtherItemTotalSaleAmount() As Double
    '    Get
    '        Return _OtherItemTotalSaleAmount
    '    End Get
    '    Set(ByVal value As Double)
    '        _OtherItemTotalSaleAmount = value
    '    End Set
    'End Property
#End Region

#Region "Procedure"

    Public Function GetSTIItemTaxReport(ByVal FromDate As Date, ByVal ToDate As Date) As Result
        Return SalesTaxInvoiceDO.GetSTIItemTaxReport(FromDate, ToDate)
    End Function

    Public Function GetStartUpData(ByVal User_ID As String) As Result
        Return SalesTaxInvoiceDO.GetStartUpData(User_ID)
    End Function

    Public Function GetSalesTaxInvoiceData(ByVal Transaction_ID As String) As Result
        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceData(Transaction_ID)
    End Function
    ''zubaid
    Public Function GetValidUserID(ByVal User_ID As String) As Result
        Return SalesTaxInvoiceDO.GetValidUserID(User_ID)
    End Function

    Public Function GetValidSupplierID(ByVal User_ID As String) As Result
        Return SalesTaxInvoiceDO.GetValidSupplierID(User_ID)
    End Function

    Public Function GetPOPreparedBy(ByVal PO_ID As String) As Result
        Return SalesTaxInvoiceDO.GetPOPreparedBy(PO_ID)
    End Function

    Public Function GetSalesTaxInvoiceData(ByVal SalesTaxInvoiceID As Long) As Result
        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceData(SalesTaxInvoiceID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    'Public Function InsertAttachmentRecord() As Result
    '    Dim params As New ArrayList

    '    params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", Me.SalesTaxInvoiceID))
    '    params.Add(New SqlParameter("@Attachment", Me.Attachment))
    '    params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))
    '    params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))

    '    Return SalesTaxInvoiceDO.InsertAttachmentRecord(params)

    'End Function

    Public Function UpdateAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Sales_Tax_Invoice_Attachment_Detail_ID", Me.SalesTaxInvoiceAttachmentDetailID))
        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", Me.SalesTaxInvoiceID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return SalesTaxInvoiceDO.UpdateAttachmentRecord(params)

    End Function

    Public Function DeleteAttachmentRecord() As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", Me.SalesTaxInvoiceID))

        Return SalesTaxInvoiceDO.DeleteAttachmentRecord(params)

    End Function

    Public Function GetAttachmentDetailData(ByVal SalesTaxInvoiceID As Integer) As Result
        Return SalesTaxInvoiceDO.GetAttachmentDetailData(SalesTaxInvoiceID)
    End Function

    Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
        Return SalesTaxInvoiceDO.GetSourceItemDetailData(SourceRefID)
    End Function

    Public Function GetSourceServiceDetailData(ByVal SourceRefID As String) As Result
        Return SalesTaxInvoiceDO.GetSourceServicesDetailData(SourceRefID)
    End Function

    Public Function GetSalesTaxSiteAndServiceByCustomer(ByVal Customer_ID As Long) As Result
        Return SalesTaxInvoiceDO.GetSalesTaxSiteAndServiceByCustomer(Customer_ID)
    End Function


    'Public Function GetSourceOtherItemDetailData(ByVal SourceRefID As String) As Result
    '    Return SalesTaxInvoiceDO.GetSourceOtherItemDetailData(SourceRefID)
    'End Function

    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Return SalesTaxInvoiceDO.VerifySourceCustomer(SourceRefID)
    End Function

    Public Function InsertRecord(ByVal userID As String, ByVal Activity_Type_ID As Integer, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal requiredType As String, ByVal RoutingReason As Integer, ByVal dtSalesTaxInvoiceSourceDetail As DataTable, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceServiceDetail As DataTable, ByVal dtSalesTaxInvoiceAttachmentDetail As DataTable, ByVal Supplier_ID As Integer) As Result
        Return SalesTaxInvoiceDO.InsertMasterRecord(Me.TransactionDate, Me.Comment, Me.CustomerID, Me.SalesTaxNo, Me.NTNNo, Me.PaymentDueDuration, Me.TotalSaleAmount, Me.WthHoldingTax, Me.CRC_No, Me.Ordered_For_Employee_ID, Me.Delivery_Date, Me.Received_By_Employee_ID, Me.STax_Wth_Hold, Me.CurrencyID, Me.StatusID, Me.PreparedByID, Me.PreparedDate, Me.PreparedComment, Me.PropertyID, Me.PaymentDueDate, Me.DepartmentID, Me.CurrencyID, userID, Activity_Type_ID, SalesTaxInvoiceFormID, sentTo, sentComments, requiredType, RoutingReason, dtSalesTaxInvoiceSourceDetail, dtSalesTaxInvoiceItemDetail, dtSalesTaxInvoiceServiceDetail, dtSalesTaxInvoiceAttachmentDetail, Supplier_ID)
    End Function

    Public Function AutoInsertRecord(ByVal TransactionID As String, ByVal UserID As String) As Result
        Return SalesTaxInvoiceDO.AutoInsertRecord(TransactionID, UserID)
    End Function

    'Public Function InsertRecord(ByVal dtSalesTaxInvoiceSourceDetail As DataTable, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceServiceDetail As DataTable, ByVal userID As String, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal dtAMRAttachmentDetail As DataTable) As Result
    '    Dim params As New ArrayList
    '    Dim con As SqlConnection = SalesTaxInvoiceDO.GetConnection()
    '    Try
    '        params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
    '        params.Add(New SqlParameter("@Comment", Me.Comment))
    '        params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
    '        params.Add(New SqlParameter("@Sales_Tax_No", Me.SalesTaxNo))
    '        params.Add(New SqlParameter("@NTN_No", Me.NTNNo))
    '        params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))
    '        params.Add(New SqlParameter("@Total_Sale_Amount", Me.TotalSaleAmount))
    '        params.Add(New SqlParameter("@WthHoldingTax", Me.WthHoldingTax))

    '        params.Add(New SqlParameter("@CRC_No", Me.CRC_No))
    '        params.Add(New SqlParameter("@Ordered_For_Employee_ID", Me.Ordered_For_Employee_ID))
    '        params.Add(New SqlParameter("@Delivery_Date", Me.Delivery_Date))
    '        params.Add(New SqlParameter("@Received_By_Employee_ID", Me.Received_By_Employee_ID))
    '        params.Add(New SqlParameter("@STax_Wth_Hold", Me.STax_Wth_Hold))



    '        ''params.Add(New SqlParameter("@Bank_Branch_Detail_ID", IIf(Me.BankBranchDetailID = "", DBNull.Value, Me.BankBranchDetailID)))
    '        ''params.Add(New SqlParameter("@Advance_Invoice_Ref_ID", IIf(Me.AdvanceInvoiceID = "", DBNull.Value, Me.AdvanceInvoiceID)))
    '        params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
    '        params.Add(New SqlParameter("@Status_ID", Me.StatusID))
    '        'params.Add(New SqlParameter("@Total_Amount", Me.TotalSaleAmount))
    '        params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
    '        params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
    '        params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))


    '        con.Open()
    '        Dim trans As SqlTransaction = con.BeginTransaction()
    '        Dim rst As Result = SalesTaxInvoiceDO.InsertMasterRecord(params, trans)

    '        If rst.IsSuccessful Then

    '            Dim rst2, rst5 As Result
    '            Dim detailParams, detailParams2, detailParams3 As ArrayList
    '            Dim dr, dr2, dr3 As DataRow

    '            For Each dr In dtSalesTaxInvoiceSourceDetail.Rows
    '                If Not dr(0) Is System.DBNull.Value Then
    '                    detailParams = Me.GetSalesTaxInvoiceSourceDetailParams(rst.Identity, dr)
    '                    rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceSourceDetailRecord(detailParams, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next

    '            For Each dr3 In dtAMRAttachmentDetail.Rows
    '                If Not dr3(0) Is System.DBNull.Value Then
    '                    detailParams3 = Me.GetAttachmentDetailParams(rst.Identity, dr3, trans)
    '                    rst5 = SalesTaxInvoiceDO.InsertAttachmentRecord(detailParams3, trans)
    '                    If Not rst5.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst5
    '                    End If
    '                End If
    '            Next

    '            For Each dr2 In dtSalesTaxInvoiceItemDetail.Rows
    '                If Not dr2(0) Is System.DBNull.Value Then
    '                    detailParams2 = Me.GetSalesTaxInvoiceItemDetailParams(rst.Identity, dr2)
    'rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceItemDetailRecord(detailParams2, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next

    '            For Each dr2 In dtSalesTaxInvoiceServiceDetail.Rows
    '                If Not dr2(0) Is System.DBNull.Value Then
    '                    detailParams2 = Me.GetSalesTaxInvoiceServiceDetailParams(rst.Identity, dr2)
    '                    rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceServiceDetailRecord(detailParams2, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next
    '            'For Each dr3 In dtSalesTaxInvoiceOtherItemDetail.Rows
    '            '    If Not dr3(0) Is System.DBNull.Value Then
    '            '        detailParams3 = Me.GetSalesTaxInvoiceOtherItemDetailParams(rst.Identity, dr3)
    '            '        rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceOtherItemDetailRecord(detailParams3, trans)

    '            '        If Not rst2.IsSuccessful Then
    '            '            trans.Rollback()
    '            '            con.Close()
    '            '            Return rst2
    '            '        End If
    '            '    End If
    '            'Next

    '            rst2 = saBO.InsertRecord(userID, rst.Identity, SalesTaxInvoiceFormID, ActivityTypes.PREPARED, sentTo, sentComments)

    '            If Not rst2.IsSuccessful Then
    '                trans.Rollback()
    '                con.Close()
    '                Return rst2
    '            End If

    '            trans.Commit()
    '            con.Close()
    '            Return rst
    '        Else
    '            trans.Rollback()
    '            con.Close()
    '            Return rst
    '        End If

    '    Catch ex As Exception
    '        Dim rst As New Result
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        con.Close()
    '        Return rst
    '    Finally
    '        con.Close()
    '    End Try
    'End Function

    Public Function UpdateRecord(ByVal userID As String, ByVal Activity_Type_ID As Integer, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal requiredType As String, ByVal RoutingReason As Integer, ByVal IsLastApproval As Boolean, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceAttachmentDetail As DataTable, ByVal PreparedByEmpID As Integer, ByVal InvoiceDate As String) As Result
        Return SalesTaxInvoiceDO.UpdateMasterRecord(Me.SalesTaxInvoiceID, Me.StatusID, Me.TotalSaleAmount, Me.ModifiedByID, Me.Approved1ByID, Me.Approved1Date, Me.Approved1Comment, Me.Approved2ByID, Me.Approved2Date, Me.Approved2Comment, Me.Approved3ByID, Me.Approved3Date, IIf(IsLastApproval = True, Me.ModifiedByID, String.Empty), Me.WthHoldingTax, Me.STax_Wth_Hold, Me.SupplierInvoiceNo, userID, Activity_Type_ID, SalesTaxInvoiceFormID, sentTo, sentComments, requiredType, RoutingReason, IsLastApproval, dtSalesTaxInvoiceItemDetail, dtSalesTaxInvoiceAttachmentDetail, PreparedByEmpID, InvoiceDate)
    End Function

    'Public Function UpdateRecord(ByVal dtSalesTaxInvoiceSourceDetail As DataTable, ByVal dtSalesTaxInvoiceItemDetail As DataTable, ByVal dtSalesTaxInvoiceServiceDetail As DataTable, ByVal userID As String, ByVal SalesTaxInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
    '    Dim params As New ArrayList

    '    Dim con As SqlConnection = SalesTaxInvoiceDO.GetConnection()
    '    Try
    '        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", Me.SalesTaxInvoiceID))
    '        params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
    '        params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
    '        params.Add(New SqlParameter("@Comment", Me.Comment))
    '        params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
    '        params.Add(New SqlParameter("@Sales_Tax_No", Me.SalesTaxNo))
    '        params.Add(New SqlParameter("@NTN_No", Me.NTNNo))
    '        ''params.Add(New SqlParameter("@Advance_Invoice_Ref_ID", IIf(Me.AdvanceInvoiceID = "", DBNull.Value, Me.AdvanceInvoiceID)))
    '        params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
    '        params.Add(New SqlParameter("@Status_ID", Me.StatusID))
    '        params.Add(New SqlParameter("@Total_Sale_Amount", Me.TotalSaleAmount))
    '        params.Add(New SqlParameter("@WthHoldingTax", Me.WthHoldingTax))
    '        params.Add(New SqlParameter("@STax_Wth_Hold", Me.STax_Wth_Hold))

    '        params.Add(New SqlParameter("@CRC_No", Me.CRC_No))
    '        params.Add(New SqlParameter("@Ordered_For_Employee_ID", Me.Ordered_For_Employee_ID))
    '        params.Add(New SqlParameter("@Delivery_Date", Me.Delivery_Date))
    '        params.Add(New SqlParameter("@Received_By_Employee_ID", Me.Received_By_Employee_ID))

    '        params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))

    '        If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
    '            params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
    '            params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
    '        End If

    '        'If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
    '        '    params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
    '        '    params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
    '        'End If

    '        If Me.IsApproved1Approved Then
    '            params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
    '            params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
    '            params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
    '            params.Add(New SqlParameter("@ITSMNo", Me._ITSMNo))
    '        End If

    '        If Me.IsApproved2Approved Then
    '            params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
    '            params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
    '            params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
    '        End If

    '        If Me.IsReceivedApproved Then
    '            params.Add(New SqlParameter("@Received_By_ID", Me.ReceivedByID))
    '            params.Add(New SqlParameter("@Received_Date", Me.ReceivedDate))
    '            params.Add(New SqlParameter("@Received_Comment", Me.ReceivedComment))
    '        End If

    '        params.Add(New SqlParameter("@Received_By_Customer", Me.ReceivedByCustomer))
    '        If Not Me.ReceivedDateCustomer = Nothing Then
    '            params.Add(New SqlParameter("@Received_Date_Customer", Me.ReceivedDateCustomer))
    '        End If

    '        If Not Me.SupplierInvoiceNo = Nothing Then
    '            params.Add(New SqlParameter("@Supplier_Invoice_No", Me.SupplierInvoiceNo))
    '        End If

    '        con.Open()
    '        Dim trans As SqlTransaction = con.BeginTransaction()

    'Dim rst As Result = SalesTaxInvoiceDO.UpdateMasterRecord(params, trans)

    '        If rst.IsSuccessful Then
    '            Dim rst2 As Result
    '            Dim detailParams, detailParams2, detailParams3 As ArrayList
    '            Dim dr, dr2, dr3 As DataRow

    '            rst2 = SalesTaxInvoiceDO.DeleteSalesTaxInvoiceSourceDetail(Me.SalesTaxInvoiceID, trans)

    '            If Not rst2.IsSuccessful Then
    '                trans.Rollback()
    '                con.Close()
    '                Return rst2
    '            End If

    '            For Each dr In dtSalesTaxInvoiceSourceDetail.Rows
    '                If Not dr(0) Is System.DBNull.Value Then
    '                    detailParams = Me.GetSalesTaxInvoiceSourceDetailParams(Me.SalesTaxInvoiceID, dr)
    '                    rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceSourceDetailRecord(detailParams, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next

    '            rst2 = SalesTaxInvoiceDO.DeleteSalesTaxInvoiceItemDetail(Me.SalesTaxInvoiceID, trans)

    '            If Not rst2.IsSuccessful Then
    '                trans.Rollback()
    '                con.Close()
    '                Return rst2
    '            End If

    '            For Each dr2 In dtSalesTaxInvoiceItemDetail.Rows
    '                If Not dr2(0) Is System.DBNull.Value Then
    '                    detailParams2 = Me.GetSalesTaxInvoiceItemDetailParams(Me.SalesTaxInvoiceID, dr2)
    '                    rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceItemDetailRecord(detailParams2, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next

    '            rst2 = SalesTaxInvoiceDO.DeleteSalesTaxInvoiceServiceDetail(Me.SalesTaxInvoiceID, trans)

    '            If Not rst2.IsSuccessful Then
    '                trans.Rollback()
    '                con.Close()
    '                Return rst2
    '            End If

    '            For Each dr2 In dtSalesTaxInvoiceServiceDetail.Rows
    '                If Not dr2(0) Is System.DBNull.Value Then
    '                    detailParams2 = Me.GetSalesTaxInvoiceServiceDetailParams(Me.SalesTaxInvoiceID, dr2)
    '                    rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceServiceDetailRecord(detailParams2, trans)

    '                    If Not rst2.IsSuccessful Then
    '                        trans.Rollback()
    '                        con.Close()
    '                        Return rst2
    '                    End If
    '                End If
    '            Next

    '            'rst2 = SalesTaxInvoiceDO.DeleteSalesTaxInvoiceOtherItemDetail(Me.SalesTaxInvoiceID, trans)

    '            'If Not rst2.IsSuccessful Then
    '            '    trans.Rollback()
    '            '    con.Close()
    '            '    Return rst2
    '            'End If

    '            'For Each dr3 In dtSalesTaxInvoiceOtherItemDetail.Rows
    '            '    If Not dr3(0) Is System.DBNull.Value Then
    '            '        detailParams3 = Me.GetSalesTaxInvoiceOtherItemDetailParams(Me.SalesTaxInvoiceID, dr3)
    '            '        rst2 = SalesTaxInvoiceDO.InsertSalesTaxInvoiceOtherItemDetailRecord(detailParams3, trans)

    '            '        If Not rst2.IsSuccessful Then
    '            '            trans.Rollback()
    '            '            con.Close()
    '            '            Return rst2
    '            '        End If
    '            '    End If
    '            'Next

    '            rst2 = ForwardByUserSelection(userID, Me.SalesTaxInvoiceID, SalesTaxInvoiceFormID, sentTo, sentComments)

    '            If Not rst2.IsSuccessful Then
    '                trans.Rollback()
    '                con.Close()
    '                Return rst2
    '            End If

    '            trans.Commit()
    '            con.Close()
    '            Return rst
    '        Else
    '            trans.Rollback()
    '            con.Close()
    '            Return rst
    '        End If

    '    Catch ex As Exception
    '        Dim rst As New Result
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        con.Close()
    '        Return rst
    '    Finally
    '        con.Close()
    '    End Try
    'End Function

    Private Function GetSalesTaxInvoiceSourceDetailParams(ByVal SalesTaxInvoiceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", SalesTaxInvoiceID))
        params.Add(New SqlParameter("@Source_Ref_ID", dr("Source_Ref_ID")))

        Return params
    End Function

    Private Function GetSalesTaxInvoiceItemDetailParams(ByVal SalesTaxInvoiceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", SalesTaxInvoiceID))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        'params.Add(New SqlParameter("@Unit", dr("Unit")))
        params.Add(New SqlParameter("@Unit_Amount", dr("Unit_Amount")))
        params.Add(New SqlParameter("@GST_Percentage", dr("GST_Percentage")))
        params.Add(New SqlParameter("@Additional_Tax_Percentage", dr("Additional_Tax_Percentage")))
        params.Add(New SqlParameter("@Serial_No", dr("Serial_No")))
        'params.Add(New SqlParameter("@Total_Sale_Amount", dr("Total_Sale_Amount")))

        Return params
    End Function

    Private Function GetSalesTaxInvoiceServiceDetailParams(ByVal SalesTaxInvoiceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", SalesTaxInvoiceID))
        'params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))
        params.Add(New SqlParameter("@Service_ID", dr("Service_ID")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@One_Time_Charges", dr("One_Time_Charges")))

        'params.Add(New SqlParameter("@Start_Date", dr("Start_Date")))
        'params.Add(New SqlParameter("@End_Date", dr("End_Date")))
        'params.Add(New SqlParameter("@Unit", dr("Unit")))
        params.Add(New SqlParameter("@Unit_Price", dr("Unit_Price")))
        params.Add(New SqlParameter("@Tax_Rate", dr("Tax_Rate")))
        params.Add(New SqlParameter("@Additional_Tax_Percentage", dr("Additional_Tax_Percentage")))
        'params.Add(New SqlParameter("@Total_Sale_Amount", dr("Total_Sale_Amount")))

        Return params
    End Function

    'Private Function GetSalesTaxInvoiceOtherItemDetailParams(ByVal SalesTaxInvoiceID As Long, ByVal dr As DataRow) As ArrayList

    '    Dim params As New ArrayList
    '    params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", SalesTaxInvoiceID))
    '    params.Add(New SqlParameter("@Invoice_Generation_Request_ID", dr("Invoice_Generation_Request_ID")))
    '    params.Add(New SqlParameter("@Project_Completion_ID", dr("Project_Completion_ID")))
    '    params.Add(New SqlParameter("@PH_Link_Detail_ID", dr("PH_Link_Detail_ID")))
    '    params.Add(New SqlParameter("@Other_Item_Description", dr("Other_Item_Description")))
    '    params.Add(New SqlParameter("@Quantity", dr("Quantity")))
    '    params.Add(New SqlParameter("@Sale_Amount", dr("Sale_Amount")))
    '    params.Add(New SqlParameter("@Sale_Tax_Rate", dr("Sale_Tax_Rate")))
    '    params.Add(New SqlParameter("@Sale_Tax_Amount", dr("Sale_Tax_Amount")))
    '    params.Add(New SqlParameter("@Total_Sale_Amount", dr("Total_Sale_Amount")))

    '    Return params
    'End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal SalesTaxInvoiceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, SalesTaxInvoiceID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, SalesTaxInvoiceID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, SalesTaxInvoiceID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, SalesTaxInvoiceID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Public Function GetSalesTaxInvoiceListStartUpData() As Result
        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceListStartUpData()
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

        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceList(_strRecord,
                                                        _maxRecord,
                                                        _Status,
                                                        _SalesTaxInvoiceTransactionID,
                                                        _SourceRefID,
                                                        _FromDate,
                                                        _ToDate,
                                                        _Customer,
                                                        _Item,
                                                        _UserID,
                                                        _User_Supplier_ID,
                                                        _Supplier_ID)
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

        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceListExcel(
                                                        _Status,
                                                        _SalesTaxInvoiceTransactionID,
                                                        _SourceRefID,
                                                        _FromDate,
                                                        _ToDate,
                                                        _Customer,
                                                        _Item,
                                                        _UserID,
                                                        _User_Supplier_ID,
                                                        _Supplier_ID)
    End Function

    Public Function GetSTIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return SalesTaxInvoiceDO.GetSTIReport(FromTransactionID, ToTransactionID)
    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Return SalesTaxInvoiceDO.GetItemMasterData(status)
    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Return SalesTaxInvoiceDO.GetItemData(ItemID)
    End Function

    Public Function GetSalesTaxInvoiceCustomerData(ByVal CustomerID As Long) As Result
        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceCustomerData(CustomerID)
    End Function

    Public Function GetTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
        Return SalesTaxInvoiceDO.GetTransactionID(AMRID, Prefix)
    End Function

    Private Function GetAttachmentDetailParams(ByVal AMRID As Long, ByVal dr As DataRow, ByVal trans As SqlTransaction) As ArrayList
        Dim params As New ArrayList
        Dim rst2 As Result = SalesTaxInvoiceDO.GetTransactionID(AMRID, "STI", trans)
        Dim strTransactionID As String
        Dim NewfileName As String
        Dim TransactionId As String
        If rst2.IsSuccessful = True Then
            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
            Dim ExistingFileName As String = dr("Attachment").ToString()
            Dim FourthparamFileName As String = ExistingFileName.Split("-")(3).Trim()
            Dim attachmentdetailid As String = ExistingFileName.Split("-")(2).Trim()
            NewfileName = String.Concat(companyid, "-", strTransactionID & "-" & attachmentdetailid & "-" & FourthparamFileName)
            TransactionId = String.Concat(companyid, "-", strTransactionID)
            params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", AMRID))
            'params.Add(New SqlParameter("@AMR_Attachment_Type_ID", dr("AMR_Attachment_Type_ID")))
            params.Add(New SqlParameter("@Attachment", FourthparamFileName))
            'params.Add(New SqlParameter("@Attachment_Ref_No", dr("Attachment_Ref_No")))
            params.Add(New SqlParameter("@Transaction_ID", TransactionId))
        End If
        Return params
    End Function

    Public Function SupplierProfile(ByVal Prefix As String) As Result
        Return SalesTaxInvoiceDO.SupplierProfile(Prefix)
    End Function

    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Return SalesTaxInvoiceDO.Company_Footer(Company_Name)
    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char) As Result
        Dim rst As Result
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type)
        Return rst
    End Function

    Public Function GetPOGenerated(ByVal PO_ID As String, ByVal RN_ID As String) As Result
        Return SalesTaxInvoiceDO.GetPOGenerated(PO_ID, RN_ID)
    End Function


    Public Function Get_Supplier_UserID(ByVal SupplierID As Integer) As Result
        Return SalesTaxInvoiceDO.Get_Supplier_UserID(SupplierID)
    End Function

    Public Function Get_Employee_Email(ByVal User_ID As String) As Result
        Return SalesTaxInvoiceDO.Get_Employee_Email(User_ID)
    End Function

    Public Function GetApprovalSequence(ByVal Form_ID As Integer, ByVal Branch_ID As Integer, ByVal Approval_Sequence As Integer) As Result
        Return SalesTaxInvoiceDO.GetApprovalSequence(Form_ID, Branch_ID, Approval_Sequence)
    End Function

    Public Function Get_Supplier_Email(ByVal SupplierId As Integer) As Result
        Return SalesTaxInvoiceDO.Get_Supplier_Email(SupplierId)
    End Function

    Public Function GetPRIDByPOID(ByVal POID As String, ByVal ReceiptID As String) As Result
        Return SalesTaxInvoiceDO.GetPRIDByPOID(POID, ReceiptID)
    End Function



    Public Function Get_SALES_TAX_INVOICE_ATTACHMENT_ID(ByVal SalesTaxInvoiceID As Integer) As Result
        Return SalesTaxInvoiceDO.Get_SALES_TAX_INVOICE_ATTACHMENT_ID(SalesTaxInvoiceID)
    End Function



#End Region

#Region "ReportProcedure"
    Public Function GetStartUpDataReport(ByVal UserID As String) As Result
        Return SalesTaxInvoiceDO.GetStartUpDataReport(UserID)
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

        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceReport(_strRecord,
                                                        _SalesTaxInvoiceTransactionID,
                                                        _POID,
                                                        _ReceiptID,
                                                        _Property,
                                                        _ItemGroup,
                                                        _Item,
                                                        _Supplier_ID,
                                                        _Pendingaction,
                                                        _Payment_Status,
                                                        _FromDate,
                                                        _ToDate,
                                                        _Status,
                                                        _User_ID,
                                                        _Store_ID,
                                                        _ShowArticles,
                                                        _FromDueDate,
                                                        _ToDueDate,
                                                        _InvoiceNo,
                                                        _LastSentTo)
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
        Return SalesTaxInvoiceDO.GetSalesTaxInvoiceReportExcel(_SalesTaxInvoiceTransactionID,
                                                        _POID,
                                                        _ReceiptID,
                                                        _Property,
                                                        _ItemGroup,
                                                        _Item,
                                                        _Supplier_ID,
                                                        _Pendingaction,
                                                        _Payment_Status,
                                                        _FromDate,
                                                        _ToDate,
                                                        _Status,
                                                        _User_ID,
                                                        _ShowArticles,
                                                        _Store_ID,
                                                        _FromDueDate,
                                                        _ToDueDate,
                                                        _InvoiceNo,
                                                        _LastSentTo)
    End Function



#End Region

End Class
