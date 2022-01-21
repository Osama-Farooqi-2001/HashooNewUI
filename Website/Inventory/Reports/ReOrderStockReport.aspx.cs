using InventoryData.BLL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;

public partial class Inventory_Reports_ReOrderStockReport : System.Web.UI.Page
{
    #region "Declaration"
    int ItemReorderLevelForm = 340;
    int pageSize = 0;
    private SetupInventoryItemReorderLevelBO objSIRL;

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

    #region Procedures

    private void LoadStartUpData()
    {
        Result rst = objSIRL.GetReorderRptStartupData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[2].Rows[0]["Branch_ID"].ToString();

        ddlStore.DataSource = rst.ResultSet.Tables[1];
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("All", "-1"));

        txtDate.Text = rst.ResultSet.Tables[3].Rows[0]["To_Date"].ToString();

        fillddlRootCategoryID();
    }
    private void fillddlRootCategoryID()
    {
        Result rst = objSIRL.GetCategoryData(0);

        if ((bool)rst.IsSuccessful == true)
        {
            this.ddlCategory.Items.Clear();
            this.ddlCategory.Items.Add(new ListItem("All", "0"));

            foreach (DataRow dr in rst.ResultSet.Tables[0].Rows)
            {
                string name = dr["CategoryData"].ToString().Split('|')[1];
                if (dr["CategoryData"].ToString().Split('|')[2].Trim() != string.Empty)
                name = string.Concat(name, " [", dr["Category_Code"], "]");
                string S = new string('-', ((Convert.ToInt32(dr["Depth"]) - 1) * 6));
                this.ddlCategory.Items.Add(new ListItem(string.Concat(S, ((char)187), " ", name), dr["Category_ID"].ToString()));
            }
        }
        else
            this.LblError.Text = rst.Message.ToString().Trim();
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
    private void fillGVList()
    {
        try
        {
            string sDate;
            int showMinStock, showMaxStock = 0;
            
            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];

            if ((this.txtDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtDate.Text)).ToString();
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

            showMinStock = ChkMinStock.Checked == true ? 1 : 0;

            showMaxStock = ChkMaxStock.Checked == true ? 1 : 0;

            Result rst = objSIRL.GetReorderRptData(Convert.ToInt32(ddlCategory.SelectedValue), Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue), showMinStock, showMaxStock, sDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()));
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
            LblError.Text = string.Empty;
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objSIRL = new SetupInventoryItemReorderLevelBO();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];
                            Session["ItemReorderLevelUserRights"] = rst.ResultSet.Tables[0];

                            if (UserRights != null)
                            {
                                if (!UtilityMethods.IsRightAllowed(UserRights, ItemReorderLevelForm, "CanView"))
                                {
                                    Response.Redirect("../../default4.aspx", true);
                                }
                            }
                            else
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                    }
                }
                LoadStartUpData();
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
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
            Result rst;
            string sDate;
            int showMinStock, showMaxStock = 0;

            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];

            if ((this.txtDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtDate.Text)).ToString();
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

            showMinStock = ChkMinStock.Checked == true ? 1 : 0;

            showMaxStock = ChkMaxStock.Checked == true ? 1 : 0;

            rst = objSIRL.GetReorderRptExcelData(Convert.ToInt32(ddlCategory.SelectedValue), Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlStore.SelectedValue), showMinStock, showMaxStock, sDate);

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], "ReOrderStockReport.xls");
                }
            }
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }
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
    protected void ChkMinStock_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkMinStock.Checked)
        {
            ChkMaxStock.Enabled = false;
        }
        else
        {
            ChkMaxStock.Enabled = true;
        }
    }
    protected void ChkMaxStock_CheckedChanged(object sender, EventArgs e)
    {
        if (ChkMaxStock.Checked)
        {
            ChkMinStock.Enabled = false;
        }
        else
        {
            ChkMinStock.Enabled = true;
        }
    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result WarehouseData = objSIRL.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
        ddlStore.DataSource = WarehouseData.ResultSet.Tables[0];
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("All", "-1"));
    }

    #endregion
}