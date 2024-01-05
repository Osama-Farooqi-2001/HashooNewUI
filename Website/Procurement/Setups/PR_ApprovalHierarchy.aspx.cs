using Modules.Common;
using Procurement_Lib.BAL;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Procurement_Setups_PR_ApprovalHierarchy : System.Web.UI.Page
{
    #region Declaration
    int FormID = 315;
    private PRApprovalHierarchyBAL PRBO;
    //private PRApproval2ndLevelCategoryBAL PRC;
    #endregion

    #region Procedures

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

    private void LoadStartupData()
    {
        PRBO = new PRApprovalHierarchyBAL();

        Result rstExpenditureType = PRBO.fillddlExpenditureType();
        ddlExpenditureType.DataSource = rstExpenditureType.ResultSet.Tables[0];
        ddlExpenditureType.DataTextField = "Expenditure_Type_Name";
        ddlExpenditureType.DataValueField = "Expenditure_Type_ID";
        ddlExpenditureType.DataBind();
        ddlExpenditureType.Items.Insert(0, new ListItem("--Select---", "0"));

        ddlSearchExpenditureType.DataSource = rstExpenditureType.ResultSet.Tables[0];
        ddlSearchExpenditureType.DataTextField = "Expenditure_Type_Name";
        ddlSearchExpenditureType.DataValueField = "Expenditure_Type_ID";
        ddlSearchExpenditureType.DataBind();
        ddlSearchExpenditureType.Items.Insert(0, new ListItem("--Select---", "-1"));

        Result rstProperty = PRBO.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
        ddlProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_Id";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "0"));

        ddlSearchProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlSearchProperty.DataTextField = "Branch_Name";
        ddlSearchProperty.DataValueField = "Branch_Id";
        ddlSearchProperty.DataBind();
        ddlSearchProperty.Items.Insert(0, new ListItem("--Select---", "-1"));

        Result rstPRType = PRBO.fillddlPRType();
        ddlPRType.DataSource = rstPRType.ResultSet.Tables[0];
        ddlPRType.DataTextField = "AMR_Type_Name";
        ddlPRType.DataValueField = "AMR_Type_ID";
        ddlPRType.DataBind();
        ddlPRType.Items.Insert(0, new ListItem("--Select---", "0"));

        ddlSearchPOType.DataSource = rstPRType.ResultSet.Tables[0];
        ddlSearchPOType.DataTextField = "AMR_Type_Name";
        ddlSearchPOType.DataValueField = "AMR_Type_ID";
        ddlSearchPOType.DataBind();
        ddlSearchPOType.Items.Insert(0, new ListItem("--Select---", "-1"));

        Result rstCCCode = PRBO.fillddlCategoryCode();
        cblCategories_Search.DataSource = rstCCCode.ResultSet.Tables[0];
        cblCategories_Search.DataTextField = "Category_Name";
        cblCategories_Search.DataValueField = "Category_ID";
        cblCategories_Search.DataBind();
    }
    protected void cblCategories_Search_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        List<string> IDS = new List<string>();
        foreach (ListItem lst in cblCategories_Search.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }
        }

        foreach (ListItem lst in cblCategories_Search.Items)
        {
            if (lst.Selected == true)
            {
                IDS.Add(lst.Value);
            }
        }
        txtCategories_Search.Text = String.Join(",", values.ToArray());
        txtCategoriesHidden.Text = String.Join(",", IDS.ToArray());
    }

    private void FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rstFCode = PRBO.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "0"));
    }

    private void ClearFields()
    {
        this.hdnPRApprovalId_Code.Value = "";
        this.txtValueFrom.Text = "";
        this.txtValueTo.Text = "";
        this.ddlExpenditureType.SelectedValue = "0";
        this.rblCatalogNonCatalogue.SelectedValue = "1";
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.txtBranchType.Text = string.Empty;
        this.ddlFunctionalCode.SelectedValue = "0";
        this.ddlPRType.SelectedValue = "0";
        this.chkbx_Editable.Checked = false;
        this.chkbx_IsHod.Checked = false;
        this.chkbx_IsLastApproved.Checked = false;
        this.chkbx_IsBudgeted.Checked = false;
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
    }

    private bool Validate()
    {
        if (String.IsNullOrWhiteSpace(this.txtValueFrom.Text) || String.IsNullOrWhiteSpace(this.txtValueTo.Text) || this.ddlExpenditureType.SelectedValue == "0" || this.ddlProperty.SelectedValue == "0" || this.ddlPRType.SelectedValue == "0" || ddlApprovalSequence.SelectedValue == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    private void setEnableControls(Boolean status)
    {
        //Search disable
        this.txtValueFrom.Enabled = status;
        this.txtValueTo.Enabled = status;
        this.chkbx_IsHoAuthority.Enabled = status;
        this.rblCatalogNonCatalogue.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.ddlPRType.Enabled = status;
        this.txtBranchType.Enabled = status;
        this.ddlExpenditureType.Enabled = status;
        this.ddlFunctionalCode.Enabled = status;
        this.ddlApprovalSequence.Enabled = status;
        this.txtCategories_Search.Enabled = status;
        this.chkbx_IsHod.Enabled = status;
        this.chkbx_IsLastApproved.Enabled = status;
        this.chkbx_IsBudgeted.Enabled = status;
        this.chkbx_Editable.Enabled = status;
        this.chkbx_IsActive.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        PRBO = new PRApprovalHierarchyBAL();

        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                    {
                        if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == true)
                        //User have canPrepare rights
                        {
                            this.setEnableControls(true);
                            this.LoadStartupData();
                        }
                        else
                        {
                            this.setEnableControls(false);
                            this.LoadStartupData();
                        }
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        PRBO = new PRApprovalHierarchyBAL();
        try
        {
            if (Validate() == true)
            {
                bool CatNonCat = true;
                if (this.rblCatalogNonCatalogue.SelectedValue == "1")
                {
                    CatNonCat = true;
                }
                else
                {
                    CatNonCat = false;
                }
                if (this.btnSave.Text == "Save")
                {

                    lblerror.Text = "";
                    PRBO.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    PRBO.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    PRBO.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    PRBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    PRBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                    PRBO.IsHod = this.chkbx_IsHod.Checked;
                    PRBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    PRBO.Branch_Type = this.txtBranchType.Text.Trim();
                    PRBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    PRBO.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    PRBO.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    PRBO.IsBudgeted = this.chkbx_IsBudgeted.Checked;
                    PRBO.Created_By = User.Identity.Name.ToString();
                    PRBO.Is_Active = this.chkbx_IsActive.Checked;
                    PRBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    PRBO.IsEditable = this.chkbx_Editable.Checked;
                    PRBO.SelectedCategories = this.txtCategories_Search.Text.Trim();
                    if (ddlFunctionalCode.SelectedValue == "0" && chkbx_IsHod.Checked == false)
                    {
                        lblerror.Text = "Designation or HOD is required.";
                    }
                    else
                    {
                        rst = PRBO.InsertRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = PRBO.GetData(this.ddlExpenditureType.SelectedValue, this.ddlPRType.SelectedValue, this.ddlProperty.SelectedValue, CatNonCat, this.chkbx_IsBudgeted.Checked, chkbx_Active.Checked);
                            this.gv_PRApprovalHierarchy.Visible = true;
                            this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_PRApprovalHierarchy.DataBind();
                            rstgv.ResultSet.Tables[0].Clear();
                            txtCategories_Search.Text = "";
                            ClearFields();
                            lblerror.Text = "Record has been saved successfully.";
                        }
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    PRBO.PRApproval_Id = Convert.ToInt32(this.hdnPRApprovalId_Code.Value);
                    PRBO.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    PRBO.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    PRBO.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    PRBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    PRBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                    PRBO.IsHod = this.chkbx_IsHod.Checked;
                    PRBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    PRBO.Branch_Type = this.txtBranchType.Text.Trim();
                    PRBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    PRBO.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    PRBO.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    PRBO.IsBudgeted = this.chkbx_IsBudgeted.Checked;
                    PRBO.Modified_By = User.Identity.Name;
                    PRBO.Is_Active = this.chkbx_IsActive.Checked;
                    PRBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    PRBO.IsEditable = this.chkbx_Editable.Checked;
                    PRBO.SelectedCategories = this.txtCategories_Search.Text.Trim();
                    if (ddlFunctionalCode.SelectedValue == "0" && chkbx_IsHod.Checked == false)
                    {
                        lblerror.Text = "Designation or HOD is required.";
                    }
                    else
                    {
                        rst = PRBO.UpdateRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = PRBO.GetData(this.ddlExpenditureType.SelectedValue, this.ddlPRType.SelectedValue, this.ddlProperty.SelectedValue, CatNonCat, this.chkbx_IsBudgeted.Checked, chkbx_Active.Checked);
                            this.gv_PRApprovalHierarchy.Visible = true;
                            this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_PRApprovalHierarchy.DataBind();
                            rstgv.ResultSet.Tables[0].Clear();
                            ClearFields();
                            lblerror.Text = "Record has been updated successfully.";
                            btnSave.Text = "Save";
                            txtCategories_Search.Text = "";
                        }
                    }
                }
            }
            else
            {
                //lblerror.Text = "Fields marked with * are mandatory";
                lblerror.ForeColor = System.Drawing.Color.DarkRed;
            }

        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    private void BindGrid()
    {
        if (ddlSearchExpenditureType.SelectedValue == "-1" || ddlSearchPOType.SelectedValue == "-1" || ddlSearchProperty.SelectedValue == "-1")
        {
            lblerror.Text = "Fields marked with * are mandatory";
        }
        else
        {
            lblerror.Text = string.Empty;
            Result rstgv = PRBO.GetData(ddlSearchExpenditureType.SelectedValue, ddlSearchPOType.SelectedValue, ddlSearchProperty.SelectedValue, chckbx_Catalogue.Checked, chckbx_Budgeted.Checked, chkbx_Active.Checked);
            this.gv_PRApprovalHierarchy.Visible = true;
            this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_PRApprovalHierarchy.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
        this.ddlSearchExpenditureType.SelectedValue = "-1";
        this.ddlSearchPOType.SelectedValue = "-1";
        this.ddlSearchProperty.SelectedValue = "-1";
        gv_PRApprovalHierarchy.Visible = false;
        rfvValueFrom.Enabled = false;
        rfvValueFrom.Visible = false;
        rfvValueto.Enabled = false;
        rfvValueto.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rfvExpenditureType.Enabled = false;
        rfvExpenditureType.Visible = false;
        rfvPRType.Enabled = false;
        rfvPRType.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        Result rst = PRBO.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.txtBranchType.Text = rst.ResultSet.Tables[1].Rows[0]["Branch_Type"].ToString();
    }
    protected void gv_PRApprovalHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        PRBO = new PRApprovalHierarchyBAL();
        GridViewRow row = gv_PRApprovalHierarchy.SelectedRow;
        this.hdnPRApprovalId_Code.Value = row.Cells[1].Text.Trim();
        this.txtValueFrom.Text = row.Cells[3].Text.Trim();
        this.txtValueTo.Text = row.Cells[4].Text.Trim();
        this.ddlExpenditureType.SelectedValue = row.Cells[5].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[7].Text.Trim();
        this.txtBranchType.Text = row.Cells[8].Text.Trim();
        this.ddlPRType.SelectedValue = row.Cells[9].Text.Trim();
        this.ddlApprovalSequence.SelectedValue = row.Cells[11].Text.Trim();
        this.chkbx_IsHoAuthority.Checked = row.Cells[18].Text.Trim() == "Yes" ? true : false;
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.ddlFunctionalCode.SelectedValue = row.Cells[12].Text.Trim();
        this.chkbx_IsHod.Checked = row.Cells[14].Text == "Yes" ? true : false;
        this.chkbx_IsLastApproved.Checked = row.Cells[15].Text == "Yes" ? true : false;
        this.rblCatalogNonCatalogue.SelectedValue = row.Cells[16].Text.Trim() == "Yes" ? "1" : "0";
        this.chkbx_IsBudgeted.Checked = row.Cells[17].Text.Trim() == "Yes" ? true : false;
        this.chkbx_IsActive.Checked = row.Cells[26].Text.Trim() == "Yes" ? true : false;
        this.chkbx_Editable.Checked = row.Cells[19].Text.Trim() == "Yes" ? true : false;
        List<string> values = new List<string>();
        Result rst = PRBO.Get2ndLevelMappingData(Convert.ToInt32(this.hdnPRApprovalId_Code.Value));
        for (int i = 0; i < rst.ResultSet.Tables[0].Rows.Count; i++)
        {
            if (rst.ResultSet.Tables[0].Rows[i]["Flag"].ToString() == "1")
            {
                cblCategories_Search.Items[i].Selected = true;
                var Categoryname = rst.ResultSet.Tables[0].Rows[i][2].ToString();
                values.Add(Categoryname.ToString());
            }
            else
            {
                cblCategories_Search.Items[i].Selected = false;
            }
        }
        this.txtCategories_Search.Text = String.Join(",", values.ToArray());
        this.btnSave.Text = "Update";
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
        rfvValueFrom.Enabled = false;
        rfvValueFrom.Visible = false;
        rfvValueto.Enabled = false;
        rfvValueto.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rfvExpenditureType.Enabled = false;
        rfvExpenditureType.Visible = false;
        rfvPRType.Enabled = false;
        rfvPRType.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void chkbx_IsHoAuthority_CheckedChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
    }

    #endregion
}