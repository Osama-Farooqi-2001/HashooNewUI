using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Procurement_Lib.BAL;

public partial class Procurement_Reports_ProcurementCategoriesAssignedReport : System.Web.UI.Page
{
    #region "Declaration"

    int ProcurementCategoriesAssignedRpt = 397;
    int pageSize = 0;
    private ProcurementCategoriesAssignedBAL objBAL;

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
        Result rst = objBAL.GetStartupData(User.Identity.Name);

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

        ddlMajorGroup.DataSource = rst.ResultSet.Tables[1];
        ddlMajorGroup.DataValueField = "Category_ID";
        ddlMajorGroup.DataTextField = "Category_Name";
        ddlMajorGroup.DataBind();
        ddlMajorGroup.Items.Insert(0, new ListItem("All", "-1"));

        ddlEmployee.DataSource = rst.ResultSet.Tables[2];
        ddlEmployee.DataValueField = "Employee_ID";
        ddlEmployee.DataTextField = "Full_Name";
        ddlEmployee.DataBind();
        ddlEmployee.Items.Insert(0, new ListItem("All", "-1"));

        ddlPRType.DataSource = rst.ResultSet.Tables[3];
        ddlPRType.DataValueField = "AMR_Type_ID";
        ddlPRType.DataTextField = "AMR_Type_Name";
        ddlPRType.DataBind();
        ddlPRType.Items.Insert(0, new ListItem("All", "-1"));

        ddlProperty.SelectedValue = rst.ResultSet.Tables[4].Rows[0]["C_Branch"].ToString();
    }

    private void fillGVList()
    {
        try
        {
            Result rst = objBAL.GetProcurementAssignedCategoriesRptData(Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlEmployee.SelectedValue), Convert.ToInt32(ddlPRType.SelectedValue));
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    return;
                }
            }

            Session["GVTransaction"] = rst.ResultSet.Tables[0];

            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
            this.LblError.Text = string.Empty;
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
            objBAL = new ProcurementCategoriesAssignedBAL();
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
                                if (!UtilityMethods.IsRightAllowed(UserRights, ProcurementCategoriesAssignedRpt, "CanView"))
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
        this.fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            Result rst;

            rst = objBAL.GetProcurementAssignedCategoriesRptData(Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlEmployee.SelectedValue), Convert.ToInt32(ddlPRType.SelectedValue));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    GridViewExportUtil.Export(rst.ResultSet.Tables[0], " "+ ddlProperty.SelectedItem.Text + User.Identity.Name + " ProcurementCategoriesAssignedReport.xls");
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

    #endregion

}