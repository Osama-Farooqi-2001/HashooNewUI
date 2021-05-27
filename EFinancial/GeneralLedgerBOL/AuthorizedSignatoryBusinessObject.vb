Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Modules.Common


Public Class AuthorizedSignatoryBusinessObject
#Region "Declaration"

    Private _AuthorizedSignID As Long
    Private _BankBranchID As Long
    Private _AccountNo As String
    Private _EmployeeID As Long
    Private _AmountLimit As Long

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private authorizedSignatoryDO As New AuthorizedSignatoryDataObject(Connections.GENERAL_LEDGER)
#End Region

#Region "Property"

    Public Property AuthorizedSignID() As Long
        Get
            Return _AuthorizedSignID
        End Get
        Set(ByVal value As Long)
            _AuthorizedSignID = value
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

    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property

    Public Property EmployeeID() As Long
        Get
            Return _EmployeeID
        End Get
        Set(ByVal value As Long)
            _EmployeeID = value
        End Set
    End Property

    Public Property AmountLimit() As Long
        Get
            Return _AmountLimit
        End Get
        Set(ByVal value As Long)
            _AmountLimit = value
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

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(BankBranchID)
            data.Add(AccountNo)
            data.Add(EmployeeID)
            data.Add(AmountLimit)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = authorizedSignatoryDO.InsertRecord(data)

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
            data.Add(AuthorizedSignID)
            data.Add(BankBranchID)
            data.Add(AccountNo)
            data.Add(EmployeeID)
            data.Add(AmountLimit)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = authorizedSignatoryDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectBankBranchRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = authorizedSignatoryDO.SelectBankBranchRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankAccountRecord(ByVal _BankBranchID As String) As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = authorizedSignatoryDO.SelectBankAccountRecord(_BankBranchID)

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = authorizedSignatoryDO.SelectEmployeeRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _BankBranchID As String) As DataTable
        Dim tempTable As New DataTable
        Try
            tempTable = Me.authorizedSignatoryDO.SelectAllRecord(_BankBranchID)
            Return tempTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

