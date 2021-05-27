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
public partial class EmployeeReport : System.Web.UI.Page
{
    #region "Declaration"
    //int SOFormID = 198;
    int SOListID = 266;
    private EmployeeFinaciallimitReportBO ERBO;
    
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
        Result rst = ERBO.GetEmployeeFinaciallimitReportDO();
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
        
        ERBO = new EmployeeFinaciallimitReportBO();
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

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }          
            this.fillGVList();
        }
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (gvList.Rows.Count == 0) return;
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Employee_Financial_Power.xls"));
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        //Change the Header Row back to white color
        gvList.HeaderRow.Style.Add("background-color", "#FFFFFF");
        //Applying stlye to gridview header cells
        for (int i = 0; i < gvList.HeaderRow.Cells.Count; i++)
        {
            gvList.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
            gvList.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            gvList.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
        }
        int j = 1;
        //This loop is used to apply stlye to cells based on particular row
        foreach (GridViewRow gvrow in gvList.Rows)
        {
            gvrow.BackColor = System.Drawing.Color.White;
            if (j <= gvList.Rows.Count)
            {
                if (j % 2 != 0)
                {
                    for (int k = 0; k < gvrow.Cells.Count; k++)
                    {
                        gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
                        gvrow.Cells[k].Style.Add("border", "1px solid #999999");
                    }
                }
            }
            j++;
        }
        gvList.RenderControl(htw);
        Response.Write(sw.ToString());
        gvList.AllowPaging = false;
        gvList.DataBind();
        Response.End();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    #endregion
}