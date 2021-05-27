Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common
Imports System.Collections.Generic

Public Class GeneralLedgerReportsBusinessObject

#Region " Declaration "

    Private glrDO As New GeneralLedgerReportsDataObject(Connections.GENERAL_LEDGER)

    Dim jvFormID As Integer = 30

#End Region

#Region "Procedure"

    Public Function GetFiscalYears() As Result
        Return glrDO.GetFiscalYears()
    End Function

    Public Function GetGLEmployeeCOACode(ByVal UserID As String) As Result
        Return glrDO.GetGLEmployeeCOACode(UserID)
    End Function
    Public Function GetCompanyName() As Result
        Return glrDO.GetCompanyName()
    End Function

    Public Function GetPHFProfitLoss(ByVal phfNo As String, ByVal phfPurposeID As Long, ByVal phfPurposeName As String, ByVal phfCustomerID As Long, ByVal phfCustomerName As String, ByVal reportDate As String, ByVal reportEndDate As String) As Result
        Return glrDO.GetPHFProfitLoss(phfNo, phfPurposeID, phfPurposeName, phfCustomerID, phfCustomerName, reportDate, reportEndDate)
    End Function

    Public Function GetLedgerReport(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYearID As Integer, ByVal empStatus As String, ByVal balAmountStatus As String) As Result
        Return glrDO.GetLedgerReport(start_COA, end_COA, startDate, endDate, fiscalYearID, empStatus, balAmountStatus)
    End Function

    Public Function GetAccountsNotLinkedReport(ByVal startDate As String, ByVal endDate As String) As Result
        Return glrDO.GetAccountsNotLinkedReport(startDate, endDate)
    End Function

    Public Function GetTrialBalance(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYearID As Integer) As Result
        Return glrDO.GetTrialBalance(start_COA, end_COA, startDate, endDate, fiscalYearID)
    End Function

    'Public Function GetIncomeStatement(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
    '    Return glrDO.GetIncomeStatement(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, isPreviousYear)
    'End Function

    Public Function GetIncomeStatement(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String) As Result
        ''Return glrDO.GetIncomeStatement(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, isPreviousYear)
        Return glrDO.GetIncomeStatement(currentFinancialYear, currentEndDate)
    End Function

    'Public Function GetBalanceSheet(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
    '    Return glrDO.GetBalanceSheet(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, isPreviousYear)
    'End Function

    Public Function GetBalanceSheet(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String) As Result
        ''Return glrDO.GetBalanceSheet(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, isPreviousYear)
        Return glrDO.GetBalanceSheet(currentFinancialYear, currentEndDate)
    End Function

    Public Function GetOperatingFixedAssetReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal isPreviousYear As Boolean) As Result
        Return glrDO.GetOperatingFixedAssetReport(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, isPreviousYear)
    End Function

    Public Function GetNotesReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal noteLevel As Integer, ByVal reportType As Integer, ByVal SIHPercentage As Double) As Result
        Return glrDO.GetNotesReport(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, noteLevel, reportType, SIHPercentage)
    End Function

    Public Function GetCOSSNotesReport(ByVal currentFinancialYear As Integer, ByVal currentEndDate As String, ByVal previousFinancialYear As Integer, ByVal previousEndDate As String, ByVal noteLevel As Integer, ByVal reportType As Integer, ByVal COESPercentage As Double) As Result
        Return glrDO.GetCOSSNotesReport(currentFinancialYear, currentEndDate, previousFinancialYear, previousEndDate, noteLevel, reportType, COESPercentage)
    End Function

    Public Function GetFundPositionReport(ByVal start_COA As String, ByVal end_COA As String, ByVal startDate As String, ByVal endDate As String, ByVal fiscalYear As Integer) As Result
        Return glrDO.GetFundPositionReport(start_COA, end_COA, startDate, endDate, fiscalYear)
    End Function

    Public Function GetPOPaymentReport(ByVal PO_Transaction_ID As String) As Result
        Return glrDO.GetPOPaymentReport(PO_Transaction_ID)
    End Function

    Public Function GetExpenseClearancePaymentReport(ByVal EC_Transaction_ID As String) As Result
        Return glrDO.GetExpenseClearancePaymentReport(EC_Transaction_ID)
    End Function

#End Region

End Class

