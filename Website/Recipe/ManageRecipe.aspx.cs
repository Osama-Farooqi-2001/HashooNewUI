using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Security.SecurityDAL;
using SecurityCS.BAL;
using RecipeCosting.BAL;
using System.Web.Services;
using System.Configuration;
using System.IO;
public partial class Recipe_ManageRecipe : System.Web.UI.Page
{
    #region "Declaration"
    int Form_ID = 321;
    int Recipe_ID = 0;
    decimal UnitPrice = 0;
    string BaseUnit = "";
    private RecipeCostingBO RBO;
    #endregion

    #region Procedure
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
    public void LoadStartupData()
    {
        Result rst = RBO.GetStartUpData(Convert.ToInt32(AppUtility.GetEmployeeID));
        if ((bool)rst.IsSuccessful)
        {
            txtProperty_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Branch_Name"].ToString();
            txtDepartment.Text = rst.ResultSet.Tables[0].Rows[0]["Department_Name"].ToString();
            lblProperty_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Branch_ID"].ToString();
            LblDepartment_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Department_ID"].ToString();


            ddlRecipeGroup.DataSource = rst.ResultSet.Tables[2];
            ddlRecipeGroup.DataValueField = "Restaurant_ID";
            ddlRecipeGroup.DataTextField = "Restaurant_Name";
            ddlRecipeGroup.DataBind();
            ddlRecipeGroup.Items.Insert(0, new ListItem("--Select--", ""));

            ddlUOM.DataSource = rst.ResultSet.Tables[5];
            ddlUOM.DataValueField = "Measurment_Type_ID";
            ddlUOM.DataTextField = "Measurment_Type_Name";
            ddlUOM.DataBind();
            ddlUOM.Items.Insert(0, new ListItem("--Select UoM--", ""));

            ddlPortionSizeUOM.DataSource = rst.ResultSet.Tables[5];
            ddlPortionSizeUOM.DataValueField = "Measurment_Type_ID";
            ddlPortionSizeUOM.DataTextField = "Measurment_Type_Name";
            ddlPortionSizeUOM.DataBind();
            ddlPortionSizeUOM.Items.Insert(0, new ListItem("--Select UoM--", ""));

            ddlStandPortion.DataSource = rst.ResultSet.Tables[5];
            ddlStandPortion.DataValueField = "Measurment_Type_ID";
            ddlStandPortion.DataTextField = "Measurment_Type_Name";
            ddlStandPortion.DataBind();
            ddlStandPortion.Items.Insert(0, new ListItem("--Select UoM--", ""));

            ddlRecipeCategory.DataSource = rst.ResultSet.Tables[8];
            ddlRecipeCategory.DataValueField = "Recipe_Category_ID";
            ddlRecipeCategory.DataTextField = "Recipe_Category";
            ddlRecipeCategory.DataBind();
            ddlRecipeCategory.Items.Insert(0, new ListItem("--Select--", ""));

            HttpContext.Current.Session["Recipe_Suisen"] = rst.ResultSet.Tables[4];
            HttpContext.Current.Session["Recipe_Major_Group"] = rst.ResultSet.Tables[3];
            HttpContext.Current.Session["Prod_Article"] = rst.ResultSet.Tables[6];
            HttpContext.Current.Session["Recipe_Item_Group"] = rst.ResultSet.Tables[7];
            HttpContext.Current.Session["Item_Article_Category"] = rst.ResultSet.Tables[9];
        }
    }

    #endregion

    #region "Event"
    protected void Page_Load(object sender, EventArgs e)
    {
        RBO = new RecipeCostingBO();
        Recipe_ID = Convert.ToInt32(Request.QueryString["Recipe_ID"]);
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, Form_ID);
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

