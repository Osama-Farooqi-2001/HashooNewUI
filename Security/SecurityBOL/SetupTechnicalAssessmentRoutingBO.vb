Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class SetupTechnicalAssessmentRoutingBO

    Private SRPD As New SetupTechnicalAssessmentRouting(Connections.Procurement)

    Public Function GetStartupData() As Result
        Return SRPD.GetStartupData()
    End Function
    Public Function InsertData(ByVal itemID, ByVal userID) As Result
        Return SRPD.InsertData(itemID, userID)
    End Function

    Public Function GetSetupAMRTechnicalAssessmentRoutingData() As Result
        Return SRPD.GetSetupAMRTechnicalAssessmentRoutingData()
    End Function

    Public Function UpdateData(ByVal itemID, ByVal userID) As Result
        Return SRPD.UpdateData(itemID, userID)
    End Function

End Class
