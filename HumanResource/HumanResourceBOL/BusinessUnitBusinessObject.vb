Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common
'Imports HumanResource.HumanResourceDAL

Public Class BusinessUnitBusinessObject
#Region "Declaration"
    Private _BusinessUnitID As Long
    Private _CompanyID As Long
    Private _BusinessUnitName As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte
    Dim businessUnitDO As New BusinessUnitDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

    Public Property BusinessUnitID() As Long
        Get
            Return _BusinessUnitID
        End Get
        Set(ByVal value As Long)
            _BusinessUnitID = value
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

    Public Property BusinessUnitName() As String
        Get
            Return _BusinessUnitName
        End Get
        Set(ByVal value As String)
            _BusinessUnitName = value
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
            data.Add(BusinessUnitName)
            data.Add(CompanyID)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = businessUnitDO.InsertRecord(data)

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
            data.Add(BusinessUnitID)
            data.Add(BusinessUnitName)
            data.Add(CompanyID)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = businessUnitDO.UpdateRecord(data)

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
            tempDataTable = businessUnitDO.SelectAllRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectCompanyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = businessUnitDO.SelectCompanyRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
#End Region
End Class

