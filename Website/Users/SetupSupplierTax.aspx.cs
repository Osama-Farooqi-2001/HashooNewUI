using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using SecurityCS.BAL;
using Modules.Common;
using System.Data;
using System.Web.Services;
using System.Globalization;
using System.Data.SqlClient;
using System.IO;

public partial class TaskList : System.Web.UI.Page
{
    private SupplierTaxBO STBO;
    private LoginBusinessObject userBO;
    int ListID = 263;

    protected void Page_Load(object sender, EventArgs e)
    {
        STBO = new SupplierTaxBO();
        userBO = new LoginBusinessObject();
        if (!IsPostBack)
        {
            Result rst = userBO.GetUserRightByForm(User.Identity.Name, ListID);
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    UserRights = rst.ResultSet.Tables[0];
                    if (UserRights != null)
                    {
                        if (!UtilityMethods.IsRightAllowed(UserRights, ListID, "CanView"))
                        {
                            Response.Redirect("../default.aspx");
                        }
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }
            LoadStartupData();
            GetTaskListData();
        }
    }
    private void LoadStartupData()
    {
        Result rst = new Result();
        rst = STBO.GetStartUpData();

        if ((bool)rst.IsSuccessful)
        {

            ddlRegistrationStatusID.DataSource = rst.ResultSet.Tables[0];
            ddlRegistrationStatusID.DataTextField = "Registration_Status_Name";
            ddlRegistrationStatusID.DataValueField = "Registration_Status_ID";
            ddlRegistrationStatusID.DataBind();
            ddlRegistrationStatusID.Items.Insert(0, new ListItem("--Select--", ""));

            ddlVendorCategoryID.DataSource = rst.ResultSet.Tables[1];
            ddlVendorCategoryID.DataTextField = "Vendor_Category_Name";
            ddlVendorCategoryID.DataValueField = "Vendor_Category_ID";
            ddlVendorCategoryID.DataBind();
            ddlVendorCategoryID.Items.Insert(0, new ListItem("--Select--", ""));

            ddlVendorType.DataSource = rst.ResultSet.Tables[2];
            ddlVendorType.DataTextField = "Vendor_Type_Name";
            ddlVendorType.DataValueField = "Vendor_Type_ID";
            ddlVendorType.DataBind();
            ddlVendorType.Items.Insert(0, new ListItem("--Select--", ""));

        }
    }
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
    private void GetTaskListData()
    {
        Result rst = STBO.GetALLData();
            
        //DataSet ds = rst.ResultSet;
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                gvTask.DataSource = rst.ResultSet.Tables[0];
                gvTask.DataBind();
                //gvTask.Columns[0].Visible = false;
                //gvTask.Columns[1].Visible = false;
                //gvTask.Columns[3].Visible = false;
                //gvTask.Columns[5].Visible = false;
                LblError.Text = "";
            }
            else
            {
                gvTask.EmptyDataText = "Data Not Found!";
                gvTask.DataSource = null;
                gvTask.DataBind();
            }
        }
        else
        {
            LblError.Visible = true;
            LblError.Text = rst.Message.ToString();
        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //Page.Validate();
        if (btnSave.Text == "Save") 
        {
            Result rst;
            rst = STBO.InsertMasterRecord(
                Convert.ToInt32(ddlRegistrationStatusID.SelectedValue),
                Convert.ToInt32(ddlVendorType.SelectedValue),
                Convert.ToInt32(ddlVendorCategoryID.SelectedValue),
                Convert.ToDecimal(txtSalesTaxPercentage.Text),
                Convert.ToDecimal(txtSalesTaxWHPercentage.Text),
                Convert.ToDecimal(txtIncomeTaxWHPercentage.Text),
                Convert.ToInt32(AppUtility.GetEmployeeID),
                DateTime.Now
                );

            if ((bool)rst.IsSuccessful)
            {
                GetTaskListData();
                ClearData();
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
                return;
            }
        }
        if (btnSave.Text == "Update")
        {
            Result rst;
            rst = STBO.UpdateMasterRecord(
                Convert.ToInt32(ViewState["Tax_ID"]),
                Convert.ToInt32(ddlRegistrationStatusID.SelectedValue),
                Convert.ToInt32(ddlVendorType.SelectedValue),
                Convert.ToInt32(ddlVendorCategoryID.SelectedValue),
                Convert.ToDecimal(txtSalesTaxPercentage.Text),
                Convert.ToDecimal(txtSalesTaxWHPercentage.Text),
                Convert.ToDecimal(txtIncomeTaxWHPercentage.Text),
                Convert.ToInt32(AppUtility.GetEmployeeID),
                DateTime.Now
                );

            if ((bool)rst.IsSuccessful)
            {
                btnSave.Text = "Save";
                GetTaskListData();
                ClearData();
            }
            else
            {
                this.LblError.Visible = true;
                this.LblError.Text = rst.Message.ToString();
                return;
            }
        }
        
    }
    protected void gvTask_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            int row = int.Parse(e.CommandArgument.ToString());
            ViewState["Tax_ID"] = gvTask.Rows[row].Cells[1].Text.Trim();
            ddlRegistrationStatusID.SelectedValue = gvTask.Rows[row].Cells[2].Text.Trim();
            ddlVendorCategoryID.SelectedValue = gvTask.Rows[row].Cells[4].Text.Trim();
            ddlVendorType.SelectedValue = gvTask.Rows[row].Cells[6].Text.Trim() ;
            txtSalesTaxPercentage.Text = gvTask.Rows[row].Cells[8].Text.Trim();
            txtSalesTaxWHPercentage.Text = gvTask.Rows[row].Cells[9].Text.Trim();
            txtIncomeTaxWHPercentage.Text= gvTask.Rows[row].Cells[10].Text.Trim();
            btnSave.Text = "Update";
        }
    }
    private void ClearData()
    {
        txtIncomeTaxWHPercentage.Text = string.Empty;
        txtSalesTaxPercentage.Text = string.Empty;
        txtSalesTaxWHPercentage.Text = string.Empty;
        ddlRegistrationStatusID.SelectedValue = "";
        ddlVendorCategoryID.SelectedValue = "";
        ddlVendorType.SelectedValue = "";
        gvTask.SelectedIndex = -1;
        btnSave.Text = "Save";
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearData();
    }
}