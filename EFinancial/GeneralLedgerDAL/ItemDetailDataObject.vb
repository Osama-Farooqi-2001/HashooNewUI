Imports Comstar.Modules.Common
Imports System.Data.SqlClient


Public Class ItemDetailDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@COA_Category", SqlDbType.VarChar).Value = data(2)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_ITEM_DETAIL_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_Detail_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@COA_Category", SqlDbType.VarChar).Value = data(3)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("SP_Setup_Item_Detail_Update", objCommand)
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
                _strFilter = " And SIM.Name Like '" & _strFilter & "%'"
                tempDataTable = objDataBase.GetTableByQuery("select SID.Item_Detail_ID, SID.Item_ID,SIM.Name 'Item_Name',SID.COA_ID,COAM.COA_Name,SID.COA_Category,(CASE WHEN SID.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Item_Detail SID, INVENTORY_Setup_Item_Master SIM ,CHART_OF_ACCOUNT_MASTER COAM where COAM.COA_ID=SID.COA_ID and SIM.Item_ID=SID.Item_ID " & _strFilter & " order by 3")
            Else
                tempDataTable = objDataBase.GetTableByQuery("select SID.Item_Detail_ID, SID.Item_ID,SIM.Name 'Item_Name',SID.COA_ID,COAM.COA_Name,SID.COA_Category,(CASE WHEN SID.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Item_Detail SID, INVENTORY_Setup_Item_Master SIM,CHART_OF_ACCOUNT_MASTER COAM where COAM.COA_ID=SID.COA_ID and SIM.Item_ID=SID.Item_ID order by 3")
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

