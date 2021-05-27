Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common
Public Class BankBranchDetailBusinessObject
#Region "Declaration"

    Private _BankBranchDetailID As Long
    Private _CurrencyID As Long
    Private _BankBranchID As Long
    Private _AccountNo As String
    Private _AccountName As String
    Private _COAID As String
    Private _AccountType As String
    Private _MinimumBalanceRequired As Long
    Private _AccountStatus As String
    Private _AccountHolderType As String
    Private _AccountHolderID As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private bankBranchDetailDO As New BankBranchDetailDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Property"

    Public Property BankBranchDetailID() As Long
        Get
            Return _BankBranchDetailID
        End Get
        Set(ByVal value As Long)
            _BankBranchDetailID = value
        End Set
    End Property

    Public Property CurrencyID() As Long
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As Long)
            _CurrencyID = value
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

    Public Property AccountName() As String
        Get
            Return _AccountName
        End Get
        Set(ByVal value As String)
            _AccountName = value
        End Set
    End Property

    Public Property COAID() As String
        Get
            Return _COAID
        End Get
        Set(ByVal value As String)
            _COAID = value
        End Set
    End Property

    Public Property AccountType() As String
        Get
            Return _AccountType
        End Get
        Set(ByVal value As String)
            _AccountType = value
        End Set
    End Property

    Public Property MinimumBalanceRequired() As Long
        Get
            Return _MinimumBalanceRequired
        End Get
        Set(ByVal value As Long)
            _MinimumBalanceRequired = value
        End Set
    End Property

    Public Property AccountStatus() As String
        Get
            Return _AccountStatus
        End Get
        Set(ByVal value As String)
            _AccountStatus = value
        End Set
    End Property

    Public Property AccountHolderType() As String
        Get
            Return _AccountHolderType
        End Get
        Set(ByVal value As String)
            _AccountHolderType = value
        End Set
    End Property

    Public Property AccountHolderID() As Long
        Get
            Return _AccountHolderID
        End Get
        Set(ByVal value As Long)
            _AccountHolderID = value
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
            data.Add(AccountHolderType)
            data.Add(AccountHolderID)
            data.Add(AccountNo)
            data.Add(AccountName)
            data.Add(AccountType)
            data.Add(CurrencyID)
            data.Add(MinimumBalanceRequired)
            data.Add(COAID)
            data.Add(AccountStatus)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = bankBranchDetailDO.InsertRecord(data)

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
            data.Add(BankBranchDetailID)
            data.Add(BankBranchID)
            data.Add(AccountHolderType)
            data.Add(AccountHolderID)
            data.Add(AccountNo)
            data.Add(AccountName)
            data.Add(AccountType)
            data.Add(CurrencyID)
            data.Add(MinimumBalanceRequired)
            data.Add(COAID)
            data.Add(AccountStatus)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = bankBranchDetailDO.UpdateRecord(data)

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
            tempDataTable = bankBranchDetailDO.SelectBankBranchRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCompanyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = bankBranchDetailDO.SelectCompanyRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCurrencyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = bankBranchDetailDO.SelectCurrencyRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = bankBranchDetailDO.SelectEmployeeRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _BranchID As String, ByVal _AHType As String, ByVal _AHID As String, ByVal _Active As String) As DataTable
        Dim tempDataTable As New DataTable
        Try

            tempDataTable = bankBranchDetailDO.SelectAllRecord(_BranchID, _AHType, _AHID, _Active)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class
