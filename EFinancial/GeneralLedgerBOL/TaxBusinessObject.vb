Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class TaxBusinessObject

#Region "Declaration"

    Private _TaxID As Long
    Private _SubTaxTypeID As Long
    Private _TaxRate As Decimal
    Private _COAID As String
    Private _EffectiveDate As Date

    Private _IsActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim taxDO As New TaxDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Properties"

    Public Property TaxID() As Long
        Get
            Return _TaxID
        End Get
        Set(ByVal value As Long)
            _TaxID = value
        End Set
    End Property

    Public Property SubTaxTypeID() As Long
        Get
            Return _SubTaxTypeID
        End Get
        Set(ByVal value As Long)
            _SubTaxTypeID = value
        End Set
    End Property

    Public Property TaxRate() As Decimal
        Get
            Return _TaxRate
        End Get
        Set(ByVal value As Decimal)
            _TaxRate = value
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

    Public Property EffectiveDate() As Date
        Get
            Return _EffectiveDate
        End Get
        Set(ByVal value As Date)
            _EffectiveDate = value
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

#Region "Procedures"

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        data.Add(SubTaxTypeID)
        data.Add(TaxRate)
        data.Add(COAID)
        data.Add(EffectiveDate)
        data.Add(CreatedByID)
        data.Add(CreatedDate)
        data.Add(IsActive)
        _RetVal = taxDO.InsertRecord(data)

        Return _RetVal

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        data.Add(TaxID)
        data.Add(SubTaxTypeID)
        data.Add(TaxRate)
        data.Add(COAID)
        data.Add(EffectiveDate)
        data.Add(ModifiedByID)
        data.Add(ModifiedDate)
        data.Add(IsActive)

        _RetVal = taxDO.UpdateRecord(data)
        Return _RetVal

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = taxDO.SelectAllRecord()
        Return tempDataTable
    End Function
#End Region
End Class
