Imports Modules.Common
Imports System.Data.SqlClient


Public Class RegionDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Region_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(4)
            objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = data(5)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_REGION_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Region_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Region_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)
            objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("sp_Setup_Region_Master_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Region_ID,Region_Name,SRM.Country_ID,SCM.Country_Name,(CASE WHEN SRM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive',ISNULL(Region_Code,'') 'Region_Code' from Setup_Region_Master SRM, Setup_Country_Master SCM where SRM.Country_ID=SCM.Country_ID order by Region_Name")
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

    Public Function Getregion(ByVal _region As String) As DataTable
        Try

            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Region_Name from SETUP_REGION_MASTER where lower(Region_Name) = '" + _region + "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function



#End Region
End Class

