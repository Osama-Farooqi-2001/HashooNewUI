Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL


Public Class ExpenseBudgetBusinessObject
#Region "Declaration"
    Private saBO As New SystemActivityBusinessObject()
    Private EBDO As New ExpenseBudgetDataObject(Connections.SECURITY)
    Private _ExpenseBudgetID As Long
    Private _DepartmenID As Long
    Private _BranchID As Long
    Private _DeptDetailID As String
    Private _Other As String
    Private _Description As String
    Private _FromDate As DateTime
    Private _ToDate As DateTime
    Private _Amount As Decimal
    Private _StatusID As Integer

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

    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _IsReceivedApproved As Boolean

#End Region

#Region "Property"

    Public Property ExpenseBudgetID As Long
        Get
            Return _ExpenseBudgetID
        End Get
        Set(ByVal value As Long)
            _ExpenseBudgetID = value
        End Set
    End Property

    Public Property DepartmenID As Long
        Get
            Return _DepartmenID
        End Get
        Set(ByVal value As Long)
            _DepartmenID = value
        End Set
    End Property

    Public Property BranchID As Long
        Get
            Return _BranchID
        End Get
        Set(ByVal value As Long)
            _BranchID = value
        End Set
    End Property

    Public Property DeptDetailID As Long
        Get
            Return _DeptDetailID
        End Get
        Set(ByVal value As Long)
            _DeptDetailID = value
        End Set
    End Property

    Public Property Other As String
        Get
            Return _Other
        End Get
        Set(ByVal value As String)
            _Other = value
        End Set
    End Property

    Public Property Description As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property FromDate As DateTime
        Get
            Return _FromDate
        End Get
        Set(ByVal value As DateTime)
            _FromDate = value
        End Set
    End Property

    Public Property ToDate As DateTime
        Get
            Return _ToDate
        End Get
        Set(ByVal value As DateTime)
            _ToDate = value
        End Set
    End Property

    Public Property Amount As Decimal
        Get
            Return _Amount
        End Get
        Set(ByVal value As Decimal)
            _Amount = value
        End Set
    End Property

    Public Property StatusID As Integer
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

#End Region

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Return EBDO.GetStartUpData()
    End Function

    Public Function GetListStartUpData() As Result
        Return EBDO.GetListStartUpData()
    End Function

    Public Function GetExpenseBudgetData(ByVal EBID As Long, ByVal FormID As Integer) As Result
        Return EBDO.GetExpenseBudgetData(EBID, FormID)
    End Function

    Public Function InsertRecord(ByVal userID As String, ByVal EBFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = EBDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Department_ID", Me.DepartmenID))
            params.Add(New SqlParameter("@Branch_ID", Me.BranchID))
            params.Add(New SqlParameter("@Department_Detail_ID", Me.DeptDetailID))
            params.Add(New SqlParameter("@Other", Me.Other))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@From_Date", Me.FromDate))
            params.Add(New SqlParameter("@To_Date", Me.ToDate))
            params.Add(New SqlParameter("@Amount", Me.Amount))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = EBDO.InsertRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst1 As New Result
                rst1 = saBO.InsertRecord(userID, rst.Identity, EBFormID, ActivityTypes.PREPARED, sentTo, sentComments)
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

    Public Function UpdateRecord(ByVal userID As String, ByVal EBFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = EBDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Expense_Budget_ID", Me.ExpenseBudgetID))
            params.Add(New SqlParameter("@Department_ID", Me.DepartmenID))
            params.Add(New SqlParameter("@Branch_ID", Me.BranchID))
            params.Add(New SqlParameter("@Department_Detail_ID", Me.DeptDetailID))
            params.Add(New SqlParameter("@Other", Me.Other))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@From_Date", Me.FromDate))
            params.Add(New SqlParameter("@To_Date", Me.ToDate))
            params.Add(New SqlParameter("@Amount", Me.Amount))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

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

            'If Me.IsReceivedApproved Then
            '    params.Add(New SqlParameter("@Received_By_ID", Me.ReceivedByID))
            '    params.Add(New SqlParameter("@Received_Date", Me.ReceivedDate))
            '    params.Add(New SqlParameter("@Received_Comment", Me.ReceivedComment))
            'End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = EBDO.UpdateRecord(params, trans)

            If rst.IsSuccessful Then
                rst = ForwardByUserSelection(userID, Me.ExpenseBudgetID, EBFormID, sentTo, sentComments)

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

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Public Function InsertViewRecord(ByVal userID As String, ByVal TransID As String, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.VIEWED, sentTo, sentComments)
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal EBID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, EBID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments)
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, EBID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments)
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, EBID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)

    End Function


    Public Function GetEBList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FormID As String, ByVal _Status As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _UserID As String, ByVal _PreparedByID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _DeptDetailID As String) As Result
        Return EBDO.GetEBList(_strRecord, _maxRecord, _FormID, _Status, _SentTo, _FromDate, _ToDate, _TransactionStatus, _UserID, _PreparedByID, _DepartmentID, _BranchID, _DeptDetailID)
    End Function

#End Region
End Class
