Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class CommercialInvoiceBusinessObject

#Region "Declarations"

    Private CommercialInvoiceDO As New CommercialInvoiceDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    '' Master Data     
    Private _CommercialInvoiceID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _CustomerID As Long
    Private _StatusID As Integer
    Private _CurrencyID As Integer
    Private _Comment As String
    Private _TotalAmount As Double
    Private _AdvanceAmount As Double
    Private _CreditNoteAmount As Double
    Private _PaymentDueDuration As Integer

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
    Private _Approved2Comment As String
    Private _IsApproved2Approved As Boolean
    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _IsReceivedApproved As Boolean
    Private _ReceivedByCustomer As String
    Private _ReceivedDateCustomer As Date

#End Region

#Region "Property Master"

    Public Property CommercialInvoiceID() As Long
        Get
            Return _CommercialInvoiceID
        End Get
        Set(ByVal value As Long)
            _CommercialInvoiceID = value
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

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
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

    Public Property TotalAmount() As Double
        Get
            Return _TotalAmount
        End Get
        Set(ByVal value As Double)
            _TotalAmount = value
        End Set
    End Property

    Public Property AdvanceAmount() As Double
        Get
            Return _AdvanceAmount
        End Get
        Set(ByVal value As Double)
            _AdvanceAmount = value
        End Set
    End Property

    Public Property CreditNoteAmount() As Double
        Get
            Return _CreditNoteAmount
        End Get
        Set(ByVal value As Double)
            _CreditNoteAmount = value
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

    Public Property PaymentDueDuration() As Integer
        Get
            Return _PaymentDueDuration
        End Get
        Set(ByVal value As Integer)
            _PaymentDueDuration = value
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

