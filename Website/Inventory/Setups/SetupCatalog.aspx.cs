using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using InventoryData.BLL;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class SetupCatalog : System.Web.UI.Page
{
    #region Declaration
    int FormID = 332;
    private CatalogBO CBO;
    #endregion

    #region Procedure

    public void LoadItemDetailGrid(DataTable dtItemDetail)
    {
        this.gvCatalogItemDetail.Visible = true;

        if (dtItemDetail.Rows.Count == 0)
        {
            dtItemDetail.Rows.Add(dtItemDetail.NewRow());
            //; // add empty row
            this.gvCatalogItemDetail.DataSource = dtItemDetail;
            //'gvItemDetail.Columns(26).Visible = False
            this.gvCatalogItemDetail.DataBind();
            this.gvCatalogItemDetail.Rows[0].Visible = false;
            this.gvCatalogItemDetail.Rows[0].Controls.Clear();
            this.gvCatalogItemDetail.Rows[0].Cells.Clear();
        }
        else
        {
            this.gvCatalogItemDetail.DataSource = dtItemDetail;
            this.gvCatalogItemDetail.DataBind();
            //this.gvCatalogItemDetail.Rows[0].Cells[0].Enabled = false;
        }

        ViewState["Catalog_Item_Detail_ID"] = dtItemDetail.Rows[dtItemDetail.Rows.Count - 1]["Catalog_Item_Detail_ID"];        

        if (string.IsNullOrEmpty(ViewState["Catalog_Item_Detail_ID"].ToString()))
        {
            ViewState["Catalog_Item_Detail_ID"] = 0;
        }
    }

    public DataTable CreateCatalogItemDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("SNO");
        dt.Columns.Add("Catalog_Item_Detail_ID");
        dt.Columns.Add("Catalog_ID");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Item_Name");
        dt.Columns.Add("Description");
        dt.Columns.Add("Unit_Price");
        dt.Columns.Add("Days");
        dt.Columns.Add("ItemIsActive");        
        return dt;
    }

    public void LoadCatalogItemDetail(DataTable dtLoadCatalogItemDetail)
    {
        this.gvCatalogItemDetail.Visible = true;

        if (dtLoadCatalogItemDetail.Rows.Count == 0)
        {
            dtLoadCatalogItemDetail.Rows.Add(dtLoadCatalogItemDetail.NewRow());
            //; // add empty row
            this.gvCatalogItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvCatalogItemDetail.DataBind();
            this.gvCatalogItemDetail.Rows[0].Visible = false;
            this.gvCatalogItemDetail.Rows[0].Controls.Clear();
            this.gvCatalogItemDetail.Rows[0].Cells.Clear();             
        }
        else
        {
            this.gvCatalogItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvCatalogItemDetail.DataBind();                      
        }

        ViewState["CatalogItemDetailID"] = dtLoadCatalogItemDetail.Rows[dtLoadCatalogItemDetail.Rows.Count - 1]["Catalog_Item_Detail_ID"];

        if (string.IsNullOrEmpty(ViewState["CatalogItemDetailID"].ToString()))
        {
            ViewState["CatalogItemDetailID"] = 0;
        }
    }

    public void ClearFileds()
    {        
        txtCatalogID.Text = string.Empty;
        txtCatalogTitle.Text = string.Empty;
        txtQuotationID.Text = string.Empty;
        chkIsActive.Checked = true;
        txtBranch.Text = string.Empty;
        txtComments.Text = string.Empty;
        EffectiveDate.Text = string.Empty;
        ValidityTextBox.Text = string.Empty;
        lblError.Text = string.Empty;
        ddlSupplier.SelectedValue = string.Empty;
        ddlBranches();
        gvCatalog.Visible = false;
        Session["ItemDetailGrid"] = CreateItemDetailGrid();
        LoadItemDetailGrid(Session["ItemDetailGrid"] as DataTable);
    }

    public void LoadStartupData()
    {
        Result rst = CBO.GetStartUpData();
        ddlSupplier.DataSource = rst.ResultSet.Tables[0];
        ddlSupplier.DataValueField = "Supplier_ID";
        ddlSupplier.DataTextField = "Supplier_Name";
        ddlSupplier.DataBind();
        ddlSupplier.Items.Insert(0, new ListItem("--Select--", ""));
        Session["AMRAttachmentTypeTable"] = rst.ResultSet.Tables[1];
    }

    public void ddlBranches()
    {
        Result rst = CBO.GetddlBranches(Convert.ToInt32(AppUtility.SelectedCompanyID));

        cblBranch.DataSource = rst.ResultSet.Tables[0];
        cblBranch.DataValueField = "Branch_ID";
        cblBranch.DataTextField = "Branch_Name";
        cblBranch.DataBind();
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

    public void fillCatalogItemDetail()
    {
        Result rst = CBO.GetCatalogItemDetailData(Convert.ToInt64(txtCatalogID.Text.Trim()));

        if ((bool)rst.IsSuccessful)
        {
            this.gvCatalogItemDetail.Visible = true;

            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                rst.ResultSet.Tables[0].Rows.Add(rst.ResultSet.Tables[0].NewRow());
                //; // add empty row
                this.gvCatalogItemDetail.DataSource = rst.ResultSet.Tables[0];
                this.gvCatalogItemDetail.DataBind();
                this.gvCatalogItemDetail.Rows[0].Visible = false;
                this.gvCatalogItemDetail.Rows[0].Controls.Clear();
                this.gvCatalogItemDetail.Rows[0].Cells.Clear();
            }
            else
            {
                //ViewState["Grand_Total_Labor_Charges"] = rst.ResultSet.Tables[0].Rows[0]["Total_Charges"];
                this.gvCatalogItemDetail.DataSource = rst.ResultSet.Tables[0];
                this.gvCatalogItemDetail.DataBind();
            }

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {

        CBO = new CatalogBO();
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightsNew(User.Identity.Name);

        if (!IsPostBack)
        {
            if (UserRights == null)
            {
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];

                        if (UserRights != null)
                        {
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                btnSave.Visible = false;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                            {
                                Response.Redirect("../default.aspx", true);
                            }
                        }
                        else
                        {
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }
            }

            Session["AttachmentDetailTable"] = CreateAMRAttachmentDetailTable();
            LoadAMRAttachmentDetail(Session["AttachmentDetailTable"] as DataTable);

            Session["ItemDetailGrid"] = CreateItemDetailGrid();
            LoadItemDetailGrid(Session["ItemDetailGrid"] as DataTable);

            var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = false;
            ddlBranches();
            LoadStartupData();
        }

    }

    protected void cblBranch_TextChanged(object sender, EventArgs e)
    {

        List<string> values = new List<string>();
        foreach (ListItem lst in cblBranch.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }

        }

        txtBranch.Text = String.Join(",", values.ToArray());

    }

    public DataTable CreateAMRAttachmentDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("CAT_Attachment_Detail_ID");
        dt.Columns.Add("CATALOG_ID");
        dt.Columns.Add("Catalog_Attachment_Type_ID");
        dt.Columns.Add("Attachment");
        // dt.Columns.Add("Transaction_ID");
        dt.Columns.Add("Attachment_Ref_No");
        dt.Columns.Add("CAT_Attachment_Type_Name");

        return dt;

    }

    public DataTable CreateItemDetailGrid()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Catalog_Item_Detail_ID");
        dt.Columns.Add("CATALOG_ID");
        dt.Columns.Add("ITEM_ID");
        dt.Columns.Add("DESCRIPTION");
        // dt.Columns.Add("Transaction_ID");
        dt.Columns.Add("UNIT_PRICE");
        dt.Columns.Add("DAYS");
        dt.Columns.Add("ITEMISACTIVE");
        dt.Columns.Add("PREPAREDBYID");
        dt.Columns.Add("DEACTIVATIONREASON");
        dt.Columns.Add("Item_Name");
        return dt;
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {      
        string[] _ReturnValue = null;
        Result rst;
        string _RetVal = null;
        try
        {
            if (string.IsNullOrEmpty(this.txtCatalogID.Text))
            {

                Page.Validate();

                if (Page.IsValid == true)
                {
                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    if (EffectiveDate > ValidityTextBox) {
                        lblError.Text = "Effective date must be greater than Validity date";
                        return;
                    }
                    lblError.Text = "";
                    CBO.CatalogTitle = this.txtCatalogTitle.Text.Trim();
                    CBO.QuotationID = this.txtQuotationID.Text.Trim();
                    CBO.SupplierID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.IsActive = this.chkIsActive.Checked;
                    CBO.PreparedBy = AppUtility.GetEmployeeID;
                    CBO.PreparedDate = DateTime.Now;
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.ValidityDate = ValidityTextBox;
                    CBO.EffectiveDate = EffectiveDate;
                    CBO.Comments = txtComments.Text.Trim();
                    rst = CBO.InsertRecord(AppUtility.GetEmployeeID.ToString(), (DataTable)Session["AttachmentDetailTable"], (DataTable)Session["ItemDetailGrid"]);

                    if ((bool)rst.IsSuccessful)
                    {
                        Session["ItemDetailGrid"] = null;
                        Session["AttachmentDetailTable"] = null;

                        Session["AttachmentDetailTable"] = CreateAMRAttachmentDetailTable();
                        LoadAMRAttachmentDetail(Session["AttachmentDetailTable"] as DataTable);

                        Session["ItemDetailGrid"] = CreateItemDetailGrid();
                        LoadItemDetailGrid(Session["ItemDetailGrid"] as DataTable);
                        ClearFileds();
                        lblError.Text = "Record has been saved successfully.";
                        return;
                    }
                    else
                    {
                        lblError.Text = "Error is occurred Please contact to administrator.";
                        return;
                    }
                }
            }
            else if (!string.IsNullOrEmpty(this.txtCatalogID.Text))
            {
                Page.Validate();

                if (Page.IsValid == true)
                {
                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    CBO.CatalogID = Convert.ToInt32(txtCatalogID.Text);
                    CBO.CatalogTitle = this.txtCatalogTitle.Text.Trim();
                    CBO.QuotationID = this.txtQuotationID.Text.Trim();
                    CBO.SupplierID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.IsActive = this.chkIsActive.Checked;
                    CBO.ModifiedBy = AppUtility.GetEmployeeID;
                    CBO.ModifiedDate = DateTime.Now;
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.ValidityDate = ValidityTextBox;
                    CBO.EffectiveDate = EffectiveDate;
                    CBO.Comments = txtComments.Text.Trim();

                    _RetVal = CBO.UpdateRecord(AppUtility.GetEmployeeID.ToString(), (DataTable)Session["AttachmentDetailTable"], (DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"]);

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = "Error is occurred Please contact to administrator.";
                        return;
                    }
                    else
                    {
                        Session["ItemDetailGrid"] = null;
                        Session["AttachmentDetailTable"] = null;

                        Session["AttachmentDetailTable"] = CreateAMRAttachmentDetailTable();
                        LoadAMRAttachmentDetail(Session["AttachmentDetailTable"] as DataTable);

                        Session["ItemDetailGrid"] = CreateItemDetailGrid();
                        LoadItemDetailGrid(Session["ItemDetailGrid"] as DataTable);
                        ClearFileds();
                        lblError.Text = "Record has been updated successfully.";
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
        finally
        {
        }
    }
     
    protected void gvCatalogItemDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {        
        if (e.CommandName.Equals("Add"))
        {
            lblError.Text = "";
            TextBox txtitem = (TextBox)this.gvCatalogItemDetail.FooterRow.FindControl("txtitem");
            TextBox txtDescription = (TextBox)this.gvCatalogItemDetail.FooterRow.FindControl("txtDescription");
            TextBox txtUnitPrice = (TextBox)this.gvCatalogItemDetail.FooterRow.FindControl("txtUnitPrice");
            TextBox txtDays = (TextBox)this.gvCatalogItemDetail.FooterRow.FindControl("txtDays");
            CheckBox ItemIsActive = (CheckBox)this.gvCatalogItemDetail.FooterRow.FindControl("ItemIsActive");
            TextBox DeactivationReason = (TextBox)this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason");

            RequiredFieldValidator rfvUnitAdd = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvUnitAdd");
            RequiredFieldValidator rfvItemAdd = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvItemAdd");
            RequiredFieldValidator rfvDays = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvDaysAdd");

            rfvUnitAdd.Enabled = true;
            rfvDays.Enabled = true;
            rfvItemAdd.Enabled = true;

            Page.Validate("Users_Practice");
            if (Page.IsValid == true)
            {
                if (txtUnitPrice.Text == "" || txtDays.Text == "" || txtitem.Text == "")
                {
                    lblError.Text = "Item / Article Name, Unit Price & Delivery Lead Time (Days) is required.";
                    return;
                }
                string[] splitChar = new string[3];
                splitChar[0] = " --- ";
                string[] item = txtitem.Text.Split(splitChar, System.StringSplitOptions.None);

                DataTable dt = (DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"];
                if (this.gvCatalogItemDetail.Rows[0].Visible == false)
                {
                    dt.Rows.Clear();
                }

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string dtItems = dt.Rows[i]["ITEM_ID"].ToString();
                        if (dtItems == item[0].ToString())
                        {
                            lblError.Text = "The same item is already available in this catalogue.";
                            lblError.Focus();
                            return;
                        }
                    }
                }
                DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);

                DateTime ValidityDate = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                Result aa = this.CBO.GetValidDateValue(EffectiveDate, item[0].Trim(), ValidityDate, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue));
                if (aa.ResultSet.Tables[0].Rows.Count > 0)
                {
                    lblError.Text = "The same item is already available in another catalogue with same supplier, same effective date or in same property.";
                    return;

                }
                string CheckedStatus = "";
                if (chkIsActive.Checked)
                {
                    CheckedStatus = "Yes";
                }
                else
                {
                    CheckedStatus = "No";
                }
                DataRow dr = dt.NewRow();
                lblError.Text = "";
                dr["Catalog_Item_Detail_ID"] = Convert.ToInt32(ViewState["Catalog_Item_Detail_ID"]) + 1;
                dr["ITEM_ID"] = item[0].Trim();
                dr["DESCRIPTION"] = txtDescription.Text.Trim();//.Substring(0,2000);
                dr["UNIT_PRICE"] = txtUnitPrice.Text.Trim();
                dr["DAYS"] = txtDays.Text.Trim();
                dr["ITEMISACTIVE"] = CheckedStatus;
                dr["PREPAREDBYID"] = AppUtility.GetEmployeeID;
                dr["DEACTIVATIONREASON"] = DeactivationReason.Text.Trim();
                dr["Item_Name"] = txtitem.Text.Trim();

                dt.Rows.Add(dr);
                dt.AcceptChanges();
                ViewState["Catalog_Item_Detail_ID"] = Convert.ToInt64(ViewState["Catalog_Item_Detail_ID"]) + 1;
                Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"] = dt;
                this.gvCatalogItemDetail.DataSource = dt;
                this.gvCatalogItemDetail.ShowFooter = true;
                this.gvCatalogItemDetail.DataBind();
                var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
                temp.Enabled = false;

            }
        }
    }

    protected void gvCatalogItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = (DataTable)Session[txtCatalogID.Text.Trim() +"ItemDetailGrid"];
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"] = dt;
        this.LoadCatalogItemDetail(dt);

        var chk = (CheckBox)(this.gvCatalogItemDetail.FooterRow.FindControl("ItemIsActive"));
        if (Convert.ToBoolean(chk.Checked) == false)
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = true;
        }
        else
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = false;
        }
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {

        Result rst = CBO.GetCatalogMasterData(this.txtCatalogTitleSearch.Text.Trim(),Convert.ToInt32(AppUtility.GetEmployeeID));

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }

            this.gvCatalog.Visible = true;
            this.gvCatalog.DataSource = rst.ResultSet.Tables[0];
            this.gvCatalog.DataBind();

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = "No records found.";
        }
    }

    protected void gvCatalog_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        GridViewRow row = gvCatalog.SelectedRow;

        this.txtCatalogID.Text = row.Cells[1].Text;
        this.txtCatalogTitle.Text = row.Cells[3].Text;
        this.txtQuotationID.Text = row.Cells[4].Text;

        this.ddlSupplier.SelectedValue = row.Cells[5].Text;
        this.ddlSupplier.SelectedItem.Text = row.Cells[6].Text;
        this.EffectiveDate.Text = row.Cells[7].Text; 

        this.ValidityTextBox.Text = row.Cells[8].Text;
       
        this.chkIsActive.Checked = (row.Cells[10].Text == "Yes" ? true : false);
        this.txtComments.Text = row.Cells[9].Text == "&nbsp;" ? "" : row.Cells[10].Text;

        Result rst = CBO.GetCatalogItemDetailData(Convert.ToInt64(txtCatalogID.Text.Trim()));
        Result rst1 = CBO.GetCatalogMappingData(Convert.ToInt32(txtCatalogID.Text.Trim()), Convert.ToInt32(AppUtility.SelectedCompanyID));

        for (int i = 0; i < rst1.ResultSet.Tables[0].Rows.Count; i++)
        {
            if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[i][4]) == true && Convert.ToString(rst1.ResultSet.Tables[0].Rows[i][2]) == "Yes")
            {
                cblBranch.Items[i].Selected = true;
                var BranchName = rst1.ResultSet.Tables[0].Rows[i][3].ToString();
                values.Add(BranchName.ToString());
            }
            else
            {
                cblBranch.Items[i].Selected = false;
            }
        }

        txtBranch.Text = String.Join(",", values.ToArray());

        if (rst.ResultSet.Tables[0].Rows.Count == 0)
        {
            Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"] = CreateItemDetailGrid();
            LoadItemDetailGrid((DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"]);
        }

        else
        {
            Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"] = rst.ResultSet.Tables[0];
            LoadItemDetailGrid(rst.ResultSet.Tables[0]);
            var chk = (CheckBox)(this.gvCatalogItemDetail.FooterRow.FindControl("ItemIsActive"));
            if (Convert.ToBoolean(chk.Checked) == false)
            {
                var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
                temp.Enabled = true;
            }
            else
            {
                var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
                temp.Enabled = false;
            }
            Session["AttachmentDetailTable"] = rst.ResultSet.Tables[1];
            LoadAMRAttachmentDetail(rst.ResultSet.Tables[1]);
        }
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFileds();
    }

    protected void gvCatalog_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[9].Visible = true;
        }

        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[4].Visible = false;
            e.Row.Cells[9].Visible = true;
        }

    }

    protected void ItemIsActive_CheckedChanged(object sender, EventArgs e)
    {
        var chk = (CheckBox)(this.gvCatalogItemDetail.FooterRow.FindControl("ItemIsActive"));
        if (Convert.ToBoolean(chk.Checked) == false)
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = true;
        }
        else
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = false;
        }

    }

    protected void chkItemIsActive_CheckedChanged(object sender, EventArgs e)
    {
        if (this.gvCatalogItemDetail.EditIndex != -1)
        {
            var chk = (CheckBox)(this.gvCatalogItemDetail.Rows[gvCatalogItemDetail.EditIndex].FindControl("chkItemIsActive"));

            if (Convert.ToBoolean(chk.Checked) == false)
            {
                var temp = (TextBox)(this.gvCatalogItemDetail.Rows[gvCatalogItemDetail.EditIndex].FindControl("DeactivationReasons"));
                temp.Enabled = true;
            }
            else
            {
                var temp = (TextBox)(this.gvCatalogItemDetail.Rows[gvCatalogItemDetail.EditIndex].FindControl("DeactivationReasons"));
                temp.Enabled = false;
            }
        }
    }

    protected void gvCatalogItemDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {

        int index = e.RowIndex;
        TextBox txtitem = (TextBox)this.gvCatalogItemDetail.Rows[index].FindControl("txtitem");
        TextBox txtDescription = (TextBox)this.gvCatalogItemDetail.Rows[index].FindControl("txtDescription");
        TextBox txtUnitPrice = (TextBox)this.gvCatalogItemDetail.Rows[index].FindControl("txtUnitPrice");
        TextBox txtDays = (TextBox)this.gvCatalogItemDetail.Rows[index].FindControl("edittxtDays");
        CheckBox ItemIsActive = (CheckBox)this.gvCatalogItemDetail.Rows[index].FindControl("chkItemIsActive");
        TextBox DeactivationReasons = (TextBox)this.gvCatalogItemDetail.Rows[index].FindControl("DeactivationReasons");
        RequiredFieldValidator rfvUnitAdd = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvUnitAdd");
        RequiredFieldValidator rfvItemAdd = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvItemAdd");
        RequiredFieldValidator rfvDays = (RequiredFieldValidator)this.gvCatalogItemDetail.FooterRow.FindControl("rfvDaysAdd");

        rfvUnitAdd.Enabled = true;
        rfvDays.Enabled = true;
        rfvItemAdd.Enabled = true;
        Page.Validate("SetupCatalog");
        if (Page.IsValid == true)
        {

            ViewState["Catalog_Item_Detail_ID"] = this.gvCatalogItemDetail.DataKeys[e.RowIndex].Values[0].ToString();
            DataTable dt = (DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"];

            DataRow[] dr = dt.Select("Catalog_Item_Detail_ID=" + ViewState["Catalog_Item_Detail_ID"]);

            dr[0]["DAYS"] = txtDays.Text.Trim();
            dr[0]["DEACTIVATIONREASON"] = DeactivationReasons.Text.Trim();
            dr[0]["ItemIsActive"] = ItemIsActive.Checked == false ? "No" : "Yes";
            dt.AcceptChanges();

            this.gvCatalogItemDetail.ShowFooter = true;
            this.gvCatalogItemDetail.EditIndex = -1;
            this.gvCatalogItemDetail.DataSource = dt;
            this.gvCatalogItemDetail.DataBind();
        }
    }

    protected void gvCatalogItemDetail_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int index = e.NewEditIndex;
        DataTable dt = (DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"];
        this.gvCatalogItemDetail.ShowFooter = false;
        this.gvCatalogItemDetail.EditIndex = e.NewEditIndex;
        LoadCatalogItemDetail(dt);
        var chk = (CheckBox)(this.gvCatalogItemDetail.Rows[index].FindControl("chkItemIsActive"));
        if (Convert.ToBoolean(chk.Checked) == false)
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.Rows[index].FindControl("DeactivationReasons"));
            temp.Enabled = true;
        }
        else
        {
            var temp = (TextBox)(this.gvCatalogItemDetail.Rows[index].FindControl("DeactivationReasons"));
            temp.Enabled = false;
        }
    }

    protected void gvCatalogItemDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        this.gvCatalogItemDetail.ShowFooter = true;
        this.gvCatalogItemDetail.EditIndex = -1;
        this.gvCatalogItemDetail.DataSource = ((DataTable)Session[txtCatalogID.Text.Trim() + "ItemDetailGrid"]); //txtCatalogID.Text.Trim() + Session["ItemDetailGrid"];
        this.gvCatalogItemDetail.DataBind();
    }

    #endregion

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;

        List<string> suggestions = new List<string>();
        CatalogBO _objDetail = new CatalogBO();
        dt = _objDetail.GetItemMasterData(prefixText).ResultSet.Tables[0];
        dt = (DataTable)HttpContext.Current.Session["Items"];

        if (dt == null)
        {
            dt = _objDetail.GetItemMasterData(prefixText).ResultSet.Tables[0];
            HttpContext.Current.Session["Items"] = dt;
        }

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString() + "  ---  " + dvr["Item_ID"].ToString() + "  ---  " + dvr["Description"].ToString(), dvr["Item_ID"].ToString()));
                    //suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " ---  " + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    #endregion
   
    # region Attachment

    public DataTable fillddlAMRAttachmentType()
    {
        Result rst = CBO.GetStartUpData();

        Session["AMRAttachmentTypeTable"] = rst.ResultSet.Tables[1];
        return (DataTable)Session["AMRAttachmentTypeTable"];
    }

    protected void gvAttachmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = default(Result);
        string fileName = null;

        if (e.CommandName.Equals("Add"))
        {
            var count = 0;
            foreach (GridViewRow row in gvAttachmentDetail.Rows)
            {
                count++;
                hdnAMRAttachment.Value = true.ToString();

                DropDownList ddlAMRAttachmentType = (DropDownList)this.gvAttachmentDetail.FooterRow.FindControl("ddlAMRAttachmentTypeAdd");
                RequiredFieldValidator rfvAMRAttachmentType = (RequiredFieldValidator)this.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd");
                rfvAMRAttachmentType.Enabled = true;

                FileUpload fuAttachment = (FileUpload)this.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd");
                RequiredFieldValidator rfvAttachment = (RequiredFieldValidator)this.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd");
                rfvAttachment.Enabled = true;

                TextBox txtAttachmentRefNo = (TextBox)this.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd");
                string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();

                if (Page.IsValid == true)
                {
                    lblError.Text = string.Empty;

                    if (fuAttachment.HasFile)
                    {
                        DataTable dt = Session["AttachmentDetailTable"] as DataTable;

                        if (this.gvAttachmentDetail.Rows[0].Visible == false)
                        {
                            dt.Rows.Clear();
                        }

                        DataRow dr = dt.NewRow();

                        dr["CAT_Attachment_Detail_ID"] = Int32.Parse(ViewState["AMRAttachmentDetailID"].ToString()) + 1;
                        dr["Catalog_Attachment_Type_ID"] = ddlAMRAttachmentType.SelectedValue;
                        dr["CAT_Attachment_Type_Name"] = ddlAMRAttachmentType.SelectedItem.Text;
                        dr["Attachment_Ref_No"] = txtAttachmentRefNo.Text.Trim();

                        if (fuAttachment.HasFile)
                        {
                            //fileName = ddlAMRAttachmentType.SelectedItem.Text + System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName);
                            fileName = fuAttachment.FileName;

                            fileName = string.Concat((Convert.ToInt32(ViewState["AMRAttachmentDetailID"].ToString()) + 1) + "-" + fileName);

                            string SaveLocation = Server.MapPath("~/Inventory/CatalogAttachment") + "\\" + fileName;
                            fuAttachment.PostedFile.SaveAs(SaveLocation);

                            ViewState["str"] = ViewState["str"] + "," + fileName;
                            //ViewState["str"] = fileName;

                            dr["Attachment"] = fileName;
                        }

                        dt.Rows.Add(dr);
                        dt.AcceptChanges();

                        ViewState["AMRAttachmentDetailID"] = ViewState["AMRAttachmentDetailID"].ToString() + 1;
                        Session["AttachmentDetailTable"] = dt;

                        this.gvAttachmentDetail.DataSource = dt;

                        this.gvAttachmentDetail.DataBind();
                    }
                    else
                    {
                        Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>");
                        return;
                    }
                }
            }

            if (count == 0)
            {
                lblError.Text = "Please select a PR from the table.";
                return;
            }
        }
    }

    protected void gvAttachmentDetail_OnRowDeleting(object sender, GridViewDeleteEventArgs e)
    {

        hdnAMRAttachment.Value = true.ToString();
        DataTable dt = Session["AttachmentDetailTable"] as DataTable;

        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();

        Session["AttachmentDetailTable"] = dt;
        LoadAMRAttachmentDetail(dt);

    }

    public void LoadAMRAttachmentDetail(DataTable dtAMRAttachment)
    {
        this.gvAttachmentDetail.Visible = true;

        if (dtAMRAttachment.Rows.Count == 0)
        {
            dtAMRAttachment.Rows.Add(dtAMRAttachment.NewRow());
            this.gvAttachmentDetail.DataSource = dtAMRAttachment;
            this.gvAttachmentDetail.DataBind();
            this.gvAttachmentDetail.Rows[0].Visible = false;
            this.gvAttachmentDetail.Rows[0].Controls.Clear();
            this.gvAttachmentDetail.Rows[0].Cells.Clear();
        }
        else
        {
            this.gvAttachmentDetail.DataSource = dtAMRAttachment;
            this.gvAttachmentDetail.DataBind();
        }

        ViewState["AMRAttachmentDetailID"] = dtAMRAttachment.Rows[dtAMRAttachment.Rows.Count - 1]["CAT_Attachment_Detail_ID"];

        if (string.IsNullOrEmpty(ViewState["AMRAttachmentDetailID"].ToString()))
        {
            ViewState["AMRAttachmentDetailID"] = 0;
        }
    }

    # endregion
}