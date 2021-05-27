using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Modules.Common;

/// <summary>
/// Summary description for CRMPageController
/// </summary>
public class CRMPageControllerUC : System.Web.UI.UserControl
{
    public string CurrentAction
    {
        get
        {
            if (ViewState["CurrentAction"] == null) {
                return string.Empty;
            }
            else
            {
                return ViewState["CurrentAction"].ToString();
            }
        }
        set { ViewState["CurrentAction"] = value; }
    }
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
    protected void Page_Render(object sender, EventArgs e)
    {
        Page.VerifyRenderingInServerForm(this);
    }
    virtual protected void PageLoad(object sender, EventArgs e)
    {
        
    }
    virtual protected void PagePostback(object sender, EventArgs e)
    { }
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                PageLoad(sender, e);
            }
            else
            {
                PagePostback(sender, e);
            }
        }
       
      
        catch{
        }



    }
}