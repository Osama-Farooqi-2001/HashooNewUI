using Financial_Integration.BAL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;

public partial class FinancialIntegration_SetupSupplierWithCOA : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 354;
   
    private FinancialIntBAL objFIB;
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
         Result rst = objFIB.GetStartupData(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));


         

         if ((bool)rst.IsSuccessful == true)
         {
             txtCompany.Text = rst.ResultSet.Tables[0].Rows[0][1].ToString();
             txtCompanyid.Text = rst.ResultSet.Tables[0].Rows[0][0].ToString();


             ddlproperty.DataSource = rst.ResultSet.Tables[3];
             ddlproperty.DataValueField = "Branch_ID";
             ddlproperty.DataTextField = "Branch_Name";
             ddlproperty.DataBind();
             ddlproperty.Items.Insert(0, new ListItem("--- Select ---", "-1"));
             ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();

            
          
         }
         else
         {
             lblError.Text = rst.Message.ToString();

         }
    }

    private void fillGVList()
    {
        if (ddlproperty.SelectedValue != "0")
        {
            lblError.Text = String.Empty;
            Result rst = objFIB.GetGridSupplierRootData(Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(AppUtility.SelectedCompanyID.ToString()));

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                gvSupplier.DataSource = rst.ResultSet.Tables[0];
                gvSupplier.DataMember = rst.ResultSet.Tables[0].TableName;
                gvSupplier.DataBind();
                btnSave.Visible = true;
            }
        }
    }
    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objFIB = new FinancialIntBAL();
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
            Result rst1 = this.objFIB.DeleteSupplierTableData(Convert.ToInt32(ddlproperty.SelectedValue));
            foreach (GridViewRow row in gvSupplier.Rows)
            {
                TextBox txtSupplier_COA_Code = (TextBox)row.FindControl("txtSupplier_COA_Code");
                TextBox txtSupplier_ID = (TextBox)row.FindControl("txtSupplier_ID");
                CheckBox chkisactive = (CheckBox)row.FindControl("chkActive");

                if (txtSupplier_COA_Code.Text != "")
                {
                    Result rst2 = this.objFIB.InsertSupplierTableData(Convert.ToInt32(txtCompanyid.Text), Convert.ToInt32(ddlproperty.SelectedValue.ToString()), Convert.ToInt32(txtSupplier_ID.Text), txtSupplier_COA_Code.Text, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToBoolean(chkisactive.Checked));
                    if ((bool)rst2.IsSuccessful == true)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The records have been saved successfully.');", true);
                        fillGVList();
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
