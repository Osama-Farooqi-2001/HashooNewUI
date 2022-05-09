using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using Security.SecurityDAL;
using Procurement_Lib.BAL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class MasterCatalogueChildReport : System.Web.UI.Page
{
    #region "Declaration"
    int BPOChildFormID = 396;
    private BPO_BAL BPO_BAL;
    int pageSize;
    string MCTransactionID = string.Empty;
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
        MCTransactionID = Request.QueryString["MCTransactionID"].ToString().Trim();
        txtBPOID.Text = MCTransactionID.Trim();

        fillGVList();
    //    Result rst = BPO_BAL.GetStartUpReportData(Convert.ToInt32(AppUtility.GetEmployeeID));

    //    HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];
    //    HttpContext.Current.Session["Items"] = rst.ResultSet.Tables[3];
    //    HttpContext.Current.Session["Category"] = rst.ResultSet.Tables[4];
    //    HttpContext.Current.Session["LastSentTo"] = rst.ResultSet.Tables[5];

    //    ddlProperty.DataSource = rst.ResultSet.Tables[1];
    //    ddlProperty.DataValueField = "Branch_ID";
    //    ddlProperty.DataTextField = "Branch_Name";
    //    ddlProperty.DataBind();
    //    ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

    //    int Property_ID = Convert.ToInt16(rst.ResultSet.Tables[6].Rows[0][0]);
    //    ddlProperty.SelectedValue = Property_ID.ToString();

    //    ddlPendingAction.DataSource = rst.ResultSet.Tables[2];
    //    ddlPendingAction.DataValueField = "Reason_ID";
    //    ddlPendingAction.DataTextField = "Reason_Name";
    //    ddlPendingAction.DataBind();
    //    ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

    //    ddlSupplier.DataSource = rst.ResultSet.Tables[7];
    //    ddlSupplier.DataValueField = "Supplier_ID";
    //    ddlSupplier.DataTextField = "Supplier_Name";
    //    ddlSupplier.DataBind();
    //    ddlSupplier.Items.Insert(0, new ListItem("All", "-1"));

    //    Result rstBranchList = BPO_BAL.GetddlBranches(Convert.ToInt32(AppUtility.SelectedCompanyID), Convert.ToInt32(AppUtility.GetEmployeeID), Session["UserType"].ToString());

    //    cblBranch.DataSource = rstBranchList.ResultSet.Tables[0];
    //    cblBranch.DataValueField = "Branch_ID";
    //    cblBranch.DataTextField = "Branch_Name";
    //    cblBranch.DataBind();
    }

    //protected void cblBranch_TextChanged(object sender, EventArgs e)
    //{
    //    List<string> values = new List<string>();
    //    foreach (ListItem lst in cblBranch.Items)
    //    {
    //        if (lst.Selected == true)
    //        {
    //            values.Add(lst.Text);
    //        }

    //    }
    //    txtBranch.Text = String.Join(",", values.ToArray());
    //}

    //private int CalculateTotalPages(double totalrows)
    //{
    //    return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
    //}
    //private void setPages()
    //{
    //    lbltotalPages.Text = "";
    //    lblCurrentPage.Text = "";
    //    try
    //    {
    //        lbltotalPages.Text = CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"])).ToString();
    //        lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());
    //        if ((Convert.ToInt32(lblCurrentPage.Text) == 0) || (Convert.ToInt32(lbltotalPages.Text) == 0))
    //        {
    //            this.btnPrevious.Enabled = false;
    //            this.btnFirst.Enabled = false;
    //            this.btnNext.Enabled = false;
    //            this.btnLast.Enabled = false;
    //        }
    //        else
    //        {
    //            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 1)
    //            {
    //                this.btnPrevious.Enabled = false;
    //                this.btnFirst.Enabled = false;
    //                if ((int.Parse(lbltotalPages.Text) > 0))
    //                {
    //                    this.btnNext.Enabled = true;
    //                    this.btnLast.Enabled = true;
    //                }
    //                else
    //                {
    //                    this.btnNext.Enabled = false;
    //                    this.btnLast.Enabled = false;
    //                }
    //            }
    //            else
    //            {
    //                btnPrevious.Enabled = true;
    //                btnFirst.Enabled = true;
    //            }

    //            if (Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text))
    //            {
    //                btnNext.Enabled = false;
    //                btnLast.Enabled = false;
    //            }
    //            else
    //            {
    //                btnNext.Enabled = true;
    //                btnLast.Enabled = true;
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
            //string sDate, eDate, EffectiveFrom, EffectiveTo, ValidityFrom, ValidityTo = string.Empty;
            //int showItems = 0;

            //if (txtPreparedBy.Text == "")
            //{
            //    hdnPreparedBy.Value = "";
            //}
            //if (txtFromDate.Text == "")
            //{
            //    txtFromDate.Text = "";
            //}
            //if (txtToDate.Text == "")
            //{
            //    txtToDate.Text = "";
            //}
            //if (txtItem.Text == "")
            //{
            //    hdnItems.Value = "";
            //}
            //if (txtSentTo.Text == "")
            //{
            //    hdnSentTo.Value = "";
            //}
            //if (txtGroupCategory.Text == "")
            //{
            //    hdnCategory.Value = "";
            //}

            //if ((this.txtFromDate.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid From Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    sDate = string.Empty;
            //}

            //if ((this.txtToDate.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid To Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }

            //}
            //else
            //{
            //    eDate = string.Empty;
            //}

            //if ((this.txtEffectiveFrom.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        EffectiveFrom = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveFrom.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid To Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    EffectiveFrom = string.Empty;
            //}

            //if ((this.txtEffectiveTo.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        EffectiveTo = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveTo.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid To Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    EffectiveTo = string.Empty;
            //}

            //if ((this.txtValidityFrom.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        ValidityFrom = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityFrom.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid To Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    ValidityFrom = string.Empty;
            //}

            //if ((this.txtValidityTo.Text.Trim() != string.Empty))
            //{
            //    try
            //    {
            //        ValidityTo = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityTo.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.LblError.Text = "Invalid To Date format.";
            //        this.LblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    ValidityTo = string.Empty;
            //}

            //showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = BPO_BAL.GetChildBPOReport(txtBPOID.Text.Trim(), ddlStatus.SelectedValue);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    return;
                }

                //btnFirst.Visible = true;
                //btnPrevious.Visible = true;
                //btnNext.Visible = true;
                //btnLast.Visible = true;
                //lblCurrentPage.Visible = true;
                //lbltotalPages.Visible = true;
                //lblPageText1.Visible = true;
                //lblPageText2.Visible = true;

                //ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
                //pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);

                //if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                //{
                //    ViewState["currentPageNumber"] = 1;
                //}
                //setPages();

                Session["GVTransaction"] = rst.ResultSet.Tables[0];

                //if (this.ChkShowArticles.Checked)
                //{
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Delivery Lead Time (Days)").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = true;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Description").Visible = true;
                //}
                //else
                //{
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Delivery Lead Time (Days)").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = false;
                //    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Description").Visible = false;
                //}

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
    //protected void ChangePage(object sender, CommandEventArgs e)
    //{
    //    DataTable _dtTemp = ((DataTable)Session["GVTransaction"]);
    //    pageSize = Convert.ToInt32(_dtTemp.Rows[0]["PageSize"]);
    //    switch (e.CommandName)
    //    {
    //        case "First":
    //            ViewState["currentPageNumber"] = 1;
    //            ViewState["startRowIndex"] = 0;
    //            break;
    //        case "Previous":
    //            ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) - 1);
    //            ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] - pageSize);
    //            break;
    //        case "Next":
    //            ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
    //            ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] + pageSize);
    //            break;
    //        case "Last":
    //            ViewState["startRowIndex"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
    //            ViewState["currentPageNumber"] = lbltotalPages.Text;
    //            break;
    //    }
    //    fillGVList();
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
        BPO_BAL = new BPO_BAL();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, BPOChildFormID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, BPOChildFormID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            //ViewState["startRowIndex"] = 0;
            //ViewState["currentPageNumber"] = 0;

            LoadStartUpData();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //ViewState["startRowIndex"] = 0;
        //ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        //string sDate, eDate, EffectiveFrom, EffectiveTo, ValidityFrom, ValidityTo = string.Empty;
        //int showItems = 0;

        //if (txtPreparedBy.Text == "")
        //{
        //    hdnPreparedBy.Value = "";
        //}
        //if (txtFromDate.Text == "")
        //{
        //    txtFromDate.Text = "";
        //}
        //if (txtToDate.Text == "")
        //{
        //    txtToDate.Text = "";
        //}
        //if (txtItem.Text == "")
        //{
        //    hdnItems.Value = "";
        //}
        //if (txtSentTo.Text == "")
        //{
        //    hdnSentTo.Value = "";
        //}
        //if (txtGroupCategory.Text == "")
        //{
        //    hdnCategory.Value = "";
        //}

        //if ((this.txtFromDate.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid From Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }
        //}
        //else
        //{
        //    sDate = string.Empty;
        //}

        //if ((this.txtToDate.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid To Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }

        //}
        //else
        //{
        //    eDate = string.Empty;
        //}

        //if ((this.txtEffectiveFrom.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        EffectiveFrom = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveFrom.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid Effective From Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }
        //}
        //else
        //{
        //    EffectiveFrom = string.Empty;
        //}

        //if ((this.txtEffectiveTo.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        EffectiveTo = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveTo.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid Effective To Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }
        //}
        //else
        //{
        //    EffectiveTo = string.Empty;
        //}

        //if ((this.txtValidityFrom.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        ValidityFrom = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityFrom.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid Validity From Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }
        //}
        //else
        //{
        //    ValidityFrom = string.Empty;
        //}

        //if ((this.txtValidityTo.Text.Trim() != string.Empty))
        //{
        //    try
        //    {
        //        ValidityTo = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityTo.Text)).ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        this.LblError.Text = "Invalid Validity To Date format.";
        //        this.LblError.Visible = true;
        //        return;
        //    }

        //}
        //else
        //{
        //    ValidityTo = string.Empty;
        //}

        //showItems = ChkShowArticles.Checked == true ? 1 : 0;

        Result rst = BPO_BAL.GetChildBPOReportExcel(txtBPOID.Text.Trim(), ddlStatus.SelectedValue);

        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                //if (!this.ChkShowArticles.Checked)
                //{
                //    rst.ResultSet.Tables[0].Columns.Remove("Article ID");
                //    rst.ResultSet.Tables[0].Columns.Remove("Item / Article Name");
                //    rst.ResultSet.Tables[0].Columns.Remove("UoM");
                //    rst.ResultSet.Tables[0].Columns.Remove("Description");
                //    rst.ResultSet.Tables[0].Columns.Remove("Quantity");
                //    rst.ResultSet.Tables[0].Columns.Remove("Unit Price");
                //    rst.ResultSet.Tables[0].Columns.Remove("Total Price");
                //    rst.ResultSet.Tables[0].Columns.Remove("Delivery Lead Time (Days)");

                //}
                rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID");
                rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID1");

                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "MasterCatalogueChildReport-" + User.Identity.Name +".xls");
            }

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }
    //protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    Result rst = BPO_BAL.GetCrrBranchPerparedBy(Convert.ToInt32(ddlProperty.SelectedValue));
    //    Session["Employees"] = rst.ResultSet.Tables[0];
    //    HttpContext.Current.Session["Items"] = rst.ResultSet.Tables[1];
    //}

    //protected void rptMCParentReport_ItemDataBound(object sender, RepeaterItemEventArgs e)
    //{
    //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
    //    {
    //        string hdnMCID = (e.Item.FindControl("hdnMCID") as HiddenField).Value;
    //        Repeater rptr_MC_ChildReport = e.Item.FindControl("rptr_MC_ChildReport") as Repeater;
    //        Result rstChildReport = BPO_BAL.GetChildData(hdnMCID);

    //        rptr_MC_ChildReport.DataSource = rstChildReport.ResultSet.Tables[0];
    //        rptr_MC_ChildReport.DataBind();
    //    }
    //}

    #endregion

    //#region "WebServices"

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetEmployeeList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["Employees"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "Employee_Name ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString() + " | " + dvr["User_ID"].ToString(), dvr["User_ID"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetSentToList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["LastSentTo"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "Employee_Name ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString(), dvr["Employee_Name"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetItemList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["Items"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Name LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "Name ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Name"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetCategoryList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["Category"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Category_Name LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "Category_Name ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Category_ID"].ToString() + " | " + dvr["Category_Name"].ToString(), dvr["Category_Name"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}

    //#endregion

}