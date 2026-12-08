Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL
Imports System.Security.Cryptography
Imports System.Text

Public Class LoginBusinessObject

#Region "Declaration"
    'Private LoginDO As New LoginDataObject(Connections.MASTER_SETUP)
    Private LoginDO As LoginDataObject
    Private _User_Log_Detail_ID As Long
    Private _User_ID As String
    Private _IP_Address As String
    Private _LogIn_Date As Date
    Private _Logout_Date As Date
    '' Zubaid
    Private _LoginMessages As String
    Private _Mac_Address As String
    Private _Login_Status As Boolean

    Public Property Login_Status() As Boolean
        Get
            Return _Login_Status
        End Get
        Set(ByVal value As Boolean)
            _Login_Status = value
        End Set
    End Property

    Public Property LoginMessages() As String
        Get
            Return _LoginMessages
        End Get
        Set(ByVal value As String)
            _LoginMessages = value
        End Set
    End Property

    Public Property MAC_Address() As String
        Get
            Return _Mac_Address
        End Get
        Set(ByVal value As String)
            _Mac_Address = value
        End Set
    End Property

#End Region

#Region "Property Login"

    Public Property UserLogDetailID() As Long
        Get
            Return _User_Log_Detail_ID
        End Get
        Set(ByVal value As Long)
            _User_Log_Detail_ID = value
        End Set
    End Property

    Public Property UserID() As String
        Get
            Return _User_ID
        End Get
        Set(ByVal value As String)
            _User_ID = value
        End Set
    End Property

    Public Property IPAddress() As String
        Get
            Return _IP_Address
        End Get
        Set(ByVal value As String)
            _IP_Address = value
        End Set
    End Property

    Public Property LogInDate() As Date
        Get
            Return _LogIn_Date
        End Get
        Set(ByVal value As Date)
            _LogIn_Date = value
        End Set
    End Property

    Public Property LogoutDate() As Date
        Get
            Return _Logout_Date
        End Get
        Set(ByVal value As Date)
            _Logout_Date = value
        End Set
    End Property

#End Region

#Region "Procedures"

    Public Function GetSupplierIDbyUserID(ByVal userID As String) As Result
        Return LoginDO.GetSupplierIDbyUserID(userID)
    End Function
    Public Function GetEmployeeIDbyUserID(ByVal userID As String) As Result
        Return LoginDO.GetEmployeeIDbyUserID(userID)
    End Function

    Public Sub New(Optional ByVal ConnectionString As String = Nothing)
        If ConnectionString Is Nothing Then
            LoginDO = New LoginDataObject(Connections.MASTER_SETUP)
        Else
            LoginDO = New LoginDataObject(ConnectionString)
        End If
    End Sub
    Public Function ValidateUser(ByVal userID As String, ByVal Password As String) As Result
        Dim md5Hasher As New MD5CryptoServiceProvider()
        Dim hashedBytes As Byte()
        Dim encoder As New UTF8Encoding()

        hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Password))
        md5Hasher.Clear()
        Return LoginDO.ValidateUser(userID, hashedBytes)
    End Function

    Public Function GetPendingCount(ByVal userID As String) As Result
        Return LoginDO.GetPendingCount(userID)
    End Function

    Public Function GetPendingCountVendor(ByVal userID As String) As Result
        Return LoginDO.GetPendingCountVendor(userID)
    End Function

    Public Function GetUserRights(ByVal userID As String, ByVal moduleID As Integer) As Result
        Return LoginDO.GetUserRights(userID, moduleID)
    End Function

    Public Function GetUserRightsNew(ByVal userID As String) As Result
        Return LoginDO.GetUserRightsNew(userID)
    End Function

    Public Function GetUserRightByForm(ByVal userID As String, ByVal formID As Integer) As Result
        Return LoginDO.GetUserRightByForm(userID, formID)
    End Function

    Public Function GetUserRightsAlternate(ByVal userID As String, ByVal moduleID As Integer) As Result
        Return LoginDO.GetUserRightsAlternate(userID, moduleID)
    End Function
    Public Function InsertUserLogDetailRecord() As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@User_ID", Me.UserID))
            params.Add(New SqlParameter("@IP_Address", Me.IPAddress))
            params.Add(New SqlParameter("@LogIn_Date", Me.LogInDate))
            params.Add(New SqlParameter("@LoginMessages", Me.LoginMessages))
            params.Add(New SqlParameter("@Login_Status", Me.Login_Status))
            params.Add(New SqlParameter("@MAC_Address", Me.MAC_Address))
            Dim rst As Result = LoginDO.InsertUserLogDetailRecord(params)

            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function


    'Public Function GetInsertUser() As Result
    '    Dim params As New ArrayList
    '    Try
    '        params.Add(New SqlParameter("@User_ID", Me.UserID))
    '        params.Add(New SqlParameter("@IP_Address", Me.IPAddress))
    '        params.Add(New SqlParameter("@LogIn_Date", Me.LogInDate))
    '        params.Add(New SqlParameter("@LoginMessages", Me.LoginMessages))
    '        params.Add(New SqlParameter("@Login_Status", Me.Login_Status))
    '        Dim rst As Result = LoginDO.GetInsertUser(params)

    '        Return rst

    '    Catch ex As Exception
    '        Dim rst As New Result
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try
    'End Function
    Public Function GetUserLogReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _UserID As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Return LoginDO.GetUserLogReport(_strRecord, _maxRecord, _UserID, _FromDate, _ToDate)
    End Function

    Public Function GetUserLoginReportStartUpData() As Result
        Return LoginDO.GetUserLoginReportStartUpData()
    End Function

    Public Function ValidateIs_Pass_Reset(ByVal user_id As String) As Result

        'Dim _RetVal As String
        '_RetVal = LoginDO.ValidateIs_Pass_Reset(user_id)
        'Return _RetVal
        Return LoginDO.ValidateIs_Pass_Reset(user_id)
    End Function


    Public Function ValidateIsUserLoggedIn(ByVal username As String, ByVal UserSessionId As String, ByVal IsLogOut As Boolean) As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@username", username))
            params.Add(New SqlParameter("@usersessionid", UserSessionId))
            params.Add(New SqlParameter("@IsLogOut", IsLogOut))
            Dim rst As Result = LoginDO.ValidateIsUserLoggedIn(params)

            Return rst
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetUserSessionId(ByVal username As String) As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@username", username))
            Dim rst As Result = LoginDO.GetUserSessionId(params)
            Return rst
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetUserCompaniesDetailData(ByVal username As String, ByVal Company_ID As Integer) As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@UserName", username))
            params.Add(New SqlParameter("@Company_ID", Company_ID))
            Dim rst As Result = LoginDO.GetUserCompaniesDetailData(params)
            Return rst
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

#End Region

#Region "ApplicationExpiry"
#Region "Procedure"
    Public Function GetApplicationExpiry(ByVal EmployeeID As String) As Result

        Try
            Dim rst As Result = LoginDO.GetApplicationExpiry(EmployeeID)
            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
#End Region
#End Region
End Class
