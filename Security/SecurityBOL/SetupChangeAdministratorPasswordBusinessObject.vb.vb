Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL
Imports System.Security.Cryptography
Imports System.Text

Public Class SetupChangeAdministratorPasswordBusinessObject

#Region "Declaration"
    Private ChangeAdminPasswordDO As New SetupChangeAdministratorPasswordDataObject(Connections.MASTER_SETUP)

    Private _Employee_ID As Long
    Private _User_ID As String
    Private _New_Password As String
    Private _IsExternalLoginAllowed As Byte
    Private _IsActive As Byte
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

#End Region

#Region "Property ChangeAdminPasswordMAster"

    Public Property EmployeeID() As Long
        Get
            Return _Employee_ID
        End Get
        Set(ByVal value As Long)
            _Employee_ID = value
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

    Public Property NewPassword() As String
        Get
            Return _New_Password
        End Get
        Set(ByVal value As String)
            _New_Password = value
        End Set
    End Property

    Public Property IsExternalLoginAllowed() As Byte
        Get
            Return _IsExternalLoginAllowed
        End Get
        Set(ByVal value As Byte)
            _IsExternalLoginAllowed = value
        End Set
    End Property

    Public Property IsActive() As Byte
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Byte)
            _IsActive = value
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

    Public Function GetStartUpData() As Result
        Return ChangeAdminPasswordDO.GetStartUpData()
    End Function

    Public Function UpdateRecord() As Result
        Dim params As New ArrayList
        Dim md5Hasher As New MD5CryptoServiceProvider()
        Dim hashedBytes As Byte()
        Dim encoder As New UTF8Encoding()
        Dim paramPwd As SqlParameter
        Try

            hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Me.NewPassword))
            paramPwd = New SqlParameter("@Password", SqlDbType.Binary, 16)
            paramPwd.Value = hashedBytes
            params.Add(paramPwd)

            params.Add(New SqlParameter("@Employee_ID", Me.EmployeeID))
            params.Add(New SqlParameter("@User_ID", Me.UserID))
            params.Add(New SqlParameter("@IsExternalLoginAllowed", Me.IsExternalLoginAllowed))
            params.Add(New SqlParameter("@IsActive", Me.IsActive))
            params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
            params.Add(New SqlParameter("@Modified_Date", DateTime.Now))

            Dim rst As Result = ChangeAdminPasswordDO.UpdateMasterRecord(params)

            Return rst

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetChangeAdminPasswordMasterData(ByVal EmployeeID As Long) As Result
        Return ChangeAdminPasswordDO.GetChangeAdministratorPasswordMasterData(EmployeeID)
    End Function

    Public Function DeleteUserRights(ByVal UserID As String) As Result
        Return ChangeAdminPasswordDO.DeleteUserRights(UserID)
    End Function

#End Region

End Class
