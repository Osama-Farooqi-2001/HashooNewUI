using Modules.Common;
using RFQ.BAL.Setups;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RFQ_Setups_RFQ_ApprovalHierarchy : System.Web.UI.Page 
{
    #region Declaration
    int FormID = 370;
    private RFQApprovalHierarchyBAL RFQB;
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
        RFQB = new RFQApprovalHierarchyBAL();

      

  

        Result rstProperty = RFQB.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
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

    private void FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rstFCode = RFQB.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        ddlFunctionalCode.DataSource = rstFCode.ResultSet.Tables[0];
        ddlFunctionalCode.DataTextField = "Designation";
        ddlFunctionalCode.DataValueField = "F_Code";
        ddlFunctionalCode.DataBind();
        ddlFunctionalCode.Items.Insert(0, new ListItem("---Select---", "0"));
    }

    private void ClearFields()
    {
        this.hdnRFQApprovalId_Code.Value = "";
        //this.txtValueFrom.Text = "";
        //this.txtValueTo.Text = "";
     
        this.ddlProperty.SelectedValue = "0";
        this.ddlApprovalSequence.SelectedValue = "0";
        this.txtBranchType.Text = string.Empty;
        this.ddlFunctionalCode.SelectedValue = "0";
       
        this.chkbx_IsHod.Checked = false;
        this.chkbx_IsLastApproved.Checked = false;
     
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
    }

    //private bool Validate()
    //{
    //    if (String.IsNullOrWhiteSpace(this.ddlProperty.SelectedValue == "0"   || ddlApprovalSequence.SelectedValue == "0")
    //    {
    //        return false;
    //    }
    //    else
    //    {
    //        return true;
    //    }
    //}

    #endregion
    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        RFQB = new RFQApprovalHierarchyBAL();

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
        RFQB = new RFQApprovalHierarchyBAL();
        try
        {
           
                if (this.ddlProperty.SelectedValue == "0" || ddlApprovalSequence.SelectedValue == "0")
                {
                    lblerror.Text = "Please select Property and ApprovalSequence.";
                    return ;
                }
                else
                {
                    if (this.btnSave.Text == "Save")
                    {

                        lblerror.Text = "";
                        //RFQB.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                        //RFQB.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());

                        RFQB.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                        RFQB.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                        RFQB.Is_Hod = this.chkbx_IsHod.Checked;
                        RFQB.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                        RFQB.Branch_Type = this.txtBranchType.Text.Trim();
                        RFQB.Is_Last_Approved = this.chkbx_IsLastApproved.Checked;



                        RFQB.Created_By = AppUtility.GetEmployeeID.ToString();
                        RFQB.Is_Active = this.chkbx_IsActive.Checked;
                        RFQB.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                        if (ddlFunctionalCode.SelectedValue == "0" && chkbx_IsHod.Checked == false)
                        {
                            lblerror.Text = "Designation or HOD is required.";
                        }
                        else
                        {
                            rst = RFQB.InsertRecord();
                            if ((bool)rst.IsSuccessful)
                            {
                                Result rstgv = RFQB.GetData(this.ddlProperty.SelectedValue);
                                this.gv_PRApprovalHierarchy.Visible = true;
                                this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                                this.gv_PRApprovalHierarchy.DataBind();
                                rstgv.ResultSet.Tables[0].Clear();

                                ClearFields();
                                lblerror.Text = "Record has been saved successfully.";
                               
                                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Record has been saved successfully.');window.location.href='../../RFQ/Setups/RFQ_ApprovalHierarchy.aspx'", true);
                            }
                        }
                    }
                    else if (this.btnSave.Text == "Update")
                    {
                        lblerror.Text = "";
                        RFQB.RFQApproval_Id = Convert.ToInt32(this.hdnRFQApprovalId_Code.Value);
                        //RFQB.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                        //RFQB.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());

                        RFQB.Approval_Sequence = this.ddlApprovalSequence.SelectedValue;
                        RFQB.Functional_Code = Convert.ToInt64(this.ddlFunctionalCode.SelectedValue);
                        RFQB.Is_Hod = this.chkbx_IsHod.Checked;
                        RFQB.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                        RFQB.Branch_Type = this.txtBranchType.Text.Trim();
                        RFQB.Is_Last_Approved = this.chkbx_IsLastApproved.Checked;

                        RFQB.Modified_By = AppUtility.GetEmployeeID.ToString();
                        RFQB.Is_Active = this.chkbx_IsActive.Checked;
                        RFQB.Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                        if (ddlFunctionalCode.SelectedValue == "0" && chkbx_IsHod.Checked == false)
                        {
                            lblerror.Text = "Designation or HOD is required.";
                        }
                        else
                        {
                            rst = RFQB.UpdateRecord();
                            if ((bool)rst.IsSuccessful)
                            {
                                Result rstgv = RFQB.GetData(this.ddlProperty.SelectedValue);
                                this.gv_PRApprovalHierarchy.Visible = true;
                                this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
                                this.gv_PRApprovalHierarchy.DataBind();
                                rstgv.ResultSet.Tables[0].Clear();
                                ClearFields();
                                lblerror.Text = "Record has been updated successfully.";
                                btnSave.Text = "Save";
                                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Record has been saved successfully.');window.location.href='../../RFQ/Setups/RFQ_ApprovalHierarchy.aspx'", true); 
                            }
                        }
                    }

                    else
                    {
                        //lblerror.Text = "Fields marked with * are mandatory";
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
        //if ( ddlSearchProperty.SelectedValue == "-1")
        //{
        //    lblerror.Text = "Fields marked with * are mandatory";
        //}
        //else
        //{
            lblerror.Text = string.Empty;
            Result rstgv = RFQB.GetData(ddlSearchProperty.SelectedValue);
            this.gv_PRApprovalHierarchy.Visible = true;
            this.gv_PRApprovalHierarchy.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_PRApprovalHierarchy.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
     //   }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
    
        this.ddlSearchProperty.SelectedValue = "-1";
        gv_PRApprovalHierarchy.Visible = false;
        //rfvValueFrom.Enabled = false;
        //rfvValueFrom.Visible = false;
        //rfvValueto.Enabled = false;
        //rfvValueto.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
     
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        Result rst = RFQB.fillddlFunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.txtBranchType.Text = rst.ResultSet.Tables[1].Rows[0]["Branch_Type"].ToString();
    }

    protected void gv_PRApprovalHierarchy_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        RFQB = new RFQApprovalHierarchyBAL();
        GridViewRow row = gv_PRApprovalHierarchy.SelectedRow;
        this.hdnRFQApprovalId_Code.Value = row.Cells[1].Text.Trim();
        //this.txtValueFrom.Text = row.Cells[3].Text.Trim();
        //this.txtValueTo.Text = row.Cells[4].Text.Trim();
      
        this.ddlProperty.SelectedItem.Text = row.Cells[2].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[3].Text.Trim();
        this.txtBranchType.Text = row.Cells[4].Text.Trim();
      
        this.ddlApprovalSequence.SelectedValue = row.Cells[5].Text.Trim();
        this.chkbx_IsHoAuthority.Checked = row.Cells[10].Text.Trim() == "Yes" ? true : false;
        FunctionalCode(Convert.ToInt32(this.ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked);
        this.ddlFunctionalCode.SelectedValue = row.Cells[6].Text.Trim();
        this.chkbx_IsHod.Checked = row.Cells[8].Text == "Yes" ? true : false;
        this.chkbx_IsLastApproved.Checked = row.Cells[9].Text == "Yes" ? true : false;
    
        this.chkbx_IsActive.Checked = row.Cells[16].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
        //rfvValueFrom.Enabled = false;
        //rfvValueFrom.Visible = false;
        //rfvValueto.Enabled = false;
        //rfvValueto.Visible = false;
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