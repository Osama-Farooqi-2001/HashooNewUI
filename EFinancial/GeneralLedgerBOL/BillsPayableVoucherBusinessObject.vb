Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common
Imports System.Collections.Generic

Public Class BillsPayableVoucherBusinessObject

#Region " Declaration "
    Private _BillsPayableVoucherID As Long
    Private _TransactionID As String
    Private _FiscalYearID As Long
    Private _TransactionDate As Date
    Private _Description As String
    Private _InvoiceNo As String
    Private _InvoiceDate As Date
    Private _InvoiceReceivedDate As Date
    Private _PaymentDueDate As Date
    Private _AdvancePaymentVoucherNo As String

    Private _IsPosted As Boolean
    Private _IsCancelled As Boolean
    Private _PreparedByID As String
    Private _PreparedDate As String
    Private _PreparedComments As String
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _CheckedByID As String
    Private _CheckedDate As Date
    Private _CheckedComments As String
    Private _IsCheckedByApproved As Boolean
    Private _Approved1ByID As String
    Private _Approved1Date As Date
    Private _Approved1Comments As String
    Private _IsApproved1ByApproved As Boolean
    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2Comments As String
    Private _IsApproved2ByApproved As Boolean

    Private bpvDO As New BillsPayableVoucherDataObject(Connections.GENERAL_LEDGER)
    Private saBO As New SystemActivityBusinessObject()
    Dim bpvFormID As Integer = 36


#End Region

#Region "Property"

    Public Property BillsPayableVoucherID() As Long
        Get
            Return _BillsPayableVoucherID
        End Get
        Set(ByVal value As Long)
            _BillsPayableVoucherID = value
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

    Public Property FiscalYearID() As Long
        Get
            Return _FiscalYearID
        End Get
        Set(ByVal value As Long)
            _FiscalYearID = value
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

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property InvoiceNo() As String
        Get
            Return _InvoiceNo
        End Get
        Set(ByVal value As String)
            _InvoiceNo = value
        End Set
    End Property
    Public Property InvoiceDate() As Date
        Get
            Return _InvoiceDate
        End Get
        Set(ByVal value As Date)
            _InvoiceDate = value
        End Set
    End Property
    Public Property InvoiceReceivedDate() As Date
        Get
            Return _InvoiceReceivedDate
        End Get
        Set(ByVal value As Date)
            _InvoiceReceivedDate = value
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



    Public Property AdvancePaymentVoucherNo() As String
        Get
            Return _AdvancePaymentVoucherNo
        End Get
        Set(ByVal value As String)
            _AdvancePaymentVoucherNo = value
        End Set
    End Property

    
    Public Property IsPosted() As Boolean
        Get
            Return _IsPosted
        End Get
        Set(ByVal value As Boolean)
            _IsPosted = value
        End Set
    End Property

    Public Property IsCancelled() As Boolean
        Get
            Return _IsCancelled
        End Get
        Set(ByVal value As Boolean)
            _IsCancelled = value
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


    Public Property PreparedComments() As String
        Get
            Return _PreparedComments
        End Get
        Set(ByVal value As String)
            _PreparedComments = value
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


    Public Property CheckedByID() As String
        Get
            Return _CheckedByID
        End Get
        Set(ByVal value As String)
            _CheckedByID = value
        End Set
    End Property


    Public Property CheckedDate() As Date
        Get
            Return _CheckedDate
        End Get
        Set(ByVal value As Date)
            _CheckedDate = value
        End Set
    End Property

    Public Property CheckedComments() As String
        Get
            Return _CheckedComments
        End Get
        Set(ByVal value As String)
            _CheckedComments = value
        End Set
    End Property
    Public Property IsCheckedByApproved() As Boolean
        Get
            Return Me._IsCheckedByApproved
        End Get
        Set(ByVal value As Boolean)
            _IsCheckedByApproved = value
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


    Public Property Approved1Comments() As String
        Get
            Return _Approved1Comments
        End Get
        Set(ByVal value As String)
            _Approved1Comments = value
        End Set
    End Property

    Public Property IsApproved1ByApproved() As Boolean
        Get
            Return Me._IsApproved1ByApproved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved1ByApproved = value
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


    Public Property Approved2Comments() As String
        Get
            Return _Approved2Comments
        End Get
        Set(ByVal value As String)
            _Approved2Comments = value
        End Set
    End Property

    Public Property IsApproved2ByApproved() As Boolean
        Get
            Return Me._IsApproved2ByApproved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved2ByApproved = value
        End Set
    End Property




