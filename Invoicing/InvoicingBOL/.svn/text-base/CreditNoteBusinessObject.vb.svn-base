Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Comstar.Modules.Common
Imports Comstar.Invoicing.InvoicingDAL

Public Class CreditNoteBusinessObject

#Region "Declarations"

    Private CreditNoteDO As New CreditNoteDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    '' Master Data     
    Private _CreditNoteID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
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

    Public Property CreditNoteID() As Long
        Get
            Return _CreditNoteID
        End Get
        Set(ByVal value As Long)
            _CreditNoteID = value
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
        Return CreditNoteDO.GetStartUpData()
    End Function

    Public Function GetCreditNoteData(ByVal Transaction_ID As String) As Result
        Return CreditNoteDO.GetCreditNoteData(Transaction_ID)
    End Function

    Public Function GetCreditNoteData(ByVal CreditNoteID As Long) As Result
        Return CreditNoteDO.GetCreditNoteData(CreditNoteID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function VerifyInvoiceTypeAndCustomer(ByVal SourceRefID As String, ByVal Prefix As String) As Result
        Return CreditNoteDO.VerifyInvoiceTypeAndCustomer(SourceRefID, Prefix)
    End Function

    Public Function InsertRecord(ByVal dtCreditNoteSourceDetail As DataTable, ByVal dtCreditNoteSaleReturnDetail As DataTable, ByVal dtCreditNoteAdjustmentDetail As DataTable, ByVal userID As String, ByVal CreditNoteFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = CreditNoteDO.GetConnection()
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

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = CreditNoteDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2, detailParams3 As ArrayList
                Dim dr, dr2, dr3 As DataRow

                For Each dr In dtCreditNoteSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetCreditNoteSourceDetailParams(rst.Identity, dr)
                        rst2 = CreditNoteDO.InsertCreditNoteSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                For Each dr2 In dtCreditNoteSaleReturnDetail.Rows
                    If Not dr2(0) Is System.DBNull.Value Then
                        detailParams2 = Me.GetCreditNoteSaleReturnDetailParams(rst.Identity, dr2)
                        rst2 = CreditNoteDO.InsertCreditNoteSaleReturnDetailRecord(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                For Each dr3 In dtCreditNoteAdjustmentDetail.Rows
                    If Not dr3(0) Is System.DBNull.Value Then
                        detailParams3 = Me.GetCreditNoteAdjustmentDetailParams(rst.Identity, dr3)
                        rst2 = CreditNoteDO.InsertCreditNoteAdjustmentDetailRecord(detailParams3, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = saBO.InsertRecord(userID, rst.Identity, CreditNoteFormID, ActivityTypes.PREPARED, sentTo, sentComments)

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

    Public Function UpdateRecord(ByVal dtCreditNoteSourceDetail As DataTable, ByVal dtCreditNoteSaleReturnDetail As DataTable, ByVal dtCreditNoteAdjustmentDetail As DataTable, ByVal userID As String, ByVal CreditNoteFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = CreditNoteDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Credit_Note_ID", Me.CreditNoteID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Currency_ID", Me.CurrencyID))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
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

            Dim rst As Result = CreditNoteDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams, detailParams2, detailParams3 As ArrayList
                Dim dr, dr2, dr3 As DataRow

                rst2 = CreditNoteDO.DeleteCreditNoteSourceDetail(Me.CreditNoteID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtCreditNoteSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetCreditNoteSourceDetailParams(Me.CreditNoteID, dr)
                        rst2 = CreditNoteDO.InsertCreditNoteSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = CreditNoteDO.DeleteCreditNoteSaleReturnDetail(Me.CreditNoteID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr2 In dtCreditNoteSaleReturnDetail.Rows
                    If Not dr2(0) Is System.DBNull.Value Then
                        detailParams2 = Me.GetCreditNoteSaleReturnDetailParams(Me.CreditNoteID, dr2)
                        rst2 = CreditNoteDO.InsertCreditNoteSaleReturnDetailRecord(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = CreditNoteDO.DeleteCreditNoteAdjustmentDetail(Me.CreditNoteID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr3 In dtCreditNoteAdjustmentDetail.Rows
                    If Not dr3(0) Is System.DBNull.Value Then
                        detailParams3 = Me.GetCreditNoteAdjustmentDetailParams(Me.CreditNoteID, dr3)
                        rst2 = CreditNoteDO.InsertCreditNoteAdjustmentDetailRecord(detailParams3, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst2 = ForwardByUserSelection(userID, Me.CreditNoteID, CreditNoteFormID, sentTo, sentComments)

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

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal CreditNoteID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, CreditNoteID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, CreditNoteID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, CreditNoteID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, CreditNoteID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Private Function GetCreditNoteSourceDetailParams(ByVal CreditNoteID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Credit_Note_ID", CreditNoteID))
        params.Add(New SqlParameter("@Invoice_Source_Ref_Type_ID", dr("Invoice_Source_Ref_Type_ID")))
        params.Add(New SqlParameter("@Source_Ref_ID", dr("Source_Ref_ID")))

        Return params
    End Function

    Private Function GetCreditNoteSaleReturnDetailParams(ByVal CreditNoteID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Credit_Note_ID", CreditNoteID))
        params.Add(New SqlParameter("@Sales_Tax_Invoice_ID", dr("Sales_Tax_Invoice_ID")))
        params.Add(New SqlParameter("@Project_Completion_ID", dr("Project_Completion_ID")))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Item_Description", IIf(dr("Item_ID") Is DBNull.Value, dr("Item_Name"), DBNull.Value)))
        params.Add(New SqlParameter("@Serial_No", dr("Serial_No")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Sale_Return_Amount", dr("Sale_Return_Amount")))
        params.Add(New SqlParameter("@Sale_Tax_Rate", dr("Sale_Tax_Rate")))
        params.Add(New SqlParameter("@Sale_Tax_Amount", dr("Sale_Tax_Amount")))
        params.Add(New SqlParameter("@Total_Sale_Return_Amount", dr("Total_Sale_Return_Amount")))

        Return params
    End Function

    Private Function GetCreditNoteAdjustmentDetailParams(ByVal CreditNoteID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Credit_Note_ID", CreditNoteID))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Unit_Amount", dr("Unit_Amount")))
        params.Add(New SqlParameter("@Total_Amount", dr("Total_Amount")))

        Return params
    End Function

    Public Function GetCreditNoteSourceInvoiceDetailData(ByVal SourceRefID As String) As Result
        Return CreditNoteDO.GetCreditNoteSourceInvoiceDetailData(SourceRefID)
    End Function

    Public Function GetCreditNoteListStartUpData() As Result
        Return CreditNoteDO.GetCreditNoteListStartUpData()
    End Function

    Public Function GetCreditNoteList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _CNTransactionID As String, ByVal _SourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _Customer As String, ByVal _UserID As String, ByVal _TransactionStatus As String) As Result
        Return CreditNoteDO.GetCreditNoteList(_strRecord, _maxRecord, _Status, _CNTransactionID, _SourceRefID, _SentTo, _FromDate, _ToDate, _Customer, _UserID, _TransactionStatus)
    End Function

    Public Function GetCNReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return CreditNoteDO.GetCNReport(FromTransactionID, ToTransactionID)
    End Function

#End Region
End Class
