Imports System.Data.SqlClient
Imports Modules.Common
Public Class BankBranchDetailDataObject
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
            objCommand.Parameters.Add("@Account_Holder_Type", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Account_Holder_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Account_Name", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Account_Type", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Currency_ID", SqlDbType.BigInt).Value = data(6)
            objCommand.Parameters.Add("@Minimum_Balance_Required", SqlDbType.BigInt).Value = data(7)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@Account_Status", SqlDbType.VarChar).Value = data(9)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(11)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(12)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BANK_BRANCH_DETAIL_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Bank_Branch_Detail_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Account_Holder_Type", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Account_Holder_ID", SqlDbType.BigInt).Value = data(3)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Account_Name", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Account_Type", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Currency_ID", SqlDbType.BigInt).Value = data(7)
            objCommand.Parameters.Add("@Minimum_Balance_Required", SqlDbType.BigInt).Value = data(8)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Account_Status", SqlDbType.VarChar).Value = data(10)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(12)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(13)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BANK_BRANCH_DETAIL_UPDATE", objCommand)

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

    Public Function SelectCompanyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Company_ID,Company_Name from Setup_Company_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCurrencyRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Currency_ID,Symbol from Setup_Currency_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID,(First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name+'--'+convert(varchar,Employee_ID)) 'Employee_Name' from Setup_Employee_Personal_Master Where IsActive=1 order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _BranchID As String, ByVal _AHType As String, ByVal _AHID As String, ByVal _Active As String) As DataTable
        Dim tempDataTable As DataTable
        Try
            If _BranchID <> "" Then _BranchID = " and SBBD.Bank_Branch_ID = '" & _BranchID & "'"
            If _AHType <> "" Then _AHType = " and SBBD.Account_Holder_Type = '" & _AHType & "'"
            If _AHID <> "" Then _AHID = " and SBBD.Account_Holder_ID = '" & _AHID & "'"
            If _Active <> "" Then _Active = " and SBBD.IsActive = '" & _Active & "'"

            tempDataTable = objDataBase.GetTableByQuery("Select Bank_Branch_Detail_ID,SBBD.Bank_Branch_ID,SBM.Bank_Short_Name,SBBM.Branch_Name,Account_Holder_Type,Account_Holder_ID,Account_Name,Account_No,Account_Type,SBBD.Currency_ID,SCM.Symbol,Minimum_Balance_Required,COA_ID,Account_Status,(CASE WHEN SBBD.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' FROM Setup_Bank_Branch_Detail SBBD,Setup_Bank_Branch_Master SBBM,Setup_Bank_Master SBM,Setup_Currency_Master SCM where SBBD.Bank_Branch_ID=SBBM.Bank_Branch_ID and SBBM.Bank_ID=SBM.Bank_ID and SBBD.Currency_ID=SCM.Currency_ID " & _BranchID & _AHType & _AHID & _Active & " order by 3,4")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

