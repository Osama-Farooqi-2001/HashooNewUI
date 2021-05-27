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






public partial class RFQ_Reports_RFQItemReport : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 376;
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
    private void LoadStartUpData()
    {
    Result rst = RFQBO.GetRFQItemReportStartupData();


    //    Result rst = RFQBO.GetRFQIDList();

       Session["Items"] = rst.ResultSet.Tables[0];


    }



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
 //           int indx = 0;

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
            string RFQID = "";
            string item = "";
            string question = "";
            if (txtRFQID.Text == "")
            {
                
                RFQID = "-1";
               
            
            }

            else
            {

                RFQID = txtRFQID.Text;
            }
            if (txtQuestion.Text == "")
            {

                question = "-1";


            }

            else
            {

                question = txtQuestion.Text;
            }
            if (txtitem.Text == "")
            {

                item = "-1";


            }

            else
            {

                item = txtitem.Text;
            }

            Result rst = RFQBO.GetDataRFQItemReport(Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                                           pageSize, item, question, RFQID);
           
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    btnFirst.Visible = true;
                    btnPrevious.Visible = true;
                    btnNext.Visible = true;
                    btnLast.Visible = true;
                    lblCurrentPage.Visible = true;
                    lbltotalPages.Visible = true;
                    lblPageText1.Visible = true;
                    lblPageText2.Visible = true;

                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["TotalCount"];
                    }
                    else
                    {
                        ViewState["TotalRows"] = 0;
                    }

                    //rst.ResultSet.Tables[1].Rows.Clear();

                    if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                    {
                        ViewState["currentPageNumber"] = 1;
                    }
                    setPages();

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
    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(double.Parse(ViewState["TotalRows"].ToString())).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (ViewState["currentPageNumber"].ToString() == "1")
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 1)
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
            LblError.Text = ex.Message.ToString();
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
            LoadStartUpData();
        }


      

    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {

            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;
                break;

            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] - pageSize;
                break;

            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] + pageSize;
                break;

            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        
            this.fillGVList();
      
       
      
    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        GridViewExportUtil.Export("RFQItemReport.xls", this.gvReport);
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
            dv.RowFilter = "Item_Description like  '%" + prefixText + "%' ";
            dv.Sort = "Item_Description Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_Description"].ToString(), dvr["Item_Description"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion



}
