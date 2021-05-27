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

public partial class Users_UserActivityLogReport : System.Web.UI.Page
{

    #region "Declaration"
    int SOListID = 281;
    private UserActivityLogReportBO UALRBO;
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
        Result rst = UALRBO.GetUserActivityLogReportStartUpData();
        HttpContext.Current.Session["UALR"] = rst.ResultSet.Tables[0];
        loadFormDropDown();
    }
    DateTime? FromDate = null;
    DateTime? ToDate = null;
    private void fillGVList()
    {
        
        if (txtFromDate.Text != string.Empty)
        {
            FromDate = DateTime.Parse(txtFromDate.Text);
        }
        if (txtToDate.Text != string.Empty)
        {
            ToDate = DateTime.Parse(txtToDate.Text);
        }
        Result rst = UALRBO.GetUserActivityLogReport(
        Convert.ToInt32(ViewState["startRowIndex"].ToString()),
        pageSize,
        txtUserID.Text,
        Convert.ToInt32(ddlFormNames.SelectedValue),
        txtTransactionID.Text.Trim(),
        FromDate,
        ToDate
            //txtEmployeeID.Text != string.Empty ? Convert.ToInt32(txtEmployeeID.Text) : null        
        );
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

    //private void fillGVList(int FormID)
    //{

    //    Result rst = UALRBO.GetUserActivityLogReportByFormID(
    //    Convert.ToInt32(ViewState["startRowIndex"].ToString()),
    //    pageSize,
    //    FormID
    //    );
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count == 0)
    //        {
    //            return;
    //        }
    //        btnFirst.Visible = true;
    //        btnPrevious.Visible = true;
    //        btnNext.Visible = true;
    //        btnLast.Visible = true;
    //        lblCurrentPage.Visible = true;
    //        lbltotalPages.Visible = true;
    //        lblPageText1.Visible = true;
    //        lblPageText2.Visible = true;

    //        ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
    //        rst.ResultSet.Tables[1].Rows.Clear();

    //        if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
    //        {
    //            ViewState["currentPageNumber"] = 1;
    //        }
    //        setPages();

    //        this.gvList.Visible = true;
    //        this.gvList.DataSource = rst.ResultSet.Tables[0];
    //        this.gvList.DataBind();

    //        this.LblError.Text = "";
    //    }
    //    else
    //    {
    //        this.LblError.Visible = true;
    //        this.LblError.Text = rst.Message.ToString();
    //    }
    //}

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

    private void loadFormDropDown()
    {
        Result rst = UALRBO.GetUserActivityLogReportStartUpData();
        ddlFormNames.DataSource = rst.ResultSet.Tables[1];
        ddlFormNames.DataTextField = "Form_Name";
        ddlFormNames.DataValueField = "Form_ID";
        ddlFormNames.DataBind();
        ddlFormNames.Items.Insert(0, new ListItem("-- Select --", "0"));
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        UALRBO = new UserActivityLogReportBO();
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

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.LoadStartUpData();
            //this.fillGVList();
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtFromDate.Text = string.Empty;
        txtToDate.Text = string.Empty;
            txtUserID.Text = string.Empty;
            ddlFormNames.SelectedIndex = -1;
            gvList.DataSource = null;
            gvList.DataBind();
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            ViewState["TotalRows"] = 0;
            setPages();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {

        if (Page.IsValid)
        {
            pageSize = Convert.ToInt32(pageSize);
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGVList();
        }



        //if (txtUserID.Text.Trim() == "")
        //{
        //    gvList.DataSource = null;
        //    gvList.DataBind();
        //}
        //else
        //{
        //    pageSize = Convert.ToInt32(pageSize);
        //    ViewState["startRowIndex"] = 0;
        //    ViewState["currentPageNumber"] = 0;
        //    this.fillGVList();
        //}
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
        fillGVList();
    }
    //protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    //{
    //    DataTable dt = new DataTable();

    //    Result rst = CRBO.GetCRCReportExcel(txtCRCCode.Text);

    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count == 0)
    //        {
    //            return;
    //        }

    //        dt = rst.ResultSet.Tables[0];
    //        if (dt.Rows.Count == 0 && dt != null) return;
    //        //if (gvList.Rows.Count == 0) return;
    //        Response.ClearContent();
    //        Response.Buffer = true;
    //        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "CRC_Report.xls"));
    //        Response.ContentType = "application/ms-excel";
    //        StringWriter sw = new StringWriter();
    //        HtmlTextWriter htw = new HtmlTextWriter(sw);
    //        //Change the Header Row back to white color
    //        string tab = "";
    //        foreach (DataColumn dc in dt.Columns)
    //        {
    //            Response.Write(tab + dc.ColumnName);
    //            tab = "\t";
    //        }
    //        Response.Write("\n");
    //        int i;
    //        foreach (DataRow dr in dt.Rows)
    //        {
    //            tab = string.Empty;
    //            for (i = 0; i < dt.Columns.Count; i++)
    //            {
    //                Response.Write(tab + dr[i].ToString());
    //                tab = "\t";
    //            }
    //            Response.Write("\n");
    //        }
    //        Response.Write(sw.ToString());
    //        Response.End();

    //    }
    //    else
    //    {
    //        this.LblError.Visible = true;
    //        this.LblError.Text = rst.Message.ToString();
    //    }




    //    //gvList.HeaderRow.Style.Add("background-color", "#FFFFFF");
    //    ////Applying stlye to gridview header cells
    //    //for (int i = 0; i < gvList.HeaderRow.Cells.Count; i++)
    //    //{
    //    //    gvList.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
    //    //    gvList.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
    //    //    gvList.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
    //    //}
    //    //int j = 1;
    //    ////This loop is used to apply stlye to cells based on particular row
    //    //foreach (GridViewRow gvrow in gvList.Rows)
    //    //{
    //    //    gvrow.BackColor = System.Drawing.Color.White;
    //    //    if (j <= gvList.Rows.Count)
    //    //    {
    //    //        if (j % 2 != 0)
    //    //        {
    //    //            for (int k = 0; k < gvrow.Cells.Count; k++)
    //    //            {
    //    //                gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
    //    //                gvrow.Cells[k].Style.Add("border", "1px solid #999999");
    //    //            }
    //    //        }
    //    //    }
    //    //    j++;
    //    //}
    //    //gvList.RenderControl(htw);
    //    //        Response.Write(sw.ToString());
    //    //       // gvList.AllowPaging = false;
    //    ////gvList.DataBind();
    //    //        Response.End();
    //}
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetCRCCodeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["UALR"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "User_ID like  '%" + prefixText + "%' ";
            dv.Sort = "User_ID Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["User_ID"].ToString(), dvr["User_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    #endregion
    #endregion
    protected void ddlFormNames_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlFormNames.SelectedIndex == 0)
        {
            gvList.DataSource = null;
            gvList.DataBind();
        }
    }
}