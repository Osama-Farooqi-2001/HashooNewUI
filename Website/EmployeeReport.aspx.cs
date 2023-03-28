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
using System.Text;
public partial class EmployeeReport : System.Web.UI.Page
{
    #region "Declaration"
    int SOFormID = 198;
    int SOListID = 270;
    private EmployeeReportBO ERBO;
    private int pageSize = 30;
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
        Result rst = ERBO.EmployeeReportStartUpData();

        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select--", "-1"));

        ddlDepartment.DataSource = rst.ResultSet.Tables[1];
        ddlDepartment.DataTextField = "Name";
        ddlDepartment.DataValueField = "Department_ID";
        ddlDepartment.DataBind();
        ddlDepartment.Items.Insert(0, new ListItem("--Select--", "-1"));
    }
    private void fillGVList()
    {
        Result rst = ERBO.GetEmployeeReport(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize, txtUserId.Text.Trim(), string.IsNullOrEmpty(txtEmployeeID.Text) == true ? 0 : Convert.ToInt32(txtEmployeeID.Text), Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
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

            ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
            rst.ResultSet.Tables[1].Rows.Clear();

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            {
                ViewState["currentPageNumber"] = 1;
            }
            setPages();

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
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (Int32.Parse(lblCurrentPage.Text) == 0 | Int32.Parse(lbltotalPages.Text) == 0)
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 1)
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

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text))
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
        pageSize = Convert.ToInt32(pageSize);
        ERBO = new EmployeeReportBO();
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

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.LoadStartUpData();
            this.fillGVList();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {

            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;

                break;
            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;

                break;
            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();

    }
    //    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    //    {
    //        DataTable dt = new DataTable();

    //        Result rst = ERBO.GetEmployeeReportExcel(string.IsNullOrEmpty(txtEmployeeID.Text) == true ? 0 : Convert.ToInt32(txtEmployeeID.Text),txtCRCCode.Text);

    //        if ((bool)rst.IsSuccessful)
    //        {
    //            if (rst.ResultSet.Tables.Count == 0)
    //            {
    //                return;
    //            }

    //            dt = rst.ResultSet.Tables[0];
    //            if (dt.Rows.Count == 0 && dt != null) return;
    //            //if (gvList.Rows.Count == 0) return;
    //            Response.ClearContent();
    //            Response.Buffer = true;
    //            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Employee_Report.xls"));
    //            Response.ContentType = "application/ms-excel";
    //            StringWriter sw = new StringWriter();
    //            HtmlTextWriter htw = new HtmlTextWriter(sw);
    //            //Change the Header Row back to white color
    //            string tab = "";
    //            foreach (DataColumn dc in dt.Columns)
    //            {
    //                Response.Write(tab + dc.ColumnName);
    //                tab = "\t";
    //            }
    //            Response.Write("\n");
    //            int i;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                tab = string.Empty;
    //                for (i = 0; i < dt.Columns.Count; i++)
    //                {
    //                    Response.Write(tab + dr[i].ToString());
    //                    tab = "\t";
    //                }
    //                Response.Write("\n");
    //            }
    //            Response.Write(sw.ToString());
    //            Response.End();

    //        }
    //        else
    //        {
    //            this.LblError.Visible = true;
    //            this.LblError.Text = rst.Message.ToString();
    //        }




    //        //gvList.HeaderRow.Style.Add("background-color", "#FFFFFF");
    //        ////Applying stlye to gridview header cells
    //        //for (int i = 0; i < gvList.HeaderRow.Cells.Count; i++)
    //        //{
    //        //    gvList.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
    //        //    gvList.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
    //        //    gvList.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
    //        //}
    //        //int j = 1;
    //        ////This loop is used to apply stlye to cells based on particular row
    //        //foreach (GridViewRow gvrow in gvList.Rows)
    //        //{
    //        //    gvrow.BackColor = System.Drawing.Color.White;
    //        //    if (j <= gvList.Rows.Count)
    //        //    {
    //        //        if (j % 2 != 0)
    //        //        {
    //        //            for (int k = 0; k < gvrow.Cells.Count; k++)
    //        //            {
    //        //                gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
    //        //                gvrow.Cells[k].Style.Add("border", "1px solid #999999");
    //        //            }
    //        //        }
    //        //    }
    //        //    j++;
    //        //}
    //        //gvList.RenderControl(htw);
    ////        Response.Write(sw.ToString());
    ////       // gvList.AllowPaging = false;
    //////gvList.DataBind();
    ////        Response.End();
    //    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        DataTable dt = new DataTable();

        Result rst = ERBO.GetEmployeeReportExcel(string.IsNullOrEmpty(txtEmployeeID.Text) == true ? 0 : Convert.ToInt32(txtEmployeeID.Text), txtUserId.Text.Trim(), Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue));

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }

            dt = rst.ResultSet.Tables[0];
            if (dt.Rows.Count == 0 && dt != null) return;
            //if (gvList.Rows.Count == 0) return;
            Response.Clear();
            Response.ClearHeaders();
            Response.ClearContent();
            Response.Charset = Encoding.UTF8.WebName;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Employee_Report.xls"));
            Response.AddHeader("Content-Type", "application/Excel");
            Response.ContentType = "application/vnd.xlsx";
            using (StringWriter sw = new StringWriter())
            {
                using (HtmlTextWriter htw = new HtmlTextWriter(sw))
                {
                    // instantiate a datagrid
                    DataGrid dg = new DataGrid();
                    dg.DataSource = dt;
                    dg.DataBind();
                    dg.RenderControl(htw);
                    Response.Write(sw.ToString());
                    dg.Dispose();
                    dt.Dispose();
                    Response.End();
                }
            }
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }

    #endregion 
}