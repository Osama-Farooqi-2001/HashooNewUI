using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Modules.Common;
using Inventory.InventoryBOL;
using Security.SecurityBOL;
using System.Web.Services;
using System.IO;
using System.Data.SqlClient;
using System.Data.OleDb;
using OFAMSService;
using System.Threading;
using InventoryData.BLL;
using System.Configuration;
using System.Web.Security;
using System.Text.RegularExpressions;

public partial class Inventory_Setups_SetupItem : System.Web.UI.Page
{
    #region Declaration
    int FormID = 168;
    private int pageSize = 50;
    private ItemArticleBO IABO;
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

    private void fillddlExpenditureType()
    {
        IABO = new ItemArticleBO();
        Result rst = IABO.fillddlExpenditureType();
        this.ddlExpenditureType.DataSource = rst.ResultSet.Tables[0];
        this.ddlExpenditureType.DataTextField = "Expenditure_Type_Name";
        this.ddlExpenditureType.DataValueField = "Expenditure_Type_ID";
        this.ddlExpenditureType.DataBind();
        this.ddlExpenditureType.Items.Insert(0, new ListItem("--Select--", ""));
    }

    private void fillddlCategoryID()
    {
        IABO = new ItemArticleBO();
        Result rst = IABO.FillddlCategoryData();
        if ((bool)rst.IsSuccessful == true)
        {
            this.ddlCategoryID.Items.Clear();
            int index = 0;
            foreach (DataRow dr in rst.ResultSet.Tables[0].Rows)
            {
                string name = dr["Category_Name"].ToString().Split('|')[0].ToString();
                if (dr["Category_Name"].ToString().Split('|')[0].Trim().ToString() != string.Empty)
                {
                    name = string.Concat(name, " [", dr["Category_Code"], "]");
                    this.ddlCategoryID.Items.Add(new ListItem(name, dr["Category_ID"].ToString()));
                    this.ddlCategoryFind.Items.Add(new ListItem(name, dr["Category_ID"].ToString()));
                }
                else
                {
                    this.ddlCategoryID.Items.Add(new ListItem(name, dr["Category_ID"].ToString()));
                    this.ddlCategoryFind.Items.Add(new ListItem(name, dr["Category_ID"].ToString()));
                }

                index += 1;
            }

            this.ddlCategoryID.Items.Insert(0, new ListItem(" --Select-- ", ""));
            this.ddlCategoryFind.Items.Insert(0, new ListItem("-- All --", "-1"));
        }
        else
        {
            lblerror.Text = rst.Message.ToString();
        }
    }

    private void fillddlMeasurment()
    {
        IABO = new ItemArticleBO();
        Result rst = IABO.fillddlMeasurment();
        this.ddlMeasurementType.DataSource = rst.ResultSet.Tables[0];
        this.ddlMeasurementType.DataTextField = "MEASURMENT_TYPE_Name";
        this.ddlMeasurementType.DataValueField = "MEASURMENT_TYPE_Name";
        this.ddlMeasurementType.DataBind();
    }

