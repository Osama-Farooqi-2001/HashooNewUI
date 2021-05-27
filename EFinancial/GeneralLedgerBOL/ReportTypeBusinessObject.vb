Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class ReportTypeBusinessObject
#Region "Declaration"
    Private ReportTypeDO As New ReportTypeDataObject(Connections.GENERAL_LEDGER)
#End Region


#Region "Procedures"
    Public Function SelectReportTypes() As Result
        Return ReportTypeDO.SelectReportTypes()
    End Function
#End Region
End Class
