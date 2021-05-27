Imports Modules.Common
Imports System.Data.SqlClient

Public Class CompanyDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = Company_Name
            rst = objDataBase.FillDataSet("SP_COMPANY_PROFILE_GET", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@NT_No", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Trade_Mark", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Company_Type", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Company_Nature", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Registration_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@Registration_No", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Company_Logo", SqlDbType.VarChar).Value = ""
            objCommand.Parameters.Add("@Other_Information", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Registered_Address", SqlDbType.VarChar).Value = data(10)
            '-----
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(12)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(13)
            '=======
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_COMPANY_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Company_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@NT_No", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Trade_Mark", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Company_Type", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Company_Nature", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Registration_Date", SqlDbType.DateTime).Value = data(7)
            objCommand.Parameters.Add("@Registration_No", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@Company_Logo", SqlDbType.VarChar).Value = ""
            objCommand.Parameters.Add("@Other_Information", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Registered_Address", SqlDbType.VarChar).Value = data(11)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(13)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(14)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_COMPANY_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Try
            Dim tempDataTable As DataTable
            tempDataTable = objDataBase.GetTableByQuery("SELECT COMPANY_ID,COMPANY_NAME,SALES_TAX_NO,NT_NO,TRADE_MARK,COMPANY_TYPE,Company_NATURE,convert(varchar,Registration_Date,103) 'Registration_Date',REGISTRATION_NO,OTHER_Information,URL,REGISTERED_ADDRESS,(CASE WHEN IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' FROM SETUP_COMPANY_MASTER order by 1")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class
