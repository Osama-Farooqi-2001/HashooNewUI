Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common


Public Class DepartmentBusinessObject
#Region " Declaration "
    Private _DepartmentID As Long
    Private _BusinessUnitID As Long
    Private _DepartmentName As String
    Private _COAID As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private departmentDO As New DepartmentDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

    Public Property DepartmentID() As Long
        Get
            Return _DepartmentID
        End Get
        Set(ByVal value As Long)
            _DepartmentID = value
        End Set
    End Property

    Public Property BusinessUnitID() As Long
        Get
            Return _BusinessUnitID
        End Get
        Set(ByVal value As Long)
            _BusinessUnitID = value
        End Set
    End Property

    Public Property DepartmentName() As String
        Get
            Return _DepartmentName
        End Get
        Set(ByVal value As String)
            _DepartmentName = value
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
            data.Add(DepartmentName)
            data.Add(BusinessUnitID)
            data.Add(COAID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            _RetVal = departmentDO.InsertRecord(data)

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
            Data.Add(DepartmentID)
            data.Add(DepartmentName)
            data.Add(BusinessUnitID)
            data.Add(COAID)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = departmentDO.UpdateRecord(data)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = departmentDO.SelectAllRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBusinessUnitRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = departmentDO.SelectBusinessUnitRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class
