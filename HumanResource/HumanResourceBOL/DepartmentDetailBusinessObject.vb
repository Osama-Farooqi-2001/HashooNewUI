Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common


Public Class DepartmentDetailBusinessObject
#Region "Declaration"
    Private _DepartmentDetailID As Long
    Private _BranchID As Long
    Private _DepartmentID As Long
    Private _ExtensionNo As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _URL As String
    Private _Email As String
    Private _ContactPersonID1 As String
    Private _ContactPersonID2 As String
    Private _IsActive As Byte

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim departmentDetailDO As New DepartmentDetailDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"
    Public Property DepartmentDetailID() As Long
        Get
            Return _DepartmentDetailID
        End Get
        Set(ByVal value As Long)
            _DepartmentDetailID = value
        End Set
    End Property

    Public Property BranchID() As Long
        Get
            Return _BranchID
        End Get
        Set(ByVal value As Long)
            _BranchID = value
        End Set
    End Property

    Public Property DepartmentID() As Long
        Get
            Return _DepartmentID
        End Get
        Set(ByVal value As Long)
            _DepartmentID = value
        End Set
    End Property

    Public Property ExtensionNo() As String
        Get
            Return _ExtensionNo
        End Get
        Set(ByVal value As String)
            _ExtensionNo = value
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

    Public Property ContactPersonID1() As String
        Get
            Return _ContactPersonID1
        End Get
        Set(ByVal value As String)
            _ContactPersonID1 = value
        End Set
    End Property

    Public Property ContactPersonID2() As String
        Get
            Return _ContactPersonID2
        End Get
        Set(ByVal value As String)
            _ContactPersonID2 = value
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
            data.Add(BranchID)
            data.Add(DepartmentID)
            data.Add(ContactPersonID1)
            data.Add(ContactPersonID2)
            data.Add(ExtensionNo)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(Email)
            data.Add(URL)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = departmentDetailDO.InsertRecord(data)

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
            data.Add(DepartmentDetailID)
            data.Add(BranchID)
            data.Add(DepartmentID)
            data.Add(ContactPersonID1)
            data.Add(ContactPersonID2)
            data.Add(ExtensionNo)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(Email)
            data.Add(URL)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = departmentDetailDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectDepartmentRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = departmentDetailDO.SelectDepartmentRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBranchRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = departmentDetailDO.SelectBranchRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectContactPersonRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = departmentDetailDO.SelectContactPersonRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = departmentDetailDO.SelectAllRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function
#End Region
End Class

