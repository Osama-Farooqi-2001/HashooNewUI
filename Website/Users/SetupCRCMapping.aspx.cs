using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using SecurityCS.BAL;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
public partial class Users_SetupCRCMapping : System.Web.UI.Page
{
    #region "Declaration"
    CRCReportBO CRCRBO;
    Int32 FormID = 306;
    private int pageSize = 20;
    #endregion

    #region "Procedure"
    private DataTable UserRights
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
    private void LoadStartUpData()
    {
        Result rst = CRCRBO.SetupCRCMappingStartUpData();
        HttpContext.Current.Session["CRC"] = rst.ResultSet.Tables[0];
        fillGVList();
    }
    private void fillGVList()
    {
        Result rst = CRCRBO.SetupCRCMappingGetData(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize, txtSearch.Text.Trim());
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;

            ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
            rst.ResultSet.Tables[1].Rows.Clear();

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            {
                ViewState["currentPageNumber"] = 1;
            }
            setPages();

            this.gvList.Visible = true;
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }
    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (Int32.Parse(lblCurrentPage.Text) == 0 | Int32.Parse(lbltotalPages.Text) == 0)
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 1)
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 0)
                    {
                        this.btnNext.Enabled = true;
                        this.btnLast.Enabled = true;
                    }
                    else
                    {
                        this.btnNext.Enabled = false;
                        this.btnLast.Enabled = false;
                    }
                }
                else
                {
                    btnPrevious.Enabled = true;
                    btnFirst.Enabled = true;

                }

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text))
                {
                    btnNext.Enabled = false;
                    btnLast.Enabled = false;
                }
                else
                {
                    btnNext.Enabled = true;
                    btnLast.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
        }
    }
    private void clearFields()
    {
        LblError.Text = string.Empty;
        txtEmployeeCRC.Text = string.Empty;
        txtBudgetCRC.Text = string.Empty;
        this.txtEmployeeCRC.Enabled = true;
        this.txtBudgetCRC.Enabled = true;
        chkIsActive.Checked = true;
        gvList.SelectedIndex = -1;
        this.btnSubmit.Text = "Save";
        //this.txtSearch.Text = string.Empty;
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        CRCRBO = new CRCReportBO();
        if (!Page.IsPostBack)
        {

            //if (UserRights == null)
            //{
            //    LoginBusinessObject userBO = new LoginBusinessObject();
            //    Result rst = userBO.GetUserRightsNew(User.Identity.Name);
            //    if ((bool)rst.IsSuccessful)
            //    {
            //        if (rst.ResultSet.Tables[0].Rows.Count > 0)
            //        {
            //            UserRights = rst.ResultSet.Tables[0];
            //        }
            //        else
            //        {
            //            Alert.Show("You aren't allowed to access the page!");
            //            Response.Redirect("~/default.aspx", true);
            //        }
            //    }
            //}

            //if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            //{
            //    Response.Redirect("~/default.aspx", true);
            //}
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.LoadStartUpData();
            this.fillGVList();
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {

            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;

                break;
            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;

                break;
            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        Result rst;
        try
        {
            if (Page.IsValid == true)
            {
                Boolean IsActive = chkIsActive.Checked;
                if (btnSubmit.Text == "Save")
                {
                    rst = CRCRBO.SetupCRCMappingSaveRecord(txtEmployeeCRC.Text.Trim(), txtBudgetCRC.Text.Trim(), Convert.ToInt32(AppUtility.GetEmployeeID), IsActive);
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.Message.ToString().Contains("CRC mapping alredy exist."))
                        {
                            LblError.Text = "CRC mapping alredy exist.";
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The record has been saved successfully.');", true);
                            this.clearFields();
                        }
                    }
                    else
                    {
                        LblError.Text = rst.Message.ToString();
                    }

                }
                else if (btnSubmit.Text == "Update")
                {
                    rst = CRCRBO.SetupCRCMappingUpdateRecord(IsActive, Convert.ToInt32(AppUtility.GetEmployeeID) ,Convert.ToInt64(hdnID.Value.Trim()));
                    if ((bool)rst.IsSuccessful)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The record has been updated successfully.');", true);
                        this.clearFields();
                    }
                    else
                    {
                        LblError.Text = rst.Message.ToString();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.clearFields();
    }
    protected void gvList_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow row = gvList.SelectedRow;
        this.txtEmployeeCRC.Enabled = false;
        this.txtBudgetCRC.Enabled = false;

        this.txtEmployeeCRC.Text = row.Cells[4].Text;
        this.txtBudgetCRC.Text = row.Cells[3].Text;
        this.chkIsActive.Checked = row.Cells[9].Text == "Yes" ? true : false;

        this.hdnID.Value = row.Cells[2].Text.Trim();

        this.btnSubmit.Text = "Update";
    }
    protected void btnFind_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }
    protected void gvList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        try
        {
            e.Row.Cells[2].Visible = false;
        }
        catch (Exception ex)
        {
            gvList.DataSource = null;
            gvList.DataBind();
        }
        
    }
    #endregion

    #region "Web Methods"
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeeCRCList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["CRC"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "CRC like  '%" + prefixText + "%' ";
            dv.Sort = "CRC Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["CRC"].ToString(), dvr["CRC"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetBudgetCRCList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["CRC"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "CRC like  '%" + prefixText + "%' ";
            dv.Sort = "CRC Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["CRC"].ToString(), dvr["CRC"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
}