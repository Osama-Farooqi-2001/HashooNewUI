using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
public partial class Inventory_Reports_SlowMovingReport : System.Web.UI.Page
{
    #region "Declaration"

    int Formid = 346;
    private int pageSize = 0;
    private PurchaseRequestReportBAL CBO;

    #endregion

    #region "Procedure"
    
    private void fillddlRootCategoryID()
    {
        Result rst = CBO.GetCategoryData(0);

        if ((bool)rst.IsSuccessful == true)
        {
            this.ddlRootCategoryID.Items.Clear();
            this.ddlRootCategoryID.Items.Add(new ListItem("All", "-1"));

            foreach (DataRow dr in rst.ResultSet.Tables[0].Rows)
            {
                string name = dr["CategoryData"].ToString().Split('|')[1];
                if (dr["CategoryData"].ToString().Split('|')[2].Trim() != string.Empty)
                name = string.Concat(name, " [", dr["Category_Code"], "]");
                string S = new string('-', ((Convert.ToInt32(dr["Depth"]) - 1) * 6));
                this.ddlRootCategoryID.Items.Add(new ListItem(string.Concat(S, ((char)187), " ", name), dr["Category_ID"].ToString()));
            }
        }
        else
        { 
            this.LblError.Text = rst.Message.ToString().Trim();
        }
    }

    private void fillddlPropertyID()
    {
        Result rst = CBO.GetPropertyData(User.Identity.Name);
        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
    }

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
        try
        {
            string sDate, eDate = string.Empty;

            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];

            if (txtFromDate.Text == "")
            {
                txtFromDate.Text = "";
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
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                sDate = string.Empty;
            }
            Result rst = CBO.GetSlowMovingReport(Convert.ToInt32(ddlRootCategoryID.SelectedValue), Convert.ToInt32(ViewState["startRowIndex"].ToString()), sDate, Convert.ToInt32(ddlProperty.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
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
            }

            Session["GVTransaction"] = rst.ResultSet.Tables[0];

            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
        }
    }
    private int CalculateTotalPages(double totalrows)
    {
        return (int.Parse(Math.Ceiling(totalrows / pageSize).ToString()));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToInt64(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString();

            if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (int.Parse(ViewState["currentPageNumber"].ToString()) == 1)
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
            LblError.Text = ex.ToString();
        }
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new PurchaseRequestReportBAL();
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
            fillddlRootCategoryID();
            fillddlPropertyID();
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
            string sDate, eDate = string.Empty;

            if (txtFromDate.Text == "")
            {
                txtFromDate.Text = "";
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
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                sDate = string.Empty;
            }

             Result rst = CBO.GetSlowMovingReportExcel(Convert.ToInt32(ddlRootCategoryID.SelectedValue),sDate, Convert.ToInt32(ddlProperty.SelectedValue));
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "SlowMovingReport.xls");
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