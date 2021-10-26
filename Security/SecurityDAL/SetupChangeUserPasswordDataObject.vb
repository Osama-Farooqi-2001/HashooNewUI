Imports System.Data.SqlClient
Imports Modules.Common

Public Class SetupChangeUserPasswordDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function UpdateMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_CHANGE_USER_PASSWORD_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function UnlockAccount(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_Forgot_Password", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateSystemGeneratePassword(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_Forgot_Password", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ValidateIs_Pass_Reset(ByVal user_id As String) As String
        Dim _RetVal As String
        _RetVal = ""
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@user_id", SqlDbType.VarChar).Value = user_id
            _RetVal = objDataBase.UpdateBySpParameters("SP_Validate_Is_Pass_Reset", objCommand)
            Return _RetVal

        Catch ex As Exception
            Return ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function CheckDailyCount(ByVal SysDate As Date, ByVal UserID As String) As Integer
        Dim rst As Result

        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Date", SqlDbType.Date).Value = SysDate
            objCommand.Parameters.Add("@userID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.ExecuteScalar("SP_CHECK_DAILY_COUNTS", objCommand, False)
            Return rst.Identity

        Catch ex As Exception
            Return ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Sub UpdateDailyCount(ByVal UserID As String, ByVal SysDate As Date, ByVal DailyCount As Integer)
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserID
            objCommand.Parameters.Add("@Date", SqlDbType.Date).Value = SysDate
            objCommand.Parameters.Add("@DailyCount", SqlDbType.Int).Value = DailyCount
            rst = objDataBase.ExecuteScalar("SP_INCREMENT_DAILY_COUNT", objCommand, False)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

        Finally
            objCommand = Nothing
        End Try
    End Sub

    Public Function GetPasswordHistory(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@user_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_GET_PASSWORD_HISTORY", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Sub InsertOldPassword(ByVal UserID As String, ByVal OldPassword As String, ByVal SysDate As Date)
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            objCommand.Parameters.Add("@Old_Password", SqlDbType.VarChar).Value = OldPassword
            objCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = SysDate
            rst = objDataBase.ExecuteScalar("SP_INSERT_OLD_PASSWORD", objCommand, False)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

        Finally
            objCommand = Nothing
        End Try
    End Sub

    Public Sub UpdateOldPassword(ByVal UserID As String, ByVal OldPassword As String, ByVal SysDate As Date)
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            objCommand.Parameters.Add("@Old_Password", SqlDbType.VarChar).Value = OldPassword
            objCommand.Parameters.Add("@Date", SqlDbType.DateTime).Value = SysDate
            rst = objDataBase.ExecuteScalar("SP_UPDATE_OLD_PASSWORD", objCommand, False)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

        Finally
            objCommand = Nothing
        End Try
    End Sub

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Form_ID", SqlDbType.VarChar).Value = FormID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID
            objCommand.Parameters.Add("@Sent_By_ID", SqlDbType.VarChar).Value = Sent_By_ID
            objCommand.Parameters.Add("@Sent_By_Email", SqlDbType.VarChar).Value = Email
            objCommand.Parameters.Add("@Sent_By_Type", SqlDbType.VarChar).Value = Sent_By_Type
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = Sent_To_Type
            objCommand.Parameters.Add("@Comments", SqlDbType.VarChar).Value = Comments

            rst = objDataBase.ExecuteScalar("SP_SYSTEM_EMAIL_ROUTING_LOGS_INSERT", objCommand, False)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message

        Finally
            objCommand = Nothing
        End Try
    End Function

#End Region

End Class
