Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common

Public Class EmployeeCompanyBusinessObject

#Region "Declaration"

    Private _EmployeeCompanyID As Long
    Private _EmployeeID As Long
    Private _Designation As String
    Private _RootEmployeeID As Long
    Private _DepartmentDetailID As Long
    Private _GroupLevel As String
    Private _EmploymentStatusID As Long
    Private _Shift As String
    Private _EffectiveDate As Date
    Private _GrossSalaryAmount As Double

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private employeeCompanyDO As New EmployeeCompanyDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property EmployeeCompanyID() As Long
        Get
            Return _EmployeeCompanyID
        End Get
        Set(ByVal value As Long)
            _EmployeeCompanyID = value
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

    Public Property RootEmployeeID() As Long
        Get
            Return _RootEmployeeID
        End Get
        Set(ByVal value As Long)
            _RootEmployeeID = value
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

    Public Property DepartmentDetailID() As Long
        Get
            Return _DepartmentDetailID
        End Get
        Set(ByVal value As Long)
            _DepartmentDetailID = value
        End Set
    End Property

    Public Property GroupLevel() As String
        Get
            Return _GroupLevel
        End Get
        Set(ByVal value As String)
            _GroupLevel = value
        End Set
    End Property

    Public Property EmploymentStatusID() As Long
        Get
            Return _EmploymentStatusID
        End Get
        Set(ByVal value As Long)
            _EmploymentStatusID = value
        End Set
    End Property

    Public Property EffectiveDate() As Date
        Get
            Return _EffectiveDate
        End Get
        Set(ByVal value As Date)
            _EffectiveDate = value
        End Set
    End Property

    Public Property Shift() As String
        Get
            Return _Shift
        End Get
        Set(ByVal value As String)
            _Shift = value
        End Set
    End Property

    Public Property GrossSalaryAmount() As Double
        Get
            Return _GrossSalaryAmount
        End Get
        Set(ByVal value As Double)
            _GrossSalaryAmount = value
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
            data.Add(RootEmployeeID)
            data.Add(Designation)
            data.Add(DepartmentDetailID)
            data.Add(GroupLevel)
            data.Add(EmploymentStatusID)
            data.Add(EffectiveDate)
            data.Add(Shift)
            data.Add(GrossSalaryAmount)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = employeeCompanyDO.InsertRecord(data)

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
            data.Add(EmployeeCompanyID)
            data.Add(EmployeeID)
            data.Add(RootEmployeeID)
            data.Add(Designation)
            data.Add(DepartmentDetailID)
            data.Add(GroupLevel)
            data.Add(EmploymentStatusID)
            data.Add(EffectiveDate)
            data.Add(Shift)
            data.Add(GrossSalaryAmount)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = employeeCompanyDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = employeeCompanyDO.SelectEmployeeRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectDepartmentRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = employeeCompanyDO.SelectDepartmentRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmploymentLevelRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = employeeCompanyDO.SelectEmploymentLevelRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmploymentStatusRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = employeeCompanyDO.SelectEmploymentStatusRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try

            tempDataTable = employeeCompanyDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class

