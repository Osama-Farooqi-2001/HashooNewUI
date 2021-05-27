using System;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

//using Procurement_Lib.BLL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class Inventory_Reports_ArticleConsumptionReport : System.Web.UI.Page
{
    #region "Declaration"

    int SOListID = 334;
    private int pageSize = 0;
    private PurchaseRequestReportBAL CBO;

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
        Result rst = CBO.GetStartUpConsumptionReportData(User.Identity.Name);

        cblDepartments.DataSource = rst.ResultSet.Tables[0];
        cblDepartments.DataTextField = "Name";
        cblDepartments.DataValueField = "Department_ID";
        cblDepartments.DataBind();

        ddlWarehouse.DataSource = rst.ResultSet.Tables[1]; ;
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" All ", "-1"));

        ddlSegment.DataSource = rst.ResultSet.Tables[3]; ;
        ddlSegment.DataTextField = "Meal_Period";
        ddlSegment.DataValueField = "Meal_Period_ID";
        ddlSegment.DataBind();
        this.ddlSegment.Items.Insert(0, new ListItem(" All ", "-1"));

        ddlMajorGroupCategory.DataSource = rst.ResultSet.Tables[4];
        ddlMajorGroupCategory.DataTextField = "Category_Name";
        ddlMajorGroupCategory.DataValueField = "Category_ID";
        ddlMajorGroupCategory.DataBind();
        this.ddlMajorGroupCategory.Items.Insert(0, new ListItem(" All ", "-1"));

        ddlSubSegment.DataSource = rst.ResultSet.Tables[5];
        ddlSubSegment.DataTextField = "Meal_Type";
        ddlSubSegment.DataValueField = "Meal_Type_ID";
        ddlSubSegment.DataBind();
        this.ddlSubSegment.Items.Insert(0, new ListItem(" All ", "-1"));

        ddlProperty.DataSource = rst.ResultSet.Tables[6];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[7].Rows[0]["Branch_ID"].ToString();
    }
    private void fillGVList()
    {
        try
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
                    //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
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

            Result rst = CBO.GetConsumptionArticleReport(sDate, eDate, ddlWarehouse.SelectedValue, txtDepartmentsHidden.Text, ddlSegment.SelectedValue, ddlSubSegment.SelectedValue, ddlMajorGroupCategory.SelectedValue ,Convert.ToInt32(ViewState["startRowIndex"].ToString()), Convert.ToInt32(ChkSegmentDetails.Checked), Convert.ToInt32(ddlProperty.SelectedValue));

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
                    Session["GVTransaction"] = rst.ResultSet.Tables[0];

                    if (this.ChkSegmentDetails.Checked)
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Segment").Visible = true;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Sub Segment").Visible = true;
                    }
                    else
                    {
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Segment").Visible = false;
                        this.gvReport.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Sub Segment").Visible = false;
                    }
                    this.gvReport.Visible = true;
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
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOListID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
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
    protected void cblDepartment_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        List<string> IDS = new List<string>();
        foreach (ListItem lst in cblDepartments.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }
        }

        foreach (ListItem lstID in cblDepartments.Items)
        {
            if (lstID.Selected == true)
            {
                IDS.Add(lstID.Value);
            }
        }
        txtDepartment.Text = String.Join(",", values.ToArray());
        txtDepartmentsHidden.Text = String.Join(",", IDS.ToArray());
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
                    //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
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

            Result rst = CBO.GetConsumptionArticleExportExcelReport(sDate, eDate, ddlWarehouse.SelectedValue, txtDepartmentsHidden.Text, ddlSegment.SelectedValue, ddlSubSegment.SelectedValue, ddlMajorGroupCategory.SelectedValue, Convert.ToInt32(ChkSegmentDetails.Checked), Convert.ToInt32(ddlProperty.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    if (!this.ChkSegmentDetails.Checked)
                    {
                        rst.ResultSet.Tables[0].Columns.Remove("Segment");
                        rst.ResultSet.Tables[0].Columns.Remove("Sub Segment");
                    }
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ConsumptionReportByArticle.xls");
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

    protected void ChkSegmentDetails_CheckedChanged(object sender, System.EventArgs e)
    {
        if (ChkSegmentDetails.Checked)
        {
            ddlSegment.SelectedValue = "-1";
            ddlSubSegment.SelectedValue = "-1";
            ddlSegment.Enabled = true;
            ddlSubSegment.Enabled = true;
        }
        else
        {
            ddlSegment.SelectedValue = "-1";
            ddlSubSegment.SelectedValue = "-1";
            ddlSegment.Enabled = false;
            ddlSubSegment.Enabled = false;
        }
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rstWarehouse = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
        ddlWarehouse.DataSource = rstWarehouse.ResultSet.Tables[0]; ;
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" All ", "-1"));
    }

    #endregion
}