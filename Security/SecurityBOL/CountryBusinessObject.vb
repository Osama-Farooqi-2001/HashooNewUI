Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class CountryBusinessObject
#Region " Declaration "
    'Variables
    '----------------------------------------------------------------
    Private _CountryID As Long
    Private _CountryName As String
    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Dim countryDO As New CountryDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"
    'Properties
    '----------------------------------------------------------------
    Public Property CountryID() As Long
        Get
            Return _CountryID
        End Get
        Set(ByVal value As Long)
            _CountryID = value
        End Set
    End Property

    Public Property CountryName() As String
        Get
            Return _CountryName
        End Get
        Set(ByVal value As String)
            _CountryName = value
        End Set
    End Property

    '------------------------Same in All setups---------------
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
            data.Add(CountryName)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            _RetVal = countryDO.InsertRecord(data)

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

            data.Add(CountryID)
            data.Add(CountryName)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = countryDO.UpdateRecord(data)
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
            tempDataTable = countryDO.SelectAllRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    Public Function getCountry(ByVal _Name As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = countryDO.getCountry(_Name)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class

