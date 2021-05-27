Imports Comstar.Modules.Common
Imports System.Data.SqlClient

Public Class SubTaxTypeDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Tax_Type_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Sub_Tax_Type_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(4)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_SUB_TAX_TYPE_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Sub_Tax_Type_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Tax_Type_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Sub_Tax_Type_Name", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_SUB_TAX_TYPE_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = objDataBase.GetTableByQuery("SELECT SSTTM.SUB_TAX_TYPE_ID,STTM.TAX_TYPE_ID,STTM.Tax_Type_Name,SSTTM.SUB_TAX_TYPE_NAME,(CASE WHEN SSTTM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' FROM SETUP_SUB_TAX_TYPE_MASTER SSTTM,SETUP_TAX_TYPE_MASTER STTM Where STTM.Tax_Type_ID=SSTTM.Tax_Type_ID order by SSTTM.SUB_TAX_TYPE_NAME")
        Return tempDataTable
    End Function
#End Region
End Class

