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

public partial class FinancialIntegration_ItemGroupMappingWIthCOA : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 357;
   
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


             txtProperty.Text = rst.ResultSet.Tables[1].Rows[0][1].ToString();
             txtPropertyid.Text = rst.ResultSet.Tables[1].Rows[0][0].ToString();

             ddlOverGroupCategory.DataSource = rst.ResultSet.Tables[2];
             ddlOverGroupCategory.DataTextField = "Category_Name";
             ddlOverGroupCategory.DataValueField = "Category_ID";
             ddlOverGroupCategory.DataBind();
             ddlOverGroupCategory.Items.Insert(0, new ListItem("-- Select --", "-1"));
         }
         else
         {
             lblError.Text = rst.Message.ToString();

         }
    }
    private void FillgvList()
    {
        if (ddlOverGroupCategory.SelectedValue != "0")
        {
            lblError.Text = String.Empty;
            Result rst = objFIB.GetGridCategoryRootData(Convert.ToInt32(ddlOverGroupCategory.SelectedValue), Convert.ToInt32(AppUtility.SelectedCompanyID.ToString()), Convert.ToInt32(txtPropertyid.Text));

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                gvItemGroup.DataSource = rst.ResultSet.Tables[0];
                gvItemGroup.DataMember = rst.ResultSet.Tables[0].TableName;
                gvItemGroup.DataBind();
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
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        FillgvList();
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            Result rst1 = this.objFIB.DeleteItemGroupTableData(Convert.ToInt32(ddlOverGroupCategory.SelectedValue), Convert.ToInt32(txtPropertyid.Text));
            foreach (GridViewRow row in gvItemGroup.Rows)
            {
                TextBox txtInventory_COA_Code = (TextBox)row.FindControl("txtInventory_COA_Code");
                TextBox txtItemGroupCategory_ID = (TextBox)row.FindControl("txtItemGroupCategory_ID");
                TextBox txtInventory_COA_Title = (TextBox)row.FindControl("txtInventory_COA_Title");
                TextBox txtExpense_COA_Code = (TextBox)row.FindControl("txtExpense_COA_Code");
                TextBox txtExpense_COA_Title = (TextBox)row.FindControl("txtExpense_COA_Title");
                TextBox txtCapex_COA_Code = (TextBox)row.FindControl("txtCapex_COA_Code");
                TextBox txtCapex_COA_Title = (TextBox)row.FindControl("txtCapex_COA_Title");
                CheckBox chkisactive = (CheckBox)row.FindControl("chkActive");

                if (txtInventory_COA_Code.Text != "" || txtExpense_COA_Code.Text != "" ||  txtCapex_COA_Code.Text != "")
                {
                    //long Itemcategoryid = Convert.ToInt32(gvItemGroup.DataKeys[row.RowIndex].Values[0]);
                    Result rst2 = this.objFIB.InsertItemGroupTableData(Convert.ToInt32(txtCompanyid.Text), Convert.ToInt32(txtPropertyid.Text), Convert.ToInt32(ddlOverGroupCategory.SelectedValue.ToString()), Convert.ToInt32(txtItemGroupCategory_ID.Text), txtInventory_COA_Code.Text, txtInventory_COA_Title.Text, txtExpense_COA_Code.Text, txtExpense_COA_Title.Text, txtCapex_COA_Code.Text, txtCapex_COA_Title.Text, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToBoolean(chkisactive.Checked));
                    if ((bool)rst2.IsSuccessful == true)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The records have been saved successfully.');", true);
                        FillgvList();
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
