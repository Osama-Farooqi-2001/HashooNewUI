Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class ExternalReferencesBusinessObject
#Region "Declarations"
    Private externalReferencesDO As New ExternalReferencesDataObject(Connections.GENERAL_LEDGER)
#End Region

#Region "Procedure"

    Public Function GetPHFPurposesAndCustomers() As Result
        Return Me.externalReferencesDO.GetPHFPurposesAndCustomers()
    End Function

    Public Function GetExternalReferenceRecords(ByVal externalReferenceType As String, ByVal idSearchTerm As String, ByVal searchTerm As String) As Result
        Return Me.externalReferencesDO.GetExternalReferenceRecords(externalReferenceType, idSearchTerm, searchTerm)
    End Function

    Public Function GetBillsPayableVoucherDetail(ByVal billPayableVoucherID As Long) As Result
        Return Me.externalReferencesDO.GetBillsPayableVoucherDetail(billPayableVoucherID)
    End Function

    Public Function GetPreparedByAuthorities(ByVal formID As Long) As Result
        Return Me.externalReferencesDO.GetPreparedByAuthorities(formID)
    End Function

    Public Function GetPendingCounts(ByVal userid As String) As Result
        Return Me.externalReferencesDO.GetPendingCounts(userid)
    End Function

    Public Function GetFiscalYears() As Result
        Return externalReferencesDO.GetFiscalYears()
    End Function

    Public Function GetVoucherSummary(ByVal fiscalYearID As Integer, ByVal voucherType As String, ByVal startDate As String, ByVal endDate As String) As Result
        Return externalReferencesDO.GetVoucherSummary(fiscalYearID, voucherType, startDate, endDate)
    End Function

    Public Function GetMaxVoucherDate(ByVal fiscalYearID As Integer, ByVal voucherType As String) As Result
        Return externalReferencesDO.GetMaxVoucherDate(fiscalYearID, voucherType)
    End Function

#End Region
End Class


