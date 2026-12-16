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
using System.IO;






public partial class RFQ_Reports_RFQActivityLogReport : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 374;
    private RFQBO RFQBO;
    private int pageSize = 30;
  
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
    //private void LoadStartUpData()
    //{
    //    // Result rst = CBO.GetStartUpStockDetailsReportData(User.Identity.Name);


    //    Result rst = RFQBO.GetRFQIDList();

    //    Session["RFQCODE"] = rst.ResultSet.Tables[0];


    //}



 //   [System.Web.Script.Services.ScriptMethod()]
 //   [System.Web.Services.WebMethod]
 ////   public static string[] GetRFQList(string prefixText, int count)
 //   {

 //       DataTable dt = null;
 //       DataView dv = null;
 //       List<string> suggestions = new List<string>();
 //       dt = (DataTable)HttpContext.Current.Session["RFQCODE"];

 //       if ((dt != null))
 //       {
 //           dv = dt.Copy().DefaultView;

 //           dv.RowFilter = ("RFQ_Code like  '%" + (prefixText + ("%' OR RFQ_Code Like '%" + (prefixText + "%'"))));
 //           dv.Sort = "RFQ_Code Asc";
 //           string c = prefixText;
 //           double Num = 0;
 //           bool isNum = double.TryParse(c, out Num);
 //             int indx = 0;

 //           foreach (DataRowView dvr in dv)
 //           {
 //               if (indx <= count)
 //               {
 //                   suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["RFQ_Code"].ToString() + " | " + dvr["RFQ_ID"].ToString(), dvr["RFQ_ID"].ToString()));
 //                   indx += 1;
 //               }

 //           } 
 //       }
 //       return suggestions.ToArray();
 //   }
    private void fillGVList()
    {
        try
        {






            Result rst = RFQBO.GetDataActivitylogReport(txtRFQID.Text);
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {


                    //rst.ResultSet.Tables[1].Rows.Clear();


                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    this.LblError.Text = "";
                }
                else
                {
                    this.LblError.Text = "Data Not Found";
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

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
            }

        }


      

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (txtRFQID.Text != "")
        {
            this.fillGVList();
        }
        else
        {
            LblError.Text = "Please Type RFQ ID.";
            return;
        }
      
    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        GridViewExportUtil.Export("RFQActivityLogReport.xls", this.gvReport);
    }

    #endregion



}
