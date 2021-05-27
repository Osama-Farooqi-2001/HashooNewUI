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


public partial class RFQ_Transaction_PendingRFQCS : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 369;
    private RFQBO RFQBO;
    private int pageSize = 20;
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
    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
    }
    private void ClearFields()
    {
        btnNext.Enabled = false;
        btnLast.Enabled = false;
        btnFirst.Enabled = false;
        btnPrevious.Enabled = false;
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
            lblError.Text = ex.Message.ToString();
        }
    }
    private void PendingRFQ(string username)
    {
        
        //My Last 10 Pending RFQ
        
            Result rst3 = this.RFQBO.Get_RFQ_PENDING_List( Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                                            pageSize,"Pending Your Action", username);
            Session["UserID"] = rst3.ResultSet.Tables[1];
            if (rst3.ResultSet.Tables[0] != null)
            {
                if (rst3.ResultSet.Tables[0].Rows.Count > 0)
                {
                    btnFirst.Visible = true;
                    btnPrevious.Visible = true;
                    btnNext.Visible = true;
                    btnLast.Visible = true;
                    lblCurrentPage.Visible = true;
                    lbltotalPages.Visible = true;
                    lblPageText1.Visible = true;
                    lblPageText2.Visible = true;

                    if (rst3.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        ViewState["TotalRows"] = rst3.ResultSet.Tables[0].Rows[0]["Count"];
                    }
                    else
                    {
                        ViewState["TotalRows"] = 0;
                    }
                    if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                    {
                        ViewState["currentPageNumber"] = 1;
                    }
                    setPages();
                    this.gvMyBucketRFQPendingTransactionsList.DataSource = rst3.ResultSet.Tables[0];
                    this.gvMyBucketRFQPendingTransactionsList.DataBind();

                }
                else
                {
                    this.gvMyBucketRFQPendingTransactionsList.DataSource = null;
                    this.gvMyBucketRFQPendingTransactionsList.DataBind();
                }
            }
            else
            {
                this.gvMyBucketRFQPendingTransactionsList.DataSource = null;
                this.gvMyBucketRFQPendingTransactionsList.DataBind();
            } 
    }

    #endregion
    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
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

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            PendingRFQ(User.Identity.Name);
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
        if (txtPendingAt.Text != "" && hdnPendingAt.Value != "")
        {

            this.PendingRFQ(txtPendingAt.Text);
        }
        else
        {

            this.PendingRFQ(User.Identity.Name);

        }

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        if (txtPendingAt.Text != "" && hdnPendingAt.Value != "")
        {

            PendingRFQ(txtPendingAt.Text);
        }
        else
        {

            PendingRFQ(User.Identity.Name);

        }

    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (txtPendingAt.Text != "" && hdnPendingAt.Value != "")
            {


                Result rst3 = this.RFQBO.Get_RFQ_PENDING_List_Excel("Pending Your Action", txtPendingAt.Text);
                if ((bool)rst3.IsSuccessful)
                {

                    if (rst3.ResultSet.Tables.Count > 0)
                    {
                        GridViewExportUtil.Export(rst3.ResultSet.Tables[0], "PendingRFQCS.xls");
                    }

                }
                else
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = rst3.Message.ToString();
                }
            }
            else
            {


                Result rst3 = this.RFQBO.Get_RFQ_PENDING_List_Excel("Pending Your Action", User.Identity.Name);
                if ((bool)rst3.IsSuccessful)
                {

                    if (rst3.ResultSet.Tables.Count > 0)
                    {
                        GridViewExportUtil.Export(rst3.ResultSet.Tables[0], "PendingRFQCS.xls");
                    }

                }
                else
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = rst3.Message.ToString();
                }

            }










        }
        catch (Exception ex)
        {

            ex.Message.ToString();
        }

    }
    protected void gvMyBucketRFQPendingTransactionsList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //int row = int.Parse(e.CommandArgument.ToString());
        string[] arg = new string[2];
        arg = e.CommandArgument.ToString().Split(';');
        Session["RFQ_ID"] = arg[0];
        Session["usersendto"] = arg[1];

        //GridViewRow rowss = gvMyBucketRFQPendingTransactionsList.Rows[row];
        //  Session["RFQ_ID"] = row;
        Session["usernamecs"] = User.Identity.Name;

        // Session["usersendto"]= rowss.Cells[8].Text;
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Reports/ComparativeStatement.aspx?OperationMode=Edit'", true);
    }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetUserList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["UserID"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "User_ID like  '%" + prefixText + "%' ";
            dv.Sort = "User_ID Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["User_ID"].ToString(), dvr["Employee_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
 
   
}