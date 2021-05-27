Imports System.Data.SqlClient
Imports Procurement.ProcurementDAL
Imports Modules.Common
Imports System.Collections.Generic

Public Class PurchaseOrderReportBusinessObject

#Region " Declaration "
    Private PORDO As New PurchaseOrderReportDataObject(Connections.Procurement)

#End Region

#Region "Procedure"

    Public Function GetPOReport(ByVal TransactionID As String) As Result
        Return PORDO.GetPOReport(TransactionID)
    End Function

    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Return PORDO.Company_Footer(Company_Name)
    End Function

#End Region

End Class
