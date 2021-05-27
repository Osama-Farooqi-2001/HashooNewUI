Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class ServiceInvoiceDuplicateBusinessObject

#Region "Declarations"

    Private ServiceInvoiceDuplicateDO As New ServiceInvoiceDuplicateDataObject(Connections.Invoicing)
    Private saBO As New SystemActivityBusinessObject()

    Private _ServiceInvoiceDuplicateDetailID As Long
    Private _ServiceInvoiceID As Long
    Private _TransactionDate As Date
    Private _InvoiceTypeID As Integer
    Private _StatusID As Integer

    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _PreparedComment As String
    Private _StatusChangedByID As String
    Private _StatusChangedDate As Date
    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _IsReceivedApproved As Boolean
    Private _ReceivedByCustomer As String
    Private _ReceivedDateCustomer As Date

#End Region

#Region "Property"

    Public Property ServiceInvoiceDuplicateDetailID() As Long
        Get
            Return _ServiceInvoiceDuplicateDetailID
        End Get
        Set(ByVal value As Long)
            _ServiceInvoiceDuplicateDetailID = value
        End Set
    End Property

    Public Property ServiceInvoiceID() As Long
        Get
            Return _ServiceInvoiceID
        End Get
        Set(ByVal value As Long)
            _ServiceInvoiceID = value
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

    Public Property InvoiceTypeID() As Integer
        Get
            Return _InvoiceTypeID
        End Get
        Set(ByVal value As Integer)
            _InvoiceTypeID = value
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
        Return ServiceInvoiceDuplicateDO.GetStartUpData()
    End Function

    Public Function GetServiceInvoiceDuplicateData(ByVal ServiceInvoiceDuplicateID As Long) As Result
        Return ServiceInvoiceDuplicateDO.GetServiceInvoiceDuplicateData(ServiceInvoiceDuplicateID)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal ServiceInvoiceDuplicateDetailID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result

        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, ServiceInvoiceDuplicateDetailID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, ServiceInvoiceDuplicateDetailID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function

    Public Function InsertServiceInvoiceDuplicateDetailRecord(ByVal userID As String, ByVal ServiceInvoiceDuplicateFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = ServiceInvoiceDuplicateDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Service_Invoice_ID", Me.ServiceInvoiceID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Invoice_Type_ID", Me.InvoiceTypeID))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = ServiceInvoiceDuplicateDO.InsertServiceInvoiceDuplicateDetailRecord(params, trans)

            If rst.IsSuccessful Then
                rst = saBO.InsertRecord(userID, rst.Identity, ServiceInvoiceDuplicateFormID, ActivityTypes.PREPARED, sentTo, sentComments)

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

    Public Function UpdateServiceInvoiceDuplicateDetailRecord(ByVal userID As String, ByVal ServiceInvoiceDuplicateFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = ServiceInvoiceDuplicateDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Service_Invoice_Duplicate_Detail_ID", Me.ServiceInvoiceDuplicateDetailID))
            params.Add(New SqlParameter("@Service_Invoice_ID", Me.ServiceInvoiceID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Invoice_Type_ID", Me.InvoiceTypeID))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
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

            Dim rst As Result = ServiceInvoiceDuplicateDO.UpdateServiceInvoiceDuplicateDetailRecord(params, trans)

            If rst.IsSuccessful Then
                rst = ForwardByUserSelection(userID, Me.ServiceInvoiceDuplicateDetailID, ServiceInvoiceDuplicateFormID, sentTo, sentComments)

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

#End Region
End Class
