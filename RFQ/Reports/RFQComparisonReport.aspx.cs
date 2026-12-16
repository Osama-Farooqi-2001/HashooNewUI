using Modules.Common;
using RFQ.BAL.Transaction;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RFQ_Reports_RFQComparisonReport : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 351;
    private RFQBO RFQBO;
    private int pageSize = 100;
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
    #region "Procedure"
    
    private void fillGVList()
    {
        string UserType = Session["UserType"].ToString();
        Result rst = new Result();


        if (UserType == "E")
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

            rst = RFQBO.GetRFQComparisonReportsData(
                                            
                                            
                                            txtRFQID.Text, txtRFQTitle.Text,
                                          sDate, eDate
                                           

                                            );
        }



        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {


                gvMyRFQListComparison.DataSource = rst.ResultSet.Tables[0];
                gvMyRFQListComparison.DataBind();

            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
 
    #endregion
    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        
        RFQBO = new RFQBO();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightsNew(User.Identity.Name);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"].ToString();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
            {
                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                {
                   

                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
            }
        
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

       
            fillGVList();
       

    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        GridViewExportUtil.Export("RFQComparisonReport.xls", this.gvMyRFQListComparison);
    }

    #endregion
}