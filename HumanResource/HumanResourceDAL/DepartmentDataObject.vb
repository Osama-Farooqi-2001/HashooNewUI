Imports System.Data.SqlClient
Imports Modules.Common


Public Class DepartmentDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Department_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_DEPARTMENT_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Department_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("SP_Setup_Department_Master_Update", objCommand)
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
            tempDataTable = objDataBase.GetTableByQuery("select Department_ID,Name 'Department_Name',(Case When SDM.Business_Unit_ID Is Null Then 1 Else SDM.Business_Unit_ID End) 'Business_Unit_ID',SBUM.Business_Unit_Name,COA_ID,(CASE WHEN SDM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Department_Master SDM LEFT OUTER JOIN Setup_Business_Unit_Master SBUM ON SDM.Business_Unit_ID=SBUM.Business_Unit_ID order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBusinessUnitRecord() As DataTable
        Try

            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Business_Unit_ID,Business_Unit_Name from Setup_Business_Unit_Master where IsActive=1 order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class
