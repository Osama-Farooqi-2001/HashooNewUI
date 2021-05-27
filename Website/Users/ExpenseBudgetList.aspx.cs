using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
using Procurement_Lib.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class ExpenseBudgetList : System.Web.UI.Page
{
    #region "Declaration"
        int SOFormID = 198;
        int SOListID = 199;
        private ExpenseBudgetBLL  EBBO;
        private  int pageSize = 20;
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
            Result rst = EBBO.GetListStartUpData();
            HttpContext.Current.Session["CRC_Code"] = rst.ResultSet.Tables[0];
            //ddldepartment.DataValueField = "Department_ID";
            //ddldepartment.DataTextField = "Name";
            //ddldepartment.DataBind();
            //ddldepartment.Items.Insert(0, new ListItem("All", "0"));

            //ddlBranch.DataSource = rst.ResultSet.Tables[1];
            //ddlBranch.DataValueField = "Branch_ID";
            //ddlBranch.DataTextField = "Branch_Name";
            //ddlBranch.DataBind();
            //ddlBranch.Items.Insert(0, new ListItem("All", "0"));

        }
        private void fillGVList()
        {
            string sDate = null;
            string eDate = null;

            if (this.txtFromDate.Text.Trim() != string.Empty)
            {
                try
                {
                    sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(txtFromDate.Text).ToString()).ToString();

                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
                    return;

                }
            }
            if (this.txtToDate.Text.Trim() != string.Empty)
            {
                try
                {
                    eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text).ToString()).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }

            Result rst = EBBO.GetEBList(
                Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                pageSize,
                ddlStatus.SelectedValue, 
                txtTransactionID.Text.Trim(),
                sDate,
                eDate,
                User.Identity.Name,
                txtCRCCode.Text,
                ddlSorting.SelectedValue,
                ddlSortingExpression.SelectedValue,
                txtProjectID.Text.Trim()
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
                lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble( ViewState["TotalRows"])).ToString();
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
            pageSize = Convert.ToInt32(this.txtPageSize.Text);
            EBBO = new ExpenseBudgetBLL();
            if (!Page.IsPostBack)
            {
               
                if (UserRights == null)
                {
                    //if ((Session["UserName"] == null | Session["AuthToken"] == null | Request.Cookies["AuthToken"] == null))
                    //{
                    //    Response.Redirect("/Default.aspx");
                    //}

                    //if (!(Session["AuthToken"].ToString().Equals(Request.Cookies["AuthToken"].Value)))
                    //{
                    //    Response.Redirect("/Default.aspx");
                    //}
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
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }

                if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
                {
                    Response.Redirect("../default.aspx", true);
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;
                LoadStartUpData();
                this.fillGVList();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            pageSize = Convert.ToInt32(txtPageSize.Text.Trim());
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGVList();
        }
        protected void btnCreate_Click(object sender, EventArgs e)
        {
            Response.Redirect("ExpenseBudget.aspx?OperationMode=Add");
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
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            if (gvList.Rows.Count == 0) return;
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Expense_Budget_Report.xls"));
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

        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static string[] GetCRCCodeList(string prefixText, int count)
        {

            DataTable dt = null;
            DataView dv = null;
            List<string> suggestions = new List<string>();
            dt = (DataTable)HttpContext.Current.Session["CRC_Code"];

            if ((dt != null))
            {
                dv = dt.Copy().DefaultView;
                dv.RowFilter = "CRC_Code like  '%" + prefixText + "%' ";
                dv.Sort = "CRC_Code Asc";

                string c = prefixText;
                double Num = 0;
                bool isNum = double.TryParse(c, out Num);
                int indx = 0;

                foreach (DataRowView dvr in dv)
                {
                    if (indx <= count)
                    {
                        suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["CRC_Code"].ToString(), dvr["CRC_Code"].ToString()));
                        indx += 1;
                    }

                }
            }
            return suggestions.ToArray();
        }
    #endregion    

} 