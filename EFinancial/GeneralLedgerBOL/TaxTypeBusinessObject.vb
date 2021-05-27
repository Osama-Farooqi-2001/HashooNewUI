Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common


Public Class TaxTypeBusinessObject

#Region "Declaration"
    Private _TaxTypeID As Long
    Private _TaxTypeName As String
    Private _isActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim taxTypeDO As New TaxTypeDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Properties"

    Public Property TaxTypeID() As Long
        Get
            Return _TaxTypeID
        End Get
        Set(ByVal value As Long)
            _TaxTypeID = value
        End Set
    End Property

    Public Property TaxTypeName() As String
        Get
            Return _TaxTypeName
        End Get
        Set(ByVal value As String)
            _TaxTypeName = value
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
            Return _isActive
        End Get
        Set(ByVal value As Byte)
            _isActive = value
        End Set
    End Property
#End Region

#Region "Procedures"

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        data.Add(TaxTypeName)
        data.Add(CreatedByID)
        data.Add(CreatedDate)
        data.Add(IsActive)
        _RetVal = taxTypeDO.InsertRecord(data)

        Return _RetVal

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        data.Add(TaxTypeID)
        data.Add(TaxTypeName)
        data.Add(ModifiedByID)
        data.Add(ModifiedDate)
        data.Add(IsActive)

        _RetVal = taxTypeDO.UpDateRecord(data)
        Return _RetVal

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = taxTypeDO.SelectAllRecord()
        Return tempDataTable
    End Function
#End Region
End Class

