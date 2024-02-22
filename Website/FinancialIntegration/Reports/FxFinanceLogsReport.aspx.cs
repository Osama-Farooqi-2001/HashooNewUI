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
public partial class FinancialIntegration_Reports_FxFinanceLogsReport : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 404;
    private int pageSize = 0;
    private FinancialIntBAL objFIB;

    #endregion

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
        Result rst = objFIB.GetFxFinanceLogsStartupData(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));

        ddlproperty.DataSource = rst.ResultSet.Tables[1];
        ddlproperty.DataValueField = "Branch_ID";
        ddlproperty.DataTextField = "Branch_Name";
        ddlproperty.DataBind();
        ddlproperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
        //setting current month dates
        txtFromDate.Text = rst.ResultSet.Tables[2].Rows[0]["From_Date"].ToString();
        txtToDate.Text = rst.ResultSet.Tables[2].Rows[0]["To_Date"].ToString();
    }
    private void fillGVList()
    {
        try
        {

            string sDate, eDate;
            Session["startRowIndex"] = ViewState["startRowIndex"];

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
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
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            Result rst = objFIB.GetFxFinanceLogsReportData(Convert.ToInt32(ddlproperty.SelectedValue), sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), 0, Formid, Convert.ToInt32(ddlJvType.SelectedValue));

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
                        ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
                        pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);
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

                    this.gvReport.Visible = true;

                    //Changes Done By Zuhair, Paging Not Working Due To Session is not Binding With Any Datasource.
                    Session["gvReport"] = rst.ResultSet.Tables[0];

                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    this.LblError.Text = "";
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

                    if (int.Parse(lbltotalPages.Text) > 0)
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

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        objFIB = new FinancialIntBAL();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, Formid);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            LoadStartUpData();

        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;

        this.fillGVList();
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = (DataTable)Session["GVTransaction"];
        pageSize = int.Parse(_dtTemp.Rows[0]["PageSize"].ToString());
        switch (e.CommandName)
        {
            case "First":
                {
                    ViewState["currentPageNumber"] = 1;
                    ViewState["startRowIndex"] = 0;
                    break;
                }

            case "Previous":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;
                    break;
                }

            case "Next":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;
                    break;
                }

            case "Last":
                {
                    ViewState["startRowIndex"] = pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1);
                    ViewState["currentPageNumber"] = lbltotalPages.Text;
                    break;
                }
        }

        fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string sDate, eDate;
            ViewState["startRowIndex"] = (ViewState["startRowIndex"] == null) ? 0 : ViewState["startRowIndex"];
            Session["startRowIndex"] = ViewState["startRowIndex"];

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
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
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }

            Result rst = objFIB.GetFxFinanceLogsReportData(Convert.ToInt32(ddlproperty.SelectedValue), sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), 1, Formid, Convert.ToInt32(ddlJvType.SelectedValue));
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "FxFinanceLogsReport.xls");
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

}