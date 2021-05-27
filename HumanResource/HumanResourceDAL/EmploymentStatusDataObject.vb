Imports System.Data.SqlClient
Imports Modules.Common


Public Class EmploymentStatusDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employment_Status_Name", SqlDbType.VarChar).Value = data(0)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(2)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(3)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYMENT_STATUS_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Employment_Status_Name", SqlDbType.VarChar).Value = data(1)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(4)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Employment_Status_MASTER_Update", objCommand)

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
            tempDataTable = ObjDataBase.GetTableByQuery("select Employment_Status_ID,Employment_Status_Name,(CASE WHEN IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_EMPLOYMENT_STATUS_Master order by 2")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class

