Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class CurrencyBusinessObject
#Region " Declaration "
    Private _CurrencyID As Long
    Private _CurrencyName As String
    Private _Symbol As String
    Private _CountryID As Long

    Private _IsActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private currencyDO As New CurrencyDataObject(Connections.MASTER_SETUP)

    ' Dim objDAtaBase As New SqlDataAccessLayer("SQLSetupConnectionString")
#End Region

#Region "Property"

    Public Property CurrencyID() As Long
        Get
            Return _CurrencyID
        End Get
        Set(ByVal value As Long)
            _CurrencyID = value
        End Set
    End Property

    Public Property CurrencyName() As String
        Get
            Return _CurrencyName
        End Get
        Set(ByVal value As String)
            _CurrencyName = value
        End Set
    End Property

    Public Property Symbol() As String
        Get
            Return _Symbol
        End Get
        Set(ByVal value As String)
            _Symbol = value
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

#End Region

#Region "Procedure"

    Public Sub New()

    End Sub
    Public Function InsertRecord() As String

        Dim data As New ArrayList

        Try
            data.Add(CurrencyName)
            data.Add(Symbol)
            data.Add(CountryID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            Return currencyDO.InsertRecord(data)
        Catch ex As Exception
            ex.ToString()
            Return ex.ToString
        Finally

        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Try
            data.Add(CurrencyID)
            data.Add(CurrencyName)
            data.Add(Symbol)
            data.Add(CountryID)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            Return currencyDO.UpdateRecord(data)
        Catch ex As Exception
            ex.ToString()
            Return ex.ToString()
        Finally

        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Try
            Return currencyDO.SelectAllRecord()

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            
            Return currencyDO.SelectCountryRecord()

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


#End Region
End Class
