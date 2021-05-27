Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common


Public Class ItemBusinessObject
#Region " Declaration "
    Private _ItemID As String
    Private _COAID As String

    Private itemDO As New ItemDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"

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

#End Region

#Region "Procedure"

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(ItemID)
            data.Add(COAID)

            _RetVal = itemDO.UpdateRecord(data)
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
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " Where Name Like '" & _strFilter & "%'"
                tempDataTable = itemDO.SelectAllRecord(_strFilter)
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectItemRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = itemDO.SelectItemRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

