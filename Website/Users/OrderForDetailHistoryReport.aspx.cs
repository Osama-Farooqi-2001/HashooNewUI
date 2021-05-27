using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OrderForDetailHistoryReport : System.Web.UI.Page
{

    #region "Declaration"

    int SOListID = 307;
    private PRStatusReportBO ERBO;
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
        if (HttpContext.Current.Session["OrderForId"] != null && HttpContext.Current.Session["OrderForId"] != string.Empty)
        {
            string OrderForId = HttpContext.Current.Session["OrderForId"].ToString();
            Result rst = ERBO.GetOrderForReportStartUpData();
            HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];
            txtOrderFor.Text = OrderForId;
            HttpContext.Current.Session.Remove("OrderForId");
        }
        else
        {
            Result rst = ERBO.GetOrderForReportStartUpData();
            HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];
        }


    }
    private void fillGVList()
    {
        string sDate = null;
        string eDate = null;

        if (this.txtFromDate.Text.Trim() != string.Empty)
        {
            try
            {
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(txtFromDate.Text).ToString()).ToString();

            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;

            }
        }
        if (this.txtToDate.Text.Trim() != string.Empty)
        {
            try
            {
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text).ToString()).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }
        }

        Result rst = ERBO.GetOrderForHistoryReport(
        Convert.ToInt32(ViewState["startRowIndex"].ToString()),
        pageSize,
        sDate == null ? null : sDate,
        eDate == null ? null : eDate,
        txtOrderFor.Text
        );
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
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

            ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
            rst.ResultSet.Tables[1].Rows.Clear();

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            {
                ViewState["currentPageNumber"] = 1;
            }
            setPages();


            this.gvList.Visible = true;
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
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
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (Int32.Parse(lblCurrentPage.Text) == 0 | Int32.Parse(lbltotalPages.Text) == 0)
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
            LblError.Text = ex.ToString();
        }
    }

    #endregion

    #region events
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ERBO = new PRStatusReportBO();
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
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            LoadStartUpData();
            if (txtOrderFor.Text != null && txtOrderFor.Text != string.Empty)
            {
                this.fillGVList();
            }

        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        bool IsNumeric = Regex.IsMatch(txtOrderFor.Text, @"^[0-9]+$");
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        if (IsNumeric == false)
        {
            this.LblError.Text = "Order For Employee is invalid.";
            return;
        }
        this.fillGVList();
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
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;

                break;
            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();

    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        bool IsNumeric = Regex.IsMatch(txtOrderFor.Text, @"^[0-9]+$");
        string sDate = null;
        string eDate = null;

        if (this.txtFromDate.Text.Trim() != string.Empty)
        {
            try
            {
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(txtFromDate.Text).ToString()).ToString();

            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;

            }
        }
        if (this.txtToDate.Text.Trim() != string.Empty)
        {
            try
            {
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text).ToString()).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        DataTable dt = new DataTable();
        Result rst;
        if (IsNumeric == false)
        {
            this.LblError.Text = "Order For Employee is invalid.";
            return;
        }
        rst = ERBO.GetOrderForHistoryReportExcel(
        sDate == null ? null : sDate,
        eDate == null ? null : eDate,
        txtOrderFor.Text
        );
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            dt = rst.ResultSet.Tables[0];
            if (dt.Rows.Count == 0 && dt != null) return;
            // if (gvList.Rows.Count == 0) return;

            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.Charset = Encoding.UTF8.WebName;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "OrderForDetailHistoryReport.xls"));
            Response.AddHeader("Content-Type", "application/Excel");
            Response.ContentType = "application/vnd.xlsx";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    // instantiate a datagrid
                    DataGrid dg = new DataGrid();
                    dg.DataSource = dt;
                    dg.DataBind();
                    dg.RenderControl(htw);
                    Response.Write(sw.ToString());
                    dg.Dispose();
                    dt.Dispose();
                    Response.End();
                }
            }
            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }

    #endregion

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetOrderForEmployees(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Employees"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString(), dvr["Employee_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }
    #endregion
}