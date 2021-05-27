Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class TransactionsApprovalStatusChangeBusinessObject

#Region "Declarations"

    Private TASCDO As New TransactionsApprovalStatusChangeDataObject(Connections.MASTER_SETUP)

    '' Apprvoal Status Change 
    Private _TransactionID As String
    Private _StatusID As Integer
    Private _Is_Closed As Integer
    Private _Prefix As String
    Private _User_ID As String
    Private _Comment As String
    Private _StatusApproved1ByID As String
    Private _StatusApproved1Date As Nullable(Of Date)
    Private _StatusApproved2ByID As String
    Private _StatusApproved2Date As Nullable(Of Date)    ''Nullable(Of DateTime)
    Private _StatusApproved3ByID As String
    Private _StatusApproved3Date As Nullable(Of Date)
    Private _StatusApproved4ByID As String
    Private _StatusApproved4Date As Nullable(Of Date)
    Private _StatusApproved5ByID As String
    Private _StatusApproved5Date As Nullable(Of Date)
    Private _StatusApproved6ByID As String
    Private _StatusApproved6Date As Nullable(Of Date)
    Private _StatusApproved7ByID As String
    Private _StatusApproved7Date As Nullable(Of Date)
    Private _StatusApproved8ByID As String
    Private _StatusApproved8Date As Nullable(Of Date)
    Private _StatusApproved9ByID As String
    Private _StatusApproved9Date As Nullable(Of Date)
    Private _StatusApproved10ByID As String
    Private _StatusApproved10Date As Nullable(Of Date)
    Private _StatusApproved11ByID As String
    Private _StatusApproved11Date As Nullable(Of Date)
    Private _StatusApproved12ByID As String
    Private _StatusApproved12Date As Nullable(Of Date)
    Private _StatusApproved13ByID As String
    Private _StatusApproved13Date As Nullable(Of Date)
    Private _StatusReceivedByID As String
    Private _StatusReceivedDate As Nullable(Of Date)

#End Region

#Region "Property"
    Public Property User_ID() As String
        Get
            Return _User_ID
        End Get
        Set(ByVal value As String)
            _User_ID = value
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

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
        End Set
    End Property

    Public Property IsClosed() As Integer
        Get
            Return _Is_Closed
        End Get
        Set(ByVal value As Integer)
            _Is_Closed = value
        End Set
    End Property

    Public Property Prefix() As String
        Get
            Return _Prefix
        End Get
        Set(ByVal value As String)
            _Prefix = value
        End Set
    End Property

    Public Property StatusApproved1ByID() As String
        Get
            Return _StatusApproved1ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved1ByID = value
        End Set
    End Property

    Public Property StatusApproved1Date() As Nullable(Of Date)
        Get
            Return _StatusApproved1Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved1Date = value
        End Set
    End Property

    Public Property StatusApproved2ByID() As String
        Get
            Return _StatusApproved2ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved2ByID = value
        End Set
    End Property

    Public Property StatusApproved2Date() As Nullable(Of Date)
        Get
            Return _StatusApproved2Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved2Date = value
        End Set
    End Property

    Public Property StatusApproved3ByID() As String
        Get
            Return _StatusApproved3ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved3ByID = value
        End Set
    End Property

    Public Property StatusApproved3Date() As Nullable(Of Date)
        Get
            Return _StatusApproved3Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved3Date = value
        End Set
    End Property

    Public Property StatusApproved4ByID() As String
        Get
            Return _StatusApproved4ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved4ByID = value
        End Set
    End Property

    Public Property StatusApproved4Date() As Nullable(Of Date)
        Get
            Return _StatusApproved4Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved4Date = value
        End Set
    End Property

    Public Property StatusApproved5ByID() As String
        Get
            Return _StatusApproved5ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved5ByID = value
        End Set
    End Property

    Public Property StatusApproved5Date() As Nullable(Of Date)
        Get
            Return _StatusApproved5Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved5Date = value
        End Set
    End Property

    Public Property StatusApproved6ByID() As String
        Get
            Return _StatusApproved6ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved6ByID = value
        End Set
    End Property

    Public Property StatusApproved6Date() As Nullable(Of Date)
        Get
            Return _StatusApproved6Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved6Date = value
        End Set
    End Property

    Public Property StatusApproved7ByID() As String
        Get
            Return _StatusApproved7ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved7ByID = value
        End Set
    End Property

    Public Property StatusApproved7Date() As Nullable(Of Date)
        Get
            Return _StatusApproved7Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved7Date = value
        End Set
    End Property

    Public Property StatusApproved8ByID() As String
        Get
            Return _StatusApproved8ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved8ByID = value
        End Set
    End Property

    Public Property StatusApproved8Date() As Nullable(Of Date)
        Get
            Return _StatusApproved8Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved8Date = value
        End Set
    End Property

    Public Property StatusApproved9ByID() As String
        Get
            Return _StatusApproved9ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved9ByID = value
        End Set
    End Property

    Public Property StatusApproved9Date() As Nullable(Of Date)
        Get
            Return _StatusApproved9Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved9Date = value
        End Set
    End Property

    Public Property StatusApproved10ByID() As String
        Get
            Return _StatusApproved10ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved10ByID = value
        End Set
    End Property

    Public Property StatusApproved10Date() As Nullable(Of Date)
        Get
            Return _StatusApproved10Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved10Date = value
        End Set
    End Property

    Public Property StatusApproved11ByID() As String
        Get
            Return _StatusApproved11ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved11ByID = value
        End Set
    End Property

    Public Property StatusApproved11Date() As Nullable(Of Date)
        Get
            Return _StatusApproved11Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved11Date = value
        End Set
    End Property

    Public Property StatusApproved12ByID() As String
        Get
            Return _StatusApproved12ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved12ByID = value
        End Set
    End Property

    Public Property StatusApproved12Date() As Nullable(Of Date)
        Get
            Return _StatusApproved12Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved12Date = value
        End Set
    End Property

    Public Property StatusApproved13ByID() As String
        Get
            Return _StatusApproved13ByID
        End Get
        Set(ByVal value As String)
            _StatusApproved13ByID = value
        End Set
    End Property

    Public Property StatusApproved13Date() As Nullable(Of Date)
        Get
            Return _StatusApproved13Date
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusApproved13Date = value
        End Set
    End Property

    Public Property StatusReceivedByID() As String
        Get
            Return _StatusReceivedByID
        End Get
        Set(ByVal value As String)
            _StatusReceivedByID = value
        End Set
    End Property

    Public Property StatusReceivedDate() As Nullable(Of Date)
        Get
            Return _StatusReceivedDate
        End Get
        Set(ByVal value As Nullable(Of Date))
            _StatusReceivedDate = value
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

