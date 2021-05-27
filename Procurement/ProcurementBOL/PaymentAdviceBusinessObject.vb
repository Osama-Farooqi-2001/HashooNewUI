Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Procurement.ProcurementDAL

Public Class PaymentAdviceBusinessObject

#Region "Declarations"
    Private PADO As New PaymentAdviceDataObject(Connections.Procurement)
    Private saBO As New SystemActivityBusinessObject()
    Private _PaymentAdviceID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _Comment As String
    Private _StatusID As Integer
    Private _SupplierID As Integer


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

    ''-- PODetail Declarations
    Private _PaymentAdvicePOID As Long
    Private _POTransactionID As String
    Private _PayAmount As Double
    Private _InvoiceNo As String
#End Region

#Region "Property PAMaster"

    Public Property PaymentAdviceID() As Long
        Get
            Return _PaymentAdviceID
        End Get
        Set(ByVal value As Long)
            _PaymentAdviceID = value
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

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
        End Set
    End Property

    Public Property Supplier_ID() As Integer
        Get
            Return _SupplierID
        End Get
        Set(ByVal value As Integer)
            _SupplierID = value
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

#End Region

#Region "Property Detail"

    Public Property PaymentAdvicePOID() As Long
        Get
            Return _PaymentAdvicePOID
        End Get
        Set(ByVal value As Long)
            _PaymentAdvicePOID = value
        End Set
    End Property

    Public Property POTransactionID() As String
        Get
            Return _POTransactionID
        End Get
        Set(ByVal value As String)
            _POTransactionID = value
        End Set
    End Property

    Public Property PayAmount() As Double
        Get
            Return _PayAmount
        End Get
        Set(ByVal value As Double)
            _PayAmount = value
        End Set
    End Property

    Public Property InvoiceNo() As Long
        Get
            Return _InvoiceNo
        End Get
        Set(ByVal value As Long)
            _InvoiceNo = value
        End Set
    End Property
#End Region

#Region "Procedure"

    '----------------------- Form's Methods
    Public Function GetStartUpData() As Result
        Return PADO.GetStartUpData()
    End Function

    Public Function InsertRecord(ByVal dtPAPODetail As DataTable, ByVal userID As String, ByVal PAFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = PADO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Supplier_ID", Me.Supplier_ID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            'params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))  

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = PADO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2, rst3 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                For Each dr In dtPAPODetail.Rows
                    If Not dr(1) Is System.DBNull.Value Then
                        detailParams = Me.GetDetailParams(rst.Identity, dr)
                        rst2 = PADO.InsertPaymentAdvicePODetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                rst3 = saBO.InsertRecord(userID, rst.Identity, PAFormID, ActivityTypes.PREPARED, sentTo, sentComments)

                If Not rst3.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst3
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

    Public Function UpdateRecord(ByVal dtMPRItemDetail As DataTable, ByVal userID As String, ByVal PAFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal hdnPAID As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = PADO.GetConnection()
        Try
            params.Add(New SqlParameter("@Payment_Advice_ID", Me.PaymentAdviceID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Supplier_ID", Me.Supplier_ID))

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
                ''params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
            End If

            If Me.IsApproved2Approved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                ''params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
            End If
            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = PADO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                If hdnPAID = "True" Then
                    rst2 = PADO.DeletePaymentADvicePODetail(Me.PaymentAdviceID, trans)

                    If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                        Return rst2
                    End If

                    For Each dr In dtMPRItemDetail.Rows
                        If Not dr(1) Is System.DBNull.Value Then 'needed to check when null data in row
                            detailParams = Me.GetDetailParams(Me.PaymentAdviceID, dr)
                            rst2 = PADO.InsertPaymentAdvicePODetailRecord(detailParams, trans)

                            If Not rst2.IsSuccessful Then
                                trans.Rollback()
                                con.Close()
                                Return rst2
                            End If
                        End If
                    Next
                End If

                rst = ForwardByUserSelection(userID, Me.PaymentAdviceID, PAFormID, sentTo, sentComments)

                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst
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

    Private Function GetDetailParams(ByVal PAID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        'params.Add(New SqlParameter("@MPR_Item_Detail_ID", MPRItemDetailID))
        params.Add(New SqlParameter("@Payment_Advice_ID", PAID))
        params.Add(New SqlParameter("@POTransaction_ID", dr("POTransaction_ID")))
        params.Add(New SqlParameter("@Pay_Amount", dr("Pay_Amount")))
        params.Add(New SqlParameter("@Invoice_No", dr("Invoice_No")))

        Return params
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal MPRID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, MPRID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, MPRID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, MPRID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return SABO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function GetPAData(ByVal Transaction_ID As String) As Result
        Return PADO.GetPAData(Transaction_ID)
    End Function

    Public Function GetPAData(ByVal PAID As Long) As Result
        Return PADO.GetPAData(PAID)
    End Function

    Public Function GetPOMasterData() As DataSet
        Return PADO.GetPOMasterData()
    End Function

    Public Function Get_PO_Data(ByVal TransactionID As String, ByVal PA_ID As Integer) As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@POTransactionID", TransactionID))
        params.Add(New SqlParameter("@Payment_Advice_ID", PA_ID))

        Try
            Return PADO.Get_PO_Data(params)
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    '----------------------- List Methods
    Public Function GetPaymentAdviceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FormID As String, ByVal _Status As String, ByVal _SATransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _UserID As String, ByVal _POTransactionID As String, ByVal _Supplier As String) As Result
        Return PADO.GetPaymentAdviceList(_strRecord, _maxRecord, _FormID, _Status, _SATransactionID, _SentTo, _FromDate, _ToDate, _UserID, _POTransactionID, _Supplier)
    End Function
#End Region
End Class

'Public Function GetDetailStartUpData() As Result
'    Return PADO.GetDetailStartUpData()
'End Function
'Public Function GetPOAmount(TransactionID As String) As Result
'    Dim params As New ArrayList
'    params.Add(New SqlParameter("@TransactionID", TransactionID))
'    Try
'        Return PADO.GetPOAmount(params)
'    Catch ex As Exception
'        ex.ToString()
'    End Try
'End Function

'Public Function GetPayAmount(POTransactionID As String, PaymentAdvicePODetailID As String) As Result
'    Dim params As New ArrayList
'    params.Add(New SqlParameter("@POTransaction_ID", POTransactionID))
'    If PaymentAdvicePODetailID <> "" Then
'        params.Add(New SqlParameter("@Payment_Advice_PO_Detail_ID", PaymentAdvicePODetailID))
'    End If
'    Try
'        Return PADO.GetPayAmount(params)
'    Catch ex As Exception
'        ex.ToString()
'    End Try
'End Function