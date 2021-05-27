using Inventory.InventoryBOL;
using InventoryData.BLL;
using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Inventory_Transactions_Department_Stock_Items_List : System.Web.UI.Page
{
    #region Declaration
    private clsSetup _cls;
    int pageSize = 20;
    DepartmentInventoryStockBO DIBO;
    int DepartmentStockItemsFormID = 342;
    #endregion

    #region Procedures
    private void fillDDL()
    {
        try
        {
            Result rst = DIBO.GetListStartupData(User.Identity.Name);

            ddlDepartment.DataSource = rst.ResultSet.Tables[0];
            ddlDepartment.DataTextField = "Name";
            ddlDepartment.DataValueField = "Department_ID";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, new ListItem("All", "-1"));

            HttpContext.Current.Session["GetItemList"] = rst.ResultSet.Tables[1];
            HttpContext.Current.Session["GetPreparedBys"] = rst.ResultSet.Tables[2];

        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    private void fillGridView1()
    {
        DataSet _myDs;
        try
        {
            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;
            Result rst;
            string FromDate = null, ToDate = null;
            string ItemID;
            string PreparedBy;

            if ((((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)) && ((txtToDate.Text != "") && (txtToDate.Text.Length == 10))))
            {
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }
            else if (((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)))
            {
                ToDate = null;
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
            }
            else if (((txtToDate.Text != "") && (txtToDate.Text.Length == 10)))
            {
                FromDate = null;
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }

            if (!string.IsNullOrEmpty(this.txtItem.Text))
            {
                ItemID = hdnitemCode.Value;
            }
            else
            {
                ItemID = string.Empty;
            }

            if (!string.IsNullOrEmpty(this.txtPreparedByID.Text))
            {
                PreparedBy = hdnPreparedByID.Value;
            }
            else
            {
                PreparedBy = string.Empty;
            }

            rst = DIBO.GetDepartmentInventoryListData(Convert.ToInt32(ViewState["startRowIndex"]), pageSize, DepartmentStockItemsFormID, FromDate, ToDate, User.Identity.Name, ItemID, hdnPreparedByID.Value, ddlDepartment.SelectedValue, ddlIsClosed.SelectedValue);
            _myDs = rst.ResultSet;
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                ViewState["TotalRows"] = _myDs.Tables[0].Rows[0]["Count"];
                if (Convert.ToInt64(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                lblerror.Text = String.Empty;
            }
            gvStockItems.DataSource = _myDs.Tables[0];
            gvStockItems.DataBind();
            this.setPages();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
            _myDs = null;
        }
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
        _cls = new clsSetup();
        DIBO = new DepartmentInventoryStockBO();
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
                    Response.Write("<Script Language=JavaScript>alert(\'You are not allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../default.aspx\'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["InventoryUserRights"])), DepartmentStockItemsFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You aren\'t allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../Default.aspx\'</Script>");
                    return;
                }

                this.fillDDL();
                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

                this.fillGridView1();
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }

    }
    protected void gvStockItems_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onmouseover", "this.style.cursor='pointer'");
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvStockItems, "Select$" + e.Row.RowIndex);
            //e.Row.ToolTip = "Click to select this row.";
        }
    }
    protected void gvStockItems_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["QueryString"] = gvStockItems.SelectedDataKey["Stock_ID"].ToString();
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../Inventory/Transactions/Unconsumed_Stock_Items.aspx?OperationMode=Edit&STID="+ gvStockItems.SelectedDataKey["Stock_ID"].ToString() +"'", true);
    }
    protected void btnView_Click(object sender, System.EventArgs e)
    {
        try
        {
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGridView1();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = ((DataSet)(Session["GVTransaction"])).Tables[0];
        switch (e.CommandName)
        {
            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;
                break;
            case "Previous":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) - 1);
                ViewState["startRowIndex"] = (((int)(ViewState["startRowIndex"])) - pageSize);
                break;
            case "Next":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
                ViewState["startRowIndex"] = (((int)(ViewState["startRowIndex"])) + pageSize);
                break;
            case "Last":
                ViewState["startRowIndex"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }
        this.fillGridView1();
    }
    private int CalculateTotalPages(int totalrows)
    {
        return ((totalrows / pageSize));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            int TotalRows = this.CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"]));
            lbltotalPages.Text = this.CalculateTotalPages(TotalRows).ToString();
            lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());
            if (((Convert.ToInt32(lblCurrentPage.Text) == 0) || (Convert.ToInt32(TotalRows) == 0)))
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 1))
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

                if (Convert.ToInt32((ViewState["currentPageNumber"])) == TotalRows)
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
    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["GetItemList"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name like  \'%" + (prefixText + ("%\' OR Item_ID Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Item_Name Asc";
            string c = prefixText;
            double Num;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Item_ID"].ToString() + (" | " + dvr["Item_Name"].ToString())), dvr["Item_ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetPreparedBys(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["GetPreparedBys"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("User_ID like  \'%"
                        + (prefixText + ("%\' OR Full_Name Like \'%"
                        + (prefixText + "%\'"))));
            dv.Sort = "Full_Name Asc";
            string c = prefixText;
            double Num;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Full_Name"].ToString(), dvr["User_ID"].ToString()));
                    indx++;
                }
            }
        }

        return suggestions.ToArray();
    }

    #endregion

}