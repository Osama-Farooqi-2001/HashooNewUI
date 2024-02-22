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

public partial class Procurement_Setups_MasterCatalogueWorkflow : System.Web.UI.Page
{
    #region Declaration
    int FormID = 391;
    private BPO_BAL BPO;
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
        Result rstProperty = BPO.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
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

        Result rstCCCode = BPO.fillddlCategoryCode();
        ddlOverGroupID.DataSource = rstCCCode.ResultSet.Tables[0];
        ddlOverGroupID.DataTextField = "Category_Name";
        ddlOverGroupID.DataValueField = "Category_ID";
        ddlOverGroupID.DataBind();
        ddlOverGroupID.Items.Insert(0, new ListItem("--Select---", "0"));
    }

    private void FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rstFCode = BPO.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "0"));
    }

    private void ClearFields()
    {
        this.hdnBPOApprovalId_Code.Value = "";
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.ddlFunctionalCode.SelectedValue = "0";
        this.ddlOverGroupID.SelectedValue = "0";
        this.ddlDateRevision.SelectedValue = "-1";
        this.chkbx_IsLastApproved.Checked = false;
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
        this.chkbx_OneTime.Checked = false;
        this.chkbx_DateRevision.Checked = false;
    }

    private void setEnableControls(Boolean status)
    {
        //Search disable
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
        BPO = new BPO_BAL();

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
                        //User Have Can Prepare rights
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
                        Alert.Show("You aren't allowed to access the page.");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        try
        {
            Page.Validate("Save");
            if (Page.IsValid)
            {
                if (this.btnSave.Text == "Save")
                {
                    lblerror.Text = "";
                    BPO.BPO_Overgroup_ID = Convert.ToInt32(this.ddlOverGroupID.SelectedValue);
                    BPO.Workflow_Branch_ID = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    BPO.Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    BPO.Is_Last_Approval = this.chkbx_IsLastApproved.Checked;
                    BPO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    BPO.Is_One_Time = this.chkbx_OneTime.Checked;
                    BPO.F_Code = Convert.ToInt32(this.ddlFunctionalCode.SelectedValue);
                    BPO.Is_Date_Revision = this.chkbx_DateRevision.Checked;
                    BPO.BPO_Created_By = User.Identity.Name;

                    rst = BPO.InsertWorkflowRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = BPO.GetData(Convert.ToInt32(this.ddlProperty.SelectedValue), Convert.ToInt32(this.chkbx_DateRevision.Checked == true ? 1 : 0), chkbx_Active.Checked);
                        this.gv_BPOWorkflow.Visible = true;
                        this.gv_BPOWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_BPOWorkflow.DataBind();
                        ClearFields();
                        lblerror.Text = "Record has been saved successfully.";
                    }

                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    BPO.BPO_Workflow_ID = Convert.ToInt32(this.hdnBPOApprovalId_Code.Value);
                    BPO.BPO_Overgroup_ID = Convert.ToInt32(this.ddlOverGroupID.SelectedValue);
                    BPO.Workflow_Branch_ID = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    BPO.Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    BPO.Is_Last_Approval = this.chkbx_IsLastApproved.Checked;
                    BPO.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    BPO.Is_One_Time = this.chkbx_OneTime.Checked;
                    BPO.F_Code = Convert.ToInt32(this.ddlFunctionalCode.SelectedValue);
                    BPO.Is_Date_Revision = this.chkbx_DateRevision.Checked;
                    BPO.BPO_Modified_By = User.Identity.Name;
                    BPO.BPO_Is_Active = this.chkbx_IsActive.Checked;

                    if (ddlFunctionalCode.SelectedValue == "0")
                    {
                        lblerror.Text = "Designation is required.";
                    }
                    else
                    {
                        rst = BPO.UpdateWorkflowRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = BPO.GetData(Convert.ToInt32(this.ddlProperty.SelectedValue), Convert.ToInt32(this.chkbx_DateRevision.Checked == true ? 1 : 0), chkbx_Active.Checked);
                            this.gv_BPOWorkflow.Visible = true;
                            this.gv_BPOWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_BPOWorkflow.DataBind();
                            ClearFields();
                            lblerror.Text = "Record has been updated successfully.";
                            btnSave.Text = "Save";
                        }
                    }
                }
                else
                {
                    lblerror.ForeColor = System.Drawing.Color.DarkRed;
                }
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
            Result rstgv = BPO.GetData(Convert.ToInt32(this.ddlSearchProperty.SelectedValue), Convert.ToInt32(this.ddlDateRevision.SelectedValue), chkbx_Active.Checked);
            this.gv_BPOWorkflow.Visible = true;
            this.gv_BPOWorkflow.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_BPOWorkflow.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
        this.ddlSearchProperty.SelectedValue = "-1";
        gv_BPOWorkflow.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        Result rst = BPO.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
    }
    protected void gv_BPOApprovalHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        GridViewRow row = gv_BPOWorkflow.SelectedRow;
        this.hdnBPOApprovalId_Code.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[2].Text.Trim();
        this.ddlApprovalSequence.SelectedValue = row.Cells[4].Text.Trim();
        this.ddlOverGroupID.SelectedValue = row.Cells[5].Text.Trim();
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.ddlFunctionalCode.SelectedValue = row.Cells[7].Text.Trim();
        this.chkbx_OneTime.Checked = row.Cells[9].Text == "Yes" ? true : false;
        this.chkbx_IsLastApproved.Checked = row.Cells[10].Text == "Yes" ? true : false;
        this.chkbx_IsHoAuthority.Checked = row.Cells[11].Text.Trim() == "Yes" ? true : false;
        this.chkbx_DateRevision.Checked = row.Cells[12].Text.Trim() == "Yes" ? true : false;
        this.chkbx_IsActive.Checked = row.Cells[17].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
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