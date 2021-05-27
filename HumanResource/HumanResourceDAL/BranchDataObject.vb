Imports System.Data.SqlClient
Imports Modules.Common
Public Class BranchDataObject
    Private objDataBase As SqlDataAccessLayer
    

#Region "Procedure"
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub
    Public Function GetStartUpData(ByVal CompanyId As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId
            rst = objDataBase.FillDataSet("SP_SETUP_BRANCH_MASTER_STARTUP_DATA", objCommand)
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
            objCommand.Parameters.Add("@Branch_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = Convert.ToInt64(data(1))
            objCommand.Parameters.Add("@Root_Branch_ID", SqlDbType.BigInt).Value = Convert.ToInt64(data(2))
            objCommand.Parameters.Add("@Branch_Type", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Contact_Person_ID1", SqlDbType.BigInt).Value = Convert.ToInt64(data(4))
            objCommand.Parameters.Add("@Contact_Person_ID2", SqlDbType.BigInt).Value = Convert.ToInt64(data(5))
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = Convert.ToInt64(data(8))
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(17)
            objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = Convert.ToBoolean(data(18))
            objCommand.Parameters.Add("@BranchCode", SqlDbType.VarChar).Value = data(19)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Branch_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Branch_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Company_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Root_Branch_ID", SqlDbType.BigInt).Value = data(3)
            objCommand.Parameters.Add("@Branch_Type", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Contact_Person_ID1", SqlDbType.BigInt).Value = data(5)
            objCommand.Parameters.Add("@Contact_Person_ID2", SqlDbType.BigInt).Value = data(6)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(9)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(18)
            objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = Convert.ToBoolean(data(19))
            objCommand.Parameters.Add("@BranchCode", SqlDbType.VarChar).Value = data(20)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BRANCH_MASTER_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function SelectAllRecord(ByVal CompanySearch As String, ByVal BranchName As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CompanySearch", SqlDbType.VarChar).Value = CompanySearch
            objCommand.Parameters.Add("@BranchName", SqlDbType.VarChar).Value = BranchName
            rst = objDataBase.FillDataSet("SP_SETUP_BRANCH_MASTER_GET_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


#End Region

End Class
