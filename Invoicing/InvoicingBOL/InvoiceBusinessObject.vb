Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Invoicing.InvoicingDAL

Public Class InvoiceBusinessObject


#Region "Declarations"
    Private InvoiceDO As New InvoiceDataObject(Connections.Invoicing)
#End Region


#Region "Procedure"
    Public Function GetInvoiceAgingData(ByVal DaySpan As Integer, ByVal DaySpanLimit As Integer, ByVal InvoiceType As String, ByVal COA_ID As String, ByVal EndDate As DateTime) As Result
        Return InvoiceDO.GetInvoiceAgingData(DaySpan, DaySpanLimit, InvoiceType, COA_ID, EndDate)
    End Function

    Public Function GetInvoiceAgingSummaryData(ByVal DaySpan As Integer, ByVal DaySpanLimit As Integer, ByVal InvoiceType As String, ByVal EndDate As DateTime) As Result
        Return InvoiceDO.GetInvoiceAgingSummaryData(DaySpan, DaySpanLimit, InvoiceType, EndDate)
    End Function

    Public Function GetInvoiceAgingAdvanceData(ByVal COA_ID As String) As Result
        Return InvoiceDO.GetInvoiceAgingAdvanceData(COA_ID)
    End Function
    Public Function ImportManualAging(ByVal ImportedData As DataTable, ByRef strMsg As String) As Boolean
        Return InvoiceDO.ImportManualAging(ImportedData, strMsg)
    End Function
    Public Function GetJVInvoices() As Result
        Return InvoiceDO.GetJVInvoices()
    End Function
    Public Function GetManualAgingData() As Result
        Return InvoiceDO.GetManualAgingData()
    End Function
    Public Function GetCOAList(ByVal Prefix As String) As Result
        Return InvoiceDO.GetCOAList(Prefix)
    End Function
    Public Function GetUnreconciledTransactions(ByVal Prefix As String) As Result
        Return InvoiceDO.GetUnreconciledTransactions(Prefix)
    End Function
    Public Function FindCOA(ByVal COA_Name As String) As Result
        Return InvoiceDO.FindCOA(COA_Name)
    End Function
    Public Function UpdateRVInvoice(ByVal invoices As String, ByVal RV_Detail_ID As Int64) As Boolean
        Return InvoiceDO.UpdateRVInvoice(invoices, RV_Detail_ID)
    End Function
    Public Function UpdateJVInvoice(ByVal invoices As String, ByVal JV_Detail_ID As Int64) As Boolean
        Return InvoiceDO.UpdateJVInvoice(invoices, JV_Detail_ID)
    End Function
    Public Function GetCustomerCOAData() As Result
        Return InvoiceDO.GetCustomerCOAData()
    End Function
    Public Function GetInCompleteInvoiceData(ByVal Type As String) As Result
        Return InvoiceDO.GetInCompleteInvoiceData(Type)
    End Function
#End Region

End Class
