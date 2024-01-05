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

public partial class SetupArticleWorkflow : System.Web.UI.Page
{
    #region Declaration
    int FormID = 381;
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

        Result rstCategory = GPWS.GetOverGroupCategoryData();
        ddlOverGroupCategory.DataSource = rstCategory.ResultSet.Tables[0];
        ddlOverGroupCategory.DataTextField = "Category_Name";
        ddlOverGroupCategory.DataValueField = "Category_ID";
        ddlOverGroupCategory.DataBind();
        ddlOverGroupCategory.Items.Insert(0, new ListItem("--Select---", "-1"));

        ddlOverGroupSearch.DataSource = rstCategory.ResultSet.Tables[0];
        ddlOverGroupSearch.DataTextField = "Category_Name";
        ddlOverGroupSearch.DataValueField = "Category_ID";
        ddlOverGroupSearch.DataBind();
        ddlOverGroupSearch.Items.Insert(0, new ListItem("--Select---", "-1"));

        Result rstFCode = GPWS.fillEmployeeData(false, Convert.ToInt32(ddlProperty.SelectedValue));
        HttpContext.Current.Session["EmployeesList"] = rstFCode.ResultSet.Tables[0];
        HttpContext.Current.Session["EmployeesSearchList"] = rstFCode.ResultSet.Tables[1];
    }

    private void EmployeeData(bool IsHoAuthority, Int32 Branch_Id)
    {
        Result rstFCode = GPWS.fillEmployeeData(IsHoAuthority, Branch_Id);
        HttpContext.Current.Session["EmployeesList"] = rstFCode.ResultSet.Tables[0];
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
            int EmployeeCode = 0;
            if (hdnEmployeeSearch_Code.Value == string.Empty || txtSearchEmployeeName.Text == string.Empty)
            {
                EmployeeCode = -1;
            }
            else
            {
                EmployeeCode = Convert.ToInt32(hdnEmployeeSearch_Code.Value);
            }
            Result rstgv = GPWS.GetArticleflowData(Convert.ToInt32(ddlSearchProperty.SelectedValue), Convert.ToInt32(ddlOverGroupSearch.SelectedValue), EmployeeCode,chkbx_Active.Checked);
            this.gv_ArticleWorkflow.Visible = true;
            this.gv_ArticleWorkflow.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_ArticleWorkflow.DataBind();            
        }
    }

    private void ClearFields()
    {
        this.hdnArticleWorkflow_Id.Value = string.Empty;
        this.ddlProperty.SelectedValue = "-1";
        this.ddlApprovalSequence.SelectedValue = "-1";
        this.ddlOverGroupCategory.SelectedValue = "-1";
        this.hdnEmployee_Code.Value = string.Empty;
        this.txtsrEmployeeCode.Text = string.Empty;
        this.chkbx_IsActive.Checked = true;        
        this.chkbx_IsEditable.Checked = false;
        this.chkbx_IsHoAuthority.Checked = false;
        this.chkbx_IsLastApproved.Checked = false;        
    }

    private bool Validate()
    {
        if (this.ddlProperty.SelectedValue == "-1" || this.ddlApprovalSequence.SelectedValue == "-1" || this.ddlOverGroupCategory.SelectedValue == "-1" || this.txtsrEmployeeCode.Text == string.Empty || this.hdnEmployee_Code.Value == string.Empty)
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
        this.txtsrEmployeeCode.Enabled = status;
        this.ddlApprovalSequence.Enabled = status;
        this.ddlOverGroupCategory.Enabled = status;        
        this.chkbx_IsActive.Enabled = status;
        this.chkbx_IsEditable.Enabled = status;
        this.chkbx_IsHoAuthority.Enabled = status;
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
                    GPWS.Article_Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    GPWS.Article_Employee_ID = Convert.ToInt32(this.hdnEmployee_Code.Value);
                    GPWS.Article_Property_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPWS.Article_Category_ID = Convert.ToInt32(this.ddlOverGroupCategory.SelectedValue);
                    GPWS.Article_Created_By = User.Identity.Name.ToString();
                    GPWS.Article_Is_Active = this.chkbx_IsActive.Checked;                    
                    GPWS.Article_Is_LastApproved = this.chkbx_IsLastApproved.Checked;
                    GPWS.Article_Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    GPWS.Article_Is_Editable = this.chkbx_IsEditable.Checked;

                    rst = GPWS.InsertArticleWorkflowRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = GPWS.GetArticleflowData(GPWS.Article_Property_Id, GPWS.Article_Category_ID, GPWS.Article_Employee_ID, chkbx_Active.Checked);
                        this.gv_ArticleWorkflow.Visible = true;
                        this.gv_ArticleWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_ArticleWorkflow.DataBind();
                        lblerror.Text = "Record has been saved successfully.";
                        ClearFields();
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    GPWS.ArticleWorkflow_Id = Convert.ToInt32(this.hdnArticleWorkflow_Id.Value);
                    GPWS.Article_Approval_Sequence = Convert.ToInt32(this.ddlApprovalSequence.SelectedValue);
                    GPWS.Article_Employee_ID = Convert.ToInt32(this.hdnEmployee_Code.Value);
                    GPWS.Article_Property_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    GPWS.Article_Category_ID = Convert.ToInt32(this.ddlOverGroupCategory.SelectedValue);
                    GPWS.Article_Modified_By = User.Identity.Name.ToString();
                    GPWS.Article_Is_Active = this.chkbx_IsActive.Checked;                    
                    GPWS.Article_Is_LastApproved = this.chkbx_IsLastApproved.Checked;
                    GPWS.Article_Is_HO_Authority = this.chkbx_IsHoAuthority.Checked;
                    GPWS.Article_Is_Editable = this.chkbx_IsEditable.Checked;
                    rst = GPWS.UpdateArticleWorkflowMasterRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = GPWS.GetArticleflowData(GPWS.Article_Property_Id, GPWS.Article_Category_ID, GPWS.Article_Employee_ID, chkbx_Active.Checked);
                        this.gv_ArticleWorkflow.Visible = true;
                        this.gv_ArticleWorkflow.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_ArticleWorkflow.DataBind();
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
        this.ddlProperty.SelectedValue = "-1";
        this.ddlSearchProperty.SelectedValue = "-1";
        this.ddlOverGroupCategory.SelectedValue = "-1";
        this.ddlOverGroupSearch.SelectedValue = "-1";
        this.txtsrEmployeeCode.Text = string.Empty;
        this.hdnEmployee_Code.Value = string.Empty;
        this.txtSearchEmployeeName.Text = string.Empty;
        this.hdnEmployeeSearch_Code.Value = string.Empty;
        gv_ArticleWorkflow.Visible = false;
        rfvApprovalSequence.Enabled = false;
        rfvApprovalSequence.Visible = false;
        rteProperty.Enabled = false;
        rteProperty.Visible = false;
        rfeCategory.Visible = false;
        rfeCategory.Enabled = false;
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
        EmployeeData(this.chkbx_IsHoAuthority.Checked, Convert.ToInt32(this.ddlProperty.SelectedValue));
    }

    protected void gv_ArticleWorkflow_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        GridViewRow row = gv_ArticleWorkflow.SelectedRow;
        
        this.hdnArticleWorkflow_Id.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[3].Text.Trim();
        this.hdnEmployee_Code.Value = row.Cells[4].Text;
        this.txtsrEmployeeCode.Text = row.Cells[5].Text.Trim();
        
        this.ddlOverGroupCategory.SelectedValue = row.Cells[6].Text.Trim();
        this.ddlApprovalSequence.SelectedValue = row.Cells[8].Text.Trim();
        this.chkbx_IsHoAuthority.Checked = row.Cells[10].Text.Trim() == "Yes" ? true : false;
        EmployeeData(this.chkbx_IsHoAuthority.Checked, Convert.ToInt32(this.ddlProperty.SelectedValue));
                
        this.chkbx_IsLastApproved.Checked = row.Cells[9].Text.Trim() == "Yes" ? true : false;        
        this.chkbx_IsEditable.Checked = row.Cells[11].Text.Trim() == "Yes" ? true : false;
        this.chkbx_IsActive.Checked = row.Cells[16].Text.Trim() == "Yes" ? true : false;
        this.btnSave.Text = "Update";
    }

    protected void chkbx_IsHoAuthority_CheckedChanged(object sender, EventArgs e)
    {
        Result rstFCode = GPWS.fillEmployeeData(chkbx_IsHoAuthority.Checked, Convert.ToInt32(ddlProperty.SelectedValue));
        HttpContext.Current.Session["EmployeesList"] = rstFCode.ResultSet.Tables[0];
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
            dv.RowFilter = "UserName Like '%" + prefixText + "%' ";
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

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmpployeesSearchList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeesSearchList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "UserName Like '%" + prefixText + "%' ";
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