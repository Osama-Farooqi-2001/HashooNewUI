Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class MemorandumInvoiceBusinessObject

#Region "Declarations"

    Private MemorandumInvoiceDO As New MemorandumInvoiceDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    '' Master Data     
    Private _MemorandumInvoiceID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _ActivityDate As Date
    Private _CustomerID As Long
    Private _StatusID As Integer
    Private _CurrencyID As Integer
    Private _Comment As String
    Private _TotalAmount As Double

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

    Public Property MemorandumInvoiceID() As Long
        Get
            Return _MemorandumInvoiceID
        End Get
        Set(ByVal value As Long)
            _MemorandumInvoiceID = value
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

    Public Property ActivityDate() As Date
        Get
            Return _ActivityDate
        End Get
        Set(ByVal value As Date)
            _ActivityDate = value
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
        Return MemorandumInvoiceDO.GetStartUpData()
    End Function

    Public Function GetMemorandumInvoiceData(ByVal Transaction_ID As String) As Result
        Return MemorandumInvoiceDO.GetMemorandumInvoiceData(Transaction_ID)
    End Function

    Public Function GetMemorandumInvoiceData(ByVal MemorandumInvoiceID As Long) As Result
        Return MemorandumInvoiceDO.GetMemorandumInvoiceData(MemorandumInvoiceID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function VerifyInvoiceTypeAndCustomer(ByVal SourceRefID As String, ByVal Prefix As String) As Result
        Return MemorandumInvoiceDO.VerifyInvoiceTypeAndCustomer(SourceRefID, Prefix)
    End Function

    Public Function InsertRecord(ByVal dtMemorandumInvoiceSourceDetail As DataTable, ByVal userID As String, ByVal MemorandumInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = MemorandumInvoiceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Activity_Date", Me.ActivityDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = MemorandumInvoiceDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                For Each dr In dtMemorandumInvoiceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetMemorandumInvoiceSourceDetailParams(rst.Identity, dr)
                        rst2 = MemorandumInvoiceDO.InsertMemorandumInvoiceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = saBO.InsertRecord(userID, rst.Identity, MemorandumInvoiceFormID, ActivityTypes.PREPARED, sentTo, sentComments)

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

    Public Function UpdateRecord(ByVal dtMemorandumInvoiceSourceDetail As DataTable, ByVal userID As String, ByVal MemorandumInvoiceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = MemorandumInvoiceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Memorandum_Invoice_ID", Me.MemorandumInvoiceID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Activity_Date", Me.ActivityDate))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Total_Amount", Me.TotalAmount))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            End If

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

            Dim rst As Result = MemorandumInvoiceDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                rst2 = MemorandumInvoiceDO.DeleteMemorandumInvoiceSourceDetail(Me.MemorandumInvoiceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtMemorandumInvoiceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetMemorandumInvoiceSourceDetailParams(Me.MemorandumInvoiceID, dr)
                        rst2 = MemorandumInvoiceDO.InsertMemorandumInvoiceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ForwardByUserSelection(userID, Me.MemorandumInvoiceID, MemorandumInvoiceFormID, sentTo, sentComments)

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

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal MemorandumInvoiceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, MemorandumInvoiceID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, MemorandumInvoiceID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, MemorandumInvoiceID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, MemorandumInvoiceID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Private Function GetMemorandumInvoiceSourceDetailParams(ByVal MemorandumInvoiceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Memorandum_Invoice_ID", MemorandumInvoiceID))
        params.Add(New SqlParameter("@Invoice_Source_Ref_Type_ID", dr("Invoice_Source_Ref_Type_ID")))
        params.Add(New SqlParameter("@Source_Ref_ID", dr("Source_Ref_ID")))

        Return params
    End Function

    Public Function GetMemorandumSourceInvoicesDetailData(ByVal SourceRefID As String) As Result
        Return MemorandumInvoiceDO.GetMemorandumSourceInvoicesDetailData(SourceRefID)
    End Function

    'Public Function GetSourceItemDetailData(ByVal SourceRefID As String) As Result
    '    Return MemorandumInvoiceDO.GetSourceItemDetailData(SourceRefID)
    'End Function

    'Public Function GetSourceRentalServiceLinkDetailData(ByVal SourceRefID As String) As Result
    '    Return MemorandumInvoiceDO.GetSourceRentalServiceLinkDetailData(SourceRefID)
    'End Function

    'Public Function GetSourceRentalServiceDetailData(ByVal SourceRefID As String) As Result
    '    Return MemorandumInvoiceDO.GetSourceRentalServiceDetailData(SourceRefID)
    'End Function

    Public Function GetMemorandumInvoiceListStartUpData() As Result
        Return MemorandumInvoiceDO.GetMemorandumInvoiceListStartUpData()
    End Function

    Public Function GetMemorandumInvoiceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _MemorandumInvoiceTransactionID As String, ByVal _SourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Customer As String, ByVal _UserID As String, ByVal _TransactionStatus As String, ByVal _InvoiceTypeID As String) As Result
        Return MemorandumInvoiceDO.GetMemorandumInvoiceList(_strRecord, _maxRecord, _Status, _MemorandumInvoiceTransactionID, _SourceRefID, _SentTo, _FromDate, _ToDate, _Customer, _UserID, _TransactionStatus, _InvoiceTypeID)
    End Function

    Public Function GetMIReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return MemorandumInvoiceDO.GetMIReport(FromTransactionID, ToTransactionID)
    End Function

#End Region
End Class