#End Region

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Return bpvDo.GetStartUpData()
    End Function

    Public Function ForwardVoucher(ByVal userID As String, ByVal voucherID As Long, ByVal formID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, voucherID, formID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function GetBPVList(ByVal bpvStatus As String, ByVal transactionID As String, ByVal startDate As String, ByVal endDate As String, ByVal userID As String, ByVal fiscalYearID As Integer, ByVal Prepared_By_ID As String)
        ', ByVal postDate As String
        Return bpvDO.GetBPVList(bpvStatus, transactionID, startDate, endDate, userID, fiscalYearID, Prepared_By_ID)
        'postDate,
    End Function


    Public Function GetVoucherDetail(ByVal journal_Vourcher_ID As Long) As Result
        Return bpvDO.GetVoucherDetail(journal_Vourcher_ID)
    End Function

    'Public Function GetVoucherReport(ByVal bp_Vourcher_ID As Long) As Result
    '    Return bpvDO.GetVoucherReport(bp_Vourcher_ID)
    'End Function

    Public Function GetVoucherReport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return bpvDO.GetVoucherReport(FromTransactionID, ToTransactionID)
    End Function

    Public Function GetVoucherDetail(ByVal transaction_ID As String) As Result
        Return bpvDO.GetVoucherDetail(transaction_ID)
    End Function

    Public Function InsertRecord(ByVal dtVoucherDetail As DataTable, ByVal userID As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = bpvDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Bills_Payable_Voucher_ID", Me.BillsPayableVoucherID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Fiscal_Year_ID", Me.FiscalYearID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            If Not Me.InvoiceReceivedDate = Nothing Then
                params.Add(New SqlParameter("@Invoice_Received_Date", Me.InvoiceReceivedDate))
            End If

            params.Add(New SqlParameter("@Description", Me.Description))

            params.Add(New SqlParameter("@Invoice_No", Me.InvoiceNo))
            params.Add(New SqlParameter("@Invoice_Date", Me.InvoiceDate))

            params.Add(New SqlParameter("@Payment_Due_Date", Me.PaymentDueDate))

            params.Add(New SqlParameter("@Advance_Payment_Voucher_No", Me.AdvancePaymentVoucherNo))

            params.Add(New SqlParameter("@Is_Posted", Me.IsPosted))
            params.Add(New SqlParameter("@Is_Cancelled", Me.IsCancelled))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comments", Me.PreparedComments))


            If Me.IsCheckedByApproved Then
                params.Add(New SqlParameter("@Checked_By_ID", Me.CheckedByID))
                params.Add(New SqlParameter("@Checked_Date", Me.CheckedDate))
                params.Add(New SqlParameter("@Checked_Comments", Me.CheckedComments))
            End If
            If Me.IsApproved1ByApproved Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comments", Me.Approved1Comments))

            End If
            If Me.IsApproved2ByApproved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comments", Me.Approved2Comments))

            End If




            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst2 As Result
            Dim detailParams As ArrayList

            Dim rst As Result = bpvDO.InsertMasterRecord(params, trans)
            If rst.IsSuccessful Then
                Dim dr As DataRow

                For Each dr In dtVoucherDetail.Rows
                    detailParams = Me.GetDetailParams(rst.Identity, dr, False)
                    rst2 = bpvDO.InsertDetailRecord(detailParams, trans)
                    If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                        Return rst2
                    End If
                Next
                rst2 = saBO.InsertRecord(userID, rst.Identity, bpvFormID, ActivityTypes.PREPARED, sentTo, sentComments)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                trans.Commit()

                rst = bpvDO.GetTransactionNo(rst.Identity)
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
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateRecord(ByVal dtVoucherDetail As DataTable, ByVal userID As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = bpvDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Bills_Payable_Voucher_ID", Me.BillsPayableVoucherID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Fiscal_Year_ID", Me.FiscalYearID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Description", Me.Description))

            params.Add(New SqlParameter("@Invoice_No", Me.InvoiceNo))
            params.Add(New SqlParameter("@Invoice_Date", Me.InvoiceDate))
            If Not Me.InvoiceReceivedDate = Nothing Then
                params.Add(New SqlParameter("@Invoice_Received_Date", Me.InvoiceReceivedDate))
            End If

            params.Add(New SqlParameter("@Payment_Due_Date", Me.PaymentDueDate))
            params.Add(New SqlParameter("@Advance_Payment_Voucher_No", Me.AdvancePaymentVoucherNo))

            params.Add(New SqlParameter("@Is_Posted", Me.IsPosted))
            params.Add(New SqlParameter("@Is_Cancelled", Me.IsCancelled))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comments", Me.PreparedComments))
            If Me.IsCheckedByApproved Then
                params.Add(New SqlParameter("@Checked_By_ID", Me.CheckedByID))
                params.Add(New SqlParameter("@Checked_Date", Me.CheckedDate))
                params.Add(New SqlParameter("@Checked_Comments", Me.CheckedComments))
            End If
            If Me.IsApproved1ByApproved Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comments", Me.Approved1Comments))

            End If
            If Me.IsApproved2ByApproved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comments", Me.Approved2Comments))

            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst2 As Result
            Dim detailParams As ArrayList

            Dim rst As Result = bpvDO.UpdateMasterRecord(params, trans)
            If rst.IsSuccessful Then
                'if voucher is posted
                If rst.Identity = -300 Then
                    rst.IsSuccessful = False
                    rst.Message = "Voucher is already Posted!"
                    trans.Rollback()
                    con.Close()
                    Return rst
                End If

                Dim dr As DataRow
                rst2 = bpvDO.DeleteVoucherDetail(rst.Identity, trans)
                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtVoucherDetail.Rows
                    detailParams = Me.GetDetailParams(rst.Identity, dr, Me.IsPosted)
                    rst2 = bpvDO.InsertDetailRecord(detailParams, trans)
                    If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                        Return rst2
                    End If
                Next

                rst2 = ForwardVoucherByUserSelection(rst.Identity, bpvFormID, sentTo, sentComments)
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
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Private Function ForwardVoucherByUserSelection(ByVal journalVoucherID As Long, ByVal formID As Integer, ByVal sentTO As String, ByVal sentComments As String) As Result
        Dim rst As New Result

        'If Me.IsPosted Then
        '    rst.IsSuccessful = True
        '    Return rst
        'End If

        If Me.IsApproved2ByApproved Or Me.Approved2ByID <> String.Empty Or Me.Approved2ByID <> Nothing Then
            If IsApproved2ByApproved Then
                Return saBO.InsertRecord(Me.Approved2ByID, journalVoucherID, formID, ActivityTypes.APPROVED2, sentTO, sentComments)
            Else
                Return saBO.InsertRecord(Me.Approved2ByID, journalVoucherID, formID, ActivityTypes.UPDATED, sentTO, sentComments)
            End If

        End If
        If Me.IsApproved1ByApproved Or Me.Approved1ByID <> String.Empty Or Me.Approved1ByID <> Nothing Then
            If IsApproved1ByApproved Then
                Return saBO.InsertRecord(Me.Approved1ByID, journalVoucherID, formID, ActivityTypes.APPROVED1, sentTO, sentComments)
            Else
                Return saBO.InsertRecord(Me.Approved1ByID, journalVoucherID, formID, ActivityTypes.UPDATED, sentTO, sentComments)
            End If

        End If
        If Me.IsCheckedByApproved Or Me.CheckedByID <> String.Empty Or Me.CheckedByID <> Nothing Then
            If IsCheckedByApproved Then
                Return saBO.InsertRecord(Me.CheckedByID, journalVoucherID, formID, ActivityTypes.CHECKED, sentTO, sentComments)
            Else
                Return saBO.InsertRecord(Me.CheckedByID, journalVoucherID, formID, ActivityTypes.UPDATED, sentTO, sentComments)
            End If

        End If

        Return rst
    End Function

    Public Function InsertDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Return bpvDO.InsertDetailRecord(params, trans)
    End Function

    Private Function GetDetailParams(ByVal voucher_ID As Long, ByVal dr As DataRow, ByVal is_Posted As Boolean) As ArrayList
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Bills_Payable_Voucher_ID", voucher_ID))
        params.Add(New SqlParameter("@COA_ID", dr("COA_ID")))
        params.Add(New SqlParameter("@Description", dr("Description")))

        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Item_Quantity", dr("Item_Quantity")))
        params.Add(New SqlParameter("@Unit_Cost", dr("Unit_Cost")))
        params.Add(New SqlParameter("@Include_Sales_Tax", dr("Include_Sales_Tax")))
        params.Add(New SqlParameter("@Sales_Tax", dr("Sales_Tax")))
        params.Add(New SqlParameter("@Entry_Type", dr("Entry_Type")))
        params.Add(New SqlParameter("@Currency_ID", dr("Currency_ID")))
        params.Add(New SqlParameter("@Currency_Exchange_Rate", dr("Currency_Exchange_Rate")))
        'params.Add(New SqlParameter("@Currency_Amount", dr("Currency_Amount")))
        params.Add(New SqlParameter("@Gross_Amount", dr("Gross_Amount")))
        Dim splits() = dr("External_Ref_ID1").ToString().Split("-")
        params.Add(New SqlParameter("@External_Ref_Type1", dr("External_Ref_Type1")))
        params.Add(New SqlParameter("@External_Ref_ID1", splits(0)))
        Dim splits2() = dr("External_Ref_ID2").ToString().Split("-")
        params.Add(New SqlParameter("@External_Ref_Type2", dr("External_Ref_Type2")))
        params.Add(New SqlParameter("@External_Ref_ID2", splits2(0)))
        params.Add(New SqlParameter("@External_Ref_Type3", dr("External_Ref_Type3")))
        params.Add(New SqlParameter("@External_Ref_ID3", dr("External_Ref_ID3")))

        If is_Posted Then
            params.Add(New SqlParameter("@Post", 1))
        End If

        Return params

    End Function

#End Region
End Class


