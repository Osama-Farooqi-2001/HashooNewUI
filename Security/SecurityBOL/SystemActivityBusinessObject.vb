Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common

Public Class SystemActivityBusinessObject

#Region " Declaration "

    Dim saDO As New SystemActivityDataObject(Connections.Invoicing)

#End Region

#Region "Procedure"

    Public Function InsertRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTO As Integer, ByVal sentComments As String) As Result
        Dim data As New ArrayList
        Dim objCommand As New SqlCommand

        data.Add(New SqlParameter("@User_ID", userID))
        data.Add(New SqlParameter("@Transaction_ID", transactionID))
        data.Add(New SqlParameter("@Form_ID", formID))
        data.Add(New SqlParameter("@Activity_Type", activityType))
        data.Add(New SqlParameter("@Sent_To", sentTO))
        data.Add(New SqlParameter("@Sent_Comments", sentComments))
        data.Add(New SqlParameter("@Activity_Date", DateTime.Now))
        data.Add(New SqlParameter("@Send_Date", DateTime.Now))
        Return saDO.InsertRecord(data)

    End Function

#End Region

End Class

