Imports Modules.Common
Imports System.Data.SqlClient


Public Class EmploymentLevelDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employment_Level_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Employment_Level_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYMENT_LEVEL_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Employment_Level_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Employment_Level_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYMENT_LEVEL_MASTER_UPDATE", objCommand)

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
            tempDataTable = objDataBase.GetTableByQuery("select Employment_Level_ID,Employment_Level_Name,Group_Level,(CASE WHEN IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Employment_Level_Master order by 3")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class
