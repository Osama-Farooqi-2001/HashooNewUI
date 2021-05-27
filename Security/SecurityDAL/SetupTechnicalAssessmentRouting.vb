Imports System.Data.SqlClient
Imports Modules.Common
Imports System.Text

Public Class SetupTechnicalAssessmentRouting

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub
    Public Function GetStartupData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_AMR_TECHNICAL_ASSESSMENT_ROUTING_STARTUP_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertData(ByVal itemID, ByVal userID) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        objCommand.Parameters.Add("@itemID", SqlDbType.VarChar).Value = itemID
        objCommand.Parameters.Add("@userID", SqlDbType.VarChar).Value = userID

        Try
            rst = objDataBase.FillDataSet("SP_SETUP_AMR_TECHNICAL_ASSESSMENT_ROUTING_INSERT_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateData(ByVal itemID, ByVal userID) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        objCommand.Parameters.Add("@userID", SqlDbType.VarChar).Value = userID
        objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = itemID
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_AMR_TECHNICAL_ASSESSMENT_ROUTING_Update_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSetupAMRTechnicalAssessmentRoutingData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_AMR_TECHNICAL_ASSESSMENT_ROUTING_GET_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

#End Region

End Class
