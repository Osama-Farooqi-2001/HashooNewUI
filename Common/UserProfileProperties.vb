Imports System.Web
Imports System.Web.SessionState
Imports System.Web.Profile
Imports Modules.Common.dsMembershipProfiles
Imports Modules.Common.dsMembershipProfilesTableAdapters


Public Class UserProfileProperties

    Dim userprofile As ProfileBase
    Private _UserName As String
    Private _RoleNames As String
    Private _IsActive As Boolean
    Private _Email As String
    Private _DisplayName As String
    Private _CompanyID As Integer
    Private _CompanyName As String
    Private _ConnectionString As String
    Private _PinCode As String
    Private _IsExternalLoginAllowed As Boolean
    Private _IPAddress As String
    Private _UserType As String
    'Private _ShowLink As Boolean



    Sub New(Optional ByVal strUserName As String = Nothing)
        If strUserName Is Nothing Then
            If HttpContext.Current.Profile Is Nothing Then
                userprofile = CType(ProfileBase.Create(HttpContext.Current.User.Identity.Name, True), ProfileBase)
            Else
                userprofile = CType(HttpContext.Current.Profile, ProfileBase)
            End If

        Else
            If HttpContext.Current.Profile.Context("UserName") = strUserName Then
                userprofile = CType(ProfileBase.Create(strUserName, True), ProfileBase)
            Else
                userprofile = CType(ProfileBase.Create(strUserName, False), ProfileBase)
            End If
        End If

        Try
            _UserName = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("UserName")
            _RoleNames = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("RoleName")
            _IsActive = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("IsActive")
            _Email = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("Email")
            _UserType = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("User_Type")

            _DisplayName = DirectCast(userprofile.GetProfileGroup("PersonalInfo"), ProfileGroupBase).GetPropertyValue("DisplayName")
            _CompanyID = DirectCast(userprofile.GetProfileGroup("PersonalInfo"), ProfileGroupBase).GetPropertyValue("CompanyID")
            _IsExternalLoginAllowed = DirectCast(userprofile.GetProfileGroup("PersonalInfo"), ProfileGroupBase).GetPropertyValue("IsExternalLoginAllowed")
            _IPAddress = DirectCast(userprofile.GetProfileGroup("PersonalInfo"), ProfileGroupBase).GetPropertyValue("IPAddress")
            _UserType = DirectCast(userprofile.GetProfileGroup("Member"), ProfileGroupBase).GetPropertyValue("User_Type")
            Dim objCompany As New BOCompany
            Dim drCompany As VIEW_MEMBERSHIP_COMPANYRow
            drCompany = objCompany.GetCompanyByID(_CompanyID)
            _CompanyName = drCompany.CompanyName
            _PinCode = drCompany.PinCode
            _ConnectionString = drCompany.ConnectionString
        Catch ex As Exception
            'ex code here
        End Try
    End Sub

    'Public ReadOnly Property ShowLink() As String
    '    Get
    '        Return _ShowLink
    '    End Get
    'End Property

    Public ReadOnly Property UserName() As String
        Get
            Return _UserName
        End Get
    End Property


    Public ReadOnly Property RoleNames() As String
        Get
            Return _RoleNames
        End Get
    End Property


    Public ReadOnly Property IsActive() As Boolean
        Get
            Return _IsActive
        End Get
    End Property

    Public ReadOnly Property Email() As String
        Get
            Return _Email
        End Get
    End Property

    Public ReadOnly Property DisplayName() As String
        Get
            Return _DisplayName
        End Get
    End Property


    Public Property CompanyID() As Integer
        Get
            Return _CompanyID
        End Get
        Set(value As Integer)
            _CompanyID = value
        End Set
    End Property

    Public ReadOnly Property CompanyName() As String
        Get
            Return _CompanyName
        End Get
    End Property

    Public ReadOnly Property ConnectionString() As String
        Get
            Return _ConnectionString
        End Get
    End Property
    Public ReadOnly Property PinCode() As String
        Get
            Return _PinCode
        End Get
    End Property

    Public ReadOnly Property IsExternalLoginAllowed() As String
        Get
            Return _IsExternalLoginAllowed
        End Get
    End Property

    Public ReadOnly Property IPAddress() As String
        Get
            Return _IPAddress
        End Get
    End Property
    Public ReadOnly Property UserType() As String
        Get
            Return _UserType
        End Get
    End Property
    Public Sub SetConnectionStringByCompanyID(CompanyID As Integer)
        Dim objCompany As New BOCompany
        Dim drCompany As VIEW_MEMBERSHIP_COMPANYRow
        drCompany = objCompany.GetCompanyByID(CompanyID)
        _CompanyName = drCompany.CompanyName
        _PinCode = drCompany.PinCode
        _ConnectionString = drCompany.ConnectionString
    End Sub

End Class
