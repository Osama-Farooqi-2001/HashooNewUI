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

public partial class ReceiptReport : System.Web.UI.Page
{

    #region "Declaration"
    int SOListID = 329;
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
        Result rst = CBO.GetReceiptList(User.Identity.Name.Trim());

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[7].Rows[0]["Branch_ID"].ToString();

        txtFromDate.Text = rst.ResultSet.Tables[8].Rows[0]["From_Date"].ToString();

        txtToDate.Text = rst.ResultSet.Tables[8].Rows[0]["To_Date"].ToString();

        HttpContext.Current.Session["ReceiptList"] = rst.ResultSet.Tables[1];

        ddlReceiptType.DataSource = rst.ResultSet.Tables[2];
        ddlReceiptType.DataValueField = "Form_ID";
        ddlReceiptType.DataTextField = "Name";
        ddlReceiptType.DataBind();
        ddlReceiptType.Items.Insert(0, new ListItem("All", "-1"));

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

        ddlExpType.DataSource = rst.ResultSet.Tables[10];
        ddlExpType.DataValueField = "Expenditure_Type_ID";
        ddlExpType.DataTextField = "Expenditure_Type_Name";
        ddlExpType.DataBind();
        ddlExpType.Items.Insert(0, new ListItem("All", "-1"));

        fillddlOriginType();

        HttpContext.Current.Session["UserName"] = rst.ResultSet.Tables[4];
        HttpContext.Current.Session["PurchaseOrder"] = rst.ResultSet.Tables[5];
        HttpContext.Current.Session["ItemALL"] = rst.ResultSet.Tables[6];