    private void fillGridView1(string _strddlFilter, string _strTxtFilter)
    {
        try
        {
            if (String.IsNullOrWhiteSpace(_strddlFilter))
            {
                _strddlFilter = "-1";
            }
            IABO = new ItemArticleBO();
            Result rst = IABO.GetGridViewData(_strTxtFilter, _strddlFilter, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
            if ((bool)rst.IsSuccessful)
            {
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;

                ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
                rst.ResultSet.Tables[1].Rows.Clear();

                ViewState["Page"] = rst.ResultSet.Tables[2].Rows[0][0];
                rst.ResultSet.Tables[2].Rows.Clear();

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                setPages();

                this.GridView1.Visible = true;
                this.GridView1.DataSource = rst.ResultSet.Tables[0];
                this.GridView1.DataBind();

                this.lblerror.Text = "";
            }
            //GridView1.DataSource = rst.ResultSet.Tables[0];
            //GridView1.DataBind();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
        }
    }

    private void txtClear()
    {
        ViewState["RecFound"] = "";
        txtItemID.Text = "";
        this.txtItemID.ReadOnly = false;
        txtItemName.Text = "";
        txtDescription.Text = "";
        txtPartNo.Text = "";
        this.COA_Code.Text = string.Empty;
        ddlCategoryID.SelectedIndex = 0;
        this.ddlMeasurementType.SelectedIndex = 0;
        this.txtlocation.Text = "";
        this.ckbIsActive.Checked = true;
        this.chkIsSerialized.Checked = false;
        this.chkEmployeeTagging.Checked = false;
        rbLocal.Checked = true;
        this.ddlCategoryID.Enabled = true;
        rbImported.Checked = false;
        txtMinimumLevel.Text = "0";
        txtMaximumLevel.Text = "0";
        txtReorderLevel.Text = "0";
        imgItem.ImageUrl = ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + "default.png";
        this.chkbx_IsPerishable.Checked = false;
        this.chkbx_mostfrequentitem.Checked = false;
        this.txtAssetCode.Text = "";
        this.txtAssetCode.Enabled = true;
        this.txtItemName.Text = string.Empty;
        this.ddlExpenditureType.SelectedIndex = 0;
        this.GridView1.DataBind();
        this.txtItem.Text = string.Empty;
        lblerror.Text = "";
    }

    private bool UploadPictureInsert()
    {
        if (FpEmployeePic.HasFile)
        {
            if (FpEmployeePic.PostedFile.ContentLength <= 2000000000)
            {
                string filename;
                filename = this.txtItemID.Text.Trim() + Path.GetExtension(FpEmployeePic.PostedFile.FileName);
                Session["strItemPic"] = filename;
                string SaveLocation = Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + filename);
                FpEmployeePic.PostedFile.SaveAs(SaveLocation);
                return true;
            }
            else
            {
                lblerror.Text = "Item image size exceeds the limit of 2MB!";
                return false;
            }
        }
        else
        {
            Session["strItemPic"] = string.Empty;
        }
        return true;
    }

