Imports System.Data.SqlClient
Imports Modules.Common

Public Class BankBranchDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Bank_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Branch_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Bank_Branch_Code", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Contact_Person3", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(8)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Email1", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Email2", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Email3", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Swift_Code", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(19)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(20)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BANK_BRANCH_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Bank_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Branch_Name", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Bank_Branch_Code", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Contact_Person3", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(9)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Email1", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Email2", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Email3", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Swift_Code", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(20)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(21)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BANK_BRANCH_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select City_ID,City_Name from Setup_City_Master Where IsActive=1 order by City_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Bank_ID,Bank_Name from Setup_Bank_Master where IsActive=1 order by Bank_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            
            tempDataTable = objDataBase.GetTableByQuery("select Bank_Branch_ID,SBM.Bank_ID,SBM.Bank_Short_Name,Branch_Name,Bank_Branch_Code,Swift_Code,Contact_Person1,Contact_Person2,Contact_Person3,Address1,Address2,SBBM.City_ID,SCM.City_Name,Postal_Code,Phone_No,Mobile_No,Fax_No,Email1,Email2,Email3,URL,(CASE WHEN SBBM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Bank_Master SBM,Setup_Bank_Branch_Master SBBM, Setup_City_Master SCM where SBM.Bank_ID=SBBM.Bank_ID and SBBM.City_ID=SCM.City_ID " & _strFilter & " order by Branch_Name")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
#End Region
End Class
