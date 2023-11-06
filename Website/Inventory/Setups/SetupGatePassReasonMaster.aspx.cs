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

public partial class SetupGatePassReasonMaster : System.Web.UI.Page
{
    #region Declaration
    int FormID = 407;
    private SetupGPReasonMasterBO GPOD;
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
        Result rstProperty = GPOD.GetPropertyData(User.Identity.Name);
        ddlProperty.DataSource = rstProperty.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_Id";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "-1"));

        ddlProperty.SelectedValue= rstProperty.ResultSet.Tables[1].Rows[0][0].ToString();

        BindGrid();
    }

    private void BindGrid()
    {
        //if (string.IsNullOrEmpty(txtSearchOtherDetails.Text))
        //{
        //    lblerror.Text = "Fields marked with * are mandatory";
        //    return;
        //}
        lblerror.Text = "";
        Result rstgv = GPOD.GetGPReasonMasterData(Convert.ToInt32(ddlProperty.SelectedValue),ddlSearchIssueType.SelectedValue, txtSearchReason.Text);
        this.gv_GatePassOtherDetail.Visible = true;
        this.gv_GatePassOtherDetail.DataSource = rstgv.ResultSet.Tables[0];
        this.gv_GatePassOtherDetail.DataBind();
        rstgv.ResultSet.Tables[0].Clear();
    }

    private void ClearFields()
    {
        this.txtReason.Text = string.Empty;
        this.chkbx_Active.Checked = true;
    }

    private bool Validate()
    {
        if (this.ddlProperty.SelectedValue == "-1" || string.IsNullOrEmpty(txtReason.Text))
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
        this.txtReason.Enabled = status;
        this.chkbx_Active.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        GPOD = new SetupGPReasonMasterBO();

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
                    GPOD.Gatepass_Reason = txtReason.Text;
                    GPOD.Property_ID = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPOD.Created_By_ID = User.Identity.Name.ToString();
                    GPOD.Is_Active = this.chkbx_Active.Checked;
                    GPOD.Created_Date = DateTime.Now;
                    GPOD.Issue_Type = ddlRFTypeID.SelectedValue;
                    rst = GPOD.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        BindGrid();
                        lblerror.Text = "Record has been saved successfully.";
                        ClearFields();
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    GPOD.Gatepass_Reason_ID = Convert.ToInt32(this.hdnGatePassReasonMaster_Id.Value);
                    GPOD.Gatepass_Reason = txtReason.Text;
                    GPOD.Property_ID = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPOD.Issue_Type = ddlRFTypeID.SelectedValue;
                    GPOD.Modified_By_ID = User.Identity.Name.ToString();
                    GPOD.Is_Active = this.chkbx_Active.Checked;
                    GPOD.Modified_Date = DateTime.Now;
                    rst = GPOD.UpdateRecord();
                    if ((bool)rst.IsSuccessful)
                    {

                        BindGrid();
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
        this.txtSearchReason.Text = string.Empty;
        ddlSearchIssueType.SelectedValue = "-1";
        gv_GatePassOtherDetail.Visible = false;
        this.ddlRFTypeID.Enabled = true;
        this.txtReason.Enabled = true;
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
        txtReason.Text = string.Empty;
        chkbx_Active.Checked = false;
    }


    protected void gv_GatePassOtherDetail_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        GridViewRow row = gv_GatePassOtherDetail.SelectedRow;
        this.hdnGatePassReasonMaster_Id.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[2].Text.Trim();
        this.ddlRFTypeID.SelectedValue = row.Cells[3].Text.Trim();
        this.txtReason.Enabled = false;
        this.ddlRFTypeID.Enabled = false;
        this.txtReason.Text = HttpUtility.HtmlDecode(row.Cells[4].Text.Trim());
        this.chkbx_Active.Checked = row.Cells[9].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    #endregion
}