Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL
Imports System.Security.Cryptography
Imports System.Text

Public Class LogoutBusinessObject


  
#Region "Declarations"

    'Dim userDO As New LogoutDataObject(Connections.MASTER_SETUP)
    Dim userDO As LogoutDataObject
    Private _User_ID As String
    Private _Logout_Date As Date

#End Region

#Region "Property User Log"

    Public Property UserID() As String
        Get
            Return _User_ID
        End Get
        Set(ByVal value As String)
            _User_ID = value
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

    Public Sub New(Optional ByVal ConnectionString As String = Nothing)
        If ConnectionString Is Nothing Then
            userDO = New LogoutDataObject(Connections.MASTER_SETUP)
        Else
            userDO = New LogoutDataObject(ConnectionString)
        End If
    End Sub
    Public Function UpdateUserLogDetailRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@User_ID", Me.UserID))
        params.Add(New SqlParameter("@Logout_Date", Me.LogoutDate))

        Return userDO.UpdateUserLogDetailRecord(params)

    End Function

#End Region
End Class
