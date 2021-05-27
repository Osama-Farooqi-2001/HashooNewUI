using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SecurityCS.BAL;

public partial class Users_SetupPurchaseOrderSubstitueUser : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 283;
    private PRStatusReportBO PRSRBO;
    #endregion

    #region "Procedure"
    public DataTable UserRights
    {
        get
        {
            return (DataTable)ViewState["UserRights"];
        }
        set
        {
            ViewState["UserRights"] = value;
        }
    }
    #endregion

    #region "Events"

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtUserID.Text = string.Empty;
        txtTransactionID.Text = string.Empty;
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        PRSRBO = new PRStatusReportBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOListID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }
            //UtilityMethods method is used for to check if user have below rights
            //User rights,Form id,View
            //If not then user redirect to default page...
            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }
        }
    }


    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        string[] _ReturnValue = null;
        string _RetVal = null;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSave.Text == "Save")
                {
                    _RetVal = this.PRSRBO.UpdateRecord(txtUserID.Text.Trim(), txtTransactionID.Text.Trim());

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1];
                    }
                    else
                    {
                        lblError.Text = "Record updated successfully!";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    #endregion
}