using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
//using Procurement_Lib.BLL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
using Inventory.InventoryBOL;

public partial class IssueRequestReport : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 330;
    int pageSize = 0;
    private Receipt_Detail CBO;
    private PurchaseRequestReportBAL PCBO;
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
        Result rst = CBO.GetIssueRequestListStartupData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[7].Rows[0]["Branch_ID"].ToString();

        txtFromDate.Text = rst.ResultSet.Tables[8].Rows[0]["From_Date"].ToString();

        txtToDate.Text = rst.ResultSet.Tables[8].Rows[0]["To_Date"].ToString();

        //HttpContext.Current.Session["IssueRequestList"] = rst.ResultSet.Tables[1];

        ddlDepartment.DataSource = rst.ResultSet.Tables[2];
        ddlDepartment.DataValueField = "Requested_By_Department";
        ddlDepartment.DataTextField = "Name";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, new ListItem("All", "-1"));

        ddlStore.DataSource = rst.ResultSet.Tables[3];
        ddlStore.DataValueField = "id";
        ddlStore.DataTextField = "name";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("All", "-1"));

        ddlPendingAction.DataSource = rst.ResultSet.Tables[9];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

        ddlSegement.DataSource = rst.ResultSet.Tables[10];
        ddlSegement.DataValueField = "Meal_Period_ID";
        ddlSegement.DataTextField = "Meal_Period";
        ddlSegement.DataBind();
        ddlSegement.Items.Insert(0, new ListItem("All", "-1"));

        ddlExpType.DataSource = rst.ResultSet.Tables[11];
        ddlExpType.DataValueField = "Expenditure_Type_ID";
        ddlExpType.DataTextField = "Expenditure_Type_Name";
        ddlExpType.DataBind();
        ddlExpType.Items.Insert(0, new ListItem("All", "-1"));

        ddlMajorGroupCategory.DataSource = rst.ResultSet.Tables[12];
        ddlMajorGroupCategory.DataValueField = "Category_ID";
        ddlMajorGroupCategory.DataTextField = "Category_Name";
        ddlMajorGroupCategory.DataBind();
        ddlMajorGroupCategory.Items.Insert(0, new ListItem("All", "-1"));

        fillddlOriginType();

        HttpContext.Current.Session["UserName"] = rst.ResultSet.Tables[4];
        HttpContext.Current.Session["PurchaseOrder"] = rst.ResultSet.Tables[5];
        HttpContext.Current.Session["ItemALL"] = rst.ResultSet.Tables[6];
        HttpContext.Current.Session["LastSentTo"] = rst.ResultSet.Tables[13];

        fillddlRootCategoryID();
    }
    private void fillddlOriginType()
    {
        //  DataTable dt = null;
        AppUtility.setConfig();

        DataTable dt = ((DataSet)(HttpContext.Current.Session["DSOriginType"])).Tables[0];
        dt.Rows.RemoveAt(3);
        dt.DefaultView.Sort = "Name ASC";
        dt = dt.DefaultView.ToTable();

        ddlOriginType.DataSource = dt;
        ddlOriginType.DataMember = dt.TableName;
        ddlOriginType.DataTextField = "Name";
        ddlOriginType.DataValueField = "id";
        ddlOriginType.DataBind();
        ddlOriginType.Items.Insert(0, new ListItem("All", "-1"));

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
            string sDate, eDate, IssueReqID, Item = string.Empty;
            int showItems = 0;

            //Session["startRowIndex"] = ViewState["startRowIndex"];
            //Session["currentPageNumber"] = ViewState["currentPageNumber"];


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

            if (txtSentTo.Text == "")
            {
                hdnSentTo.Value = "";
            }

            IssueReqID = string.IsNullOrEmpty(txtIssueRequestID.Text) ? "-1" : txtIssueRequestID.Text.Trim();

            Item = string.IsNullOrEmpty(txtItemID.Text) ? "-1" : txtItemID.Text.Trim();

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = CBO.GetIssueRequestReport(ddlProperty.SelectedValue, IssueReqID, ddlDepartment.SelectedValue, ddlOriginType.SelectedValue, ddlStore.SelectedValue, ddlRootCategoryID.SelectedValue, Item, ddlLastApproved.SelectedValue, sDate, eDate, showItems, ddlClosed.SelectedValue, ddlPendingAction.SelectedValue, ddlSegement.SelectedValue, ddlStatus.SelectedValue, ddlStock.SelectedValue, ddlExpType.SelectedValue, ddlMajorGroupCategory.SelectedValue, hdnSentTo.Value);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvIssueRequestReport.Visible = true;
                    this.gvIssueRequestReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvIssueRequestReport.DataBind();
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

                //Session["GVTransaction"] = rst.ResultSet.Tables[0];

                if (this.ChkShowArticles.Checked)
                {
                    this.gvIssueRequestReport.ShowFooter = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Major Group").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Last Modified By").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Last Modified Date").Visible = true;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Reason/Justification").Visible = true;
                    ViewState["QtyTotal"] = rst.ResultSet.Tables[0].Compute("Sum(Req_Qty)", "");
                    ViewState["UnitPriceTotal"] = rst.ResultSet.Tables[0].Compute("Sum(Unit_Price)", "");
                    ViewState["TotalPrice"] = rst.ResultSet.Tables[0].Compute("Sum(Total_Price)", "");
                }
                else
                {
                    this.gvIssueRequestReport.ShowFooter = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Major Group").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Last Modified By").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Last Modified Date").Visible = false;
                    this.gvIssueRequestReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Reason/Justification").Visible = false;
                    ViewState["QtyTotal"] = 0;
                    ViewState["UnitPriceTotal"] = 0;
                    ViewState["TotalPrice"] = 0;
                }

                this.gvIssueRequestReport.DataSource = rst.ResultSet.Tables[0];
                this.gvIssueRequestReport.DataBind();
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

    #region "Events"

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new Receipt_Detail();
        PCBO = new PurchaseRequestReportBAL();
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
        //ViewState["startRowIndex"] = 0;
        //ViewState["currentPageNumber"] = 0;

        this.fillGVList();
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetReceiptAutoBind(Convert.ToInt32(ddlProperty.SelectedValue), "-1", Convert.ToInt32(AppUtility.SelectedCompanyID));
        HttpContext.Current.Session["ReceiptList"] = rst.ResultSet.Tables[0];
        HttpContext.Current.Session["UserName"] = rst.ResultSet.Tables[1];
        HttpContext.Current.Session["PurchaseOrder"] = rst.ResultSet.Tables[2];
        HttpContext.Current.Session["ItemALL"] = rst.ResultSet.Tables[3];

        Result rstWarehouse = PCBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
        ddlStore.DataSource = rstWarehouse.ResultSet.Tables[0]; ;
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataBind();
        this.ddlStore.Items.Insert(0, new ListItem(" All ", "-1"));
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {

        string sDate, eDate, IssueReqID, Item = string.Empty;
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

        IssueReqID = string.IsNullOrEmpty(txtIssueRequestID.Text) ? "-1" : txtIssueRequestID.Text.Trim();

        Item = string.IsNullOrEmpty(txtItemID.Text) ? "-1" : txtItemID.Text.Trim();

        showItems = ChkShowArticles.Checked == true ? 1 : 0;

        Result rst = CBO.GetIssueRequestReportExcel(ddlProperty.SelectedValue, IssueReqID, ddlDepartment.SelectedValue, ddlOriginType.SelectedValue, ddlStore.SelectedValue, ddlRootCategoryID.SelectedValue, Item, ddlLastApproved.SelectedValue, sDate, eDate, showItems, ddlClosed.SelectedValue, ddlPendingAction.SelectedValue, ddlSegement.SelectedValue, ddlStatus.SelectedValue, ddlStock.SelectedValue, ddlExpType.SelectedValue, ddlMajorGroupCategory.SelectedValue, hdnSentTo.Value);

        if ((bool)rst.IsSuccessful)
        {
            DataTable dt = rst.ResultSet.Tables[0];
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                if (!this.ChkShowArticles.Checked)
                {
                    rst.ResultSet.Tables[0].Columns.Remove("Major Group");
                    rst.ResultSet.Tables[0].Columns.Remove("Item Group");
                    rst.ResultSet.Tables[0].Columns.Remove("Article ID");
                    rst.ResultSet.Tables[0].Columns.Remove("Item / Article Name");
                    rst.ResultSet.Tables[0].Columns.Remove("Quantity");
                    rst.ResultSet.Tables[0].Columns.Remove("UoM");
                    rst.ResultSet.Tables[0].Columns.Remove("Unit Price");
                    rst.ResultSet.Tables[0].Columns.Remove("Total Price");

                    rst.ResultSet.Tables[0].Columns.Remove("Last Modified By");
                    rst.ResultSet.Tables[0].Columns.Remove("Last Modified Date");
                    rst.ResultSet.Tables[0].Columns.Remove("Reason/Justification");
                }
                else
                {
                    DataRow dr = dt.NewRow();
                    dr["IR ID"] = "Total";
                    dr["Quantity"] = dt.Compute("Sum(Quantity)", "");
                    dr["Unit Price"] = string.Format("{0:N2}", dt.Compute("Sum([Unit Price])", ""));
                    dr["Total Price"] = string.Format("{0:N2}", dt.Compute("Sum([Total Price])", ""));
                    dt.Rows.Add(dr);
                    //dt.Columns.Remove("Unit Price");
                    //dt.Columns.Remove("Total Price");
                }

                rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID");
                rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID1");

                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "IssueRequestReport - " + User.Identity.Name + ".xls");
            }
        }


    }
    private void fillddlRootCategoryID()
    {
        Result rst = CBO.GetReceiptReportCategoryData();
        if ((Convert.ToBoolean(rst.IsSuccessful) == true))
        {
            this.ddlRootCategoryID.Items.Clear();
            this.ddlRootCategoryID.DataSource = rst.ResultSet.Tables[0];
            this.ddlRootCategoryID.DataTextField = "Category_Name";
            this.ddlRootCategoryID.DataValueField = "Category_ID";
            this.ddlRootCategoryID.DataBind();
            this.ddlRootCategoryID.Items.Insert(0, new ListItem("All", "-1"));
        }
        else
        {
            this.LblError.Text = rst.Message.ToString();
        }
    }

    #endregion

    #region "WebServices"

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetIssueRequestIDList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["IssueRequestList"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Transaction_ID LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "Transaction_ID ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString(), dvr["Transaction_ID"].ToString()));
    //                indx += 1;
    //            }
    //        }
    //    }
    //    return suggestions.ToArray();
    //}

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetUserList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["UserName"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "UserName LIKE  '%" + prefixText + "%' ";
            dv.Sort = "UserName ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["UserName"].ToString(), dvr["UserName"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetPurchaseOrderList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["PurchaseOrder"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Transaction_ID LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Transaction_ID ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString(), dvr["Transaction_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }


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
    #endregion

}