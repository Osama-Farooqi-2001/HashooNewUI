using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System.Data;
using System.IO;
using System.Text;

public partial class Users_RecieptStatusNewReport : System.Web.UI.Page
{

    #region "Declaration"
    int FORMID = 300;
    private RecieptStatusNewReportBO RSNR;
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

    private void fillGVList()
    {
        Result rst = RSNR.GetRecieptStatusNewReportData(
        Convert.ToInt32(ViewState["startRowIndex"].ToString()),
        pageSize,
        ddlRecieptMarked.SelectedValue == "Y" ? true : false,
        ddlInvoiceGenerated.SelectedValue == "Y" ? true : false
            //chkReciept.Checked,
            //chkInvoice.Checked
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

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        RSNR = new RecieptStatusNewReportBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FORMID);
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
            //UtilityMethods method is used for to check if user have below rights
            //User rights,Form id,View
            //If not then user redirect to default page...
            if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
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
    #endregion

    #region "Export To Excel Procedure"
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dt = new DataTable();
        Result rst;
        rst = RSNR.GetRecieptStatusNewReportExcel(
        ddlRecieptMarked.SelectedValue == "Y" ? true : false,
        ddlInvoiceGenerated.SelectedValue == "Y" ? true : false
        );
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            dt = rst.ResultSet.Tables[0];
            if (dt.Rows.Count == 0 && dt != null) return;
            //if (gvList.Rows.Count == 0) return;

            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.Charset = Encoding.UTF8.WebName;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "ReceiptStatusReport.xls"));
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
}
