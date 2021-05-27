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

public partial class FinancialIntegration_SetupPurchaseJVPosting : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 356;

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
            txtproperty.Text = rst.ResultSet.Tables[1].Rows[0][1].ToString();
            txtpropertyid.Text = rst.ResultSet.Tables[1].Rows[0][0].ToString();

            if (rst.ResultSet.Tables[6].Rows.Count > 0)
            {
                lblError.Text = "Note: Receipts are pending at Cost Controller for approval.";
            }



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
    

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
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
            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.lblError.Text = "Invalid To Date format!";
                    this.lblError.Visible = true;
                    return;
                }

            }
            else
            {
                eDate = string.Empty;
            }
            rst = objFIB.GetGridPostingRootData(Convert.ToInt32(txtpropertyid.Text), sDate, eDate);

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                GvJVPosting.DataSource = rst.ResultSet.Tables[0];
                GvJVPosting.DataBind();
            }
            else
            {
                btnPostedinGL.Visible = false;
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
        txtTransactionid.Text = "";
        fillGVList();
    }

    //protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    //{
    //    try
    //    {
    //        int Count = 0;
    //        foreach (GridViewRow row in GvJVPosting.Rows)
    //        {
    //            if (row.RowType == DataControlRowType.DataRow)
    //            {
    //                CheckBox chkRow = (row.Cells[0].FindControl("chk") as CheckBox);
    //                if (chkRow.Checked)
    //                {
    //                    Count = +1;

    //                }
    //            }
    //        }
    //        if (Count > 0)
    //        {
    //            Result rst = objFIB.GetGridPostingRootExcelData(Convert.ToInt32(AppUtility.GetEmployeeID), txtTransactionid.Text.Trim());

    //            if ((bool)rst.IsSuccessful)
    //            {
    //                if (rst.ResultSet.Tables.Count > 0)
    //                {
    //                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PurchaseJVPosting.xls");
    //                    //GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PurchaseJVPosting.xls");
    //                    GvJVPosting.DataSource = null;

    //                    GvJVPosting.DataBind();
    //                }
    //            }
    //            else
    //            {
    //                this.lblError.Visible = true;
    //                this.lblError.Text = rst.Message.ToString();
    //            }
    //        }
    //        else
    //        {
    //            lblError.Text = "Please Select at least One CheckBox ";
    //        }

    //    }
    //    catch (Exception)
    //    {

    //        throw;
    //    }

    //}

    protected void btnPostedinGL_Click(object sender, EventArgs e)
    {
        
            int Count = 0;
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
                Result rst = objFIB.GetGridPostingRootExcelData(Convert.ToInt32(AppUtility.GetEmployeeID), txtTransactionid.Text);

                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables.Count > 0)
                    {

                        //   Response.Redirect("SetupPurchaseJVPosting.aspx", false);
                        GridViewExportUtil.Export(rst.ResultSet.Tables[0], "Purchase_JV_Posting.xls");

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
                lblError.Text = "Please select Receipt. ";
            }

       
    }

    #endregion

}
