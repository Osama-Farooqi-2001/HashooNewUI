using Procurement_Lib.BAL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;

public partial class Supplier_SupplierCOA : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 399;

    private SupplierIDSCOAMappingBAL SUBB;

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

    #region Procedures

    private void LoadStartUpData()
    {
        Result rst = SUBB.GetStartupData(Convert.ToInt32(AppUtility.GetEmployeeBranchID), Convert.ToInt32(AppUtility.SelectedCompanyID));

        if ((bool)rst.IsSuccessful == true)
        {
            ddlSupplier.DataSource = rst.ResultSet.Tables[0];
            ddlSupplier.DataValueField = "Supplier_ID";
            ddlSupplier.DataTextField = "Supplier_Name";
            ddlSupplier.DataBind();
            ddlSupplier.Items.Insert(0, new ListItem("--Select--", "-1"));
        }
        else
        {
            lblError.Text = rst.Message.ToString();
        }
    }

    private void fillGVList()
    {
        lblError.Text = String.Empty;
        Result rst = SUBB.GetGridSupplierRootData(Convert.ToInt32(ddlSupplier.SelectedValue),Convert.ToInt32(AppUtility.GetEmployeeBranchID),Convert.ToInt32(AppUtility.SelectedCompanyID));

        if (rst.ResultSet.Tables[0].Rows.Count > 0)
        {
            gvSupplier.DataSource = rst.ResultSet.Tables[0];
            gvSupplier.DataMember = rst.ResultSet.Tables[0].TableName;
            gvSupplier.DataBind();
            btnSave.Visible = true;
        }
    }
    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            SUBB = new SupplierIDSCOAMappingBAL();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];


                            if (UserRights != null)
                            {
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanEdit") == false)
                                {
                                    //btnSubmit.Visible = false;
                                }
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanView") == false)
                                {
                                    Response.Redirect("../default.aspx", true);
                                }
                            }
                            else
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                    }
                }
                LoadStartUpData();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        fillGVList();

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            foreach (GridViewRow row in gvSupplier.Rows)
            {
                TextBox txtSupplier_COA_Code = (TextBox)row.FindControl("txtSupplier_COA_Code");
                TextBox txtSupplier_ID = (TextBox)row.FindControl("txtSupplier_ID");
                TextBox txt_SupplierCOA_Code = (TextBox)row.FindControl("txt_SupplierCOA_Code");
                if (txt_SupplierCOA_Code.Text != txtSupplier_COA_Code.Text)
                {
                    if (txtSupplier_COA_Code.Text != "")
                    {

                        Result rst = SUBB.GetExistingCOACode(Convert.ToInt32(ddlSupplier.SelectedValue), txtSupplier_COA_Code.Text.Trim());

                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            lblError.Text = "Supplier COA Code already exists with " + Convert.ToString(rst.ResultSet.Tables[0].Rows[0][0]) + "";
                            return;
                        }

                        Result rst2 = this.SUBB.InsertSupplierTableData(Convert.ToInt32(txtSupplier_ID.Text), txtSupplier_COA_Code.Text.Trim(), User.Identity.Name);
                        if ((bool)rst2.IsSuccessful == true)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been updated successfully.\'); window.location.href='SupplierIDSCOA.aspx'"), true);
                        }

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
