using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using Inventory.InventoryBOL;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Security;
using System.Text.RegularExpressions;
using System.Web.Script.Services;
using System.Web.Services;
using InventoryData.BLL;

public partial class StockOnHandReport : System.Web.UI.Page
{
    #region Declaration

    private Receipt_Detail STOBO;
    private PurchaseRequestReportBAL CBO;
    int ArticleListFormID = 338;
    int pageSize;

    #endregion

    #region Procedures

    private int CalculateTotalPages(double totalrows)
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
            lblerror.Text = ex.ToString();
        }

    }

    private void fillGridView1()
    {
        try
        {
            string FromDate = null, ToDate = null, item = string.Empty;
            DateTime toDate, fromDate;
            Result rst;

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    fromDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text));
                    FromDate = fromDate.ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid From Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                fromDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(DateTime.Now.ToString("MM/dd/yyyy")));
                FromDate = fromDate.ToString();
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    toDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text));
                    ToDate = toDate.ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid To Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                toDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(DateTime.Now.ToString("MM/dd/yyyy")));
                ToDate = toDate.ToString();
            }

            //code for date limit (Added by HA 29-Aug-22)
            TimeSpan DateDiff = toDate - fromDate;
            int DaysCount = DateDiff.Days;
            if (DaysCount < 0)
            {
                lblerror.Text = "(To Date) should be greater than (From Date)";
                this.lblerror.Visible = true;
                return;
            }
            else if (DaysCount > 30)
            {
                lblerror.Text = "Please select date range within one month.";
                this.lblerror.Visible = true;
                return;
            }
            else
            {
                this.lblerror.Visible = false;
                lblerror.Text = "";
            }

            item = (!string.IsNullOrEmpty(this.txtItem.Text) ? this.txtItem.Text.Substring(Convert.ToInt32(this.txtItem.Text.IndexOf("-- ") + 2)).Trim() : "-1");

            rst = STOBO.GetStockOnHand(FromDate, ToDate, ddlWarehouse.SelectedValue.ToString(), ddlStoreItems.SelectedValue.Trim(), Convert.ToInt32(ViewState["startRowIndex"].ToString()), ddlItemGroup.SelectedValue, item, ddlExpType.SelectedValue, ddlProperty.SelectedValue);

            if ((rst.ResultSet.Tables[0].Rows.Count == 0))
            {
                gvArticleList.DataSource = rst.ResultSet.Tables[0];
                gvArticleList.DataBind();
                btnFirst.Visible = false;
                btnPrevious.Visible = false;
                btnNext.Visible = false;
                btnLast.Visible = false;
                lblCurrentPage.Visible = false;
                lbltotalPages.Visible = false;
                lblPageText1.Visible = false;
                lblPageText2.Visible = false;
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
            gvArticleList.DataSource = rst.ResultSet.Tables[0];
            gvArticleList.DataBind();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {

        }
    }

    private void LoadStartUpData()
    {
        Result rst = STOBO.GetStockOnHandStartUp(User.Identity.Name);

        ddlWarehouse.DataSource = rst.ResultSet.Tables[0];
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataBind();
        ddlWarehouse.Items.Insert(0, new ListItem("Select", ""));

        ddlItemGroup.DataSource = rst.ResultSet.Tables[1];
        ddlItemGroup.DataValueField = "Category_ID";
        ddlItemGroup.DataTextField = "Category_Name";
        ddlItemGroup.DataBind();
        ddlItemGroup.Items.Insert(0, new ListItem("All", "-1"));

        ddlExpType.DataSource = rst.ResultSet.Tables[3];
        ddlExpType.DataValueField = "Expenditure_Type_ID";
        ddlExpType.DataTextField = "Expenditure_Type_Name";
        ddlExpType.DataBind();
        ddlExpType.Items.Insert(0, new ListItem("All", "-1"));

        Session["ItemsByCategory"] = rst.ResultSet.Tables[2];

        ddlProperty.DataSource = rst.ResultSet.Tables[4];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("Select", ""));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[5].Rows[0]["Branch_ID"].ToString();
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
        fillGridView1();
    }

    protected void getStartEndDate()
    {
        var now = DateTime.Now;
        var first = new DateTime(now.Year, now.Month, 1);
        var last = first.AddMonths(1).AddDays(-1);

        FromDateCalender.StartDate = first;
        FromDateCalender.EndDate = last;

        ToDateCalender.StartDate = first;
        ToDateCalender.EndDate = last;
    }
    #endregion

    #region Events

    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
    }
    private void Page_Load(object sender, System.EventArgs e)
    {
        STOBO = new Receipt_Detail();
        CBO = new PurchaseRequestReportBAL();
        var rst1 = new Result();
        try
        {
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["InventoryUserRights"] == null))
                {
                    // FROM MASTER SETUP
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name.ToString(), Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
                            blnLogin = true;
                        }
                        else
                        {
                            blnLogin = false;
                        }

                    }

                }
                else
                {
                    blnLogin = true;
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["InventoryUserRights"])), ArticleListFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], ArticleListFormID, "CanPrepare"))
                {
                }
                else
                {
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

                LoadStartUpData();

            }

        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }

    }
    protected void lbtnArticleOPTransactionID_Command(object sender, CommandEventArgs e)
    {
        var commandArg = e.CommandArgument.ToString().Split('&');
        Session["ArticleOPTransID"] = Convert.ToInt64((Regex.Match(commandArg[0], @"\d+").Value));
        Session["sentToArticleOPRouting"] = commandArg[1].Substring(7, commandArg[1].Length - 7);
        ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "click", "window.open('../Transactions/ArticleOpeningSetup.aspx?OperationMode=Edit' ,'_parent')", true);
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        fillGridView1();
    }
    protected void ibtnExport_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string FromDate = null, ToDate = null, item = string.Empty;
            DateTime toDate, fromDate;
            Result rst;

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    fromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text);
                    FromDate = Convert.ToDateTime(fromDate).ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid From Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                fromDate = UtilityMethods.GetMDYFormat(DateTime.Now.ToString("dd/MM/yyyy"));
                FromDate = Convert.ToDateTime(fromDate).ToString();
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    toDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text);
                    ToDate = Convert.ToDateTime(toDate).ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid To Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                toDate = UtilityMethods.GetMDYFormat(DateTime.Now.ToString("dd/MM/yyyy"));
                ToDate = Convert.ToDateTime(toDate).ToString();
            }

            //code for date limit (Added by HA 29-Aug-22)
            TimeSpan DateDiff = toDate - fromDate;
            int DaysCount = DateDiff.Days;
            if (DaysCount < 0)
            {
                lblerror.Text = "(To Date) should be greater than (From Date)";
                this.lblerror.Visible = true;
                return;
            }
            else if (DaysCount > 30)
            {
                lblerror.Text = "Please select date range within one month.";
                this.lblerror.Visible = true;
                return;
            }
            else
            {
                this.lblerror.Visible = false;
                lblerror.Text = "";
            }

            item = (!string.IsNullOrEmpty(this.txtItem.Text) ? this.txtItem.Text.Substring(Convert.ToInt32(this.txtItem.Text.IndexOf("-- ") + 2)).Trim() : "-1");

            rst = STOBO.GetStockOnHandExcel(FromDate, ToDate, ddlWarehouse.SelectedValue.ToString(), ddlStoreItems.SelectedValue.Trim(), ddlItemGroup.SelectedValue, item, ddlExpType.SelectedValue, ddlProperty.SelectedValue);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "Stock Detail Report - " + ddlWarehouse.SelectedItem.Text + " - " + ddlProperty.SelectedItem.Text + " - " + User.Identity.Name + ".xls");
                }
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.Message.ToString();
            this.lblerror.Visible = true;
            return;
        }
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rstWarehouse = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
        ddlWarehouse.DataSource = rstWarehouse.ResultSet.Tables[0]; ;
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" Select ", ""));
    }

    #endregion

    #region Web Methods
    [WebMethod]
    [ScriptMethod()]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemsByCategory"];
        if (dt != null)
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString() + "    ---    " + dvr["Item_ID"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
}