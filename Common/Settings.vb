Imports System.Web
Namespace My
    
    'This class allows you to handle specific events on the settings class:
    ' The SettingChanging event is raised before a setting's value is changed.
    ' The PropertyChanged event is raised after a setting's value is changed.
    ' The SettingsLoaded event is raised after the setting values are loaded.
    ' The SettingsSaving event is raised before the setting values are saved.
    Partial Friend NotInheritable Class MySettings
        ''' <summary>
        ''' Change Membership connectionstring at runtime with web.config connectionstring
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        ''' <remarks></remarks>
        Private Sub MySettings_SettingsLoaded(ByVal sender As Object, ByVal e As System.Configuration.SettingsLoadedEventArgs) Handles Me.SettingsLoaded
            Dim s As MySettings = TryCast(sender, MySettings)
            s.Item("ERPMembershipConnectionString") = System.Configuration.ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString
            If HttpContext.Current.User.Identity.IsAuthenticated Then
                s.Item("ERPConnectionString") = UserProfileInfo.GetProfile.ConnectionString
            End If
        End Sub
    End Class
End Namespace
