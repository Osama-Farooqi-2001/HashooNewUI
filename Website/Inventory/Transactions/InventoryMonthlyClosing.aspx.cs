using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Inventory.InventoryBOL;
using Security.SecurityBOL;
using System.Data.SqlClient;

public partial class Inventory_Transactions_InventoryMonthlyClosing : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 383;

    MonthlyClosing _objDataDetail;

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
    public void ClearFields()
    {
        txtClosingDate.Text = string.Empty;
        chkClose.Checked = true;
        btnSave.Text = "Save";
        lblError.Text = string.Empty;
    }
    private void LoadStartUpData()
    {
        Result rst = _objDataDetail.MonthlyClosingStartupData(User.Identity.Name);

        if ((bool)rst.IsSuccessful == true)
        {
            ddlproperty.DataSource = rst.ResultSet.Tables[0];
            ddlproperty.DataValueField = "Branch_ID";
            ddlproperty.DataTextField = "Branch_Name";
            ddlproperty.DataBind();

            ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();

            ddlStore.DataSource = rst.ResultSet.Tables[2];
            ddlStore.DataValueField = "StoreID";
            ddlStore.DataTextField = "StoreName";
            ddlStore.DataBind();

            //DateTime now = DateTime.Now;
            //var startDate = new DateTime(now.Year, now.Month, 1);
            //var endDate = startDate.AddMonths(1).AddDays(-1);

            //txtClosingDate.Text = endDate.ToString();
        }
        else
        {
            lblError.Text = rst.Message.ToString();
        }
    }

    //private void fillGVList()
    //{
    //    Result rst = objFIB.GetGridTaxRootData(Convert.ToInt32(ddlproperty.SelectedValue.ToString()));
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count == 0)
    //        {
    //            return;
    //        }


    //        this.gvTax.Visible = true;
    //        this.gvTax.DataSource = rst.ResultSet.Tables[0];
    //        this.gvTax.DataBind();
    //    }
    //    else
    //    {
    //        this.lblError.Visible = true;
    //        this.lblError.Text = rst.Message.ToString();
    //    }
    //}
    //private void GridSelection()
    //{
    //    GridViewRow row = gvTax.SelectedRow;
    //    var datakeys = gvTax.DataKeys;


    //    txtName.Text = row.Cells[2].Text.Trim() == "&nbsp;" || row.Cells[2].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[2].Text.Trim();
    //    txtRate.Text = row.Cells[3].Text.Trim() == "&nbsp;" || row.Cells[3].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[3].Text.Trim();
    //    txtCode.Text = row.Cells[4].Text.Trim() == "&nbsp;" || row.Cells[4].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[4].Text.Trim();
    //    txtTitle.Text = row.Cells[5].Text.Trim() == "&nbsp;" || row.Cells[5].Text.Trim() == "&NBSP;" ? string.Empty : row.Cells[5].Text.Trim(); 
    //    ddlproperty.SelectedItem.Text = row.Cells[1].Text.Trim();
    //    ddlproperty.SelectedValue = datakeys[row.RowIndex]["Branch_ID"].ToString();
    //    this.chkactive.Checked = Convert.ToBoolean(row.Cells[10].Text.Trim() == "Yes" ? true : false);
    //    btnSave.Text = "Update";


    //}

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            _objDataDetail = new MonthlyClosing();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];


                            if (UserRights != null)
                            {
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanPrepare") == false)
                                {
                                    btnSave.Visible = false;
                                }
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanView") == false)
                                {
                                    Response.Redirect("../default.aspx", true);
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
            lblError.Text = ex.ToString();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;
        try
        {
            if (Page.IsValid == true)
            {
                if (chkClose.Checked == true)
                {
                    if (txtClosingDate.Text == "")
                    {
                        lblError.Text = "Closing date is required.";
                        return;
                    }

                    if (btnSave.Text == "Month Close")
                    {
                        lblError.Text = "";
                        rst = _objDataDetail.ClosingGrid(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue));

                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            lblError.Text = "Please first clear pending transactions before month closing.";
                            return;
                        }

                        rst = _objDataDetail.MONTHCHECKBYUSERDETAIL(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue));

                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            lblError.Text = "Please note month of the Closing Date is already closed, please enter valid Closing Date.";
                            return;
                        }

                        else if (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["StatusCheck"]) != 1 && rst.ResultSet.Tables[1].Rows.Count != 0)
                        {
                            lblError.Text = "Please note previous month of the Closing Date is not yet closed. Please first close previous month.";
                            return;
                        }

                        rst = _objDataDetail.CHECKCLOSINGSTORESTATUS(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text), Convert.ToInt32(ddlStore.SelectedValue), Convert.ToInt32(ddlproperty.SelectedValue));

                        if (Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["CheckValue"]) == "1")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('This store is already closed.');", true);
                            return;
                        }

                        //rst = _objDataDetail.InsertMonthlyClosingRecord(Convert.ToInt32(ddlStore.SelectedValue), UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID));
                        rst = _objDataDetail.UpdateStoreCount(Convert.ToInt32(ddlStore.SelectedValue), UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID));
                        if ((bool)rst.IsSuccessful)
                        {
                            //rst = _objDataDetail.InsertCLosingBalanceintoTable(Convert.ToInt32(ddlStore.SelectedValue), UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID), chkClose.Checked);
                            //if ((bool)rst.IsSuccessful)
                            //{
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Background process is running you will receive an email.'); window.location.href=\'/Inventory/Transaction/InventoryMonthlyClosing.aspx\'", true);
                            return;
                            //}                           
                        }
                        else
                        {
                            lblError.Text = rst.Message.ToString();
                            return;
                        }
                        //else
                        //{
                        //    lblError.Text = rst.Message.ToString();          
                        //    return;
                        //}
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        if (txtClosingDate.Text == "")
        {
            lblError.Text = "Closing date is required.";
            return;
        }
        Result rst = _objDataDetail.ClosingGrid(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue));

        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            gvmonthlyClosing.Visible = true;
            gvmonthlyClosing.DataSource = rst.ResultSet.Tables[0];
            gvmonthlyClosing.DataBind();
            lblError.Text = "";
        }
    }

    //protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        Result rst;



    //         rst = _objDataDetail.ClosingGridExcel(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59"), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue));

    //        if ((bool)rst.IsSuccessful)
    //        {
    //            if (rst.ResultSet.Tables[0].Rows.Count > 0)
    //            {

    //                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PendingTransaction.xls");
    //                lblError.Text = string.Empty;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        this.lblError.Text = ex.Message.ToString();
    //        this.lblError.Visible = true;
    //        return;
    //    }
    //}

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {

        string sDate;

        if ((this.txtClosingDate.Text.Trim() != String.Empty))
        {
            try
            {
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        else
        {
            sDate = string.Empty;
        }

        Result rst = _objDataDetail.ClosingGridExcel(sDate, Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue));

        if ((bool)rst.IsSuccessful)
        {

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "Pending_Receipt_Issuance.xls");
            }
        }

    }

    protected void btnUpdateDateTime_Click(object sender, EventArgs e)
    {
        try
        {
            Result rstUpdateDateTime = _objDataDetail.UpdateDateTime(Convert.ToString(UtilityMethods.GetMDYFormat(this.txtClosingDate.Text + " 23:59")), Convert.ToInt32(ddlproperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID));
            if ((bool)rstUpdateDateTime.IsSuccessful)
            {
                lblError.Text = "The date & time has been updated successfully.";
                btnSave.Visible = true;
                btnUpdateDateTime.Visible = false;
                ddlproperty.Enabled = false;
                txtClosingDate.Enabled = false;
                ddlStore.Enabled = false;
                imgClosingDate.Visible = false;
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message.ToString();
        }
    }

    #endregion

}
