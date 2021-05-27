Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class FinancialStatementBusinessObject

#Region "Declaration"

    Private _NoteID As String
    Private _Financial_Statement_ID As Long
    Private _Head As String
    Private _ReportType As Long
    Private _SequenceNo As Long

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    '' Detail 

    Private _Formula_Symbol As Long
    Private _Detail_NoteID As String
    Private _Detail_Financial_Statement_ID As Long
    Private _Financial_Statement_Detail_ID As Long

    Dim FSDO As New FinancialStatementDataObject(Connections.GENERAL_LEDGER)

#End Region


#Region "Property"

    Public Property FinancialStatementID() As Long
        Get
            Return _Financial_Statement_ID
        End Get
        Set(ByVal value As Long)
            _Financial_Statement_ID = value
        End Set
    End Property

    Public Property NoteID() As String
        Get
            Return _NoteID
        End Get
        Set(ByVal value As String)
            _NoteID = value
        End Set
    End Property

    Public Property Head() As String
        Get
            Return _Head
        End Get
        Set(ByVal value As String)
            _Head = value
        End Set
    End Property

    Public Property ReportType() As Long
        Get
            Return _ReportType
        End Get
        Set(ByVal value As Long)
            _ReportType = value
        End Set
    End Property

    Public Property SequenceNo() As Long
        Get
            Return _SequenceNo
        End Get
        Set(ByVal value As Long)
            _SequenceNo = value
        End Set
    End Property

    Public Property CreatedByID() As String
        Get
            Return _CreatedByID
        End Get
        Set(ByVal value As String)
            _CreatedByID = value
        End Set
    End Property

    Public Property CreatedDate() As Date
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As Date)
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


#Region "Detail Property"

    Public Property DetailNoteID() As String
        Get
            Return _Detail_NoteID
        End Get
        Set(ByVal value As String)
            _Detail_NoteID = value
        End Set
    End Property

    Public Property FormulaSymbol() As Long
        Get
            Return _Formula_Symbol
        End Get
        Set(ByVal value As Long)
            _Formula_Symbol = value
        End Set
    End Property

    Public Property DetailFinancialStatementID() As Long
        Get
            Return _Detail_Financial_Statement_ID
        End Get
        Set(ByVal value As Long)
            _Detail_Financial_Statement_ID = value
        End Set
    End Property

    Public Property FinancialStatementDetailID() As Long
        Get
            Return _Financial_Statement_Detail_ID
        End Get
        Set(ByVal value As Long)
            _Financial_Statement_Detail_ID = value
        End Set
    End Property


#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(NoteID)
            data.Add(Head)
            data.Add(ReportType)
            data.Add(SequenceNo)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = FSDO.InsertRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try

            data.Add(FinancialStatementID)
            data.Add(NoteID)
            data.Add(Head)
            data.Add(ReportType)
            data.Add(SequenceNo)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = FSDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal Report_ID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = FSDO.SelectAllRecord(Report_ID)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetNotes() As Result
        Return FSDO.GetNotes()
    End Function

    Public Function GetDetailStartUpData() As Result
        Return FSDO.GetDetailStartUpData()
    End Function

    Public Function InsertFinancialStatementDetailRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(DetailFinancialStatementID)
            data.Add(DetailNoteID)
            data.Add(FormulaSymbol)

            _RetVal = FSDO.InsertFinancialStatementDetailRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetFinancialStatementDetailData(ByVal Note_ID As Long) As Result
        Return FSDO.GetFinancialStatementDetailData(Note_ID)
    End Function

    Public Function DeleteFinancialStatementDetailRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Financial_Statement_Detail_ID", FinancialStatementDetailID))
        Return FSDO.DeleteFinancialStatementDetailRecord(params)
    End Function

#End Region

End Class
