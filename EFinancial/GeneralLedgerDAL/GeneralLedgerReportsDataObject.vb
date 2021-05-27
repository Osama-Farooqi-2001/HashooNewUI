Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class GeneralLedgerReportsDataObject
    Private objDataBase As SqlDataAccessLayer

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetFiscalYears() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[SP_FINANCIAL_YEAR_MASTER_GET]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetGLEmployeeCOACode(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_EMPLOYEE_COA_CODE_GET]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GetCompanyName() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            'objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_Get_Company_Name", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetCOSSNotesReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal noteLevel As Integer, ByVal reportType As Integer, ByVal COESPercentage As Double) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        objCommand.CommandTimeout = 600
        Try
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = DBNull.Value
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
            objCommand.Parameters.Add("@Report_Date", SqlDbType.DateTime).Value = currentEndDate
            objCommand.Parameters.Add("@Previous_Financial_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
            objCommand.Parameters.Add("@Previous_Report_Date", SqlDbType.DateTime).Value = previousEndDate
            objCommand.Parameters.Add("@NoteLevel", SqlDbType.Int).Value = noteLevel
            objCommand.Parameters.Add("@Report_type", SqlDbType.Int).Value = reportType
            objCommand.Parameters.Add("@COES_Percentage", SqlDbType.Money).Value = COESPercentage

            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_NOTES_REPORTS_COS_Printed]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAccountsNotLinkedReport(ByVal startDate As String, ByVal endDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.CommandTimeout = 600
            objCommand.Parameters.Add("@AStart_Date", SqlDbType.DateTime).Value = IIf(startDate = "", DBNull.Value, startDate)
            objCommand.Parameters.Add("@AEnd_Date", SqlDbType.DateTime).Value = IIf(endDate = "", DBNull.Value, endDate)
            rst = objDataBase.FillDataSet("[SP_CHART_OF_ACCOUNT_MASTER_GET_ACCOUNTS_NOT_LINKED]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetNotesReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal noteLevel As Integer, ByVal reportType As Integer, ByVal SIHPercentage As Double) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
            objCommand.Parameters.Add("@Report_Date", SqlDbType.DateTime).Value = currentEndDate
            objCommand.Parameters.Add("@Previous_Financial_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
            objCommand.Parameters.Add("@Previous_Report_Date", SqlDbType.DateTime).Value = previousEndDate
            objCommand.Parameters.Add("@NoteLevel", SqlDbType.Int).Value = noteLevel
            objCommand.Parameters.Add("@Report_type", SqlDbType.Int).Value = reportType
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = DBNull.Value
            objCommand.Parameters.Add("@StockIH_Percentage", SqlDbType.Money).Value = SIHPercentage

            objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_NOTES_REPORTS_Printed]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetOperatingFixedAssetReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Current_Financial_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
            objCommand.Parameters.Add("@Current_Report_Date", SqlDbType.DateTime).Value = currentEndDate
            objCommand.Parameters.Add("@Previous_Financial_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
            objCommand.Parameters.Add("@Previous_Report_Date", SqlDbType.DateTime).Value = previousEndDate
            objCommand.Parameters.Add("@IS_Previous_Year", SqlDbType.Bit).Value = isPreviousYear
            objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_OPERATING_FIXED_ASSET_REPORT]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetBalanceSheet(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Current_Fiscal_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
    '        objCommand.Parameters.Add("@Current_End_Date", SqlDbType.DateTime).Value = currentEndDate
    '        objCommand.Parameters.Add("@Previous_Fiscal_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
    '        objCommand.Parameters.Add("@Previous_End_Date", SqlDbType.DateTime).Value = previousEndDate
    '        objCommand.Parameters.Add("@IS_Previous_Year", SqlDbType.Bit).Value = isPreviousYear
    '        objCommand.CommandTimeout = 1200
    '        rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_GET_BALANCE_SHEET", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function GetBalanceSheet(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Current_Fiscal_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
            objCommand.Parameters.Add("@Current_End_Date", SqlDbType.DateTime).Value = currentEndDate
            ''objCommand.Parameters.Add("@Previous_Fiscal_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
            ''objCommand.Parameters.Add("@Previous_End_Date", SqlDbType.DateTime).Value = previousEndDate
            ''objCommand.Parameters.Add("@IS_Previous_Year", SqlDbType.Bit).Value = isPreviousYear
            objCommand.CommandTimeout = 1200
            rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_GET_BALANCE_SHEET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function


    Public Function GetPHFProfitLoss(ByVal phfNo As String, ByVal phfPurposeID As Long, ByVal phfPurposeName As String, ByVal phfCustomerID As Long, ByVal phfCustomerName As String, ByVal reportDate As String, ByVal reportEndDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            If phfNo.Trim() = "0" Or phfNo.Trim() = String.Empty Then
                objCommand.Parameters.Add("@PHF", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@PHF", SqlDbType.VarChar).Value = phfNo
            End If

            If phfPurposeID <> 0 Then
                objCommand.Parameters.Add("@PHF_Purpose_ID", SqlDbType.BigInt).Value = phfPurposeID
                objCommand.Parameters.Add("@PHF_Purpose_Name", SqlDbType.VarChar).Value = phfPurposeName
            Else
                objCommand.Parameters.Add("@PHF_Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
                objCommand.Parameters.Add("@PHF_Purpose_Name", SqlDbType.VarChar).Value = DBNull.Value
            End If

            If phfCustomerID <> 0 Then
                objCommand.Parameters.Add("@PHF_Customer_ID", SqlDbType.BigInt).Value = phfCustomerID
                objCommand.Parameters.Add("@PHF_Customer_Name", SqlDbType.VarChar).Value = phfCustomerName
            Else
                objCommand.Parameters.Add("@PHF_Customer_ID", SqlDbType.BigInt).Value = DBNull.Value
                objCommand.Parameters.Add("@PHF_Customer_Name", SqlDbType.VarChar).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@Report_Date", SqlDbType.VarChar).Value = reportDate
            objCommand.Parameters.Add("@Report_End_Date", SqlDbType.VarChar).Value = reportEndDate

            rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_GET_PHF_PROFIT_AND_LOSS_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function GetIncomeStatement(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Current_Fiscal_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
    '        objCommand.Parameters.Add("@Current_End_Date", SqlDbType.DateTime).Value = currentEndDate
    '        objCommand.Parameters.Add("@Previous_Fiscal_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
    '        objCommand.Parameters.Add("@Previous_End_Date", SqlDbType.DateTime).Value = previousEndDate
    '        objCommand.Parameters.Add("@IS_Previous_Year", SqlDbType.Bit).Value = isPreviousYear
    '        objCommand.CommandTimeout = 600
    '        rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_GET_INCOME_STATEMENT", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function


    Public Function GetIncomeStatement(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Current_Fiscal_Year_ID", SqlDbType.BigInt).Value = currentFinancialYear
            objCommand.Parameters.Add("@Current_End_Date", SqlDbType.DateTime).Value = currentEndDate
            ''objCommand.Parameters.Add("@Previous_Fiscal_Year_ID", SqlDbType.BigInt).Value = previousFinancialYear
            ''objCommand.Parameters.Add("@Previous_End_Date", SqlDbType.DateTime).Value = previousEndDate
            ''objCommand.Parameters.Add("@IS_Previous_Year", SqlDbType.Bit).Value = isPreviousYear
            objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("SP_GENERAL_LEDGER_GET_INCOME_STATEMENT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetLedgerReport(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYearID As Integer, ByVal employeeStatus As String, ByVal balAmountStatus As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Start_COA_ID", SqlDbType.VarChar).Value = start_COA
            objCommand.Parameters.Add("@End_COA_ID", SqlDbType.VarChar).Value = end_COA
            objCommand.Parameters.Add("@Start_Date ", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@End_Date", SqlDbType.VarChar).Value = endDate
            objCommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.VarChar).Value = fiscalYearID
            objCommand.Parameters.Add("@Employee_Status", SqlDbType.Bit).Value = IIf(employeeStatus = "0", DBNull.Value, employeeStatus)
            objCommand.Parameters.Add("@Bal_Amount_Status", SqlDbType.Bit).Value = IIf(balAmountStatus = "0", DBNull.Value, balAmountStatus)
            objCommand.CommandTimeout = 6000
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_LEDGER]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetTrialBalance(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYearID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Start_COA_ID", SqlDbType.VarChar).Value = start_COA
            objCommand.Parameters.Add("@End_COA_ID", SqlDbType.VarChar).Value = end_COA
            objCommand.Parameters.Add("@Start_Date ", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@End_Date", SqlDbType.VarChar).Value = endDate
            objCommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.VarChar).Value = fiscalYearID
            objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_TRIAL_BALANCE]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function GetFundPositionReport(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYear As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Start_COA_ID", SqlDbType.VarChar).Value = start_COA
            objCommand.Parameters.Add("@End_COA_ID", SqlDbType.VarChar).Value = end_COA
            objCommand.Parameters.Add("@Start_Date", SqlDbType.VarChar).Value = startDate
            objCommand.Parameters.Add("@End_Date", SqlDbType.VarChar).Value = endDate
            objCommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.BigInt).Value = fiscalYear
            objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("SP_FUND_POSITION_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPOPaymentReport(ByVal PO_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = PO_Transaction_ID
            'objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("SP_PO_PAYMENT_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetExpenseClearancePaymentReport(ByVal EC_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@EC_Transaction_ID", SqlDbType.VarChar).Value = EC_Transaction_ID
            'objCommand.CommandTimeout = 600
            rst = objDataBase.FillDataSet("SP_EXPENSE_CLEARANCE_PAYMENT_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

#End Region

End Class
