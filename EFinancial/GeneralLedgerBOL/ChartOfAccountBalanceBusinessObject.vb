Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class ChartOfAccountBalanceBusinessObject

#Region "Declaration"

    Private _COAID As String
    Private _ROOTCOAID As String
    Private _COAName As String
    Private _OpeningBalance As Long
    Private _COALevel As Long
    Private _DebitAmount As Long
    Private _CreditAmount As Long
    Private _BalanceDate As Date
    Private _IsCalculated As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String = ""
    Private _ModifiedDate As Date '= "01-Jan-2007"

    Dim chartOfAccountDO As New ChartOfAccountBalanceDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Property"

    Public Property COAID() As String
        Get
            Return _COAID
        End Get
        Set(ByVal value As String)
            _COAID = value
        End Set
    End Property

    Public Property RootCoaID() As String
        Get
            Return _ROOTCOAID
        End Get
        Set(ByVal value As String)
            _ROOTCOAID = value
        End Set
    End Property

    Public Property COAName() As String
        Get
            Return _COAName
        End Get
        Set(ByVal value As String)
            _COAName = value
        End Set
    End Property

    Public Property OpeningBalance() As Long
        Get
            Return _OpeningBalance
        End Get
        Set(ByVal value As Long)
            _OpeningBalance = value
        End Set
    End Property

    Public Property BalanceDate() As Date
        Get
            Return _BalanceDate
        End Get
        Set(ByVal value As Date)
            _BalanceDate = value
        End Set
    End Property
    Public Property COALevel() As Long
        Get
            Return _COALevel
        End Get
        Set(ByVal value As Long)
            _COALevel = value
        End Set
    End Property

    Public Property DebitAmout() As Long
        Get
            Return _DebitAmount
        End Get
        Set(ByVal value As Long)
            _DebitAmount = value
        End Set
    End Property

    Public Property CreditAmount() As Long
        Get
            Return _CreditAmount
        End Get
        Set(ByVal value As Long)
            _CreditAmount = value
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

    Public Property IsCalculated() As Byte
        Get
            Return _IsCalculated
        End Get
        Set(ByVal value As Byte)
            _IsCalculated = value
        End Set
    End Property
#End Region

