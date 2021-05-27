Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class BankBranchBussinessObject
#Region "Declaration"

    Private _BankBranchID As Long
    Private _CityID As Long
    Private _BankID As Long
    Private _BranchName As String
    Private _ContactPerson1 As String
    Private _ContactPerson2 As String
    Private _ContactPerson3 As String
    Private _BankBranchCode As String
    Private _SwiftCode As String
    Private _Address1 As String
    Private _Address2 As String
    Private _PostalCode As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _Email1 As String
    Private _Email2 As String
    Private _Email3 As String
    Private _URL As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private bankBranchDO As New BankBranchDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Property"

    Public Property BankBranchID() As Long
        Get
            Return _BankBranchID
        End Get
        Set(ByVal value As Long)
            _BankBranchID = value
        End Set
    End Property

    Public Property CityID() As Long
        Get
            Return _CityID
        End Get
        Set(ByVal value As Long)
            _CityID = value
        End Set
    End Property

    Public Property BankID() As Long
        Get
            Return _BankID
        End Get
        Set(ByVal value As Long)
            _BankID = value
        End Set
    End Property

    Public Property BranchName() As String
        Get
            Return _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property

    Public Property ContactPerson1() As String
        Get
            Return _ContactPerson1
        End Get
        Set(ByVal value As String)
            _ContactPerson1 = value
        End Set
    End Property

    Public Property ContactPerson2() As String
        Get
            Return _ContactPerson2
        End Get
        Set(ByVal value As String)
            _ContactPerson2 = value
        End Set
    End Property

    Public Property ContactPerson3() As String
        Get
            Return _ContactPerson3
        End Get
        Set(ByVal value As String)
            _ContactPerson3 = value
        End Set
    End Property

    Public Property BankBranchCode() As String
        Get
            Return _BankBranchCode
        End Get
        Set(ByVal value As String)
            _BankBranchCode = value
        End Set
    End Property

    Public Property SwiftCode() As String
        Get
            Return _SwiftCode
        End Get
        Set(ByVal value As String)
            _SwiftCode = value
        End Set
    End Property

    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property

    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property

    Public Property PostalCode() As String
        Get
            Return _PostalCode
        End Get
        Set(ByVal value As String)
            _PostalCode = value
        End Set
    End Property

    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As String)
            _PhoneNo = value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal value As String)
            _MobileNo = value
        End Set
    End Property

    Public Property FaxNo() As String
        Get
            Return _FaxNo
        End Get
        Set(ByVal value As String)
            _FaxNo = value
        End Set
    End Property

    Public Property Email1() As String
        Get
            Return _Email1
        End Get
        Set(ByVal value As String)
            _Email1 = value
        End Set
    End Property

    Public Property Email2() As String
        Get
            Return _Email2
        End Get
        Set(ByVal value As String)
            _Email2 = value
        End Set
    End Property

    Public Property Email3() As String
        Get
            Return _Email3
        End Get
        Set(ByVal value As String)
            _Email3 = value
        End Set
    End Property

    Public Property URL() As String
        Get
            Return _URL
        End Get
        Set(ByVal value As String)
            _URL = value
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
            data.Add(BankID)
            data.Add(BranchName)
            data.Add(BankBranchCode)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(ContactPerson3)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email1)
            data.Add(Email2)
            data.Add(Email3)
            data.Add(URL)
            data.Add(SwiftCode)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = bankBranchDO.InsertRecord(data)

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
            data.Add(BankBranchID)
            data.Add(BankID)
            data.Add(BranchName)
            data.Add(BankBranchCode)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(ContactPerson3)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email1)
            data.Add(Email2)
            data.Add(Email3)
            data.Add(URL)
            data.Add(SwiftCode)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = bankBranchDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = bankBranchDO.SelectCityRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = bankBranchDO.SelectBankRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " and SBBM.Bank_ID = '" & _strFilter & "'"
            End If

            tempDataTable = bankBranchDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
#End Region
End Class
