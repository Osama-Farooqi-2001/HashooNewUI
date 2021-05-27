Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common


Public Class EmploymentLevelBusinessObject

#Region "Declaration"
    Private _EmploymentLevelID As Long
    Private _EmploymentLevelName As String
    Private _GroupLevel As String
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte
    Dim employmentLevelDO As New EmploymentLevelDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

    Public Property EmploymentLevelID() As Long
        Get
            Return _EmploymentLevelID
        End Get
        Set(ByVal value As Long)
            _EmploymentLevelID = value
        End Set
    End Property

    Public Property EmploymentLevelName() As String
        Get
            Return _EmploymentLevelName
        End Get
        Set(ByVal value As String)
            _EmploymentLevelName = value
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
            data.Add(EmploymentLevelID)
            data.Add(EmploymentLevelName)
            data.Add(GroupLevel)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = employmentLevelDO.InsertRecord(data)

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
            data.Add(EmploymentLevelID)
            data.Add(EmploymentLevelName)
            data.Add(GroupLevel)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = employmentLevelDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = employmentLevelDO.SelectAllRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class

