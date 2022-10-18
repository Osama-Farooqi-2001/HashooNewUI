using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using Procurement_Lib.BAL;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.Security;
using System.Text.RegularExpressions;

public partial class MasterCatalogueList : System.Web.UI.Page
{
    #region Declaration

    private BPO_BAL BPOBAL;
    int BPOListFormID = 392;
    int BPOFormID = 390;
    int pageSize;
    int SupplierID;
    
    #endregion

    #region Procedures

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
            lbltotalPages.Text = CalculateTotalPages(Convert.ToInt32(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());
            if ((Convert.ToInt32(lblCurrentPage.Text) == 0) || (Convert.ToInt32(lbltotalPages.Text) == 0))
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
            lblerror.Text = ex.ToString();
        }

    }

    private void fillGridView1()
    {
        try
        {
            string FromDate = null, ToDate = null, TransactionID,SupplierName;
            Result rst;

            if (!string.IsNullOrEmpty(Request.QueryString["Status"]))
            {
                if (Request.QueryString["Status"].ToString().Trim() == "NextLevelAction")
                {
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Pending Next Level Action").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.SelectedValue = "2";
                }

                if (Request.QueryString["Status"].ToString().Trim() == "Completed")
                {
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Delivered/Completed").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.SelectedValue = "3";
                }

                if ((Request.QueryString["Status"].ToString().Trim() == "VendorPending"))
                {
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Vendor Pending").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.SelectedValue = "5";
                    if (((Session["Supplier_ID"] != String.Empty) || (Session["Supplier_ID"] != null)))
                    {
                        SupplierID = Convert.ToInt32(Session["Supplier_ID"]);
                    }
                }

                if ((Request.QueryString["Status"].ToString().Trim() == "VendorResolved"))
                {
                    ddlStatus.SelectedItem.Selected = false;
                    ddlStatus.Items.FindByText("Vendor Resolved").Selected = true;
                    ddlStatus.Enabled = false;
                    ddlStatus.SelectedValue = "6";
                    if (((Session["Supplier_ID"] != String.Empty) || (Session["Supplier_ID"] != null)))
                    {
                        SupplierID = Convert.ToInt32(Session["Supplier_ID"]);
                    }
                }
            }

            TransactionID = !string.IsNullOrEmpty(txtBPOID.Text) ? txtBPOID.Text : "-1";
            SupplierName = !string.IsNullOrEmpty(txtSupplier.Text) ? txtSupplier.Text : "-1";

            rst = BPOBAL.BPOListData(ddlStatus.SelectedValue, TransactionID, User.Identity.Name, Convert.ToInt32(ViewState["startRowIndex"]), SupplierName);

            if ((rst.ResultSet.Tables[0].Rows.Count == 0))
            {
                gvBPOList.DataSource = rst.ResultSet.Tables[0];
                gvBPOList.DataBind();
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
            pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            {
                ViewState["currentPageNumber"] = 1;
            }

            setPages();
            Session["GVTransaction"] = rst.ResultSet.Tables[0];
            gvBPOList.DataSource = rst.ResultSet.Tables[0];
            gvBPOList.DataBind();
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {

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
                ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] - pageSize);
                break;
            case "Next":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
                ViewState["startRowIndex"] = ((int)ViewState["startRowIndex"] + pageSize);
                break;
            case "Last":
                ViewState["startRowIndex"] = (pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1));
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }
        fillGridView1();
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
    private void fillddlStatus()
    {
        DataSet _dsTemp = new DataSet();
        try
        {
            //if (Session["DSTransactionStatus"] == null)
            //{
            //    _dsTemp.ReadXml(Request.PhysicalApplicationPath + @"Inventory\xml\TransactionStatus.xml");
            //    Session["DSTransactionStatus"] = _dsTemp;
            //}

            //_dsTemp = (DataSet)Session["DSTransactionStatus"];
            //ddlStatus.DataSource = _dsTemp.Tables[0];
            //ddlStatus.DataMember = _dsTemp.Tables[0].TableName;
            //ddlStatus.DataTextField = "Name";
            //ddlStatus.DataValueField = "ID";
            //ddlStatus.DataBind();

            //if ((Request.QueryString["Status"] == "VendorPending"))
            //{
                //ddlStatus.Items.Clear();
                //ddlStatus.Items.Add("VendorPending");
            //    if (((Session["Supplier_ID"] != string.Empty) || (Session["Supplier_ID"] != null)))
            //    {
            //        SupplierID = Convert.ToInt32(Session["Supplier_ID"]);
            //    }
            //}

            //if ((Request.QueryString["Status"] == "VendorResolved"))
            //{
            //    ddlStatus.Items.Clear();
                //ddlStatus.Items.Add("VendorResolved");
                //if (((Session["Supplier_ID"] != string.Empty) || (Session["Supplier_ID"] != null)))
                //{
                //    SupplierID = Convert.ToInt32(Session["Supplier_ID"]);
                //}

            //}
            this.ddlStatus.SelectedValue = "1";
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void DataUpload()
    {
        fillddlStatus();
    }
    private void Page_Load(object sender, System.EventArgs e)
    {
        LoginBusinessObject userBO = new LoginBusinessObject();
        BPOBAL = new BPO_BAL();
        var rst1 = new Result();
        try
        {
            if (!Page.IsPostBack)
            {
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["ProcurementUserRights"] == null))
                {
                    // FROM MASTER SETUP

                    Result rst = userBO.GetUserRightsNew(User.Identity.Name.ToString());
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["ProcurementUserRights"] = rst.ResultSet.Tables[0];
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
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page.')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if ((UtilityMethods.IsRightAllowed(((DataTable)(Session["ProcurementUserRights"])), BPOListFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page.')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>");
                    return;
                }

                if (UtilityMethods.IsRightAllowed((DataTable)Session["ProcurementUserRights"], BPOFormID, "CanPrepare"))
                {
                    this.btnCreate.Enabled = true;
                }
                else
                {
                    this.btnCreate.Enabled = false;
                }

                if ((Session["UserType"].ToString() == "S"))
                {
                    dvBPO.Visible = false;
                    btnView.Visible = false;
                    btnCreate.Visible = false;
                }

                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;

                DataUpload();
                fillGridView1();
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = (lblerror.Text + ex.ToString());
        }
    }
    protected void btnCreate_Click(object sender, EventArgs e)
    {
        Response.Redirect("CreateMasterCatalogue.aspx?OperationMode=Add");
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        fillGridView1();
    }
    #endregion
}