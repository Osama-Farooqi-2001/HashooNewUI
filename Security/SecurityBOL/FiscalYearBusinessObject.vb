Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common

Public Class FiscalYearBusinessObject

#Region "Declarations"


    '----------------------Varibles--------------------------------

    'Private _FiscalYearID As Decimal      ( Auto Increment Field )
    Private _StartDate As Date
    Private _EndDate As Date
    Private _Title As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As String
    Private _ModifiedByID As String
    Private _ModifiedDate As String
    Private _IsActive As Byte
    'Private objDataBase As New OracleDataAccessLayer
    Private fiscalYearDO As New FiscalYearDataObject(Connections.SECURITY)
#End Region

#Region "Properties"


    '---------------------------Properties--------------------------------

    Public Property StartDate() As Date
        Get
            Return _StartDate
        End Get
        Set(ByVal value As Date)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate() As Date
        Get
            Return _EndDate
        End Get
        Set(ByVal value As Date)
            _EndDate = value
        End Set
    End Property

    Public Property Title() As String
        Get
            Return _Title
        End Get
        Set(ByVal value As String)
            _Title = value
        End Set
    End Property
    '---------------------------------------------------------------------
    '--------------------------Same in All setups-------------------------
    '---------------------------------------------------------------------
    Public Property CreatedByID() As String
        Get
            Return _CreatedByID
        End Get
        Set(ByVal value As String)
            _CreatedByID = value
        End Set
    End Property

    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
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

#Region "Procedures"

    '---------------------For Updating Record-----------------------
    Public Sub UpdateRecord()
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(StartDate)
        data.Add(EndDate)
        data.Add(Title)
        '------------------------------Same in All Setups------------------------------------
        data.Add(IsActive)
        data.Add(CreatedByID)
        data.Add(CreatedDate)
        'data.Add(ModifiedByID)
        'data.Add(ModifiedDate)

        fiscalYearDO.UpdateRecord(data)

    End Sub
    '---------------------Selecting All Record---------------------
    Public Function SelectAllRecord() As DataTable
        Dim tempTable As New DataTable
        tempTable = fiscalYearDO.SelectAllRecord()
        Return tempTable
    End Function

    Public Function SelectNewFiscalYearRecord() As DataTable
        Dim tempTable As New DataTable
        tempTable = fiscalYearDO.SelectNewFiscalYearRecord()
        Return tempTable
    End Function

    'Public Sub UpdateByTable(ByVal dTable As DataTable)
    '    fiscalYearDO.UpdateByTable(dTable)
    'End Sub
#End Region
End Class

