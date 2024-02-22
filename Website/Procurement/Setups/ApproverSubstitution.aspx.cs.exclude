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

public partial class Procurement_Setups_ApproverSubstitution : System.Web.UI.Page
{
    #region Declaration
    int FormID = 415;
    private ApproverSubstitutionBAL BPO;
    private P2PRoles UserRole;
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
        Result rst = BPO.GetStartUpData(User.Identity.Name);
        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_Id";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "0"));

        ddlProperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
        HttpContext.Current.Session["SelectedProperty"] = ddlProperty.SelectedValue;

        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[2];

        ddlSearchProperty.DataSource = rst.ResultSet.Tables[0];
        ddlSearchProperty.DataTextField = "Branch_Name";
        ddlSearchProperty.DataValueField = "Branch_Id";
        ddlSearchProperty.DataBind();
        ddlSearchProperty.Items.Insert(0, new ListItem("--Select---", "-1"));

        if (UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport)
        {
            ddlProperty.Enabled = false;
            ddlSearchProperty.Enabled = false;
            ddlSearchProperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
            var selectedUser = rst.ResultSet.Tables[2].AsEnumerable().FirstOrDefault(x => x["Employee_ID"].ToString() == AppUtility.GetEmployeeID);
            if (selectedUser != null)
            {
                txtUserFrom.Text = selectedUser["Employee_Name"].ToString();
                hdnFrom.Value = AppUtility.GetEmployeeID;
            }
            txtUserFrom.Enabled = false;
            chkIsResigned.Enabled = false;
        }
        //for add this should be checked and disabled
        chkIsActive.Checked = true;
        chkIsActive.Enabled = false;
    }

    private void ClearFields()
    {
        this.hdnApproverSubtitutionId.Value = "";
        this.ddlIsImmediate.SelectedValue = "-1";
        this.txtStartDate.Text = "";
        this.txtEndDate.Text = "";
        this.hdnTo.Value = "0";
        this.txtUserTo.Text = "";
        this.chkIsResigned.Checked = false;

        if (!(UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport))
        {
            this.ddlProperty.SelectedValue = "0";
            this.ddlSearchProperty.SelectedValue = "-1";
            this.hdnFrom.Value = "0";
            this.txtUserFrom.Text = "";
        }
    }

    private void setEnableControls(Boolean status)
    {
        //Search disable
        this.chkIsResigned.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        BPO = new ApproverSubstitutionBAL();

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
                        UserRole=(Roles)rst.ResultSet.Tables[0].Rows[0]["Role_ID"];
                        HttpContext.Current.Session["UserRole"] = UserRole;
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
        else
        {
            UserRole = (Roles)HttpContext.Current.Session["UserRole"];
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
                    BPO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    if (string.IsNullOrEmpty(this.txtStartDate.Text))
                    {
                        BPO.Start_Date = null;
                    }
                    else
                    {
                        BPO.Start_Date = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtStartDate.Text));
                    }

                    if (string.IsNullOrEmpty(this.txtEndDate.Text))
                    {
                        BPO.End_Date = null;
                    }
                    else
                    {
                        BPO.End_Date = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEndDate.Text));
                    }
                    BPO.Is_Immediate = (this.ddlIsImmediate.SelectedValue == "1") ? true : false;
                    BPO.Is_Resigned = this.chkIsResigned.Checked;
                    BPO.User_Id_From = Convert.ToInt64(this.hdnFrom.Value);
                    BPO.User_Id_To = Convert.ToInt64(this.hdnTo.Value);
                    BPO.Is_Active = chkIsActive.Checked;
                    BPO.Is_Closed = false;
                    BPO.Created_By = User.Identity.Name;
                    BPO.Created_Date = DateTime.Now;
                    BPO.Is_Job_Run = false;

                    rst = BPO.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rstgv = BPO.GetData(
                            Convert.ToInt32(this.ddlSearchProperty.SelectedValue),
                            this.txtSearchDate.Text,
                            ((UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport) ? Convert.ToInt32(this.hdnFrom.Value) : -1));
                        this.gv_ApproverSubstitution.Visible = true;
                        this.gv_ApproverSubstitution.DataSource = rstgv.ResultSet.Tables[0];
                        this.gv_ApproverSubstitution.DataBind();
                        ClearFields();
                        lblerror.Text = "Record has been saved successfully.";
                    }
                    else
                    {
                        ClearFields();
                        lblerror.Text = rst.Message.ToString();
                    }

                }
                else if (this.btnSave.Text == "Update")
                {
                    lblerror.Text = "";
                    BPO.Setup_Approver_Substitution_Id = Convert.ToInt32(this.hdnApproverSubtitutionId.Value);
                    BPO.Branch_Id = Convert.ToInt32(this.ddlProperty.SelectedValue);
                    if (string.IsNullOrEmpty(this.txtStartDate.Text))
                    {
                        BPO.Start_Date = null;
                    }
                    else
                    {
                        BPO.Start_Date = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtStartDate.Text));
                    }

                    if (string.IsNullOrEmpty(this.txtEndDate.Text))
                    {
                        BPO.End_Date = null;
                    }
                    else
                    {
                        BPO.End_Date = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEndDate.Text));
                    }
                    BPO.Is_Immediate = (this.ddlIsImmediate.SelectedValue == "1") ? true : false;
                    BPO.Is_Resigned = this.chkIsResigned.Checked;
                    BPO.User_Id_From = Convert.ToInt64(this.hdnFrom.Value);
                    BPO.User_Id_To = Convert.ToInt64(this.hdnTo.Value);
                    BPO.Modified_By = User.Identity.Name;
                    BPO.Modified_Date = DateTime.Now;
                    BPO.Is_Active = chkIsActive.Checked;

                    if (this.ddlProperty.SelectedValue == "0")
                    {
                        lblerror.Text = "Property is required.";
                    }
                    else
                    {
                        rst = BPO.UpdateRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            Result rstgv = BPO.GetData(
                            Convert.ToInt32(this.ddlSearchProperty.SelectedValue),
                            this.txtSearchDate.Text,
                            ((UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport) ? Convert.ToInt32(this.hdnFrom.Value) : -1));
                            this.gv_ApproverSubstitution.Visible = true;
                            this.gv_ApproverSubstitution.DataSource = rstgv.ResultSet.Tables[0];
                            this.gv_ApproverSubstitution.DataBind();
                            ClearFields();
                            lblerror.Text = "Record has been updated successfully.";
                            btnSave.Text = "Save";
                        }
                        else
                        {
                            ClearFields();
                            lblerror.Text = rst.Message.ToString();
                        }
                        showHideForUpdate(true);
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
        Result rstgv = BPO.GetData(
                        Convert.ToInt32(this.ddlSearchProperty.SelectedValue),
                        this.txtSearchDate.Text,
                        ((UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport) ? Convert.ToInt32(this.hdnFrom.Value) : -1));
        this.gv_ApproverSubstitution.Visible = true;
        this.gv_ApproverSubstitution.DataSource = rstgv.ResultSet.Tables[0];
        this.gv_ApproverSubstitution.DataBind();
        rstgv.ResultSet.Tables[0].Clear();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        showHideForUpdate(true);
        this.btnSave.Text = "Save";
        this.lblerror.Text = "";
    }
    protected void gv_ApproverSubstitution_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblerror.Text = string.Empty;
        GridViewRow row = gv_ApproverSubstitution.SelectedRow;
        this.hdnApproverSubtitutionId.Value = row.Cells[1].Text.Trim();
        this.ddlProperty.SelectedValue = row.Cells[2].Text.Trim();
        HttpContext.Current.Session["SelectedProperty"] = ddlProperty.SelectedValue;
        this.txtUserFrom.Text = row.Cells[10].Text.Trim();
        this.hdnFrom.Value = row.Cells[3].Text.Trim();
        this.txtUserTo.Text = row.Cells[11].Text.Trim();
        this.hdnTo.Value = row.Cells[4].Text.Trim();
        this.txtStartDate.Text = row.Cells[6].Text.Trim();
        if (row.Cells[9].Text == "Yes") // is resigned
        {
            this.txtEndDate.Text = "";
            divEndDate.Visible = false;
        }
        else
        {
            this.txtEndDate.Text = row.Cells[7].Text.Trim();
            divEndDate.Visible = true;
        }
        this.ddlIsImmediate.SelectedValue = row.Cells[8].Text.Trim() == "Yes" ? "1" : "0";
        this.chkIsResigned.Checked = row.Cells[9].Text == "Yes" ? true : false;
        this.chkIsActive.Checked = row.Cells[17].Text == "Yes" ? true : false;
        this.btnSave.Text = "Update";
        showHideForUpdate(false);
    }

    protected void showHideForUpdate(bool status)
    {
        ddlIsImmediate.Enabled = status;
        txtUserTo.Enabled = status;
        chkIsActive.Enabled = !status;
        if (!(UserRole != Roles.Administrator && UserRole != Roles.CustomerSupport))
        {
            chkIsResigned.Enabled = status;
            ddlProperty.Enabled = status;
            txtUserFrom.Enabled = status;
        }
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGrid();
    }
    protected void chkIsResigned_CheckedChanged(object sender, EventArgs e)
    {
        if (chkIsResigned.Checked)
        {
            imgStartDate.Visible = false;
            txtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            divEndDate.Visible = false;
            txtEndDate.Text = "";
            ddlIsImmediate.SelectedValue = "1";
            ddlIsImmediate.Enabled = false;
        }
        else
        {
            imgStartDate.Visible = true;
            divEndDate.Visible = true;
            ddlIsImmediate.Enabled = true;
        }
    }
    protected void txtStartDate_TextChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        int compare = DateTime.Compare(UtilityMethods.GetMDYFormat(txtStartDate.Text).AddDays(1), DateTime.Now);
        if (compare < 1)
        {
            txtStartDate.Text = "";
            lblerror.Text = "Please select date after current date";
        }
    }
    protected void txtEndDate_TextChanged(object sender, EventArgs e)
    {
        lblerror.Text = "";
        if (string.IsNullOrEmpty(txtStartDate.Text))
        {
            txtStartDate.Text = "";
            lblerror.Text = "Please select start date first";
        }
        else if (txtStartDate.Text == txtEndDate.Text)
        {
            txtEndDate.Text = "";
            lblerror.Text = "End date should not equal to start date";
        }
        else
        {
            int compare = DateTime.Compare(UtilityMethods.GetMDYFormat(txtEndDate.Text).AddDays(1), UtilityMethods.GetMDYFormat(txtStartDate.Text));
            if (compare < 1)
            {
                txtEndDate.Text = "";
                lblerror.Text = "Please select date greater then start date";
            }

        }
    }

    protected void ddlIsImmediate_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlIsImmediate.SelectedValue == "1")
        {
            imgStartDate.Visible = false;
            txtStartDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }
        else
        {
            imgStartDate.Visible = true;
        }
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        HttpContext.Current.Session["SelectedProperty"] = ddlProperty.SelectedValue;
        this.hdnFrom.Value = "0";
        this.txtUserFrom.Text = "";
        this.hdnTo.Value = "0";
        this.txtUserTo.Text = "";
    }
    #endregion

    #region Web Methods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeesList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Employees"];
        string selectedProperty = (HttpContext.Current.Session["SelectedProperty"] == null) ? "0" : HttpContext.Current.Session["SelectedProperty"].ToString();
        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name like  '%" + prefixText + "%' AND Branch_Id =" + selectedProperty;
            dv.Sort = "Employee_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString(), dvr["Employee_Name"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
}