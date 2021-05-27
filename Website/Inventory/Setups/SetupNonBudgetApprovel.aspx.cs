using Modules.Common;
using InventoryData.BLL;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class Inventory_Setups_SetupNonBudgetApprovel : System.Web.UI.Page
{
    private LoginBusinessObject userBO;

    int ListID = 273;
    private SetupNonBudgetedApprovalBO AMRBO;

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
    public DataTable CreatedtNonBudgetedDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Non_budgeted_Detail_ID");
        dt.Columns.Add("Non_budgeted_ID");
        dt.Columns.Add("F_Code");
        dt.Columns.Add("Functional_Title");
        return dt;
    }
    public void LoadNonBudgetedDetail(DataTable dtNonBudgetedDetail)
    {
        this.gvNonBudgetedDetail.Visible = true;

        if (dtNonBudgetedDetail.Rows.Count == 0)
        {
            dtNonBudgetedDetail.Rows.Add(dtNonBudgetedDetail.NewRow()); // add empty row
            this.gvNonBudgetedDetail.DataSource = dtNonBudgetedDetail;
            //this.gvItemDetail.Columns(26).Visible = false;
            this.gvNonBudgetedDetail.ShowFooter = true;
            this.gvNonBudgetedDetail.DataBind();
            this.gvNonBudgetedDetail.Rows[0].Visible = false;
            this.gvNonBudgetedDetail.Rows[0].Controls.Clear();
            this.gvNonBudgetedDetail.Rows[0].Cells.Clear();
        }
        else
        {

            this.gvNonBudgetedDetail.DataSource = dtNonBudgetedDetail;
            this.gvNonBudgetedDetail.DataBind();
        }
        ViewState["Non_budgeted_ID"] = dtNonBudgetedDetail.Rows[dtNonBudgetedDetail.Rows.Count - 1]["Non_budgeted_ID"];

        if (ViewState["Non_budgeted_ID"].ToString() == "")
        {
            ViewState["Non_budgeted_ID"] = 0;
        }

    }

    public void PopulateBussniessObject()
    {
        AMRBO.Approval_Limit_From = Convert.ToDecimal(txtApprovalLimitFrom.Text);
        AMRBO.Approval_Limit_To = Convert.ToDecimal(txtApprovalLimitTo.Text);
        AMRBO.Frequency_Requests_Day = Convert.ToInt32(txtFrequencyPerDay.Text);
        AMRBO.Approving_Authorities = txtApprovingAuthorities.Text;
        AMRBO.Priority = Convert.ToChar(ddlPriority.SelectedValue);
        if(txtNonBudgetedApprovalID.Text == string.Empty)
        {
        AMRBO.PreparedBy = Convert.ToInt64(AppUtility.GetEmployeeID);
        AMRBO.PreparedDate = DateTime.Now;
        }
        else if (txtNonBudgetedApprovalID.Text != string.Empty) 
        {
            AMRBO.ModifyBy = Convert.ToInt64(AppUtility.GetEmployeeID);
            AMRBO.ModifyDate = DateTime.Now;    
        }
    }
    public void ClearControls(DataTable dt) 
    {
        txtNonBudgetedApprovalID.Text = string.Empty;
        txtApprovalLimitFrom.Text = string.Empty;
        txtApprovalLimitTo.Text = string.Empty;
        txtFrequencyPerDay.Text = string.Empty;
        txtApprovingAuthorities.Text = string.Empty;
        ddlPriority.SelectedValue  = "";
        LoadNonBudgetedDetail(dt);
        gvDeviationApprovalTreatment.SelectedIndex = -1;
    }
    private void GetALLListData()
    {
        Result rst = AMRBO.GetALLListData(txtApprovalAuthoritiesFromSearch.Text);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                gvDeviationApprovalTreatment.DataSource = rst.ResultSet.Tables[0];
                gvDeviationApprovalTreatment.DataBind();
                lblError.Text = "";
            }
            else
            {
                gvDeviationApprovalTreatment.EmptyDataText = "Data Not Found!";
                gvDeviationApprovalTreatment.DataSource = null;
                gvDeviationApprovalTreatment.DataBind();
            }
        }
        else
        {
            lblError.Visible = true;
            lblError.Text = rst.Message.ToString();
        }

    }
    public void LoadStartupData()
    {
        Result rst = AMRBO.GetStartUpData();

        if ((bool)rst.IsSuccessful)
        {
            Session["FunctionalTittleList"] = rst.ResultSet.Tables[0];
            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        AMRBO = new SetupNonBudgetedApprovalBO();
        userBO = new LoginBusinessObject();
        if (!IsPostBack)
        {
            Result rst = userBO.GetUserRightByForm(User.Identity.Name, ListID);
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    UserRights = rst.ResultSet.Tables[0];
                    if (UserRights != null)
                    {
                        if (!(UtilityMethods.IsRightAllowed(UserRights, ListID, "CanView")))
                        {
                            Response.Redirect("../../default.aspx");
                        }
                        if (!(UtilityMethods.IsRightAllowed(UserRights, ListID, "CanPrepare")))
                        {
                            btnSave.Visible = false;
                            btnReset.Visible = false;

                        }

                        Session["NonBudgetedDetail"] = CreatedtNonBudgetedDetailTable();
                        this.LoadNonBudgetedDetail((DataTable)Session["NonBudgetedDetail"]);
                        LoadStartupData();
                        GetALLListData();
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../../default.aspx", true);
                    }
                }
            }
        }
    }



    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetFunctionalTittleList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;

        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["FunctionalTittleList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Designation like  '%" + prefixText + "%'";
            dv.Sort = "Designation Asc";    

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["F_Code"].ToString() + " ---  " + dvr["Designation"].ToString(), dvr["F_Code"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }
    protected void txtF_Code_TextChanged(object sender, EventArgs e)
    {
        TextBox txtF_Code = (TextBox)this.gvNonBudgetedDetail.FooterRow.FindControl("txtF_Code");

        //TextBox txtFunctionalTitle = (TextBox)this.gvNonBudgetedDetail.FooterRow.FindControl("txtFunctionalTitle");
        Label txtFunctionalTitle = (Label)this.gvNonBudgetedDetail.FooterRow.FindControl("txtFunctionalTitle");

        
            string[] splitChar = new string[2];
            splitChar[0] = " --- ";
            string[] words = txtF_Code.Text.Split(splitChar, StringSplitOptions.None);
            txtFunctionalTitle.Text = words[1].ToString().Trim();
            txtF_Code.Text = words[0].ToString().Trim();
        
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            Result rst = new Result();
            if (btnSave.Text == "Save")
            {
                PopulateBussniessObject();
                rst = AMRBO.InsertRecord((DataTable)Session["NonBudgetedDetail"]);
                if ((bool)rst.IsSuccessful)
                {
                    Session["NonBudgetedDetail"] = null;
                    ClearControls(CreatedtNonBudgetedDetailTable());
                    GetALLListData();
                }
            }
            else if (btnSave.Text == "Update")
            {
                PopulateBussniessObject();
                AMRBO.ID = Convert.ToInt32(txtNonBudgetedApprovalID.Text.Trim());
                rst = AMRBO.UpdateRecord((DataTable)Session["NonBudgetedDetail"]);
                if ((bool)rst.IsSuccessful)
                {
                    Session["NonBudgetedDetail"] = null;
                    ClearControls(CreatedtNonBudgetedDetailTable());
                    GetALLListData();
                    btnSave.Text = "Save";
                }
            }
        }
        catch(Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }   
    protected void gvNonBudgetedDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        { 
        Label txtFunctionalTitle = (Label)this.gvNonBudgetedDetail.FooterRow.FindControl("txtFunctionalTitle");
            TextBox txtF_Code = (TextBox)this.gvNonBudgetedDetail.FooterRow.FindControl("txtF_Code");
            RequiredFieldValidator rfvF_CodeAdd = (RequiredFieldValidator)this.gvNonBudgetedDetail.FooterRow.FindControl("rfvF_CodeAdd");
            rfvF_CodeAdd.Enabled = true;
            if (Page.IsValid == true)
            { 
            
                 DataTable dt  = new DataTable();
                dt= (DataTable)Session["NonBudgetedDetail"];

                if (this.gvNonBudgetedDetail.Rows[0].Visible == false) 
                {
                    dt.Rows.Clear();
                }
                DataRow dr = dt.NewRow();
                dr["Non_budgeted_Detail_ID"] = Convert.ToInt32(ViewState["Non_budgeted_Detail_ID"]) + 1;
                dr["F_Code"] = txtF_Code.Text;
                dr["Functional_Title"] = txtFunctionalTitle.Text;
                dt.Rows.Add(dr);
                dt.AcceptChanges();

                ViewState["Non_budgeted_Detail_ID"] = Convert.ToInt32(ViewState["Non_budgeted_Detail_ID"]) + 1;
                Session["NonBudgetedDetail"] = dt;
                 this .gvNonBudgetedDetail.DataSource = dt;
                 this.gvNonBudgetedDetail.DataBind();
            }
        }
    }
    protected void gvNonBudgetedDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
         DataTable dt  = (DataTable) Session["NonBudgetedDetail"];
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();

        Session["NonBudgetedDetail"] = dt;
        this.LoadNonBudgetedDetail(dt);
    }
    protected void btnFind_Click(object sender, EventArgs e)
    {
        GetALLListData();
    }
    protected void gvDeviationApprovalTreatment_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = new Result();
        GridViewRow row = gvDeviationApprovalTreatment.SelectedRow;
        rst = AMRBO.GetNonBudgetedGetData(Convert.ToInt32(row.Cells[1].Text));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                txtNonBudgetedApprovalID.Text = rst.ResultSet.Tables[0].Rows[0]["Non_budgeted_ID"].ToString();
                txtApprovingAuthorities.Text = rst.ResultSet.Tables[0].Rows[0]["Approving_Authorities"].ToString();
                txtApprovalLimitFrom.Text = Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[0]["Approval_Limit_From"]).ToString("###,##0.##");
                txtApprovalLimitTo.Text = Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[0]["Approval_Limit_To"]).ToString("###,##0.##");
                ddlPriority.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Priority"].ToString();
                txtFrequencyPerDay.Text = rst.ResultSet.Tables[0].Rows[0]["Frequency_Requests_Day"].ToString();
                btnSave.Text = "Update";
            }
            if (rst.ResultSet.Tables[1].Rows.Count > 0)
            {
                Session["NonBudgetedDetail"] = rst.ResultSet.Tables[1]; 
                LoadNonBudgetedDetail(rst.ResultSet.Tables[1]);
            }
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Session["NonBudgetedDetail"] = null;
        ClearControls(CreatedtNonBudgetedDetailTable());
    }
}