#Region "Procedure"

    'Public Sub UpdateRecord()

    '    Dim data As New ArrayList
    '    Dim objcommand As New System.Data.SqlClient.SqlCommand

    '    data.Add(Me.COAID)
    '    data.Add(Me.RootCoaID)
    '    data.Add(Me.COAName)
    '    data.Add(Me.COALevel)
    '    data.Add(Me.OpeningBalance)
    '    data.Add(Me.DebitAmout)
    '    data.Add(Me.CreditAmount)
    '    '----------------------------------------------------------

    '    data.Add(CreatedByID)
    '    data.Add(CreatedDate)
    '    data.Add(ModifiedByID)
    '    data.Add(ModifiedDate)
    '    data.Add(1)

    '    chartOfAccountDO.UpdateRecord(data)
    'End Sub

    Public Function GetCOALevelData(ByVal _RootCOAID As String, ByVal _COALevel As Integer) As DataTable
        Dim tempDataTable As New DataTable

        tempDataTable = chartOfAccountDO.GetCOALevelData(_RootCOAID, _COALevel)
        Return tempDataTable

    End Function

    Public Function GetStartUpData() As Result
        Return Me.chartOfAccountDO.GetStartUpData()
    End Function

    Public Function GetFifthLevelAccountsBalance(ByVal fiscalYearID As Integer, ByVal COA_ID As String, ByVal Root_COA_ID As String) As Result
        Return Me.chartOfAccountDO.GetFifthLevelAccountsBalance(fiscalYearID, COA_ID, Root_COA_ID)
    End Function
    Public Function GetTotalDebitCredit(ByVal fiscalYearID As Integer) As Result
        Return Me.chartOfAccountDO.GetTotalDebitCredit(fiscalYearID)
    End Function


    Public Function SaveMasterRecord(ByVal dtAccountDetail As DataTable, ByVal UserID As String, ByVal fiscalYearID As Integer, ByVal BalanceDate As String) As Result
        Dim params As New ArrayList

        Dim con As SqlConnection = chartOfAccountDO.GetConnection()
        con.Open()
        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim rst As Result
        Try
            For Each row As DataRow In dtAccountDetail.Rows
                params.Clear()
                params.Add(New SqlParameter("@Fiscal_Year_ID", fiscalYearID))
                params.Add(New SqlParameter("@COA_ID", row("COA_ID")))
                params.Add(New SqlParameter("@Debit_Amount", row("Debit_Amount")))
                params.Add(New SqlParameter("@Credit_Amount", row("Credit_Amount")))
                params.Add(New SqlParameter("@Balance_Date", BalanceDate))

                params.Add(New SqlParameter("@Created_By_ID", UserID))
                params.Add(New SqlParameter("@Created_Date ", DateTime.Now))
                params.Add(New SqlParameter("@Modified_By_ID", UserID))
                params.Add(New SqlParameter("@Modified_Date ", DateTime.Now))
                params.Add(New SqlParameter("@Is_Calculated", 0))

                rst = chartOfAccountDO.SaveMasterRecord(params, trans)
                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    Return rst
                Else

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

    Public Function GetBalanceDate(ByVal _Fiscal_Year_ID As String) As DataTable
        Dim tempDataTable As New DataTable

        tempDataTable = chartOfAccountDO.GetBalanceDate(_Fiscal_Year_ID)
        Return tempDataTable

    End Function

    'Public Function GetAllData() As DataTable
    '    Return chartOfAccountDO.GetAllData()
    'End Function
    ''-----------------------------This will GetData for Specific COA-----------------------------
    'Public Function GetDataByCOALevel_ParentNo(ByVal COA_Level As Long, ByVal Parent_number As Long) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetDataByCOALevel_ParentNo(COA_Level, Parent_number)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will bring only First Level Data----------------------------
    'Public Function GetFirstLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetFirstLevelData()
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Second Level Data--------------------------------
    'Public Function GetSecondLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetSecondLevelData()
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetSecondLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetSecondLevelDataByParentID(_ParentID)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Third Level Data---------------------------------
    'Public Function GetThirdLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetThirdLevelData()
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetThirdLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetThirdLevelDataByParentID(_ParentID)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Fourth Level Data--------------------------------
    'Public Function GetFourthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetFourthLevelData()
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetFourthLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetFourthLevelDataByParentID(_ParentID)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Fifth Level Data---------------------------------
    'Public Function GetFifthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetFifthLevelData()
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetFifthLevelDataByParentID(ByVal _ParentId As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = chartOfAccountDO.GetFifthLevelDataByParentID(_ParentId)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function

    'Public Function GetDataByQuery(ByVal sql1 As String) As DataTable
    '    Dim tempDataTable As New DataTable

    '    Try
    '        tempDataTable = chartOfAccountDO.GetDataByQuery(sql1)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function

    'Public Function GetAllCOAValues() As DataTable
    '    Dim tTable As New DataTable
    '    Return chartOfAccountDO.GetAllCOAValues()
    'End Function

#End Region

#Region "Logic"
    '------------------------------------------------------------------------------------------
    'THIS LOGIC WILL INCREMENT THE CORRESPONDING CHART-OF-ACCOUNT ID FROM PARENT TO CHILD
    '------------------------------------------------------------------------------------------
    'Private Function Get_COA_ID(ByVal _COAID As String, ByVal _ParentID As String, ByVal _Level As Integer) As String

    '    Dim TempTable As New DataTable
    '    Dim _Id As String = ""
    '    Dim _Sql = " select top 1 COA_ID from CHART_OF_ACCOUNT_MASTER where COA_Level = " & _Level & " and Root_COA_ID = '" & _ParentID & "' Order by COA_ID Desc"
    '    'select COA_ID from setup_chart_of_account_Master where coa_level = 1 and root_COA_ID = '00-000-000-0000-0000' and  rownum <2 order by COA_ID desc
    '    TempTable = chartOfAccountDO.Get_COA_ID(_COAID, _ParentID, _Level)
    '    If Not TempTable Is Nothing Then
    '        If TempTable.Rows.Count > 0 Then
    '            _Id = TempTable.Rows(0)("COA_ID").ToString
    '        Else
    '            _Id = _ParentID
    '        End If
    '    Else
    '        _Id = _ParentID
    '    End If

    '    'If _Id = "" Then
    '    '    If _Level = 2 Then
    '    '        _ID = 
    '    '    End If
    '    'End If

    '    Return _Id

    'End Function

    'Public Function Increment_ID(ByVal _ParentID As String, ByVal _Level As Integer) As String

    '    Dim GeneratedID As String = ""
    '    Dim _TempString As String = ""
    '    Dim _TempID As Long
    '    Dim _ID As String = ""
    '    Dim _BrokenID As String()

    '    _ID = Me.Get_COA_ID("", _ParentID, _Level)

    '    _BrokenID = _ID.Split("-")

    '    If _Level = 2 Then

    '        _TempID = Long.Parse(_BrokenID(1))
    '        _TempID = _TempID + 1
    '        _TempString = _TempID
    '        If _TempString.Length = 1 Then
    '            _TempString = "00" & _TempString
    '        ElseIf _TempString.Length = 2 Then
    '            _TempString = "0" & _TempString
    '        End If

    '        GeneratedID = _BrokenID(0) & "-" & _TempString & "-" & _BrokenID(2) & "-" & _BrokenID(3) & "-" & _BrokenID(4)

    '    ElseIf _Level = 3 Then

    '        _TempID = Long.Parse(_BrokenID(2))
    '        _TempID = _TempID + 1
    '        _TempString = _TempID
    '        If _TempString.Length = 1 Then
    '            _TempString = "00" & _TempString
    '        ElseIf _TempString.Length = 2 Then
    '            _TempString = "0" & _TempString
    '        End If

    '        GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _TempString & "-" & _BrokenID(3) & "-" & _BrokenID(4)

    '    ElseIf _Level = 4 Then

    '        _TempID = Long.Parse(_BrokenID(3))
    '        _TempID = _TempID + 1
    '        _TempString = _TempID
    '        If _TempString.Length = 1 Then
    '            _TempString = "000" & _TempString
    '        ElseIf _TempString.Length = 2 Then
    '            _TempString = "00" & _TempString
    '        ElseIf _TempString.Length = 3 Then
    '            _TempString = "0" & _TempString
    '        End If
    '        GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _BrokenID(2) & "-" & _TempString & "-" & _BrokenID(4)

    '    ElseIf _Level = 5 Then

    '        _TempID = Long.Parse(_BrokenID(4))
    '        _TempID = _TempID + 1
    '        _TempString = _TempID
    '        If _TempString.Length = 1 Then
    '            _TempString = "000" & _TempString
    '        ElseIf _TempString.Length = 2 Then
    '            _TempString = "00" & _TempString
    '        ElseIf _TempString.Length = 3 Then
    '            _TempString = "0" & _TempString
    '        End If

    '        GeneratedID = _BrokenID(0) & "-" & _BrokenID(1) & "-" & _BrokenID(2) & "-" & _BrokenID(3) & "-" & _TempString
    '    End If
    '    '-----------------
    '    Return GeneratedID
    'End Function

#End Region
End Class

