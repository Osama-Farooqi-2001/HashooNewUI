Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Modules.Common

Public Class ChartOfNotesBusinessObject

#Region "Declaration"

    Private _NoteID As String
    Private _ROOTNoteID As String
    Private _NoteName As String
    Private _NoteLevel As Long
    Private _ReportType As Long

    Private _IsActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim chartOfNotesDO As New ChartOfNotesDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Property"

    Public Property NoteID() As String
        Get
            Return _NoteID
        End Get
        Set(ByVal value As String)
            _NoteID = value
        End Set
    End Property

    Public Property RootNoteID() As String
        Get
            Return _ROOTNoteID
        End Get
        Set(ByVal value As String)
            _ROOTNoteID = value
        End Set
    End Property

    Public Property NoteName() As String
        Get
            Return _NoteName
        End Get
        Set(ByVal value As String)
            _NoteName = value
        End Set
    End Property

    Public Property NoteLevel() As Long
        Get
            Return _NoteLevel
        End Get
        Set(ByVal value As Long)
            _NoteLevel = value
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

#Region "Event"

    Public Sub InsertRecord()
        Dim data As New ArrayList
        Dim objcommand As New System.Data.SqlClient.SqlCommand

        data.Add(Me.NoteID)
        data.Add(Me.RootNoteID)
        data.Add(Me.NoteName)
        data.Add(Me.NoteLevel)
        data.Add(Me.ReportType)

        data.Add(CreatedByID)
        data.Add(CreatedDate)
        data.Add(1)

        chartOfNotesDO.InsertRecord(data)
    End Sub

    Public Function GetNoteLevelData(ByVal _RootNoteID As String, ByVal _NoteLevel As Integer, ByVal _ReportType As Integer) As DataTable
        Dim tempDataTable As New DataTable

        tempDataTable = chartOfNotesDO.GetCONLevelData(_RootNoteID, _NoteLevel, _ReportType)
        Return tempDataTable

    End Function

    Public Function GetDataByQuery(ByVal sql1 As String) As DataTable
        Dim tempDataTable As New DataTable

        tempDataTable = chartOfNotesDO.GetDataByQuery(sql1)
        Return tempDataTable

    End Function

    Public Function GetNotesReport(ByVal Note_ID As String, ByVal FinancialYearID As Int16, ByVal ReportDate As String, ByVal NoteLevel As Int16, ByVal reportType As Integer) As Result
        Return chartOfNotesDO.GetNotesReport(Note_ID, FinancialYearID, ReportDate, NoteLevel, reportType)
    End Function

    Public Function SelectAllRecord(ByVal _NoteID As String) As DataTable
        Dim tempDataTable As DataTable
        tempDataTable = chartOfNotesDO.SelectAllRecord(_NoteID)

        Return tempDataTable

    End Function

    Public Function GetOperatingNotes(ByVal _ReportType As Integer) As Result
        Return chartOfNotesDO.GetOperatingNotes(_ReportType)
    End Function

    Public Function GetNotesData(ByVal note_ID As String, ByVal reportType As Integer) As Result
        Return chartOfNotesDO.GetNotesData(note_ID, reportType)
    End Function

    Public Function GetNotesProvisionData(ByVal note_ID As String, ByVal provisionMonth As DateTime) As Result
        Return chartOfNotesDO.GetNotesProvisionData(note_ID, provisionMonth)
    End Function

    Public Function SaveNotesData(ByVal dtNotesData As DataTable, ByVal UserID As String) As Result
        Dim params As New ArrayList

        Dim con As SqlConnection = chartOfNotesDO.GetConnection()
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim rst As Result
        Try
            For Each row As DataRow In dtNotesData.Rows
                params.Clear()

                params.Add(New SqlParameter("@Note_ID", row("Note_ID")))
                params.Add(New SqlParameter("@Provision", row("Provision")))
                params.Add(New SqlParameter("@Note_No", row("Note_No")))
                params.Add(New SqlParameter("@Depriciation_Rate", row("Depriciation_Rate")))
                params.Add(New SqlParameter("@Depriciation_Account", row("Depriciation_Account")))
                ' params.Add(New SqlParameter("@Modified_By_ID", UserID))
                ' params.Add(New SqlParameter("@Modified_Date", DateTime.Now))

                rst = chartOfNotesDO.SaveNotesData(params, trans)
                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    Return rst
                End If
            Next

            trans.Commit()
            Return rst

        Catch ex As Exception
            Dim rst1 As New Result
            rst1.IsSuccessful = False
            rst1.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function SaveNotesProvisionData(ByVal dtNotesData As DataTable, ByVal UserID As String) As Result
        Dim params As New ArrayList

        Dim con As SqlConnection = chartOfNotesDO.GetConnection()
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim rst As Result
        Try
            For Each row As DataRow In dtNotesData.Rows
                params.Clear()
                params.Add(New SqlParameter("@Note_ID", row("Note_ID")))
                params.Add(New SqlParameter("@Provision_Month", row("Provision_Month")))
                params.Add(New SqlParameter("@Provision_Amount", row("Provision_Amount")))
                params.Add(New SqlParameter("@Created_By_ID", UserID))
                params.Add(New SqlParameter("@Created_Date", DateTime.Now))

                rst = chartOfNotesDO.SaveNotesProvisionData(params, trans)

                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    Return rst
                End If
            Next

            trans.Commit()
            Return rst

        Catch ex As Exception
            Dim rst1 As New Result
            rst1.IsSuccessful = False
            rst1.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try
    End Function


    'Public Function GetAllData() As DataTable
    '    Return chartOfNotesDO.GetAllData()
    'End Function

    '-----------------------------This will GetData for Specific Note-----------------------------
    'Public Function GetDataByNoteLevel_ParentNo(ByVal Note_Level As Long, ByVal Parent_number As Long) As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetDataByNoteLevel_ParentNo(Note_Level, Parent_number)
    '    Return tempDataTable

    'End Function


    '---------------------------This will bring only First Level Data----------------------------
    'Public Function GetFirstLevelData() As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetFirstLevelData()
    '    Return tempDataTable

    'End Function

    ''---------------------------This will Bring Second Level Data--------------------------------
    'Public Function GetSecondLevelData() As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetSecondLevelData()
    '    Return tempDataTable

    'End Function

    ''Public Function GetSecondLevelDataByParentID(ByVal _ParentID As String) As DataTable
    ''    Dim tempDataTable As New DataTable

    ''    tempDataTable = chartOfNotesDO.GetSecondLevelDataByParentID(_ParentID)
    ''    Return tempDataTable

    ''End Function

    ''---------------------------This will Bring Third Level Data---------------------------------
    'Public Function GetThirdLevelData() As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetThirdLevelData()
    '    Return tempDataTable

    'End Function

    ''Public Function GetThirdLevelDataByParentID(ByVal _ParentID As String) As DataTable
    ''    Dim tempDataTable As New DataTable

    ''    tempDataTable = chartOfNotesDO.GetThirdLevelDataByParentID(_ParentID)
    ''    Return tempDataTable

    ''End Function

    ''---------------------------This will Bring Fourth Level Data--------------------------------

    'Public Function GetFourthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetFourthLevelData()
    '    Return tempDataTable

    'End Function

    ''Public Function GetFourthLevelDataByParentID(ByVal _ParentID As String) As DataTable
    ''    Dim tempDataTable As New DataTable

    ''    tempDataTable = chartOfNotesDO.GetFourthLevelDataByParentID(_ParentID)
    ''    Return tempDataTable

    ''End Function

    ''---------------------------This will Bring Fifth Level Data---------------------------------
    'Public Function GetFifthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetFifthLevelData()
    '    Return tempDataTable

    'End Function

    'Public Function GetFifthLevelDataByParentID(ByVal _ParentId As String) As DataTable
    '    Dim tempDataTable As New DataTable

    '    tempDataTable = chartOfNotesDO.GetFifthLevelDataByParentID(_ParentId)
    '    Return tempDataTable

    'End Function

    'Public Function GetAllNoteValues() As DataTable
    '    Dim tTable As New DataTable
    '    Return chartOfNotesDO.GetAllNoteValues()

    'End Function