    private bool UploadPictureUpdate(string OldImagePath)
    {
        if (FpEmployeePic.HasFile)
        {
            if (FpEmployeePic.PostedFile.ContentLength <= 2000000000)
            {
                string filename;
                filename = this.txtItemID.Text.Trim() + Path.GetExtension(FpEmployeePic.PostedFile.FileName);
                string savelocation = Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString());
                savelocation = savelocation + filename;
                if ((File.Exists(Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + filename)) & filename != "default.png"))
                {
                    File.Delete(Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + (filename)));
                    Session["strItemPic"] = filename;
                    FpEmployeePic.PostedFile.SaveAs(savelocation);
                    return true;
                }
                else if ((!File.Exists(Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + FpEmployeePic.PostedFile.FileName)) & filename != "default.png"))
                {
                    Session["strItemPic"] = filename;
                    FpEmployeePic.PostedFile.SaveAs(savelocation);
                    return true;
                }
                else if ((filename == "default.png"))
                {
                    lblerror.Visible = true;
                    lblerror.Text = "Default name is reserved for system use kindly rename the filename and try again.";
                    return false;
                }
            }
            else
            {
                lblerror.Text = "Item image size exceeds the limit of 2MB!";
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

    private void fillData()
    {
        try
        {
            IABO = new ItemArticleBO();
            Result rst = IABO.GetData(this.txtItemID.Text.Trim());

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                string ExpendValue = "";
                ViewState["ItemID"] = txtItemID.Text.Trim();
                ddlCategoryID.SelectedValue = (rst.ResultSet.Tables[0].Rows[0].IsNull("category_id") ? "" : rst.ResultSet.Tables[0].Rows[0]["category_id"].ToString());
                txtItemName.Text = rst.ResultSet.Tables[0].Rows[0]["name"].ToString();
                txtDescription.Text = rst.ResultSet.Tables[0].Rows[0]["Description"].ToString();
                txtPartNo.Text = rst.ResultSet.Tables[0].Rows[0]["Part_No"].ToString();
                //ddlWarehouseID.SelectedValue = (rst.ResultSet.Tables[0].Rows[0].IsNull("warehouse_id") ? "1" : rst.ResultSet.Tables[0].Rows[0]["warehouse_id"].ToString());
                txtMaximumLevel.Text = rst.ResultSet.Tables[0].Rows[0]["Maximum_Level"].ToString();
                txtMinimumLevel.Text = rst.ResultSet.Tables[0].Rows[0]["Minimum_Level"].ToString();
                txtReorderLevel.Text = rst.ResultSet.Tables[0].Rows[0]["Reorder_Level"].ToString();
                ckbIsActive.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Active"]);
                chkIsSerialized.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("Is_Serialized") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Serialized"]));
                this.ddlMeasurementType.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Measurement_Type"].ToString();
                this.txtlocation.Text = (rst.ResultSet.Tables[0].Rows[0].IsNull("Item_Location") ? "" : rst.ResultSet.Tables[0].Rows[0]["Item_Location"].ToString());
                this.COA_Code.Text = (rst.ResultSet.Tables[0].Rows[0].IsNull("COA_Code") ? "" : rst.ResultSet.Tables[0].Rows[0]["COA_Code"].ToString());
                if (rst.ResultSet.Tables[0].Rows[0]["Expenditure_Type_ID"].ToString() == "0")
                {
                    fillddlExpenditureType();
                    ExpendValue = "0";
                }
                else
                {
                    ExpendValue = rst.ResultSet.Tables[0].Rows[0]["Expenditure_Type_ID"].ToString();
                }
                //ddlExpenditureType.SelectedValue = (rst.ResultSet.Tables[0].Rows[0].IsNull("Expenditure_Type_ID") ? "" : rst.ResultSet.Tables[0].Rows[0]["Expenditure_Type_ID"].ToString());                
                ddlExpenditureType.SelectedValue = ExpendValue;
                chkEmployeeTagging.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("Employee_Tagging") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Employee_Tagging"]));
                chkTar.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("Technical_Assessment_Required") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Technical_Assessment_Required"]));
                chkbx_IsPerishable.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("IsPerishable") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["IsPerishable"]));
                chkbx_mostfrequentitem.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("MostFrequentItems") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["MostFrequentItems"]));
                chkStoreItem.Checked = (rst.ResultSet.Tables[0].Rows[0].IsNull("Is_Store_Item") ? false : Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Store_Item"]));
                txtAssetCode.Text = (rst.ResultSet.Tables[0].Rows[0].IsNull("Asset_Code") ? "" : rst.ResultSet.Tables[0].Rows[0]["Asset_Code"].ToString());

                if (rst.ResultSet.Tables[0].Rows[0]["ItemPic_url"] != null && rst.ResultSet.Tables[0].Rows[0]["ItemPic_url"].ToString() != "")
                {
                    if ((File.Exists(Server.MapPath(ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + rst.ResultSet.Tables[0].Rows[0]["ItemPic_url"]))))
                    {
                        imgItem.ImageUrl = ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + rst.ResultSet.Tables[0].Rows[0]["ItemPic_url"];
                    }
                    else
                    {
                        imgItem.ImageUrl = ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + "default.png";
                    }
                }
                else
                {
                    imgItem.ImageUrl = ConfigurationManager.AppSettings["InventoryItemPic"].ToString() + "default.png";
                }

                hypImgEmployee.CssClass = "fancybox-effects-d";
                if (rst.ResultSet.Tables[0].Rows[0]["Item_Type"].ToString() == "L")
                {
                    rbLocal.Checked = true;
                    rbImported.Checked = false;
                }
                else
                {
                    rbImported.Checked = true;
                    rbLocal.Checked = false;
                }

                ViewState["RecFound"] = "1";
                return;
            }

            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert1", "alert('The record does not exist!')", true);
            txtClear();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }

    private string FilterCode(string DBCode)
    {
        if (DBCode != string.Empty)
        {
            string[] str = DBCode.Split('[');
            if (str.Length > 1)
            {
                DBCode = str[1].TrimEnd(']');
                return DBCode;
            }
            else
            {
                return "";
            }
        }

        return "";
    }

    private bool ItemIDExists(string _ItemID)
    {
        try
        {
            IABO = new ItemArticleBO();
            Result rst = IABO.IfExists(_ItemID);
            if ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Count"]) > 0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        return false;
    }

    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / Convert.ToInt32(ViewState["Page"])));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (Int32.Parse(lblCurrentPage.Text) == 0 | Int32.Parse(lbltotalPages.Text) == 0)
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 1)
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 0)
                    {
                        this.btnNext.Enabled = true;
                        this.btnLast.Enabled = true;
                    }
                    else
                    {
                        this.btnNext.Enabled = false;
                        this.btnLast.Enabled = false;
                    }
                }
                else
                {
                    btnPrevious.Enabled = true;
                    btnFirst.Enabled = true;

                }

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text))
                {
                    btnNext.Enabled = false;
                    btnLast.Enabled = false;
                }
                else
                {
                    btnNext.Enabled = true;
                    btnLast.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }

    private void SetEnableDisableControls(Boolean Status)
    {
        this.ddlCategoryID.Enabled = Status;
        this.txtAssetCode.Enabled = Status;
        this.txtItemID.Enabled = Status;
        this.txtItemName.Enabled = Status;
        this.txtDescription.Enabled = Status;
        this.txtPartNo.Enabled = Status;
        this.ddlMeasurementType.Enabled = Status;
        this.ddlExpenditureType.Enabled = Status;
        this.txtlocation.Enabled = Status;
        this.txtMinimumLevel.Enabled = Status;
        this.COA_Code.Enabled = Status;
        this.txtMaximumLevel.Enabled = Status;
        this.txtReorderLevel.Enabled = Status;
        this.rbLocal.Enabled = Status;
        this.rbImported.Enabled = Status;
        this.ckbIsActive.Enabled = Status;
        this.chkIsSerialized.Enabled = Status;
        this.chkEmployeeTagging.Enabled = Status;
        this.chkTar.Enabled = Status;
        this.chkbx_mostfrequentitem.Enabled = Status;
        this.chkbx_IsPerishable.Enabled = Status;
        this.btnSave.Visible = Status;
        this.btnReset.Visible = Status;
        this.chkStoreItem.Enabled = Status;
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

    private void Page_Load(object sender, System.EventArgs e)
    {
        try
        {
            IABO = new ItemArticleBO();
            rfvItemName.Enabled = false;
            rfvItemID.Enabled = false;
            rfvCategoryID.Enabled = false;
            revMaximumLevel.Enabled = false;
            revReorderLevel.Enabled = false;
            rfvMeasurementType.Enabled = true;
            rfvExpenseType.Enabled = true;

            if (!Page.IsPostBack)
            {
                bool blnLogin = false;
                if (UserRights == null)
                {
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];
                            blnLogin = true;
                        }
                        else
                        {
                            Alert.Show("You aren't allowed to access the page!");
                            Response.Redirect("~/default.aspx", true);
                            blnLogin = false;
                        }
                    }
                }
                else
                {
                    blnLogin = true;
                }
                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == true)
                    {
                        this.SetEnableDisableControls(true);
                    }
                    else
                    {
                        //Response.Redirect("~/default.aspx", true);
                        this.SetEnableDisableControls(false);
                    }
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;
                fillGridView1(ddlCategoryFind.SelectedValue, "");
                fillddlCategoryID();
                fillddlMeasurment();
                fillddlExpenditureType();
                this.txtItemID.ReadOnly = false;
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }

    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;

                break;
            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - Convert.ToInt32(ViewState["Page"]);

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + Convert.ToInt32(ViewState["Page"]);

                break;
            case "Last":
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["Page"]) * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        fillGridView1(ddlCategoryFind.SelectedValue, this.txtItem.Text.Trim());
    }

    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        string _ReturnValue;
        string _RetVal;
        string _RetVal2;
        try
        {
            //  temp lock
            this.rfvCategoryID.Enabled = true;
            this.rfvItemID.Enabled = true;
            this.rfvItemName.Enabled = true;
            this.rfvExpenseType.Enabled = true;
            this.revMaximumLevel.Enabled = true;
            this.revReorderLevel.Enabled = true;
            Page.Validate("master");
            if ((Page.IsValid == true))
            {
                string ItemCode = this.txtItemID.Text.Trim();
                if ((ItemIDExists(ItemCode) == false))
                {

                    if ((txtItem.Text.Length > 100))
                    {
                        lblerror.Text = "Item Name length is exceeding must be less then or equal to 100 characters";
                        return;
                    }

                    if (ItemIDExists(ItemCode))
                    {
                        lblerror.Text = "Item ID already exists!";
                        return;
                    }
                    else
                    {
                        Session["strItemPic"] = null;
                        if (this.UploadPictureInsert())
                        {
                            Result rstLastLevel = IABO.GetRootCategoryData(this.ddlCategoryID.SelectedValue);
                            if ((rstLastLevel.ResultSet.Tables[0].Rows.Count > 0))
                            {
                                lblerror.Text = "Please enter Item in last level Category!";
                                return;
                            }

                            int CurrentBalanceID = 0;
                            int BalanceQuantity = 0;
                            int Item_Nature_ID = 1;
                            int Status = 0;
                            int Unitprice = 0;

                            IABO.ItemPic_url = Session["strItemPic"].ToString();
                            IABO.Item_Location = txtlocation.Text.Trim();
                            IABO.Is_Active = ckbIsActive.Checked;
                            IABO.Category_ID = ddlCategoryID.SelectedValue;
                            IABO.Item_ID = ItemCode.ToUpper();
                            IABO.Name = txtItemName.Text.Trim();
                            IABO.Description = txtDescription.Text.Trim();
                            IABO.Part_No = txtPartNo.Text.Trim();
                            IABO.Item_Type = rbLocal.Checked == true ? "L" : "I";
                            IABO.Make_ID = User.Identity.Name;
                            IABO.Minimum_Level = Convert.ToInt32(txtMinimumLevel.Text.Trim());
                            IABO.Maximum_Level = Convert.ToInt32(txtMaximumLevel.Text.Trim());
                            IABO.Reorder_Level = Convert.ToInt32(txtReorderLevel.Text.Trim());
                            IABO.Measurement_Type = this.ddlMeasurementType.SelectedItem.Text;
                            IABO.Is_Serialized = chkIsSerialized.Checked;
                            IABO.COA_Code = COA_Code.Text.Trim();
                            IABO.Expenditure_Type_ID = ddlExpenditureType.SelectedValue;
                            IABO.Asset_Code = txtAssetCode.Text.Trim();
                            IABO.Employee_Tagging = chkEmployeeTagging.Checked;
                            IABO.Technical_Assessment_Required = chkTar.Checked;
                            IABO.MostFrequentItems = chkbx_mostfrequentitem.Checked;
                            IABO.IsPerishable = chkbx_IsPerishable.Checked;
                            IABO.StoreItem = chkStoreItem.Checked;

                            Result rstInsert = IABO.InsertRecord();

                            if ((bool)rstInsert.IsSuccessful)
                            {
                                IABO.Warehouse_ID = "0";
                                IABO.Make_ID = User.Identity.Name;
                                IABO.Item_ID = ItemCode.ToUpper();
                                IABO.UnitPrice = Unitprice;
                                IABO.Status = Status;
                                IABO.Item_Nature_ID = Item_Nature_ID;
                                IABO.CurrentBalanceID = CurrentBalanceID;
                                IABO.BalanceQuantity = BalanceQuantity;
                               // Result rstInsertFinancial = IABO.InsertFinancialRecord();
                                txtClear();
                                fillGridView1("0", "");
                                lblerror.Text = "Record has been saved successfully.";
                            }
                        }
                    }
                }
                else if ((ItemIDExists(ItemCode)))
                {
                    if ((txtItem.Text.Length > 100))
                    {
                        lblerror.Text = "Item Name length is exceeding must be less then or equal to 100 characters";
                        return;
                    }

                    if (this.UploadPictureUpdate(imgItem.ImageUrl))
                    {
                        IABO.ItemPic_url = Session["strItemPic"].ToString();
                        IABO.Item_Location = txtlocation.Text.Trim();
                        IABO.Is_Active = ckbIsActive.Checked;
                        IABO.Category_ID = ddlCategoryID.SelectedValue;
                        IABO.Item_ID = ItemCode.ToUpper();
                        IABO.Name = txtItemName.Text.Trim();
                        IABO.Description = txtDescription.Text.Trim();
                        IABO.Part_No = txtPartNo.Text.Trim();
                        IABO.Item_Type = rbLocal.Checked == true ? "L" : "I";
                        IABO.Make_ID = User.Identity.Name;
                        IABO.Minimum_Level = Convert.ToInt32(txtMinimumLevel.Text.Trim());
                        IABO.Maximum_Level = Convert.ToInt32(txtMaximumLevel.Text.Trim());
                        IABO.Reorder_Level = Convert.ToInt32(txtReorderLevel.Text.Trim());
                        IABO.Measurement_Type = this.ddlMeasurementType.SelectedItem.Text;
                        IABO.Is_Serialized = chkIsSerialized.Checked;
                        IABO.COA_Code = COA_Code.Text.Trim();
                        IABO.Expenditure_Type_ID = ddlExpenditureType.SelectedValue;
                        IABO.Asset_Code = txtAssetCode.Text.Trim();
                        IABO.Employee_Tagging = chkEmployeeTagging.Checked;
                        IABO.Technical_Assessment_Required = chkTar.Checked;
                        IABO.MostFrequentItems = chkbx_mostfrequentitem.Checked;
                        IABO.IsPerishable = chkbx_IsPerishable.Checked;
                        IABO.StoreItem = chkStoreItem.Checked;
                        Result rstUpdate = IABO.UpdateRecord();
                        txtClear();
                        fillGridView1("0", "");
                        lblerror.Text = "Record has been updated successfully.";
                    }
                    else
                    {
                        return;
                    }
                }
                Session["strItemPic"] = null;
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }

    protected void ImgClose_Click(object sender, EventArgs e)
    {
    }

    protected void btnReset_Click(object sender, System.EventArgs e)
    {
        txtClear();
    }

    protected void btnFind_Click(object sender, System.EventArgs e)
    {
        pageSize = 50;
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        fillGridView1(ddlCategoryFind.SelectedValue, this.txtItem.Text.Trim());
    }

    protected void GridView1_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        txtItemID.Text = GridView1.SelectedDataKey.Value.ToString();
        this.txtItemID.ReadOnly = true;
        //this.txtAssetCode.Enabled = false;
        this.ddlCategoryID.Enabled = false;
        fillData();
    }

    protected void ddlCategoryID_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        try
        {
            if (ddlCategoryID.SelectedValue == "")
            {
                txtItemID.Text = "";
            }
            IABO = new ItemArticleBO();
            this.lblerror.Text = "";
            string CategoryCode = FilterCode(this.ddlCategoryID.SelectedItem.Text);
            Result rst = IABO.GetCategoryCodeData(CategoryCode);
            string Code = rst.ResultSet.Tables[0].Rows[0]["Code"].ToString();
            if (CategoryCode == "")
            {
                this.txtItemID.ReadOnly = false;
            }
            else
            {
                string[] str = this.ddlCategoryID.SelectedItem.Text.Split('[').ToArray();
                if (str.Length > 1)
                {
                    string FullCode = "";
                    if (String.IsNullOrWhiteSpace(Code))
                    {
                        FullCode = string.Concat(str[1].Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries)[0], "-").ToString() + "0001";
                    }
                    else
                    {
                        FullCode = string.Concat(str[1].Split(new char[] { '[', ']' }, StringSplitOptions.RemoveEmptyEntries)[0], "-").ToString() + Code;
                    }

                    txtItemID.Text = FullCode;
                    txtItemID.ReadOnly = true;
                }
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = ex.ToString();
        }
    }

    protected void BtnUpload_Click(object sender, EventArgs e)
    {
        UploadPictureInsert();
    }

    protected void OnDataBound(object sender, EventArgs e)
    {
        for (int i = GridView1.Rows.Count - 1; i >= 1; i += -1)
        {
            GridViewRow row = GridView1.Rows[i];
            GridViewRow previousRow = GridView1.Rows[i - 1];
            if (row.Cells[2].Text == previousRow.Cells[2].Text)
            {
                if (previousRow.Cells[2].RowSpan == 0)
                {
                    if (row.Cells[2].RowSpan == 0)
                    {
                        previousRow.Cells[2].RowSpan += 2;
                    }
                    else
                    {
                        previousRow.Cells[2].RowSpan = row.Cells[2].RowSpan + 1;
                    }

                    row.Cells[2].Visible = false;
                }
            }
        }
    }

    protected void btnExport_Click(object sender, System.EventArgs e)
    {
        SqlConnection conn;
        conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["MembershipConnectionString"].ConnectionString;
        conn.Open();
        string strselect;
        strselect = "select Category_ID,Item_ID,Name,Item_Location from UBL_ERP.dbo.INVENTORY_setup_item_master";
        SqlCommand cmd = new SqlCommand(strselect, conn);
        SqlDataAdapter oleda = new SqlDataAdapter();
        oleda.SelectCommand = cmd;
        DataSet ds = new DataSet();
        oleda.Fill(ds, "ManualItem");
        conn.Close();
        GridView gvGrid = new GridView();
        gvGrid.DataSource = ds.Tables[0];
        gvGrid.DataBind();
        GridViewExportUtil.Export("ItemReport.xls", gvGrid);
    }

    protected void imgAssetCode_Click(object sender, System.Web.UI.ImageClickEventArgs e)
    {
        IABO = new ItemArticleBO();
        OFAMSService.OFAMWebExClient clt = new OFAMWebExClient();
        OFAMSService.AssetCategoryViewReqMsg reqMsg = new AssetCategoryViewReqMsg();
        reqMsg.Header = new SOAHeader();
        reqMsg.Header.UserID = "principia.esb";
        reqMsg.Header.Password = "esbprincipia";
        reqMsg.Header.ChannelCode = "";
        OFAMSService.AssetCategory[] AC;
        OFAMSService.AssetCategoryList lst = clt.AssetCategoryView(reqMsg);
        if (lst.Status == "IIB100")
        {
            AC = lst.AssetCategory;
            foreach (OFAMSService.AssetCategory l in AC)
            {
                string major = l.Major;
                string majorDecs = l.MajorDesc;
                string minor = l.Minor;
                string MinorDecs = l.MinorDesc;
                string SubMinor = l.SubMinor;
                string SubMinorDecs = l.SubMinorDesc;
                IABO.Asset_Code_Insert(major, majorDecs, minor, MinorDecs, SubMinor, SubMinorDecs);
            }
        }
        else
        {
            lblerror.Text = lst.StatusDesc;
        }
    }

    #endregion
}