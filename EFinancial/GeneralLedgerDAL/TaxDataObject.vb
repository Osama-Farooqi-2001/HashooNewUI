Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class TaxDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedures"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Sub_Tax_Type_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Tax_Rate", SqlDbType.Money).Value = data(1)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_TAX_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Tax_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Sub_Tax_Type_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Tax_Rate", SqlDbType.Money).Value = data(2)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_TAX_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable

        tempDataTable = objDataBase.GetTableByQuery("SELECT STM.TAX_ID,SSTTM.SUB_TAX_TYPE_ID,SSTTM.SUB_TAX_TYPE_NAME,STM.TAX_RATE,STM.COA_ID, CONVERT(VARCHAR,STM.EFFECTIVE_DATE,103) as 'Effective_Date',(CASE WHEN STM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' FROM SETUP_TAX_MASTER STM, SETUP_SUB_TAX_TYPE_MASTER SSTTM WHERE STM.SUB_TAX_TYPE_ID=SSTTM.SUB_TAX_TYPE_ID order by SSTTM.SUB_TAX_TYPE_NAME")
        Return tempDataTable

    End Function

#End Region
End Class

