using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using InventoryData.BLL;
using Modules.Common;
using Security.SecurityBOL;

public partial class Inventory_Reports_OFAMAdditionReport : System.Web.UI.Page
{

    #region "Declaration"
        int FormID = 264;
        private ADD_OFAM_BO AOBO;
    #endregion

    #region "Procedure"

    public DateTime GetMDYDate(string dt) 
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse(sp[1] + "/" + sp[0] + "/" + sp[2]);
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
        DateTime? FromDate = null;
        DateTime? ToDate = null;
        if (txtFromDate.Text != string.Empty)
        {
            FromDate = GetMDYDate(txtFromDate.Text);
        }
        if (txtToDate.Text != string.Empty)
        {
            ToDate = GetMDYDate(txtToDate.Text);
        }

        Result rst = AOBO.GetOFAMAdditionReportGetData(FromDate,ToDate);

        if ((bool)rst.IsSuccessful)
        {
                this.gvList.Visible = true;
                this.gvList.DataSource = rst.ResultSet.Tables[0];
                this.gvList.DataBind();
            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    #endregion

    #region "Events"


    protected void Page_Load(object sender, EventArgs e)
    {
        AOBO = new ADD_OFAM_BO();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
        }

    }

    protected void btnView_Click(object sender, EventArgs e)
    {        
        fillGVList();
        if (gvList.Rows.Count > 0)
            btnExcel.Visible = true;
        else
            btnExcel.Visible  = false;
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (gvList.Rows.Count == 0) return;
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "OFAM_Addition_Report.xls"));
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