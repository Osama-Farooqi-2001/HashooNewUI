
Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common


Public Class ChequeBookBusinessObject
#Region "Declaration"

    Private _ChequeBookID As Long
    Private _BankBranchID As Long
    Private _ChequeBookNoFrom As String
    Private _ChequeBookIssueDate As Date
    Private _ChequeBookNoTo As String
    Private _AccountNo As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private checkBookDO As New ChequeBookDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Property"

    Public Property ChequeBookID() As Long
        Get
            Return _ChequeBookID
        End Get
        Set(ByVal value As Long)
            _ChequeBookID = value
        End Set
    End Property

    Public Property BankBranchID() As Long
        Get
            Return _BankBranchID
        End Get
        Set(ByVal value As Long)
            _BankBranchID = value
        End Set
    End Property

    Public Property ChequeBookNoFrom() As String
        Get
            Return _ChequeBookNoFrom
        End Get
        Set(ByVal value As String)
            _ChequeBookNoFrom = value
        End Set
    End Property

    Public Property ChequeBookIssueDate() As Date
        Get
            Return _ChequeBookIssueDate
        End Get
        Set(ByVal value As Date)
            _ChequeBookIssueDate = value
        End Set
    End Property

    Public Property ChequeBookNoTo() As String
        Get
            Return _ChequeBookNoTo
        End Get
        Set(ByVal value As String)
            _ChequeBookNoTo = value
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

#Region "Procedure"
    Public Function GenerateCheckNumbers(ByVal chequeStartNo As String, ByVal noOFLeaves As Integer) As ArrayList
        Dim chequeNos As New ArrayList()

        Dim index As Integer = 0
        Dim startIndex As Integer = 0
        For index = chequeStartNo.Length - 1 To 0 Step -1
            If Char.IsLetter(chequeStartNo(index)) Or Char.IsPunctuation(chequeStartNo(index)) Or Char.IsWhiteSpace(chequeStartNo(index)) Then
                startIndex = index + 1
                Exit For
            End If
        Next
        Dim chequeNo As Long = chequeStartNo.Substring(startIndex)
        Dim chequePrefix As String = chequeStartNo.Substring(0, startIndex)
        For index = 0 To noOFLeaves - 1
            chequeNos.Add(chequePrefix & (index + Convert.ToInt64(chequeNo)))

        Next
        Return chequeNos

    End Function
    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal, _RetVal2 As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(BankBranchID)
            data.Add(AccountNo)
            data.Add(ChequeBookNoFrom)
            data.Add(ChequeBookNoTo)
            data.Add(ChequeBookIssueDate)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            Dim cheques As ArrayList = Me.GenerateCheckNumbers(ChequeBookNoFrom, ChequeBookNoTo)
            Dim rst As New Result
            Dim paramValues As New ArrayList
            paramValues.Add(AccountNo)
            paramValues.Add(cheques(0))
            paramValues.Add(cheques(cheques.Count / 2))
            paramValues.Add(cheques(cheques.Count - 1))
            rst = checkBookDO.SelectChequeBookNosRange(paramValues)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Return "0; Cheque No already Exists"
                
                End If
            Else
                Return "0;" & rst.Message
            End If

            _RetVal = checkBookDO.InsertRecord(data)
            Dim vals() As String = _RetVal.Split(New Char() {";"})
            Dim retVals2() As String
            Dim index As Integer
            If vals(0).Trim() <> "0" Then
                For index = 0 To cheques.Count - 1
                    _RetVal2 = checkBookDO.InsertChequeNo(vals(0), cheques(index))
                    retVals2 = _RetVal2.Split(";")
                    If retVals2(0) = "0" Then
                        Return _RetVal2
                    End If
                Next
            End If

            Return _RetVal

        Catch ex As Exception
            Return "0;" + ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(ChequeBookID)
            data.Add(BankBranchID)
            data.Add(AccountNo)
            data.Add(ChequeBookNoFrom)
            data.Add(ChequeBookNoTo)
            data.Add(ChequeBookIssueDate)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = checkBookDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectChequeBookNos(ByVal chequeBookID As Long) As Result
        Try

            Return checkBookDO.SelectChequeBookNos(chequeBookID)


        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankBranchRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = checkBookDO.SelectBankBranchRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankAccountRecord(ByVal _BankBranchID As String) As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = checkBookDO.SelectBankAccountRecord(_BankBranchID)

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _BankBranchID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = checkBookDO.SelectAllRecord(_BankBranchID)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
