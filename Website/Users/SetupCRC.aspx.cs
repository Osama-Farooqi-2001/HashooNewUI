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

public partial class Users_SetupCRC : System.Web.UI.Page
{
    #region "Declaration"
    CRCReportBO CRCRBO;
    Int32 FormID = 305;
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
        Result rst = CRCRBO.SetupCRCStartUpData();
        HttpContext.Current.Session["Region"] = rst.ResultSet.Tables[0];
        HttpContext.Current.Session["Business"] = rst.ResultSet.Tables[1];
        HttpContext.Current.Session["Department"] = rst.ResultSet.Tables[2];
        fillGVList();
    }
    private void fillGVList()
    {
        Result rst = CRCRBO.SetupCRCGetData(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize,txtSearch.Text.Trim());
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
        txtRegionName.Text = string.Empty;
        txtBusinessUnitName.Text = string.Empty;
        txtDepartmentName.Text = string.Empty;
        this.hdnRegion.Value = string.Empty;
        this.hdnBusiness.Value = string.Empty;
        this.hdnDepartment.Value = string.Empty;
        this.txtRegionName.Enabled = true;
        this.txtBusinessUnitName.Enabled = true;
        this.txtDepartmentName.Enabled = true;
        chkIsActive.Checked = true;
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
                string Region = hdnRegion.Value.Trim();
                string Business = hdnBusiness.Value.Trim();
                string Department = hdnDepartment.Value.Trim();
                Int64 CreatedByID = Convert.ToInt32(AppUtility.GetEmployeeID);
                Boolean IsActive = chkIsActive.Checked;
                if (btnSubmit.Text == "Save")
                {
                    rst = CRCRBO.SetupCRCSaveRecord(Region, Business, Department, CreatedByID, IsActive);
                    if ((bool)rst.IsSuccessful)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The record has been saved successfully.');", true);
                        this.clearFields();
                    }
                    else
                    {
                        LblError.Text = rst.Message.ToString();
                    }
                    
                }
                else if (btnSubmit.Text == "Update")
                {
                    rst = CRCRBO.SetupCRCUpdateRecord(Region, Business, Department, CreatedByID, IsActive);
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
        this.txtRegionName.Enabled = false;
        this.txtBusinessUnitName.Enabled = false;
        this.txtDepartmentName.Enabled = false;
        
        this.txtRegionName.Text = row.Cells[3].Text;
        this.txtBusinessUnitName.Text = row.Cells[5].Text;
        this.txtDepartmentName.Text = row.Cells[7].Text.Trim();
        this.chkIsActive.Checked = row.Cells[10].Text == "Yes" ? true : false;
        
        this.hdnRegion.Value = row.Cells[2].Text.Trim();
        this.hdnBusiness.Value = row.Cells[4].Text.Trim();
        this.hdnDepartment.Value = row.Cells[6].Text.Trim();

        this.btnSubmit.Text = "Update";
    }
    protected void btnFind_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }
    #endregion

    #region "Web Methods"
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetRegionCodeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Region"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Region_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Region_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Region_Name"].ToString() + " --- " + dvr["Region_Code"].ToString(), dvr["Region_Code"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetBusinessUnitCodeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Business"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Business_Unit_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Business_Unit_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Business_Unit_Name"].ToString() + " --- " + dvr["BusinessUnitCode"].ToString(), dvr["BusinessUnitCode"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetCRCCodeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Department"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' ";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString() + " --- " + dvr["DeptCode"].ToString(), dvr["DeptCode"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
}