#End Region

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Return CommercialInvoiceDO.GetStartUpData()
    End Function

    Public Function GetCommercialInvoiceData(ByVal Transaction_ID As String) As Result
        Return CommercialInvoiceDO.GetCommercialInvoiceData(Transaction_ID)
    End Function

    Public Function GetCommercialInvoiceData(ByVal CommercialInvoiceID As Long) As Result
        Return CommercialInvoiceDO.GetCommercialInvoiceData(CommercialInvoiceID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function GetCommercialInvoiceCustomerData(ByVal CustomerID As Long) As Result
        Return CommercialInvoiceDO.GetCommercialInvoiceCustomerData(CustomerID)
    End Function

    Public Function InsertRecord(ByVal dtCommercialInvoiceSourceDetail As DataTable, ByVal dtCommercialInvoiceItemDetail As DataTable, ByVal dtCommercialInvoiceServiceDetail As DataTable, ByVal userID As String, ByVal CommercialInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = CommercialInvoiceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))
            params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = CommercialInvoiceDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2 As ArrayList
                Dim dr, dr2 As DataRow

                If (dtCommercialInvoiceSourceDetail.Rows.Count > 0) Then
                    For Each dr In dtCommercialInvoiceSourceDetail.Rows
                        If Not dr(0) Is System.DBNull.Value Then
                            detailParams = Me.GetCommercialInvoiceSourceDetailParams(rst.Identity, dr)
                            rst2 = CommercialInvoiceDO.InsertCommercialInvoiceSourceDetailRecord(detailParams, trans)

                            If Not rst2.IsSuccessful Then
                                trans.Rollback()
                                con.Close()
                                Return rst2
                            End If
                        End If
                    Next
                End If

                If (Not dtCommercialInvoiceItemDetail Is Nothing) Then
                    For Each dr2 In dtCommercialInvoiceItemDetail.Rows
                        If Not dr2(0) Is System.DBNull.Value Then
                            detailParams2 = Me.GetCommercialInvoiceItemDetailParams(rst.Identity, dr2)
                            rst2 = CommercialInvoiceDO.InsertCommercialInvoiceItemDetailRecord(detailParams2, trans)

                            If Not rst2.IsSuccessful Then
                                trans.Rollback()
                                con.Close()
                                Return rst2
                            End If
                        End If
                    Next
                End If

                If (Not dtCommercialInvoiceServiceDetail Is Nothing) Then
                    For Each dr2 In dtCommercialInvoiceServiceDetail.Rows
                        If Not dr2(0) Is System.DBNull.Value Then
                            detailParams2 = Me.GetSalesTaxInvoiceServiceDetailParams(rst.Identity, dr2)
                            rst2 = CommercialInvoiceDO.InsertCommercialInvoiceServiceDetailRecord(detailParams2, trans)

                            If Not rst2.IsSuccessful Then
                                trans.Rollback()
                                con.Close()
                                Return rst2
                            End If
                        End If
                    Next
                End If

                rst2 = saBO.InsertRecord(userID, rst.Identity, CommercialInvoiceFormID, ActivityTypes.PREPARED, sentTo, sentComments)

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

    Private Function GetSalesTaxInvoiceServiceDetailParams(ByVal SalesTaxInvoiceID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Commercial_Invoice_ID", SalesTaxInvoiceID))
        'params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))
        params.Add(New SqlParameter("@Service_ID", dr("Service_ID")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@Start_Date", dr("Start_Date")))
        params.Add(New SqlParameter("@End_Date", dr("End_Date")))
        'params.Add(New SqlParameter("@Unit", dr("Unit")))
        params.Add(New SqlParameter("@Unit_Price", dr("Unit_Price")))
        'params.Add(New SqlParameter("@Tax_Rate", dr("Tax_Rate")))
        'params.Add(New SqlParameter("@Additional_Tax_Percentage", dr("Additional_Tax_Percentage")))
        'params.Add(New SqlParameter("@Total_Sale_Amount", dr("Total_Sale_Amount")))

        Return params
    End Function

    Public Function UpdateRecord(ByVal dtCommercialInvoiceSourceDetail As DataTable, ByVal dtCommercialInvoiceItemDetail As DataTable, ByVal dtCommercialInvoiceServiceDetail As DataTable, ByVal userID As String, ByVal CommercialInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = CommercialInvoiceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Commercial_Invoice_ID", Me.CommercialInvoiceID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@Payment_Due_Duration", Me.PaymentDueDuration))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            'If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
            '    params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
            '    params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            'End If

            If Me.IsApproved1Approved Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
            End If

            If Me.IsApproved2Approved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
            End If

            If Me.IsReceivedApproved Then
                params.Add(New SqlParameter("@Received_By_ID", Me.ReceivedByID))
                params.Add(New SqlParameter("@Received_Date", Me.ReceivedDate))
                params.Add(New SqlParameter("@Received_Comment", Me.ReceivedComment))
            End If

            params.Add(New SqlParameter("@Received_By_Customer", Me.ReceivedByCustomer))
            If Not Me.ReceivedDateCustomer = Nothing Then
                params.Add(New SqlParameter("@Received_Date_Customer", Me.ReceivedDateCustomer))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = CommercialInvoiceDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2 As ArrayList
                Dim dr, dr2 As DataRow

                rst2 = CommercialInvoiceDO.DeleteCommercialInvoiceSourceDetail(Me.CommercialInvoiceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtCommercialInvoiceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetCommercialInvoiceSourceDetailParams(Me.CommercialInvoiceID, dr)
                        rst2 = CommercialInvoiceDO.InsertCommercialInvoiceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = CommercialInvoiceDO.DeleteCommercialInvoiceItemDetail(Me.CommercialInvoiceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr2 In dtCommercialInvoiceItemDetail.Rows
                    If Not dr2(0) Is System.DBNull.Value Then
                        detailParams2 = Me.GetCommercialInvoiceItemDetailParams(Me.CommercialInvoiceID, dr2)
                        rst2 = CommercialInvoiceDO.InsertCommercialInvoiceItemDetailRecord(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = CommercialInvoiceDO.DeleteCommercialInvoiceServiceDetail(Me.CommercialInvoiceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr2 In dtCommercialInvoiceServiceDetail.Rows
                    If Not dr2(0) Is System.DBNull.Value Then
                        detailParams2 = Me.GetSalesTaxInvoiceServiceDetailParams(Me.CommercialInvoiceID, dr2)
                        rst2 = CommercialInvoiceDO.InsertCommercialInvoiceServiceDetailRecord(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next


                rst2 = ForwardByUserSelection(userID, Me.CommercialInvoiceID, CommercialInvoiceFormID, sentTo, sentComments)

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

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal CommercialInvoiceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, CommercialInvoiceID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, CommercialInvoiceID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, CommercialInvoiceID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, CommercialInvoiceID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Private Function GetCommercialInvoiceSourceDetailParams(ByVal CommercialInvoiceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Commercial_Invoice_ID", CommercialInvoiceID))
        ''params.Add(New SqlParameter("@Invoice_Source_Ref_Type_ID", dr("Invoice_Source_Ref_Type_ID")))
        params.Add(New SqlParameter("@Source_Ref_ID", dr("Source_Ref_ID")))

        Return params
    End Function

    Private Function GetCommercialInvoiceItemDetailParams(ByVal CommercialInvoiceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Commercial_Invoice_ID", CommercialInvoiceID))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Unit_Amount", dr("Unit_Amount")))
        params.Add(New SqlParameter("@Total_Amount", dr("Total_Amount")))

        Return params
    End Function

    'Public Function GetCommercialSourceInvoicesDetailData(ByVal SourceRefID As String) As Result
    '    Return CommercialInvoiceDO.GetCommercialSourceInvoicesDetailData(SourceRefID)
    'End Function

    ''Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
    ''    Return MemorandumInvoiceDO.GetSourceItemDetailData(SourceRefID)
    ''End Function

    ''Public Function GetSourceRentalServiceLinkDetailData(ByVal SourceRefID As String) As Result
    ''    Return MemorandumInvoiceDO.GetSourceRentalServiceLinkDetailData(SourceRefID)
    ''End Function

    ''Public Function GetSourceRentalServiceDetailData(ByVal SourceRefID As String) As Result
    ''    Return MemorandumInvoiceDO.GetSourceRentalServiceDetailData(SourceRefID)
    ''End Function

    Public Function GetCommercialInvoiceListStartUpData() As Result
        Return CommercialInvoiceDO.GetCommercialInvoiceListStartUpData()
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

        Return CommercialInvoiceDO.GetCommercialInvoiceList(_strRecord,
                                                            _maxRecord,
                                                            _Status,
                                                            _CITransactionID,
                                                            _SourceRefID,
                                                            _SentTo,
                                                            _FromDate,
                                                            _ToDate,
                                                            _Customer,
                                                            _UserID,
                                                            _InvoiceTypeID)
    End Function

    Public Function GetCOIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return CommercialInvoiceDO.GetCOIReport(FromTransactionID, ToTransactionID)
    End Function

    Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.GetSourceItemDetailData(SourceRefID)
    End Function

    Public Function GetSalesTaxSiteAndServiceByCustomer(ByVal Customer_ID As Long) As Result
        Return CommercialInvoiceDO.GetSalesTaxSiteAndServiceByCustomer(Customer_ID)
    End Function

    Public Function GetSourceServicesDetailData(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.GetSourceServicesDetailData(SourceRefID)
    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Return CommercialInvoiceDO.GetItemMasterData(status)
    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Return CommercialInvoiceDO.GetItemData(ItemID)
    End Function

    Public Function VerifySourceRefNo(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.VerifySourceRefNo(SourceRefID)
    End Function


    ''fawad added
    Public Function GetEmailIDByEmployeeID(Employee_ID As String) As Result
        Return CommercialInvoiceDO.GetEmailIDByEmployeeID(Employee_ID)
    End Function


    Public Function VerifySourceCustomer(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.VerifySourceCustomer(SourceRefID)
    End Function

    Public Function GetSourceServiceDetailDataSOF(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.GetSourceServicesDetailDataSOF(SourceRefID)
    End Function

    Public Function VerifySourceCustomerSOF(ByVal SourceRefID As String) As Result
        Return CommercialInvoiceDO.VerifySourceCustomerSOF(SourceRefID)
    End Function



#End Region

End Class
