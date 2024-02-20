using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
using Inventory.InventoryBOL;

public partial class GatePassReport : System.Web.UI.Page
{
    #region Declaration

    int SOListID = 378;
    int pageSize = 0;
    private GatePassBO CBO;

    #endregion

    #region Procedure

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
    private void LoadStartUpData()
    {
        Result rst = CBO.GetStartUpDataGatePassReport(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[3];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[7].Rows[0]["Branch_ID"].ToString();

        txtFromDate.Text = rst.ResultSet.Tables[9].Rows[0]["From_Date"].ToString();

        txtToDate.Text = rst.ResultSet.Tables[9].Rows[0]["To_Date"].ToString();

        ddlDepartment.DataSource = rst.ResultSet.Tables[2];
        ddlDepartment.DataValueField = "ID";
        ddlDepartment.DataTextField = "Name";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, new ListItem("All", "-1"));

        ddlReasons.DataSource = rst.ResultSet.Tables[5];
        ddlReasons.DataValueField = "ID";
        ddlReasons.DataTextField = "Name";
        ddlReasons.DataBind();
        ddlReasons.Items.Insert(0, new ListItem("All", "-1"));

        HttpContext.Current.Session["ItemALL"] = rst.ResultSet.Tables[6];
        HttpContext.Current.Session["PropertyOrSuppliers"] = rst.ResultSet.Tables[1];

        ddlPendingAction.DataSource = rst.ResultSet.Tables[10];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));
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
    private void fillGVList()
    {
        try
        {
            string sDate, eDate, expecteddate, exepectedtodate, GatePassID, Issue_To, Item = string.Empty;
            int showItems = 0;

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
                    this.LblError.Text = "Invalid From Date format!";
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
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            if ((this.txtExpectedReturnDate.Text.Trim() != String.Empty))
            {
                try
                {
                    expecteddate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtExpectedReturnDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Expected From Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                expecteddate = string.Empty;
            }

            if ((this.txtExpectedReturnToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    exepectedtodate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtExpectedReturnToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Expected To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                exepectedtodate = string.Empty;
            }

            GatePassID = string.IsNullOrEmpty(txtGatePassID.Text) ? "-1" : txtGatePassID.Text.Trim();

            Issue_To = string.IsNullOrEmpty(txtIssueTo.Text) ? "-1" : hdnIssueTo.Value;

            Item = string.IsNullOrEmpty(txtItemID.Text) ? "-1" : txtItemID.Text.Trim();

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = CBO.GetGatePassReportData(SOListID, Convert.ToInt32(ddlProperty.SelectedValue), GatePassID, ddlDepartment.SelectedValue, ddlRequiredType.SelectedValue, Issue_To, Item, sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), showItems, ddlClosed.SelectedValue, ddlReasons.SelectedValue, ddlStatus.SelectedValue, ddlReturnType.SelectedValue, ddlPendingAction.SelectedValue, ddlLastApproved.SelectedValue, expecteddate, exepectedtodate);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvGatePassReport.Visible = true;
                    this.gvGatePassReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvGatePassReport.DataBind();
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

                Session["GVTransaction"] = rst.ResultSet.Tables[0];

                if (this.ChkShowArticles.Checked)
                {
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Original Quantity").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Check-Out Quantity").Visible = true;                    
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Check-In Quantity").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Description").Visible = true;
                }
                else
                {
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Original Quantity").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Check-Out Quantity").Visible = false;                    
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Check-In Quantity").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                    this.gvGatePassReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Description").Visible = false;
                }

                this.gvGatePassReport.DataSource = rst.ResultSet.Tables[0];
                this.gvGatePassReport.DataBind();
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
        CBO = new GatePassBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOListID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            LoadStartUpData();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;

        this.fillGVList();
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetGatePassAutoBind(ddlRequiredType.SelectedValue, Convert.ToInt32(ddlProperty.SelectedValue));
        HttpContext.Current.Session["ItemALL"] = rst.ResultSet.Tables[1];
        HttpContext.Current.Session["PropertyOrSuppliers"] = rst.ResultSet.Tables[0];
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string sDate, eDate, GatePassID, expecteddate, exepectedtodate, Issue_To, Item = string.Empty;
            int showItems = 0;

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format!";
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
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            if ((this.txtExpectedReturnDate.Text.Trim() != String.Empty))
            {
                try
                {
                    expecteddate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtExpectedReturnDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Expected From Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                expecteddate = string.Empty;
            }

            if ((this.txtExpectedReturnToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    exepectedtodate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtExpectedReturnToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Expected To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                exepectedtodate = string.Empty;
            }


            GatePassID = string.IsNullOrEmpty(txtGatePassID.Text) ? "-1" : txtGatePassID.Text.Trim();

            Item = string.IsNullOrEmpty(txtItemID.Text) ? "-1" : txtItemID.Text.Trim();

            Issue_To = string.IsNullOrEmpty(hdnIssueTo.Value) ? "-1" : hdnIssueTo.Value;

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = CBO.GetGatePassReportDataExcel(SOListID, Convert.ToInt32(ddlProperty.SelectedValue), GatePassID, ddlDepartment.SelectedValue, ddlRequiredType.SelectedValue, Issue_To, Item, sDate, eDate, showItems, ddlClosed.SelectedValue, ddlReasons.SelectedValue, ddlStatus.SelectedValue, ddlReturnType.SelectedValue, ddlPendingAction.SelectedValue, ddlLastApproved.SelectedValue, expecteddate, exepectedtodate);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {


                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "GatePassReport.xls");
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
    protected void ddlRequiredType_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetPropertySuppliersGatePassReport(ddlRequiredType.SelectedValue, User.Identity.Name);
        if (rst.ResultSet.Tables.Count != 0)
        {
            HttpContext.Current.Session["PropertyOrSuppliers"] = rst.ResultSet.Tables[0];
            txtIssueTo.Text = string.Empty;
            hdnIssueTo.Value = string.Empty;
        }
    }

    #endregion

    #region WebServices

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetAllItemList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemALL"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
            dv.Sort = "Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetIssueToList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["PropertyOrSuppliers"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name LIKE  '%" + prefixText + "%'";
            dv.Sort = "Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    #endregion

}