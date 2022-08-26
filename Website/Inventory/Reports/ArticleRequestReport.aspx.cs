using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using InventoryData.BLL;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Security;
using System.Text.RegularExpressions;

public partial class ArticleRequestReport : System.Web.UI.Page
{
    #region Declaration

    private ArticleOpeningBO AOBO;
    int ArticleListFormID = 337;
    int pageSize;
    #endregion

    #region Procedures

    private int CalculateTotalPages(double totalrows)
    {
        return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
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
            lblerror.Text = ex.ToString();
        }

    }

    private void fillGridView1()
    {
        try
        {
            string FromDate = null, ToDate = null, TransactionID;
            Result rst;

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    FromDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid From Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                FromDate = string.Empty;
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    ToDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid To Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                ToDate = string.Empty;
            }

            TransactionID = !string.IsNullOrEmpty(txtArticleRequestID.Text) ? txtArticleRequestID.Text : "-1";

            rst = AOBO.GetArticleOpeningReportList(ddlProperty.SelectedValue, TransactionID, "-1", User.Identity.Name, FromDate, ToDate, ddlOverGroup.SelectedValue, Convert.ToInt32(ViewState["startRowIndex"]), ddlStatus.SelectedValue, ddlLastApproved.SelectedValue, ddlPendingAction.SelectedValue);

            if ((rst.ResultSet.Tables[0].Rows.Count == 0))
            {
                gvArticleList.DataSource = rst.ResultSet.Tables[0];
                gvArticleList.DataBind();
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;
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
            gvArticleList.DataSource = rst.ResultSet.Tables[0];
            gvArticleList.DataBind();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {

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
        fillGridView1();
    }

    private void LoadStartUpData()
    {
        Result rst = AOBO.GetReportStartUpData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

        //---------Over Group----------
        ddlOverGroup.DataSource = rst.ResultSet.Tables[2];
        ddlOverGroup.DataValueField = "Category_ID";
        ddlOverGroup.DataTextField = "Category_Name";
        ddlOverGroup.DataBind();
        ddlOverGroup.Items.Insert(0, new ListItem("All", "-1"));
        //---------------------------

        ddlPendingAction.DataSource = rst.ResultSet.Tables[3];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

        int Property_ID = Convert.ToInt16(rst.ResultSet.Tables[1].Rows[0]["Branch_ID"]);
        ddlProperty.SelectedValue = Property_ID.ToString();
    }

    #endregion

    #region Events
    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
    }
    private void Page_Load(object sender, System.EventArgs e)
    {
        AOBO = new ArticleOpeningBO();
        var rst1 = new Result();
        try
        {
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["InventoryUserRights"] == null))
                {
                    // FROM MASTER SETUP
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name.ToString(), Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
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
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["InventoryUserRights"])), ArticleListFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], ArticleListFormID, "CanPrepare"))
                {
                }
                else
                {
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

                LoadStartUpData();
            }

        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }

    }
    protected void lbtnArticleOPTransactionID_Command(object sender, CommandEventArgs e)
    {
        var commandArg = e.CommandArgument.ToString().Split('&');
        Session["ArticleOPTransID"] = Convert.ToInt64((Regex.Match(commandArg[0], @"\d+").Value));
        Session["sentToArticleOPRouting"] = commandArg[1].Substring(7, commandArg[1].Length - 7);
        ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "click", "window.open('../Transactions/ArticleOpeningSetup.aspx?OperationMode=Edit' ,'_parent')", true);
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        fillGridView1();
    }
    protected void ibtnExport_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Result rst;
            string sDate, eDate, ArticleReqID, Item = string.Empty;
            
            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.lblerror.Text = "Invalid From Date format!";
                    this.lblerror.Visible = true;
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
                    this.lblerror.Text = "Invalid To Date format!";
                    this.lblerror.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            ArticleReqID = !string.IsNullOrEmpty(txtArticleRequestID.Text) ? txtArticleRequestID.Text : "-1";

            rst = AOBO.GetArticleOpeningReportExportList(ddlProperty.SelectedValue, ArticleReqID, "-1", User.Identity.Name, sDate, eDate, ddlOverGroup.SelectedValue, ddlStatus.SelectedValue, ddlLastApproved.SelectedValue);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    rst.ResultSet.Tables[0].Columns.Remove("System_Activity_ID");

                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ArticleRequestReport.xls");
                    lblerror.Text = string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.Message.ToString();
            this.lblerror.Visible = true;
            return;
        }
    }
    #endregion

}