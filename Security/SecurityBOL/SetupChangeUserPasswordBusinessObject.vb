Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL
Imports System.Security.Cryptography
Imports System.Text
''UpdatePassword
''UpdateDailyCount
''CheckDailyCount
Public Class SetupChangeUserPasswordBusinessObject

#Region "Declaration"
    Private ChangeUserPasswordDO As SetupChangeUserPasswordDataObject
    'Private ChangeUserPasswordDO As New SetupChangeUserPasswordDataObject(Connections.MASTER_SETUP)

    Public Sub New(Optional ByVal ConnectionString As String = Nothing)
        If ConnectionString Is Nothing Then
            ChangeUserPasswordDO = New SetupChangeUserPasswordDataObject(Connections.MASTER_SETUP)
        Else
            ChangeUserPasswordDO = New SetupChangeUserPasswordDataObject(ConnectionString)
        End If
    End Sub

    Private _UserID As String
    Private _CurrentPassword As String
    Private _NewPassword As String
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

#End Region

#Region "Property ChangeAdminPasswordMaster"

    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Public Property CurrentPassword() As String
        Get
            Return _CurrentPassword
        End Get
        Set(ByVal value As String)
            _CurrentPassword = value
        End Set
    End Property

    Public Property NewPassword() As String
        Get
            Return _NewPassword
        End Get
        Set(ByVal value As String)
            _NewPassword = value
        End Set
    End Property

    Public Property ModifiedByID() As String
        Get
            Return _ModifiedByID
        End Get
        Set(ByVal value As String)
            _ModifiedByID = value
        End Set
    End Property

    Public Property ModifiedDate() As Date
        Get
            Return _ModifiedDate
        End Get
        Set(ByVal value As Date)
            _ModifiedDate = value
        End Set
    End Property


#End Region

#Region "Procedure"

    Public Function UpdateRecord() As Result
        Dim params As New ArrayList
        Dim md5Hasher As New MD5CryptoServiceProvider()
        Dim hashedBytes As Byte()
        Dim encoder As New UTF8Encoding()
        Dim paramPwd As SqlParameter

        Try
            hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Me.CurrentPassword))
            paramPwd = New SqlParameter("@Current_Password", SqlDbType.Binary, 16)
            paramPwd.Value = hashedBytes
            params.Add(paramPwd)

            hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Me.NewPassword))
            paramPwd = New SqlParameter("@New_Password", SqlDbType.Binary, 16)
            paramPwd.Value = hashedBytes
            params.Add(paramPwd)

            params.Add(New SqlParameter("@User_ID", Me.UserID))
            params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
            params.Add(New SqlParameter("@Modified_Date", DateTime.Now))

            Dim rst As Result = ChangeUserPasswordDO.UpdateMasterRecord(params)

            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function UnlockAccount(ByVal user_id As String) As Result

        'Dim sguid As String
        'sguid = System.Guid.NewGuid.ToString("N").Substring(0, 8)

        Dim params As New ArrayList
        'Dim md5Hasher As New MD5CryptoServiceProvider()
        'Dim hashedBytes As Byte()
        'Dim encoder As New UTF8Encoding()
        'Dim paramPwd As SqlParameter

        Try
            params.Add(New SqlParameter("@user_id", user_id))

            'hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(sguid))
            'paramPwd = New SqlParameter("@system_generated_password", SqlDbType.Binary, 16)
            'paramPwd.Value = hashedBytes
            'params.Add(params)

            Dim rst As Result = ChangeUserPasswordDO.UpdateSystemGeneratePassword(params)

            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    'Ahmer Edit
    Public Function UpdatePassword(ByVal user_id As String) As Result

        'Dim sguid As String
        'sguid = System.Guid.NewGuid.ToString("N").Substring(0, 8)

        Dim params As New ArrayList
        'Dim md5Hasher As New MD5CryptoServiceProvider()
        'Dim hashedBytes As Byte()
        'Dim encoder As New UTF8Encoding()
        'Dim paramPwd As SqlParameter

        Try
            params.Add(New SqlParameter("@user_id", user_id))

            'hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(sguid))
            'paramPwd = New SqlParameter("@system_generated_password", SqlDbType.Binary, 16)
            'paramPwd.Value = hashedBytes
            'params.Add(params)

            Dim rst As Result = ChangeUserPasswordDO.UpdateSystemGeneratePassword(params)

            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    'Ahmer Edit
    Public Function ValidateIs_Pass_Reset(ByVal user_id As String) As String

        Dim _RetVal As String
        _RetVal = ChangeUserPasswordDO.ValidateIs_Pass_Reset(user_id)
        Return _RetVal
    End Function

    Public Function CheckDailyCount(ByVal SysDate As Date, ByVal UserID As String) As Integer
        Dim count As Integer
        count = ChangeUserPasswordDO.CheckDailyCount(SysDate, UserID)
        Return count
    End Function

    Public Sub UpdateDailyCount(ByVal UserID As String, ByVal SysDate As Date, ByVal DailyCount As Integer)
        ChangeUserPasswordDO.UpdateDailyCount(UserID, SysDate, DailyCount)
    End Sub

    Public Function GetPasswordHistory(ByVal UserID As String) As Result
        Return ChangeUserPasswordDO.GetPasswordHistory(UserID)
    End Function

    Public Sub InsertOldPassword(ByVal UserID As String, ByVal OldPassword As String, ByVal SysDate As Date)
        ChangeUserPasswordDO.InsertOldPassword(UserID, OldPassword, SysDate)
    End Sub
    Public Sub UpdateOldPassword(ByVal UserID As String, ByVal OldPassword As String, ByVal SysDate As Date)
        ChangeUserPasswordDO.UpdateOldPassword(UserID, OldPassword, SysDate)
    End Sub

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Return InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type, Comments)
    End Function

#End Region



End Class


