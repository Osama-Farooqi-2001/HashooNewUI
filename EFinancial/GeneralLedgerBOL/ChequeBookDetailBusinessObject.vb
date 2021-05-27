
Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class ChequeBookDetailBusinessObject
#Region "Declaration"


    Private _ChequeBookDetailID As Long
    Private _ChequeBookID As Long
    Private _ChequeNo As String
    Private _ChequeAmount As Long
    Private _ChequeStatus As String
    Private _IssueDate As Date
    Private _SourceRefID As String


    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As String
    Private _ModifiedByID As String
    Private _ModifiedDate As String
    Private _IsActive As Byte

    'Dim ObjDataBase As New OracleDataAccessLayer
    Dim checkBookDetailDO As New ChequeBookDetaiDataObject(Connections.GENERAL_LEDGER)
#End Region

#Region "Properties"


    '------------------------Properties--------------------
    'Private _ChequeBookDetailID As Long
    Public Property ChequeBookDetailID() As Long
        Get
            Return _ChequeBookDetailID
        End Get
        Set(ByVal value As Long)
            _ChequeBookDetailID = value
        End Set
    End Property
    'Private _ChequeBookID As Long
    Public Property ChequeBookID() As Long
        Get
            Return _ChequeBookID
        End Get
        Set(ByVal value As Long)
            _ChequeBookID = value
        End Set
    End Property
    'Private _ChequeNo As String
    Public Property ChequeNo() As String
        Get
            Return _ChequeNo
        End Get
        Set(ByVal value As String)
            _ChequeNo = value
        End Set
    End Property
    'Private _ChequeAmount As Long
    Public Property ChequeAmount() As Long
        Get
            Return _ChequeAmount
        End Get
        Set(ByVal value As Long)
            _ChequeAmount = value
        End Set
    End Property

    'Private _ChequeStatus As String
    Public Property ChequeStatus() As String
        Get
            Return _ChequeStatus
        End Get
        Set(ByVal value As String)
            _ChequeStatus = value
        End Set
    End Property
    'Private _IssueDate As Date
    Public Property IssueDate() As Date
        Get
            Return _IssueDate
        End Get
        Set(ByVal value As Date)
            _IssueDate = value
        End Set
    End Property
    'Private _SourceRefID As String
    Public Property SourceRefID() As String
        Get
            Return _SourceRefID
        End Get
        Set(ByVal value As String)
            _SourceRefID = value
        End Set
    End Property
    '---------------------------------------------------------------------
    '--------------------------Same in All setups-------------------------
    '---------------------------------------------------------------------
    Public Property CreatedByID() As String
        Get
            Return _CreatedByID
        End Get
        Set(ByVal value As String)
            _CreatedByID = value
        End Set
    End Property

    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
            _CreatedDate = value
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
    Public Property IsActive() As Byte
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Byte)
            _IsActive = value
        End Set
    End Property
#End Region

#Region "Procedure"


    '-------------Constructor-----------------
    Public Sub New()

    End Sub

    '-----------------------Saving Record-------------------------------------------
    Public Sub UpDateRecords()
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand
        data.Add(ChequeBookID)
        data.Add(ChequeNo)
        data.Add(ChequeAmount)
        data.Add(ChequeStatus)
        data.Add(IssueDate)
        data.Add(SourceRefID)
        '--------------These Values Don't Exist in this Table--------------------------------
        'objCommand.Parameters.Add("@iIsActive", SqlDbType.TinyInt).Value = 1
        'objCommand.Parameters.Add("@iCreated_By_ID", SqlDbType.VarChar).Value = CreatedByID
        'objCommand.Parameters.Add("@iCreated_Date", SqlDbType.Date).Value = CreatedDate
        'objCommand.Parameters.Add("@iModified_by_Id", SqlDbType.VarChar).Value = ModifiedByID
        'objCommand.Parameters.Add("@iModified_Date", SqlDbType.Date).Value = ModifiedDate
        checkBookDetailDO.UpDateRecords(data)
    End Sub
    '----------------------Record Loading Methods-------------------------------------------
    Public Sub LoadRecords()

    End Sub
    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = checkBookDetailDO.SelectAllRecord()
        Return tempDataTable
    End Function

    '--------------------------------------------------------------------------------
    'THIS PROCESS WILL CREATE CHEQUE BOOK'S CHEQUE GIVING TO ACCORDING THE CONDITION
    '--------------------------------------------------------------------------------
    Public Function CreateCheques(ByVal _Start As String, ByVal _End As String) As String
        Dim _VALUE As String = ""
        Dim ChStart As String = ""
        Dim chEnd As String = ""

        If Not (_Start = "" And _End = "") Then
            'THIS WILL SPLIT THE CHARACTERS'
            '----------------------------------
            Dim _S As Char() = _Start.ToCharArray()
            Dim _E As Char() = _End.ToCharArray()

            Dim _First As Long = 0
            Dim _Second As Long = 0
            Dim i As Integer
            Dim fCheque As String = ""

            For i = _S.Length - 1 To 0
                If (_S(i) >= "0" & _S(i) <= "9") Then
                    fCheque = fCheque & _S(i)
                End If
            Next
            'THIS WILL GET THE FINAL THREE CHARACTERS,AND MAKES IT INTEGER SO THAT WE CAN CHECK THE CHEQUE 
            'RANGE
            '---------------------------------------------------------------------------------------------
            _First = Integer.Parse((_S(_S.Length - 4) & _S(_S.Length - 3) & _S(_S.Length - 2) & _S(_S.Length - 1)))
            _Second = Integer.Parse((_E(_E.Length - 4) & _E(_E.Length - 3) & _E(_E.Length - 2) & _E(_E.Length - 1)))

            ChStart = _Start.Substring(0, _S.Length - 4)
            chEnd = _End.Substring(0, _E.Length - 4)
            '_VALUE = ChStart & _First & "-" & chEnd & _Second & "=" & (_Second - _First)
            _VALUE = fCheque
        Else

        End If

        Return _VALUE
    End Function
    '-------------------------------------------------------------------------------
#End Region
End Class
