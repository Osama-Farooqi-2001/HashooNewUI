Imports System.Data.SqlClient
Imports Comstar.Modules.Common


Public Class ItemDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(1)

            _RetVal = objDataBase.UpdateBySpParameters("SP_Setup_Item_Master_Update", objCommand)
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
                tempDataTable = objDataBase.GetTableByQuery("select Item_ID,Name 'Item_Name',COA_ID from INVENTORY_Setup_Item_Master " & _strFilter & " order by 2")
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectItemRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Item_ID,Name 'Item_Name' from INVENTORY_Setup_Item_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

