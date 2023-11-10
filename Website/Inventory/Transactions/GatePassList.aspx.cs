using Inventory.InventoryBOL;
using InventoryData.BLL;
using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Inventory_Transactions_GatePassList : System.Web.UI.Page
{
    #region Declaration
    private clsSetup _cls;
    int pageSize;
    GatePassBO GPBO;
    int GatePassListFormID = 323;

    #endregion

    #region Procedures
    private void fillDDL()
    {
        try
        {
            this.fillddlOriginID("");
            this.fillddlPurposeID();
            this.fillddlItemIssueStatus();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    private void fillddlOriginID(string _OriginTypeID)
    {
        DataTable _dt;
        GPBO = new GatePassBO();
        try
        {
            Result rst = GPBO.GetOriginType(_OriginTypeID);
            _dt = rst.ResultSet.Tables[0];
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    private void fillddlStatus()
    {
        DataSet _dsTemp = new DataSet();
        try
        {
            if ((Session["DSTransactionStatus"] == null))
            {
                _dsTemp.ReadXml((Request.PhysicalApplicationPath + "Inventory\\xml\\TransactionStatus.xml"));
                // _dsTemp = CreateDataSetRow(_dsTemp, 0, "< All >")
                Session["DSTransactionStatus"] = _dsTemp;
            }

            _dsTemp = ((DataSet)(Session["DSTransactionStatus"]));
            ddlStatus.DataSource = _dsTemp.Tables[0];
            ddlStatus.DataMember = _dsTemp.Tables[0].TableName;
            ddlStatus.DataTextField = "Name";
            ddlStatus.DataValueField = "ID";
            ddlStatus.DataBind();
            // Me.ddlStatus.Items.Insert(0, New ListItem("< All >", "-1"))
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    private void fillddlItemIssueStatus()
    {
        DataSet _dsTemp = new DataSet();
        try
        {
            if ((Session["DSItemIssueStatus"] == null))
            {
                _dsTemp.ReadXml((Request.PhysicalApplicationPath + "Inventory\\xml\\ItemIssueStatus.xml"));
                // _dsTemp = CreateDataSetRow(_dsTemp, "0", "< All >")
                Session["DSItemIssueStatus"] = _dsTemp;
            }

            _dsTemp = ((DataSet)(Session["DSItemIssueStatus"]));
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    private void fillddlPurposeID()
    {
        DataTable _myTable;
        try
        {
            _myTable = _cls.QueryTable("select purpose_id \'ID\',Name from setup_Purpose_master order by 2");
            ddlPurposeID.DataSource = _myTable;
            ddlPurposeID.DataMember = _myTable.TableName;
            ddlPurposeID.DataTextField = "Name";
            ddlPurposeID.DataValueField = "Id";
            ddlPurposeID.DataBind();
            this.ddlPurposeID.Items.Insert(0, new ListItem("< All >", "0"));
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    private void fillGridView1(string Status)
    {
        DataSet _myDs;
        try
        {
            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;
            Result rst;
            string FromDate = null, ToDate = null;
            Nullable<Int32> OriginID;
            Nullable<Int32> TransactionID;
            Nullable<Int32> Returnable;
            string ItemID;
            string PreparedBy;
            if (string.IsNullOrEmpty(txtTransactionID.Text))
            {
                hdnTransactionID.Value = string.Empty;
            }
            if (!string.IsNullOrEmpty(hdnTransactionID.Value))
            {
                TransactionID = Convert.ToInt32(hdnTransactionID.Value);
            }
            else
            {
                TransactionID = null;
            }

            if (((txtOriginID.Text != null) && (hdnRequiredID.Value != "")))
            {
                OriginID = (Convert.ToInt32(hdnRequiredID.Value));
            }
            else
            {
                OriginID = null;
            }

            if ((((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)) && ((txtToDate.Text != "") && (txtToDate.Text.Length == 10))))
            {
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }
            else if (((txtFromDate.Text != "") && (txtFromDate.Text.Length == 10)))
            {
                ToDate = null;
                FromDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim()).ToString();
            }
            else if (((txtToDate.Text != "") && (txtToDate.Text.Length == 10)))
            {
                FromDate = null;
                ToDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()).ToString();
            }

            if (this.ddlReturnType.SelectedValue != "-1")
            {
                Returnable = Convert.ToInt32(this.ddlReturnType.SelectedValue);
            }
            else
            {
                Returnable = -1;
            }

            if (!string.IsNullOrEmpty(this.txtItem.Text))
            {
                ItemID = hdnItemName.Value;
            }
            else
            {
                ItemID = "-1";
            }

            if (!string.IsNullOrEmpty(this.txtPreparedByID.Text))
            {
                PreparedBy = hdnPreparedByID.Value;
            }
            else
            {
                PreparedBy = "-1";
            }

            rst = GPBO.GetGatePassListData(Convert.ToInt32(ViewState["startRowIndex"]), pageSize, GatePassListFormID, txtTransactionID.Text, Status, FromDate, ToDate, User.Identity.Name, ddlReturnType.SelectedValue, ddlOriginType.SelectedValue, txtOriginID.Text, ItemID, txtPreparedByID.Text, Convert.ToInt32(ddlCheckInCheckOut.SelectedValue));

            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                _myDs = rst.ResultSet;
                ViewState["TotalRows"] = _myDs.Tables[0].Rows[0]["Count"];
                pageSize = Convert.ToInt32(_myDs.Tables[0].Rows[0]["PageSize"]);
                // _myDs.Tables[1].Rows.Clear();
                if (Convert.ToInt64(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }

                Session["GVTransaction"] = _myDs.Tables[0];
                gvGatePass.DataSource = _myDs.Tables[0];
                gvGatePass.DataBind();
                this.setPages();
            }
            else
            {
                gvGatePass.DataSource = null;
                gvGatePass.DataBind();
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
            _myDs = null;
        }
    }
    private void setVisible()
    {
        ddlOriginType.Visible = true;
        ddlPurposeID.Visible = true;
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
    private void Page_Load(object sender, System.EventArgs e)
    {
        _cls = new clsSetup();
        GPBO = new GatePassBO();
        try
        {
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["InventoryUserRights"] == null))
                {
                    // FROM MASTER SETUP
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name.ToString(), Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
                            blnLogin = true;
                        }
                        else
                        {
                            blnLogin = false;
                        }
                    }
                }
                else
                {
                    blnLogin = true;
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You are not allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../default.aspx\'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["InventoryUserRights"])), GatePassListFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You aren\'t allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../Default.aspx\'</Script>");
                    return;
                }

                // fillddlTransaction()
                this.fillddlStatus();
                this.fillDDL();
                // setVisible()
                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;
                if ((Request.QueryString["Status"] == "Completed"))
                {
                    // ' Request.QueryString("PreparedBy") = 1 And 
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Delivered/Completed").Selected = true;
                    ddlStatus.Enabled = false;
                    //if (ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)))
                    //{
                    //    // ddlPreparedBy.SelectedValue = User.Identity.Name
                    //}

                }
                else if ((Request.QueryString["Status"] == "NextLevelAction"))
                {
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Pending Next Level Action").Selected = true;
                    ddlStatus.Enabled = false;
                    //if (ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)))
                    //{
                    //    // ddlPreparedBy.SelectedValue = User.Identity.Name
                    //}

                }

                this.fillGridView1(ddlStatus.SelectedValue);
                // If Convert.ToString(Request.QueryString("Update")) = 1 Then
                //     ddlTransaction.SelectedValue = Session("SelectedTransaction")
                //     ddlStatus.SelectedValue = Session("SelectedStatus")
                //     ViewState("startRowIndex") = Session("startRowIndex")
                //     ViewState("currentPageNumber") = Session("currentPageNumber")
                //     fillGridView1(ddlTransaction.SelectedValue, ddlStatus.SelectedValue)
                // End If
            }

        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }

    }
    protected void btnView_Click(object sender, System.EventArgs e)
    {
        try
        {
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGridView1(ddlStatus.SelectedValue);
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    protected void ddlOriginType_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        if ((ddlOriginType.SelectedIndex != 0))
        {
            Session["EmployeeORDepart"] = ddlOriginType.SelectedValue;
            fillddlOriginID(ddlOriginType.SelectedValue);
        }
        else
        {
            Session["EmployeeORDepart"] = null;
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = ((DataTable)Session["GVTransaction"]);
        pageSize = Convert.ToInt32(_dtTemp.Rows[0]["PageSize"]);
        switch (e.CommandName)
        {
            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;
                break;
            case "Previous":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) - 1);
                ViewState["startRowIndex"] = (((int)(ViewState["startRowIndex"])) - pageSize);
                break;
            case "Next":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
                ViewState["startRowIndex"] = (((int)(ViewState["startRowIndex"])) + pageSize);
                break;
            case "Last":
                ViewState["startRowIndex"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }
        this.fillGridView1(ddlStatus.SelectedValue);
    }
    //private int CalculateTotalPages(int totalrows)
    //{
    //    return ((totalrows / pageSize));
    //}

    private int CalculateTotalPages(double totalrows)
    {
        return (Convert.ToInt32(Math.Ceiling(totalrows / pageSize)));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            int TotalRows = this.CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"]));
            lbltotalPages.Text = this.CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());

            if (((Convert.ToInt32(lblCurrentPage.Text) == 0) || (Convert.ToInt32(TotalRows) == 0)))
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 1))
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;
                    if ((int.Parse(lbltotalPages.Text) > 0))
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

                if (Convert.ToInt32((ViewState["currentPageNumber"])) == TotalRows)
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
            lblerror.Text = ex.ToString();
        }

    }
    protected void btnCreate_Click(object sender, System.EventArgs e)
    {
        Response.Redirect("mrr.aspx", true);
    }
    protected void ibtnExport_Click(object sender, System.EventArgs e)
    {
        GridViewExportUtil.Export("MRRReport.xls", this.gvGatePass);
    }
    #endregion

    #region Web Methods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetEmplyeeORDepartmentList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        object requesttype = HttpContext.Current.Session["EmployeeORDepart"];
        TransactionStatusBusinessObject TSBO = new TransactionStatusBusinessObject();
        List<string> suggestions = new List<string>();
        if (!string.IsNullOrEmpty(requesttype.ToString()))
        {
            dt = TSBO.GetIssueListWebMethodData(requesttype.ToString()).ResultSet.Tables[3];
        }

        if (dt != null)
        {

            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Name Like  \'%" + (prefixText + "%\' "));
            dv.Sort = "Name Asc";
            string c = prefixText;
            double Num = 0;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["ID"].ToString() + (" | " + dvr["Name"].ToString())), dvr["ID"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetTransactionIDS(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        GatePassBO GPBO = new GatePassBO();
        Result result = GPBO.GetTransactionIDWebMethod("", HttpContext.Current.User.Identity.Name.ToString());
        dt = result.ResultSet.Tables[0];
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Transaction_ID like  \'%" + (prefixText + "%\'"));
            dv.Sort = "Transaction_ID Asc";
            string c = prefixText;
            double Num;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString(), dvr["ID"].ToString()));
                    indx++;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        GatePassBO GPBO = new GatePassBO();
        dt = GPBO.GetTransactionIDWebMethod("", HttpContext.Current.User.Identity.Name.ToString()).ResultSet.Tables[1];
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name like  \'%" + (prefixText + ("%\' OR Item_ID Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Item_Name Asc";
            string c = prefixText;
            double Num;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Item_Name"].ToString()), dvr["Item_Name"].ToString()));
                    indx++;
                }

            }

        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetPreparedBys(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        GatePassBO GPBO = new GatePassBO();
        dt = GPBO.GetTransactionIDWebMethod("", HttpContext.Current.User.Identity.Name.ToString()).ResultSet.Tables[2];
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("User_ID like  \'%"
                        + (prefixText + ("%\' OR Name Like \'%"
                        + (prefixText + "%\'"))));
            dv.Sort = "Name Asc";
            string c = prefixText;
            double Num;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString(), dvr["User_ID"].ToString()));
                    indx++;
                }
            }
        }

        return suggestions.ToArray();
    }

    #endregion
}