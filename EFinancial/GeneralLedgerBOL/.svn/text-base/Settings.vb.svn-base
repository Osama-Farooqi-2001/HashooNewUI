Imports Comstar.Modules.Common
Namespace My
    
    'This class allows you to handle specific events on the settings class:
    ' The SettingChanging event is raised before a setting's value is changed.
    ' The PropertyChanged event is raised after a setting's value is changed.
    ' The SettingsLoaded event is raised after the setting values are loaded.
    ' The SettingsSaving event is raised before the setting values are saved.
    Partial Friend NotInheritable Class MySettings
        Private Sub MySettings_SettingsLoaded(ByVal sender As Object, ByVal e As System.Configuration.SettingsLoadedEventArgs) Handles Me.SettingsLoaded
            Dim s As MySettings = TryCast(sender, MySettings)
            s.Item("ERPConnectionString") = UserProfileInfo.GetProfile.ConnectionString
            s.Item("ERPMembershipConnectionString") = System.Configuration.ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString
        End Sub
    End Class
End Namespace