            Boolean readOnly = Convert.ToBoolean(Request.QueryString["viewModeReadOnly"]);
            if (readOnly)
            {
                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

            }
            else
            {

                if (UtilityMethods.IsRightAllowed(UserRights, Form_ID, "CanPrepare") == true && Convert.ToInt32(Request.QueryString["Recipe_ID"]) == 0)
                //User have canPrepare rights
                {
                    rdbArticle.Checked = true;
                    LoadStartupData();
                    Session["RecipeDetailTable"] = null;
                }
                else
                {
                    LoadStartupData();
                    loadData();
                    btnSave.Visible = true;
                    //btnApproved.Visible = true;
                }

            }
        }
    }
    protected void txtItemGroup_TextChanged(object sender, EventArgs e)
    {
        Result rst = RBO.GetItemIDbySupplier(Convert.ToInt32(hdnItemGroup.Value));
        HttpContext.Current.Session["Item_Article_Category"] = rst.ResultSet.Tables[0];
    }
    public DataTable CreateRecipeDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Recipe_Item_Detail_ID");
        dt.Columns.Add("Recipe_ID");
        dt.Columns.Add("Ingredient_Type_ID");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Item_Name");
        dt.Columns.Add("Item_Group_Name");
        dt.Columns.Add("Category_ID");
        dt.Columns.Add("POT_Quantity");
        dt.Columns.Add("Stand_Portion_UoM");
        dt.Columns.Add("UOM");
        dt.Columns.Add("Weight");
        dt.Columns.Add("Cost_of_Sale");
        dt.Columns.Add("Loss_Percentage");
        dt.Columns.Add("Actual_Quantity");
        dt.Columns.Add("Comment");
        dt.Columns.Add("AvgUnitPrice");
        dt.Columns.Add("BaseUnit");
        dt.Columns.Add("CostOfPercent");

        return dt;
    }
    protected void btnAddRecipe_Click(object sender, EventArgs e)
    {
        DataTable dt;

        Page.Validate("Add");

        if (Page.IsValid)
        {
            if (Session["RecipeDetailTable"] == null)
            {
                Session["RecipeDetailTable"] = CreateRecipeDetailTable();
            }
            dt = (DataTable)Session["RecipeDetailTable"];

            DataRow dr = dt.NewRow();
            dr["Item_ID"] = hdnArticleLIst.Value;
            dr["Item_Name"] = txtArticalList.Text;
            dr["Item_Group_Name"] = txtItemGroup.Text;
            dr["Category_ID"] = hdnItemGroup.Value == "" ? "0" : hdnItemGroup.Value;
            dr["POT_Quantity"] = txtPotQty.Text;
            dr["Stand_Portion_UoM"] = ddlStandPortion.SelectedValue;
            dr["UOM"] = ddlStandPortion.SelectedItem.Text;
            dr["Weight"] = txtWeight.Text;

            dr["Loss_Percentage"] = txtLoss.Text == "" ? "0" : txtLoss.Text;
            dr["Actual_Quantity"] = txtActualQty.Text;
            dr["Cost_of_Sale"] = Convert.ToDecimal(txtCostFOSale.Text == "" ? "0" : txtCostFOSale.Text).ToString("0.00");
            //dr["Cost_of_Sale"] = Convert.ToDecimal(txtCostFOSale.Text);

            dr["Comment"] = txtComments.Text;
            dr["Recipe_Item_Detail_ID"] = 1;
            dr["Recipe_ID"] = 0;
            dr["Ingredient_Type_ID"] = 0;

            dr["AvgUnitPrice"] = lblAvgUnitPrice.Text;
            dr["BaseUnit"] = lblBaseUnit.Text;

            var Value = Convert.ToDecimal(txtSaleofCost.Text == "" ? "0" : txtSaleofCost.Text) + Convert.ToDecimal(txtCostFOSale.Text == "" ? "0" : txtCostFOSale.Text);
            txtSaleofCost.Text = Value.ToString("0.00");
            var TotalCal = Convert.ToString(txtCalcNetWeight.Text) == "" ? 0 : Convert.ToDecimal(txtCalcNetWeight.Text);
            var TotalCalNetValue = TotalCal + Convert.ToDecimal(txtWeight.Text);
            txtCalcNetWeight.Text = TotalCalNetValue.ToString();            // Calculate net weight

            var WeightPort = Convert.ToDecimal(txtCalcNetWeight.Text) / Convert.ToDecimal(txtnoofPortion.Text);
            txtCalWeightNet.Text = WeightPort.ToString("###,##0.#0");  //Calculate net weight port

            var totalWeightport = Convert.ToDecimal(txtCalcNetWeight.Text) / Convert.ToDecimal(txtRecipeYield.Text);
            txtWeightPort.Text = totalWeightport.ToString("0.00"); //  weight port

            // var Costofsale = Convert.ToString(txtSaleofCost.Text) == "" ? 0 : Convert.ToDecimal(txtSaleofCost.Text);
            var TotalCostofSale = Convert.ToDecimal(txtSaleofCost.Text == "" ? "0" : txtSaleofCost.Text);
            var alltotalcostofsale = TotalCostofSale / Convert.ToDecimal(txtnoofPortion.Text);
            txtCos.Text = alltotalcostofsale.ToString("###,##0.#0"); // calculate Cost of sale

            


            if (txtSalePrice.Text != "")
            {

                var CalculateCosPer = (Convert.ToDecimal(txtCos.Text) / Convert.ToDecimal(txtSalePrice.Text)) * 100;
                var CalculateCosPerdetail = (Convert.ToDecimal(txtCostFOSale.Text) / Convert.ToDecimal(txtSalePrice.Text)) * 100;
                txtCostPr.Text = CalculateCosPer.ToString("0.00");    // Calcualte COst of Percent
                if (txtCostFOSale.Text == "0.00")
                {
                    dr["CostOfPercent"] = 0;
                }
                else
                {
                    dr["CostOfPercent"] = CalculateCosPerdetail.ToString("0.00");
                }


                var TotalCM = Convert.ToDecimal(txtSalePrice.Text) - Convert.ToDecimal(txtCos.Text);
                txtCM.Text = TotalCM.ToString("###,##0.#0"); // Calculate COst Margin

                var Calculatecostoper = 100 - Convert.ToDecimal(txtCostPr.Text);
                txtCmper.Text = Calculatecostoper.ToString("0.00");
            }


            dt.Rows.Add(dr);
            dt.AcceptChanges();
            Session[("RecipeDetailTable")] = dt;
            gvRecipe.Visible = true;
            gvRecipe.DataSource = Session[("RecipeDetailTable")];
            gvRecipe.DataBind();
            Cleartext();
        }
    }
    protected void txtPotQty_TextChanged(object sender, EventArgs e)
    {
        IngredienWeightCalculation();
        IngredienCOSCalculation();

    }
    protected void loadData()
    {
        
        Result rst = RBO.GetRecipeData(Recipe_ID);
        hdnRecipeID.Value = rst.ResultSet.Tables[0].Rows[0]["Recipe_ID"].ToString();
        txtRecipeNo.Text = rst.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
        ddlRecipeCategory.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Recipe_Category_ID"].ToString();
        txtCUISINE.Text = rst.ResultSet.Tables[0].Rows[0]["Recipe_Cuisine"].ToString();
        hdncusineID.Value = rst.ResultSet.Tables[0].Rows[0]["Recipe_Cuisine_ID"].ToString();
        txtRecipe.Text = rst.ResultSet.Tables[0].Rows[0]["Recipe_Title"].ToString();

        ddlRecipeGroup.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Restaurant_ID"].ToString();

        txtMajorGroup.Text = rst.ResultSet.Tables[0].Rows[0]["Major_Gorup"].ToString();
        hdnRecipeGroup.Value = rst.ResultSet.Tables[0].Rows[0]["Category_ID"].ToString() == "" ? "0" : rst.ResultSet.Tables[0].Rows[0]["Category_ID"].ToString();
        txtProductionLoss.Text = rst.ResultSet.Tables[0].Rows[0]["Production_Loss"].ToString();
        ddlPortionSizeUOM.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Portion_UoM"].ToString();


        txtRecipeYield.Text = rst.ResultSet.Tables[0].Rows[0]["Recipe_Yield"].ToString();
        ddlUOM.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Units_of_Measurement"].ToString();

        txtPortionSize.Text = rst.ResultSet.Tables[0].Rows[0]["Portion_Size"].ToString();


        txtnoofPortion.Text = rst.ResultSet.Tables[0].Rows[0]["Number_of_Portion"].ToString();
        txtProdArticle.Text = "";
        hdnProductItem_ID.Value = "0";
        txtCommentsMaster.Text = rst.ResultSet.Tables[0].Rows[0]["Comment"].ToString();


        //Calculation Master data
        txtCalcNetWeight.Text = rst.ResultSet.Tables[0].Rows[0]["Net_Weight"].ToString(); //Calc. Net Weight 
        txtCalWeightNet.Text = rst.ResultSet.Tables[0].Rows[0]["CalWeightPort"].ToString();   //Calc. Weight/Port   
        txtWeightPort.Text = rst.ResultSet.Tables[0].Rows[0]["WeightPort"].ToString(); //Weight/Port

        txtSalePrice.Text = rst.ResultSet.Tables[0].Rows[0]["Sale_Price"].ToString();    // sale Price

        txtCos.Text = rst.ResultSet.Tables[0].Rows[0]["TotalCostofSale"].ToString();
        txtCostPr.Text = rst.ResultSet.Tables[0].Rows[0]["COSPercent"].ToString();
        txtCM.Text = rst.ResultSet.Tables[0].Rows[0]["CM"].ToString();
        txtCmper.Text = rst.ResultSet.Tables[0].Rows[0]["CMPercent"].ToString();
        lbtnRef.Visible = true;
        lblndetail.Visible = true;
        var companylogo = rst.ResultSet.Tables[0].Rows[0]["Companylogo"].ToString();




        if (rst.ResultSet.Tables[0].Rows[0]["ImageURL"] != null && rst.ResultSet.Tables[0].Rows[0]["ImageURL"].ToString() != "")
        {
            if ((File.Exists(Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString() + rst.ResultSet.Tables[0].Rows[0]["ImageURL"]))))
            {
                imgItem.ImageUrl = ConfigurationManager.AppSettings["RecipeImages"].ToString() + rst.ResultSet.Tables[0].Rows[0]["ImageURL"];
            }
            else
            {
                imgItem.ImageUrl = ConfigurationManager.AppSettings["RecipeImages"].ToString() + "default.png";
            }
        }
        else
        {
            imgItem.ImageUrl = ConfigurationManager.AppSettings["RecipeImages"].ToString() + "default.png";
        }

        hypImgEmployee.CssClass = "fancybox-effects-d";


        Session[("RecipeDetailTable")] = rst.ResultSet.Tables[2];
        gvRecipe.Visible = true;
        gvRecipe.DataSource = Session[("RecipeDetailTable")];
        gvRecipe.DataBind();
    }
    protected void Cleartext()
    {
        txtWeight.Text = "";
        txtActualQty.Text = "";
        hdnArticleLIst.Value = "0";
        txtArticalList.Text = "";
        txtItemGroup.Text = "";
        hdnItemGroup.Value = "0";
        txtPotQty.Text = "";


        txtWeight.Text = "";
        txtLoss.Text = "";
        txtlossPercent.Text = "";
        txtActualQty.Text = "";
        txtCostFOSale.Text = "";
        txtComments.Text = "";
    }

    protected void txtArticalList_TextChanged(object sender, EventArgs e)
    {
        Result rst = RBO.GetCostofSaleValue(Convert.ToInt32(AppUtility.GetEmployeeID), hdnArticleLIst.Value); // Get unit of measurment after comment lifo method
        if (rst.ResultSet.Tables[0].Rows.Count > 0)
        {
            lblUnitOfMeasurement.Text = rst.ResultSet.Tables[0].Rows[0]["Measurement_Type"].ToString();
            lblUnitOfMeasurement.Visible = true;
        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        try
        {
            if (string.IsNullOrEmpty(this.txtRecipeNo.Text))
            {
                Page.Validate("Save");

                if (Page.IsValid == true)
                {
                    lblError.Text = "";
                    if (!string.IsNullOrWhiteSpace(hdnRecipeID.Value))
                    {
                        RBO.Recipe_ID = Convert.ToInt32(hdnRecipeID.Value);
                    }
                    if (this.UploadPictureInsert())
                    {
                        RBO.ItemPic_url = Session["strItemPic"].ToString();
                        RBO.Recipe_Category_ID = Convert.ToInt32(ddlRecipeCategory.SelectedValue);
                        RBO.Recipe_Cuisine_ID = Convert.ToInt32(hdncusineID.Value);
                        RBO.Department_ID = Convert.ToInt32(LblDepartment_ID.Text);
                        RBO.Property_ID = Convert.ToInt32(lblProperty_ID.Text);
                        RBO.Restaurant_ID = Convert.ToInt32(ddlRecipeGroup.SelectedValue);
                        RBO.Category_ID = Convert.ToInt32(hdnRecipeGroup.Value == "" ? 0 : Convert.ToInt32(hdnRecipeGroup.Value));
                        RBO.Comment = txtCommentsMaster.Text.Trim();
                        RBO.Recipe_Yield = Convert.ToDecimal(txtRecipeYield.Text);
                        RBO.Units_of_Measurement = Convert.ToInt32(ddlUOM.SelectedValue);
                        RBO.Portion_Size = Convert.ToDecimal(txtPortionSize.Text);
                        RBO.Number_of_Portion = Convert.ToDecimal(txtnoofPortion.Text);
                        if (txtWeightPort.Text == "")
                        {
                            txtWeightPort.Text = "0";
                        }
                        RBO.Weight = Convert.ToDecimal(txtWeightPort.Text);
                        RBO.Weight_UoM = Convert.ToInt32(ddlPortionSizeUOM.SelectedValue);
                        RBO.Production_Item_ID = hdnProductItem_ID.Value;
                        RBO.Net_Weight = Convert.ToDecimal(txtCalcNetWeight.Text);
                        RBO.Production_Loss = Convert.ToDecimal(txtProductionLoss.Text == "" ? "0" : txtProductionLoss.Text);
                        RBO.Sale_Price = Convert.ToDecimal(txtSalePrice.Text == "" ? "0" : txtSalePrice.Text);
                        RBO.Created_By_ID = Convert.ToInt32(AppUtility.GetEmployeeID);
                        RBO.Recipe_Title = txtRecipe.Text.Trim();




                        rst = RBO.InsertRecord((DataTable)Session["RecipeDetailTable"]);


                        if ((bool)rst.IsSuccessful)
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been saved successfully. " + ("" + " \'); window.location.href=\'../Recipe/ManageRecipe.aspx\'")), true);
                            return;
                        }
                        else
                        {
                            lblError.Text = "Error is occurred Please contact to administrator.";
                            return;
                        }
                    }
                }
            }
            else
            {
                Page.Validate("Save");

                if (Page.IsValid == true)
                {
                    lblError.Text = "";
                    UploadPictureUpdate(imgItem.ImageUrl);
                    RBO.ItemPic_url = Session["strItemPic"].ToString();
                    RBO.Recipe_ID = Convert.ToInt32(hdnRecipeID.Value);
                    RBO.Recipe_Category_ID = Convert.ToInt32(ddlRecipeCategory.SelectedValue);
                    RBO.Recipe_Cuisine_ID = Convert.ToInt32(hdncusineID.Value);
                    RBO.Department_ID = Convert.ToInt32(LblDepartment_ID.Text);
                    RBO.Property_ID = Convert.ToInt32(lblProperty_ID.Text);
                    RBO.Restaurant_ID = Convert.ToInt32(ddlRecipeGroup.SelectedValue);
                    RBO.Category_ID = Convert.ToInt32(hdnRecipeGroup.Value == "" ? 0 : Convert.ToInt32(hdnRecipeGroup.Value));
                    RBO.Comment = txtCommentsMaster.Text.Trim();
                    RBO.Recipe_Yield = Convert.ToDecimal(txtRecipeYield.Text);
                    RBO.Units_of_Measurement = Convert.ToInt32(ddlUOM.SelectedValue);
                    RBO.Portion_Size = Convert.ToDecimal(txtPortionSize.Text);
                    RBO.Number_of_Portion = Convert.ToDecimal(txtnoofPortion.Text);
                    if (txtWeightPort.Text == "")
                    {
                        txtWeightPort.Text = "0";
                    }
                    RBO.Weight = Convert.ToDecimal(txtWeightPort.Text);
                    RBO.Weight_UoM = Convert.ToInt32(ddlPortionSizeUOM.SelectedValue);
                    RBO.Production_Item_ID = hdnProductItem_ID.Value;
                    RBO.Net_Weight = Convert.ToDecimal(txtCalcNetWeight.Text);
                    RBO.Production_Loss = Convert.ToDecimal(txtProductionLoss.Text == "" ? "0" : txtProductionLoss.Text);
                    RBO.Sale_Price = Convert.ToDecimal(txtSalePrice.Text == "" ? "0" : txtSalePrice.Text);
                    RBO.Modified_By_ID = Convert.ToInt32(AppUtility.GetEmployeeID);
                    RBO.Recipe_Title = txtRecipe.Text.Trim();
                    RBO.Active = chkIsActive.Checked;
                    rst = RBO.UpdateRecord((DataTable)Session["RecipeDetailTable"]);

                    if ((bool)rst.IsSuccessful)
                    {
                        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been updated successfully. " + ("" + " \'); window.location.href=\'../../ManageRecipe.aspx\'")), true);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been updated successfully. " + ("" + " \'); window.location.href=\'../Recipe/ManageRecipe.aspx\'")), true);
                        return;
                    }
                    else
                    {
                        lblError.Text = "Error is occurred Please contact to administrator.";
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
        finally
        {
        }
    }
    private bool UploadPictureUpdate(string OldImagePath)
    {
        if (FpEmployeePic.HasFile)
        {
            if (FpEmployeePic.PostedFile.ContentLength <= 2000000000)
            {
                string filename;
                filename = this.txtRecipeNo.Text.Trim() + Path.GetExtension(FpEmployeePic.PostedFile.FileName);
                string savelocation = Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString());
                savelocation = savelocation + filename;
                if ((File.Exists(Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString() + filename)) & filename != "default.png"))
                {
                    File.Delete(Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString() + (filename)));
                    Session["strItemPic"] = filename;
                    FpEmployeePic.PostedFile.SaveAs(savelocation);
                    return true;
                }
                else if ((!File.Exists(Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString() + FpEmployeePic.PostedFile.FileName)) & filename != "default.png"))
                {
                    Session["strItemPic"] = filename;
                    FpEmployeePic.PostedFile.SaveAs(savelocation);
                    return true;
                }
                else if ((filename == "default.png"))
                {
                    lblError.Visible = true;
                    lblError.Text = "Default name is reserved for system use kindly rename the filename and try again.";
                    return false;
                }
            }
            else
            {
                lblError.Text = "Item image size exceeds the limit of 2MB!";
            }
        }
        else
        {
            string[] parts = OldImagePath.Split(new char[] { '/' });
            Session["strItemPic"] = parts.LastOrDefault();
            return true;
        }
        return false;
    }
    //private bool UploadPictureInsert()
    //{
    //    if (FpEmployeePic.HasFile)
    //    {
    //        if (FpEmployeePic.PostedFile.ContentLength <= 2000000000)
    //        {
    //            var path = System.Configuration.ConfigurationManager.AppSettings["RecipeImages"].ToString();
    //            var companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
    //            if (companyid == "1")
    //            {
    //                path += "PSL";
    //            }
    //            else
    //            {
    //                path += "HHL";
    //            }

    //            int count = Directory.GetFiles(path, "*", SearchOption.AllDirectories).Length;
    //            string filename;
    //            filename = (count + 1) + Path.GetExtension(FpEmployeePic.PostedFile.FileName);
    //            Session["strItemPic"] = filename;


    //            string SaveLocation = path + "/" + filename;
    //            FpEmployeePic.PostedFile.SaveAs(SaveLocation);
    //            return true;
    //        }
    //        else
    //        {
    //            //lblerror.Text = "Item image size exceeds the limit of 2MB!";
    //            return false;
    //        }
    //    }
    //    else
    //    {
    //        Session["strItemPic"] = string.Empty;
    //    }
    //    return true;
    //}

    private bool UploadPictureInsert()
    {
        if (FpEmployeePic.HasFile)
        {
            if (FpEmployeePic.PostedFile.ContentLength <= 2000000000)
            {
                string filename;
                var path = System.Configuration.ConfigurationManager.AppSettings["RecipeImages"].ToString();
                DirectoryInfo dir = new DirectoryInfo(Server.MapPath(path));
                FileInfo[] files = dir.GetFiles("*");
                var count = files.Count();
                filename = (count + 1) + Path.GetExtension(FpEmployeePic.PostedFile.FileName);
                Session["strItemPic"] = filename;
                string SaveLocation = Server.MapPath(ConfigurationManager.AppSettings["RecipeImages"].ToString() + filename);
                FpEmployeePic.PostedFile.SaveAs(SaveLocation);
                return true;
            }
            else
            {
                lblError.Text = "Item image size exceeds the limit of 2MB!";
                return false;
            }
        }
        else
        {
            Session["strItemPic"] = string.Empty;
        }
        return true;
    }
    protected void gvRecipe_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt;
        int index = e.RowIndex;
        dt = (DataTable)Session["RecipeDetailTable"];
        if (dt.Rows.Count > 0)
        {
            dt.Rows[index].Delete();
            dt.AcceptChanges();
        }
        gvRecipe.DataSource = dt;
        gvRecipe.DataBind();
    }
    protected void txtSalePrice_TextChanged(object sender, EventArgs e)
    {
        if (txtCos.Text != "")
        {
            var CalculateCosPer = (Convert.ToDecimal(txtCos.Text) / Convert.ToDecimal(txtSalePrice.Text)) * 100;
            txtCostPr.Text = CalculateCosPer.ToString("0.00");    // Calcualte COst of Percent


            var TotalCM = Convert.ToDecimal(txtSalePrice.Text) - Convert.ToDecimal(txtCos.Text);
            txtCM.Text = TotalCM.ToString("###,##0.#0"); // Calculate COst Margin

            var Calculatecostoper = 100 - Convert.ToDecimal(txtCostPr.Text);
            txtCmper.Text = Calculatecostoper.ToString("0.00");
        }
    }
    #endregion

    #region "WebMethod"
    [WebMethod()]
    public static string[] GetRecipeCuisenList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["Recipe_Suisen"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Recipe_Cuisine like  \'%" + (prefixText + ("%\' OR Recipe_Cuisine Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Recipe_Cuisine Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Recipe_Cuisine"].ToString() + " -- " + dvr["Recipe_Cuisine_ID"].ToString(), dvr["Recipe_Cuisine_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }

    [WebMethod()]
    public static string[] GetMajorGroupList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["Recipe_Major_Group"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Category_Name like  \'%" + (prefixText + ("%\' OR Category_Name Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Category_Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Category_Code"].ToString() + "|" + dvr["Category_Name"].ToString(), dvr["Category_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }


    [WebMethod()]
    public static string[] GetProdArticleList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["Prod_Article"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Name like  \'%" + (prefixText + ("%\' OR Item_ID Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + "|" + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }


    [WebMethod()]
    public static string[] GetItemGroupList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["Recipe_Item_Group"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Category_Code like  '%" + prefixText + "%' OR Category_Name Like '%" + prefixText + "%'");
            dv.Sort = "Category_Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Category_Code"].ToString() + " | " + dvr["Category_Name"].ToString(), dvr["Category_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }


    [WebMethod()]
    public static string[] GetArticleList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["Item_Article_Category"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_ID like  \'%" + (prefixText + ("%\' OR Name Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }
    #endregion
    protected void ddlUOM_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlUOM.SelectedItem.Text == "Each")
        {

            txtPortionSize.Enabled = false;
            txtnoofPortion.Enabled = false;
            ddlPortionSizeUOM.SelectedIndex = 1;
            ddlPortionSizeUOM.Enabled = false;
            txtPortionSize.Text = "1";
            txtnoofPortion.Text = txtRecipeYield.Text;
        }
        else
        {
            txtPortionSize.Text = "0";
            ddlPortionSizeUOM.SelectedIndex = 0;
            txtPortionSize.Enabled = true;
            ddlPortionSizeUOM.Enabled = true;
            txtnoofPortion.Text = "0";

        }
    }
    protected void ddlPortionSizeUOM_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlUOM.SelectedValue == ddlPortionSizeUOM.SelectedValue)
        {
            var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / (Convert.ToDecimal(txtPortionSize.Text) * 1000);
            txtnoofPortion.Text = GetNoofPotion.ToString("0.00");
        }
        else
        {
            var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / Convert.ToDecimal(txtPortionSize.Text);
            txtnoofPortion.Text = GetNoofPotion.ToString("0.00");
        }
    }
    protected void txtRecipeYield_TextChanged(object sender, EventArgs e)
    {
        if (ddlPortionSizeUOM.SelectedValue != "" && ddlUOM.SelectedValue != "")
        {
            if (ddlUOM.SelectedValue == ddlPortionSizeUOM.SelectedValue)
            {
                var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / (Convert.ToDecimal(txtPortionSize.Text) * 1000);
                txtnoofPortion.Text = GetNoofPotion.ToString("0.00");

                var netweight = Convert.ToDecimal(txtCalcNetWeight.Text);
                var TotalNetWeight = (netweight / Convert.ToDecimal(txtnoofPortion.Text));
                txtCalWeightNet.Text = TotalNetWeight.ToString("0.00");


                var NetWeightPort = (netweight / Convert.ToDecimal(txtRecipeYield.Text));
                txtWeightPort.Text = NetWeightPort.ToString("0.00");
            }
            else
            {
                var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / Convert.ToDecimal(txtPortionSize.Text);
                txtnoofPortion.Text = GetNoofPotion.ToString("0.00");

                var netweight = Convert.ToDecimal(txtCalcNetWeight.Text);
                var TotalNetWeight = (netweight / Convert.ToDecimal(txtnoofPortion.Text));
                txtCalWeightNet.Text = TotalNetWeight.ToString("0.00");


                var NetWeightPort = (netweight / Convert.ToDecimal(txtRecipeYield.Text));
                txtWeightPort.Text = NetWeightPort.ToString("0.00");
            }
        }
    }
    protected void txtPortionSize_TextChanged(object sender, EventArgs e)
    {
        if (ddlPortionSizeUOM.SelectedValue != "" && ddlUOM.SelectedValue != "")
        {
            if (ddlUOM.SelectedValue == ddlPortionSizeUOM.SelectedValue)
            {
                var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / (Convert.ToDecimal(txtPortionSize.Text) * 1000);
                txtnoofPortion.Text = GetNoofPotion.ToString("0.00");

                var netweight = Convert.ToDecimal(txtCalcNetWeight.Text);
                var TotalNetWeight = (netweight / Convert.ToDecimal(txtnoofPortion.Text));
                txtCalWeightNet.Text = TotalNetWeight.ToString("0.00");


                var NetWeightPort = (netweight / Convert.ToDecimal(txtRecipeYield.Text));
                txtWeightPort.Text = NetWeightPort.ToString("0.00");
            }
            else
            {
                var GetNoofPotion = (Convert.ToDecimal(txtRecipeYield.Text) * 1000) / Convert.ToDecimal(txtPortionSize.Text);
                txtnoofPortion.Text = GetNoofPotion.ToString("0.00");

                var netweight = Convert.ToDecimal(txtCalcNetWeight.Text);
                var TotalNetWeight = (netweight / Convert.ToDecimal(txtnoofPortion.Text));
                txtCalWeightNet.Text = TotalNetWeight.ToString("0.00");


                var NetWeightPort = (netweight / Convert.ToDecimal(txtRecipeYield.Text));
                txtWeightPort.Text = NetWeightPort.ToString("0.00");
            }
        }
    }
    protected void ddlStandPortion_SelectedIndexChanged(object sender, EventArgs e)
    {
        IngredienWeightCalculation();
        IngredienCOSCalculation();
    }
    protected void lbtnRef_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), new Guid().ToString(), "window.open('../Recipe/RecipeReport.aspx?RECTransID=" + txtRecipeNo.Text + "')", true);

    }


    protected void lblndetail_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), new Guid().ToString(), "window.open('../Recipe/RecipeDetailedReport.aspx?RECTransID=" + txtRecipeNo.Text + "')", true);

    }
    protected void txtLoss_TextChanged(object sender, EventArgs e)
    {
        decimal lossPercent = Convert.ToDecimal(txtLoss.Text);
        decimal ActualQty = Convert.ToDecimal(txtActualQty.Text);
        var ActualQuantity = ActualQty + (ActualQty * lossPercent) / 100;
        txtActualQty.Text = ActualQuantity.ToString("0.00");         // actual quantity



        decimal txtCostoFSale = Convert.ToDecimal(txtCostFOSale.Text);
        var Costofsale = txtCostoFSale + (txtCostoFSale * lossPercent) / 100;
        txtCostFOSale.Text = Costofsale.ToString("0.00");   // Cost of sale




    }
    protected void IngredienWeightCalculation()  // Ingredient Weight Calculation
    {
        if (ddlStandPortion.SelectedValue != "")
        {
            Result rst1 = RBO.GetRecipeComConfigValue(ddlStandPortion.SelectedItem.Text);
            if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == true || ddlStandPortion.SelectedItem.Text == lblUnitOfMeasurement.Text) //Is Parent True KG and LTR from recipe comconfig table.
            {
                var weight = Convert.ToDecimal(txtPotQty.Text);                    // KG/ LTR same UOM and Stand Port.
                txtWeight.Text = weight.ToString("0.00");
                txtActualQty.Text = txtPotQty.Text;
            }
            else if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == false)   // is Parent False ML/ Grams 
            {
                var weight = Convert.ToDecimal(txtPotQty.Text) / 1000;    // for Gram and ML
                txtWeight.Text = weight.ToString("0.00");
                txtActualQty.Text = txtPotQty.Text;
            }
        }


    }
    protected void IngredienCOSCalculation()  // Ingredient Cost Calculation
    {

        Result rst = RBO.GetConsistofasperitem(Convert.ToInt32(lblProperty_ID.Text), hdnArticleLIst.Value);

        if (rst.ResultSet.Tables[0].Rows.Count > 0)
        {
            var consistof = rst.ResultSet.Tables[0].Rows[0]["Consists_of_Qty"];
            var Unit_Price = rst.ResultSet.Tables[1].Rows[0]["unitpirce"];
            decimal value = Convert.ToDecimal(Unit_Price);

            lblAvgUnitPrice.Text = value.ToString("0.00");
            lblBaseUnit.Text = rst.ResultSet.Tables[0].Rows[0]["BaseUnit"].ToString();
            Result rst1 = RBO.GetRecipeComConfigValue(lblUnitOfMeasurement.Text);


            if (rst1.ResultSet.Tables[0].Rows.Count > 0)
            {
                if (ddlStandPortion.SelectedItem.Text == lblUnitOfMeasurement.Text)   // Formula One As Per Recipe Specs Sheet.
                {
                    var costofsale = (Convert.ToDecimal(Unit_Price) * Convert.ToDecimal(txtActualQty.Text == "" ? "0" : txtActualQty.Text));
                    txtCostFOSale.Text = costofsale.ToString("0.00");
                }
                else if (ddlStandPortion.SelectedItem.Text != lblUnitOfMeasurement.Text && Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == true) // Formula Two As Per Recipe Specs Sheet.
                {
                    var costofsale = (Convert.ToDecimal(Unit_Price) / Convert.ToDecimal(consistof)) * Convert.ToDecimal(txtActualQty.Text == "" ? "0" : txtActualQty.Text);
                    txtCostFOSale.Text = costofsale.ToString("0.00");

                }
                else if (ddlStandPortion.SelectedItem.Text != lblUnitOfMeasurement.Text && Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == false)
                {  //  Formula Five As Per Recipe Specs Sheet.
                    var costofsale = (Convert.ToDecimal(Unit_Price) * 1000) * Convert.ToDecimal(txtActualQty.Text == "" ? "0" : txtActualQty.Text);
                    txtCostFOSale.Text = costofsale.ToString("0.00");
                }
            }
            else
            {
                Result rst2 = RBO.GetRecipeComConfigValue(ddlStandPortion.SelectedItem.Text);
                if (rst2.ResultSet.Tables[0].Rows.Count > 0)
                {
                    if (ddlStandPortion.SelectedItem.Text != lblUnitOfMeasurement.Text && Convert.ToBoolean(rst2.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == false)  // Formula Three As Per Recipe Specs Sheet.
                    {
                        var costofsale = (Convert.ToDecimal(Unit_Price) / Convert.ToDecimal(consistof)) * Convert.ToDecimal(txtActualQty.Text == "" ? "0" : txtActualQty.Text);
                        txtCostFOSale.Text = costofsale.ToString("0.00");
                    }
                    else if (ddlStandPortion.SelectedItem.Text != lblUnitOfMeasurement.Text && Convert.ToBoolean(rst2.ResultSet.Tables[0].Rows[0]["Is_Parent"]) == true) // Formula Four As Per Recipe Specs Sheet.
                    {
                        var costofsale = (Convert.ToDecimal(Unit_Price) / Convert.ToDecimal(consistof)) * (Convert.ToDecimal(txtActualQty.Text == "" ? "0" : txtActualQty.Text) * 1000);
                        txtCostFOSale.Text = costofsale.ToString("0.00");
                    }
                }


            }


        }



    }
}