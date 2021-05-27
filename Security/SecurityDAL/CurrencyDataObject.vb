Imports System.Data.SqlClient
Imports Modules.Common

Public Class CurrencyDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Currency_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Symbol", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(2)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CURRENCY_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Currency_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Currency_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Symbol", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(3)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("sp_Setup_CURRENCY_Master_Update", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try

            tempDataTable = objDataBase.GetTableByQuery("SELECT CURRENCY_ID,CURRENCY_NAME,SYMBOL,SCUM.COUNTRY_ID,SCOM.Country_Name,(CASE WHEN SCUM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive', SCUM.Created_By_ID, SCUM.Created_Date, SCUM.Modified_By_ID, SCUM.Modified_Date FROM SETUP_CURRENCY_MASTER SCUM,Setup_Country_Master SCOM Where SCUM.Country_ID=SCOM.Country_ID Order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Country_ID,Country_Name from Setup_Country_Master where IsActive=1 order by Country_Name")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


#End Region
End Class
