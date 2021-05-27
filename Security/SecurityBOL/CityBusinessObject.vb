
Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class CityBusinessObject
#Region "Declaration"
    Private _CityID As Long
    Private _CityName As String
    Private _RegionID As Nullable(Of Long)
    Private _CountryID As Long
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private cityDO As New CityDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property CityID() As Long
        Get
            Return _CityID
        End Get
        Set(ByVal value As Long)
            _CityID = value
        End Set
    End Property

    Public Property RegionID() As Nullable(Of Long)
        Get
            Return _RegionID
        End Get
        Set(ByVal value As Nullable(Of Long))
            _RegionID = value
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

    Public Property CityName() As String
        Get
            Return _CityName
        End Get
        Set(ByVal value As String)
            _CityName = value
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
            data.Add(CityName)
            data.Add(RegionID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            data.Add(CountryID)
            _RetVal = cityDO.InsertRecord(data)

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
            data.Add(CityID)
            data.Add(CityName)
            data.Add(RegionID)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)
            data.Add(CountryID)

            _RetVal = cityDO.UpdateRecord(data)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectRegionRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = cityDO.SelectRegionRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = cityDO.SelectCountryRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = cityDO.SelectAllRecord(_strFilter)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function getCity(ByVal _CityName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = cityDO.getCity(_CityName)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


#End Region
End Class