#End Region

#Region "Procedures"

    Public Function GetTransactionsStatusData(ByVal TransactionID As String, ByVal Prefix As String, ByVal User_ID As String) As Result
        Return TASCDO.GetTransactionsStatusData(TransactionID, Prefix, User_ID)
    End Function

    Public Function GetPostStatus(ByVal TransactionID As String, ByVal Prefix As String) As Result
        Return TASCDO.GetPostStatus(TransactionID, Prefix)
    End Function

    Public Function UpdateTransactionsStatusMaster() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = TASCDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Prefix", Me.Prefix))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@User_ID", Me.User_ID))
            params.Add(New SqlParameter("@Comments", Me.Comment))
            params.Add(New SqlParameter("@Is_Closed", Me.IsClosed))

            If Me.StatusApproved1ByID <> "" Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.StatusApproved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.StatusApproved1Date))
            End If

            If Me.StatusApproved2ByID <> "" Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.StatusApproved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.StatusApproved2Date))
            End If

            If Me.StatusApproved3ByID <> "" Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.StatusApproved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.StatusApproved3Date))
            End If

            If Me.StatusApproved4ByID <> "" Then
                params.Add(New SqlParameter("@Approved4_By_ID", Me.StatusApproved4ByID))
                params.Add(New SqlParameter("@Approved4_Date", Me.StatusApproved4Date))
            End If

            If Me.StatusApproved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.StatusApproved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.StatusApproved5Date))
            End If

            If Me.StatusApproved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.StatusApproved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.StatusApproved6Date))
            End If

            If Me.StatusApproved7ByID <> "" Then
                params.Add(New SqlParameter("@Approved7_By_ID", Me.StatusApproved7ByID))
                params.Add(New SqlParameter("@Approved7_Date", Me.StatusApproved7Date))
            End If

            If Me.StatusApproved8ByID <> "" Then
                params.Add(New SqlParameter("@Approved8_By_ID", Me.StatusApproved8ByID))
                params.Add(New SqlParameter("@Approved8_Date", Me.StatusApproved8Date))
            End If

            If Me.StatusApproved9ByID <> "" Then
                params.Add(New SqlParameter("@Approved9_By_ID", Me.StatusApproved9ByID))
                params.Add(New SqlParameter("@Approved9_Date", Me.StatusApproved9Date))
            End If

            If Me.StatusApproved10ByID <> "" Then
                params.Add(New SqlParameter("@Approved10_By_ID", Me.StatusApproved10ByID))
                params.Add(New SqlParameter("@Approved10_Date", Me.StatusApproved10Date))
            End If

            If Me.StatusApproved11ByID <> "" Then
                params.Add(New SqlParameter("@Approved11_By_ID", Me.StatusApproved11ByID))
                params.Add(New SqlParameter("@Approved11_Date", Me.StatusApproved11Date))
            End If

            If Me.StatusApproved12ByID <> "" Then
                params.Add(New SqlParameter("@Approved12_By_ID", Me.StatusApproved12ByID))
                params.Add(New SqlParameter("@Approved12_Date", Me.StatusApproved12Date))
            End If

            If Me.StatusApproved13ByID <> "" Then
                params.Add(New SqlParameter("@Approved13_By_ID", Me.StatusApproved13ByID))
                params.Add(New SqlParameter("@Approved13_Date", Me.StatusApproved13Date))
            End If

            If Me.StatusReceivedByID <> "" Then
                params.Add(New SqlParameter("@Received_By_ID", Me.StatusReceivedByID))
                params.Add(New SqlParameter("@Received_Date", Me.StatusReceivedDate))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = TASCDO.UpdateTransactionsStatusMaster(params, trans)

            If rst.IsSuccessful Then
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
