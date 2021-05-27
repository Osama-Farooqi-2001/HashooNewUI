<%@ Application Language="VB" %>

<script runat="server">
    'Protected Sub LoginStatus_LoggingOut(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.LoginCancelEventArgs)
    '    Session.Clear()
    '    Session.Abandon()
    '    Session.RemoveAll()
    '    For Each de As DictionaryEntry In HttpContext.Current.Cache
    '        HttpContext.Current.Cache.Remove(DirectCast(de.Key, String))
    '    Next
    'End Sub
    'Protected Sub Application_PreRequestHandlerExecute(ByVal sender As [Object], ByVal e As EventArgs)
    '    '    ' Let's write a message to show this got fired--- 
    '    If System.Web.HttpContext.Current.Session IsNot Nothing Then
    '        ' Response.Write(("SessionID: " & Session.SessionID.ToString& "Userkey: ") + DirectCast(Session("users"), String))
    '        If Session("UserDetails") IsNot Nothing Then
    '            ' e.g. this is after an initial logon 
    '            Dim strCacheKey As String = DirectCast(Session("UserDetails"), String)
    '            ' Accessing the Cache Item extends the Sliding Expiration automatically 
    '            Dim sUser As String = DirectCast(HttpContext.Current.Cache(strCacheKey), String)
    '            'Else
    '            '    If User.Identity.IsAuthenticated Then
    '            '        For Each de As DictionaryEntry In HttpContext.Current.Cache
    '            '            HttpContext.Current.Cache.Remove(DirectCast(de.Key, String))
    '            '        Next
    '            '    Else
    '            '        If Session("UserDetails") IsNot Nothing Then

    '            '        End If
    '            '    End If
    '        End If
    '    End If
    'End Sub
    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application startup
      
    End Sub
    
    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs on application shutdown
    End Sub
        
    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a new session is startedS
    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when a session ends. 
        ' Note: The Session_End event is raised only when the sessionstate mode
        ' is set to InProc in the Web.config file. If session mode is set to StateServer 
        ' or SQLServer, the event is not raised.
    End Sub
    
      
</script>