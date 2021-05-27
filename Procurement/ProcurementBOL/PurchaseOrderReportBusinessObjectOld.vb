Imports System.Data.SqlClient
Imports Procurement.ProcurementDAL
Imports Modules.Common
Imports System.Collections.Generic

Public Class PurchaseOrderReportBusinessObjectOld

#Region " Declaration "
    Private PORDO As New PurchaseOrderReportDataObjectOld(Connections.Procurement)

#End Region

#Region "Procedure"

    Public Function GetPOReport(ByVal TransactionID As String) As Result
        Return PORDO.GetPOReport(TransactionID)
    End Function

#End Region

End Class
