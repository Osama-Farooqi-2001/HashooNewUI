using Financial_Integration.BAL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using System.IO;
using System.Configuration;
using System.Data.SqlClient;


public partial class FinancialIntegration_SetupPurchConsumJVPosting : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 382;

    private FinancialIntBAL objFIB;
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

    private void LoadStartUpData()
    {
        Result rst = objFIB.GetStartupData(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));

        if ((bool)rst.IsSuccessful == true)
        {
            lblCompanyID.Text = rst.ResultSet.Tables[0].Rows[0][0].ToString();
            lblCompany.Text = rst.ResultSet.Tables[0].Rows[0][1].ToString();

            txtproperty.Text = rst.ResultSet.Tables[1].Rows[0][1].ToString();
            txtpropertyid.Text = rst.ResultSet.Tables[1].Rows[0][0].ToString();

            ddlSupplier.DataSource = rst.ResultSet.Tables[4];
            ddlSupplier.DataTextField = "Supplier_Name";
            ddlSupplier.DataValueField = "Supplier_ID";
            ddlSupplier.DataBind();
            this.ddlSupplier.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select --", "-1"));
            this.ddlSupplier.SelectedIndex = -1;

            //if (rst.ResultSet.Tables[6].Rows.Count > 0)
            //{
            //    lblError.Text = "Note: Receipts are pending at Cost Controller for approval.";
            //}
        }
        else
        {
            lblError.Text = rst.Message.ToString();
        }
    }

    private void fillGVList()
    {
        try
        {

            Result rst = new Result();

            string sDate, eDate = string.Empty;

            //if ((this.txtFromDate.Text.Trim() != String.Empty))
            //{
            //    try
            //    {
            //        //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
            //        sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            //    }
            //    catch (Exception ex)
            //    {
            //        this.lblError.Text = "Invalid From Date format.";
            //        this.lblError.Visible = true;
            //        return;
            //    }
            //}
            //else
            //{
            //    sDate = string.Empty;
            //}
            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.lblError.Text = "Invalid To Date format.";
                    this.lblError.Visible = true;
                    return;
                }

            }
            else
            {
                eDate = string.Empty;
            }
            Result rst1 = objFIB.GetReceiptConsumtionchcking(User.Identity.Name, DateTime.Now, Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)));

            if (rst1.ResultSet.Tables[0].Rows.Count > 0)
            {
                lblError.Text = "Note: Receipts/Issuances are pending.";
                btnPostedinGL.Visible = false;
                btnUnpostinGL.Visible = false;
                return;
            }

            rst = objFIB.GetGridPurchaseConsumtionPostingRootData(Convert.ToInt32(txtpropertyid.Text), "", eDate, Convert.ToInt32(ddlSupplier.SelectedValue));

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                btnPostedinGL.Visible = true;
                btnUnpostinGL.Visible = true;
                GvJVPosting.DataSource = rst.ResultSet.Tables[0];
                GvJVPosting.DataBind();
                lblError.Text = string.Empty;
                btnPostedinGL.Visible = true;
                btnUnpostinGL.Visible = true;
            }
            else
            {
                btnPostedinGL.Visible = false;
                btnUnpostinGL.Visible = false;
                GvJVPosting.DataSource = rst.ResultSet.Tables[0];
                GvJVPosting.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }

    }
    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objFIB = new FinancialIntBAL();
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
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanEdit") == false)
                                {
                                    //btnSubmit.Visible = false;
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

    protected void btnView_Click(object sender, EventArgs e)
    {
        btnPostedinGL.Visible = true;
        btnUnpostinGL.Visible = true;
        txtTransactionid.Text = "";
        fillGVList();
    }
    protected void btnPostedinGL_Click(object sender, EventArgs e)
    {
        btnPostedinGL.Visible = false;
        Result CheckCOACodes = objFIB.CheckCOACodes(txtTransactionid.Text);
        if (CheckCOACodes.ResultSet.Tables[0].Rows.Count > 0 && CheckCOACodes.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Supplier COA Codes are missing: " + (CheckCOACodes.ResultSet.Tables[0].Rows[0][0].ToString() + (" Hence JVs cannot be posted. Please enter Supplier COA Code and try again.\'); window.location.href=\'../FinancialIntegration/SetupPurchConsumJVPosting.aspx\'"))), true);
            return;
        }

        if (CheckCOACodes.ResultSet.Tables[1].Rows.Count > 0 && CheckCOACodes.ResultSet.Tables[1].Rows[0][0].ToString() != string.Empty)
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Department COA Codes are missing: " + (CheckCOACodes.ResultSet.Tables[1].Rows[0][0].ToString() + (" Hence JVs cannot be posted. Please enter Department COA Code and try again.\'); window.location.href=\'../FinancialIntegration/SetupPurchConsumJVPosting.aspx\'"))), true);
            return;
        }
        int Count = 1;
        foreach (GridViewRow row in GvJVPosting.Rows)
        {
            if (row.RowType == DataControlRowType.DataRow)
            {
                CheckBox chkrow = (row.Cells[0].FindControl("chk") as CheckBox);
                if (chkrow.Checked)
                {
                    Count = +1;

                }
            }
        }

        if (Count > 0)
        {
            Result rst = objFIB.GetGridPostingPurchaseConsumptionRootExcelData(Convert.ToInt32(AppUtility.GetEmployeeID), txtTransactionid.Text);  // Ye data dai rai hai

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    CreateCSVFile(rst.ResultSet.Tables[0], rst.ResultSet.Tables[1], rst.ResultSet.Tables[2]);
                    lblError.Text = string.Empty;
                }
            }
            else
            {
                this.lblError.Visible = true;
                this.lblError.Text = rst.Message.ToString();
            }
        }
        else
        {
            lblError.Text = "Please select a transaction.";
        }
    }

    protected void btnUnpostinGL_Click(object sender, EventArgs e)
    {
        btnUnpostinGL.Visible = false;
        Result rst = objFIB.UnpostData(Convert.ToInt32(AppUtility.GetEmployeeID), txtTransactionid.Text);
        fillGVList();
        lblError.Text = "The selected transactions have been marked un-posted.";
    }


    //}
    protected void CreateCSVFile(DataTable rst1, DataTable rst2, DataTable rst3)
    {

        string csv = string.Empty;
        DataTable DFF = new DataTable();
        DataTable DFF1 = new DataTable();
        Result rst = objFIB.GetGridPostingPurchaseConsumptionRootExcelData(Convert.ToInt32(AppUtility.GetEmployeeID), txtTransactionid.Text);  // Ye data dai rai hai
        DFF = rst1;
        DFF1 = rst2;

        foreach (DataRow row in DFF1.Rows)
        {
            foreach (DataColumn column in DFF.Columns)
            {
                //Add the Data rows.
                csv += row[column.ColumnName].ToString().Replace(",", ";") + ',';
            }

            //Add new line.
            csv += "\r\n";
        }


        foreach (DataColumn column in DFF.Columns)
        {
            //Add the Header row for CSV file.
            csv += column.ColumnName + ',';
        }

        //Add new line.
        csv += "\r\n";

        foreach (DataRow row in DFF.Rows)
        {
            foreach (DataColumn column in DFF.Columns)
            {
                //Add the Data rows.
                csv += row[column.ColumnName].ToString().Replace(",", ";") + ',';
            }

            //Add new line.
            csv += "\r\n";
        }
        string eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString("yyyy-MM-dd");

        //Download the CSV file.
        Response.Clear();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", "attachment;filename=" + rst3.Rows[0]["Prefix"] + "_P2P_IDS_JV_" + eDate + ".csv");
        Response.Charset = "";
        Response.ContentType = "application/text";
        Response.Output.Write(csv);
        Response.Flush();
        Response.End();

    }


    #endregion
}