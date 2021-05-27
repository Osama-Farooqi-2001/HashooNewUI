
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Modules.Common
Imports System.Collections.Generic

Public Class ReceiptVoucherBusinessObject

#Region " Declaration "
    Private _ReceiptVoucherID As Long
    Private _TransactionID As String
    Private _FiscalYearID As Long
    Private _TransactionDate As Date
    Private _Description As String
    Private _ReceiptMode As String
    Private _AccountNo As String
    Private _BankAdviceType As String
    Private _ExternalRefNo1 As String
    Private _ExternalRefDate1 As Date
    Private _IsTaxPaymentChallanReceived As Boolean
    Private _TaxChallanDate As Date

    Private _IsPosted As Boolean
    Private _IsCancelled As Boolean
    Private _PreparedByID As String
    Private _PreparedDate As Date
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

    Private rvDO As New ReceiptVoucherDataObject(Connections.GENERAL_LEDGER)
    Private saBO As New SystemActivityBusinessObject()
    Dim pvFormID As Integer = 38

#End Region

#Region "Property"

    Public Property ReceiptVoucherID() As Long
        Get
            Return _ReceiptVoucherID
        End Get
        Set(ByVal value As Long)
            _ReceiptVoucherID = value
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

    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property
    
    Public Property BankAdviceType() As String
        Get
            Return _BankAdviceType
        End Get
        Set(ByVal value As String)
            _BankAdviceType = value
        End Set
    End Property

    Public Property ReceiptMode() As String
        Get
            Return _ReceiptMode
        End Get
        Set(ByVal value As String)
            _ReceiptMode = value
        End Set
    End Property

    Public Property ExternalRefNo1() As String
        Get
            Return _ExternalRefNo1
        End Get
        Set(ByVal value As String)
            _ExternalRefNo1 = value
        End Set
    End Property

    Public Property IsTaxPaymentChallanReceived() As Boolean
        Get
            Return _IsTaxPaymentChallanReceived
        End Get
        Set(ByVal value As Boolean)
            _IsTaxPaymentChallanReceived = value
        End Set
    End Property

    Public Property TaxChallanDate() As Date
        Get
            Return _TaxChallanDate
        End Get
        Set(ByVal value As Date)
            _TaxChallanDate = value
        End Set
    End Property

    Public Property ExternalRefDate1() As Date
        Get
            Return _ExternalRefDate1
        End Get
        Set(ByVal value As Date)
            _ExternalRefDate1 = value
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
        Return rvDO.GetStartUpData()
    End Function

    Public Function ForwardVoucher(ByVal userID As String, ByVal voucherID As Long, ByVal formID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, voucherID, formID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function GetRVList(ByVal rvStatus As String, ByVal transactionID As String, ByVal startDate As String, ByVal endDate As String, ByVal userID As String, ByVal fiscalYearID As Integer, ByVal Prepared_By_ID As String, ByVal COAName As String, ByVal InvoiceNo As String)
        Return rvDO.GetRVList(rvStatus, transactionID, startDate, endDate, userID, fiscalYearID, Prepared_By_ID, COAName, InvoiceNo)
    End Function

    Public Function GetAccountsList(ByVal bankBranchID As String) As Result
        Return rvDO.GetAccountsList(bankBranchID)
    End Function

    Public Function GetVoucherDetail(ByVal receipt_Voucher_ID As Long) As Result
        Return rvDO.GetVoucherDetail(receipt_Voucher_ID)
    End Function

    'Public Function GetVoucherreport(ByVal receipt_Voucher_ID As Long) As Result
    '    Return rvDO.GetVoucherReport(receipt_Voucher_ID)
    'End Function

    Public Function GetVoucherreport(ByVal FromTransactionID As String, ByVal ToTransactionID As String) As Result
        Return rvDO.GetVoucherReport(FromTransactionID, ToTransactionID)
    End Function

    Public Function GetVoucherDetail(ByVal transaction_ID As String) As Result
        Return rvDO.GetVoucherDetail(transaction_ID)
    End Function

    Public Function SetChallanDetail(ByVal receiptVoucherID As Long, ByVal includeChallan As Boolean, ByVal challanDate As String) As Result
        Return rvDO.SetChallanDetail(receiptVoucherID, includeChallan, challanDate)
    End Function

    Public Function InsertRecord(ByVal dtJVDetail As DataTable, ByVal userID As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = rvDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Fiscal_Year_ID", Me.FiscalYearID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Receipt_Mode", Me.ReceiptMode))

            If Me.ReceiptMode = "Bank" Then
                params.Add(New SqlParameter("@Account_No", Me.AccountNo))

                If Me.IsTaxPaymentChallanReceived Then
                    params.Add(New SqlParameter("@Tax_Callan_Date", Me.TaxChallanDate))
                End If

                params.Add(New SqlParameter("@Is_Tax_Payment_Chalan_Received", Me.IsTaxPaymentChallanReceived))
                params.Add(New SqlParameter("@Bank_Advice_Type", Me.BankAdviceType))
                params.Add(New SqlParameter("@External_Ref_No", Me.ExternalRefNo1))
                params.Add(New SqlParameter("@External_Ref_Date", Me.ExternalRefDate1))
            End If
                params.Add(New SqlParameter("@Is_Posted", Me.IsPosted))
                params.Add(New SqlParameter("@Is_Cancelled", Me.IsCancelled))
                params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
                params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
                params.Add(New SqlParameter("@Prepared_Comments", Me.PreparedComments))
            If Me.IsApproved2ByApproved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comments", Me.Approved2Comments))
            End If
                con.Open()
                Dim trans As SqlTransaction = con.BeginTransaction()
                Dim rst2 As Result
                Dim detailParams As ArrayList

                Dim rst As Result = rvDO.InsertMasterRecord(params, trans)
                If rst.IsSuccessful Then
                    Dim dr As DataRow

                    For Each dr In dtJVDetail.Rows
                        detailParams = Me.GetDetailParams(rst.Identity, dr, False)
                        rst2 = rvDO.InsertDetailRecord(detailParams, trans)
                        If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                            Return rst2
                        End If
                    Next
                    rst2 = saBO.InsertRecord(userID, rst.Identity, pvFormID, ActivityTypes.PREPARED, sentTo, sentComments)

                    If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                        Return rst2
                    End If

                    trans.Commit()
                    rst = rvDO.GetTransactionNo(rst.Identity)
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

    Public Function UpdateRecord(ByVal dtJVDetail As DataTable, ByVal userID As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = rvDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Receipt_Voucher_ID", Me.ReceiptVoucherID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Fiscal_Year_ID", Me.FiscalYearID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Receipt_Mode", Me.ReceiptMode))

            If Me.ReceiptMode = "Bank" Then
                params.Add(New SqlParameter("@Account_No", Me.AccountNo))
                params.Add(New SqlParameter("@Tax_Callan_Date", Me.TaxChallanDate))
                params.Add(New SqlParameter("@Is_Tax_Payment_Chalan_Received", Me.IsTaxPaymentChallanReceived))
                params.Add(New SqlParameter("@Bank_Advice_Type", Me.BankAdviceType))
                params.Add(New SqlParameter("@External_Ref_No", Me.ExternalRefNo1))
                params.Add(New SqlParameter("@External_Ref_Date", Me.ExternalRefDate1))
            End If

            params.Add(New SqlParameter("@Is_Posted", Me.IsPosted))
            params.Add(New SqlParameter("@Is_Cancelled", Me.IsCancelled))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comments", Me.PreparedComments))
            params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
            params.Add(New SqlParameter("@Modified_Date", DateTime.Now))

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

            Dim rst As Result = rvDO.UpdateMasterRecord(params, trans)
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
                rst2 = rvDO.DeleteVoucherDetail(rst.Identity, trans)
                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtJVDetail.Rows
                    detailParams = Me.GetDetailParams(rst.Identity, dr, Me.IsPosted)
                    rst2 = rvDO.InsertDetailRecord(detailParams, trans)
                    If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                        Return rst2
                    End If
                Next

                rst2 = ForwardVoucherByUserSelection(rst.Identity, pvFormID, sentTo, sentComments)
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
        Return rvDO.InsertDetailRecord(params, trans)
    End Function

    Private Function GetDetailParams(ByVal receipt_Voucher_ID As Long, ByVal dr As DataRow, ByVal is_Posted As Boolean) As ArrayList
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Receipt_Voucher_ID", receipt_Voucher_ID))
        params.Add(New SqlParameter("@COA_ID", dr("COA_ID")))
        params.Add(New SqlParameter("@Description", dr("Description")))
        params.Add(New SqlParameter("@Entry_Type", dr("Entry_Type")))
        params.Add(New SqlParameter("@Currency_ID", dr("Currency_ID")))
        params.Add(New SqlParameter("@Currency_Exchange_Rate", dr("Currency_Exchange_Rate")))
        params.Add(New SqlParameter("@Currency_Amount", dr("Currency_Amount")))
        params.Add(New SqlParameter("@Net_Amount", dr("Net_Amount")))
        params.Add(New SqlParameter("@Gross_Amount", dr("Gross_Amount")))
        'Dim splits() = dr("External_Ref_No1").ToString().Split("-")

        params.Add(New SqlParameter("@Source_Ref_Type1", dr("Source_Ref_Type1")))
        params.Add(New SqlParameter("@Source_Ref_No1", dr("Source_Ref_No1")))
        'params.Add(New SqlParameter("@External_Ref_Type1", dr("External_Ref_Type1")))
        'params.Add(New SqlParameter("@External_Ref_No1", splits(0)))
        params.Add(New SqlParameter("@Voucher_Type_ID", dr("Voucher_Type_ID")))
        params.Add(New SqlParameter("@Receipt_Nature_ID", dr("Receipt_Nature_ID")))
        params.Add(New SqlParameter("@To_Site_ID", dr("To_Site_ID")))
        params.Add(New SqlParameter("@From_Site_ID", dr("From_Site_ID")))

        params.Add(New SqlParameter("@Apply_Income_Tax", dr("Apply_Income_Tax")))
        params.Add(New SqlParameter("@Tax_COA_ID", dr("Tax_COA_ID")))
        params.Add(New SqlParameter("@Tax_Rate", dr("Tax_Rate")))
        params.Add(New SqlParameter("@Tax_Amount", dr("Tax_Amount")))
        If is_Posted Then
            params.Add(New SqlParameter("@Post", 1))
        End If

        Return params

    End Function

#End Region
End Class

