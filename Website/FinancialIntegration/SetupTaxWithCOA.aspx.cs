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

public partial class FinancialIntegration_SetupTaxWithCOA : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 355;
   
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
    public void ClearFields()
    {
        txtName.Text = "";
        txtRate.Text = "";
        txtCode.Text = "";
        txtTitle.Text = "";

        chkactive.Checked = true;
        btnSave.Text = "Save";
        lblError.Text = string.Empty;
    }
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
             ddlproperty.Items.Insert(0, new ListItem("All", "-1"));
             ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();

            
          
         }
         else
         {
             lblError.Text = rst.Message.ToString();

         }
    }

    private void fillGVList()
    {
        Result rst = objFIB.GetGridTaxRootData(Convert.ToInt32(ddlproperty.SelectedValue.ToString()));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }


            this.gvTax.Visible = true;
            this.gvTax.DataSource = rst.ResultSet.Tables[0];
            this.gvTax.DataBind();
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private void GridSelection()
    {
        GridViewRow row = gvTax.SelectedRow;
        var datakeys = gvTax.DataKeys;


        txtName.Text = row.Cells[2].Text.Trim() == "&nbsp;" || row.Cells[2].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[2].Text.Trim();
        txtRate.Text = row.Cells[3].Text.Trim() == "&nbsp;" || row.Cells[3].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[3].Text.Trim();
        txtCode.Text = row.Cells[4].Text.Trim() == "&nbsp;" || row.Cells[4].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[4].Text.Trim();
        txtTitle.Text = row.Cells[5].Text.Trim() == "&nbsp;" || row.Cells[5].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[5].Text.Trim(); 
        ddlproperty.SelectedItem.Text = row.Cells[1].Text.Trim();
        ddlproperty.SelectedValue = datakeys[row.RowIndex]["Branch_ID"].ToString();
        this.chkactive.Checked = Convert.ToBoolean(row.Cells[10].Text.Trim() == "Yes" ? true : false);
        btnSave.Text = "Update";

        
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
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanPrepare") == false)
                                {
                                    btnSave.Visible = false;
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
                fillGVList();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        try
        {
            if (Page.IsValid == true)
            {
                if (btnSave.Text == "Save")
                {

                    rst = objFIB.InsertTaxTableData(Convert.ToInt32(txtCompanyid.Text), Convert.ToInt32(ddlproperty.SelectedValue.ToString()), txtName.Text, Convert.ToDecimal(txtRate.Text), txtCode.Text, txtTitle.Text, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToBoolean(chkactive.Checked));
                    if ((bool)rst.IsSuccessful)
                    {

                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The record has been saved successfully.');", true);
                        this.ClearFields();
                        this.fillGVList();
                    }

                    else
                    {
                        lblError.Text = rst.Message.ToString();
                    }

                }
                else if (btnSave.Text == "Update")
                {

                    rst = objFIB.UpdateTaxTableData(Convert.ToInt32(txtCompanyid.Text), Convert.ToInt32(ddlproperty.SelectedValue.ToString()), Convert.ToInt32(gvTax.SelectedDataKey["Tax_Mapping_ID"].ToString().Trim()), txtName.Text, Convert.ToDecimal(txtRate.Text), txtCode.Text, txtTitle.Text, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToBoolean(chkactive.Checked));
                    if ((bool)rst.IsSuccessful)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The record has been updated successfully.');", true);
                        this.ClearFields();
                        this.fillGVList();

                    }
                    else
                    {
                        lblError.Text = rst.Message.ToString();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void gvTax_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridSelection();
      //  txtName.Text = "safasfasfasfasfafa";
    }

    #endregion


    protected void btnView_Click(object sender, EventArgs e)
    {
        fillGVList();
    }
}
