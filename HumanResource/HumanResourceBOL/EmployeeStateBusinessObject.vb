Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common

Public Class EmployeeStateBusinessObject
#Region "Declaration"

    Private _EmployeeStateID As Long
    Private _EmployeeID As Long
    Private _JoiningDate As Date
    Private _LeavingDate As String
    Private _LeavingState As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private employeeStateDO As New EmployeeStateDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property EmployeeStateID() As Long
        Get
            Return _EmployeeStateID
        End Get
        Set(ByVal value As Long)
            _EmployeeStateID = value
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

    Public Property LeavingState() As Long
        Get
            Return _LeavingState
        End Get
        Set(ByVal value As Long)
            _LeavingState = value
        End Set
    End Property

    Public Property JoiningDate() As Date
        Get
            Return _JoiningDate
        End Get
        Set(ByVal value As Date)
            _JoiningDate = value
        End Set
    End Property

    Public Property LeavingDate() As String
        Get
            Return _LeavingDate
        End Get
        Set(ByVal value As String)
            _LeavingDate = value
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
            data.Add(LeavingState)
            data.Add(JoiningDate)
            data.Add(LeavingDate)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = employeeStateDO.InsertRecord(data)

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
            data.Add(EmployeeStateID)
            data.Add(EmployeeID)
            data.Add(LeavingState)
            data.Add(JoiningDate)
            data.Add(LeavingDate)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = employeeStateDO.UpdateRecord(data)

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
            tempDataTable = employeeStateDO.SelectEmployeeRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectLeavingStateRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = employeeStateDO.SelectLeavingStateRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try

            tempDataTable = employeeStateDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartUpData() As Result
        Return employeeStateDO.GetStartUpData()
    End Function

    Public Function GetEmployeeStateReportList(ByVal _EmpID As String, ByVal _EmpName As String, ByVal _UserID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _EmpStatus As String, ByVal _EmpLevel As String, ByVal _Supervisor As String, ByVal _IsActive As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _StayPeriod As String) As Result
        Return employeeStateDO.GetEmployeeStateReportList(_EmpID, _EmpName, _UserID, _DepartmentID, _BranchID, _EmpStatus, _EmpLevel, _Supervisor, _IsActive, _FromDate, _ToDate, _StayPeriod)
    End Function

#End Region
End Class
