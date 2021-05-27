
Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class RegionBusinessObject
#Region " Declaration "
    '-------Variables--------------
    Private _RegionID As Long
    Private _RegionName As String
    Private _CountryID As Long
    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte
    Private _RegionCode As String

    Private regionDO As New RegionDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"
    '-------Properteis-------------
    Public Property RegionID() As Long
        Get
            Return _RegionID
        End Get
        Set(ByVal value As Long)
            _RegionID = value
        End Set
    End Property

    Public Property RegionName() As String
        Get
            Return _RegionName
        End Get
        Set(ByVal value As String)
            _RegionName = value
        End Set
    End Property

    Public Property CountryID() As Long
        Get
            Return _CountryID
        End Get
        Set(ByVal value As Long)
            _CountryID = value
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

    Public Property RegionCode() As String
        Get
            Return _RegionCode
        End Get
        Set(ByVal value As String)
            _RegionCode = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(RegionName)
            data.Add(CountryID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            data.Add(RegionCode)
            _RetVal = regionDO.InsertRecord(data)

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
            data.Add(RegionID)
            data.Add(RegionName)
            data.Add(CountryID)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)
            data.Add(RegionCode)

            _RetVal = regionDO.UpdateRecord(data)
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
            tempDataTable = regionDO.SelectAllRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try

            Dim tempDataTable As New DataTable
            tempDataTable = regionDO.SelectCountryRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function Getregion(ByVal _region As String) As DataTable
        Try

            Dim tempDataTable As New DataTable
            tempDataTable = regionDO.Getregion(_region)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


#End Region
End Class
