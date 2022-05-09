Imports System.Data.SqlClient
Imports Procurement.ProcurementDAL
Imports Modules.Common

Public Class SystemActivityBusinessObject

#Region " Declaration "

    Dim saDO As New SystemActivityDataObject(Connections.Procurement)

#End Region

#Region "Property"

#End Region

#Region "Procedure"

    Public Function InsertRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTO As Integer, ByVal sentComments As String, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@User_ID", userID))
        data.Add(New SqlParameter("@Transaction_ID", transactionID))
        data.Add(New SqlParameter("@Form_ID", formID))
        data.Add(New SqlParameter("@Activity_Type_ID", activityType))
        data.Add(New SqlParameter("@Sent_To", sentTO))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))
        data.Add(New SqlParameter("@Activity_Date", DateTime.Now))
        data.Add(New SqlParameter("@Send_Date", DateTime.Now))
        data.Add(New SqlParameter("@RoutingReason", RoutingReason))
        data.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))

        Return saDO.InsertRecord(data)

    End Function

    Public Function UpdateIsLastApproval(ByVal PR_ID As String, ByVal Is_last_Approval As Boolean) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@Is_last_Approval", Is_last_Approval))
        data.Add(New SqlParameter("@Administrative_Material_Requisition_ID", PR_ID))

        Return saDO.UpdateIsLastApproval(data)

    End Function

    Public Function UpdateIsLastApprovalPO(ByVal PO_ID As String, ByVal Is_last_Approval As Boolean) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@Is_last_Approval", Is_last_Approval))
        data.Add(New SqlParameter("@p_PO_ID", PO_ID))

        Return saDO.UpdateIsLastApprovalPO(data)

    End Function

    Public Function SentBackForInitiator(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@p_PRMaterialRequsitionID", AMRID))
        data.Add(New SqlParameter("@User_ID", User_To))
        data.Add(New SqlParameter("@Sent_To", sentTo))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))

        Return saDO.InsertRecordSentBack(data)

    End Function

    Public Function SentBackForPOInitiator(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@p_POID", AMRID))
        data.Add(New SqlParameter("@User_ID", User_To))
        data.Add(New SqlParameter("@Sent_To", sentTo))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))

        Return saDO.SentBackForPOInitiator(data)

    End Function

    Public Function SentBackToPOInitiatorFromSupplier(ByVal AMRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@p_POID", AMRID))
        data.Add(New SqlParameter("@User_ID", User_To))
        data.Add(New SqlParameter("@Sent_To", sentTo))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))

        Return saDO.SentBackToPOInitiatorFromSupplier(data)

    End Function

    Public Function UpdateStatusForCancelPR(ByVal AMRID As Long, ByVal User_To As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@Administrative_Material_Requisition_ID", AMRID))
        data.Add(New SqlParameter("@User_Id", User_To))

        Return saDO.UpdateStatusForCancelPR(data)

    End Function

    Public Function GetDesignation(ByVal User_Id As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@User_ID", User_Id))

        Return saDO.GetDesignation(data)

    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand
        data.Add(New SqlParameter("@Form_ID", FormID))
        data.Add(New SqlParameter("@Transaction_ID", transactionID))
        data.Add(New SqlParameter("@Sent_By_ID", Sent_By_ID))
        data.Add(New SqlParameter("@Sent_By_Email", Email))
        data.Add(New SqlParameter("@Sent_By_Type", Sent_By_Type))
        data.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))
        data.Add(New SqlParameter("@Comments", Comments))
        Return saDO.InsertEmailLogs(data)

    End Function

#End Region
End Class

