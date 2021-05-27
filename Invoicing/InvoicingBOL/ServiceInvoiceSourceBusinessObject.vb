Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class ServiceInvoiceSourceBusinessObject

#Region "Declarations"

    Private ServiceInvoiceSourceDO As New ServiceInvoiceSourceDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    '' Master Data     
    Private _ServiceInvoiceSourceID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _Comment As String
    Private _TotalRentAmount As Double
    Private _TotalServiceAmount As Double
    Private _CustomerID As Long
    Private _CustomerPORef As String
    Private _StatusID As Integer
    Private _CurrencyID As Integer
    Private _PaymentDueDuration As Long

    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _PreparedComment As String
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _StatusChangedByID As String
    Private _StatusChangedDate As Date

    ' ''-- Attachment Declarations
    Private _ServiceInvoiceSourceAttachmentDetailID As Long
    Private _Attachment As String
    Private _AttachmentRefNo As String


    ''Source Source Detail
    'Private _SourceRefID As String

    ' '' Source Rental Item Detail
    'Private _RentalItemIGRID As Long
    'Private _RentalItemID As String
    'Private _SerialNo As String
    'Private _RentalItemQuantity As Integer

    ' '' Source Rental Link Detail
    'Private _RentalLinkDetailIGRID As Long
    'Private _RentalDescription As String
    'Private _RentalInvoiceStartDate As Date
    'Private _RentalInvoiceEndDate As Date
    'Private _RentalDurationTypeID As Integer
    'Private _RentalInvoiceDuration As Double
    'Private _RentAmount As Double
    'Private _TotalRentalAmount As Double

    ' '' Source Service Link Detail
    'Private _ServiceLinkDetailIGRID As Long
    'Private _OtherServiceID As Long
    'Private _ServiceQuantity As Integer
    'Private _ServiceInvoiceStartDate As Date
    'Private _ServiceInvoiceEndDate As Date
    'Private _ServiceDurationTypeID As Integer
    'Private _ServiceInvoiceDuration As Double
    'Private _ServiceAmount As Double
    'Private _TotalServicedAmount As Double

#End Region

#Region "Property Attachment"

    Public Property ServiceInvoiceSourceAttachmentDetailID() As Long
        Get
            Return _ServiceInvoiceSourceAttachmentDetailID
        End Get
        Set(ByVal value As Long)
            _ServiceInvoiceSourceAttachmentDetailID = value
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

    Public Property ServiceInvoiceSourceID() As Long
        Get
            Return _ServiceInvoiceSourceID
        End Get
        Set(ByVal value As Long)
            _ServiceInvoiceSourceID = value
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

    Public Property CustomerPORef() As String
        Get
            Return _CustomerPORef
        End Get
        Set(ByVal value As String)
            _CustomerPORef = value
        End Set
    End Property

    Public Property CurrencyID() As String
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As String)
            _CurrencyID = value
        End Set
    End Property

    Public Property PaymentDueDuration() As Long
        Get
            Return _PaymentDueDuration
        End Get
        Set(ByVal value As Long)
            _PaymentDueDuration = value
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

    Public Property TotalRentAmount() As Double
        Get
            Return _TotalRentAmount
        End Get
        Set(ByVal value As Double)
            _TotalRentAmount = value
        End Set
    End Property

    Public Property TotalServiceAmount() As Double
        Get
            Return _TotalServiceAmount
        End Get
        Set(ByVal value As Double)
            _TotalServiceAmount = value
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

