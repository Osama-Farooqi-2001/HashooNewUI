using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using Security.SecurityDAL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
using SecurityCS.BAL;

public partial class SupplierVersionDetailReport : System.Web.UI.Page
{
    #region "Declaration"
    int BPOChildFormID = 401;
    private MasterSupplierSetupReportBO BPO_BAL;
    int pageSize;
    string SupplierTransactionID = string.Empty;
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
        SupplierTransactionID = Request.QueryString["SuppId"].ToString().Trim();
        txtSupplierId.Text = SupplierTransactionID.Trim();

        fillGVList();    
    }

    private void fillGVList()
    {
        try
        {

            Result rst = BPO_BAL.GetChildSupplierReport(txtSupplierId.Text.Trim(), ddlStatus.SelectedValue);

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
                this.LblError.Text = "";
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message;
            this.LblError.Visible = true;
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
        BPO_BAL = new MasterSupplierSetupReportBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, BPOChildFormID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, BPOChildFormID, "CanView") == false)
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
        
        Result rst = BPO_BAL.GetChildSupplierReportExcel(txtSupplierId.Text.Trim(), ddlStatus.SelectedValue);

        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {                
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "SupplierVersionDetailReport-" + User.Identity.Name +".xls");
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