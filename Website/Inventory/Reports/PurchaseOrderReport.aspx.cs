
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

public partial class PurchaseOrderReport : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 319;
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

    private void showHideCerType()
    {
        if (ddlExpenditure.SelectedValue == "1" && ddlPRType.SelectedValue == "8")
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

    private void LoadStartUpData()
    {
        Result rst = CBO.GetStartUpPOReportData(Convert.ToInt32(AppUtility.GetEmployeeID));

        //HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];

        cblPrepared.DataSource = rst.ResultSet.Tables[0];
        //cblPrepared.DataValueField = "Branch_ID";
        //cblPrepared.DataTextField = "Branch_Name";
        cblPrepared.DataBind();

        ddlProperty.DataSource = rst.ResultSet.Tables[1];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

        int Property_ID = Convert.ToInt16(rst.ResultSet.Tables[8].Rows[0][0]);
        ddlProperty.SelectedValue = Property_ID.ToString();

        ddlExpenditure.DataSource = rst.ResultSet.Tables[2];
        ddlExpenditure.DataValueField = "Expenditure_Type_ID";
        ddlExpenditure.DataTextField = "Expenditure_Type_Name";
        ddlExpenditure.DataBind();
        ddlExpenditure.Items.Insert(0, new ListItem("All", "-1"));

        ddlPendingAction.DataSource = rst.ResultSet.Tables[3];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

        HttpContext.Current.Session["Items"] = rst.ResultSet.Tables[4];

        ddlPRType.DataSource = rst.ResultSet.Tables[5];
        ddlPRType.DataValueField = "AMR_Type_ID";
        ddlPRType.DataTextField = "AMR_Type_Name";
        ddlPRType.DataBind();
        ddlPRType.Items.Insert(0, new ListItem("All", "-1"));

        PopulateCERTypeDD();

        HttpContext.Current.Session["Supplier"] = rst.ResultSet.Tables[6];
        HttpContext.Current.Session["LastSentTo"] = rst.ResultSet.Tables[7];
        HttpContext.Current.Session["OverGroupCategory"] = rst.ResultSet.Tables[9];
        HttpContext.Current.Session["MajorGroupCategory"] = rst.ResultSet.Tables[10];
        HttpContext.Current.Session["ItemGroupCategory"] = rst.ResultSet.Tables[11];

        if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
        {
            ChkShowArticles.Checked = true;
            ddlLastApproved.SelectedValue = "1";
            lblPOPreparedFor.Visible = true;
            ddlPOPreparedFor.Visible = true;

            ddlPOPreparedFor.DataSource = rst.ResultSet.Tables[16];
            ddlPOPreparedFor.DataValueField = "BranchIdPreparedFor";
            ddlPOPreparedFor.DataTextField = "BranchNamePreparedFor";
            ddlPOPreparedFor.DataBind();
            ddlPOPreparedFor.Items.Insert(0, new ListItem("All", "-1"));
        }
        else
        {
            ChkShowArticles.Checked = false;
            ddlLastApproved.SelectedValue = "-1";
            lblPOPreparedFor.Visible = false;
            ddlPOPreparedFor.Visible = false;
            ddlPOPreparedFor.Items.Insert(0, new ListItem("All", "-1"));
        }

        // HA code for dropsowns added for terms (31-Aug-22)
        ddlCompetitiveBidding.DataSource = rst.ResultSet.Tables[12];
        ddlCompetitiveBidding.DataValueField = "Competitive_Bidding_ID";
        ddlCompetitiveBidding.DataTextField = "Bidding_Process";
        ddlCompetitiveBidding.DataBind();
        ddlCompetitiveBidding.Items.Insert(0, new ListItem("All", "-1"));

        ddlDeliveryTerms.DataSource = rst.ResultSet.Tables[13];
        ddlDeliveryTerms.DataValueField = "Delivery_Terms_ID";
        ddlDeliveryTerms.DataTextField = "Delivery_Terms";
        ddlDeliveryTerms.DataBind();
        ddlDeliveryTerms.Items.Insert(0, new ListItem("All", "-1"));

        ddlPaymentTerms.DataSource = rst.ResultSet.Tables[14];
        ddlPaymentTerms.DataValueField = "Payment_Terms_ID";
        ddlPaymentTerms.DataTextField = "Payment_Terms";
        ddlPaymentTerms.DataBind();
        ddlPaymentTerms.Items.Insert(0, new ListItem("All", "-1"));

        ddlRFQType.DataSource = rst.ResultSet.Tables[15];
        ddlRFQType.DataValueField = "RFQType_ID";
        ddlRFQType.DataTextField = "RFQType_Name";
        ddlRFQType.DataBind();
        ddlRFQType.Items.Insert(0, new ListItem("All", "-1"));
        // HA End code (31-Aug-22)

    }

    private void fillGVList()
    {
        try
        {
            string sDate, eDate, rDate, dDate = string.Empty;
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
            if (txtSupplier.Text == "")
            {
                hdnSupplier.Value = "";
            }
            if (txtGroupCategory.Text == "")
            {
                hdnMajorGroup.Value = "";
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

            if (!string.IsNullOrEmpty(txtRFQDate.Text))
            {
                try
                {
                    rDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtRFQDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                rDate = string.Empty;
            }

            if (!string.IsNullOrEmpty(txtDeliveryDate.Text))
            {
                try
                {
                    dDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtDeliveryDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                dDate = string.Empty;
            }

            showItems = ChkShowArticles.Checked == true ? 1 : 0;
            //hussain code for cer type Aug-22
            int cerType = 0;
            if (!string.IsNullOrEmpty(ddlCERType.SelectedValue))
            {
                cerType = Convert.ToInt32(ddlCERType.SelectedValue);
            }
            Result rst = CBO.GetPOReport(hdnPreparedBy.Value, sDate, eDate, ddlProperty.SelectedValue, ddlBudgeted.SelectedValue, ddlCatalogue.SelectedValue, ddlExpenditure.SelectedValue, ddlPRType.SelectedValue, ddlLastApproved.SelectedValue, ViewState["Items"].ToString(), hdnSentTo.Value, ddlPendingAction.SelectedValue, hdnSupplier.Value, ddlClosed.SelectedValue, txtPOID.Text, ddlStatus.SelectedValue, showItems, Convert.ToInt32(ViewState["startRowIndex"]), hdnOverGroup.Value, hdnMajorGroup.Value, hdnItemGroup.Value, ddlPOPreparedFor.SelectedValue, Convert.ToInt32(AppUtility.GetEmployeeBranchID), cerType, txtImportRefNo.Text, rDate, ddlDeliveryTerms.SelectedValue, dDate, ddlRFQType.SelectedValue, ddlCompetitiveBidding.SelectedValue, ddlPaymentTerms.SelectedValue, Convert.ToInt32(ddlMCPO.SelectedValue));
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

                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
                {
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "PO Prepared For").Visible = true;
                }
                else
                {
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "PO Prepared For").Visible = false;
                }

                if (this.ChkShowArticles.Checked)
                {
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Article ID").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Quantity").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "UoM").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Unit Price").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST %").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST Amount").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Over Group").Visible = true;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Major Group").Visible = true;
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
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST %").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "GST Amount").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Over Group").Visible = false;
                    this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Major Group").Visible = false;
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
            this.LblError.Visible = true;
            this.LblError.Text = ex.Message;
        }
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

    private int CalculateTotalPages(double totalrows)
    {
        return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
    }

    #endregion

    #region "Events"

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new PurchaseRequestReportBAL();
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

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;

            ViewState["Items"] = string.Empty;

            LoadStartUpData();
        }
    }

    //hussain code for cer type Aug-22
    protected void ddlPRType_SelectedIndexChanged(object sender, EventArgs e)
    {
        showHideCerType();
    }

    protected void cblPrepared_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        List<string> txts = new List<string>();

        foreach (ListItem lst in cblPrepared.Items)
        {
            if (lst.Selected == true)
            {
                txts.Add(lst.Text);
                values.Add(lst.Value);
            }

        }

        txtPreparedBy.Text = String.Join(",", txts.ToArray());
        hdnPreparedBy.Value = String.Join(",", values.ToArray());
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
        // fornt end function called after grid view HA
        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "tmp", "<script type='text/javascript'>setTimeout(function () {showpnlSignatoriesPanel()},1000);</script>", false);
    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        string sDate, eDate, rDate, dDate = string.Empty;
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
            hdnItems.Value = "";
        }
        if (txtSentTo.Text == "")
        {
            hdnSentTo.Value = "";
        }
        if (txtSupplier.Text == "")
        {
            hdnSupplier.Value = "";
        }
        if (txtGroupCategory.Text == string.Empty)
        {
            hdnMajorGroup.Value = string.Empty;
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

        if (!string.IsNullOrEmpty(txtRFQDate.Text))
        {
            try
            {
                rDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtRFQDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            rDate = string.Empty;
        }

        if (!string.IsNullOrEmpty(txtDeliveryDate.Text))
        {
            try
            {
                dDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtDeliveryDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            dDate = string.Empty;
        }

        showItems = ChkShowArticles.Checked == true ? 1 : 0;
        //hussain code for cer type Aug-22
        int cerType = 0;
        if (!string.IsNullOrEmpty(ddlCERType.SelectedValue))
        {
            cerType = Convert.ToInt32(ddlCERType.SelectedValue);
        }
        Result rst = CBO.GetPOReportExcel(hdnPreparedBy.Value, sDate, eDate, ddlProperty.SelectedValue, ddlBudgeted.SelectedValue, ddlCatalogue.SelectedValue, ddlExpenditure.SelectedValue, ddlPRType.SelectedValue, ddlLastApproved.SelectedValue, hdnItems.Value, hdnSentTo.Value, ddlPendingAction.SelectedValue, hdnSupplier.Value, ddlClosed.SelectedValue, txtPOID.Text, ddlStatus.SelectedValue, showItems, hdnOverGroup.Value, hdnMajorGroup.Value, hdnItemGroup.Value, ddlPOPreparedFor.SelectedValue, Convert.ToInt32(AppUtility.GetEmployeeBranchID), cerType, txtImportRefNo.Text, rDate, ddlDeliveryTerms.SelectedValue, dDate, ddlRFQType.SelectedValue, ddlCompetitiveBidding.SelectedValue, ddlPaymentTerms.SelectedValue, Convert.ToInt32(ddlMCPO.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                this.LblError.Text = string.Empty;

                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    rst.ResultSet.Tables[0].Columns.Remove("PO Prepared For");
                }
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PurchaseOrderReport.xls");
            }

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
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

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetCrrBranchPerparedBy(Convert.ToInt32(ddlProperty.SelectedValue), 2);
        cblPrepared.DataSource = rst.ResultSet.Tables[0];
        cblPrepared.DataBind();
    }

    #endregion

    #region PopUp

    protected void btnPopup_Click(object sender, EventArgs e)
    {
        Result rst = CBO.ItemPopupPO(ViewState["Items"].ToString(), SOListID, Convert.ToInt32(ViewState["startRowIndexPopup"]), Convert.ToInt32(ddlProperty.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            txtItem.Text = string.Empty;
            hdnItems.Value = string.Empty;
            txtItem.Enabled = false;

            MultiItemsPopup.DataSource = rst.ResultSet.Tables[0];
            MultiItemsPopup.DataBind();

            HttpContext.Current.Session["Items_Popup"] = rst.ResultSet.Tables[0];

            mp1.Show();
        }
    }

    protected void btnPopupSearch_Click(object sender, EventArgs e)
    {
        Result rst = CBO.ItemPopupSearchPO(hdnItemPopupSearch.Value);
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
            txtItem.Text = txtItemsID.Text;
            ChkShowArticles.Checked = true;
        }
    }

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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString() + " | " + dvr["User_ID"].ToString(), dvr["Employee_Name"].ToString()));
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
    public static string[] GetCategoryList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Category"];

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
    public static string[] GetSupplierList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Supplier"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Supplier_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Supplier_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Supplier_ID"].ToString() + " | " + dvr["Supplier_Name"].ToString(), dvr["Supplier_Name"].ToString()));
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