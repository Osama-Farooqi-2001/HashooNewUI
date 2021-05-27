using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CashMemorandumInvoiceList : System.Web.UI.Page
{
    #region Declaration
    int CashMemoInvoiceID = 324;
    int CashMemoInvoiceListID = 325;
    long SupplierID;
    CashMemorandumInvoiceBO CashMemoBO;
    int pageSize = 20;
    #endregion

    #region Procedures
    public void fillGVList()
    {
        string ItemID;
        string sDate = null, eDate = null;
        Nullable<Int32> SupplierID;
        Nullable<Int32> TransactionID;
        Nullable<Int32> POID;

        if (Request.QueryString["Status"] == "Completed")
        {
            ddlStatus.SelectedItem.Selected = false;
            ddlStatus.Items.FindByText("Paid").Selected = true;
            ddlStatus.Enabled = false;
        }
        else if (Request.QueryString["Status"] == "NextLevelAction")
        {
            ddlStatus.SelectedItem.Selected = false;
            ddlStatus.Items.FindByText("Pending Next Level Action").Selected = true;
            ddlStatus.Enabled = false;
        }

        //if (Request.QueryString["Status"] == "VendorNextLevelAction")
        //{
        //    ddlStatus.Items.Clear();
        //    ddlStatus.Items.Add("Vendor Next Pending");
        //    ddlStatus.Enabled = false;
        //    if (Session["Supplier_ID"] != string.Empty | Session["Supplier_ID"] != null)/* TODO Change to default(_) if this is not a reference type */
        //    {
        //        SupplierID = Convert.ToInt64(Session["Supplier_ID"]);
        //    }

        //}
        //if (Request.QueryString["Status"] == "VendorNextResolved")
        //{
        //    ddlStatus.Items.Clear();
        //    ddlStatus.Items.Add("Vendor Resolved");
        //    ddlStatus.Enabled = false;
        //    if (Session["Supplier_ID"] != string.Empty | Session["Supplier_ID"] != null)/* TODO Change to default(_) if this is not a reference type */
        //    {
        //        SupplierID = Convert.ToInt64(Session["Supplier_ID"]);
        //    }
        //}

        if (this.txtFromDate.Text.Trim() != string.Empty)
        {
            try
            {
                sDate = UtilityMethods.GetMDYFormat(this.txtFromDate.Text).ToString();
            }
            catch (Exception ex)
            {
                this.lblerror.Text = "Invalid From Date format!";
                this.lblerror.Visible = true; // ' temp
                return;
            }
        }
        if (this.txtToDate.Text.Trim() != string.Empty)
        {
            try
            {
                eDate = UtilityMethods.GetMDYFormat(this.txtToDate.Text).ToString();
            }
            catch (Exception ex)
            {
                this.lblerror.Text = "Invalid To Date format!";
                this.lblerror.Visible = true; // ' tmep
                return;
            }
        }
        if (!string.IsNullOrEmpty(this.hdnCashMemoInvTransactionID.Value))
        {
            TransactionID = Convert.ToInt32(this.hdnCashMemoInvTransactionID.Value);
        }
        else
        {
            TransactionID = null;
        }

        if (!string.IsNullOrEmpty(this.hdnSupplier.Value))
        {
            SupplierID = (Convert.ToInt32(this.hdnSupplier.Value));
        }
        else
        {
            SupplierID = null;
        }

        if (!string.IsNullOrEmpty(this.hdnSourceRefID.Value))
        {
            POID = Convert.ToInt32(this.hdnSourceRefID.Value);
        }
        else
        {
            POID = null;
        }


        if (this.txtItem.Text.Length > 0)
            ItemID = this.txtItem.Text.Substring(this.txtItem.Text.IndexOf("-- ") + 2).Trim();
        Result rst = CashMemoBO.GetCashMemoInvoiceList(
                                                        ddlStatus.SelectedItem.Text,
                                                        TransactionID,
                                                        SupplierID,
                                                        POID,
                                                        User.Identity.Name, 
                                                        eDate, 
                                                        sDate, 
                                                        this.hdnItem.Value == string.Empty ? "-1" : this.hdnItem.Value.ToString(), 
                                                        Convert.ToInt32(ViewState["startRowIndex"]), 
                                                        CashMemoInvoiceListID);

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
                return;

            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;

            ViewState["TotalRows"] = 1;//rst.ResultSet.Tables[1].Rows[0][0]; // rst.ResultSet.Tables[0).Rows.Count()

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                ViewState["currentPageNumber"] = 1;

            setPages();

            this.gvList.Visible = true;
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();

            this.lblerror.Text = "";
        }
        else
        {
            this.lblerror.Visible = true; // ' temp
            this.lblerror.Text = rst.Message.ToString();
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "First":
                {
                    ViewState["currentPageNumber"] = 1;
                    ViewState["startRowIndex"] = 0;
                    break;
                }

            case "Previous":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                    ViewState["startRowIndex"] = System.Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;
                    break;
                }

            case "Next":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                    ViewState["startRowIndex"] = System.Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;
                    break;
                }

            case "Last":
                {
                    ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                    ViewState["currentPageNumber"] = lbltotalPages.Text;
                    break;
                }
        }
        // 'Changes by owais 24-01-2018
        this.fillGVList();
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
            lblCurrentPage.Text = ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString();

            if (Convert.ToInt16(lblCurrentPage.Text) == 0 | Convert.ToInt32(lbltotalPages.Text) == 0)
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

                if (ViewState["currentPageNumber"].ToString() == lbltotalPages.Text)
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

    protected void Page_Load(object sender, System.EventArgs e)
    {
        pageSize = Convert.ToInt32(this.txtPageSize.Text);
        CashMemoBO = new CashMemorandumInvoiceBO();
        if (!Page.IsPostBack)
        {
            Session["UserName"] = User.Identity.Name;
            if (Session["InvoicingUserRights"] == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightsNew(User.Identity.Name);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        Session["InvoicingUserRights"] = rst.ResultSet.Tables[0];
                        // Session["UserName"] = rst.ResultSet.Tables[1].Rows[0)(0)
                        if (rst.ResultSet.Tables[1].Rows[0]["UserType"] == "S")
                        {
                            Session["UserType"] = "S";
                            Session["Supplier_ID"] = rst.ResultSet.Tables[1].Rows[0]["Supplier_ID"].ToString();
                        }
                        else
                            Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("../default.aspx", true);
                    }
                }
            }
            if (Session["UserType"] == "S")
            {
                dvSearchList.Visible = false;
                btnCreate.Visible = false;
                btnSearch.Visible = false;
            }
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGVList();
            // 'End If

            if (UtilityMethods.IsRightAllowed((DataTable)Session["InvoicingUserRights"], CashMemoInvoiceListID, "CanView") == false)
            {
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>");
                Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>");
            }

            if (UtilityMethods.IsRightAllowed((DataTable)Session["InvoicingUserRights"], CashMemoInvoiceID, "CanPrepare"))
            {
                this.btnCreate.Enabled = true;
                this.btnCreate.Visible = true;
            }
            else
            {
                this.btnCreate.Enabled = false;
                this.btnCreate.Visible = false;
            }
        }
    }

    protected void btnSearch_Click(object sender, System.EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;

        this.fillGVList();
    }

    protected void btnCreate_Click(object sender, System.EventArgs e)
    {
        Response.Redirect("CashMemorandumInvoice.aspx?OperationMode=Add");
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
    }
    protected void lbtnInvoiceTransactionID_Command(object sender, CommandEventArgs e)
    {
        var commandArg = e.CommandArgument.ToString().Split('&');
        Session["RoutingCashMemoID"] = Convert.ToInt64((Regex.Match(commandArg[0].ToString(), @"\d+").Value));
        Session["CashmemosentTo"] = commandArg[1].Substring(7, commandArg[1].Length - 7);
        ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "click", "window.open('CashMemorandumInvoice.aspx?OperationMode=Edit' ,'_blank')", true);
    }
    #endregion
}