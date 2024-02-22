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

public partial class Supplier_SupplierApprovalWorkflow : System.Web.UI.Page
{
    #region Declaration
    int FormID = 398;
    private SupplierApprovalWorkflowBAL SUPBO;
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
        SUPBO = new SupplierApprovalWorkflowBAL();

        Result rstProperty = SUPBO.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
        ddlProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_Id";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select--", "0"));

        ddlSearchProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlSearchProperty.DataTextField = "Branch_Name";
        ddlSearchProperty.DataValueField = "Branch_Id";
        ddlSearchProperty.DataBind();
        ddlSearchProperty.Items.Insert(0, new ListItem("--Select--", "-1"));
    }

    private void FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rstFCode = SUPBO.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "0"));
    }

    private void ClearFields()
    {
        this.hdnSupplierApprovalId_Code.Value = "";
        this.ddlUserLevel.SelectedValue = "0";
        
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.ddlFunctionalCode.SelectedValue = "0";
      
        
        this.chkbx_IsLastApproved.Checked = false;
        
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
    }

    private bool Validate()
    {
        if (String.IsNullOrWhiteSpace(this.ddlUserLevel.SelectedValue) || this.ddlProperty.SelectedValue == "0" || ddlApprovalSequence.SelectedValue == "0")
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
        this.ddlUserLevel.Enabled = status;
        
        this.chkbx_IsHoAuthority.Enabled = status;
        
        this.ddlProperty.Enabled = status;
        
        this.ddlFunctionalCode.Enabled = status;
        this.ddlApprovalSequence.Enabled = status;
        
        this.chkbx_IsLastApproved.Enabled = status;
        
        this.chkbx_IsActive.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        SUPBO = new SupplierApprovalWorkflowBAL();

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
        SUPBO = new SupplierApprovalWorkflowBAL();
        try
        {
            if (Validate() == true)
            {
                if (this.btnSave.Text == "Save")
                {

                    lblerror.Text = "";
                    SUPBO.User_Level = Convert.ToInt32(this.ddlUserLevel.SelectedValue);
                    SUPBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    SUPBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);

                    SUPBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    SUPBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;

                    SUPBO.Created_By = User.Identity.Name.ToString();
                    SUPBO.Is_Active = this.chkbx_IsActive.Checked;
                    SUPBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    SUPBO.Company_ID = Convert.ToInt32(AppUtility.SelectedCompanyID);
                    if (ddlFunctionalCode.SelectedValue == "0")
                    {
                        lblerror.Text = "Designation is required.";
                    }
                    else
                    {
                        rst = SUPBO.InsertRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = SUPBO.GetData(this.ddlProperty.SelectedValue, Convert.ToInt32(AppUtility.SelectedCompanyID), chkbx_Active.Checked);
                            this.gv_SupplierApprovalHierarchy.Visible = true;
                            this.gv_SupplierApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_SupplierApprovalHierarchy.DataBind();
                            rstgv.ResultSet.Tables[0].Clear();
                            ClearFields();
                            lblerror.Text = "Record has been saved successfully.";
                        }
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    SUPBO.SupplierApproval_Id = Convert.ToInt32(this.hdnSupplierApprovalId_Code.Value);
                    SUPBO.User_Level = Convert.ToInt32(this.ddlUserLevel.SelectedValue);
                    SUPBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    SUPBO.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                    SUPBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    SUPBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    SUPBO.Modified_By = User.Identity.Name;
                    SUPBO.Is_Active = this.chkbx_IsActive.Checked;
                    SUPBO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    SUPBO.Company_ID = Convert.ToInt32(AppUtility.SelectedCompanyID);
                 
                    if (ddlFunctionalCode.SelectedValue == "0")
                    {
                        lblerror.Text = "Designation is required.";
                    }
                    else
                    {
                        rst = SUPBO.UpdateRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = SUPBO.GetData(this.ddlProperty.SelectedValue, Convert.ToInt32(AppUtility.SelectedCompanyID), chkbx_Active.Checked);
                            this.gv_SupplierApprovalHierarchy.Visible = true;
                            this.gv_SupplierApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_SupplierApprovalHierarchy.DataBind();
                            rstgv.ResultSet.Tables[0].Clear();
                            ClearFields();
                            lblerror.Text = "Record has been updated successfully.";
                            btnSave.Text = "Save";
             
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
        if (ddlSearchProperty.SelectedValue == "-1")
        {
            lblerror.Text = "Fields marked with * are mandatory";
        }
        else
        {
            lblerror.Text = string.Empty;
            Result rstgv = SUPBO.GetData(ddlSearchProperty.SelectedValue, Convert.ToInt32(AppUtility.SelectedCompanyID), chkbx_Active.Checked);
            this.gv_SupplierApprovalHierarchy.Visible = true;
            this.gv_SupplierApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_SupplierApprovalHierarchy.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
        this.ddlSearchProperty.SelectedValue = "-1";
        gv_SupplierApprovalHierarchy.Visible = false;
        rfvddlUserLevel.Enabled = false;
        rfvddlUserLevel.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        Result rst = SUPBO.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
    }
    protected void gv_SupplierApprovalHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        SUPBO = new SupplierApprovalWorkflowBAL();
        GridViewRow row = gv_SupplierApprovalHierarchy.SelectedRow;

        this.hdnSupplierApprovalId_Code.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[2].Text.Trim();

        this.ddlUserLevel.SelectedValue = row.Cells[4].Text.Trim();

        this.ddlApprovalSequence.SelectedValue = row.Cells[6].Text.Trim();

        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.ddlFunctionalCode.SelectedValue = row.Cells[7].Text.Trim();

        this.chkbx_IsLastApproved.Checked = row.Cells[9].Text == "Yes" ? true : false;

        this.chkbx_IsHoAuthority.Checked = row.Cells[10].Text.Trim() == "Yes" ? true : false;

        this.chkbx_IsActive.Checked = row.Cells[15].Text.Trim() == "Yes" ? true : false;

        this.btnSave.Text = "Update";
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
        rfvddlUserLevel.Enabled = false;
        rfvddlUserLevel.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void chkbx_IsHoAuthority_CheckedChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
    }

    #endregion
}