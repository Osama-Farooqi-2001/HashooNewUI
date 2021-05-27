Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common


Public Class ItemDetailBusinessObject
#Region " Declaration "
    Private _ItemDetailID As Long
    Private _ItemID As String
    Private _COAID As String
    Private _COACategory As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private itemDetailDO As New ItemDetailDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

    Public Property ItemDetailID() As Long
        Get
            Return _ItemDetailID
        End Get
        Set(ByVal value As Long)
            _ItemDetailID = value
        End Set
    End Property

    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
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

    Public Property COACategory() As String
        Get
            Return _COACategory
        End Get
        Set(ByVal value As String)
            _COACategory = value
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
            data.Add(ItemID)
            data.Add(COAID)
            data.Add(COACategory)

            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)

            _RetVal = itemDetailDO.InsertRecord(data)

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
            data.Add(ItemDetailID)
            data.Add(ItemID)
            data.Add(COAID)
            data.Add(COACategory)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = itemDetailDO.UpdateRecord(data)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Try
            Dim tempDataTable As New DataTable
       
            tempDataTable = itemDetailDO.SelectAllRecord(_strFilter)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectItemRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = itemDetailDO.SelectItemRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

