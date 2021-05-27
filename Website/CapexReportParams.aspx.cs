using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CapexReportParams : System.Web.UI.Page
{
    int SOListID = 271;
    //int SOListID = 278;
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightsNew(User.Identity.Name);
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

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }
        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtPurchaseRequestID.Text != string.Empty)
        {
            Random rnd = new Random();
            Session["TransactionID"] = this.txtPurchaseRequestID.Text.Trim();
            //Session["STIToTransactionID"] = (string.IsNullOrEmpty(this.txtToTransactionID.Text.Trim) ? this.txtFromTransactionID.Text.Trim : this.txtToTransactionID.Text.Trim);
            //Session["STIInvoiceNote"] = this.txtInvoiceNote.Text.Trim;
            System.Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, this.GetType(), "click", "window.open('CapexReport.aspx','','resizable=yes,scrollbars,status=yes')", true);
        }
        else
        {
            LblError.Text = "Please enter the Purchase Request ID ";
        }


    }
}