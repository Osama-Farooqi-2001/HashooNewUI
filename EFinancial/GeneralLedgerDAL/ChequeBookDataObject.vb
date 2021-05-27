Imports System.Data.SqlClient

Imports Modules.Common
Public Class ChequeBookDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function InsertChequeNo(ByVal chequeBookID As Long, ByVal ChequeNo As String) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Cheque_Book_ID", SqlDbType.BigInt).Value = chequeBookID
            objCommand.Parameters.Add("@Cheque_No", SqlDbType.VarChar).Value = ChequeNo

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CHEQUE_BOOK_DETAIL_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Cheque_Book_No_From", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Cheque_Book_No_To", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Cheque_Book_Issue_Date", SqlDbType.DateTime).Value = data(4)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CHEQUE_BOOK_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Cheque_Book_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Bank_Branch_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Account_No", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Cheque_Book_No_From", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Cheque_Book_No_To", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Cheque_Book_Issue_Date", SqlDbType.DateTime).Value = data(5)

            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(7)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(8)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CHEQUE_BOOK_MASTER_UPDATE", objCommand)
            Dim _ReturnValue() As String = _RetVal.Split(";")
            If _ReturnValue(0) = "101" Then
                Return "0; Can Not Change Cheque No From. Cheque #s Already Generated "
            Else
                Return _RetVal
            End If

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
    Public Function SelectChequeBookNosRange(ByVal paramValues) As Result
        Dim objCommand As New SqlCommand
        Dim rst As New Result
        Try

            Dim param As New ArrayList
            param.Add("Account_No")
            param.Add("StartChequeNo")
            param.Add("MiddleChequeNo")
            param.Add("EndChequeNo")


            rst = objDataBase.FillDataSet("SP_SETUP_CHEQUE_BOOK_DETAIL_CHECK_RANGE", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.ToString()
        Finally
            objCommand = Nothing
        End Try
        Return rst

    End Function
    Public Function SelectChequeBookNos(ByVal chequeBookID As Long) As Result
        Dim objCommand As New SqlCommand
        Dim rst As New Result
        Try
            objCommand.Parameters.Add("@Cheque_Book_ID", SqlDbType.BigInt).Value = chequeBookID
            Dim param As New ArrayList
            param.Add("Cheque_Book_ID")
            Dim paramValues As New ArrayList
            paramValues.Add(chequeBookID)
            
            rst = objDataBase.FillDataSet("SP_SETUP_CHEQUE_BOOK_DETAIL_GET", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.ToString()
        Finally
            objCommand = Nothing
        End Try
        Return rst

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

    Public Function SelectAllRecord(ByVal _BankBranchID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableByQuery("select Cheque_Book_ID,SCBM.Bank_Branch_ID,SBM.Bank_Short_Name,SBBM.Branch_Name,Account_No,Cheque_Book_No_From,Cheque_Book_No_To,convert(varchar,Cheque_Book_Issue_Date,103) 'Cheque_Book_Issue_Date',(CASE WHEN SCBM.IsActive =1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Cheque_Book_Master SCBM,Setup_Bank_Master SBM, Setup_Bank_Branch_Master SBBM where SCBM.Bank_Branch_ID=SBBM.Bank_Branch_ID and SBBM.Bank_ID=SBM.Bank_ID and SCBM.Bank_Branch_ID=" & _BankBranchID & " order by Account_No")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

