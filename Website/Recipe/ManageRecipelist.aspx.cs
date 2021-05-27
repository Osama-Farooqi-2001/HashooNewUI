using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
using SecurityCS.BAL;
using RecipeCosting.BAL;
using System.Web.Services;
using System.Web.Security;

public partial class Recipe_ManageRecipelist : System.Web.UI.Page
{
    #region Declaration

    private RecipeCostingBO RBO;
    int GatePassListFormID = 326;
    #endregion

    #region Procedures



    private void fillGridView1(Int32 majorGroup, Int32 Property, Int32 RecipeCuisine, Int32 RecipeGroup)
    {
        DataSet _myDs;
        try
        {
            string FromDate = null, ToDate = null;
            Result rst;

            if ((((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)) && ((txtToDate.Text != "") && (txtToDate.Text.Length == 10))))
            {
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }
            else if (((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)))
            {
                ToDate = null;
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
            }
            else if (((txtToDate.Text != "") && (txtToDate.Text.Length == 10)))
            {
                FromDate = null;
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }


            rst = RBO.GetRecipeListData(txtRecipe.Text, majorGroup, Property, RecipeCuisine, RecipeGroup, FromDate, ToDate);
            _myDs = rst.ResultSet;
           
          
            gvRecipelist.DataSource = _myDs.Tables[0];
            gvRecipelist.DataBind();

        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
            _myDs = null;
        }
    }

    #endregion

    #region Events
    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
    }

    protected void DataUpload()
    {
        var rst = new Result();
        rst = RBO.FillDataUpload();
        if ((bool)rst.IsSuccessful)
        {
            ddlProperty.DataSource = rst.ResultSet.Tables[0];
            ddlProperty.DataValueField = "Branch_ID";
            ddlProperty.DataTextField = "Branch_Name";
            ddlProperty.DataBind();
            ddlProperty.Items.Insert(0, new ListItem("--Select--", ""));

            ddlRecipeGroup.DataSource = rst.ResultSet.Tables[2];
            ddlRecipeGroup.DataValueField = "Restaurant_ID";
            ddlRecipeGroup.DataTextField = "Restaurant_Name";
            ddlRecipeGroup.DataBind();
            ddlRecipeGroup.Items.Insert(0, new ListItem("--Select--", ""));

            ddlRecipeCuisine.DataSource = rst.ResultSet.Tables[3];
            ddlRecipeCuisine.DataValueField = "Recipe_Cuisine_ID";
            ddlRecipeCuisine.DataTextField = "Recipe_Cuisine";
            ddlRecipeCuisine.DataBind();
            ddlRecipeCuisine.Items.Insert(0, new ListItem("--Select--", ""));

            ddlMajorGroup.DataSource = rst.ResultSet.Tables[1];
            ddlMajorGroup.DataValueField = "Category_ID";
            ddlMajorGroup.DataTextField = "Category_Name";
            ddlMajorGroup.DataBind();
            ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", ""));
        }
    }
    private void Page_Load(object sender, System.EventArgs e)
    {
        RBO = new RecipeCostingBO();
        var rst1 = new Result();
        try
        {
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["InventoryUserRights"] == null))
                {
                    // FROM MASTER SETUP
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name.ToString(), Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
                            blnLogin = true;
                        }
                        else
                        {
                            blnLogin = false;
                        }

                    }

                }
                else
                {
                    blnLogin = true;
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You are not allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../default.aspx\'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["InventoryUserRights"])), GatePassListFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You aren\'t allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../Default.aspx\'</Script>");
                    return;
                }

                if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], GatePassListFormID, "CanPrepare"))
                {
                    this.btnCreate.Enabled = true;
                }
                else
                {
                    this.btnCreate.Enabled = false;
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

                DataUpload();
                rst1 = RBO.GetRecipeListData(null, -1, -1, -1, -1, null, null);
                gvRecipelist.DataSource = rst1.ResultSet.Tables[0];
                gvRecipelist.DataBind();
            }

        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }

    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        Response.Redirect("ManageRecipe.aspx");
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        //if (ddlMajorGroup.SelectedValue == "") {
        //    ddlMajorGroup.SelectedValue = "-1";
        //}
        //if (ddlProperty.SelectedValue == "")
        //{
        //    ddlProperty.SelectedValue = "-1";
        //}
        //if (ddlRecipeCuisine.SelectedValue == "")
        //{
        //    ddlRecipeCuisine.SelectedValue = "-1";
        //}
        //if (ddlRecipeGroup.SelectedValue == "")
        //{
        //    ddlRecipeGroup.SelectedValue = "-1";
        //}
        fillGridView1(Convert.ToString(ddlMajorGroup.SelectedValue) == "" ? -1 : Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToString(ddlProperty.SelectedValue) == "" ? -1 : Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlRecipeCuisine.SelectedIndex) == 0 ? -1: Convert.ToInt32(ddlRecipeCuisine.SelectedIndex), Convert.ToString(ddlRecipeGroup.SelectedValue) == "" ? -1 : Convert.ToInt32(ddlRecipeGroup.SelectedValue));
    }
    #endregion



}