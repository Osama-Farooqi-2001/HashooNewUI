using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using Security.SecurityDAL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
using Inventory.InventoryBOL;

public partial class IssueRequestVersioning : System.Web.UI.Page
{
    #region "Declaration"
    int IRChildFormID = 409;
    private Receipt_Detail BPO_BAL;
    string IRTransactionID = string.Empty;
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

    private void LoadStartUpData()
    {
        IRTransactionID = Request.QueryString["IRTID"].ToString().Trim();
        txtBPOID.Text = IRTransactionID.Trim();

        fillGVList();
    }
    
    private void fillGVList()
    {
        try
        {           
            Result rst = BPO_BAL.GetChildIRReport(txtBPOID.Text.Trim());

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    return;
                }

                Session["GVTransaction"] = rst.ResultSet.Tables[0];

                gvReport.DataSource = rst.ResultSet.Tables[0];
                gvReport.DataBind();  
            }    
        }
        catch (Exception ex)
        {
            return;
        }
    }
  
    #endregion

    #region "Events"

    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        BPO_BAL = new Receipt_Detail();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, IRChildFormID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, IRChildFormID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }

            LoadStartUpData();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        
        Result rst = BPO_BAL.GetChildIRReportExcel(txtBPOID.Text.Trim());

        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "Issue Request Versioning Report - " + User.Identity.Name +".xls");
            }

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }

    #endregion

}