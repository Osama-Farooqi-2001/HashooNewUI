using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Modules.Common;
using System.Web.Security;

/// <summary>
/// Summary description for CRMPageController
/// </summary>
public class CRMPageController : System.Web.UI.Page
{
    public int CompanyID
    {
        get
        {
            return UserProfileInfo.GetProfile.CompanyID;
        }
    }
    public string UserID
    {
        get
        {
            return Context.User.Identity.Name;
        }
    }
    public string CurrentAction
    {
        get
        {
            if (ViewState["CurrentAction"] == null)
            {
                return string.Empty;
            }
            else
            {
                return ViewState["CurrentAction"].ToString();
            }
        }
        set { ViewState["CurrentAction"] = value; }
    }

    virtual protected void PageLoad(object sender, System.EventArgs e)
    { }
    virtual protected void PagePostback(object sender, System.EventArgs e)
    { }
    protected void Page_Load(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            Response.Redirect("~/login.aspx");
        }

        if (!IsPostBack)
        {
            PageLoad(sender, e);
        }
        else
        {
            PagePostback(sender, e);
        }
    }
}