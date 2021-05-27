using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;

/// <summary>
/// SingleSessionPreparation is used to help ensure
/// users may only have one session active
/// </summary>
public static class SingleSessionPreparation
{
    /// <summary>
    /// Called during LoggedIn event. Need to pass username
    /// as login process not fully completed
    /// </summary>
    public static void CreateAndStoreSessionToken(string userName,bool LastLogout,bool isOnline,string clientip)
    {
        // Will be using the response object several times
        HttpResponse pageResponse = HttpContext.Current.Response;

        // 'session' token
        Guid sessionToken = System.Guid.NewGuid();

        // Get authentication cookie and ticket
        HttpCookie authenticationCookie =
            pageResponse.Cookies[FormsAuthentication.FormsCookieName];
        FormsAuthenticationTicket authenticationTicket =
            FormsAuthentication.Decrypt(authenticationCookie.Value);

        // Create a new ticket based on the existing one that includes the 'session' token in the userData
        FormsAuthenticationTicket newAuthenticationTicket =
            new FormsAuthenticationTicket(
            authenticationTicket.Version,
            authenticationTicket.Name,
            authenticationTicket.IssueDate,
            authenticationTicket.Expiration,
            authenticationTicket.IsPersistent,
            sessionToken.ToString(),
            authenticationTicket.CookiePath);

        // Store session token in Membership comment
        // You may want to store other information in the comment
        // field, if so, you may have to implement some dilimited
        // structure within it, perhaps xml
        
        MembershipUser currentUser = Membership.GetUser(userName);
        if (LastLogout==true)
        {
            //currentUser.Comment = string.Concat(sessionToken.ToString(), '|', HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]);
            currentUser.Comment = sessionToken.ToString();
            Membership.UpdateUser(currentUser);
        }
        else
        {
            if (isOnline == false)
            {
                /*string userip;
                userip=currentUser.Comment.Split('|')[1];
                if (clientip == userip)
                {
                    currentUser.Comment = string.Concat(sessionToken.ToString(), '|', HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"]);
                    Membership.UpdateUser(currentUser);
                }*/

                currentUser.Comment = sessionToken.ToString();
                Membership.UpdateUser(currentUser);
                
            }
        }
        

        // Replace the authentication cookie
        pageResponse.Cookies.Remove(FormsAuthentication.FormsCookieName);

        HttpCookie newAuthenticationCookie = new HttpCookie(
            FormsAuthentication.FormsCookieName,
            FormsAuthentication.Encrypt(newAuthenticationTicket));

        newAuthenticationCookie.HttpOnly = authenticationCookie.HttpOnly;
        newAuthenticationCookie.Path = authenticationCookie.Path;
        newAuthenticationCookie.Secure = authenticationCookie.Secure;
        newAuthenticationCookie.Domain = authenticationCookie.Domain;
        newAuthenticationCookie.Expires = authenticationCookie.Expires;

        pageResponse.Cookies.Add(newAuthenticationCookie);
    }
}