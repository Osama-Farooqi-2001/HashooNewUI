using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Data;
using Modules.Common;
using Inventory.InventoryBOL;
using Security.SecurityBOL;
using System.Web.Services;
using System.Collections;
using InventoryData.BLL;
using System.Web.Security;


public partial class SetupInventoryItemReorderLevel : System.Web.UI.Page
{
    #region Declartion
    SetupInventoryItemReorderLevelBO objSIRL;
    int ItemReorderLevelForm = 339;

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

    #region Procedure

    public DataTable CreateReOrderDetailGrid()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("S_No");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Article_Name");
        dt.Columns.Add("Measurement_Type");
        dt.Columns.Add("Minimum_Level");
        dt.Columns.Add("Reorder_Level");
        dt.Columns.Add("Maximum_Level");
        return dt;
    }

    public void LoadStartupData()
    {
        Result rst = objSIRL.GetStartupData();
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            if ((rst.ResultSet.Tables.Count > 0))
            {
                ddlProperty.DataSource = rst.ResultSet.Tables[0];
                ddlProperty.DataTextField = "Branch_Name";
                ddlProperty.DataValueField = "Branch_ID";
                ddlProperty.DataBind();
                ddlProperty.Items.Insert(0, new ListItem("--Select--", "-1"));

                ddlItemGroup.DataSource = rst.ResultSet.Tables[1];
                ddlItemGroup.DataTextField = "Category_Name";
                ddlItemGroup.DataValueField = "Category_ID";
                ddlItemGroup.DataBind();
                ddlItemGroup.Items.Insert(0, new ListItem("--Select--", "-1"));

            }
        }
    }

    private DataTable GridviewToTable()
    {
        //Create a new DataTable.
        DataTable dtCustomers = CreateReOrderDetailGrid();
        //Add columns to DataTable.

        //Loop through the GridView and copy rows.
        foreach (GridViewRow row in gvItemDetail.Rows)
        {
            string MinimumLevel = (row.Cells[2].FindControl("txtMinimuLevel") as TextBox).Text;
            string ReorderLevel = (row.Cells[3].FindControl("txtReorderLevel") as TextBox).Text;
            string MaximumLevel = (row.Cells[4].FindControl("txtMaximumLevel") as TextBox).Text;
            dtCustomers.Rows.Add();
            dtCustomers.Rows[row.RowIndex]["Item_ID"] = (row.Cells[1].FindControl("lblItemID") as Label).Text;
            dtCustomers.Rows[row.RowIndex]["Minimum_Level"] = (row.Cells[2].FindControl("txtMinimuLevel") as TextBox).Text;
            dtCustomers.Rows[row.RowIndex]["Reorder_Level"] = (row.Cells[3].FindControl("txtReorderLevel") as TextBox).Text;
            dtCustomers.Rows[row.RowIndex]["Maximum_Level"] = (row.Cells[4].FindControl("txtMaximumLevel") as TextBox).Text;
        }
        return dtCustomers;
    }

    private void Clear(bool Partial)
    {
        if (Partial)
        {
            gvItemDetail.DataSource = null;
            gvItemDetail.DataBind();
            gvItemDetail.Visible = false;
            btnSave.Visible = false;
        }
        else
        {
            ddlProperty.SelectedValue = "-1";
            ddlItemGroup.SelectedValue = "-1";
            ddlStatus.SelectedValue = "1";
            gvItemDetail.DataSource = null;
            gvItemDetail.DataBind();
            gvItemDetail.Visible = false;
            btnSave.Visible = false;
        }
    }

    private void IsControlEnable(Boolean Status, params object[] Controls)
    {
        bool isEmpty = !Controls.Any();
        if (isEmpty)
        {
            lblerror.Text = "No web controls define.";
        }
        else
        {
            foreach (Control con in Controls)
            {
                if (con is WebControl)
                {
                    WebControl control = (WebControl)con;
                    control.Enabled = Status;
                }
            }
        }
    }

    private void IsControlVisible(Boolean Status, params object[] Controls)
    {
        bool isEmpty = !Controls.Any();
        if (isEmpty)
        {
            lblerror.Text = "No web controls define.";
        }
        else
        {
            foreach (Control con in Controls)
            {
                if (con is WebControl)
                {
                    WebControl control = (WebControl)con;
                    control.Visible = Status;
                }
            }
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
                                if (!UtilityMethods.IsRightAllowed(UserRights, ItemReorderLevelForm, "CanPrepare"))
                                {
                                    IsControlVisible(false, btnSave, btnView);
                                    IsControlEnable(false, ddlProperty, ddlItemGroup, ddlStatus);
                                }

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
                LoadStartupData();
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        DataTable dtdetails;
        Result rst;
        bool active = true;

        try
        {
            Page.Validate("Save");
            if ((Page.IsValid == true))
            {
                dtdetails = GridviewToTable();
                dtdetails.Columns.Remove("S_No");
                dtdetails.Columns.Remove("Article_Name");
                dtdetails.Columns.Remove("Measurement_Type");
                rst = objSIRL.InsertData(Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID), active, dtdetails);
                if ((bool)rst.IsSuccessful)
                {
                    Clear(false);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The record has been saved successfully.'); window.location.href='SetupInventoryItemReorderLevel.aspx'", true);
                    return;
                }
                else
                {
                    lblerror.Text = rst.Message.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        try
        {
            Result rstDetail = objSIRL.GetInventoryItemReorderData(Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue));
            if (Convert.ToBoolean(rstDetail.IsSuccessful))
            {
                if ((rstDetail.ResultSet.Tables[0].Rows.Count > 0))
                {

                    gvItemDetail.DataSource = rstDetail.ResultSet.Tables[0];
                    gvItemDetail.DataBind();
                    IsControlVisible(true, gvItemDetail, btnSave);
                }
                else
                {
                    gvItemDetail.DataSource = rstDetail.ResultSet.Tables[0];
                    gvItemDetail.DataBind();
                    IsControlVisible(false, btnSave);
                }
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.Message.ToString();
        }

    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Clear(true);
    }
    protected void ddlItemGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        Clear(true);
    }

    #endregion

}