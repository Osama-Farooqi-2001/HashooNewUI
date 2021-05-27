Imports System
Imports System.Web
Imports System.Web.Profile

Public Class UserProfileInfo
    Public Shared ReadOnly Property GetProfile() As UserProfileProperties
        Get
            If HttpContext.Current.Session("Profile") Is Nothing Then
                HttpContext.Current.Session("Profile") = ProfileObject()
                Return HttpContext.Current.Session("Profile")
            Else
                Return CType(HttpContext.Current.Session("Profile"), UserProfileProperties)
            End If
        End Get
    End Property
    ''' <summary>
    ''' On Updating Profile on Web , must Clear the session to refresh to new updated profile in memory
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared Sub Reset()
        HttpContext.Current.Session("Profile") = Nothing
    End Sub
    Public Shared ReadOnly Property ProfileObject(Optional ByVal strUserName As String = Nothing) As UserProfileProperties
        Get
            Dim objProfile As UserProfileProperties
            objProfile = New UserProfileProperties(strUserName)
            Return objProfile
        End Get
    End Property
    Public Shared Function IsAuthenticated() As Boolean
        Dim User As System.Security.Principal.IPrincipal = HttpContext.Current.User
        Return User.Identity.IsAuthenticated
    End Function
End Class
