Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class AuthorizedSignatoryDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Amount_Limit", SqlDbType.BigInt).Value = data(3)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_AUTHORIZED_SIGN_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Authorized_Sign_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(3)
            objCommand.Parameters.Add("@Amount_Limit", SqlDbType.BigInt).Value = data(4)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_AUTHORIZED_SIGN_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectBankBranchRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select SBBM.Bank_Branch_ID,(SBM.Bank_Short_Name+' '+SBBM.Branch_Name) 'Branch_Name' from Setup_Bank_Master SBM, Setup_Bank_Branch_Master SBBM where SBM.Bank_ID=SBBM.Bank_ID order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBankAccountRecord(ByVal _BankBranchID As String) As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Account_No,(Account_No+'--'+Account_Name) 'Account_Name' from Setup_Bank_Branch_Detail where Account_Holder_Type='Company' and Bank_Branch_ID=" & _BankBranchID & " order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID,(First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 'Employee_Name' from Setup_Employee_Personal_Master where IsActive=1 order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _BankBranchID As String) As DataTable
        Dim tempTable As New DataTable
        Try
            tempTable = objDataBase.GetTableByQuery("Select Authorized_Sign_ID,SASM.Bank_Branch_ID,SBM.Bank_Short_Name,SBBM.Branch_Name,Account_No,SASM.Employee_ID,(SEPM.First_Name + ' ' + ISNULL(NULLIF (SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name) 'Employee_Name',Amount_Limit,(CASE WHEN SASM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' FROM Setup_Authorized_Sign_Master SASM, Setup_Bank_Master SBM, Setup_Bank_Branch_Master SBBM, Setup_Employee_Personal_Master SEPM where SASM.Bank_Branch_ID=SBBM.Bank_Branch_ID and SBBM.Bank_ID=SBM.Bank_ID and SASM.Employee_ID=SEPM.Employee_ID and SASM.Bank_Branch_ID= " & _BankBranchID & " order by 3,4")
            Return tempTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class

