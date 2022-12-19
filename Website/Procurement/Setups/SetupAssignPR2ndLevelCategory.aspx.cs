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

public partial class Procurement_SetupAssignPR2ndLevelCategory : System.Web.UI.Page
{
    #region Declaration
    int FormID = 316;
    private PRApproval2ndLevelCategoryBAL PRC;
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
        if (this.btnSave.Text != "Update")
        {
            PRC = new PRApproval2ndLevelCategoryBAL();

            Result rstExpenditureType = PRC.fillddlExpenditureType();
            ddlExpenditureType.DataSource = rstExpenditureType.ResultSet.Tables[0];
            ddlExpenditureType.DataTextField = "Expenditure_Type_Name";
            ddlExpenditureType.DataValueField = "Expenditure_Type_ID";
            ddlExpenditureType.DataBind();
            ddlExpenditureType.Items.Insert(0, new ListItem("--Select---", "0"));

            Result rstProperty = PRC.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
            ddlProperty.DataSource = rstProperty.ResultSet.Tables[0];
            ddlProperty.DataTextField = "Branch_Name";
            ddlProperty.DataValueField = "Branch_Id";
            ddlProperty.DataBind();
            ddlProperty.Items.Insert(0, new ListItem("--Select---", "0"));

            Result rstCCode = PRC.fillddlCategoryCode();
            cblCategory.DataSource = rstCCode.ResultSet.Tables[0];
            cblCategory.DataTextField = "Category_Name";
            cblCategory.DataValueField = "Category_ID";
            cblCategory.DataBind();

            Result rstCCCode = PRC.fillddlCategoryCode();
            cblCategories_Search.DataSource = rstCCCode.ResultSet.Tables[0];
            cblCategories_Search.DataTextField = "Category_Name";
            cblCategories_Search.DataValueField = "Category_ID";
            cblCategories_Search.DataBind();

            Result rstPRType = PRC.fillddlPRType();
            ddlPRType.DataSource = rstPRType.ResultSet.Tables[0];
            ddlPRType.DataTextField = "AMR_Type_Name";
            ddlPRType.DataValueField = "AMR_Type_ID";
            ddlPRType.DataBind();
            ddlPRType.Items.Insert(0, new ListItem("--Select---", "0"));

            Result rstPRType1 = PRC.fillddlPRType();
            ddlcmbPrType.DataSource = rstPRType1.ResultSet.Tables[0];
            ddlcmbPrType.DataTextField = "AMR_Type_Name";
            ddlcmbPrType.DataValueField = "AMR_Type_ID";
            ddlcmbPrType.DataBind();
            ddlcmbPrType.Items.Insert(0, new ListItem("All", "-1"));

            Result rstlexpenType = PRC.fillddlExpenditureType();
            ddlexpenType.DataSource = rstlexpenType.ResultSet.Tables[0];
            ddlexpenType.DataTextField = "Expenditure_Type_Name";
            ddlexpenType.DataValueField = "Expenditure_Type_ID";
            ddlexpenType.DataBind();
            ddlexpenType.Items.Insert(0, new ListItem("All", "-1"));

            Result rstddlPropertySearch = PRC.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
            ddlPropertySearch.DataSource = rstddlPropertySearch.ResultSet.Tables[0];
            ddlPropertySearch.DataTextField = "Branch_Name";
            ddlPropertySearch.DataValueField = "Branch_Id";
            ddlPropertySearch.DataBind();
            ddlPropertySearch.Items.Insert(0, new ListItem("All", "-1"));

        Result rstgv = PRC.GetData();
        this.gv_PRApproval2ndLevelCategory.Visible = true;
        this.gv_PRApproval2ndLevelCategory.DataSource = rstgv.ResultSet.Tables[0];
        this.gv_PRApproval2ndLevelCategory.DataBind();
        rstgv.ResultSet.Tables[0].Clear();
        }
        else
        {
            bool ActiveStatus;
            if (ddlActiveStatus.SelectedValue == "1")
            {
                ActiveStatus = true;
            }
            else
            {
                ActiveStatus = false;
            }
            Result rstgv = PRC.GetSearchData(ddlPropertySearch.SelectedValue, txtsrEmployeeCode.Text == string.Empty ? "-1" : txtsrEmployeeCode.Text.Split('|')[0].ToString(), ddlcmbPrType.SelectedValue, ddlexpenType.SelectedValue, Convert.ToBoolean(Convert.ToInt32(rblsrCatalogNonCatalogue.SelectedValue)), txtCategoriesHidden.Text, ActiveStatus);
            this.gv_PRApproval2ndLevelCategory.Visible = true;
            this.gv_PRApproval2ndLevelCategory.DataSource = rstgv.ResultSet.Tables[0];
            this.gv_PRApproval2ndLevelCategory.DataBind();
            rstgv.ResultSet.Tables[0].Clear();
        }

