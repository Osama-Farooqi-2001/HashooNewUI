Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL

Public Class UserActivityReportBusinessObject

#Region "Declarations"

    Private UserActivityReportDO As New UserActivityReportDataObject(Connections.GENERAL_LEDGER)
    Private SABO As New SystemActivityBusinessObject()
    Private UserActivityReportID As Integer = 112
#End Region

#Region "Procedure"

    Public Function GetUserActivityStartUpData() As Result
        Return UserActivityReportDO.GetUserActivityStartUpData()
    End Function

    Public Function GetUserActivityReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _UserID As String, ByVal _ActivityType As String, ByVal _TransactionID As String, ByVal _FormID As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Return UserActivityReportDO.GetUserActivityReport(_strRecord, _maxRecord, _UserID, _ActivityType, _TransactionID, _FormID, _FromDate, _ToDate)
    End Function


#End Region

End Class