#End Region

#Region "Logic"
    '------------------------------------------------------------------------------------------
    'THIS LOGIC WILL INCREMENT THE CORRESPONDING CHART-OF-ACCOUNT ID FROM PARENT TO CHILD
    '------------------------------------------------------------------------------------------
    Private Function Get_Note_ID(ByVal _NoteID As String, ByVal _ParentID As String, ByVal _Level As Integer) As String

        Dim TempTable As New DataTable
        Dim _Id As String = ""

        Dim _Sql = " select top 1 Note_ID from CHART_OF_NOTES_MASTER where Note_Level = " & _Level & " and Root_Note_ID = '" & _ParentID & "' Order by Note_ID Desc"
        'select Note_ID from setup_chart_of_account_Master where Note_level = 1 and root_Note_ID = '00-000-000-0000-0000' and  rownum <2 order by Note_ID desc

        TempTable = chartOfNotesDO.Get_Note_ID(_NoteID, _ParentID, _Level)

        If Not TempTable Is Nothing Then
            If TempTable.Rows.Count > 0 Then
                _Id = TempTable.Rows(0)("Note_ID").ToString
            Else
                _Id = _ParentID
            End If
        Else
            _Id = _ParentID
        End If

        'If _Id = "" Then
        '    If _Level = 2 Then
        '        _ID = 
        '    End If
        'End If

        Return _Id

    End Function

    Public Function Increment_ID(ByVal _ParentID As String, ByVal _Level As Integer) As String

        Dim GeneratedID As String = ""
        Dim _TempString As String = ""
        Dim _TempID As Long
        Dim _ID As String = ""
        Dim _BrokenID As String()

        _ID = Me.Get_Note_ID("", _ParentID, _Level)
        _BrokenID = _ID.Split("-")

        If _Level = 1 Then
            _TempID = Long.Parse(_BrokenID(0))
            _TempID = _TempID + 1
            _TempString = _TempID
            If _TempString.Length = 1 Then
                _TempString = "00" & _TempString
            End If

            GeneratedID = _TempString & "-" & _BrokenID(1) & "-" & _BrokenID(2) & "-" & _BrokenID(3) & "-" & _BrokenID(4)

        ElseIf _Level = 2 Then
            _TempID = Long.Parse(_BrokenID(1))
            _TempID = _TempID + 1
            _TempString = _TempID
            If _TempString.Length = 1 Then
                _TempString = "00" & _TempString
            ElseIf _TempString.Length = 2 Then
                _TempString = "0" & _TempString
            End If

            GeneratedID = _BrokenID(0) & "-" & _TempString & "-" & _BrokenID(2) & "-" & _BrokenID(3) & "-" & _BrokenID(4)

        ElseIf _Level = 3 Then
            _TempID = Long.Parse(_BrokenID(2))
            _TempID = _TempID + 1
            _TempString = _TempID
            If _TempString.Length = 1 Then
                _TempString = "00" & _TempString
            ElseIf _TempString.Length = 2 Then
                _TempString = "0" & _TempString
            End If

            GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _TempString & "-" & _BrokenID(3) & "-" & _BrokenID(4)

        ElseIf _Level = 4 Then
            _TempID = Long.Parse(_BrokenID(3))
            _TempID = _TempID + 1
            _TempString = _TempID
            If _TempString.Length = 1 Then
                _TempString = "000" & _TempString
            ElseIf _TempString.Length = 2 Then
                _TempString = "00" & _TempString
            ElseIf _TempString.Length = 3 Then
                _TempString = "0" & _TempString
            End If
            GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _BrokenID(2) & "-" & _TempString & "-" & _BrokenID(4)

        ElseIf _Level = 5 Then
            _TempID = Long.Parse(_BrokenID(4))
            _TempID = _TempID + 1
            _TempString = _TempID
            If _TempString.Length = 1 Then
                _TempString = "000" & _TempString
            ElseIf _TempString.Length = 2 Then
                _TempString = "00" & _TempString
            ElseIf _TempString.Length = 3 Then
                _TempString = "0" & _TempString
            End If

            GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _BrokenID(2) & "-" & _BrokenID(3) & "-" & _TempString
        End If
        '-----------------
        Return GeneratedID
    End Function

#End Region

End Class

