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
            CheckBoxList1.DataSource = rst.ResultSet.Tables[1];
            CheckBoxList1.DataTextField = "Description";
            CheckBoxList1.DataBind();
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

            Result rst = EBBO.GetEBReport(sDate, eDate, txtCRCCode.Text, txtDescription.Text.Trim());

            //Result rst = EBBO.GetEBList(
            //    Convert.ToInt32(ViewState["startRowIndex"].ToString()),
            //    pageSize,
            //    ddlStatus.SelectedValue, 
            //    txtTransactionID.Text.Trim(),
            //    sDate,
            //    eDate,
            //    User.Identity.Name,
            //    this.txtCRCCode.Text,   
            //    ddlSorting.SelectedValue,
            //    ddlSortingExpression.SelectedValue,
            //    txtProjectID.Text.Trim()
            //    );
            if ((bool)rst.IsSuccessful)
            {
                if(rst.ResultSet.Tables[0].Rows.Count > 0){
                    object sumBudgetAmount = rst.ResultSet.Tables[0].Compute("SUM(Amount)", "");
                    object sumBudgetUtilized = rst.ResultSet.Tables[0].Compute("SUM(Budget_Utilized)", "");

                    long SUM_AMount = Convert.ToInt64(sumBudgetAmount) - Convert.ToInt64(sumBudgetUtilized);
                    long sumBudgetAmountCal = Convert.ToInt64(sumBudgetAmount);
                    long SUM_Budget_Utilized = Convert.ToInt64(sumBudgetUtilized);

                    //ViewState["SUM_AMount"]) = Convert.ToDecimal(sumBudgetAmount) - Convert.ToDecimal(sumBudgetUtilized);
                    //ViewState["sumBudgetAmount"] = Convert.ToDecimal(sumBudgetAmount);
                    //ViewState["SUM_Budget_Utilized"] = Convert.ToDecimal(sumBudgetUtilized);
                    ViewState["SUM_AMount"] = SUM_AMount;
                    ViewState["sumBudgetAmount"] = sumBudgetAmountCal;
                    ViewState["SUM_Budget_Utilized"] = SUM_Budget_Utilized;


                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];

                    this.gvReport.DataBind();

                    this.LblError.Text = "";
                }
                else
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = null;
                    this.gvReport.DataBind();
                }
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
            //pageSize = 20; // Convert.ToInt32(this.txtPageSize.Text);
            EBBO = new ExpenseBudgetBLL();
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
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }

                if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
                {
                    Response.Redirect("../default.aspx", true);
                }

                //ViewState["startRowIndex"] = 0;
                //ViewState["currentPageNumber"] = 0;
                LoadStartUpData();
                DateTime now = DateTime.Now;
                //var startDate = new DateTime(now.Year, now.Month, 1);
                var startDate = new DateTime(now.Year, 1, 1);
                var endDate = new DateTime(now.Year, 12, 31);
                txtFromDate.Text = startDate.ToString("dd/MM/yyyy");
                txtToDate.Text = endDate.ToString("dd/MM/yyyy");
             //   this.fillGVList();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //pageSize = Convert.ToInt32(txtPageSize.Text.Trim());
            //ViewState["startRowIndex"] = 0;
            //ViewState["currentPageNumber"] = 0;
            this.fillGVList();
        }
        
        protected void btnExcel_Click(object sender, ImageClickEventArgs e)
        {
            if (gvReport.Rows.Count == 0) return;
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "Expense_Budget_Report.xls"));
            Response.ContentType = "application/ms-excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);
            //Change the Header Row back to white color
            gvReport.HeaderRow.Style.Add("background-color", "#FFFFFF");
            //Applying stlye to gridview header cells
            for (int i = 0; i < gvReport.HeaderRow.Cells.Count; i++)
            {
                gvReport.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
                gvReport.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
                gvReport.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
            }
            int j = 1;
            //This loop is used to apply stlye to cells based on particular row
            foreach (GridViewRow gvrow in gvReport.Rows)
            {
                gvrow.BackColor = System.Drawing.Color.White;
                if (j <= gvReport.Rows.Count)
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
            gvReport.RenderControl(htw);
            Response.Write(sw.ToString());
            gvReport.AllowPaging = false;
            gvReport.DataBind();
            Response.End();
        }
        public override void VerifyRenderingInServerForm(Control control)
        {
            /* Verifies that the control is rendered */
        }

        protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string name = "";
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    name += CheckBoxList1.Items[i].Text + ",";
                }
            }
            txtDescription.Text = name;
        }
    #endregion    

    #region "WebServices"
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