using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using InventoryData.BLL;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Security;

public partial class ArticleOpeningSetup : System.Web.UI.Page
{
    #region Declaration
    int FormID = 335;
    private ArticleOpeningBO AOBO;

    string CompanyName = string.Empty;

    string ApprovalActionTxt = "An Article Opening Request is pending in your bucket for necessary approval. Details are as follows:";
    string FinalApprovalActionTxt = "Your article opening request has been approved and the article has been added in P2P System. Details are as follows:";
    string DisapprovedActionTxt = "Your article opening request has been Disapproved. Details are as follows:";
    #endregion

    #region Procedure

    public void LoadItemDetailGrid(DataTable dtItemDetail)
    {
        this.gvItemDetail.Visible = true;

        if (dtItemDetail.Rows.Count == 0)
        {
            dtItemDetail.Rows.Add(dtItemDetail.NewRow());
            this.gvItemDetail.DataSource = dtItemDetail;
            this.gvItemDetail.DataBind();
            this.gvItemDetail.Rows[0].Visible = false;
            this.gvItemDetail.Rows[0].Controls.Clear();
            this.gvItemDetail.Rows[0].Cells.Clear();
        }
        else
        {
            this.gvItemDetail.DataSource = dtItemDetail;
            this.gvItemDetail.DataBind();
        }

    }

