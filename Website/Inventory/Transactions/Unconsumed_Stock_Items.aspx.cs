using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Data;
using Modules.Common;
using Inventory.InventoryBOL;
using Security.SecurityBOL;
using System.Web.Services;
using System.Collections;
using InventoryData.BLL;


public partial class Inventory_Transactions_Unconsumed_Stock_Items : System.Web.UI.Page
{
    #region Declartion
    DepartmentInventoryStockBO objStock;
    SqlConnection _myCnn;
    DataSet _myDs;
    int UnconsumedStockItems = 341;
    int Sent_To = 0;
    bool blnLogin = false;
    Double GrandTotal = 0;
    #endregion

    #region Procedure

    public void LoadStartupData()
    {
        Result rst = objStock.GetStartUpData(User.Identity.Name);
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            if ((rst.ResultSet.Tables.Count > 0))
            {
                ddlDepartment.DataSource = rst.ResultSet.Tables[0];
                ddlDepartment.DataTextField = "Dept_Name";
                ddlDepartment.DataValueField = "Dept_ID";
                ddlDepartment.DataBind();
                ddlDepartment.Items.Insert(0, new ListItem("--Select--", "-1"));

                ddlItemGroup.DataSource = rst.ResultSet.Tables[1];
                ddlItemGroup.DataTextField = "Name";
                ddlItemGroup.DataValueField = "id";
                ddlItemGroup.DataBind();
                ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));

