
Partial Class Inventory_header
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Response.Write("HTTP_VIA " & HttpContext.Current.Request.ServerVariables("HTTP_VIA") & "</br>")
        Response.Write("HTTP_X_FORWARDED_FOR " & HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR") & "</br>")
        Response.Write("REMOTE_ADDR " & HttpContext.Current.Request.ServerVariables("REMOTE_ADDR") & "</br>")
        Response.Write("X-Real-IP " & HttpContext.Current.Request.ServerVariables("X-Real-IP") & "</br>")
        Dim strHostName As String = System.Net.Dns.GetHostName()
        Dim clientIPAddress As String = System.Net.Dns.GetHostAddresses(strHostName).GetValue(1).ToString()
        Response.Write("ClientIP " & clientIPAddress & "</br>")
        Dim ip As String = ""

        If Not HttpContext.Current.Request.ServerVariables("HTTP_VIA") Is Nothing Then
            ip = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")
        Else
            ip = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
        End If
        Response.Write("IP" & ip)
    End Sub

End Class
