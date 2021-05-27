Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class CapexReportBO

    Private AMRDO As New CapexReportDO(Connections.Procurement)

    Public Function GetCapexReport(ByVal FromTransactionID As String, ByVal UserID As String) As Result
        Return AMRDO.GetCapexReport(FromTransactionID, UserID)
    End Function

End Class
