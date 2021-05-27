
Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common

Public Class EmployeePersonalBusinessObject

#Region "Declaration"

    Private _EmployeeID As Long
    Private _CityId As Long
    Private _FirstName As String
    Private _MiddleName As String
    Private _LastName As String
    Private _FatherName As String
    Private _DOB As Date
    Private _Address1 As String
    Private _Address2 As String
    Private _IDMark As String
    Private _CNICNo As String
    Private _PassportNo As String
    Private _Gender As String
    Private _Religion As String
    Private _Disability As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _Qualification As String
    Private _NTNNo As String
    Private _EOBINo As String
    Private _Email As String
    Private _PostalCode As String
    Private _COAID As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private employeePersoanlDO As New EmployeePersonalDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property EmployeeID() As Long
        Get
            Return _EmployeeID
        End Get
        Set(ByVal value As Long)
            _EmployeeID = value
        End Set
    End Property

    Public Property CityID() As Long
        Get
            Return _CityId
        End Get
        Set(ByVal value As Long)
            _CityId = value
        End Set
    End Property

    Public Property FirstName() As String
        Get
            Return _FirstName
        End Get
        Set(ByVal value As String)
            _FirstName = value
        End Set
    End Property

    Public Property MiddleName() As String
        Get
            Return _MiddleName
        End Get
        Set(ByVal value As String)
            _MiddleName = value
        End Set
    End Property

    Public Property LastName() As String
        Get
            Return _LastName
        End Get
        Set(ByVal value As String)
            _LastName = value
        End Set
    End Property

    Public Property FatherName() As String
        Get
            Return _FatherName
        End Get
        Set(ByVal value As String)
            _FatherName = value
        End Set
    End Property

    Public Property DOB() As Date
        Get
            Return _DOB
        End Get
        Set(ByVal value As Date)
            _DOB = value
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

    Public Property IDMark() As String
        Get
            Return _IDMark
        End Get
        Set(ByVal value As String)
            _IDMark = value
        End Set
    End Property

    Public Property CNICNo() As String
        Get
            Return _CNICNo
        End Get
        Set(ByVal value As String)
            _CNICNo = value
        End Set
    End Property

    Public Property PassportNo() As String
        Get
            Return _PassportNo
        End Get
        Set(ByVal value As String)
            _PassportNo = value
        End Set
    End Property

    Public Property Gender() As String
        Get
            Return _Gender
        End Get
        Set(ByVal value As String)
            _Gender = value
        End Set
    End Property

    Public Property Religion() As String
        Get
            Return _Religion
        End Get
        Set(ByVal value As String)
            _Religion = value
        End Set
    End Property

    Public Property Disability() As String
        Get
            Return _Disability
        End Get
        Set(ByVal value As String)
            _Disability = value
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

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property Qualification() As String
        Get
            Return _Qualification
        End Get
        Set(ByVal value As String)
            _Qualification = value
        End Set
    End Property

    Public Property NTNNo() As String
        Get
            Return _NTNNo
        End Get
        Set(ByVal value As String)
            _NTNNo = value
        End Set
    End Property

    Public Property EOBINo() As String
        Get
            Return _EOBINo
        End Get
        Set(ByVal value As String)
            _EOBINo = value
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

    Public Property COAID() As String
        Get
            Return _COAID
        End Get
        Set(ByVal value As String)
            _COAID = value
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
            data.Add(EmployeeID)
            data.Add(CityID)
            data.Add(FirstName)
            data.Add(MiddleName)
            data.Add(LastName)
            data.Add(FatherName)
            data.Add(DOB)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(IDMark)
            data.Add(CNICNo)
            data.Add(PassportNo)
            data.Add(Gender)
            data.Add(Religion)
            data.Add(Disability)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(Email)
            data.Add(PostalCode)
            data.Add(Qualification)
            data.Add(NTNNo)
            data.Add(EOBINo)
            data.Add(COAID)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = employeePersoanlDO.InsertRecord(data)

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
            data.Add(EmployeeID)
            data.Add(CityID)
            data.Add(FirstName)
            data.Add(MiddleName)
            data.Add(LastName)
            data.Add(FatherName)
            data.Add(DOB)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(IDMark)
            data.Add(CNICNo)
            data.Add(PassportNo)
            data.Add(Gender)
            data.Add(Religion)
            data.Add(Disability)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(Email)
            data.Add(PostalCode)
            data.Add(Qualification)
            data.Add(NTNNo)
            data.Add(EOBINo)
            data.Add(COAID)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = employeePersoanlDO.UpdateRecord(data)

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
            tempDataTable = employeePersoanlDO.SelectCityRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try

            tempDataTable = employeePersoanlDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartUpData() As Result
        Return employeePersoanlDO.GetStartUpData()
    End Function

    Public Function GetEmployeeReportList(ByVal _EmpID As String, ByVal _EmpName As String, ByVal _UserID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _EmpStatus As String, ByVal _EmpLevel As String, ByVal _Supervisor As String, ByVal _IsActive As String, ByVal _SalExpression As String, ByVal _Salary As String) As Result
        Return employeePersoanlDO.GetEmployeeReportList(_EmpID, _EmpName, _UserID, _DepartmentID, _BranchID, _EmpStatus, _EmpLevel, _Supervisor, _IsActive, _SalExpression, _Salary)
    End Function

    Public Function GetCOA() As Result
        Return employeePersoanlDO.GetCOA()
    End Function

#End Region
End Class

