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

public partial class Supplier_Reports_MasterSupplierRequestReport : System.Web.UI.Page
{
    #region Declaration
    int FORMID = 403;
    //private MasterSupplierRequestReportBO MSSR;
    private MasterSupplierSetupReportBO MSSR;
    private int pageSize = 30;
    #endregion

    #region Procedure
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
        Result rst = MSSR.GetStartUpReportData();

        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[0];
        HttpContext.Current.Session["LastSentTo"] = rst.ResultSet.Tables[2];

        ddlPendingAction.DataSource = rst.ResultSet.Tables[1];
        ddlPendingAction.DataValueField = "Reason_ID";
        ddlPendingAction.DataTextField = "Reason_Name";
        ddlPendingAction.DataBind();
        ddlPendingAction.Items.Insert(0, new ListItem("All", "-1"));

        ddlProperty.DataSource = rst.ResultSet.Tables[3];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));
    }

    private void fillGVList()
    {
        string sDate, eDate = string.Empty;

        string SupplierName = (txtSupplierName.Text.Trim() == string.Empty ? "-1" : txtSupplierName.Text.Trim());
        string NTNo = (txtNtNo.Text.Trim() == string.Empty ? "-1" : txtNtNo.Text.Trim());
        string COA_Code = (txtSupplierCOACode.Text.Trim() == string.Empty ? "-1" : txtSupplierCOACode.Text.Trim());
        string UserId = (txtUserID.Text.Trim() == string.Empty ? "-1" : txtUserID.Text.Trim());
        string PrimaryEmail = (txtPrimaryEmail.Text.Trim() == string.Empty ? "-1" : txtPrimaryEmail.Text.Trim());
        string TransactionId = (txtTransactionID.Text.Trim() == string.Empty ? "-1" : txtTransactionID.Text.Trim());
        string PreparedBy = (txtPreparedBy.Text.Trim() == string.Empty ? hdnPreparedBy.Value = string.Empty : hdnPreparedBy.Value);
        string LastSentTo = (txtSentTo.Text.Trim() == string.Empty ? hdnSentTo.Value = string.Empty : hdnSentTo.Value);

        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {                
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            sDate = string.Empty;
        }

        if ((this.txtToDate.Text.Trim() != String.Empty))
        {
            try
            {               
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }

        }
        else
        {
            eDate = string.Empty;
        }

        Result rst = MSSR.GETMSSR_Request_Report(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize, SupplierName, NTNo, COA_Code, UserId, PrimaryEmail, TransactionId, ddlStatus.SelectedValue, ddlLastApproved.SelectedValue, PreparedBy, LastSentTo, sDate, eDate, ddlPendingAction.SelectedValue, Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(AppUtility.SelectedCompanyID));

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                this.gvList.DataSource = null;
                this.gvList.DataBind();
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

            ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];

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

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        //MSSR = new MasterSupplierRequestReportBO();
        MSSR = new MasterSupplierSetupReportBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FORMID);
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
            if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            LoadStartUpData();            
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
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        string sDate, eDate = string.Empty;

        string SupplierName = (txtSupplierName.Text.Trim() == string.Empty ? "-1" : txtSupplierName.Text.Trim());
        string NTNo = (txtNtNo.Text.Trim() == string.Empty ? "-1" : txtNtNo.Text.Trim());
        string COA_Code = (txtSupplierCOACode.Text.Trim() == string.Empty ? "-1" : txtSupplierCOACode.Text.Trim());
        string UserId = (txtUserID.Text.Trim() == string.Empty ? "-1" : txtUserID.Text.Trim());
        string PrimaryEmail = (txtPrimaryEmail.Text.Trim() == string.Empty ? "-1" : txtPrimaryEmail.Text.Trim());
        string TransactionId = (txtTransactionID.Text.Trim() == string.Empty ? "-1" : txtTransactionID.Text.Trim());
        string PreparedBy = (txtPreparedBy.Text.Trim() == string.Empty ? hdnPreparedBy.Value = string.Empty : hdnPreparedBy.Value);
        string LastSentTo = (txtSentTo.Text.Trim() == string.Empty ? hdnSentTo.Value = string.Empty : hdnSentTo.Value);

        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            sDate = string.Empty;
        }

        if ((this.txtToDate.Text.Trim() != String.Empty))
        {
            try
            {
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            eDate = string.Empty;
        }

        Result rst = MSSR.GetMSSRRequestReportExcel(SupplierName, NTNo, COA_Code, UserId, PrimaryEmail, TransactionId, ddlStatus.SelectedValue, ddlLastApproved.SelectedValue, PreparedBy, LastSentTo, sDate, eDate, ddlPendingAction.SelectedValue, Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(AppUtility.SelectedCompanyID));

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                return;
            }

            GridViewExportUtil.Export(rst.ResultSet.Tables[0], User.Identity.Name + "-" + "SupplierReport.xls");
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    #endregion

    #region WebMethods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Employees"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString() + " | " + dvr["User_ID"].ToString(), dvr["User_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetSentToList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["LastSentTo"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["Employee_Name"].ToString(), dvr["Employee_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    #endregion
}