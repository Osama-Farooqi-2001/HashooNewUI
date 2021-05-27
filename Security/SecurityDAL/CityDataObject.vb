Imports System.Data.SqlClient
Imports Modules.Common

Public Class CityDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@City_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Region_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(4)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(5)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CITY_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@City_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Region_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)
            objCommand.Parameters.Add("@Country_ID", SqlDbType.BigInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("sp_Setup_City_Master_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectRegionRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Region_ID,Region_Name from Setup_Region_Master where IsActive=1 order by Region_Name")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Country_ID,Country_Name from SETUP_COUNTRY_MASTER where IsActive=1 order by Country_Name")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            '  If _strFilter.Trim.Length > 0 Then
            _strFilter = " Where SCM.City_Name Like '" & _strFilter & "%'"
            tempDataTable = objDataBase.GetTableByQuery("select SCM.City_ID, SCM.City_Name, SCM.Region_ID AS 'Region_ID', SRM.Region_Name, SCOM.Country_ID,SCOM.Country_Name,(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) AS 'IsActive' FROM setup_city_master SCM LEFT OUTER JOIN SETUP_REGION_MASTER SRM ON SCM.Region_ID = SRM.Region_ID LEFT OUTER JOIN SETUP_COUNTRY_MASTER SCOM ON SCM.Country_ID  = SCOM.Country_ID " & _strFilter & " order by SCM.City_Name")
            '   End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function



    Public Function getCity(ByVal _CityName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            ' If _strFilter.Trim.Length > 0 Then
            ' _CityName = " Where City_Name Like '" & _CityName & "'"
            tempDataTable = objDataBase.GetTableByQuery("select City_Name FROM setup_city_master where lower(City_Name) = '" & _CityName.ToLower() & "'")
            '   End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class
