using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SecurityCS.BAL;
using System.IO;

public partial class Users_Reporting_Hierarchy_Report : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 309;
    private RHReportBO RHRDO;
    private int pageSize = 20;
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
        Result rst = RHRDO.RHReportStartUpData();
        ddlEmployee.DataSource = rst.ResultSet.Tables[0];
        ddlEmployee.DataValueField = "Employee_ID";
        ddlEmployee.DataTextField = "Employee_Name";
        ddlEmployee.DataBind();
        ddlEmployee.Items.Insert(0, new ListItem("All", "0"));
    }

    private void fillGVList()
    {
        Result rst = RHRDO.GetRHReport(Convert.ToInt64(ddlEmployee.SelectedValue.Trim()));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            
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
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        RHRDO = new RHReportBO();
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
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }
            //UtilityMethods method is used for to check if user have below rights
            //User rights,Form id,View
            //If not then user redirect to default page...
            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            this.LoadStartUpData();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.fillGVList();
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dt = new DataTable();

        Result rst = RHRDO.GetRHReportExcel(Convert.ToInt64(ddlEmployee.SelectedValue));

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }

            dt = rst.ResultSet.Tables[0];
            if (dt.Rows.Count == 0 && dt != null) return;
            //if (gvList.Rows.Count == 0) return;
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Reporting_Hierarchy_Report.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            //Change the Header Row back to white color
            string tab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                Response.Write(tab + dc.ColumnName);
                tab = "\t";
            }
            Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                tab = string.Empty;
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    Response.Write(tab + dr[i].ToString());
                    tab = "\t";
                }
                Response.Write("\n");
            }
            Response.Write(sw.ToString());
            Response.End();

        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }
    #endregion
}