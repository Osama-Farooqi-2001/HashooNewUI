Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class SubTaxTypeBusinessObject

#Region "Declaration"

    Private _SubTaxTypeID As Long
    Private _TaxTypeID As Long
    Private _SubTaxTypeName As String

    Private _IsActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim subTaxTypeDO As New SubTaxTypeDataObject(Connections.GENERAL_LEDGER)

#End Region

#Region "Properties"

    Public Property SubTaxTypeID() As Long
        Get
            Return _SubTaxTypeID
        End Get
        Set(ByVal value As Long)
            _SubTaxTypeID = value
        End Set
    End Property

    Public Property TaxTypeID() As Long
        Get
            Return _TaxTypeID
        End Get
        Set(ByVal value As Long)
            _TaxTypeID = value
        End Set
    End Property

    Public Property SubTaxTypeName() As String
        Get
            Return _SubTaxTypeName
        End Get
        Set(ByVal value As String)
            _SubTaxTypeName = value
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

        data.Add(TaxTypeID)
        data.Add(SubTaxTypeName)
        data.Add(CreatedByID)
        data.Add(CreatedDate)
        data.Add(IsActive)
        _RetVal = subTaxTypeDO.InsertRecord(data)

        Return _RetVal

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        data.Add(SubTaxTypeID)
        data.Add(TaxTypeID)
        data.Add(SubTaxTypeName)
        data.Add(ModifiedByID)
        data.Add(ModifiedDate)
        data.Add(IsActive)

        _RetVal = subTaxTypeDO.UpdateRecord(data)
        Return _RetVal

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = subTaxTypeDO.SelectAllRecord()
        Return tempDataTable
    End Function
#End Region

End Class

