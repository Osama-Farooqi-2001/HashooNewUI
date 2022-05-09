using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

//using Procurement_Lib.BLL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class Inventory_Reports_DepartmentStockTransferReport : System.Web.UI.Page
{
    #region "Declaration"

    int SOListID = 349;
    private int pageSize = 0;
    private PurchaseRequestReportBAL DST;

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
        Result rst = DST.GetStartUpDepartmentStockReportData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0]; ;
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataBind();
        this.ddlProperty.Items.Insert(0, new ListItem(" All ", "-1"));
        this.ddlProperty.SelectedValue = rst.ResultSet.Tables[2].Rows[0][0].ToString();

        HttpContext.Current.Session["FromCostCentre"] = rst.ResultSet.Tables[1];
        HttpContext.Current.Session["ToCostCentre"] = rst.ResultSet.Tables[1];

        ddlWarehouse.DataSource = rst.ResultSet.Tables[3]; ;
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" All ", "-1"));
    }
    private void fillGVList()
    {
        try
        {
            string sDate, eDate = string.Empty;

            if (txtFromDate.Text == "")
            {
                txtFromDate.Text = "";
            }
            if (txtToDate.Text == "")
            {
                txtToDate.Text = "";
            }
            if (txtFromCostCentre.Text == "")
            {
                hdnFromCostCentre.Value = "-1";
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

            Result rst = DST.GetDepartmentStockTransferReport(SOListID, sDate, eDate, Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlClosed.SelectedValue), Convert.ToInt32(hdnFromCostCentre.Value), Convert.ToInt32(hdnToCostCentre.Value), Convert.ToInt32(ddlSubSegment.SelectedValue), 0, Convert.ToInt32(ddlWarehouse.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {

                if (rst.ResultSet.Tables.Count > 0)
                {
                    //btnFirst.Visible = true;
                    //btnPrevious.Visible = true;
                    //btnNext.Visible = true;
                    //btnLast.Visible = true;
                    //lblCurrentPage.Visible = true;
                    //lbltotalPages.Visible = true;
                    //lblPageText1.Visible = true;
                    //lblPageText2.Visible = true;

                    //if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    //{
                    //    ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
                    //    pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);
                    //}
                    //else
                    //{
                    //    ViewState["TotalRows"] = 0;
                    //}

                    //if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                    //{
                    //    ViewState["currentPageNumber"] = 1;
                    //}
                    //setPages();
                    Session["GVTransaction"] = rst.ResultSet.Tables[0];

                    if (this.ddlSubSegment.SelectedValue == "1")
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = false;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item/Article Name").Visible = false;
                    }
                    if (this.ddlSubSegment.SelectedValue == "2")
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = true;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item/Article Name").Visible = false;
                    }
                    if (this.ddlSubSegment.SelectedValue == "3")
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = true;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item/Article Name").Visible = true;
                    }
                    if (this.ddlSubSegment.SelectedValue == "-1")
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item Group").Visible = true;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item/Article Name").Visible = true;
                    }
                    this.gvReport.Visible = true;

                    ViewState["OpeningStockQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(OpeningStockQuantity)", "");
                    ViewState["OpeningStockTotalValue"] = rst.ResultSet.Tables[0].Compute("Sum(OpeningStockTotalValue)", "");
                    ViewState["TransferByStoreQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(TransferByStoreQuantity)", "");
                    ViewState["TransferByStoreTotalValue"] = rst.ResultSet.Tables[0].Compute("Sum(TransferByStoreTotalValue)", "");
                    ViewState["TransferByDepartmentQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(TransferByDepartmentQuantity)", "");
                    ViewState["TransferByDepartmentTotalValue"] = rst.ResultSet.Tables[0].Compute("Sum(TransferByDepartmentTotalValue)", "");
                    ViewState["TotalReceivingQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(TotalReceivingQuantity)", "");
                    ViewState["TotalReceivingTotalValue"] = rst.ResultSet.Tables[0].Compute("Sum(TotalReceivingTotalValue)", "");
                    ViewState["TotalClosingStockQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(TotalClosingStockQuantity)", "");
                    ViewState["TotalClosingStockTotalValue"] = rst.ResultSet.Tables[0].Compute("Sum(TotalClosingStockTotalValue)", "");
                    ViewState["TotalConsumedQuantity"] = rst.ResultSet.Tables[0].Compute("Sum(TotalConsumedQuantity)", "");
                    ViewState["COGS"] = rst.ResultSet.Tables[0].Compute("Sum(COGS)", "");

                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();

                    this.LblError.Text = "";
                }
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {

            ex.Message.ToString();
        }

    }
    //private int CalculateTotalPages(double totalrows)
    //{
    //    return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
    //}
    //private void setPages()
    //{
    //    lbltotalPages.Text = "";
    //    lblCurrentPage.Text = "";
    //    try
    //    {
    //        lbltotalPages.Text = CalculateTotalPages(double.Parse(ViewState["TotalRows"].ToString())).ToString();
    //        lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

    //        if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
    //        {
    //            this.btnPrevious.Enabled = false;
    //            this.btnFirst.Enabled = false;
    //            this.btnNext.Enabled = false;
    //            this.btnLast.Enabled = false;
    //        }
    //        else
    //        {
    //            if (ViewState["currentPageNumber"].ToString() == "1")
    //            {
    //                this.btnPrevious.Enabled = false;
    //                this.btnFirst.Enabled = false;

    //                if (int.Parse(lbltotalPages.Text) > 0)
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


    //            if (int.Parse(ViewState["currentPageNumber"].ToString()) == int.Parse(lbltotalPages.Text))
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
    //        LblError.Text = ex.Message.ToString();
    //    }
    //}

    #endregion

    #region "Events"

    protected void Page_Load(object sender, EventArgs e)
    {
        DST = new PurchaseRequestReportBAL();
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
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string sDate, eDate = string.Empty;


            if (txtFromDate.Text == "")
            {
                txtFromDate.Text = "";
            }
            if (txtToDate.Text == "")
            {
                txtToDate.Text = "";
            }
            if (txtFromCostCentre.Text == "")
            {
                hdnFromCostCentre.Value = "-1";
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

            Result rst = DST.GetDepartmentStockTransferReportExcel(SOListID, sDate, eDate, Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlClosed.SelectedValue), Convert.ToInt32(hdnFromCostCentre.Value), Convert.ToInt32(hdnToCostCentre.Value), Convert.ToInt32(ddlSubSegment.SelectedValue), Convert.ToInt32(ddlWarehouse.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    if (this.ddlSubSegment.SelectedValue == "1")
                    {
                        rst.ResultSet.Tables[0].Columns.Remove("Item Group");
                        rst.ResultSet.Tables[0].Columns.Remove("Item/Article Name");
                    }
                    if (this.ddlSubSegment.SelectedValue == "2")
                    {
                        rst.ResultSet.Tables[0].Columns.Remove("Item/Article Name");
                    }

                    DataTable dt = rst.ResultSet.Tables[0];

                    DataRow drCompute = dt.NewRow();

                    drCompute["Opening Stock Quantity"] = dt.Compute("Sum([Opening Stock Quantity])", "");                    
                    drCompute["Opening Stock Total Value"] = dt.Compute("Sum([Opening Stock Total Value])", "");
                    drCompute["Transfer By Store Quantity"] = dt.Compute("Sum([Transfer By Store Quantity])", "");
                    drCompute["Transfer By Store Total Value"] = dt.Compute("Sum([Transfer By Store Total Value])", "");
                    drCompute["Transfer By Department Quantity"] = dt.Compute("Sum([Transfer By Department Quantity])", "");
                    drCompute["Transfer By Department Total Value"] = dt.Compute("Sum([Transfer By Department Total Value])", "");
                    drCompute["Receiving Quantity"] = dt.Compute("Sum([Receiving Quantity])", "");
                    drCompute["Receiving Total Value"] = dt.Compute("Sum([Receiving Total Value])", "");
                    drCompute["Closing Stock Quantity"] = dt.Compute("Sum([Closing Stock Quantity])", "");
                    drCompute["Closing Stock Total Value"] = dt.Compute("Sum([Closing Stock Total Value])", "");
                    drCompute["Consumed Quantity"] = dt.Compute("Sum([Consumed Quantity])", "");
                    drCompute["Cost Of Goods Sold"] = dt.Compute("Sum([Cost Of Goods Sold])", "");

                    dt.Rows.InsertAt(drCompute, dt.Rows.Count + 1);

                    dt.AcceptChanges();

                    GridViewExportUtil.Export(dt, "DepartmentStockTransferReport.xls");
                }
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {

            ex.Message.ToString();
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
    //            ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
    //            ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] - pageSize;
    //            break;

    //        case "Next":
    //            ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
    //            ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] + pageSize;
    //            break;

    //        case "Last":
    //            ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
    //            ViewState["currentPageNumber"] = lbltotalPages.Text;
    //            break;
    //    }

    //    this.fillGVList();
    //}

    protected void ddlProperty_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        Result rstWarehouse = DST.GetFoodBeveragesByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
        DataTable dt = rstWarehouse.ResultSet.Tables[0];
        DataView dv = dt.Copy().DefaultView;
        ddlWarehouse.DataSource = dv;
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" All ", "-1"));
    }

    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetFromCostCentreList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["FromCostCentre"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Dept_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Dept_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Department_ID"].ToString() + " | " + dvr["Dept_Name"].ToString(), dvr["Dept_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetToCostCentreList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ToCostCentre"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Dept_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Dept_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Department_ID"].ToString() + " | " + dvr["Dept_Name"].ToString(), dvr["Dept_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    #endregion
    
}