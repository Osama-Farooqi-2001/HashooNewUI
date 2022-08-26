using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using Security.SecurityDAL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class PurchaseRequestReport : System.Web.UI.Page
{
    #region "Declaration"
    int PurchaseRequestFormID = 318;
    private PurchaseRequestReportBAL CBO;
    int pageSize;
    #endregion

    #region "Procedure"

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
        Result rst = CBO.GetStartUpReportData(Convert.ToInt32(AppUtility.GetEmployeeID));

        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];
        HttpContext.Current.Session["Items"] = rst.ResultSet.Tables[5];
        HttpContext.Current.Session["MajorGroupCategory"] = rst.ResultSet.Tables[7];
        HttpContext.Current.Session["OverGroupCategory"] = rst.ResultSet.Tables[10];
        HttpContext.Current.Session["ItemGroupCategory"] = rst.ResultSet.Tables[11];
        HttpContext.Current.Session["LastSentTo"] = rst.ResultSet.Tables[8];

        ddlDepartment.DataSource = rst.ResultSet.Tables[1];
        ddlDepartment.DataValueField = "Department_ID";
        ddlDepartment.DataTextField = "Name";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, new ListItem("All", "-1"));

        ddlProperty.DataSource = rst.ResultSet.Tables[2];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

        int Property_ID = Convert.ToInt16(rst.ResultSet.Tables[9].Rows[0][0]);
        ddlProperty.SelectedValue = Property_ID.ToString();

        ddlExpenditure.DataSource = rst.ResultSet.Tables[3];
        ddlExpenditure.DataValueField = "Expenditure_Type_ID";
        ddlExpenditure.DataTextField = "Expenditure_Type_Name";
        ddlExpenditure.DataBind();
        ddlExpenditure.Items.Insert(0, new ListItem("All", "-1"));

        ddlPendingAction.DataSource = rst.ResultSet.Tables[4];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

        ddlPRType.DataSource = rst.ResultSet.Tables[6];
        ddlPRType.DataValueField = "AMR_Type_ID";
        ddlPRType.DataTextField = "AMR_Type_Name";
        ddlPRType.DataBind();
        ddlPRType.Items.Insert(0, new ListItem("All", "-1"));

        PopulateCERTypeDD();

        if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
        {
            ChkShowArticles.Checked = true;
            ddlLastApproved.SelectedValue = "1";
        }
        else
        {
            ChkShowArticles.Checked = false;
            ddlLastApproved.SelectedValue = "-1";
        }
    }

    private int CalculateTotalPages(double totalrows)
    {
        return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
    }

    private int CalculateTotalPagesPopup(decimal totalrows)
    {
        return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());
            if ((Convert.ToInt32(lblCurrentPage.Text) == 0) || (Convert.ToInt32(lbltotalPages.Text) == 0))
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
                    if ((int.Parse(lbltotalPages.Text) > 0))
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

    //private void setPagesPopup()
    //{
    //    lbltotalPagesPopup.Text = "";
    //    lblCurrentPagePopup.Text = "";
    //    try
    //    {
    //        lbltotalPagesPopup.Text = CalculateTotalPagesPopup(Convert.ToInt32(ViewState["TotalRowsPopup"])).ToString();
    //        lblCurrentPagePopup.Text = ((ViewState["currentPageNumberPopup"].ToString() == null) ? "0" : ViewState["currentPageNumberPopup"].ToString());
    //        if ((Convert.ToInt32(lblCurrentPagePopup.Text) == 0) || (Convert.ToInt32(lbltotalPagesPopup.Text) == 0))
    //        {
    //            this.btnPreviousPopup.Enabled = false;
    //            this.btnFirstPopup.Enabled = false;
    //            this.btnNextPopup.Enabled = false;
    //            this.btnLastPopup.Enabled = false;
    //        }
    //        else
    //        {
    //            if (Convert.ToInt32(ViewState["currentPageNumberPopup"]) == 1)
    //            {
    //                this.btnPreviousPopup.Enabled = false;
    //                this.btnFirstPopup.Enabled = false;
    //                if ((int.Parse(lbltotalPagesPopup.Text) > 0))
    //                {
    //                    this.btnNextPopup.Enabled = true;
    //                    this.btnLastPopup.Enabled = true;
    //                }
    //                else
    //                {
    //                    this.btnNextPopup.Enabled = false;
    //                    this.btnLastPopup.Enabled = false;
    //                }
    //            }
    //            else
    //            {
    //                btnPreviousPopup.Enabled = true;
    //                btnFirstPopup.Enabled = true;
    //            }

    //            if (Convert.ToInt32(ViewState["currentPageNumberPopup"]) == int.Parse(lbltotalPagesPopup.Text))
    //            {
    //                btnNextPopup.Enabled = false;
    //                btnLastPopup.Enabled = false;
    //            }
    //            else
    //            {
    //                btnNextPopup.Enabled = true;
    //                btnLastPopup.Enabled = true;
    //            }

    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        LblError.Text = ex.ToString();
    //    }
    //}

    private void fillGVList()
    {
        try
        {
            string sDate, eDate = string.Empty;
            int showItems = 0;

            if (txtPreparedBy.Text == "")
            {
                hdnPreparedBy.Value = "";
            }
            if (txtFromDate.Text == "")
            {
                txtFromDate.Text = "";
            }
            if (txtToDate.Text == "")
            {
                txtToDate.Text = "";
            }

            if (txtItem.Text == "")
            {
                if (string.IsNullOrEmpty(hdnItems.Value))
                {
                    ViewState["Items"] = "";
                }                
            }

            else if (!string.IsNullOrEmpty(txtItem.Text))
            {
                if (!string.IsNullOrEmpty(hdnItems.Value))
                {
                    ViewState["Items"] = (ViewState["Items"] + string.Concat(",", hdnItems.Value));
                }                
            }

            if (txtSentTo.Text == "")
            {
                hdnSentTo.Value = "";
            }
            if (txtGroupCategory.Text == "")
            {
                hdnCategory.Value = "";
            }
            if (txtOverGroup.Text == string.Empty)
            {
                hdnOverGroup.Value = string.Empty;
            }
            if (txtItemGroup.Text == string.Empty)
            {
                hdnItemGroup.Value = string.Empty;
            }

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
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
                    //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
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

            showItems = ChkShowArticles.Checked == true ? 1 : 0;
            //hussain code for cer type Aug-22
            int cerType = 0;
            if (!string.IsNullOrEmpty(ddlCERType.SelectedValue))
            {
                cerType =Convert.ToInt32(ddlCERType.SelectedValue);
            }
            Result rst = CBO.GetPRReport(hdnPreparedBy.Value, sDate, eDate, ddlDepartment.SelectedValue, ddlProperty.SelectedValue, ddlBudgeted.SelectedValue, ddlCatalogue.SelectedValue, ddlExpenditure.SelectedValue, ddlPRType.SelectedValue, ddlLastApproved.SelectedValue, ViewState["Items"].ToString(), hdnSentTo.Value, hdnCategory.Value, ddlPendingAction.SelectedValue, ddlClosed.SelectedValue, ddlStatus.SelectedValue, txtPRID.Text, ddlPOGenerated.SelectedValue, showItems, Convert.ToInt32(ViewState["startRowIndex"]), hdnOverGroup.Value, hdnItemGroup.Value, cerType);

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

                Session["GVTransaction"] = rst.ResultSet.Tables[0];

                if (this.ChkShowArticles.Checked)
                {
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Over Group").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = true;
                    //this.gvReport.Columns[7].Visible = true;
                    //this.gvReport.Columns[9].Visible = true;
                    //this.gvReport.Columns[10].Visible = true;
                    //this.gvReport.Columns[11].Visible = true;
                }
                else
                {
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Over Group").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = false;
                    //this.gvReport.Columns[7].Visible = false;
                    //this.gvReport.Columns[9].Visible = false;
                    //this.gvReport.Columns[10].Visible = false;
                    //this.gvReport.Columns[11].Visible = false;
                }
                gvReport.DataSource = rst.ResultSet.Tables[0];
                gvReport.DataBind();
                this.LblError.Text = "";
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message;
            this.LblError.Visible = true;
            return;
        }
    }

    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = ((DataTable)Session["GVTransaction"]);
        pageSize = Convert.ToInt32(_dtTemp.Rows[0]["PageSize"]);
        switch (e.CommandName)
        {
            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;
                break;
            case "Previous":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) - 1);
                ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] - pageSize);
                break;
            case "Next":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
                ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] + pageSize);
                break;
            case "Last":
                ViewState["startRowIndex"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }
        fillGVList();
    }

    //protected void ChangePagePopup(object sender, CommandEventArgs e)
    //{
    //    DataTable _dtTemp = ((DataTable)Session["GVTransaction"]);
    //    pageSize = Convert.ToInt32(_dtTemp.Rows[0]["PageSize"]);
    //    switch (e.CommandName)
    //    {
    //        case "First":
    //            ViewState["currentPageNumberPopup"] = 1;
    //            ViewState["startRowIndexPopup"] = 0;
    //            break;
    //        case "Previous":
    //            ViewState["currentPageNumberPopup"] = (Int32.Parse(lblCurrentPage.Text) - 1);
    //            ViewState["startRowIndexPopup"] = ((int)ViewState["startRowIndexPopup"] - pageSize);
    //            break;
    //        case "Next":
    //            ViewState["currentPageNumberPopup"] = (Int32.Parse(lblCurrentPage.Text) + 1);
    //            ViewState["startRowIndexPopup"] = ((int)ViewState["startRowIndexPopup"] + pageSize);
    //            break;
    //        case "Last":
    //            ViewState["startRowIndexPopup"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
    //            ViewState["startRowIndexPopup"] = lbltotalPages.Text;
    //            break;
    //    }
    //    //fillGVList();
    //}

    #endregion

    #region "Events"

    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new PurchaseRequestReportBAL();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, PurchaseRequestFormID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, PurchaseRequestFormID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;

            //ViewState["startRowIndexPopup"] = 0;
            //ViewState["currentPageNumberPopup"] = 0;

            ViewState["Items"] = string.Empty;

            LoadStartUpData();
            //Panl1.Visible = false;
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
        string sDate, eDate = string.Empty;
        int showItems = 0;

        if (txtPreparedBy.Text == "")
        {
            hdnPreparedBy.Value = "";
        }
        if (txtFromDate.Text == "")
        {
            txtFromDate.Text = "";
        }
        if (txtToDate.Text == "")
        {
            txtToDate.Text = "";
        }

        if (txtItem.Text == "")
        {
            if (string.IsNullOrEmpty(hdnItems.Value))
            {
                ViewState["Items"] = "";
            }
        }

        else if (!string.IsNullOrEmpty(txtItem.Text))
        {
            if (!string.IsNullOrEmpty(hdnItems.Value))
            {
                ViewState["Items"] = (ViewState["Items"] + string.Concat(",", hdnItems.Value));
            }
        }

        if (txtSentTo.Text == "")
        {
            hdnSentTo.Value = "";
        }
        if (txtGroupCategory.Text == "")
        {
            hdnCategory.Value = "";
        }
        if (txtOverGroup.Text == string.Empty)
        {
            hdnOverGroup.Value = string.Empty;
        }
        if (txtItemGroup.Text == string.Empty)
        {
            hdnItemGroup.Value = string.Empty;
        }

        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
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
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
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

        showItems = ChkShowArticles.Checked == true ? 1 : 0;
        //hussain code for cer type Aug-22
        int cerType = 0;
        if (!string.IsNullOrEmpty(ddlCERType.SelectedValue))
        {
            cerType = Convert.ToInt32(ddlCERType.SelectedValue);
        }
        Result rst = CBO.GetPRReportExcel(hdnPreparedBy.Value, sDate, eDate, ddlDepartment.SelectedValue, ddlProperty.SelectedValue, ddlBudgeted.SelectedValue, ddlCatalogue.SelectedValue, ddlExpenditure.SelectedValue, ddlPRType.SelectedValue, ddlLastApproved.SelectedValue, ViewState["Items"].ToString(), hdnSentTo.Value, hdnCategory.Value, ddlPendingAction.SelectedValue, ddlClosed.SelectedValue, ddlStatus.SelectedValue, txtPRID.Text, ddlPOGenerated.SelectedValue, showItems, hdnOverGroup.Value, hdnItemGroup.Value, cerType);

        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                LblError.Text = string.Empty;
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PurchaseRequestReport.xls");
            }

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetCrrBranchPerparedBy(Convert.ToInt32(ddlProperty.SelectedValue), 1);
        Session["Employees"] = rst.ResultSet.Tables[0];
        ViewState["Items"] = string.Empty;
        txtItem.Text = string.Empty;
        txtItem.Enabled = true;
        ChkShowArticles.Checked = false;
    }

    #region PopUp Search

    protected void AddnClose_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtItemsID.Text))
        {
            lblerror2.Text = "Please select any item to continue.";
            mp1.Show();
        }

        if (!string.IsNullOrEmpty(txtItemsID.Text))
        {
            ViewState["Items"] = txtItemsID.Text;
            txtItem.Text = txtItemsID.Text;
            ChkShowArticles.Checked = true;
        }
    }

    protected void btnPopup_Click(object sender, EventArgs e)
    {
        Result rst = CBO.ItemPopup(ViewState["Items"].ToString(), PurchaseRequestFormID, Convert.ToInt32(ViewState["startRowIndexPopup"]), Convert.ToInt32(ddlProperty.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            txtItem.Text = string.Empty;
            hdnItems.Value = string.Empty;
            txtItem.Enabled = false;

            //ViewState["startRowIndexPopup"] = 0;
            //ViewState["currentPageNumberPopup"] = 0;

            //ViewState["TotalRowsPopup"] = rst.ResultSet.Tables[1].Rows[0][0];
            //ViewState["PagePopup"] = rst.ResultSet.Tables[2].Rows[0][0];

            //pageSize = Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0][0]);

            //if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            //{
            //    ViewState["currentPageNumber"] = 1;
            //}

            //setPagesPopup();

            MultiItemsPopup.DataSource = rst.ResultSet.Tables[0];
            MultiItemsPopup.DataBind();

            HttpContext.Current.Session["Items_Popup"] = rst.ResultSet.Tables[0];

            //Panl1.Visible = true;
            mp1.Show();
        }
    }

    protected void btnPopupSearch_Click(object sender, EventArgs e)
    {
        Result rst = CBO.ItemPopupSearch(hdnItemPopupSearch.Value);
        if ((bool)rst.IsSuccessful)
        {
            MultiItemsPopup.DataSource = rst.ResultSet.Tables[0];
            MultiItemsPopup.DataBind();
            mp1.Show();
        }
    }

    #endregion

    #endregion

    #region "WebServices"

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Employees"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString() + " | " + dvr["User_ID"].ToString(), dvr["User_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetTransactionByItemName(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Items_Popup"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetSentToList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["LastSentTo"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name ASC";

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

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Items"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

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
    public static string[] GetOverGroupCategoryList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["OverGroupCategory"];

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
    public static string[] GetItemGroupCategoryList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemGroupCategory"];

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

    #endregion
    //hussain code for cer type Aug-22
    protected void ddlPRType_SelectedIndexChanged(object sender, EventArgs e)
    {
        showHideCerType();
    }
    private void showHideCerType()
    {
        if (ddlExpenditure.SelectedValue=="1" && ddlPRType.SelectedValue == "8")
        {
              ddlCERType.Enabled = true;
        }
        else
        {
            ddlCERType.SelectedValue = "";
            ddlCERType.Enabled = false;
        }
    }

    private void PopulateCERTypeDD()
    {
        Result rst2 = CBO.GetCerType();
        this.ddlCERType.DataSource = rst2.ResultSet.Tables[0];
        this.ddlCERType.DataValueField = "AMR_SUB_Type_ID";
        this.ddlCERType.DataTextField = "AMR_SUB_Type_Name";
        this.ddlCERType.DataBind();
        ddlCERType.Items.Insert(0, new ListItem("All", ""));
    }
}