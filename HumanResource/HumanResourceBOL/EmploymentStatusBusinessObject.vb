Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common


Public Class EmploymentStatusBusinessObject
#Region "Declaration"
    Private _EmploymentStatusID As Long
    Private _EmploymentStatusName As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte
    Dim employmentStatusDO As New EmploymentStatusDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

    Public Property EmploymentStatusID() As Long
        Get
            Return _EmploymentStatusID
        End Get
        Set(ByVal value As Long)
            _EmploymentStatusID = value
        End Set
    End Property

    Public Property EmploymentStatusName() As String
        Get
            Return _EmploymentStatusName
        End Get
        Set(ByVal value As String)
            _EmploymentStatusName = value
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
            data.Add(EmploymentStatusName)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = employmentStatusDO.InsertRecord(data)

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
            data.Add(EmploymentStatusID)
            data.Add(EmploymentStatusName)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = employmentStatusDO.UpdateRecord(data)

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
            tempDataTable = employmentStatusDO.SelectAllRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
