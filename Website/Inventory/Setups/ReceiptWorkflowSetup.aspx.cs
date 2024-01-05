using Modules.Common;
using InventoryData.BAL;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReceiptWorkflowSetup : System.Web.UI.Page
{
    #region Declaration
    int FormID = 320;
    private ReceiptWorkflowSetupBAL RBO;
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
        RBO = new ReceiptWorkflowSetupBAL();

        Result rstProperty = RBO.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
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

    }

    private void EmployeeId(Int32 Branch_Id, bool IsHOD)
    {
        Result rstFCode = RBO.fillddlEmployeeId(Branch_Id, IsHOD);
        HttpContext.Current.Session["EmployeesList"] = rstFCode.ResultSet.Tables[0];
    }

    private void ClearFields()
    {
        this.hdnReceiptWorkflowId_Code.Value = "";
        this.ddlFormID.SelectedValue = "0";
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.txtBranchType.Text = string.Empty;
        this.txtEmployeeId.Text = "";
        this.ddlStore.SelectedValue = "0";
        this.chkbx_IsHod.Checked = false;
        this.chkbx_IsLastApproved.Checked = false;
        this.chkbx_IsActive.Checked = true;
    }

    private bool Validate()
    {
        if (this.ddlFormID.SelectedValue == "0" || this.ddlProperty.SelectedValue == "0" || this.ddlStore.SelectedValue == "0" || ddlApprovalSequence.SelectedValue == "0")
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        RBO = new ReceiptWorkflowSetupBAL();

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
                        LoadStartupData();
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        RBO = new ReceiptWorkflowSetupBAL();
        try
        {
            if (Validate() == true)
            {
                if (this.btnSave.Text == "Save")
                {
                    lblerror.Text = "";
                    RBO.Form_ID = Convert.ToInt64(this.ddlFormID.SelectedValue);
                    RBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    RBO.Functional_Code = this.txtEmployeeId.Text;
                    RBO.IsHod = this.chkbx_IsHod.Checked;
                    RBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    RBO.Branch_Type = this.txtBranchType.Text.Trim();
                    RBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    RBO.Store_Id = Convert.ToInt64(this.ddlStore.SelectedValue);
                    RBO.Created_By = AppUtility.GetEmployeeID;
                    RBO.Is_Active = this.chkbx_IsActive.Checked;
                    if (this.txtEmployeeId.Text == "" && chkbx_IsHod.Checked == false)
                    {
                        lblerror.Text = "Employee ID or HOD is required.";
                    }
                    else
                    {
                        rst = RBO.InsertRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = RBO.GetData(this.ddlFormID.SelectedValue, this.ddlStore.SelectedValue, this.ddlProperty.SelectedValue, chkbx_Active.Checked);
                            this.gv_ReceiptWorkflowHierarchy.Visible = true;
                            this.gv_ReceiptWorkflowHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_ReceiptWorkflowHierarchy.DataBind();
                            rstgv.ResultSet.Tables[0].Clear();

                            ClearFields();
                            lblerror.Text = "Record has been saved successfully.";
                        }
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    RBO.ReceiptWorkflow_Id = Convert.ToInt32(this.hdnReceiptWorkflowId_Code.Value);
                    RBO.Form_ID = Convert.ToInt64(this.ddlFormID.SelectedValue);
                    RBO.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                    RBO.Functional_Code = this.txtEmployeeId.Text;
                    RBO.IsHod = this.chkbx_IsHod.Checked;
                    RBO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    RBO.Branch_Type = this.txtBranchType.Text.Trim();
                    RBO.IsLastApproved = this.chkbx_IsLastApproved.Checked;
                    RBO.Store_Id = Convert.ToInt64(this.ddlStore.SelectedValue);
                    RBO.Modified_By = AppUtility.GetEmployeeID;
                    RBO.Is_Active = this.chkbx_IsActive.Checked;
                    if (this.txtEmployeeId.Text == "" && chkbx_IsHod.Checked == false)
                    {
                        lblerror.Text = "Employee ID or HOD is required.";
                    }
                    else
                    {
                        rst = RBO.UpdateRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = RBO.GetData(this.ddlFormID.SelectedValue, this.ddlStore.SelectedValue, this.ddlProperty.SelectedValue, chkbx_Active.Checked);
                            this.gv_ReceiptWorkflowHierarchy.Visible = true;
                            this.gv_ReceiptWorkflowHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_ReceiptWorkflowHierarchy.DataBind();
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
        if (ddlSearchFormID.SelectedValue == "-1" || ddlSearchStore.SelectedValue == "-1" || ddlSearchProperty.SelectedValue == "-1")
        {
            lblerror.Text = "Fields marked with * are mandatory";
        }
        else
        {
            lblerror.Text = string.Empty;
            Result rstgv = RBO.GetData(ddlSearchFormID.SelectedValue, ddlSearchStore.SelectedValue, ddlSearchProperty.SelectedValue, chkbx_Active.Checked);
            this.gv_ReceiptWorkflowHierarchy.Visible = true;
            this.gv_ReceiptWorkflowHierarchy.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_ReceiptWorkflowHierarchy.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
        this.ddlSearchProperty.SelectedValue = "-1";
        this.ddlSearchFormID.SelectedValue = "-1";
        this.ddlSearchStore.SelectedValue = "-1";
        gv_ReceiptWorkflowHierarchy.Visible = false;
        rfvFormID.Enabled = false;
        rfvFormID.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rfvStore.Enabled = false;
        rfvStore.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {

        Result rstStore = RBO.fillddlStore(Convert.ToInt32(this.ddlProperty.SelectedValue));
        ddlStore.DataSource = rstStore.ResultSet.Tables[0];
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("--Select---", "0"));

        EmployeeId(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHod.Checked);
        Result rst = RBO.fillddlEmployeeId(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHod.Checked);
        if (rst.ResultSet.Tables[0].Rows.Count > 0)
        {
            this.txtBranchType.Text = rst.ResultSet.Tables[1].Rows[0]["Branch_Type"].ToString();
        }
        else
        {
            this.txtBranchType.Text = string.Empty;
        }
    }

    protected void gv_ReceiptWorkflowHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        RBO = new ReceiptWorkflowSetupBAL();
        GridViewRow row = gv_ReceiptWorkflowHierarchy.SelectedRow;
        this.hdnReceiptWorkflowId_Code.Value = row.Cells[1].Text.Trim();
        this.ddlFormID.SelectedValue = row.Cells[2].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[4].Text.Trim();
        this.txtBranchType.Text = row.Cells[6].Text.Trim();

        Result rstStore = RBO.fillddlStore(Convert.ToInt32(this.ddlProperty.SelectedValue));
        ddlStore.DataSource = rstStore.ResultSet.Tables[0];
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("--Select---", "0"));

        this.ddlStore.SelectedValue = row.Cells[7].Text.Trim();

        this.ddlApprovalSequence.SelectedValue = row.Cells[11].Text.Trim();
        this.chkbx_IsHod.Checked = row.Cells[12].Text == "Yes" ? true : false;
        EmployeeId(Convert.ToInt32(this.ddlProperty.SelectedValue), this.chkbx_IsHod.Checked);
        this.txtEmployeeId.Text = row.Cells[9].Text.Trim() == "&nbsp;" ? "" : row.Cells[9].Text.Trim();

        this.chkbx_IsLastApproved.Checked = row.Cells[13].Text == "Yes" ? true : false;
        this.chkbx_IsActive.Checked = row.Cells[18].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();

        rfvFormID.Enabled = false;
        rfvFormID.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rfvStore.Enabled = false;
        rfvStore.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void chkbx_IsHod_CheckedChanged(object sender, EventArgs e)
    {
        EmployeeId(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHod.Checked);
        txtEmployeeId.Text = string.Empty;
        hdnEmployee_Code.Value = string.Empty;
    }
    protected void ddlSearchProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rstSearchStore = RBO.fillddlStore(Convert.ToInt32(this.ddlSearchProperty.SelectedValue));
        ddlSearchStore.DataSource = rstSearchStore.ResultSet.Tables[0];
        ddlSearchStore.DataTextField = "Warehouse_Name";
        ddlSearchStore.DataValueField = "Warehouse_ID";
        ddlSearchStore.DataBind();
        ddlSearchStore.Items.Insert(0, new ListItem("--Select---", "-1"));
    }
    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmpployeesList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeesList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "UserName Like  '%" + prefixText + "%' ";
            dv.Sort = "UserName Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["UserName"].ToString(), dvr["Employee_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    #endregion
}