    public DataTable CreateItemDetailGrid()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("UniqueID", typeof(long));
        dt.Columns.Add("Over_Group");
        dt.Columns.Add("Major_Group");
        dt.Columns.Add("Item_Group");
        dt.Columns.Add("Over_Group_ID");
        dt.Columns.Add("Major_Group_ID");
        dt.Columns.Add("Item_Group_ID");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Article_Name");
        dt.Columns.Add("Description");
        dt.Columns.Add("UoM");
        dt.Columns.Add("UoM_ID");
        dt.Columns.Add("Exp_Type");
        dt.Columns.Add("Exp_Type_ID");
        dt.Columns.Add("Item_Type");
        dt.Columns.Add("Item_Type_ID");
        dt.Columns.Add("Perishable");
        dt.Columns.Add("Most_Frequent");
        dt.Columns.Add("Serialized");
        dt.Columns.Add("Is_Store_Item");
        return dt;
    }

    public void LoadCatalogItemDetail(DataTable dtLoadCatalogItemDetail)
    {
        this.gvItemDetail.Visible = true;

        if (dtLoadCatalogItemDetail.Rows.Count == 0)
        {
            dtLoadCatalogItemDetail.Rows.Add(dtLoadCatalogItemDetail.NewRow());
            //; // add empty row
            this.gvItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvItemDetail.DataBind();
            this.gvItemDetail.Rows[0].Visible = false;
            this.gvItemDetail.Rows[0].Controls.Clear();
            this.gvItemDetail.Rows[0].Cells.Clear();
        }
        else
        {
            this.gvItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvItemDetail.DataBind();
        }

        ViewState["CatalogItemDetailID"] = dtLoadCatalogItemDetail.Rows[dtLoadCatalogItemDetail.Rows.Count - 1]["Catalog_Item_Detail_ID"];

        if (string.IsNullOrEmpty(ViewState["CatalogItemDetailID"].ToString()))
        {
            ViewState["CatalogItemDetailID"] = 0;
        }
    }

    public void ClearFileds()
    {
        txtArticle.Text = string.Empty;
        lblError.Text = string.Empty;
        ddlMajorGroup.SelectedValue = "-1";
        ddlItemGroup.SelectedValue = "-1";
        txtDescription.Text = string.Empty;
        ddlUoM.SelectedValue = "-1";
        ddlExpenseType.SelectedValue = "2";
        ddlItemType.SelectedValue = "L";
        gvItems.DataSource = null;
        gvItemDetail.SelectedIndex = -1;
        btnAdd.Text = "Add";
        chkPerishable.Checked = false;
        chkSerialized.Checked = false;
        chkMostFrequent.Checked = false;
        ChkStoreItem.Checked = false;
        if (!string.IsNullOrEmpty(Request.QueryString["OperationMode"]))
        {
            CollapsiblePanelExtender2.Collapsed = true;
            CollapsiblePanelExtender2.ClientState = "true";
        }
    }

    public void LoadStartupData()
    {
        Result rst = AOBO.GetStartUpData(User.Identity.Name);
        //Session["AMRAttachmentTypeTable"] = rst.ResultSet.Tables[1];

        //---------Property----------
        lblProperty.Text = rst.ResultSet.Tables[0].Rows[0]["Branch_Name"].ToString().Trim();
        lblPropertyID.Text = rst.ResultSet.Tables[0].Rows[0]["Branch_ID"].ToString().Trim();
        //---------------------------

        //---------Department----------
        lblDepartment.Text = rst.ResultSet.Tables[0].Rows[0]["Name"].ToString().Trim();
        lblDepartmentID.Text = rst.ResultSet.Tables[0].Rows[0]["Department_Id"].ToString().Trim();
        //---------------------------

        //---------Over Group----------
        ddlOverGroup.DataSource = rst.ResultSet.Tables[1];
        ddlOverGroup.DataValueField = "Category_ID";
        ddlOverGroup.DataTextField = "Category_Name";
        ddlOverGroup.DataBind();
        ddlOverGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        //---------------------------

        //---------Measurement Type----------
        ddlUoM.DataSource = rst.ResultSet.Tables[2];
        ddlUoM.DataValueField = "MEASURMENT_TYPE_ID";
        ddlUoM.DataTextField = "MEASURMENT_TYPE_Name";
        ddlUoM.DataBind();
        ddlUoM.Items.Insert(0, new ListItem("--Select--", "-1"));
        //---------------------------

        //---------Expense Type----------
        ddlExpenseType.DataSource = rst.ResultSet.Tables[3];
        ddlExpenseType.DataValueField = "Expenditure_Type_ID";
        ddlExpenseType.DataTextField = "Expenditure_Type_Name";
        ddlExpenseType.DataBind();
        ddlExpenseType.Items.Insert(0, new ListItem("--Select--", "-1"));
        ddlExpenseType.SelectedValue = "2";
        //---------------------------

        //---------Item Group Search----------
        ddlItemGroupSearch.DataSource = rst.ResultSet.Tables[4];
        ddlItemGroupSearch.DataValueField = "Category_ID";
        ddlItemGroupSearch.DataTextField = "Category_Name";
        ddlItemGroupSearch.DataBind();
        ddlItemGroupSearch.Items.Insert(0, new ListItem("--Select--", "-1"));
        //---------------------------

        //---------Major Group----------
        ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        //---------------------------

        //---------Item Group----------
        ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        //---------------------------

    }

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

    private void setDefaults()
    {
        this.ddlPreparedBy.Items.Clear();
        this.ddlPreparedBy.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.ddlPreparedBy.Enabled = true;
        txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ddlModifiedBy.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        txtModifiedByDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        txtEffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
    }

    public void fillItemSearchGrid()
    {
        Result rst = AOBO.GetItemSearch(ddlItemGroupSearch.SelectedValue, txtArticleSearch.Text.Trim());

        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            gvItems.DataSource = rst.ResultSet.Tables[0];
            gvItems.DataBind();
        }
    }
    private void LoadArticleOpeninigData(Result rstARO)
    {
        if (rstARO.ResultSet.Tables[0].Rows.Count > 0)
        {
            IsControlVisible(true, ddlModifiedBy, txtModifiedByDate, lblModifiedBy);
            txtRequestID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
            lblPropertyID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Property_ID"].ToString();
            lblProperty.Text = rstARO.ResultSet.Tables[0].Rows[0]["Property"].ToString();
            lblDepartment.Text = rstARO.ResultSet.Tables[0].Rows[0]["Department"].ToString();
            lblDepartmentID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Department_ID"].ToString();
            txtEffectiveDate.Text = string.Format("{0:dd/MM/yyy}", Convert.ToDateTime(rstARO.ResultSet.Tables[0].Rows[0]["Effective_Date"].ToString()));
            ddlStatus.SelectedValue = (Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["Active"]) == true ? "1" : "0");
            ddlOverGroup.SelectedValue = rstARO.ResultSet.Tables[1].Rows[0]["Over_Group_ID"].ToString();
            ViewState["LastApproved"] = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["LastApproved"]);
            hdnCategoryID.Value = rstARO.ResultSet.Tables[1].Rows[0]["Over_Group_ID"].ToString();

            if (Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["LastApproved"]) == true)
            {
                gvItemDetail.Columns[5].Visible = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["LastApproved"]);
            }

            //For refilling Major Group on basis of Over Group
            Result rst = AOBO.GetMajorItemGroup(hdnCategoryID.Value, "1");

            this.ddlMajorGroup.DataSource = rst.ResultSet.Tables[0];
            this.ddlMajorGroup.DataValueField = "Category_ID";
            this.ddlMajorGroup.DataTextField = "Category_Name";
            this.ddlMajorGroup.DataBind();
            this.ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
            //

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString()))
            {
                this.ddlPreparedBy.Items.Clear();
                this.ddlPreparedBy.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Make_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString()));
                this.txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Make_Date"].ToString());
                ViewState["PreparedByEmpID"] = rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString();
            }

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString()))
            {
                this.ddlModifiedBy.Items.Clear();
                this.ddlModifiedBy.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Modified_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString()));
                this.txtModifiedByDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Modified_Date"].ToString());
                ViewState["ModifiedEmpID"] = rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString();
            }

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_User_ID"].ToString()))
            {
                this.ddlApprovedBy1.Items.Clear();
                this.ddlApprovedBy1.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_ID"].ToString()));
                this.txtApprovedDate1.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved1_Date"]);
                //this.chkApproved1By.Checked = true;
                this.chkApproved1By.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_1"]);
                IsControlVisible(true, lblApprovedBy1, ddlApprovedBy1, txtApprovedDate1, chkApproved1By);
                this.lblApprovedBy1.Text = ("Approval 1 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_1"]);
            }
            else
            {
                this.lblApprovedBy1.Text = ("Approval 1 By " + AppUtility.GetEmployeeDesignation);
                this.chkApproved1By.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_1"]);
            }

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_User_ID"].ToString()))
            {
                this.ddlApprovedBy2.Items.Clear();
                this.ddlApprovedBy2.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_ID"].ToString()));
                this.txtApprovedDate2.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved2_Date"]);
                //this.chkApprovedBy2.Checked = true;
                this.chkApprovedBy2.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_2"]);
                IsControlVisible(true, lblApprovedBy2, ddlApprovedBy2, txtApprovedDate2, chkApprovedBy2);
                this.lblApprovedBy2.Text = ("Approval 2 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_2"]);
            }
            else
            {
                lblApprovedBy2.Text = ("Approval 2 By " + AppUtility.GetEmployeeDesignation);
                this.chkApprovedBy2.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_2"]);
            }

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_User_ID"].ToString()))
            {
                this.ddlApprovedBy3.Items.Clear();
                this.ddlApprovedBy3.Items.Add(new System.Web.UI.WebControls.ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_ID"].ToString()));
                this.txtApprovedDate3.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved3_Date"]);
                //this.chkArpprovedBy3.Checked = true;
                this.chkArpprovedBy3.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_3"]);
                this.lblApprovedBy3.Text = ("Approval 3 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_3"]);
                IsControlVisible(true, lblApprovedBy3, ddlApprovedBy3, txtApprovedDate3, chkArpprovedBy3);
            }
            else
            {
                lblApprovedBy3.Text = ("Approval 3 By " + AppUtility.GetEmployeeDesignation);
                this.chkArpprovedBy3.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_3"]);
            }

            if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_User_ID"].ToString()))
            {
                this.ddlApprovedBy4.Items.Clear();
                this.ddlApprovedBy4.Items.Add(new System.Web.UI.WebControls.ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_ID"].ToString()));
                this.txtApprovedDate4.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved4_Date"]);
                this.lblApprovedBy4.Text = ("Approval 4 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_4"]);
                this.chkApprovedBy4.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_4"]);
                IsControlVisible(true, lblApprovedBy4, ddlApprovedBy4, txtApprovedDate4, chkApprovedBy4);

            }
            else
            {
                lblApprovedBy4.Text = ("Approval 4 By " + AppUtility.GetEmployeeDesignation);
                this.chkApprovedBy4.Checked = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["IsApproved_4"]);
            }

            Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = rstARO.ResultSet.Tables[1];

            gvItemDetail.DataSource = rstARO.ResultSet.Tables[1];
            gvItemDetail.DataBind();

            gvForwardSummary.DataSource = rstARO.ResultSet.Tables[2];
            gvForwardSummary.DataBind();

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = "The record couldn't be fetched!";
        }
    }

    //private void LoadArticleOpeninigData(Result rstARO)
    //{
    //    if (rstARO.ResultSet.Tables[0].Rows.Count > 0)
    //    {
    //        IsControlVisible(true, ddlModifiedBy, txtModifiedByDate, lblModifiedBy);
    //        txtRequestID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
    //        lblPropertyID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Property_ID"].ToString();
    //        lblProperty.Text = rstARO.ResultSet.Tables[0].Rows[0]["Property"].ToString();
    //        lblDepartment.Text = rstARO.ResultSet.Tables[0].Rows[0]["Department"].ToString();
    //        lblDepartmentID.Text = rstARO.ResultSet.Tables[0].Rows[0]["Department_ID"].ToString();
    //        txtEffectiveDate.Text = string.Format("{0:dd/MM/yyy}", Convert.ToDateTime(rstARO.ResultSet.Tables[0].Rows[0]["Effective_Date"].ToString()));
    //        ddlStatus.SelectedValue = (Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["Active"]) == true ? "1" : "0");
    //        ddlOverGroup.SelectedValue = rstARO.ResultSet.Tables[1].Rows[0]["Over_Group_ID"].ToString();

    //        hdnCategoryID.Value = rstARO.ResultSet.Tables[1].Rows[0]["Over_Group_ID"].ToString();

    //        if (Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["LastApproved"]) == true)
    //        {
    //            gvItemDetail.Columns[5].Visible = Convert.ToBoolean(rstARO.ResultSet.Tables[0].Rows[0]["LastApproved"]);
    //        }

    //        //For refilling Major Group on basis of Over Group
    //        Result rst = AOBO.GetMajorItemGroup(hdnCategoryID.Value, "1");

    //        this.ddlMajorGroup.DataSource = rst.ResultSet.Tables[0];
    //        this.ddlMajorGroup.DataValueField = "Category_ID";
    //        this.ddlMajorGroup.DataTextField = "Category_Name";
    //        this.ddlMajorGroup.DataBind();
    //        this.ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
    //        //

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString()))
    //        {
    //            this.ddlPreparedBy.Items.Clear();
    //            this.ddlPreparedBy.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Make_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString()));
    //            this.txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Make_Date"].ToString());
    //            ViewState["PreparedByEmpID"] = rstARO.ResultSet.Tables[0].Rows[0]["Make_Emp_ID"].ToString();
    //        }

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString()))
    //        {
    //            this.ddlModifiedBy.Items.Clear();
    //            this.ddlModifiedBy.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Make_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString()));
    //            this.txtModifiedByDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Modified_Date"].ToString());
    //            ViewState["ModifiedEmpID"] = rstARO.ResultSet.Tables[0].Rows[0]["Modified_Emp_ID"].ToString();
    //        }

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_User_ID"].ToString()))
    //        {
    //            this.ddlApprovedBy1.Items.Clear();
    //            this.ddlApprovedBy1.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved1_By_ID"].ToString()));
    //            this.txtApprovedDate1.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved1_Date"]);
    //            this.chkApproved1By.Checked = true;
    //            IsControlVisible(true, lblApprovedBy1, ddlApprovedBy1, txtApprovedDate1, chkApproved1By);
    //            this.lblApprovedBy1.Text = ("Approval 1 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_1"]);
    //        }
    //        else
    //        {
    //            this.lblApprovedBy1.Text = ("Approval 1 By " + AppUtility.GetEmployeeDesignation);
    //        }

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_User_ID"].ToString()))
    //        {
    //            this.ddlApprovedBy2.Items.Clear();
    //            this.ddlApprovedBy2.Items.Add(new ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved2_By_ID"].ToString()));
    //            this.txtApprovedDate2.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved2_Date"]);
    //            this.chkApprovedBy2.Checked = true;
    //            IsControlVisible(true, lblApprovedBy2, ddlApprovedBy2, txtApprovedDate2, chkApprovedBy2);
    //            this.lblApprovedBy2.Text = ("Approval 2 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_2"]);
    //        }
    //        else
    //        {
    //            lblApprovedBy2.Text = ("Approval 2 By " + AppUtility.GetEmployeeDesignation);
    //        }

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_User_ID"].ToString()))
    //        {
    //            this.ddlApprovedBy3.Items.Clear();
    //            this.ddlApprovedBy3.Items.Add(new System.Web.UI.WebControls.ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved3_By_ID"].ToString()));
    //            this.txtApprovedDate3.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved3_Date"]);
    //            this.chkArpprovedBy3.Checked = true;
    //            this.lblApprovedBy3.Text = ("Approval 3 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_3"]);
    //            IsControlVisible(true, lblApprovedBy3, ddlApprovedBy3, txtApprovedDate3, chkArpprovedBy3);
    //        }
    //        else
    //        {
    //            lblApprovedBy3.Text = ("Approval 3 By " + AppUtility.GetEmployeeDesignation);
    //        }

    //        if (!string.IsNullOrEmpty(rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_User_ID"].ToString()))
    //        {
    //            this.ddlApprovedBy4.Items.Clear();
    //            this.ddlApprovedBy4.Items.Add(new System.Web.UI.WebControls.ListItem(rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_User_ID"].ToString(), rstARO.ResultSet.Tables[0].Rows[0]["Approved4_By_ID"].ToString()));
    //            this.txtApprovedDate4.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rstARO.ResultSet.Tables[0].Rows[0]["Approved4_Date"]);
    //            this.lblApprovedBy4.Text = ("Approval 4 By " + rstARO.ResultSet.Tables[0].Rows[0]["Designation_Approval_4"]);
    //            IsControlVisible(true, lblApprovedBy4, ddlApprovedBy4, txtApprovedDate4, chkApprovedBy4);

    //        }
    //        else
    //        {
    //            lblApprovedBy4.Text = ("Approval 4 By " + AppUtility.GetEmployeeDesignation);
    //        }

    //        Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = rstARO.ResultSet.Tables[1];

    //        gvItemDetail.DataSource = rstARO.ResultSet.Tables[1];
    //        gvItemDetail.DataBind();

    //        gvForwardSummary.DataSource = rstARO.ResultSet.Tables[2];
    //        gvForwardSummary.DataBind();

    //        this.lblError.Text = "";
    //    }
    //    else
    //    {
    //        this.lblError.Visible = true;
    //        this.lblError.Text = "The record couldn't be fetched!";
    //    }
    //}

    private void RemoveSession() // ' Remove All Session Value into All Session Variable
    {
        Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = null;
        Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = CreateItemDetailGrid();
    }

    private void IsControlEnable(Boolean Status, params object[] Controls)
    {
        bool isEmpty = !Controls.Any();
        if (isEmpty)
        {
            lblError.Text = "No web controls define.";
        }
        else
        {
            foreach (Control con in Controls)
            {
                if (con is WebControl)
                {
                    WebControl control = (WebControl)con;
                    control.Enabled = Status;
                }
            }
        }
    }

    private void IsControlVisible(Boolean Status, params object[] Controls)
    {
        bool isEmpty = !Controls.Any();
        if (isEmpty)
        {
            lblError.Text = "No web controls define.";
        }
        else
        {
            foreach (Control con in Controls)
            {
                if (con is WebControl)
                {
                    WebControl control = (WebControl)con;
                    control.Visible = Status;
                }
            }
        }
    }

    private void GridSelection() //For Grid View Selection
    {
        GridViewRow row = gvItemDetail.SelectedRow;
        var datakeys = gvItemDetail.DataKeys;
        Result rst;

        //For refilling Major Group on basis of Over Group
        rst = AOBO.GetMajorItemGroup(datakeys[row.RowIndex]["Over_Group_ID"].ToString(), "1");

        this.ddlMajorGroup.DataSource = rst.ResultSet.Tables[0];
        this.ddlMajorGroup.DataValueField = "Category_ID";
        this.ddlMajorGroup.DataTextField = "Category_Name";
        this.ddlMajorGroup.DataBind();
        this.ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        //

        //For refilling Item Group on basis of Major Group
        rst = AOBO.GetMajorItemGroup(datakeys[row.RowIndex]["Major_Group_ID"].ToString(), "2");
        this.ddlItemGroup.DataSource = rst.ResultSet.Tables[0];
        this.ddlItemGroup.DataValueField = "Category_ID";
        this.ddlItemGroup.DataTextField = "Category_Name";
        this.ddlItemGroup.DataBind();
        this.ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1")); ;
        //

        this.ddlOverGroup.SelectedValue = datakeys[row.RowIndex]["Over_Group_ID"].ToString();
        this.ddlMajorGroup.SelectedValue = datakeys[row.RowIndex]["Major_Group_ID"].ToString();
        this.ddlItemGroup.SelectedValue = datakeys[row.RowIndex]["Item_Group_ID"].ToString();
        this.txtArticle.Text = row.Cells[6].Text.Trim();
        this.txtDescription.Text = row.Cells[7].Text.Trim() == "&nbsp;" || row.Cells[7].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[7].Text.Trim();
        this.ddlUoM.SelectedValue = datakeys[row.RowIndex]["UoM_ID"].ToString();
        this.ddlExpenseType.SelectedValue = datakeys[row.RowIndex]["Exp_Type_ID"].ToString();
        this.ddlItemType.SelectedValue = datakeys[row.RowIndex]["Item_Type_ID"].ToString();
        this.chkPerishable.Checked = Convert.ToBoolean(row.Cells[11].Text.Trim() == "Yes" ? true : false);
        this.chkMostFrequent.Checked = Convert.ToBoolean(row.Cells[12].Text.Trim() == "Yes" ? true : false);
        this.chkSerialized.Checked = Convert.ToBoolean(row.Cells[13].Text.Trim() == "Yes" ? true : false);
        this.ChkStoreItem.Checked = Convert.ToBoolean(row.Cells[14].Text.Trim() == "Yes" ? true : false);

        IsControlEnable(true, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType);
        IsControlVisible(true, btnAdd);

        btnAdd.Text = "Update";

        CollapsiblePanelExtender2.Collapsed = false;
        CollapsiblePanelExtender2.ClientState = "false";
    }

    private void sendMail(string Transaction_ID, string EmailTo, string ActionText)
    {
        try
        {
            string Subject = string.Empty;
            string Prefix = AppUtility.SelectedCompanyID;
            if ((Prefix == "1"))
                CompanyName = "Pakistan Services Limited";
            else
                CompanyName = "Hashwani Hotels Limited";

            string[] MailBody = new string[10];

            EmailFormating EmailFormating = new EmailFormating();

            Subject = "P2P-Article Request ID:" + Transaction_ID;
            MailBody[0] = "Respected User,";
            MailBody[1] = ActionText.ToString().Trim();
            MailBody[2] = "Article Request ID: ";
            MailBody[3] = Transaction_ID;
            MailBody[4] = "Over Group: ";
            MailBody[5] = ddlOverGroup.SelectedItem.ToString().Trim();
            MailBody[6] = "Please click following link to view details of Article Opening Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";
            MailBody[7] = CompanyName;


            EmailFormating.SendEmail(EmailTo, Subject, MailBody, 9, string.Empty, Transaction_ID.ToString().Trim());
            AOBO.InsertEmailLogs(FormID, Transaction_ID, Convert.ToInt32(AppUtility.GetEmployeeID), EmailTo, 'E', 'E');
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }


    #endregion

    #region EnableNDisableApproval
    private void EnableNDisableApproval_1()
    {
        Boolean Editable = false;
        this.ddlApprovedBy1.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApprovedDate1.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        IsControlVisible(true, this.ddlApprovedBy1, this.txtApprovedDate1, this.lblApprovedBy1, this.btnSave, this.btnReset, this.btnDisApproved); //For visiblility of approval 1
        IsControlVisible(false, this.lblApprovedBy2, this.ddlApprovedBy2, this.txtApprovedDate2, this.ddlApprovedBy3, this.txtApprovedDate2, this.lblApprovedBy3, this.txtApprovedDate3); //For invisibiliy of other approval 
        IsControlEnable(false, this.ddlApprovedBy1, txtApprovedDate1, chkApproved1By);
        this.ApprovalSequence_1.Text = "1";
        Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(hdnCategoryID.Value), Convert.ToInt32(ddlPreparedBy.SelectedValue));
        if (Convert.ToBoolean(rstApproval.IsSuccessful))
        {
            if (rstApproval.ResultSet.Tables[0].Rows.Count > 0)
            {
                Editable = Convert.ToBoolean(rstApproval.ResultSet.Tables[0].Rows[0]["Is_Editable"]);
                ViewState["LastApproved"] = rstApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"];
                IsControlEnable(Editable, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType, txtModifiedByDate, ddlModifiedBy, lblModifiedBy);
                IsControlVisible(Editable, btnAdd);
                gvItemDetail.Columns[0].Visible = Editable;
                gvItemDetail.Columns[1].Visible = Editable;
            }
        }
    }
    private void EnableNDisableApproval_2()
    {
        bool Editable = false;
        ViewState["LastApproved"] = false;
        this.ddlApprovedBy2.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApprovedDate2.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        IsControlVisible(true, this.ddlApprovedBy1, this.txtApprovedDate1, this.lblApprovedBy1, this.ddlApprovedBy2, this.txtApprovedDate2, this.lblApprovedBy2, btnSave, btnDisApproved, btnReset); //For visiblility of approval 2
        IsControlVisible(false, this.lblApprovedBy3, this.txtApprovedDate3, this.ddlApprovedBy3, this.lblApprovedBy4, this.txtApprovedDate4, this.ddlApprovedBy4);
        IsControlEnable(false, this.ddlApprovedBy1, this.txtApprovedDate1, chkApproved1By, this.ddlApprovedBy2, this.txtApprovedDate2, chkApprovedBy2);

        this.ApprovalSequence_1.Text = "2";
        Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(hdnCategoryID.Value), Convert.ToInt32(ddlPreparedBy.SelectedValue));
        if (Convert.ToBoolean(rstApproval.IsSuccessful))
        {
            if (rstApproval.ResultSet.Tables[0].Rows.Count > 0)
            {
                Editable = Convert.ToBoolean(rstApproval.ResultSet.Tables[0].Rows[0]["Is_Editable"]);
                ViewState["LastApproved"] = rstApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"];
                IsControlEnable(Editable, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType, txtModifiedByDate, ddlModifiedBy, lblModifiedBy);
                IsControlVisible(Editable, btnAdd);
                gvItemDetail.Columns[0].Visible = Editable;
                gvItemDetail.Columns[1].Visible = Editable;
            }
        }
    }
    private void EnableNDisableApproval_3()
    {
        bool Editable = false;
        ViewState["LastApproved"] = false;
        this.ddlApprovedBy3.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApprovedDate3.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);

        IsControlVisible(true, this.ddlApprovedBy1, this.txtApprovedDate1, this.lblApprovedBy1, this.ddlApprovedBy2, this.txtApprovedDate2, this.lblApprovedBy2, this.ddlApprovedBy3, this.txtApprovedDate3, this.lblApprovedBy3, btnSave, btnDisApproved, btnReset); //For visiblility of approval 2
        IsControlVisible(false, this.lblApprovedBy4, this.txtApprovedDate4, this.ddlApprovedBy4);


        this.ApprovalSequence_1.Text = "3";
        Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(hdnCategoryID.Value), Convert.ToInt32(ddlPreparedBy.SelectedValue));
        if (Convert.ToBoolean(rstApproval.IsSuccessful))
        {
            if (rstApproval.ResultSet.Tables[0].Rows.Count > 0)
            {
                Editable = Convert.ToBoolean(rstApproval.ResultSet.Tables[0].Rows[0]["Is_Editable"]);
                ViewState["LastApproved"] = rstApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"];
                IsControlEnable(Editable, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType, txtModifiedByDate, ddlModifiedBy, lblModifiedBy);
                IsControlVisible(Editable, btnAdd);
                gvItemDetail.Columns[0].Visible = Editable;
                gvItemDetail.Columns[1].Visible = Editable;
            }
        }
    }
    private void EnableNDisableApproval_4()
    {
        bool Editable = false;
        ViewState["LastApproved"] = false;
        this.ddlApprovedBy4.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApprovedDate4.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);

        IsControlVisible(true, this.ddlApprovedBy1, this.txtApprovedDate1, this.lblApprovedBy1, this.ddlApprovedBy2, this.txtApprovedDate2, this.lblApprovedBy2, this.ddlApprovedBy3, this.txtApprovedDate3, this.lblApprovedBy3, this.ddlApprovedBy4, this.txtApprovedDate4, this.lblApprovedBy4, btnSave, btnDisApproved, btnReset); //For visiblility of approval 2

        this.ApprovalSequence_1.Text = "4";
        Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(hdnCategoryID.Value), Convert.ToInt32(ddlPreparedBy.SelectedValue));
        if (Convert.ToBoolean(rstApproval.IsSuccessful))
        {
            if (rstApproval.ResultSet.Tables[0].Rows.Count > 0)
            {
                Editable = Convert.ToBoolean(rstApproval.ResultSet.Tables[0].Rows[0]["Is_Editable"]);
                ViewState["LastApproved"] = rstApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"];
                IsControlEnable(Editable, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType, txtModifiedByDate, ddlModifiedBy, lblModifiedBy);
                IsControlVisible(Editable, btnAdd);
                gvItemDetail.Columns[0].Visible = Editable;
                gvItemDetail.Columns[1].Visible = Editable;
            }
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

    protected void Page_Load(object sender, EventArgs e)
    {

        AOBO = new ArticleOpeningBO();
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightsNew(User.Identity.Name);

        if (!IsPostBack)
        {
            if (UserRights == null)
            {
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        Session["ArticleOPUserRights"] = rst.ResultSet.Tables[0];

                        if (UserRights != null)
                        {
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                btnSave.Visible = false;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                        else
                        {
                            Response.Redirect("../../default4.aspx", true);
                        }
                    }
                }
            }
            Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = CreateItemDetailGrid();
            setDefaults();
            LoadStartupData();
            CollapsiblePanelExtender2.Collapsed = false;
            CollapsiblePanelExtender2.ClientState = "false";

            if (Request.QueryString["OperationMode"] == "Edit")
            {
                if (!string.IsNullOrEmpty(Request.QueryString["ArticleRequestID"].ToString()))
                {
                    //For replace querystring purposes
                    this.hdnRoutingID.Value = Request.QueryString["ArticleRequestID"].ToString().Trim();
                    this.hdnRoutingSentTo.Value = Request.QueryString["SentTo"].ToString().Trim();
                    //

                    IsControlEnable(false, ddlOverGroup, ddlMajorGroup, ddlItemGroup, txtArticle, txtDescription, ddlUoM, ddlExpenseType, chkPerishable, chkMostFrequent, chkSerialized, ChkStoreItem, ddlItemType, txtModifiedByDate, ddlModifiedBy, lblModifiedBy);
                    IsControlVisible(true, txtRequestID, lblRequestID);
                    IsControlVisible(false, btnAdd, btnSave, btnReset, btnDisApproved);
                    gvItemDetail.Columns[0].Visible = false;
                    gvItemDetail.Columns[1].Visible = false;
                    CollapsiblePanelExtender2.Collapsed = true;
                    CollapsiblePanelExtender2.ClientState = "true";
                    pnlCollapsible_Routing.Visible = true;

                    btnSave.Text = "Approve";

                    rst = AOBO.GetARData(Convert.ToInt32(hdnRoutingID.Value));

                    LoadArticleOpeninigData(rst);


                    if ((this.ddlApprovedBy1.Items.Count == 0) && (UtilityMethods.IsRightAllowed((DataTable)Session["ArticleOPUserRights"], FormID, "CanApprove1")) && (User.Identity.Name == hdnRoutingSentTo.Value) && Convert.ToBoolean(ViewState["LastApproved"]) == false)
                    {
                        EnableNDisableApproval_1();
                    }
                    else if ((this.ddlApprovedBy2.Items.Count == 0) && (UtilityMethods.IsRightAllowed((DataTable)Session["ArticleOPUserRights"], FormID, "CanApprove2")) && (User.Identity.Name == hdnRoutingSentTo.Value) && Convert.ToBoolean(ViewState["LastApproved"]) == false)
                    {
                        EnableNDisableApproval_2();
                    }
                    else if ((this.ddlApprovedBy3.Items.Count == 0) && (UtilityMethods.IsRightAllowed((DataTable)Session["ArticleOPUserRights"], FormID, "CanApprove3")) && (User.Identity.Name == hdnRoutingSentTo.Value) && Convert.ToBoolean(ViewState["LastApproved"]) == false)
                    {
                        EnableNDisableApproval_3();
                    }
                    else if ((this.ddlApprovedBy4.Items.Count == 0) && (UtilityMethods.IsRightAllowed((DataTable)Session["ArticleOPUserRights"], FormID, "CanApprove4")) && (User.Identity.Name == hdnRoutingSentTo.Value) && Convert.ToBoolean(ViewState["LastApproved"]) == false)
                    {
                        EnableNDisableApproval_4();
                    }
                    else
                    {
                        //in case of view right
                        IsControlVisible(false, btnAdd, btnSave, btnDisApproved, btnReset);
                    }
                }
            }
        }
    }
    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/"
                        + (sp[0] + ("/" + sp[2])))));
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        Button btnsave = (Button)sender;
        try
        {

            if (string.IsNullOrEmpty(this.txtRequestID.Text))
            {
                if (gvItemDetail.Rows.Count > 0)
                {
                    DataTable dtdetail = default(DataTable);
                    Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(ddlOverGroup.SelectedValue), Convert.ToInt32(ddlPreparedBy.SelectedValue));

                    if (rstApproval.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(rstApproval.ResultSet.Tables[0].Rows[0]["Employee_ID"].ToString()))
                        {
                            lblError.Text = "";
                            AOBO.BranchID = Convert.ToInt32(lblPropertyID.Text.Trim());
                            AOBO.DepartmentID = Convert.ToInt32(lblDepartmentID.Text.Trim());
                            AOBO.EffectiveDate = DateTime.Now;
                            AOBO.MakeID = Convert.ToInt32(AppUtility.GetEmployeeID);
                            AOBO.UserID = User.Identity.Name;
                            AOBO.FormID = FormID;
                            AOBO.ActivityTypeID = 1;
                            AOBO.RoutingReasonID = 1;
                            AOBO.SentToID = Convert.ToInt32(rstApproval.ResultSet.Tables[0].Rows[0]["Employee_ID"]);
                            AOBO.SentToType = "E";
                            AOBO.Comments = txtSendingReasonEdit.Text;
                            dtdetail = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
                            dtdetail.Columns.Remove("UniqueID");
                            dtdetail.Columns.Remove("Over_Group");
                            dtdetail.Columns.Remove("Major_Group");
                            dtdetail.Columns.Remove("Item_Group");
                            dtdetail.Columns.Remove("Item_ID");
                            dtdetail.Columns.Remove("UoM");
                            dtdetail.Columns.Remove("Exp_Type");
                            dtdetail.Columns.Remove("Item_Type");
                            dtdetail.AcceptChanges();
                        }
                        else
                        {
                            lblError.Text = "P2P ID of next level approval is not available or may not be active, hence Article Request cannot be generated.";
                            return;
                        }
                    }
                    else
                    {
                        lblError.Text = "P2P ID of next level approval is not available or may not be active, hence Article Request cannot be generated.";
                        return;
                    }

                    rst = AOBO.InsertData(dtdetail);

                    if ((bool)rst.IsSuccessful)
                    {
                        Result rst2 = AOBO.GetARTransactionID(Convert.ToInt32(rst.Identity), "AR");
                        RemoveSession();
                        sendMail(rst2.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString().Trim(), rstApproval.ResultSet.Tables[0].Rows[0]["Email"].ToString().Trim(), ApprovalActionTxt);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Article Opening Request ID: " + rst2.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString() + " has been saved successfully and sent to " + rstApproval.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString().Trim() + " (" + rstApproval.ResultSet.Tables[0].Rows[0]["Designation"].ToString().Trim() + ")" + " " + "for Approval.'); window.location.href='../../default4.aspx'", true);
                        return;
                    }
                    else
                    {
                        lblError.Text = "Error is occurred Please contact to administrator.";
                        return;
                    }
                }
                else
                {
                    lblError.Text = "Please add details.";
                }
            }

            else if (!string.IsNullOrEmpty(this.txtRequestID.Text))
            {
                DataTable dtdetail = default(DataTable);

                Result DualApprovalCheck = AOBO.DualApprovalCheck(txtRequestID.Text, Convert.ToInt32(ApprovalSequence_1.Text), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(AppUtility.GetEmployeeID));
                if (DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0")
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Article Opening Request ID: " + txtRequestID.Text.Trim() + " has already been approved.'); window.location.href='../../default4.aspx'", true);
                    return;
                }

                if (btnsave.Text == "Approve")
                {
                    if (gvItemDetail.Rows.Count > 0)
                    {
                        Result rstApproval = AOBO.GetApprovalSequence(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text) + 1, Convert.ToInt32(hdnCategoryID.Value), Convert.ToInt32(ddlPreparedBy.SelectedValue), Convert.ToBoolean(ViewState["LastApproved"]));

                        if (rstApproval.ResultSet.Tables[0].Rows.Count == 0 && Convert.ToBoolean(ViewState["LastApproved"]) == false)
                        {
                            lblError.Text = "P2P ID of next level approval is not available or may not be active, hence Article Request cannot be generated.";
                            return;
                        }
                        lblError.Text = "";
                        AOBO.articleReqID = Convert.ToInt32(hdnRoutingID.Value);
                        AOBO.Approval1 = Convert.ToInt32(ddlApprovedBy1.SelectedValue);
                        AOBO.Approval1Date = string.IsNullOrEmpty(txtApprovedDate1.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate1.Text);
                        AOBO.Approval2 = string.IsNullOrEmpty(ddlApprovedBy2.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy2.SelectedValue);
                        AOBO.Approval2Date = string.IsNullOrEmpty(txtApprovedDate2.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate2.Text);
                        AOBO.Approval3 = string.IsNullOrEmpty(ddlApprovedBy3.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy3.SelectedValue);
                        AOBO.Approval3Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                        AOBO.Approval4 = string.IsNullOrEmpty(ddlApprovedBy4.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy4.SelectedValue);
                        AOBO.Approval4Date = string.IsNullOrEmpty(txtApprovedDate4.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate4.Text);
                        AOBO.LastApproved = Convert.ToBoolean(ViewState["LastApproved"]);
                        AOBO.MakeID = Convert.ToInt32(AppUtility.GetEmployeeID);
                        AOBO.UserID = User.Identity.Name;
                        AOBO.FormID = FormID;
                        AOBO.ActivityTypeID = Convert.ToBoolean(ViewState["LastApproved"]) == false ? Convert.ToInt32(ApprovalSequence_1.Text) + 1 : Convert.ToInt32(ApprovalSequence_1.Text);
                        AOBO.RoutingReasonID = Convert.ToBoolean(ViewState["LastApproved"]) == false ? Convert.ToInt32(ApprovalSequence_1.Text) + 1 : Convert.ToInt32(ApprovalSequence_1.Text);
                        AOBO.SentToID = Convert.ToBoolean(ViewState["LastApproved"]) == false ? Convert.ToInt32(rstApproval.ResultSet.Tables[0].Rows[0]["Employee_ID"]) : Convert.ToInt32(ddlPreparedBy.SelectedValue);
                        AOBO.SentToType = "E";
                        AOBO.Comments = txtSendingReasonEdit.Text;
                        dtdetail = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
                        dtdetail.Columns.Remove("UniqueID");
                        dtdetail.Columns.Remove("Over_Group");
                        dtdetail.Columns.Remove("Major_Group");
                        dtdetail.Columns.Remove("Item_Group");
                        dtdetail.Columns.Remove("Item_ID");
                        dtdetail.Columns.Remove("UoM");
                        dtdetail.Columns.Remove("Exp_Type");
                        dtdetail.Columns.Remove("Item_Type");
                        dtdetail.AcceptChanges();
                        rst = AOBO.UpdateRecord(dtdetail);

                        if ((bool)rst.IsSuccessful)
                        {
                            RemoveSession();
                            sendMail(txtRequestID.Text.ToString().Trim(), rstApproval.ResultSet.Tables[0].Rows[0]["Email"].ToString().Trim(), Convert.ToBoolean(ViewState["LastApproved"]) == false ? ApprovalActionTxt : FinalApprovalActionTxt);
                            if (Convert.ToBoolean(ViewState["LastApproved"]) == false)
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Article Opening Request ID: " + txtRequestID.Text.Trim() + " has been saved successfully and sent to " + rstApproval.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString().Trim() + " (" + rstApproval.ResultSet.Tables[0].Rows[0]["Designation"].ToString().Trim() + ")" + " " + "for Approval.'); window.location.href='../../default4.aspx'", true);
                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Article Opening Request ID: " + txtRequestID.Text.Trim() + " has been saved and article has been opened successfully.'); window.location.href='../../default4.aspx'", true);
                            }
                            return;
                        }
                        else
                        {
                            lblError.Text = "Error is occurred Please contact to administrator.";
                            return;
                        }
                    }
                    else
                    {
                        lblError.Text = "Please add details.";
                    }
                }
                else if (btnsave.Text == "Disapprove")
                {
                    Result rstApproval = AOBO.GetPreparedByEmail(ddlPreparedBy.SelectedItem.ToString().Trim());
                    AOBO.articleReqID = Convert.ToInt32(hdnRoutingID.Value);
                    AOBO.Approval1 = Convert.ToInt32(ddlApprovedBy1.SelectedValue);
                    AOBO.Approval1Date = string.IsNullOrEmpty(txtApprovedDate1.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate1.Text);
                    AOBO.Approval2 = string.IsNullOrEmpty(ddlApprovedBy2.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy2.SelectedValue);
                    AOBO.Approval2Date = string.IsNullOrEmpty(txtApprovedDate2.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate2.Text);
                    AOBO.Approval3 = string.IsNullOrEmpty(ddlApprovedBy3.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy3.SelectedValue);
                    AOBO.Approval3Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                    AOBO.Approval4 = string.IsNullOrEmpty(ddlApprovedBy4.SelectedValue) ? (int?)null : Convert.ToInt32(ddlApprovedBy4.SelectedValue);
                    AOBO.Approval4Date = string.IsNullOrEmpty(txtApprovedDate4.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate4.Text);
                    AOBO.IsApproval1 = Convert.ToInt32(chkApproved1By.Checked);
                    AOBO.IsApproval2 = Convert.ToInt32(chkApprovedBy2.Checked);
                    AOBO.IsApproval3 = Convert.ToInt32(chkArpprovedBy3.Checked);
                    AOBO.IsApproval4 = Convert.ToInt32(chkApprovedBy4.Checked);
                    AOBO.UserID = User.Identity.Name;
                    AOBO.MakeID = Convert.ToInt32(AppUtility.GetEmployeeID);
                    AOBO.FormID = FormID;
                    AOBO.Comments = txtSendingReasonEdit.Text.ToString().Trim();
                    AOBO.ActivityTypeID = 21;
                    AOBO.RoutingReasonID = 22;
                    AOBO.SentToID = Convert.ToInt32(ddlPreparedBy.SelectedValue);
                    AOBO.SentToType = "E";
                    rst = AOBO.UpdateStatusForCanceled();
                    if ((bool)rst.IsSuccessful)
                    {
                        RemoveSession();
                        sendMail(txtRequestID.Text.ToString().Trim(), rstApproval.ResultSet.Tables[0].Rows[0]["Email"].ToString().Trim(), DisapprovedActionTxt);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Article Opening Request ID: " + txtRequestID.Text.Trim() + " has been cancelled. '); window.location.href='../../default4.aspx'", true);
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

    protected void btnFind_Click(object sender, EventArgs e)
    {
        fillItemSearchGrid();
    }

    protected void gvItems_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFileds();
    }

    protected void gvItemDetail_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridSelection();
    }

    protected void gvItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
        int rowindex = e.RowIndex;
        dt.Rows.RemoveAt(rowindex);
        dt.AcceptChanges();
        Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = dt;
        gvItemDetail.DataSource = dt;
        gvItemDetail.DataBind();
        btnAdd.Text = "Add";
        gvItemDetail.SelectedIndex = -1;
    }

    protected void ddlOverGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = CreateItemDetailGrid();
        gvItemDetail.DataSource = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
        btnAdd.Text = "Add";
        gvItemDetail.DataBind();
        if (ddlOverGroup.SelectedValue != "-1")
        {

            Result rst = AOBO.GetMajorItemGroup(ddlOverGroup.SelectedValue, "1");
            ddlMajorGroup.DataSource = rst.ResultSet.Tables[0];
            ddlMajorGroup.DataValueField = "Category_ID";
            ddlMajorGroup.DataTextField = "Category_Name";
            ddlMajorGroup.DataBind();
            ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
            ddlItemGroup.Items.Clear();
            ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        }
        else
        {
            ddlMajorGroup.Items.Clear();
            ddlMajorGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
            ddlItemGroup.Items.Clear();
            ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        }

        //Condition of Food & Beverages Upon True Persihable Check Has been Enabled. Added By Zuhair (30-10-2023)
        if (ddlOverGroup.SelectedValue.Equals("1") || ddlOverGroup.SelectedValue.Equals("21"))
        {
            chkPerishable.Enabled = true;
            chkSerialized.Enabled = false;
            chkSerialized.Checked = false;
        }

        //Condition of General & Engineering Upon True Serialized Check Has been Enabled. Added By Zuhair (30-10-2023)
        if (ddlOverGroup.SelectedValue.Equals("43") || ddlOverGroup.SelectedValue.Equals("30"))
        {
            chkSerialized.Enabled = true;
            chkPerishable.Enabled = false;
            chkPerishable.Checked = false;
        }

        if (ddlOverGroup.SelectedValue.Equals("-1"))
        {
            chkPerishable.Enabled = false;
            chkPerishable.Checked = false;
            chkSerialized.Enabled = false;
            chkSerialized.Checked = false;
        }
    }

    protected void ddlMajorGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = CreateItemDetailGrid();
        //gvItemDetail.DataSource = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
        //gvItemDetail.DataBind();
        if (ddlMajorGroup.SelectedValue != "-1")
        {
            Result rst = AOBO.GetMajorItemGroup(ddlMajorGroup.SelectedValue, "2");
            ddlItemGroup.DataSource = rst.ResultSet.Tables[0];
            ddlItemGroup.DataValueField = "Category_ID";
            ddlItemGroup.DataTextField = "Category_Name";
            ddlItemGroup.DataBind();
            ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        }
        else if (ddlMajorGroup.SelectedValue == "-1")
        {
            ddlItemGroup.Items.Clear();
            ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)Session[txtRequestID.Text.Trim() + "ItemDetailGrid"];
        DataRow dr = null;

        Page.Validate("Save");

        if (Page.IsValid)
        {
            if (btnAdd.Text == "Add")
            {
                dr = dt.NewRow();

                if (dt.Rows.Count == 0)
                {
                    dr["UniqueID"] = 1;
                }
                else
                {
                    dr["UniqueID"] = Convert.ToInt32(dt.AsEnumerable().Max(r => r.Field<long>("UniqueID"))) + 1;
                }

                dr["Over_Group"] = ddlOverGroup.SelectedItem.Text.Trim();
                dr["Over_Group_ID"] = ddlOverGroup.SelectedValue;
                dr["Major_Group"] = ddlMajorGroup.SelectedItem.Text.Trim();
                dr["Major_Group_ID"] = ddlMajorGroup.SelectedValue;
                dr["Item_Group"] = ddlItemGroup.SelectedItem.Text.Trim();
                dr["Item_Group_ID"] = ddlItemGroup.SelectedValue;
                dr["Article_Name"] = txtArticle.Text.Trim();
                dr["Description"] = txtDescription.Text.Trim();
                dr["UoM"] = ddlUoM.SelectedItem.Text.Trim();
                dr["UoM_ID"] = ddlUoM.SelectedValue;
                dr["Exp_Type"] = ddlExpenseType.SelectedItem.Text.Trim();
                dr["Exp_Type_ID"] = ddlExpenseType.SelectedValue;
                dr["Item_Type"] = ddlItemType.SelectedItem.Text.Trim();
                dr["Item_Type_ID"] = ddlItemType.SelectedValue;
                dr["Perishable"] = chkPerishable.Checked == true ? "Yes" : "No";
                dr["Most_Frequent"] = chkMostFrequent.Checked == true ? "Yes" : "No";
                dr["Serialized"] = chkSerialized.Checked == true ? "Yes" : "No";
                dr["Is_Store_Item"] = ChkStoreItem.Checked == true ? "Yes" : "No";
                dt.Rows.Add(dr);
                dt.DefaultView.Sort = "Article_Name ASC";
                dt.AcceptChanges();
            }
            else if (btnAdd.Text == "Update")
            {

                GridViewRow row = gvItemDetail.SelectedRow;
                var datakeys = gvItemDetail.DataKeys;

                dr = dt.AsEnumerable()
                        .SingleOrDefault(r => r.Field<Int64>("UniqueID") == Convert.ToInt32(datakeys[row.RowIndex]["UniqueID"].ToString()));

                dr["Over_Group"] = ddlOverGroup.SelectedItem.Text.Trim();
                dr["Over_Group_ID"] = ddlOverGroup.SelectedValue;
                dr["Major_Group"] = ddlMajorGroup.SelectedItem.Text.Trim();
                dr["Major_Group_ID"] = ddlMajorGroup.SelectedValue;
                dr["Item_Group"] = ddlItemGroup.SelectedItem.Text.Trim();
                dr["Item_Group_ID"] = ddlItemGroup.SelectedValue;
                dr["Article_Name"] = txtArticle.Text.Trim();
                dr["Description"] = txtDescription.Text.Trim();
                dr["UoM"] = ddlUoM.SelectedItem.Text.Trim();
                dr["UoM_ID"] = ddlUoM.SelectedValue;
                dr["Exp_Type"] = ddlExpenseType.SelectedItem.Text.Trim();
                dr["Exp_Type_ID"] = ddlExpenseType.SelectedValue;
                dr["Item_Type"] = ddlItemType.SelectedItem.Text.Trim();
                dr["Item_Type_ID"] = ddlItemType.SelectedValue;
                dr["Perishable"] = chkPerishable.Checked == true ? "Yes" : "No";
                dr["Most_Frequent"] = chkMostFrequent.Checked == true ? "Yes" : "No";
                dr["Serialized"] = chkSerialized.Checked == true ? "Yes" : "No";
                dr["Is_Store_Item"] = ChkStoreItem.Checked == true ? "Yes" : "No";
                dt.DefaultView.Sort = "Article_Name ASC";
                dt.AcceptChanges();
            }


            Session[txtRequestID.Text.Trim() + "ItemDetailGrid"] = dt;

            gvItemDetail.DataSource = dt;
            gvItemDetail.DataBind();

            ClearFileds();
        }
    }

    #endregion

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;

        List<string> suggestions = new List<string>();
        CatalogBO _objDetail = new CatalogBO();
        dt = _objDetail.GetItemMasterData(prefixText).ResultSet.Tables[0];
        dt = (DataTable)HttpContext.Current.Session["Items"];

        if (dt == null)
        {
            dt = _objDetail.GetItemMasterData(prefixText).ResultSet.Tables[0];
            HttpContext.Current.Session["Items"] = dt;
        }

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString() + "  ---  " + dvr["Item_ID"].ToString() + "  ---  " + dvr["Description"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    #endregion

}