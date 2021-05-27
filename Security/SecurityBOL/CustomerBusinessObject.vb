Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class CustomerBusinessObject

#Region "Declaration"
    Private _CustomerID As Long
    Private _CityID As Long
    Private _CustomerName As String
    Private _Abbreviation As String
    Private _ContactPerson1 As String
    Private _Designation As String
    Private _ContactPerson2 As String
    Private _Address1 As String
    Private _Address2 As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _PostalCode As String
    Private _Email As String
    Private _URL As String
    Private _SalesTaxNo As String
    Private _NTRNo As String
    Private _BusinessNature As String
    Private _CustomerType As String
    Private _Status As String
    Private _CustomerNature As String
    Private _COAID As String
    Private _CustomerCategoryID As Integer

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private _UserID As String
    Private _Password As String

    Private _CompanyID As Long

    '----------------Business Logic----------------
    Private customerDO As New CustomerDataObject(Connections.MASTER_SETUP)
    Private trans As SqlTransaction

#End Region

#Region "Property"

    Public Property CustomerID() As Long
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Long)
            _CustomerID = value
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

    Public Property CustomerName() As String
        Get
            Return _CustomerName
        End Get
        Set(ByVal value As String)
            _CustomerName = value
        End Set
    End Property

    Public Property Abbreviation() As String
        Get
            Return _Abbreviation
        End Get
        Set(ByVal value As String)
            _Abbreviation = value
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

    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(ByVal value As String)
            _Designation = value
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

    Public Property BusinessNature() As String
        Get
            Return _BusinessNature
        End Get
        Set(ByVal value As String)
            _BusinessNature = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property SalesTaxNo() As String
        Get
            Return _SalesTaxNo
        End Get
        Set(ByVal value As String)
            _SalesTaxNo = value
        End Set
    End Property

    Public Property NTRNo() As String
        Get
            Return _NTRNo
        End Get
        Set(ByVal value As String)
            _NTRNo = value
        End Set
    End Property

    Public Property CustomerType() As String
        Get
            Return _CustomerType
        End Get
        Set(ByVal value As String)
            _CustomerType = value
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

    Public Property CustomerNature() As String
        Get
            Return _CustomerNature
        End Get
        Set(ByVal value As String)
            _CustomerNature = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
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

    Public Property PostalCode() As String
        Get
            Return _PostalCode
        End Get
        Set(ByVal value As String)
            _PostalCode = value
        End Set
    End Property

    Public Property CustomerCategoryID() As Integer
        Get
            Return _CustomerCategoryID
        End Get
        Set(ByVal value As Integer)
            _CustomerCategoryID = value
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

    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    

    Public Property Password() As String
        Get
            Return _Password
        End Get
        Set(ByVal value As String)
            _Password = value
        End Set
    End Property

    Public Property CompanyID() As String
        Get
            Return _CompanyID
        End Get
        Set(ByVal value As String)
            _CompanyID = value
        End Set
    End Property


#End Region

#Region "Procedure"

    Public Sub BeginTransaction()

    End Sub

    Public Sub CommitTransaction()

    End Sub

    Public Sub RollBackTransaction()

    End Sub


    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(CustomerName)
            data.Add(ContactPerson1)
            data.Add(Abbreviation)
            data.Add(ContactPerson2)
            data.Add(Designation)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(BusinessNature)
            data.Add(SalesTaxNo)
            data.Add(NTRNo)
            data.Add(CustomerType)
            data.Add(CustomerNature)
            data.Add(Status)
            data.Add(COAID)
            data.Add(CustomerCategoryID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            data.Add(UserID)
            'data.Add(Password)
            data.Add(CompanyID)
            _RetVal = customerDO.InsertRecord(data)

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
            data.Add(CustomerID)
            data.Add(CustomerName)
            data.Add(ContactPerson1)
            data.Add(Abbreviation)
            data.Add(ContactPerson2)
            data.Add(Designation)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(BusinessNature)
            data.Add(SalesTaxNo)
            data.Add(NTRNo)
            data.Add(CustomerType)
            data.Add(CustomerNature)
            data.Add(Status)
            data.Add(COAID)
            data.Add(CustomerCategoryID)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)
            data.Add(UserID)

            _RetVal = customerDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectDDLRecord() As DataSet
        Try
            Dim ds As DataSet
            ds = customerDO.SelectDDLRecord()

            Return ds
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = customerDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class

