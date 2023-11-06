using InventoryData.BLL;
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

public partial class SetupGatePassWorkflow : System.Web.UI.Page
{
    #region Declaration
    int FormID = 379;
    private InventoryWorkflowBO GPWS;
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
        Result rstProperty = GPWS.GetPropertyData(User.Identity.Name);
        ddlProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_Id";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "-1"));

        ddlSearchProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlSearchProperty.DataTextField = "Branch_Name";
        ddlSearchProperty.DataValueField = "Branch_Id";
        ddlSearchProperty.DataBind();
        ddlSearchProperty.Items.Insert(0, new ListItem("--Select---", "-1"));
    }

    private void FunctionalCode(Int32 Branch_Id)
    {
        Result rstFCode = GPWS.fillddlFunctionalCode(Branch_Id);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "-1"));
    }

    private void BindGrid()
    {
        if (ddlSearchProperty.SelectedItem.Text == "--Select---")
        {
            lblerror.Text = "Fields marked with * are mandatory";
        }
        else
        {
            lblerror.Text = "";
            bool? isReturnable=null;
            if (ddlSearchReturnType.SelectedValue != "-1")
            {
                isReturnable=Convert.ToBoolean(Convert.ToInt32(ddlSearchReturnType.SelectedValue));
            }
            Result rstgv = GPWS.GetGatePassWorkflowData(Convert.ToInt32(ddlSearchProperty.SelectedValue), isReturnable, ddlSearchIssueType.SelectedValue.ToString());
            this.gv_GatePassWorkflow.Visible = true;
            this.gv_GatePassWorkflow.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_GatePassWorkflow.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }
    }

    private void ClearFields()
    {
        this.hdnGatePassWorkflow_Id.Value = "";
        this.ddlProperty.SelectedValue = "-1";
        this.ddlApprovalSequence.SelectedValue = "-1";
        this.ddlFunctionalCode.SelectedValue = "-1";
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHod.Checked = false;
        this.ddlReturnType.SelectedValue = "-1";
        this.ddlIssueType.SelectedValue = "-1";
        this.chkbx_chkoutuser.Checked = false;
        this.chkbxIsFirstApprovedUser.Checked = false;
    }

    private bool Validate()
    {
        if (this.ddlProperty.SelectedValue == "-1" || this.ddlApprovalSequence.SelectedValue == "-1")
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
        this.ddlProperty.Enabled = status;
        this.ddlFunctionalCode.Enabled = status;
        this.ddlApprovalSequence.Enabled = status;
        this.chkbx_IsHod.Enabled = status;
        this.chkbx_IsActive.Enabled = status;
        this.chkbx_chkoutuser.Enabled = status;
        this.chkbxIsFirstApprovedUser.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        GPWS = new InventoryWorkflowBO();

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

        try
        {
            if (Validate() == true)
            {
                if (this.btnSave.Text == "Save")
                {
                    lblerror.Text = "";
                    GPWS.Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    GPWS.Functional_Code = Convert.ToInt32(this.ddlFunctionalCode.SelectedValue);
                    GPWS.Property_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPWS.Form_ID = 322;
                    GPWS.Created_By = User.Identity.Name.ToString();
                    GPWS.Is_Active = this.chkbx_IsActive.Checked;
                    GPWS.Is_HOD = this.chkbx_IsHod.Checked;
                    GPWS.Is_LastApproved = this.chkbx_IsLastApproved.Checked;
                    GPWS.Is_Returnable = Convert.ToBoolean(Convert.ToInt32(ddlReturnType.SelectedValue));
                    GPWS.Issue_Type = ddlIssueType.SelectedValue.ToString();
                    GPWS.IsCheckOutUser = chkbx_chkoutuser.Checked;
                    GPWS.IsFirstApproveUser = chkbxIsFirstApprovedUser.Checked;
                    rst = GPWS.InsertGatePassWorkflowRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        bool? isReturnable = null;
                        if (ddlSearchReturnType.SelectedValue != "-1")
                        {
                            isReturnable = Convert.ToBoolean(Convert.ToInt32(ddlSearchReturnType.SelectedValue));
                        }
                        Result rstgv = GPWS.GetGatePassWorkflowData(Convert.ToInt32(ddlSearchProperty.SelectedValue), isReturnable, ddlSearchIssueType.SelectedValue.ToString());
                        this.gv_GatePassWorkflow.Visible = true;
                        this.gv_GatePassWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_GatePassWorkflow.DataBind();
                        //rstgv.ResultSet.Tables[0].Clear();
                        lblerror.Text = "Record has been saved successfully.";
                        ClearFields();
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    GPWS.GatePassWorkflow_Id = Convert.ToInt32(this.hdnGatePassWorkflow_Id.Value);
                    GPWS.Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    GPWS.Functional_Code = Convert.ToInt32(this.ddlFunctionalCode.SelectedValue);
                    GPWS.Property_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPWS.Form_ID = 322;
                    GPWS.Modified_By = User.Identity.Name.ToString();
                    GPWS.Is_Active = this.chkbx_IsActive.Checked;
                    GPWS.Is_HOD = this.chkbx_IsHod.Checked;
                    GPWS.Is_LastApproved = this.chkbx_IsLastApproved.Checked;
                    GPWS.Is_Returnable = Convert.ToBoolean(Convert.ToInt32(ddlReturnType.SelectedValue));
                    GPWS.Issue_Type = ddlIssueType.SelectedValue.ToString();
                    GPWS.IsCheckOutUser = chkbx_chkoutuser.Checked;
                    GPWS.IsFirstApproveUser = chkbxIsFirstApprovedUser.Checked;
                    rst = GPWS.UpdateGatePassWorkflowMasterRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        bool? isReturnable = null;
                        if (ddlSearchReturnType.SelectedValue != "-1")
                        {
                            isReturnable = Convert.ToBoolean(Convert.ToInt32(ddlSearchReturnType.SelectedValue));
                        }
                        Result rstgv = GPWS.GetGatePassWorkflowData(Convert.ToInt32(ddlSearchProperty.SelectedValue), isReturnable, ddlSearchIssueType.SelectedValue.ToString());
                        this.gv_GatePassWorkflow.Visible = true;
                        this.gv_GatePassWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_GatePassWorkflow.DataBind();
                        //rstgv.ResultSet.Tables[0].Clear();
                        lblerror.Text = "Record has been updated successfully.";
                        btnSave.Text = "Save";
                        ClearFields();
                    }
                }
            }
            else
            {
                lblerror.Text = "Fields marked with * are mandatory";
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
        this.ddlSearchProperty.SelectedValue = "-1";
        gv_GatePassWorkflow.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue));
        //Result rst = GPWS.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue));
    }

    protected void gv_GatePassWorkflow_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        GridViewRow row = gv_GatePassWorkflow.SelectedRow;
        this.hdnGatePassWorkflow_Id.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[3].Text.Trim();
        this.ddlApprovalSequence.SelectedValue = row.Cells[4].Text.Trim();
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue));
        this.ddlFunctionalCode.SelectedValue = row.Cells[5].Text;
        this.chkbx_IsHod.Checked = row.Cells[7].Text.Trim() == "Yes" ? true : false;
        this.chkbx_IsLastApproved.Checked = row.Cells[8].Text.Trim() == "Yes" ? true : false;
        this.chkbx_IsActive.Checked = row.Cells[13].Text.Trim() == "Yes" ? true : false;
        this.ddlReturnType.SelectedValue = (row.Cells[14].Text.Trim() == "Yes") ? "1" : "0";
        this.ddlIssueType.SelectedValue= ddlIssueType.Items.FindByText(row.Cells[15].Text.Trim()).Value;
        this.chkbx_chkoutuser.Checked = row.Cells[16].Text.Trim() == "Yes" ? true : false;
        this.chkbxIsFirstApprovedUser.Checked = row.Cells[17].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    #endregion
}