        fillddlRootCategoryID();
    }
    private void fillddlOriginType()
    {
        //  DataTable dt = null;
        AppUtility.setConfig();

        DataSet dt = (DataSet)HttpContext.Current.Session["DSOriginType"];
        ddlOriginType.DataSource = dt;
        ddlOriginType.DataTextField = "Name";
        ddlOriginType.DataValueField = "id";
        ddlOriginType.DataBind();
        ddlOriginType.Items.Insert(0, new ListItem("All", "-1"));
        ddlOriginType.SelectedValue = "S";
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
            string sDate, eDate, receiptID, POID, Origin = string.Empty;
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

            receiptID = string.IsNullOrEmpty(txtReceiptID.Text) ? "-1" : txtReceiptID.Text.Trim();

            POID = string.IsNullOrEmpty(txtPOID.Text) ? "-1" : txtPOID.Text.Trim();

            Origin = string.IsNullOrEmpty(txtOrigin.Text) ? "-1" : txtOrigin.Text.Trim();

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = CBO.GetReceiptReport(ddlProperty.SelectedValue, receiptID, ddlReceiptType.SelectedValue, ddlInvGenration.SelectedValue, ddlStore.SelectedValue, ddlOriginType.SelectedValue, Origin, POID, ddlRootCategoryID.SelectedValue, txtItemID.Text, txtserialNo.Text, ddlLastApproved.SelectedValue, sDate, eDate, ddlPendingAction.SelectedValue, Convert.ToInt32(ViewState["startRowIndex"].ToString()), showItems, ddlStock.SelectedValue, ddlExpType.SelectedValue, ddlDeliveryStatus.SelectedValue, ddlPost.SelectedValue, ddlStatus.SelectedValue, ddlIDSPosted.SelectedValue, Convert.ToInt32(ddlCheckedBy.SelectedValue));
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
                LblError.Text = string.Empty;

                ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
                pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                setPages();
            }

            Session["GVTransaction"] = rst.ResultSet.Tables[0];

            if (this.ChkShowArticles.Checked)
            {
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Purchase Return Qty").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Rec Qty").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Rec Qty").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Tolerance Qty").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Rej Qty").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Remarks").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Serial No.").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Expiry Date").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Warranty Period").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST %").Visible = true;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST Amount").Visible = true;
            }
            else
            {
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Item / Article Name").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Purchase Return Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Rec Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Rec Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Tolerance Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Rej Qty").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Remarks").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Serial No.").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Total Price").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Expiry Date").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Warranty Period").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST %").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST Amount").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Expenditure Type").Visible = false;
                this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Stock").Visible = false;
            }

            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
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
            ViewState["Items"] = string.Empty;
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
        Result rst = CBO.GetReceiptAutoBind(Convert.ToInt32(ddlProperty.SelectedValue), ddlOriginType.SelectedValue, Convert.ToInt32(AppUtility.SelectedCompanyID));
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
        try
        {
            string sDate, eDate, receiptID, POID, Origin = string.Empty;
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

            receiptID = string.IsNullOrEmpty(txtReceiptID.Text) ? "-1" : txtReceiptID.Text.Trim();

            POID = string.IsNullOrEmpty(txtPOID.Text) ? "-1" : txtPOID.Text.Trim();

            Origin = string.IsNullOrEmpty(txtOrigin.Text) ? "-1" : txtOrigin.Text.Trim();

            showItems = ChkShowArticles.Checked == true ? 1 : 0;

            Result rst = CBO.GetReceiptReportExcel(ddlProperty.SelectedValue, receiptID, ddlReceiptType.SelectedValue, ddlInvGenration.SelectedValue, ddlStore.SelectedValue, ddlOriginType.SelectedValue, Origin, POID, ddlRootCategoryID.SelectedValue, txtItemID.Text, txtserialNo.Text, ddlLastApproved.SelectedValue, sDate, eDate, ddlPendingAction.SelectedValue, showItems, ddlStock.SelectedValue, ddlExpType.SelectedValue, ddlDeliveryStatus.SelectedValue, ddlPost.SelectedValue, ddlStatus.SelectedValue, ddlIDSPosted.SelectedValue, Convert.ToInt32(ddlCheckedBy.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    LblError.Text = string.Empty;
                    if (!this.ChkShowArticles.Checked)
                    {
                        rst.ResultSet.Tables[0].Columns.Remove("Article ID");
                        rst.ResultSet.Tables[0].Columns.Remove("Item / Article Name");
                        rst.ResultSet.Tables[0].Columns.Remove("UoM");
                        rst.ResultSet.Tables[0].Columns.Remove("Tolerance Qty");
                        rst.ResultSet.Tables[0].Columns.Remove("Rej Qty");
                        rst.ResultSet.Tables[0].Columns.Remove("Remarks");
                        rst.ResultSet.Tables[0].Columns.Remove("Rec Qty");
                        rst.ResultSet.Tables[0].Columns.Remove("Serial No.");
                        rst.ResultSet.Tables[0].Columns.Remove("Expiry Date");
                        rst.ResultSet.Tables[0].Columns.Remove("Warranty Period");
                        rst.ResultSet.Tables[0].Columns.Remove("Unit Price");
                        rst.ResultSet.Tables[0].Columns.Remove("Total Price");
                        rst.ResultSet.Tables[0].Columns.Remove("Purchase Return Qty");
                        rst.ResultSet.Tables[0].Columns.Remove("Total Rec Qty");
                    }

                    rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID");
                    rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID1");

                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ReceiptReport.xls");
                }
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }

        //GridViewExportUtil.Export(, this.gvReport);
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
    protected void ChkShowArticles_CheckedChanged(object sender, EventArgs e)
    {
        if ((ChkShowArticles.Checked))
        {
            ddlRootCategoryID.Enabled = true;
            ddlRootCategoryID.SelectedValue = "-1";
            ddlStock.Enabled = true;
            ddlStock.SelectedValue = "-1";
            ddlExpType.Enabled = true;
            ddlExpType.SelectedValue = "-1";
            txtItemID.Enabled = true;
            txtItemID.Text = string.Empty;
            hdnItemID.Value = string.Empty;
            txtserialNo.Enabled = true;
            txtserialNo.Text = string.Empty;
        }
        else
        {
            ddlRootCategoryID.Enabled = false;
            ddlRootCategoryID.SelectedValue = "-1";
            ddlStock.Enabled = false;
            ddlStock.SelectedValue = "-1";
            ddlExpType.Enabled = false;
            ddlExpType.SelectedValue = "-1";
            txtItemID.Enabled = false;
            txtItemID.Text = string.Empty;
            hdnItemID.Value = string.Empty;
            txtserialNo.Enabled = false;
            txtserialNo.Text = string.Empty;
        }
    }

    #endregion

    #region PopUp

    protected void btnPopup_Click(object sender, EventArgs e)
    {
        Result rst = CBO.ItemPopupRN(ViewState["Items"].ToString(), SOListID, Convert.ToInt32(ViewState["startRowIndexPopup"]), Convert.ToInt32(ddlProperty.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            txtItemID.Text = string.Empty;
            hdnItemID.Value = string.Empty;
            txtItemID.Enabled = false;

            MultiItemsPopup.DataSource = rst.ResultSet.Tables[0];
            MultiItemsPopup.DataBind();

            HttpContext.Current.Session["Items_Popup"] = rst.ResultSet.Tables[0];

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
            txtItemID.Text = txtItemsID.Text;
            ChkShowArticles.Checked = true;
        }
    }

    #endregion

    #region "WebServices"

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetReceiptIDList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["ReceiptList"];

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

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetPurchaseOrderList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["PurchaseOrder"];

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
    #endregion

}