                lblProperty_ID.Text = rst.ResultSet.Tables[2].Rows[0][0].ToString();
                lblProperty.Text = rst.ResultSet.Tables[2].Rows[0][1].ToString();
            }
        }
    }
    private void setInputEnabled(bool _value)
    {
        this.gvItemDetail.ShowFooter = _value;
        this.gvItemDetail.Enabled = _value;
        this.chkClosed.Enabled = _value;
        this.txtReceivingDate.Enabled = _value;
        this.ddlDepartment.Enabled = _value;
        this.ddlItemGroup.Enabled = _value;
        this.imgReceivingDate.Visible = _value;
        this.btnView.Visible = _value;
        this.btnAddItems.Visible = _value;
        this.txtComments.Enabled = _value;
        this.txtReceivingDate.Enabled = _value;
        this.imgReceivingDate.Visible = _value;
    }
    private void fillGVStockDetailItem(DataTable _dt)
    {
        this.gvItemDetail.Visible = true;

        if ((_dt.Rows.Count == 0))
        {
            gvItemDetail.DataSource = null;
            gvItemDetail.DataBind();
        }
        else
        {
            gvItemDetail.DataSource = _dt;
            gvItemDetail.DataBind();
            btnAddItems.Visible = true;
        }
    }
    private void fillData()
    {
        Result rst = new Result();
        try
        {
            rst = objStock.GetDepartmentStockFillData(Convert.ToInt32(ViewState["QueryString"].ToString()));
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                txtTransactionID.Text = rst.ResultSet.Tables[0].Rows[0]["Stock_ID"].ToString();
                LoadStartupData();
                lblProperty_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Property_ID"].ToString();
                ddlDepartment.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Department_ID"].ToString();
                txtReceivingDate.Text = rst.ResultSet.Tables[0].Rows[0]["Stock_Date"].ToString();
                Sent_To = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Prepared_By_ID"]);
                chkClosed.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Closed"]);
                txtComments.Text = rst.ResultSet.Tables[0].Rows[0]["Comments"].ToString();
                ViewState["RecFound"] = "1";
                txtTransactionID.ReadOnly = true;

                if (Sent_To == Convert.ToInt32(AppUtility.GetEmployeeID))
                {
                    Result rstDetail = objStock.InsertDepartmentStockFillDetailTempData(Convert.ToInt32(txtTransactionID.Text), Session.SessionID.ToString(), this.chkClosed.Checked);
                    setInputEnabled(true);
                    Result rstGetData = objStock.GetDepartmentStockFillData(Convert.ToInt32(ViewState["QueryString"].ToString()));
                    if (this.chkClosed.Checked == false)
                    {
                        if (rstGetData.ResultSet.Tables[1].Rows.Count > 0)
                        {
                            fillGVStockDetailItem(rstGetData.ResultSet.Tables[1]);
                            setInputEnabled(true);
                            ddlDepartment.Enabled = false;
                            txtReceivingDate.Enabled = false;
                            imgReceivingDate.Visible = false;
                        }
                    }
                }
                else
                {
                    setInputEnabled(false);
                }

                if (this.chkClosed.Checked == true)
                {
                    if (rst.ResultSet.Tables[1].Rows.Count > 0)
                    {
                        fillGVStockDetailItem(rst.ResultSet.Tables[1]);
                        setInputEnabled(false);
                    }                    
                }
            }
            else
            {
                Alert.Show("The record does not exist!");
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        //DataTable _myTable = null;
        try
        {
            ViewState["QueryString"] = Convert.ToString(Request.QueryString["STID"]);
            objStock = new DepartmentInventoryStockBO();
            _myCnn = new SqlConnection(Connections.INVENTORY);
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;

                if ((Session["InventoryUserRights"] == null))
                {
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
                            //_myTable = ((DataTable)(Session["InventoryUserRights"]));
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
                    //_myTable = ((DataTable)(Session["InventoryUserRights"]));
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You are not allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../default.aspx\'</Script>");
                    return;
                }

                setInputEnabled(false);
                if (ViewState["QueryString"] == "" || ViewState["QueryString"] == null && Request.QueryString["OperationMode"] == "Add")
                {
                    ViewState["RecFound"] = "0";
                    if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], UnconsumedStockItems, "CanPrepare"))
                    {
                        LoadStartupData();
                        setInputEnabled(true);
                    }
                }

                else if (ViewState["QueryString"].ToString() != "" || ViewState["QueryString"] != null && Request.QueryString["OperationMode"] == "Edit")
                {
                    txtTransactionID.ReadOnly = true;
                    txtTransactionID.Visible = false;
                    if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], UnconsumedStockItems))
                    {
                        DataRow[] rows;
                        rows = ((DataTable)(Session["InventoryUserRights"])).Select(("Form_ID=" + UnconsumedStockItems.ToString()));
                        fillData();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void ddlItemGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            this.btnAddItems.Visible = false;
            this.gvItemDetail.DataSource = null;
            this.gvItemDetail.DataBind();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.Message.ToString();
        }
    }
    protected void btnAddItems_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow gvr in gvItemDetail.Rows)
        {
            Label lblSNo = ((Label)(gvItemDetail.FooterRow.FindControl("lblSNo")));
            Label lblItemID = ((Label)(gvr.FindControl("lblItemID")));
            Label lblItemName = ((Label)(gvr.FindControl("lblItemName")));
            Label lblOpeningBalance = ((Label)(gvr.FindControl("lblOpeningBalance")));
            Label lblIssuedQuantity = ((Label)(gvr.FindControl("lblIssuedQuantity")));
            TextBox txtUnconsumedQuantity = ((TextBox)(gvr.FindControl("txtUnconsumedQuantity")));
            Label lblUnitPrice = ((Label)(gvr.FindControl("lblUnitPrice")));
            Label lblTotalPrice = ((Label)(gvr.FindControl("lblTotalPrice")));

            string Session_ID = Session.SessionID.ToString();
            int Trans_ID;
            if (txtTransactionID.Text == string.Empty)
            {
                Trans_ID = 0;
            }
            else
            {
                Trans_ID = Convert.ToInt32(txtTransactionID.Text.Trim());
            }

            if (Convert.ToDecimal(txtUnconsumedQuantity.Text) > Convert.ToDecimal(lblOpeningBalance.Text) + Convert.ToDecimal(lblIssuedQuantity.Text))
            {
                lblerror.Text = "Unconsumed quantity of item " + lblItemName.Text + " cannot be greater than Opening Balance + Issued Quantity.";
                btnSave.Visible = false;
                return;
            }

            decimal Sum = (Convert.ToDecimal(txtUnconsumedQuantity.Text) * Convert.ToDecimal(lblUnitPrice.Text));
            lblTotalPrice.Text = Sum.ToString("0.00");

            Result rstAddItems = objStock.GetDepartmentUnstockAddItems(Convert.ToDouble(lblIssuedQuantity.Text), Convert.ToDouble(lblOpeningBalance.Text), lblItemID.Text, Convert.ToDouble(txtUnconsumedQuantity.Text), Convert.ToDouble(lblUnitPrice.Text), Session_ID.ToString(), Convert.ToDouble(lblTotalPrice.Text), Trans_ID);
            lblerror.Text = string.Empty;
            btnSave.Visible = true;
        }
    }
    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        string[] _MRDate;
        Result rst;

        try
        {
            if (ddlDepartment.SelectedValue == "-1")
            {
                lblerror.Text = "Department is required.";
                return;
            }

            if (txtReceivingDate.Text == String.Empty)
            {
                lblerror.Text = "Please select Balance Date.";
                return;
            }

            Page.Validate("Save");
            if ((Page.IsValid == true))
            {
                _MRDate = txtReceivingDate.Text.Split('/');
                _MRDate[0] = (_MRDate[2] + ("-" + (_MRDate[1] + ("-" + _MRDate[0]))));

                if ((ViewState["RecFound"].ToString() == "0") && Request.QueryString["OperationMode"] == "Add")
                {

                    rst = objStock.InsertMasterRecord(Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToDateTime(_MRDate[0]), Convert.ToInt32(lblProperty_ID.Text), Convert.ToBoolean(chkClosed.Checked), Convert.ToInt32(AppUtility.GetEmployeeID), Session.SessionID.ToString(), txtComments.Text.Trim());
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been saved successfully.\'); window.location.href='Department_Stock_Items_List.aspx'"), true);
                    }
                    else
                    {
                        lblerror.Text = rst.Message.ToString();
                    }
                }

                if ((ViewState["RecFound"].ToString() == "1") && Request.QueryString["OperationMode"] == "Edit")
                {
                    rst = objStock.UpdateMasterRecord(Convert.ToInt32(this.txtTransactionID.Text), Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToDateTime(_MRDate[0]), Convert.ToInt32(lblProperty_ID.Text), Convert.ToBoolean(chkClosed.Checked), Convert.ToInt32(AppUtility.GetEmployeeID), txtComments.Text.Trim(), Session.SessionID.ToString());
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The record has been updated successfully.\'); window.location.href='Department_Stock_Items_List.aspx'"), true);
                    }
                    else
                    {
                        lblerror.Text = rst.Message.ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
            _myCnn.Close();
            _myCnn.Dispose();
        }
    }
    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.btnAddItems.Visible = false;
        this.gvItemDetail.DataSource = null;
        this.gvItemDetail.DataBind();
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        try
        {
            int Transaction_ID;
            if (txtReceivingDate.Text == String.Empty)
            {
                lblerror.Text = "Please select Balance Date.";
                return;
            }

            if (ddlDepartment.SelectedValue == "-1")
            {
                lblerror.Text = "Please select Department.";
                return;
            }

            if (ddlItemGroup.SelectedValue == "-1")
            {
                lblerror.Text = "Please select Item Group.";
                return;
            }

            string[] _BalanceDate = txtReceivingDate.Text.Split('/');
            _BalanceDate[0] = (_BalanceDate[2] + ("-" + (_BalanceDate[1] + ("-" + _BalanceDate[0]))));

            if (txtTransactionID.Text == string.Empty)
            {
                Transaction_ID = 0;
            }
            else
            {
                Transaction_ID = Convert.ToInt32(txtTransactionID.Text.Trim());
            }

            Result rstDetail = objStock.GetDetailData(Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue), Convert.ToDateTime(_BalanceDate[0]), Convert.ToInt32(lblProperty_ID.Text), Transaction_ID, Session.SessionID.ToString());
            if ((rstDetail.ResultSet.Tables[0].Rows.Count > 0))
            {                
                fillGVStockDetailItem(rstDetail.ResultSet.Tables[0]);
            }
            lblerror.Text = string.Empty;
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.Message.ToString();
        }
    }

    #endregion


    protected void gvItemDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // GrandTotal = GrandTotal + Convert.ToInt32(e.Row.Cells[9].Text);
            Label salary = (Label)e.Row.FindControl("lblTotalPrice");
            GrandTotal = GrandTotal + Convert.ToDouble(salary.Text);
            txtGrandTotal.Text = Math.Round(GrandTotal, 2).ToString();
        }

    }
}