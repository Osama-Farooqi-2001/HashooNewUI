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

public partial class Procurement_Setups_PO_ApprovalHierarchy : System.Web.UI.Page
{
    #region Declaration
    int FormID = 314;
    private POApprovalHierarchyBAL POBO;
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
        POBO = new POApprovalHierarchyBAL();

        Result rstExpenditureType = POBO.fillddlExpenditureType();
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

        Result rstProperty = POBO.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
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

        gglOverGroupCategory.DataSource = rstProperty.ResultSet.Tables[1];
        gglOverGroupCategory.DataTextField = "Category_Name";
        gglOverGroupCategory.DataValueField = "Category_ID";
        gglOverGroupCategory.DataBind();
        gglOverGroupCategory.Items.Insert(0, new ListItem("--Select---", "0"));




        Result rstPRType = POBO.fillddlPRType();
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
    }

    private void FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rstFCode = POBO.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "0"));
    }

    protected void chkbx_IsHoAuthority_CheckedChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
    }

    private void BindGrid()
    {
        if (ddlSearchExpenditureType.SelectedItem.Text == "--Select---" || ddlSearchPOType.SelectedItem.Text == "--Select---" || ddlSearchProperty.SelectedItem.Text == "--Select---")
        {
            lblerror.Text = "Fields marked with * are mandatory";
        }
        else
        {
            lblerror.Text = "";
            Result rstgv = POBO.GetData(ddlSearchExpenditureType.SelectedValue, ddlSearchPOType.SelectedValue, ddlSearchProperty.SelectedValue, chckbx_Catalogue.Checked, chckbx_Budgeted.Checked,chkbx_Active.Checked);
            this.gv_POApprovalHierarchy.Visible = true;
            this.gv_POApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_POApprovalHierarchy.DataBind();
            rstgv.ResultSet.Tables[0].Clear();   
        }
    }

    private void ClearFields()
    {
        this.hdnPOApprovalId_Code.Value = "";
        this.txtValueFrom.Text = "";
        this.txtValueTo.Text = "";
        this.ddlExpenditureType.SelectedValue = "0";
        this.rblCatalogNonCatalogue.SelectedValue = "1";
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.txtBranchType.Text = String.Empty;
        this.ddlFunctionalCode.SelectedValue = "0";
        this.ddlPRType.SelectedValue = "0";
        this.chkbx_IsLastApproved.Checked = false;
        this.chkbx_IsBudgeted.Checked = false;
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
        this.chkbx_IsHod.Checked = false;
    }

    private bool Validate()
    {
        if (String.IsNullOrWhiteSpace(this.txtValueFrom.Text) || String.IsNullOrWhiteSpace(this.txtValueTo.Text) || this.ddlProperty.SelectedValue == "0" || this.ddlExpenditureType.SelectedValue == "0" || this.ddlPRType.SelectedValue == "0" || this.ddlApprovalSequence.SelectedValue == "0")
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
        this.gglOverGroupCategory.Enabled = status;
        this.chkbx_IsHod.Enabled = status;
        this.chkbx_IsLastApproved.Enabled = status;
        this.chkbx_IsBudgeted.Enabled = status;
        this.chkbx_IsActive.Enabled = status;        
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events
    
    protected void Page_Load(object sender, EventArgs e)
    {
        POBO = new POApprovalHierarchyBAL();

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
        POBO = new POApprovalHierarchyBAL();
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
                    POBO.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    POBO.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    POBO.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    POBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    POBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                    POBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    POBO.Branch_Type = this.txtBranchType.Text.Trim();
                    POBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    POBO.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    POBO.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    POBO.IsBudgeted = this.chkbx_IsBudgeted.Checked;
                    POBO.Created_By = User.Identity.Name.ToString();
                    POBO.Is_Active = this.chkbx_IsActive.Checked;
                    POBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    POBO.First_level_Category = Convert.ToInt32(this.gglOverGroupCategory.SelectedValue);
                    POBO.Is_HOD = this.chkbx_IsHod.Checked;
                    rst = POBO.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = POBO.GetData(this.ddlExpenditureType.SelectedValue, this.ddlPRType.SelectedValue, this.ddlProperty.SelectedValue, CatNonCat, this.chckbx_Budgeted.Checked, chkbx_Active.Checked);
                        this.gv_POApprovalHierarchy.Visible = true;
                        this.gv_POApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_POApprovalHierarchy.DataBind();
                        rstgv.ResultSet.Tables[0].Clear();
                        lblerror.Text = "Record has been saved successfully.";
                        ClearFields();
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    POBO.POApproval_Id = Convert.ToInt32(this.hdnPOApprovalId_Code.Value);
                    POBO.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    POBO.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    POBO.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    POBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    POBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                    POBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    POBO.Branch_Type = this.txtBranchType.Text.Trim();
                    POBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    POBO.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    POBO.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    POBO.IsBudgeted = this.chkbx_IsBudgeted.Checked;
                    POBO.Modified_By = User.Identity.Name.ToString();
                    POBO.Is_Active = this.chkbx_IsActive.Checked;
                    POBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    POBO.First_level_Category = Convert.ToInt32(this.gglOverGroupCategory.SelectedValue);
                    POBO.Is_HOD = this.chkbx_IsHod.Checked;
                    rst = POBO.UpdateRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = POBO.GetData(this.ddlExpenditureType.SelectedValue, this.ddlPRType.SelectedValue, this.ddlProperty.SelectedValue, CatNonCat, this.chckbx_Budgeted.Checked, chkbx_Active.Checked);
                        this.gv_POApprovalHierarchy.Visible = true;
                        this.gv_POApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_POApprovalHierarchy.DataBind();
                        rstgv.ResultSet.Tables[0].Clear();
                        lblerror.Text = "Record has been updated successfully.";
                        btnSave.Text = "Save";
                        ClearFields();
                    }
                }
            }
            else
            {
               // lblerror.Text = "Fields marked with * are mandatory";
                lblerror.ForeColor = System.Drawing.Color.DarkRed;
            }            
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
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
        this.gglOverGroupCategory.SelectedValue = "0";
        gv_POApprovalHierarchy.Visible = false;
        rfvValueFrom.Enabled = false;
        rfvValueFrom.Visible = false;
        rfvValueto.Enabled = false;
        rfvValueto.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rfvExpenditureType.Enabled = false;
        rfvExpenditureType.Visible = false;
        rfvPOType.Enabled = false;
        rfvPOType.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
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
        rfvPOType.Enabled = false;
        rfvPOType.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void chkbx_IsHod_CheckedChanged(object sender, EventArgs e)
    {
        if (chkbx_IsHod.Checked == true)
        {
            FunctionalCode(Convert.ToInt32(0), false);
        }
        else if(chkbx_IsHod.Checked == false)
        {
            FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        }
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        Result rst = POBO.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        txtBranchType.Text = rst.ResultSet.Tables[1].Rows[0]["Branch_Type"].ToString();
    }

    protected void gv_POApprovalHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        POBO = new POApprovalHierarchyBAL();
        GridViewRow row = gv_POApprovalHierarchy.SelectedRow;
        this.hdnPOApprovalId_Code.Value = row.Cells[1].Text.Trim();
        this.txtValueFrom.Text = row.Cells[3].Text.Trim();
        this.txtValueTo.Text = row.Cells[4].Text.Trim();
        this.ddlExpenditureType.SelectedValue = row.Cells[5].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[7].Text.Trim();
        this.ddlPRType.SelectedValue = row.Cells[8].Text.Trim();
        this.ddlApprovalSequence.SelectedValue = row.Cells[10].Text.Trim();
        this.chkbx_IsHod.Checked = row.Cells[17].Text.Trim() == "Yes" ? true : false;
        if (chkbx_IsHod.Checked == true)
        {
            FunctionalCode(Convert.ToInt32(0), false);
        }
        else if (chkbx_IsHod.Checked == false)
        {
            FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        }
        this.chkbx_IsHoAuthority.Checked = row.Cells[18].Text.Trim() == "Yes" ? true : false;
        this.ddlFunctionalCode.SelectedValue = row.Cells[11].Text;
        this.chkbx_IsLastApproved.Checked = row.Cells[13].Text == "Yes" ? true : false;
        this.rblCatalogNonCatalogue.SelectedValue = row.Cells[14].Text.Trim() == "Yes" ? "1" : "0" ;
        this.chkbx_IsBudgeted.Checked = row.Cells[15].Text.Trim() == "Yes" ? true : false;                
        this.txtBranchType.Text = row.Cells[23].Text.Trim();
        this.chkbx_IsActive.Checked = row.Cells[24].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
        // setting the value of overgroup
        if (!string.IsNullOrEmpty(row.Cells[16].Text.Trim()) && row.Cells[16].Text.Trim()!="&nbsp;")
        {
            gglOverGroupCategory.SelectedValue = gglOverGroupCategory.Items.FindByText(row.Cells[16].Text.Trim()).Value;
        }
        else
        {
            gglOverGroupCategory.SelectedValue = "0";
        }
    }
   
    #endregion
}