Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common
Public Class BranchBusinessObject
#Region "Declaration"
    Private _BranchID As Long
    Private _CompanyID As Long
    Private _CityID As Long
    Private _BranchName As String
    Private _RootBranchID As Long
    Private _BranchType As String
    Private _ContactPerson1 As String
    Private _ContactPerson2 As String
    Private _Address1 As String
    Private _Address2 As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _URL As String
    Private _Email As String
    Private _COAID As String
    Private _PostalCode As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private _BranchCode As String
    


    Private branchDO As New BranchDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property BranchID() As Long
        Get
            Return _BranchID
        End Get
        Set(ByVal value As Long)
            _BranchID = value
        End Set
    End Property

    Public Property CompanyID() As Long
        Get
            Return _CompanyID
        End Get
        Set(ByVal value As Long)
            _CompanyID = value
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

    Public Property BranchName() As String
        Get
            Return _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property

    Public Property RootBranchID() As Long
        Get
            Return _RootBranchID
        End Get
        Set(ByVal value As Long)
            _RootBranchID = value
        End Set
    End Property

    Public Property BranchType() As String
        Get
            Return _BranchType
        End Get
        Set(ByVal value As String)
            _BranchType = value
        End Set
    End Property

    Public Property ContactPerson1() As Int64
        Get
            Return _ContactPerson1
        End Get
        Set(ByVal value As Int64)
            _ContactPerson1 = value
        End Set
    End Property

    Public Property ContactPerson2() As Int64
        Get
            Return _ContactPerson2
        End Get
        Set(ByVal value As Int64)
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

    Public Property URL() As String
        Get
            Return _URL
        End Get
        Set(ByVal value As String)
            _URL = value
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

    Public Property IsActive() As Boolean
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Boolean)
            _IsActive = value
        End Set
    End Property

    Public Property BranchCode() As String
        Get
            Return _BranchCode
        End Get
        Set(ByVal value As String)
            _BranchCode = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function GetStartUpData(ByVal CompanyId As Integer) As Result
        Return branchDO.GetStartUpData(CompanyId)
    End Function

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(BranchName)
            data.Add(CompanyID)
            data.Add(RootBranchID)
            data.Add(BranchType)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(COAID)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(Convert.ToBoolean(IsActive))
            data.Add(BranchCode)

            _RetVal = branchDO.InsertRecord(data)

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
            data.Add(BranchID)
            data.Add(BranchName)
            data.Add(CompanyID)
            data.Add(RootBranchID)
            data.Add(BranchType)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(COAID)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)
            data.Add(BranchCode)

            _RetVal = branchDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function SelectAllRecord(ByVal CompanySearch As String, ByVal BranchName As String) As Result
        Try
            Return branchDO.SelectAllRecord(CompanySearch, BranchName)
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class