        HttpContext.Current.Session["EmployeesList"] = FunctionalCode(Convert.ToInt32(ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked).ResultSet.Tables[0];
        ClearFields();
    }

    private void ClearFields()
    {
        this.hdnPRApprovalCategory_Code.Value = string.Empty;
        this.hdnEmployee_Code.Value = string.Empty;
        this.txtValueFrom.Text = string.Empty;
        this.txtValueTo.Text = string.Empty;
        this.ddlExpenditureType.SelectedValue = "0";
        this.rblCatalogNonCatalogue.SelectedValue = "1";
        this.ddlProperty.SelectedValue = "0";
        this.txtEmployeeCode.Text = string.Empty;
        this.ddlPRType.SelectedValue = "0";
        this.txtCategory.Text = string.Empty;
        this.chkbx_IsActive.Checked = true;
        this.chkbx_IsHoAuthority.Checked = false;
        this.chkBudgeted.Checked = false;
    }

    private Result FunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
    {
        Result rst = PRC.fillEmployees(Branch_Id, IsHOAuthority);
        HttpContext.Current.Session["EmployeesList"] = rst.ResultSet.Tables[0];
        return rst;
    }

    private bool Validate()
    {
        if (String.IsNullOrWhiteSpace(this.txtValueFrom.Text) || String.IsNullOrWhiteSpace(this.txtValueTo.Text) || this.ddlProperty.SelectedValue == "0" || this.ddlExpenditureType.SelectedValue == "0" || this.cblCategory.SelectedValue == "0" || this.ddlPRType.SelectedValue == "0")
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
        this.ddlPRType.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.ddlExpenditureType.Enabled = status;
        this.txtCategory.Enabled = status;
        this.txtEmployeeCode.Enabled = status;
        this.chkBudgeted.Enabled = status;
        this.chkbx_IsActive.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        PRC = new PRApproval2ndLevelCategoryBAL();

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
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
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

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        PRC = new PRApproval2ndLevelCategoryBAL();
        try
        {
            Page.Validate();
            if (Page.IsValid == true)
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
                    PRC.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    PRC.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    PRC.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    PRC.Employee_ID = Convert.ToInt64(this.hdnEmployee_Code.Value);
                    PRC.SelectedCategories = this.txtCategory.Text.Trim();
                    PRC.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    PRC.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    PRC.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    PRC.Created_By = User.Identity.Name.ToString();
                    PRC.Is_Active = this.chkbx_IsActive.Checked;
                    PRC.Is_Budgeted = this.chkBudgeted.Checked;
                    PRC.IsHOAuthority = this.chkbx_IsHoAuthority.Checked;
                    rst = PRC.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        LoadStartupData();
                        lblerror.Text = "Record has been saved successfully.";
                    }
                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    PRC.PRCatgeoryApproval_Id = Convert.ToInt32(this.hdnPRApprovalCategory_Code.Value);
                    PRC.Value_From = Convert.ToInt64(this.txtValueFrom.Text.Trim());
                    PRC.Value_To = Convert.ToInt64(this.txtValueTo.Text.Trim());
                    PRC.Expenditure_Type_ID = Convert.ToInt32(this.ddlExpenditureType.SelectedValue);
                    PRC.Employee_ID = Convert.ToInt64(this.hdnEmployee_Code.Value);
                    PRC.SelectedCategories = this.txtCategory.Text.Trim();
                    PRC.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    PRC.IsCatalogue = Convert.ToBoolean(CatNonCat);
                    PRC.PR_Type_ID = Convert.ToInt64(this.ddlPRType.SelectedValue);
                    PRC.Modified_By = User.Identity.Name.ToString();
                    PRC.Is_Active = this.chkbx_IsActive.Checked;
                    PRC.Is_Budgeted = this.chkBudgeted.Checked;
                    PRC.IsHOAuthority = this.chkbx_IsHoAuthority.Checked;
                    rst = PRC.UpdateRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        LoadStartupData(); 
                        lblerror.Text = "Record has been updated successfully.";
                        btnSave.Text = "Save";
                    }
                }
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
        rfvEmployeeCode.Text = string.Empty;
        rfvCategory.Text = string.Empty;
        rfvEmployeeCode.Text = string.Empty;
        rfvExpenditureType.Text = string.Empty;
        rfvProperty.Text = string.Empty;
        rfvPRType.Text = string.Empty;
        rfvValueFrom.Text = string.Empty;
        rfvValueTo.Text = string.Empty;
    }

    protected void cblCategory_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        foreach (ListItem lst in cblCategory.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }
        }
        txtCategory.Text = String.Join(",", values.ToArray());
    }

    protected void gv_PRApproval2ndLevelCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        List<string> values = new List<string>();
        PRC = new PRApproval2ndLevelCategoryBAL();
        GridViewRow row = gv_PRApproval2ndLevelCategory.SelectedRow;
        this.hdnPRApprovalCategory_Code.Value = row.Cells[1].Text.Trim();
        this.txtValueFrom.Text = row.Cells[3].Text.Trim();
        this.txtValueTo.Text = row.Cells[4].Text.Trim();
        this.ddlExpenditureType.SelectedValue = row.Cells[5].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[7].Text.Trim();
        this.ddlPRType.SelectedValue = row.Cells[8].Text.Trim();

        this.hdnEmployee_Code.Value = row.Cells[10].Text.Trim();
        this.txtEmployeeCode.Text = row.Cells[11].Text.Trim();
        this.chkbx_IsHoAuthority.Checked = row.Cells[16].Text.Trim() == "Yes" ? true : false;

        Result rst = PRC.Get2ndLevelMappingData(Convert.ToInt32(this.hdnPRApprovalCategory_Code.Value));
        for (int i = 0; i < rst.ResultSet.Tables[0].Rows.Count; i++)
        {
            if (rst.ResultSet.Tables[0].Rows[i]["Flag"].ToString() == "1")
            {
                cblCategory.Items[i].Selected = true;
                var BranchName = rst.ResultSet.Tables[0].Rows[i][2].ToString();
                values.Add(BranchName.ToString());
            }
            else
            {
                cblCategory.Items[i].Selected = false;
            }
        }
        this.txtCategory.Text = String.Join(",", values.ToArray());
        this.rblCatalogNonCatalogue.SelectedValue = row.Cells[14].Text.Trim() == "Yes" ? "1" : "0";
        this.chkbx_IsActive.Checked = row.Cells[21].Text.Trim() == "Yes" ? true : false;
        this.chkBudgeted.Checked = row.Cells[15].Text.Trim() == "Yes" ? true : false;

        HttpContext.Current.Session["EmployeesList"] = FunctionalCode(Convert.ToInt32(ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked).ResultSet.Tables[0];

        this.btnSave.Text = "Update";
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        HttpContext.Current.Session["EmployeesList"] = FunctionalCode(Convert.ToInt32(ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked).ResultSet.Tables[0];
        txtEmployeeCode.Text = string.Empty;
    }

    protected void chkbx_IsHoAuthority_CheckedChanged(object sender, EventArgs e)
    {
        HttpContext.Current.Session["EmployeesList"] = FunctionalCode(Convert.ToInt32(ddlProperty.SelectedValue), chkbx_IsHoAuthority.Checked).ResultSet.Tables[0];
        txtEmployeeCode.Text = string.Empty;
    }

    protected void ddlPropertySearch_SelectedIndexChanged(object sender, EventArgs e)
    {
        HttpContext.Current.Session["EmployeesList"] = FunctionalCode(Convert.ToInt32(ddlPropertySearch.SelectedValue), chkbx_IsHoAuthority.Checked).ResultSet.Tables[0];
        txtsrEmployeeCode.Text = string.Empty;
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        bool ActiveStatus;
        if (ddlActiveStatus.SelectedValue == "1")
        {
            ActiveStatus = true;
        }
        else
        {
            ActiveStatus = false;
        }
        Result rstgv = PRC.GetSearchData(ddlPropertySearch.SelectedValue, txtsrEmployeeCode.Text == string.Empty ? "-1" : txtsrEmployeeCode.Text.Split('|')[0].ToString(), ddlcmbPrType.SelectedValue, ddlexpenType.SelectedValue, Convert.ToBoolean(Convert.ToInt32(rblsrCatalogNonCatalogue.SelectedValue)), txtCategoriesHidden.Text, ActiveStatus);
        this.gv_PRApproval2ndLevelCategory.Visible = true;
        this.gv_PRApproval2ndLevelCategory.DataSource = rstgv.ResultSet.Tables[0];
        this.gv_PRApproval2ndLevelCategory.DataBind();
        rstgv.ResultSet.Tables[0].Clear();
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