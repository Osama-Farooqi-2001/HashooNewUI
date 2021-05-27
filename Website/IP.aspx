<%@ Page Language="VB" %>

<%@ Import Namespace="System.Security.Cryptography" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script runat="server">

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Write("<u>HTTP_VIA:</u> " & HttpContext.Current.Request.ServerVariables("HTTP_VIA") & "</br>")
        Response.Write("<u>HTTP_X_FORWARDED_FOR:</u> " & HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR") & "</br>")
        Response.Write("<u>HTTP_X_FORWARDED_HOST:</u> " & HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_HOST") & "</br>")
        Response.Write("<u>HTTP_X_FORWARDED_SERVER:</u> " & HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_SERVER") & "</br>")
        Response.Write("<u>REMOTE_ADDR:</u> " & HttpContext.Current.Request.ServerVariables("REMOTE_ADDR") & "</br>")
        Response.Write("<u>REMOTE_USER:</u> " & HttpContext.Current.Request.ServerVariables("REMOTE_USER") & "</br>")
        Response.Write("<u>REMOTE_HOST:</u> " & HttpContext.Current.Request.ServerVariables("REMOTE_HOST") & "</br>")
        Response.Write("<u>LOGON_USER:</u> " & HttpContext.Current.Request.ServerVariables("LOGON_USER") & "</br>")
        Response.Write("<u>X-Real-IP:</u> " & HttpContext.Current.Request.ServerVariables("X-Real-IP") & "</br>")
        Response.Write("<u>HTTP_X_COMING_FROM:</u> " & HttpContext.Current.Request.ServerVariables("HTTP_X_COMING_FROM") & "</br>")
        
        'For Each var In Request.ServerVariables
        '    Response.Write(String.Concat(var, ": ", Request.ServerVariables(var), "<br/>"))
        'Next

        
        'Dim hashedBytes As Byte()
        'Dim md5Hasher As New MD5CryptoServiceProvider()
        'Dim encoder As New UTF8Encoding()
        'hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes("123"))
        
    End Sub
</script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    </form>
</body>
</html>
