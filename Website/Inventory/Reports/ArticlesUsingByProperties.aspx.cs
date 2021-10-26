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

public partial class Inventory_Reports_ArticleUsingByProperties : System.Web.UI.Page
{
    #region "Declaration"

    int ArticlesUsingByPropertiesFormID = 394;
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
        Result rst = CBO.ArticlesUsingByPropertiesStartupData();

        ddlWarehouse.DataSource = rst.ResultSet.Tables[0];
        ddlWarehouse.DataValueField = "Warehouse_ID";
        ddlWarehouse.DataTextField = "Warehouse_Name";
        ddlWarehouse.DataBind();
        this.ddlWarehouse.Items.Insert(0, new ListItem(" All ", "-1"));

        ddlProperty.DataSource = rst.ResultSet.Tables[1];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
    }

    private void fillGVList()
    {
        try
        {
            Result rst = CBO.GetArticleUsingByPropertiesReport(Convert.ToInt32(ViewState["startRowIndex"].ToString()), Convert.ToInt32(ddlWarehouse.SelectedValue), Convert.ToInt32(ddlProperty.SelectedValue), ArticlesUsingByPropertiesFormID, 0);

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
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, ArticlesUsingByPropertiesFormID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, ArticlesUsingByPropertiesFormID, "CanView") == false)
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
    
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Result rst = CBO.GetArticleUsingByPropertiesReport(Convert.ToInt32(ViewState["startRowIndex"].ToString()), Convert.ToInt32(ddlWarehouse.SelectedValue), Convert.ToInt32(ddlProperty.SelectedValue), ArticlesUsingByPropertiesFormID, 1);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ArticlesUsingByProperties.xls");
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