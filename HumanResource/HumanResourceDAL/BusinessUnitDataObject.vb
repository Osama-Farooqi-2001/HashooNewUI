
Imports System.Data.SqlClient
Imports Modules.Common
Public Class BusinessUnitDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Business_Unit_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = data(1)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(4)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Business_Unit_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Business_Unit_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = data(2)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(5)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Business_Unit_MASTER_Update", objCommand)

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
            tempDataTable = objDataBase.GetTableByQuery("select Business_Unit_ID,Business_Unit_Name,SBUM.Company_ID,SCM.Company_Name,(CASE WHEN SBUM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Business_Unit_Master SBUM,Setup_Company_Master SCM Where SCM.Company_ID=SBUM.Company_ID order by 2")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectCompanyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Company_ID,Company_Name from Setup_Company_Master where IsActive=1 order by Company_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
#End Region
End Class