#End Region

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Return ServiceInvoiceSourceDO.GetStartUpData()
    End Function

    Public Function GetServiceInvoiceSourceData(ByVal Transaction_ID As String) As Result
        Return ServiceInvoiceSourceDO.GetServiceInvoiceSourceData(Transaction_ID)
    End Function

    Public Function GetServiceInvoiceSourceData(ByVal ServiceInvoiceSourceID As Long) As Result
        Return ServiceInvoiceSourceDO.GetServiceInvoiceSourceData(ServiceInvoiceSourceID)
    End Function

    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Return ServiceInvoiceSourceDO.VerifySourceCustomer(SourceRefID)
    End Function

    Public Function InsertAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_ID", Me.ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Attachment", Me.Attachment))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))
        params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))

        Return ServiceInvoiceSourceDO.InsertAttachmentRecord(params)

    End Function

    Public Function UpdateAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_Attachment_Detail_ID", Me.ServiceInvoiceSourceAttachmentDetailID))
        params.Add(New SqlParameter("@Service_Invoice_Source_ID", Me.ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return ServiceInvoiceSourceDO.UpdateAttachmentRecord(params)

    End Function

    Public Function DeleteAttachmentRecord() As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Service_Invoice_Source_ID", Me.ServiceInvoiceSourceID))

        Return ServiceInvoiceSourceDO.DeleteAttachmentRecord(params)

    End Function

    Public Function GetAttachmentDetailData(ByVal ServiceInvoiceSourceID As Integer) As Result
        Return ServiceInvoiceSourceDO.GetAttachmentDetailData(ServiceInvoiceSourceID)
    End Function

    Public Function InsertRecord(ByVal dtServiceInvoiceSourceSourceDetail As DataTable, ByVal dtServiceInvoiceSourceRentalItemDetail As DataTable, ByVal dtServiceInvoiceSourceRentalLinkDetail As DataTable, ByVal dtServiceInvoiceSourceServiceLinkDetail As DataTable, ByVal userID As String, ByVal SISFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = ServiceInvoiceSourceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Total_Rent_Amount", Me.TotalRentAmount))
            params.Add(New SqlParameter("@Total_Service_Amount", Me.TotalServiceAmount))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Customer_PO_Ref", Me.CustomerPORef))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = ServiceInvoiceSourceDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2, detailParams3, detailParams4 As ArrayList
                Dim dr, dr2, dr3, dr4 As DataRow

                For Each dr In dtServiceInvoiceSourceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetServiceInvoiceSourceSourceDetailParams(rst.Identity, dr)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                If Not dtServiceInvoiceSourceRentalItemDetail Is Nothing Then

                    For Each dr2 In dtServiceInvoiceSourceRentalItemDetail.Rows
                        If Not dr2(0) Is System.DBNull.Value Then
                            detailParams2 = Me.GetServiceInvoiceSourceRentalItemDetailParams(rst.Identity, dr2)
                            rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceRentalItemDetailRecord(detailParams2, trans)

                            If Not rst2.IsSuccessful Then
                                trans.Rollback()
                                con.Close()
                                Return rst2
                            End If
                        End If
                    Next
                End If
                For Each dr3 In dtServiceInvoiceSourceRentalLinkDetail.Rows
                    If Not dr3(0) Is System.DBNull.Value Then
                        detailParams3 = Me.GetServiceInvoiceSourceRentalLinkDetailParams(rst.Identity, dr3)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceRentalLinkDetailRecord(detailParams3, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                For Each dr4 In dtServiceInvoiceSourceServiceLinkDetail.Rows
                    If Not dr4(0) Is System.DBNull.Value Then
                        detailParams4 = Me.GetServiceInvoiceSourceServiceLinkDetailParams(rst.Identity, dr4)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceServiceLinkDetailRecord(detailParams4, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = saBO.InsertRecord(userID, rst.Identity, SISFormID, ActivityTypes.PREPARED, sentTo, sentComments)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                trans.Commit()
                con.Close()
                Return rst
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

    Public Function UpdateRecord(ByVal dtServiceInvoiceSourceSourceDetail As DataTable, ByVal dtServiceInvoiceSourceRentalItemDetail As DataTable, ByVal dtServiceInvoiceSourceRentalLinkDetail As DataTable, ByVal dtServiceInvoiceSourceServiceLinkDetail As DataTable, ByVal userID As String, ByVal ServiceInvoiceSourceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = ServiceInvoiceSourceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Service_Invoice_Source_ID", Me.ServiceInvoiceSourceID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Total_Rent_Amount", Me.TotalRentAmount))
            params.Add(New SqlParameter("@Total_Service_Amount", Me.TotalServiceAmount))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Customer_PO_Ref", Me.CustomerPORef))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = ServiceInvoiceSourceDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2, detailParams3, detailParams4 As ArrayList
                Dim dr, dr2, dr3, dr4 As DataRow

                rst2 = ServiceInvoiceSourceDO.DeleteServiceInvoiceSourceSourceDetail(Me.ServiceInvoiceSourceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtServiceInvoiceSourceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetServiceInvoiceSourceSourceDetailParams(Me.ServiceInvoiceSourceID, dr)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ServiceInvoiceSourceDO.DeleteServiceInvoiceSourceRentalItemDetail(Me.ServiceInvoiceSourceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr2 In dtServiceInvoiceSourceRentalItemDetail.Rows
                    If Not dr2(0) Is System.DBNull.Value Then
                        detailParams2 = Me.GetServiceInvoiceSourceRentalItemDetailParams(Me.ServiceInvoiceSourceID, dr2)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceRentalItemDetailRecord(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ServiceInvoiceSourceDO.DeleteServiceInvoiceSourceRentalLinkDetail(Me.ServiceInvoiceSourceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr3 In dtServiceInvoiceSourceRentalLinkDetail.Rows
                    If Not dr3(0) Is System.DBNull.Value Then
                        detailParams3 = Me.GetServiceInvoiceSourceRentalLinkDetailParams(Me.ServiceInvoiceSourceID, dr3)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceRentalLinkDetailRecord(detailParams3, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ServiceInvoiceSourceDO.DeleteServiceInvoiceSourceServiceLinkDetail(Me.ServiceInvoiceSourceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr4 In dtServiceInvoiceSourceServiceLinkDetail.Rows
                    If Not dr4(0) Is System.DBNull.Value Then
                        detailParams4 = Me.GetServiceInvoiceSourceServiceLinkDetailParams(Me.ServiceInvoiceSourceID, dr4)
                        rst2 = ServiceInvoiceSourceDO.InsertServiceInvoiceSourceServiceLinkDetailRecord(detailParams4, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ForwardByUserSelection(userID, Me.ServiceInvoiceSourceID, ServiceInvoiceSourceFormID, sentTo, sentComments)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                trans.Commit()
                con.Close()
                Return rst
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

    Private Function GetServiceInvoiceSourceSourceDetailParams(ByVal ServiceInvoiceSourceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_ID", ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Source_Ref_ID", dr("Source_Ref_ID")))

        Return params
    End Function

    Private Function GetServiceInvoiceSourceRentalItemDetailParams(ByVal ServiceInvoiceSourceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_ID", ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Invoice_Generation_Request_ID", dr("Invoice_Generation_Request_ID")))
        params.Add(New SqlParameter("@Project_Completion_ID", dr("Project_Completion_ID")))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Serial_No", dr("Serial_No")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))

        Return params
    End Function

    Private Function GetServiceInvoiceSourceRentalLinkDetailParams(ByVal ServiceInvoiceSourceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_ID", ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Invoice_Generation_Request_ID", IIf(dr("Invoice_Generation_Request_ID") Is Nothing, DBNull.Value, dr("Invoice_Generation_Request_ID"))))
        params.Add(New SqlParameter("@Project_Completion_ID", IIf(dr("Project_Completion_ID") Is Nothing, DBNull.Value, dr("Project_Completion_ID"))))
        params.Add(New SqlParameter("@PH_Link_Detail_ID", IIf(dr("PH_Link_Detail_ID") Is Nothing, DBNull.Value, dr("PH_Link_Detail_ID"))))
        params.Add(New SqlParameter("@Rental_Description", dr("Rental_Description")))
        params.Add(New SqlParameter("@Rental_Invoice_Start_Date", dr("Rental_Invoice_Start_Date")))
        params.Add(New SqlParameter("@Rental_Invoice_End_Date", dr("Rental_Invoice_End_Date")))
        params.Add(New SqlParameter("@Rental_Duration_Type_ID", dr("Rental_Duration_Type_ID")))
        params.Add(New SqlParameter("@Rental_Invoice_Duration", dr("Rental_Invoice_Duration")))
        params.Add(New SqlParameter("@Rent_Amount", dr("Rent_Amount")))
        params.Add(New SqlParameter("@Total_Rent_Amount", dr("Total_Rent_Amount")))
        ''params.Add(New SqlParameter("@Comis_Date", dr("Comis_Date")))

        Return params
    End Function

    Private Function GetServiceInvoiceSourceServiceLinkDetailParams(ByVal ServiceInvoiceSourceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Service_Invoice_Source_ID", ServiceInvoiceSourceID))
        params.Add(New SqlParameter("@Invoice_Generation_Request_ID", IIf(dr("Invoice_Generation_Request_ID") Is Nothing, DBNull.Value, dr("Invoice_Generation_Request_ID"))))

        params.Add(New SqlParameter("@Project_Completion_ID", IIf(dr("Project_Completion_ID") Is Nothing, DBNull.Value, dr("Project_Completion_ID"))))
        params.Add(New SqlParameter("@PH_Link_Detail_ID", IIf(dr("PH_Link_Detail_ID") Is Nothing, DBNull.Value, dr("PH_Link_Detail_ID"))))
        params.Add(New SqlParameter("@Other_Service_ID", dr("Other_Service_ID")))
        params.Add(New SqlParameter("@Service_Description", dr("Service_Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Service_Invoice_Start_Date", IIf(dr("Service_Invoice_Start_Date") Is Nothing, DBNull.Value, dr("Service_Invoice_Start_Date"))))
        params.Add(New SqlParameter("@Service_Invoice_End_Date", IIf(dr("Service_Invoice_End_Date") Is Nothing, DBNull.Value, dr("Service_Invoice_End_Date"))))
        params.Add(New SqlParameter("@Service_Duration_Type_ID", IIf(dr("Service_Duration_Type_ID") Is Nothing, DBNull.Value, dr("Service_Duration_Type_ID"))))
        params.Add(New SqlParameter("@Service_Invoice_Duration", IIf(dr("Service_Invoice_Duration") Is Nothing, DBNull.Value, dr("Service_Invoice_Duration"))))
        params.Add(New SqlParameter("@Service_Amount", dr("Service_Amount")))
        params.Add(New SqlParameter("@Total_Service_Amount", dr("Total_Service_Amount")))

        Return params
    End Function

    Public Function GetSourceRentalItemDetailData(ByVal SourceRefID As String) As Result
        Return ServiceInvoiceSourceDO.GetSourceRentalItemDetailData(SourceRefID)
    End Function

    Public Function GetSourceRentalLinkDetailData(ByVal SourceRefID As String, ByVal LinkID As Integer) As Result
        Return ServiceInvoiceSourceDO.GetSourceRentalLinkDetailData(SourceRefID, LinkID)
    End Function

    Public Function GetSourceServiceLinkDetailData(ByVal SourceRefID As String, ByVal LinkID As Integer) As Result
        Return ServiceInvoiceSourceDO.GetSourceServiceLinkDetailData(SourceRefID, LinkID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal ServiceInvoiceSourceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, ServiceInvoiceSourceID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)
    End Function

    Public Function GetSourcePreviousInvoiceTransactionData(ByVal Transaction_ID As String) As Result
        Return ServiceInvoiceSourceDO.GetSourcePreviousInvoiceTransactionData(Transaction_ID)
    End Function

    Public Function GetTaskRecurrenceData(ByVal Transaction_ID As String) As Result
        Return ServiceInvoiceSourceDO.GetTaskRecurrenceData(Transaction_ID)
    End Function

    Public Function VerifyRentalLinkPeriod(ByVal TransactionID As String, ByVal SISRentalLinkDetailID As String, ByVal InvoiceGenerationRequestID As String, ByVal RentalInvoiceStartDate As Date, ByVal RentalInvoiceEndDate As Date, ByVal PHLinkDetailID As String) As Result
        Return ServiceInvoiceSourceDO.VerifyRentalLinkPeriod(TransactionID, SISRentalLinkDetailID, InvoiceGenerationRequestID, RentalInvoiceStartDate, RentalInvoiceEndDate, PHLinkDetailID)
    End Function

    Public Function VerifyServiceLinkPeriod(ByVal TransactionID As String, ByVal SISServiceLinkDetailID As String, ByVal InvoiceGenerationRequestID As String, ByVal ServiceInvoiceStartDate As Date, ByVal ServiceInvoiceEndDate As Date, ByVal OtherServiceID As Integer, ByVal PHLinkDetailID As String) As Result
        Return ServiceInvoiceSourceDO.VerifyServiceLinkPeriod(TransactionID, SISServiceLinkDetailID, InvoiceGenerationRequestID, ServiceInvoiceStartDate, ServiceInvoiceEndDate, OtherServiceID, PHLinkDetailID)
    End Function

    Public Function GetServiceInvoiceSourceListStartUpData() As Result
        Return ServiceInvoiceSourceDO.GetServiceInvoiceSourceListStartUpData()
    End Function

    Public Function GetServiceInvoiceSourceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _ServiceInvoiceSourceTransactionID As String, ByVal _SourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Customer As String, ByVal _UserID As String, ByVal _TransactionStatus As String) As Result
        Return ServiceInvoiceSourceDO.GetServiceInvoiceSourceList(_strRecord, _maxRecord, _Status, _ServiceInvoiceSourceTransactionID, _SourceRefID, _SentTo, _FromDate, _ToDate, _Customer, _UserID, _TransactionStatus)
    End Function

    Public Function GetSISReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return ServiceInvoiceSourceDO.GetSISReport(FromTransactionID, ToTransactionID)
    End Function

    Public Function GetBillingHistoryReport(ByVal IGR_Transaction_ID As String) As Result
        Return ServiceInvoiceSourceDO.GetBillingHistoryReport(IGR_Transaction_ID)
    End Function

#End Region
End Class
