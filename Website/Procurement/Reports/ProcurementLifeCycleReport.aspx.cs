using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Procurement_Lib.BAL;

public partial class Procurement_Reports_ProcurementLifecycleReport : System.Web.UI.Page
{
    #region "Declaration"
    int ProcLifecycleFormID = 395;
    int pageSize = 0;
    private ProcurementLifecycleBO objPROCLIFECYCLE;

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

    #endregion

    #region Procedures

    private void LoadStartUpData()
    {
        Result rst = objPROCLIFECYCLE.GetStartupData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[2].Rows[0]["C_Branch"].ToString();

        txtFromDate.Text = rst.ResultSet.Tables[1].Rows[0]["From_Date"].ToString();

        txtToDate.Text = rst.ResultSet.Tables[1].Rows[0]["To_Date"].ToString();

        HttpContext.Current.Session["MajorGroupCategory"] = rst.ResultSet.Tables[3];

        HttpContext.Current.Session["ItemArticle"] = rst.ResultSet.Tables[4];

        ddlPRTye.DataSource = rst.ResultSet.Tables[5];
        ddlPRTye.DataValueField = "AMR_Type_ID";
        ddlPRTye.DataTextField = "AMR_Type_Name";
        ddlPRTye.DataBind();
        ddlPRTye.Items.Insert(0, new ListItem("All", "-1"));

        ddlExpenseType.DataSource = rst.ResultSet.Tables[6];
        ddlExpenseType.DataValueField = "Expenditure_Type_ID";
        ddlExpenseType.DataTextField = "Expenditure_Type_Name";
        ddlExpenseType.DataBind();
        ddlExpenseType.Items.Insert(0, new ListItem("All", "-1"));

    }

    private int CalculateTotalPages(double totalrows)
    {
        return (int.Parse(Math.Ceiling(totalrows / pageSize).ToString()));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToInt64(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString();

            if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (int.Parse(ViewState["currentPageNumber"].ToString()) == 1)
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

                if (int.Parse(ViewState["currentPageNumber"].ToString()) == int.Parse(lbltotalPages.Text))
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

    private void fillGVList()
    {
        try
        {
            string sDate, eDate, PRID, ItemArticle;
            int showItems, MGCategory = 0;

            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format.";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                sDate = string.Empty;
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format.";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            if (string.IsNullOrWhiteSpace(txtGroupCategory.Text.Trim()))
            {
                MGCategory = -1;
            }
            else
            {
                MGCategory = Convert.ToInt32(hdnMGCategory.Value);
            }

            if (string.IsNullOrWhiteSpace(txtItemArticleName.Text.Trim()))
            {
                ItemArticle = "-1";
            }
            else
            {
                ItemArticle = hdnItemArticle.Value;
            }

            if (string.IsNullOrWhiteSpace(txtPRID.Text.Trim()))
            {
                PRID = "-1";
            }
            else
            {
                PRID = txtPRID.Text.Trim();
            }

            DateTime toDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text));
            DateTime fromDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text));

            TimeSpan DateDiff = toDate - fromDate;
            int DaysCount = DateDiff.Days;
            if (DaysCount < 0)
            {
                LblError.Text = "(To Date) should be greater than (From Date)";
                return;
            }
            else if (DaysCount > 30)
            {
                LblError.Text = "Please select date range within one month.";
                return;
            }
            else
            {
                LblError.Text = "";
            }

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = objPROCLIFECYCLE.GetProcurementLifecycleReportData(Convert.ToInt32(ddlProperty.SelectedValue), sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), Convert.ToInt32(ddlCatNonCat.SelectedValue), 0, ProcLifecycleFormID, MGCategory, showItems, PRID, ddlPRTye.SelectedValue, ddlExpenseType.SelectedValue, ItemArticle);
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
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

                ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
                pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                setPages();
            }

            Session["GVTransaction"] = rst.ResultSet.Tables[0];

            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
            this.LblError.Text = string.Empty;

            if (!this.ChkShowArticles.Checked)
            {
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item/Article Name").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "PR Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Expenditure Type").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "PO Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Qty").Visible = false;
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objPROCLIFECYCLE = new ProcurementLifecycleBO();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);
            ViewState["startRowIndex"] = 0;

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];
                            Session["ItemReorderLevelUserRights"] = rst.ResultSet.Tables[0];

                            if (UserRights != null)
                            {
                                if (!UtilityMethods.IsRightAllowed(UserRights, ProcLifecycleFormID, "CanView"))
                                {
                                    Response.Redirect("../../default4.aspx", true);
                                }
                            }
                            else
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                    }
                }
                LoadStartUpData();
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;

        this.fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Result rst;
            string sDate, eDate, PRID, ItemArticle;
            int showItems, MGCategory = 0;

            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format.";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                sDate = string.Empty;
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format.";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            if (string.IsNullOrWhiteSpace(txtGroupCategory.Text.Trim()))
            {
                MGCategory = -1;
            }
            else
            {
                MGCategory = Convert.ToInt32(hdnMGCategory.Value);
            }

            if (string.IsNullOrWhiteSpace(txtPRID.Text.Trim()))
            {
                PRID = "-1";
            }
            else
            {
                PRID = txtPRID.Text.Trim();
            }

            if (string.IsNullOrWhiteSpace(txtItemArticleName.Text.Trim()))
            {
                ItemArticle = "-1";
            }
            else
            {
                ItemArticle = hdnItemArticle.Value;
            }

            DateTime toDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text));
            DateTime fromDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text));

            TimeSpan DateDiff = toDate - fromDate;
            int DaysCount = DateDiff.Days;
            if (DaysCount < 0)
            {
                LblError.Text = "(To Date) should be greater than (From Date)";
                return;
            }
            else if (DaysCount > 30)
            {
                LblError.Text = "Please select date range within one month.";
                return;
            }
            else
            {
                LblError.Text = "";
            }

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            rst = objPROCLIFECYCLE.GetProcurementLifecycleReportData(Convert.ToInt32(ddlProperty.SelectedValue), sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), Convert.ToInt32(ddlCatNonCat.SelectedValue), 1, ProcLifecycleFormID, MGCategory, showItems, PRID, ddlPRTye.SelectedValue, ddlExpenseType.SelectedValue, ItemArticle);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ProcurementLifecycleReport - " + User.Identity.Name + " - " + ddlProperty.SelectedItem.Text + ".xls");
                }
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = (DataTable)Session["GVTransaction"];
        pageSize = int.Parse(_dtTemp.Rows[0]["PageSize"].ToString());
        switch (e.CommandName)
        {
            case "First":
                {
                    ViewState["currentPageNumber"] = 1;
                    ViewState["startRowIndex"] = 0;
                    break;
                }

            case "Previous":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;
                    break;
                }

            case "Next":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;
                    break;
                }

            case "Last":
                {
                    ViewState["startRowIndex"] = pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1);
                    ViewState["currentPageNumber"] = lbltotalPages.Text;
                    break;
                }
        }

        fillGVList();
    }

    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetMajorGroupCategoryList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["MajorGroupCategory"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Category_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Category_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Category_ID"].ToString() + " | " + dvr["Category_Name"].ToString(), dvr["Category_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemArticleList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemArticle"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Article_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Article_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Article_Name"].ToString(), dvr["Article_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    #endregion
}