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
using System.Data.OleDb;
using System.Data.Common;
using System.Diagnostics;
using Security.SecurityBOL;
using SecurityCS.BAL;
using Modules.Common;
using System.Text;
using System.Data;
using System.Reflection;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using ClosedXML.Excel;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Modules.Common;
using CrystalDecisions.Reporting;
using CrystalDecisions.CrystalReports;
using Procurement.ProcurementBOL;
using System.Globalization;

public partial class CreateMasterCatalogue : System.Web.UI.Page
{

    #region Declaration

    int FormID = 390;
    private BPO_BAL CBO;
    ReportDocument rptDocument = new ReportDocument();
    string Routing = string.Empty;
    string ExpiryDate = string.Empty;
    int RoutingReason;
    int Activity_Type_ID;
    int Sent_To = 0;
    int PreparedByEmployeeID = 0;
    bool _IsLastApproval = false;
    bool OneTimeApproval = false;
    string PendingActionEmail = string.Empty;
    string EmailRole = string.Empty;
    string EmailSentToName = string.Empty;
    string CompanyName;
    bool EmailLastApproved = false;
    string ApprovalActionTxt = "A Master Catalogue is pending in your bucket for necessary approval. Details are as follows:";
    string Sentbackfromapprovalauthority = "Your Master Catalogue has been sent back by approval authority for necessary action. Details are as follows:";
    string Disapprovedfromapprovalauthorit = "Your Master Catalogue has been disapproved and cancelled by approval authority. Details are as follows:";
    string SentbackfromSupplier = "Your Master Catalogue has been sent back by supplier for modification. Details are as follows:";
    string SenttoSupplier = "A Master Catalogue of Hashoo Group of Hotels has been issued to you. Details are as follows:";
    string DisapprovedFromSupplier = "Your Master Catalogue has been disapproved and cancelled by supplier. Details are as follows:";
    string DisapprovedFromInitiator = "Your Master Catalogue has been cancelled by Initiator. Details are as follows:";
    string AcceptedFromSupplier = "Your Master Catalogue has been accepted by supplier and the catalogue has been incorporated into P2P. Details are as follows:";
    //string DistributorAllowance = "Your Master Catalogue has been accepted by main supplier. You are allowed to create Master Catalogue with distributor. Details are as follows:";
    string DistributorAllowance = "Corporate Office has created a Master Catalogue and marked your property for further action. You are requested to please create a Master Catalogue of your property with your respective distributor. Required details are as follows:";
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
    private void RemoveSessions()
    {
        Session["BPOItemDetailGrid"] = null;
        Session["BPOAttachmentDetailTable"] = null;
        Session["BPOSpecialPaymentTermsDetail"] = null;
    }
    public DataTable CreateBPOAttachmentDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("BPO_Attachment_ID");
        dt.Columns.Add("BPO_Attachment_Type_ID");
        dt.Columns.Add("BPO_Attachment_Type_Name");
        dt.Columns.Add("Attachment");
        dt.Columns.Add("Attachment_Ref_No");
        dt.Columns.Add("Is_Supplier_Visible");

        return dt;
    }
    public DataTable CreateBPOTermsConditionsTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("BPO_Special_Terms_Detail_ID");
        dt.Columns.Add("Special_Payment_Terms");
        dt.Columns.Add("Checked");
        dt.Columns.Add("tEnabled");

        return dt;
    }
    public DataTable CreateBPOItemDetailGrid()
    {
        DataTable dt = new DataTable();

        dt.Columns.Add("SNO");
        dt.Columns.Add("BPO_Detail_ID");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Item_Name");
        dt.Columns.Add("Measurement_Type");
        dt.Columns.Add("Description");
        dt.Columns.Add("Expenditure_Type");
        dt.Columns.Add("Stock_Item");
        dt.Columns.Add("Is_Perishable");
        dt.Columns.Add("Is_Serialized");
        dt.Columns.Add("Quantity");
        dt.Columns.Add("Unit_Price");
        dt.Columns.Add("Total_Price");
        dt.Columns.Add("TAT_Days");
        dt.Columns.Add("Is_Active");
        dt.Columns.Add("Flag");
        return dt;
    }
    public void fillGVgvpaymentTerm(DataTable dtpaymentTerm)
    {
        int BPOID = ViewState["QueryString"] == "" || ViewState["QueryString"] == null ? 0 : Convert.ToInt32(ViewState["QueryString"]);
        Result rst = CBO.GetBPOSpecialPaymentTermDetailData(BPOID);
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            this.gvSpecialTerms.Visible = true;
            if ((dtpaymentTerm.Rows.Count == 0))
            {
                DataRow dr = dtpaymentTerm.NewRow();
                dr["BPO_Special_Terms_Detail_ID"] = 1;
                dr["Special_Payment_Terms"] = null;
                dr["Checked"] = Convert.ToBoolean(0);
                dr["tEnabled"] = Convert.ToBoolean(1);
                dtpaymentTerm.Rows.Add(dr);
                dtpaymentTerm.AcceptChanges();
                this.gvSpecialTerms.DataSource = dtpaymentTerm;
                this.gvSpecialTerms.DataBind();
                this.gvSpecialTerms.Rows[0].Visible = false;
                this.gvSpecialTerms.Rows[0].Controls.Clear();
                this.gvSpecialTerms.Rows[0].Cells.Clear();
            }
            else
            {
                this.gvSpecialTerms.DataSource = rst.ResultSet.Tables[0];

                if (ddlPreparedBy.SelectedValue == User.Identity.Name && (Request.QueryString["OperationMode"] == "Add" || Request.QueryString["OperationMode"] == "Edit"))
                {
                    this.gvSpecialTerms.ShowFooter = false;
                }
                else
                {
                    this.gvSpecialTerms.ShowFooter = false;
                }

                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = rst.ResultSet.Tables[0];
                this.gvSpecialTerms.DataBind();
                int index = 0;
                while ((index < rst.ResultSet.Tables[0].Rows.Count))
                {
                    if ((rst.ResultSet.Tables[0].Rows[index]["Checked"].ToString() == "1"))
                    {
                        txtPaymentTerm.Text = (txtPaymentTerm.Text + (rst.ResultSet.Tables[0].Rows[index]["Special_Payment_Terms"].ToString() + ","));
                    }

                    index = (index + 1);
                }
            }

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private void VisibleApprovals(bool Visibility)
    {
        dvApprovals.Visible = Visibility;
    }
    private void setDefaults()
    {
        this.ddlPreparedBy.Items.Clear();
        this.ddlPreparedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        txtBPOID.ReadOnly = true;
    }
    public void LoadItemDetailGrid(DataTable dtItemDetail)
    {
        this.gvBPOItemDetail.Visible = true;

        if (dtItemDetail.Rows.Count == 0)
        {
            DataRow dr = dtItemDetail.NewRow();
            dtItemDetail.Rows.Add(dr);
            dtItemDetail.AcceptChanges();
            //; // add empty row
            this.gvBPOItemDetail.DataSource = dtItemDetail;
            this.gvBPOItemDetail.ShowFooter = true;
            this.gvBPOItemDetail.DataBind();
            this.gvBPOItemDetail.Rows[0].Visible = false;
            this.gvBPOItemDetail.Rows[0].Controls.Clear();
            this.gvBPOItemDetail.Rows[0].Cells.Clear();
        }
        else
        {
            if ((ddlPreparedBy.SelectedValue == User.Identity.Name) && (Request.QueryString["OperationMode"] == "Add" || Request.QueryString["OperationMode"] == "Edit"))
            {
                //; // add empty row
                this.gvBPOItemDetail.DataSource = dtItemDetail;
                this.gvBPOItemDetail.ShowFooter = true;
                this.gvBPOItemDetail.DataBind();


            }
            else
            {
                this.gvBPOItemDetail.DataSource = dtItemDetail;
                this.gvBPOItemDetail.DataBind();

            }
        }
        int highestValue = 0;
        if (dtItemDetail.Rows.Count > 1)
        {
            highestValue = dtItemDetail.AsEnumerable().Select(al => al.Field<int>("BPO_Detail_ID")).Distinct().ToList().Max();
        }
        else
        {
            highestValue = (string.IsNullOrEmpty(dtItemDetail.Rows[dtItemDetail.Rows.Count - 1]["BPO_Detail_ID"].ToString())) ? 0 : Convert.ToInt32(dtItemDetail.Rows[dtItemDetail.Rows.Count - 1]["BPO_Detail_ID"]);
        }

        ViewState["BPO_Detail_ID"] = highestValue;

        if (string.IsNullOrEmpty(ViewState["BPO_Detail_ID"].ToString()))
        {
            ViewState["BPO_Detail_ID"] = 0;
        }
    }
    public void LoadCatalogItemDetail(DataTable dtLoadCatalogItemDetail)
    {
        this.gvBPOItemDetail.Visible = true;

        if (dtLoadCatalogItemDetail.Rows.Count == 0)
        {
            dtLoadCatalogItemDetail.Rows.Add(dtLoadCatalogItemDetail.NewRow());
            //; // add empty row
            this.gvBPOItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvBPOItemDetail.DataBind();
            this.gvBPOItemDetail.Rows[0].Visible = false;
            this.gvBPOItemDetail.Rows[0].Controls.Clear();
            this.gvBPOItemDetail.Rows[0].Cells.Clear();
        }
        else
        {
            this.gvBPOItemDetail.DataSource = dtLoadCatalogItemDetail;
            this.gvBPOItemDetail.DataBind();
        }

        ViewState["BPOItemDetailID"] = dtLoadCatalogItemDetail.Rows[dtLoadCatalogItemDetail.Rows.Count - 1]["BPO_Detail_ID"];

        if (string.IsNullOrEmpty(ViewState["BPOItemDetailID"].ToString()))
        {
            ViewState["BPOItemDetailID"] = 0;
        }
    }
    public void ClearFileds()
    {

        txtBPOID.Text = string.Empty;
        txtQuotationID.Text = string.Empty;
        chkIsActive.Checked = true;
        txtBranch.Text = string.Empty;
        txtSubject.Text = string.Empty;
        EffectiveDate.Text = string.Empty;
        ValidityTextBox.Text = string.Empty;
        lblError.Text = string.Empty;
        ddlSupplier.SelectedValue = string.Empty;
        ddlBranches();

        ViewState["ITEMID"] = string.Empty;

        Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = CreateBPOAttachmentDetailTable();
        LoadBPOAttachmentDetail(Session["BPOAttachmentDetailTable"] as DataTable);

        Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
        LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);

        Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = CreateBPOTermsConditionsTable();
        fillGVgvpaymentTerm(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] as DataTable);

        btnSave.Visible = true;
        btnSaveDraft.Visible = true;
        btnCancel.Visible = true;
        btnApproved.Visible = false;
        btnDisApproved.Visible = false;


    }
    public void LoadStartupData()
    {
        Result rst = CBO.GetStartUpData(Convert.ToInt32(AppUtility.GetEmployeeID), Request.QueryString["OperationMode"], txtBPOID.Text.Trim(), Session["UserType"].ToString());

        ddlSupplier.DataSource = rst.ResultSet.Tables[0];
        ddlSupplier.DataValueField = "Supplier_ID";
        ddlSupplier.DataTextField = "Supplier_Name";
        ddlSupplier.DataBind();
        ddlSupplier.Items.Insert(0, new ListItem("--Select--", ""));

        ddlOverGroupCategory.DataSource = rst.ResultSet.Tables[2];
        ddlOverGroupCategory.DataValueField = "Category_ID";
        ddlOverGroupCategory.DataTextField = "Category_Name";
        ddlOverGroupCategory.DataBind();
        ddlOverGroupCategory.Items.Insert(0, new ListItem("--Select--", ""));

        ddlCompetitiveBidding.DataSource = rst.ResultSet.Tables[4];
        ddlCompetitiveBidding.DataValueField = "Competitive_Bidding_ID";
        ddlCompetitiveBidding.DataTextField = "Bidding_Process";
        ddlCompetitiveBidding.DataBind();
        ddlCompetitiveBidding.Items.Insert(0, new ListItem("--Select--", ""));

        ddlDeliveryTerms.DataSource = rst.ResultSet.Tables[5];
        ddlDeliveryTerms.DataValueField = "Delivery_Terms_ID";
        ddlDeliveryTerms.DataTextField = "Delivery_Terms";
        ddlDeliveryTerms.DataBind();
        ddlDeliveryTerms.Items.Insert(0, new ListItem("--Select--", ""));

        ddlPaymentTerms.DataSource = rst.ResultSet.Tables[6];
        ddlPaymentTerms.DataValueField = "Payment_Terms_ID";
        ddlPaymentTerms.DataTextField = "Payment_Terms";
        ddlPaymentTerms.DataBind();
        ddlPaymentTerms.Items.Insert(0, new ListItem("--Select--", ""));

        Session["BPOAttachmentTypeTable"] = rst.ResultSet.Tables[3];

        HttpContext.Current.Session["ParentBPORef"] = rst.ResultSet.Tables[1];

        if (Session["UserType"].ToString() == "E")
        {
            if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
            {
                rfvParentBPO.Enabled = false;
                rfvParentBPO.Visible = false;
                spnParentBPO.Visible = false;
                lblParentBPO.Visible = true;
                txtParentBPORef.Visible = true;
            }
        }

        ddlRFQType.DataSource = rst.ResultSet.Tables[7];
        ddlRFQType.DataValueField = "RFQType_ID";
        ddlRFQType.DataTextField = "RFQType_Name";
        ddlRFQType.DataBind();
        ddlRFQType.Items.Insert(0, new ListItem("--Select--", "-1"));
    }
    protected bool CheckApprovalHierarchy(string Approval_Req_Type)
    {
        bool ReturnedValue;
        if ((txthdnApprovalSequence.Text == "Approval1"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_1();
                return ReturnedValue;
            }
            else if ((btnSentBack.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_2();
                return ReturnedValue;
            }
            else if ((btnDisApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_3();
                return ReturnedValue;
            }

        }
        else if ((txthdnApprovalSequence.Text == "Approval2"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1();
                return ReturnedValue;
            }
            else if ((btnDisApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_3();
                return ReturnedValue;
            }
            else if ((btnSentBack.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_2();
                return ReturnedValue;
            }

        }
        else if ((txthdnApprovalSequence.Text == "Approval3"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_1();
                return ReturnedValue;
            }
            else if ((btnDisApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_3();
                return ReturnedValue;
            }
            else if ((btnSentBack.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_2();
                return ReturnedValue;
            }

        }

        else if ((txthdnApprovalSequence.Text == "Approval4"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_1();
                return ReturnedValue;
            }
            else if ((btnDisApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_3();
                return ReturnedValue;
            }
            else if ((btnSentBack.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_2();
                return ReturnedValue;
            }
        }

        return true;
    }
    public void LoadBranches()
    {
        Result rst = CBO.LoadBranches();

        cblBranch.DataSource = rst.ResultSet.Tables[0];
        cblBranch.DataValueField = "Branch_ID";
        cblBranch.DataTextField = "Branch_Name";
        cblBranch.DataBind();

        if (Session["UserType"].ToString() == "E")
        {
            if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
            {
                chkAll.Visible = true;
            }
        }
    }
    public void ddlBranches()
    {
        Result rst = CBO.GetddlBranches(Convert.ToInt32(AppUtility.SelectedCompanyID), Convert.ToInt32(AppUtility.GetEmployeeID), Session["UserType"].ToString());

        cblBranch.DataSource = rst.ResultSet.Tables[0];
        cblBranch.DataValueField = "Branch_ID";
        cblBranch.DataTextField = "Branch_Name";
        cblBranch.DataBind();

        if (Session["UserType"].ToString() == "E")
        {
            if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
            {
                chkAll.Visible = true;
            }
        }

        if (Session["UserType"].ToString() == "E")
        {
            if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
            {
                List<string> values = new List<string>();
                for (int i = 0; i < rst.ResultSet.Tables[1].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(rst.ResultSet.Tables[1].Rows[i][4]) == true && Convert.ToString(rst.ResultSet.Tables[1].Rows[i][2]) == "Yes")
                    {
                        cblBranch.Items[i].Selected = true;
                        var BranchName = rst.ResultSet.Tables[1].Rows[i][3].ToString();
                        values.Add(BranchName.ToString());
                    }
                    else
                    {
                        cblBranch.Items[i].Selected = false;
                    }
                }

                txtBranch.Text = String.Join(",", values.ToArray());
                txtBranch.Enabled = false;
            }
        }
    }
    public void ddlAddMoreBranches()
    {
        Result rst = CBO.GetddlAddMoreBranches(txtBPOID.Text.Trim());

        cbl_AddMoreBranches.DataSource = rst.ResultSet.Tables[0];
        cbl_AddMoreBranches.DataValueField = "Branch_ID";
        cbl_AddMoreBranches.DataTextField = "Branch_Name";
        cbl_AddMoreBranches.DataBind();
    }
    public DataTable CreateSpecialTermsDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("BPO_Special_Terms_Detail_ID");
        dt.Columns.Add("Special_Payment_Terms");
        dt.Columns.Add("Checked");
        dt.Columns.Add("tEnabled");
        return dt;
    }
    public void fillCatalogItemDetail()
    {
        Result rst = CBO.GetCatalogItemDetailData(Convert.ToInt64(txtBPOID.Text.Trim()));

        if ((bool)rst.IsSuccessful)
        {
            this.gvBPOItemDetail.Visible = true;

            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                rst.ResultSet.Tables[0].Rows.Add(rst.ResultSet.Tables[0].NewRow());
                //; // add empty row
                this.gvBPOItemDetail.DataSource = rst.ResultSet.Tables[0];
                this.gvBPOItemDetail.DataBind();
                this.gvBPOItemDetail.Rows[0].Visible = false;
                this.gvBPOItemDetail.Rows[0].Controls.Clear();
                this.gvBPOItemDetail.Rows[0].Cells.Clear();
            }
            else
            {
                //ViewState["Grand_Total_Labor_Charges"] = rst.ResultSet.Tables[0].Rows[0]["Total_Charges"];
                this.gvBPOItemDetail.DataSource = rst.ResultSet.Tables[0];
                this.gvBPOItemDetail.DataBind();
            }

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private void setInputEnabled(bool _value)
    {
        this.gvBPOItemDetail.Columns[0].Visible = _value;
        this.gvBPOItemDetail.Columns[1].Visible = _value;
        this.gvBPOItemDetail.ShowFooter = _value;
        this.gvBPOItemDetail.Enabled = _value;

        this.gvAttachmentDetail.Columns[0].Visible = _value;
        this.gvAttachmentDetail.ShowFooter = _value;
        if (gvAttachmentDetail.FooterRow != null) // fixing issue (Object reference not set to an instance of an object.) by HA
        {
            this.gvAttachmentDetail.FooterRow.Visible = _value;
        }
        //this.gvAttachmentDetail.Enabled = _value;

        this.gvSpecialTerms.Columns[0].Visible = _value;
        this.gvSpecialTerms.Enabled = _value;
        this.txtParentBPORef.Enabled = _value;
        this.txtReasonBPO.Enabled = _value;
        this.ddlSupplier.Enabled = _value;
        this.txtBranch.Enabled = _value;
        this.txtQuotationID.Enabled = _value;
        this.txtExpiryAlert.Enabled = _value;
        //this.ddlOverGroupCategory.Enabled = _value;
        this.ddlPaymentTerms.Enabled = _value;
        this.ddlRFQType.Enabled = _value;
        this.txtPaymentTerms.Enabled = _value;
        this.chkbx_OneTime.Enabled = _value;
        this.ddlDeliveryTerms.Enabled = _value;
        this.txtDeliveryTerms.Enabled = _value;
        this.txtParentBPORef.Enabled = _value;
        this.ddlCompetitiveBidding.Enabled = _value;
        this.txtReasonBPO.Enabled = _value;
        this.txtSubject.Enabled = _value;
        this.btnAddItemArticle.Visible = _value;
        this.btnBulkUploadItems.Visible = _value;
        this.btnTemplateDownload.Visible = _value;
        this.imgValidityDate.Visible = _value;
        this.imgRfqDate.Visible = _value;
        this.imgEffectiveDate.Visible = _value;
        this.btnAddItemArticle.Visible = _value;
        this.btnBulkUploadItems.Visible = _value;
        this.fupBulkUpload.Visible = _value;
        this.btnTemplateDownload.Visible = _value;
        this.chkbx_Distributor.Enabled = _value;
    }
    private void fillData()
    {
        try
        {
            List<string> values = new List<string>();
            Result rst = CBO.GetBPORequestData(Convert.ToInt32(ViewState["QueryString"]), Session["UserType"].ToString(), User.Identity.Name);
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                txtBPOID.Visible = true;
                lblBPOID.Visible = true;
                spanBPOID.Visible = true;
                ddlOverGroupCategory.Enabled = false;
                chkbx_OneTime.Enabled = false;
                btnCancel.Text = "Cancel";
                lbtnRef.Visible = true;

                if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
                {
                    var OneTimeApprovalCheck = rst.ResultSet.Tables[4].AsEnumerable().Where(r => r["Reason_ID"].ToString().Trim().Equals("10")).Select(r => r["Reason_ID"].ToString().Trim());

                    foreach (var appcheck in OneTimeApprovalCheck)
                    {
                        OneTimeApproval = true;
                    }
                }

                if (ExpiryDate == string.Empty)
                {
                    ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Validity_Date"]);
                }
                else
                {
                    ValidityTextBox.Text = ExpiryDate;
                }

                chkbx_Is_LastApproval.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Last_Approved"]);
                txtBPOID.Text = rst.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
                EffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Effective_Date"]);
                //ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Validity_Date"]);
                txtRfqDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["RFQ_Date"]);
                lbtCountofItems.Text = rst.ResultSet.Tables[1].Rows[0]["ItemsCount"].ToString();
                //reshma
                txtCAvoidance.Text = rst.ResultSet.Tables[0].Rows[0]["CostAvoidance"].ToString();


                txtCReduction.Text = rst.ResultSet.Tables[0].Rows[0]["CostReduction"].ToString();
                //reshma

                if ((rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString() != ""))
                {
                    ViewState["PreparedName"] = rst.ResultSet.Tables[0].Rows[0]["Created_By"];
                    ddlPreparedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString()));
                }

                txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Created_Date"]);
                this.LoadStartupData();
                ddlSupplier.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Supplier_ID"].ToString();

                //ddlBranches();
                LoadBranches();

                Result rst1 = CBO.GetMappingData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.SelectedCompanyID), Convert.ToInt32(AppUtility.GetEmployeeID), Session["UserType"].ToString());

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

                ddlAddMoreBranches();

                txtQuotationID.Text = rst.ResultSet.Tables[0].Rows[0]["RFQ_No"].ToString();
                lblSupplierDetails.Text = rst.ResultSet.Tables[5].Rows[0]["Contact_Person"].ToString() + "<br>" + rst.ResultSet.Tables[6].Rows[0]["Mobile_No"].ToString() + "<br>" + rst.ResultSet.Tables[7].Rows[0]["Email"].ToString();
                txtExpiryAlert.Text = rst.ResultSet.Tables[0].Rows[0]["Expiry_Alert"].ToString();
                ddlOverGroupCategory.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["OverGroup_Category_ID"].ToString();
                ddlPaymentTerms.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["CreditTermID"].ToString();
                txtPaymentTerms.Text = rst.ResultSet.Tables[0].Rows[0]["Payment_Terms_Description"].ToString();
                chkbx_OneTime.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["BPO_One_Time"]);
                Prepare_By_Employee_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString();
                PreparedByEmployeeID = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Created_By_Employee"]);
                chkbx_Distributor.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Distributor_Allowed"]);
                ddlRFQType.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["RFQType_ID"].ToString();

                if ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Version"]) > 0))
                {
                    if (Session["UserType"].ToString() == "E")
                    {
                        if (!chkbx_Distributor.Checked)
                        {
                            //History of Items Enabled False on Preparing                                   
                            pnlHistoryItems.Visible = true;
                            pnlCollapsible_History.Visible = true;
                            gv_History.DataSource = rst.ResultSet.Tables[10];
                            gv_History.DataBind();
                        }

                        if (chkbx_Distributor.Checked)
                        {
                            //History of Items Enabled False on Preparing                                   
                            pnlHistoryItems.Visible = true;
                            pnlCollapsible_History.Visible = true;
                            gv_History.DataSource = rst.ResultSet.Tables[11];
                            gv_History.DataBind();
                        }

                        if (Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Date_Revision"]))
                        {
                            rdbDateRevision.Checked = true;
                            RevisionType.Visible = true;
                        }
                        else
                        {
                            rdbFullRevision.Checked = true;
                            RevisionType.Visible = true;
                        }

                        if (chkbx_Is_LastApproval.Checked == false)
                        {
                            rdbFullRevision.Enabled = false;
                            rdbDateRevision.Enabled = false;
                        }
                    }
                    else
                    {
                        RevisionType.Visible = false;
                    }

                    if (ddlPreparedBy.SelectedValue != User.Identity.Name)
                    {
                        rdbDateRevision.Enabled = false;
                        rdbFullRevision.Enabled = false;
                    }

                }
                else
                {
                    pnlHistoryItems.Visible = false;
                    pnlCollapsible_History.Visible = false;
                    gv_History.Visible = false;
                    if (ddlPreparedBy.SelectedValue != User.Identity.Name)
                    {
                        rdbDateRevision.Enabled = false;
                        rdbFullRevision.Enabled = false;
                    }
                    
                    if (Session["UserType"].ToString() == "S")
                    {
                        RevisionType.Visible = false;
                    }
                }

                if (chkbx_Distributor.Checked)
                {
                    chkbx_Distributor.Visible = true;
                    if (Request.QueryString["OperationMode"] == "Add" && Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                    {
                        ddlSupplier.DataSource = rst.ResultSet.Tables[9];
                        ddlSupplier.DataValueField = "Distributor_ID";
                        ddlSupplier.DataTextField = "Supplier_Name";
                        ddlSupplier.DataBind();
                    }
                }

                if (rst.ResultSet.Tables[0].Rows[0]["Version"].ToString() != "0")
                {
                    lblVersion.Visible = true;
                    txtVersion.Visible = true;
                    txtVersion.Text = rst.ResultSet.Tables[0].Rows[0]["Version"].ToString();
                }

                if (Session["UserType"].ToString() == "E")
                {
                    if (Convert.ToInt32(rst.ResultSet.Tables[8].Rows[0]["Branch_ID"]) != 1)
                    {
                        lblParentBPO.Visible = true;
                        spnParentBPO.Visible = false;
                        txtParentBPORef.Visible = true;
                        txtBranch.Enabled = false;
                        //rfvParentBPO.Enabled = true;
                        //rfvParentBPO.Visible = true;
                        txtParentBPORef.Text = rst.ResultSet.Tables[0].Rows[0]["Parent_BPO_Ref"].ToString();
                    }
                }

                ddlDeliveryTerms.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Delivery_Terms_ID"].ToString();
                txtDeliveryTerms.Text = rst.ResultSet.Tables[0].Rows[0]["Delivery_Terms_Description"].ToString();
                ddlCompetitiveBidding.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Competitive_Bidding_ID"].ToString();
                chkIsActive.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Active"]);
                txtSubject.Text = rst.ResultSet.Tables[0].Rows[0]["Subject"].ToString();

                if ((rst.ResultSet.Tables[0].Rows[0]["Approved1_By"] != ""))
                {
                    if (!string.IsNullOrEmpty((rst.ResultSet.Tables[0].Rows[0]["Approved1_By"].ToString().Trim())))
                    {
                        ddlCheckedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString()));
                        ddlCheckedBy.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString();
                        ddlIsApproved1.SelectedValue = ((rst.ResultSet.Tables[0].Rows[0]["Is_Approved1"].ToString() == "True") ? "1" : "0");
                        txtCheckedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approved1_By_Date"]);
                        lblApprovedBy1.Text = ("Approval 1 By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_1"]);
                        ddlCheckedBy.Visible = true;
                        txtCheckedDate.Visible = true;
                        lblApprovedBy1.Visible = true;
                    }
                    else
                    {
                        lblApprovedBy1.Text = ("Approval 1 By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approved2_By"] != ""))
                {
                    if (!string.IsNullOrEmpty((rst.ResultSet.Tables[0].Rows[0]["Approved2_By"].ToString().Trim())))
                    {
                        ddlApprovedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString()));
                        ddlApprovedBy.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString();
                        ddlIsddlApproval.SelectedValue = ((rst.ResultSet.Tables[0].Rows[0]["Is_Approved2"].ToString() == "True") ? "1" : "0");
                        txtApprovedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approved2_By_Date"]);
                        lblApprovedBy2.Text = ("Approval 2 By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_2"]);

                        ddlApprovedBy.Visible = true;
                        txtApprovedDate.Visible = true;
                        lblApprovedBy2.Visible = true;
                    }
                    else
                    {
                        lblApprovedBy2.Text = ("Approval 2 By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approved3_By"] != ""))
                {
                    if (!string.IsNullOrEmpty(rst.ResultSet.Tables[0].Rows[0]["Approved3_By"].ToString().Trim()))
                    {
                        ddlApprovedBy3.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim()));
                        ddlApprovedBy3.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim();
                        txtApprovedDate3.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approved3_By_Date"]);
                        lblApprovedBy3.Text = ("Approval 3 By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_3"]);
                        ddlIsddlApproval3.SelectedValue = ((rst.ResultSet.Tables[0].Rows[0]["Is_Approved3"].ToString() == "True") ? "1" : "0");
                        ddlApprovedBy3.Visible = true;
                        txtApprovedDate3.Visible = true;
                        lblApprovedBy3.Visible = true;
                    }
                    else
                    {
                        lblApprovedBy3.Text = ("Approval 3 By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approved4_By"] != ""))
                {
                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approved4_By"].ToString()))
                    {
                        ddlApprovedBy4.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim()));
                        ddlApprovedBy4.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim();
                        txtApproved4Date.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approved4_By_Date"]);
                        lblApprovedBy4.Text = ("Approval 4 By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_4"]);
                        ddlIsddlApproval4.SelectedValue = ((rst.ResultSet.Tables[0].Rows[0]["Is_Approved4"].ToString() == "True") ? "1" : "0");

                        ddlApprovedBy4.Visible = true;
                        txtApproved4Date.Visible = true;
                        lblApprovedBy4.Visible = true;
                    }
                    else
                    {
                        lblApprovedBy4.Text = ("Approval 4 By " + AppUtility.GetEmployeeDesignation);
                    }
                }


                ViewState["RecFound"] = "1";
                txtBPOID.ReadOnly = true;
                Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = rst.ResultSet.Tables[1];
                this.LoadItemDetailGrid((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")]);

                if (chkbx_OneTime.Checked)
                {
                    chkbx_OneTime.Enabled = false;
                    gvBPOItemDetail.Columns[1].Visible = false;
                    gvBPOItemDetail.ShowFooter = false;
                    spnParentBPO.Visible = true;
                    spanReasonBPO.Visible = true;
                    lblParentBPO.Visible = true;
                    lblReasonBPO.Visible = true;
                    txtParentBPORef.Visible = true;
                    txtReasonBPO.Visible = true;

                    txtReasonBPO.Text = rst.ResultSet.Tables[0].Rows[0]["Reason_BPO_One_Time"].ToString();
                    txtParentBPORef.Text = rst.ResultSet.Tables[0].Rows[0]["Parent_BPO_Ref"].ToString();

                    if (Session["UserType"].ToString() == "E")
                    {
                        Result rstParentBPO = CBO.GetBPOSourceRefData(hdnParentBPORef.Value, Convert.ToInt32(AppUtility.GetEmployeeBranchID));
                        ddlPaymentTerms.DataSource = rstParentBPO.ResultSet.Tables[8];
                        ddlPaymentTerms.DataValueField = "Payment_Terms_ID";
                        ddlPaymentTerms.DataTextField = "Payment_Terms";
                        ddlPaymentTerms.DataBind();
                        ddlPaymentTerms.Items.Insert(0, new ListItem("--Select--", ""));
                    }
                }

                if (chkbx_Distributor.Checked)
                {
                    if ((rst.ResultSet.Tables[11].Rows.Count > 0))
                    {
                        ViewState["isDistributor"] = (Convert.ToBoolean(rst.ResultSet.Tables[11].Rows[0]["Is_Distributor_Allowed"])) ? "1" : "0";
                    }
                    else
                    {
                        ViewState["isDistributor"] = chkbx_Distributor.Checked ? "1" : "0";
                    }
                }
                else
                {
                    ViewState["isDistributor"] = "0";
                }

                if (ddlPreparedBy.SelectedValue == Request.QueryString["SentTo"] && ddlPreparedBy.SelectedValue == User.Identity.Name && AppUtility.GetEmployeeBranchID != "1" && chkbx_OneTime.Checked == false && (ViewState["isDistributor"].ToString() == "1"))// HA do not show when isDistributor and parent MC
                {
                    gvBPOItemDetail.FooterRow.Visible = false;
                    gvBPOItemDetail.Columns[1].Visible = false;
                    gvBPOItemDetail.Columns[0].Visible = false;
                }

                Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = rst.ResultSet.Tables[2];
                this.LoadBPOAttachmentDetail((DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")]);

                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = rst.ResultSet.Tables[3];
                this.fillGVgvpaymentTerm((DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                this.gvForwardSummary.DataSource = rst.ResultSet.Tables[4];
                this.gvForwardSummary.DataBind();

                if (chkbx_Distributor.Checked)
                {
                    if (rst.ResultSet.Tables[10].Rows.Count > 0)
                    {
                        this.gvBPOParentRefDetail.DataSource = rst.ResultSet.Tables[10];
                        this.gvBPOParentRefDetail.DataBind();
                    }
                }
                else if (!chkbx_Distributor.Checked)
                {
                    if (rst.ResultSet.Tables[9].Rows.Count > 0)
                    {
                        this.gvBPOParentRefDetail.DataSource = rst.ResultSet.Tables[9];
                        this.gvBPOParentRefDetail.DataBind();
                    }
                }

                bltotalprice.Text = rst.ResultSet.Tables[1].Rows[0]["GrandTotal"].ToString();
            }
            else
            {
                Alert.Show("The record does not exist.");
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/" + (sp[0] + ("/" + sp[2])))));
    }
    private void PopulateBusinessObject(BPO_BAL CBO)
    {
        if ((Request.QueryString["OperationMode"] == "Add"))
        {
            CBO.Created_By = this.ddlPreparedBy.SelectedValue;
            CBO.Created_Date = GetMDYDate(this.txtPreparedDate.Text);
            CBO.Is_Active = this.chkIsActive.Checked;
        }

        if ((Request.QueryString["OperationMode"] == "Edit"))
        {
            CBO.BPO_ID = Convert.ToInt32(ViewState["BPOID"]);
            CBO.Transaction_ID = this.txtBPOID.Text.Trim();
            CBO.Approval_Sequence = Convert.ToInt32(ApprovalSequence_1.Text.Trim());

            if ((txthdnApprovalSequence.Text == "Approval1"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsApproved1.SelectedValue = "1";
                }
                else if ((btnSentBack.Text == txtApprovals.Text))
                {
                    ddlIsApproved1.SelectedValue = "2";
                }
                else if ((btnDisApproved.Text == txtApprovals.Text))
                {
                    ddlIsApproved1.SelectedValue = "0";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval2"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval.SelectedValue = "1";
                }
                else if ((btnSentBack.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval.SelectedValue = "2";
                }
                else if ((btnDisApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval.SelectedValue = "0";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval3"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval3.SelectedValue = "1";
                }
                else if ((btnSentBack.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval3.SelectedValue = "2";
                }
                else if ((btnDisApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval3.SelectedValue = "0";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval4"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval4.SelectedValue = "1";
                }
                else if ((btnSentBack.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval4.SelectedValue = "2";
                }
                else if ((btnDisApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval4.SelectedValue = "0";
                }
            }

            if ((ddlIsApproved1.SelectedValue != ""))
            {
                if ((ddlIsApproved1.Enabled == true))
                {
                    CBO.Approved1_By = this.ddlCheckedBy.SelectedValue;
                    CBO.Approved1_By_Date = GetMDYDate(this.txtCheckedDate.Text);
                    CBO.Is_Approved1 = ((ddlIsApproved1.SelectedValue == "1") ? true : false);
                }
                else if (((this.ddlIsApproved1.Enabled == false) && (ddlCheckedBy.Enabled == false)))
                {
                    CBO.Approved1_By = this.ddlCheckedBy.SelectedValue;
                    CBO.Approved1_By_Date = GetMDYDate(txtCheckedDate.Text);
                    CBO.Is_Approved1 = ((this.ddlIsApproved1.SelectedValue == "1") ? true : false);
                }
            }

            if ((ddlIsddlApproval.SelectedValue != ""))
            {
                if ((ddlIsddlApproval.Enabled == true))
                {
                    CBO.Approved2_By = this.ddlApprovedBy.SelectedValue;
                    CBO.Approved2_By_Date = GetMDYDate(this.txtApprovedDate.Text);
                    CBO.Is_Approved2 = ((ddlIsddlApproval.SelectedValue == "1") ? true : false);
                }
                else if (((this.ddlIsddlApproval.Enabled == false) && (ddlApprovedBy.Enabled == false)))
                {
                    CBO.Approved2_By = this.ddlApprovedBy.SelectedValue;
                    CBO.Approved2_By_Date = GetMDYDate(this.txtApprovedDate.Text);
                    CBO.Is_Approved2 = ((ddlIsddlApproval.SelectedValue == "1") ? true : false);
                }
            }

            if ((ddlIsddlApproval3.SelectedValue != ""))
            {
                if ((ddlIsddlApproval3.Enabled == true))
                {
                    CBO.Approved3_By = this.ddlApprovedBy3.SelectedValue;
                    CBO.Approved3_By_Date = GetMDYDate(this.txtApprovedDate3.Text);
                    CBO.Is_Approved3 = ((ddlIsddlApproval3.SelectedValue == "1") ? true : false);
                }
                else if (((this.ddlIsddlApproval3.Enabled == false) && (ddlApprovedBy3.Enabled == false)))
                {
                    CBO.Approved3_By = this.ddlApprovedBy3.SelectedValue;
                    CBO.Approved3_By_Date = GetMDYDate(this.txtApprovedDate3.Text);
                    CBO.Is_Approved3 = ((ddlIsddlApproval3.SelectedValue == "1") ? true : false);
                }
            }

            if ((ddlIsddlApproval4.SelectedValue != ""))
            {
                if ((ddlIsddlApproval4.Enabled == true))
                {
                    CBO.Approved4_By = this.ddlApprovedBy4.SelectedValue;
                    CBO.Approved4_By_Date = GetMDYDate(this.txtApproved4Date.Text);
                    CBO.Is_Approved4 = ((ddlIsddlApproval4.SelectedValue == "1") ? true : false);
                }
                else if (((this.ddlIsddlApproval4.Enabled == false) && (ddlApprovedBy4.Enabled == false)))
                {
                    CBO.Approved4_By = this.ddlApprovedBy4.SelectedValue;
                    CBO.Approved4_By_Date = GetMDYDate(this.txtApproved4Date.Text);
                    CBO.Is_Approved4 = ((ddlIsddlApproval4.SelectedValue == "1") ? true : false);
                }
            }

        }
    }
    protected void LoadSignatories()
    {
        DataRow[] rows;
        rows = UserRights.Select(("Form_ID=" + FormID.ToString()));
        Result rst = CBO.GetExistsUserInApprovalWorkflowSetup(Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ViewState["BPOID"]), User.Identity.Name);

        foreach (GridViewRow fdr in gvBPOItemDetail.Rows)
        {
            Label lblitemID = (Label)fdr.FindControl("lblitemID");

            if (!string.IsNullOrWhiteSpace(lblitemID.Text))
            {
                ViewState["ITEMID"] = (ViewState["ITEMID"] + string.Concat(",", lblitemID.Text));
            }
        }
        int OverGroupCategorySelectedValue = 0; // fixing the error (Input string was not in a correct format.) by HA
        if (!string.IsNullOrEmpty(ddlOverGroupCategory.SelectedValue))
        {
            OverGroupCategorySelectedValue = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
        }
        Result rstOvergroup = CBO.GetItemsByOvergroupID(OverGroupCategorySelectedValue);
        if (Convert.ToBoolean(rstOvergroup.IsSuccessful))
        {
            HttpContext.Current.Session["Item_Detail"] = rstOvergroup.ResultSet.Tables[0];
        }

        if ((chkIsActive.Checked != false))
        {
            if ((ddlPreparedBy.SelectedValue != User.Identity.Name))
            {
                VisibleApprovals(true);
                setInputEnabled(false);
                bpopopup.Hide();
                Panl1.Visible = false;
            }

            else if (((ddlPreparedBy.SelectedValue == User.Identity.Name) && ((ddlCheckedBy.Items.Count != 0) || ((ddlApprovedBy.Items.Count != 0) || (ddlApprovedBy3.Items.Count != 0)))))
            {
                VisibleApprovals(true);

                if ((ddlCheckedBy.Items.Count != 0))
                {
                    lblApprovedBy1.Visible = true;
                    ddlCheckedBy.Visible = true;
                    txtCheckedDate.Visible = true;
                }

                if ((ddlApprovedBy.Items.Count != 0))
                {
                    lblApprovedBy2.Visible = true;
                    ddlApprovedBy.Visible = true;
                    txtApprovedDate.Visible = true;
                }

                if ((ddlApprovedBy3.Items.Count != 0))
                {
                    lblApprovedBy3.Visible = true;
                    ddlApprovedBy3.Visible = true;
                    txtApprovedDate3.Visible = true;
                }

                if ((ddlApprovedBy4.Items.Count != 0))
                {
                    lblApprovedBy4.Visible = true;
                    ddlApprovedBy4.Visible = true;
                    txtApproved4Date.Visible = true;
                }
            }
            else
            {
                VisibleApprovals(false);
            }

            if (((ddlCheckedBy.Items.Count == 0) && ((ddlApprovedBy.Items.Count == 0) && ((ddlApprovedBy3.Items.Count == 0) && ((User.Identity.Name == Request.QueryString["SentTo"]) && (ddlPreparedBy.SelectedValue == Request.QueryString["SentTo"]))))))
            {
                setInputEnabled(true);
                btnSave.Visible = true;
                btnCancel.Visible = true;
                btnSaveDraft.Visible = true;
                btnApproved.Visible = false;
                btnDisApproved.Visible = false;
                btnSentBack.Visible = false;
                chkbx_OneTime.Enabled = false;
                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    txtBranch.Enabled = false;
                }

                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1) //on Revision Sent Back Branch Option Disabled.
                {
                    if (txtVersion.Text != "0" && txtVersion.Text.Trim() != string.Empty)
                    {
                        chkbx_OneTime.Enabled = false;
                        gvBPOItemDetail.Columns[1].Visible = false;
                        gvBPOItemDetail.ShowFooter = false;
                        btnAddItemArticle.Visible = false;
                        btnBulkUploadItems.Visible = false;
                        btnTemplateDownload.Visible = false;
                        txtParentBPORef.Enabled = false;
                        fupBulkUpload.Visible = false;
                        bpopopup.Hide();
                        Panl1.Visible = false;
                        if (rdbDateRevision.Checked == true)
                        {
                            imgEffectiveDate.Visible = false;
                        }
                        txtBranch.Enabled = false;
                    }
                    else
                    {
                        txtBranch.Enabled = true;
                    }
                }
                else
                {
                    if (txtVersion.Text != "0" && txtVersion.Text.Trim() != string.Empty)
                    {
                        chkbx_OneTime.Enabled = false;
                        gvBPOItemDetail.Columns[1].Visible = false;
                        gvBPOItemDetail.ShowFooter = false;
                        gvBPOItemDetail.FooterRow.Visible = false;
                        btnAddItemArticle.Visible = false;
                        btnBulkUploadItems.Visible = false;
                        btnTemplateDownload.Visible = false;
                        txtParentBPORef.Enabled = false;
                        fupBulkUpload.Visible = false;
                        bpopopup.Hide();
                        Panl1.Visible = false;
                        txtBranch.Enabled = false;
                    }
                }
                //chkbx_Distributor.Enabled = false;//To Be Comment

                if (chkbx_OneTime.Checked)
                {
                    chkbx_OneTime.Enabled = false;

                    btnAddItemArticle.Visible = false;
                    btnBulkUploadItems.Visible = false;
                    btnTemplateDownload.Visible = false;
                    fupBulkUpload.Visible = false;
                    bpopopup.Hide();
                    Panl1.Visible = false;
                    gvBPOItemDetail.ShowFooter = false;
                    gvBPOItemDetail.FooterRow.Visible = false;
                    txtBranch.Enabled = false;
                }
                if (ddlPreparedBy.SelectedValue == Request.QueryString["SentTo"] && ddlPreparedBy.SelectedValue == User.Identity.Name && AppUtility.GetEmployeeBranchID != "1" && chkbx_OneTime.Checked == false && (ViewState["isDistributor"].ToString() == "1"))// HA do not show when isDistributor and parent MC 
                {
                    gvBPOItemDetail.FooterRow.Visible = false;
                    gvBPOItemDetail.Columns[1].Visible = false;
                    gvBPOItemDetail.Columns[0].Visible = false;
                }
                //else if (chkbx_OneTime.Checked == false)
                //{
                //    gvBPOItemDetail.Columns[1].Visible = true;
                //    gvBPOItemDetail.Columns[0].Visible = true;
                //}
                if (chkbx_Distributor.Checked && Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    setInputEnabled(false);
                    ddlSupplier.Enabled = true;
                    bpopopup.Hide();
                    Panl1.Visible = false;
                    gvSpecialTerms.Enabled = true;
                    gvAttachmentDetail.Enabled = true;
                    gvAttachmentDetail.Columns[0].Visible = true;
                    txtBranch.Enabled = false;
                }
                //else if (chkbx_Distributor.Checked && Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
                //{
                //    setInputEnabled(true);
                //    ddlSupplier.Enabled = true;
                //    gvSpecialTerms.Enabled = true;
                //    gvAttachmentDetail.Enabled = true;
                //    gvAttachmentDetail.Columns[0].Visible = true;
                //}

                return;
            }

            if (((this.ddlCheckedBy.Items.Count == 0) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove1") && ((User.Identity.Name == Request.QueryString["SentTo"]) && ((IsthislastApproval.Checked == false) && (rst.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0"))))))
            {
                EnableNDisableApproval_1();
            }
            else if (((this.ddlApprovedBy.Items.Count == 0) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove2") && ((User.Identity.Name == Request.QueryString["SentTo"]) && ((IsthislastApproval.Checked == false) && ((rst.ResultSet.Tables[0].Rows[0]["CheckValueinBPOSetup"].ToString() != "0") && (rst.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0")))))))
            {
                EnableNDisableApproval_2();
            }
            else if (((this.ddlApprovedBy3.Items.Count == 0) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove3") && ((User.Identity.Name == Request.QueryString["SentTo"]) && ((IsthislastApproval.Checked == false) && ((rst.ResultSet.Tables[0].Rows[0]["CheckValueinBPOSetup"].ToString() != "0") && (rst.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0")))))))
            {
                EnableNDisableApproval_3();
            }
            else if (((this.ddlApprovedBy4.Items.Count == 0) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove4") && ((User.Identity.Name == Request.QueryString["SentTo"]) && ((IsthislastApproval.Checked == false) && ((rst.ResultSet.Tables[0].Rows[0]["CheckValueinBPOSetup"].ToString() != "0") && (rst.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0")))))))
            {
                EnableNDisableApproval_4();
            }
            else
            {
                btnSave.Visible = false;
                btnSaveDraft.Visible = false;
                btnCancel.Visible = false;
                return;
            }
            //Input allowed only in Pending Transactions
            if ((Request.QueryString["SentTo"].ToString() != User.Identity.Name))
            {
                setInputEnabled(false);
                return;
            }
        }

        else
        {
            this.setInputEnabled(false);
            btnSave.Visible = false;
            btnCancelBPO.Visible = false;
        }

        //if (txtVersion.Text != "0")
        //{
        //    this.setInputEnabled(false);
        //    gvBPOItemDetail.FooterRow.Visible = false;
        //    bpopopup.Hide();
        //    Panl1.Visible = false;
        //    btnCancel.Visible = true;
        //    btnSaveDraft.Visible = false;
        //}
    }
    private void EnableDisableRevision()
    {
        //old code
        btnRevision.Visible = false;
        btnCancelBPO.Visible = false;
        //old code


        gvAttachmentDetail.Columns[0].Visible = false;
        gvAttachmentDetail.FooterRow.Visible = false;
        gvBPOItemDetail.Columns[0].Visible = false;
        if (ddlPreparedBy.SelectedValue != Request.QueryString["SentTo"])// HA do not show this when sent back to other than initiator
        {
            gvBPOItemDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[1].Visible = false;
        }
        ddlPaymentTerms.Enabled = false;
        txtPaymentTerms.Enabled = false;
        ddlDeliveryTerms.Enabled = false;
        txtDeliveryTerms.Enabled = false;
        ddlCompetitiveBidding.Enabled = false;
        imgValidityDate.Visible = false;
        imgEffectiveDate.Visible = false;
        imgRfqDate.Visible = false;
        txtSubject.Enabled = false;
        btnAddItemArticle.Visible = false;
        btnBulkUploadItems.Visible = false;
        btnTemplateDownload.Visible = false;
        fupBulkUpload.Visible = false;
        txtParentBPORef.Enabled = false;
        txtReasonBPO.Enabled = false;
        bpopopup.Hide();
        Panl1.Visible = false;
        gvBPOItemDetail.ShowFooter = false;
        gvAttachmentDetail.ShowFooter = false;
        gvAttachmentDetail.Columns[0].Visible = false;
        gvSpecialTerms.Enabled = false;
        ddlRFQType.Enabled = false;
        RevisionType.Visible = false;
    }

    private void EnableDisableFullRevision()
    {
        Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim(), User.Identity.Name);
        if ((bool)rstValidateRevision.IsSuccessful)
        {
            gvAttachmentDetail.Columns[0].Visible = true;
            gvAttachmentDetail.FooterRow.Visible = true;


            ddlPaymentTerms.Enabled = true;
            txtPaymentTerms.Enabled = true;
            ddlDeliveryTerms.Enabled = true;
            txtDeliveryTerms.Enabled = true;
            ddlCompetitiveBidding.Enabled = true;
            imgValidityDate.Visible = true;

            if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
            {
                //As Per New Development of MC Back Date Lock in Full Revision Date is Editable Defined By Mr. Ehtesham Bangash in Email Developed By Zuhair Ali 18-09-2023
                imgEffectiveDate.Visible = true;
            }

            imgRfqDate.Visible = true;
            txtSubject.Enabled = true;

            btnAddItemArticle.Visible = false;
            btnBulkUploadItems.Visible = false;
            btnTemplateDownload.Visible = false;
            fupBulkUpload.Visible = false;
            bpopopup.Hide();
            Panl1.Visible = false;


            //reshma
            gvBPOItemDetail.FooterRow.Visible = true;
            gvBPOItemDetail.Columns[1].Visible = true;
            gvBPOItemDetail.Columns[0].Visible = true;
            gvBPOItemDetail.Enabled = true;
            //for Delete button visible false
            foreach (GridViewRow row in gvBPOItemDetail.Rows)
            {
                LinkButton lbbtnDel = (LinkButton)row.FindControl("btnDel");
                lbbtnDel.Visible = false;
            }


            //if (Request.QueryString["OperationMode"] == "Edit")
            //{
            //showHideBPOItemFooter();
            //}

            imgEffectiveDate.Visible = true;


            //reshma



            txtParentBPORef.Enabled = false;
            txtReasonBPO.Enabled = false;

            //gvBPOItemDetail.ShowFooter = true;
            gvAttachmentDetail.ShowFooter = true;
            gvSpecialTerms.Enabled = true;
            txtQuotationID.Enabled = true;
            lbtnRef.Visible = true;
            // HA added a button for supplier print
            hideFieldsForSupplier();
            ddlRFQType.Enabled = true;
            txtAddMoreBranches.Enabled = true;
            btnRevision.Visible = true;
            btnRevision.Enabled = true;
            btnCancelBPO.Visible = true;
            btnCancelBPO.Enabled = true;
            ddlSupplier.Enabled = false;
            txtExpiryAlert.Enabled = true;

            if (rstValidateRevision.ResultSet.Tables[1].Rows[0][0].ToString().Equals("1") && rstValidateRevision.ResultSet.Tables[0].Rows.Count > 0)
            {
                lblAddMorePropety.Visible = true;
                txtAddMoreBranches.Visible = true;
                pnlAddMoreBranches.Visible = true;
            }
        }
    }

    private void EnableDisableDateRevision()
    {
        Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim(), User.Identity.Name);
        if ((bool)rstValidateRevision.IsSuccessful)
        {
            //gvAttachmentDetail.Columns[0].Visible = false;
            //gvAttachmentDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[0].Visible = false;
            gvBPOItemDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[1].Visible = false;
            ddlPaymentTerms.Enabled = false;
            txtPaymentTerms.Enabled = false;
            ddlDeliveryTerms.Enabled = false;
            txtDeliveryTerms.Enabled = false;
            ddlCompetitiveBidding.Enabled = false;
            imgValidityDate.Visible = true;
            //imgEffectiveDate.Visible = true;
            imgRfqDate.Visible = false;
            txtSubject.Enabled = false;
            btnAddItemArticle.Visible = false;
            btnBulkUploadItems.Visible = false;
            btnTemplateDownload.Visible = false;
            fupBulkUpload.Visible = false;
            txtParentBPORef.Enabled = false;
            txtReasonBPO.Enabled = false;
            bpopopup.Hide();
            ddlSupplier.Enabled = false;
            txtExpiryAlert.Enabled = false;
            Panl1.Visible = false;
            gvBPOItemDetail.ShowFooter = false;
            //gvAttachmentDetail.ShowFooter = false;
            //gvAttachmentDetail.Columns[0].Visible = false;
            gvSpecialTerms.Enabled = false;
            txtQuotationID.Enabled = false;
            ddlRFQType.Enabled = false;
            txtAddMoreBranches.Enabled = false;
            btnRevision.Visible = true;
            btnRevision.Enabled = true;
            btnCancelBPO.Visible = true;
            btnCancelBPO.Enabled = true;
            txtCAvoidance.Enabled = false;
            txtCReduction.Enabled = false;
            txtCAvoidance.Enabled = false;
            txtCReduction.Enabled = false;
        }
    }

    private void sendMail(string TransactionID, string ApprovalAction, bool LastApproval)
    {
        try
        {

            CompanyName = "Pakistan Services Limited";



            int IsSuccessfull;
            string RoutedName;
            string EmailAddress;
            string CcEmail;
            string Subject;
            string Property;
            string Supplier;
            CcEmail = "";

            Result rst = CBO.GetEmailtable(this.txtSendTo.Text, Prepare_By_Employee_ID.Text, User.Identity.Name, "BPO", txtBPOID.Text.Trim());

            if ((rst.ResultSet.Tables[0].Rows.Count == 0))
            {
                this.lblError.Visible = true;
                this.lblError.Text = "Email Address is not exist.";
                return;
            }
            else if ((LastApproval == false))
            {
                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString();
                // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                // 'Get Email of Sendto
                Property = rst.ResultSet.Tables[0].Rows[0][2].ToString();
                Supplier = rst.ResultSet.Tables[1].Rows[0][0].ToString();
            }
            else
            {
                if ((rst.ResultSet.Tables[1].Rows.Count == 0))
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = "Email Address is not exist.";
                    return;
                }

                EmailAddress = rst.ResultSet.Tables[2].Rows[0]["Email"].ToString();
                // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[2].Rows[0][0].ToString();
                // 'Get Email of Sendto
                CcEmail = rst.ResultSet.Tables[1].Rows[0][0].ToString();
                Supplier = rst.ResultSet.Tables[2].Rows[0][0].ToString();
                Property = rst.ResultSet.Tables[2].Rows[0][3].ToString();
            }
            string Prefix = "PSL";
            Subject = (Prefix + ("-P2P" + ("-" + TransactionID)));
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, ApprovalAction, Property, Supplier, RoutedName, CcEmail);
            if ((IsSuccessfull == 1))
            {
                CBO.InsertEmailLogs(FormID, TransactionID, Convert.ToInt32(AppUtility.GetEmployeeID), EmailAddress, Session["User_Type"].ToString(), Session["User_Type"].ToString());
            }
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }
    private void sendSupplierWithMCAttachmentMail(string TransactionID, string ApprovalAction, bool LastApproval)
    {
        try
        {

            CompanyName = "Pakistan Services Limited";


            int IsSuccessfull;
            string RoutedName;
            string EmailAddress;
            string CcEmail;
            string Subject;
            string Property;
            string Supplier;
            CcEmail = "";

            Result rst = CBO.GetEmailtable(this.txtSendTo.Text, Prepare_By_Employee_ID.Text, User.Identity.Name, "BPO", txtBPOID.Text.Trim());

            if ((rst.ResultSet.Tables[0].Rows.Count == 0))
            {
                this.lblError.Visible = true;
                this.lblError.Text = "Email Address is not exist.";
                return;
            }
            else if ((LastApproval == false))
            {
                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString();
                // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                // 'Get Email of Sendto
                Property = rst.ResultSet.Tables[0].Rows[0][2].ToString();
                Supplier = rst.ResultSet.Tables[1].Rows[0][0].ToString();
            }
            else
            {
                if ((rst.ResultSet.Tables[1].Rows.Count == 0))
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = "Email Address is not exist.";
                    return;
                }

                EmailAddress = rst.ResultSet.Tables[2].Rows[0]["Email"].ToString();
                // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[2].Rows[0][0].ToString();
                // 'Get Email of Sendto
                CcEmail = rst.ResultSet.Tables[1].Rows[0][0].ToString();
                Supplier = rst.ResultSet.Tables[2].Rows[0][0].ToString();
                Property = rst.ResultSet.Tables[2].Rows[0][3].ToString();
            }
            string Prefix = "PSL";
            Subject = (Prefix + ("-P2P" + ("-" + TransactionID)));
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApprovalWithMCAttachment(EmailAddress, Subject, TransactionID, ApprovalAction, Property, Supplier, RoutedName, CcEmail);
            if ((IsSuccessfull == 1))
            {
                CBO.InsertEmailLogs(FormID, TransactionID, Convert.ToInt32(AppUtility.GetEmployeeID), EmailAddress, Session["User_Type"].ToString(), Session["User_Type"].ToString());
            }
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }
    private int SendEmailToAllApprovalWithMCAttachment(string ToEmail, string subject, string TransactionID, string ActionText, string Property, string Supplier, string RoutedName, string CcEmail = null)
    {
        try
        {
            string[] MailBody = new string[21];
            // Warning!!! Optional parameters not supported
            MailBody[0] = ActionText;
            MailBody[1] = "Master Catalogue No.";
            MailBody[2] = TransactionID;
            MailBody[3] = "Property: ";
            MailBody[4] = Property;
            MailBody[5] = "Supplier: ";
            MailBody[6] = Supplier;
            MailBody[7] = "Routed to: ";
            MailBody[8] = RoutedName;

            // Commented by HA (5-Sep-22) req from zuhair... this comment should not visible to supplier
            MailBody[9] = "Comment: ";
            MailBody[10] = ""; //this.txtSendingReasonEdit.Text;

            MailBody[11] = "Subject:";
            MailBody[12] = txtSubject.Text;
            MailBody[13] = "Send By: ";
            MailBody[14] = User.Identity.Name;
            MailBody[15] = "Pending Action: ";
            MailBody[16] = PendingActionEmail;
            MailBody[17] = "Note: ";
            MailBody[18] = "If the Master Catalogue is not declined within 48 hours it will be considered as accepted.";
            MailBody[19] = ("Please click following link to view details of your Master Catalogue:" + ("<a href= " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + (" > " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>")))));
            MailBody[20] = CompanyName;
            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendSupplierMCEmail(ToEmail, subject, MailBody, 12, CcEmail, TransactionID, false);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
    private int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string Property, string Supplier, string RoutedName, string CcEmail = null)
    {
        try
        {
            string[] MailBody = new string[21];
            // Warning!!! Optional parameters not supported
            MailBody[0] = ActionText;
            MailBody[1] = "Master Catalogue No.";
            MailBody[2] = TransactionID;
            MailBody[3] = "Property: ";
            MailBody[4] = Property;
            MailBody[5] = "Supplier: ";
            MailBody[6] = Supplier;
            MailBody[7] = "Routed to: ";
            MailBody[8] = RoutedName;
            MailBody[9] = "Comment: ";
            MailBody[10] = this.txtSendingReasonEdit.Text;
            MailBody[11] = "Subject:";
            MailBody[12] = txtSubject.Text;
            MailBody[13] = "Send By: ";
            MailBody[14] = User.Identity.Name;
            MailBody[15] = "Pending Action: ";
            MailBody[16] = PendingActionEmail;
            MailBody[17] = "Note: ";
            MailBody[18] = "If the Master Catalogue is not declined within 48 hours it will be considered as accepted.";
            MailBody[19] = ("Please click following link to view details of your Master Catalogue:" + ("<a href= " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + (" > " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>")))));
            MailBody[20] = CompanyName;
            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 12, CcEmail);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

    private void GenerateEmailPDF(string Transaction_ID)
    {
        Result rst;
        string Logo1 = string.Empty;

        try
        {
            string reportPath;
            reportPath = Server.MapPath("~/Procurement/Reports/MCExportPDF.rpt");
            // End If
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);
            BPO_BAL POBO = new BPO_BAL();

            //Logo Working
            Procurement_Lib.BAL.BPO_BAL objCompany = new Procurement_Lib.BAL.BPO_BAL();
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName);
            System.Data.DataTable dtFooter;
            if ((bool)rst.IsSuccessful)
            {
                dtFooter = rst.ResultSet.Tables[0];
                if ((dtFooter.Rows.Count > 0))
                {
                    Logo1 = Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "" || Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "False" ? dtFooter.Rows[0]["Logo1"].ToString() : Convert.ToString(dtFooter.Rows[0].IsNull("Logo1"));
                    this.lblError.Text = "";
                }
                else
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = "Company Name in profile is mismatched.";
                    return;
                }
            }


            rst = POBO.GetMCEmailPdfReport(Transaction_ID);
            if ((bool)rst.IsSuccessful)
            {
                if ((rst.ResultSet.Tables[0].Rows.Count == 0))
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = "Error: The selected Master Catalogue is invalid or cancelled.";
                    return;
                }
                else
                {
                    this.lblError.Text = "";
                }

                string TransactionID = rst.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
                rst.ResultSet.Tables[0].TableName = "SP_BPO_PRINTABLE_MASTER_GET_REPORT";
                rst.ResultSet.Tables[1].TableName = "SP_BPO_PRINTABLE_ITEM_DETAIL_GET_REPORT";
                rst.ResultSet.Tables[2].TableName = "SP_BPO_PRINTABLE_SPECIAL_TERMS_GET_REPORT";
                rst.ResultSet.Tables[3].TableName = "SP_BPO_PRINTABLE_GENERAL_TERMS_GET_REPORT";

                Procurement.ProcurementBOL.MasterCatalogueDataSet.BuyeLogoDataTable dt = new Procurement.ProcurementBOL.MasterCatalogueDataSet.BuyeLogoDataTable();
                MasterCatalogueDataSet.BuyeLogoRow row;
                row = dt.NewBuyeLogoRow();

                byte[] logoimage = null;
                if (LogoExists(Logo1.ToString(), ref logoimage))
                {
                    row["LOGO1"] = logoimage;
                }
                else
                {
                    row.SetLogo1Null();
                }

                dt.Rows.Add(row);
                dt.AcceptChanges();
                rst.ResultSet.Tables.Add(dt);
                rst.ResultSet.Tables[4].TableName = "BuyeLogo";
                rst.ResultSet.AcceptChanges();

                rptDocument.SetDataSource(rst.ResultSet);
                ExportOptions CrExportOptions;
                DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
                PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();

                string FileName = "P2P_MC_";

                int companyid = Convert.ToInt32(UserProfileInfo.GetProfile.CompanyID.ToString());
                string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                path = (path + ((companyid == 1) ? "PSL/MasterCataloguePDFReport/" : "HHL/MasterCataloguePDFReport/"));

                if (Directory.Exists(path))
                {
                    CrDiskFileDestinationOptions.DiskFileName = ((path + (FileName + (TransactionID + ".pdf"))));
                    CrExportOptions = rptDocument.ExportOptions;

                    var withBlock = CrExportOptions;
                    withBlock.ExportDestinationType = ExportDestinationType.DiskFile;
                    withBlock.ExportFormatType = ExportFormatType.PortableDocFormat;
                    withBlock.DestinationOptions = CrDiskFileDestinationOptions;
                    withBlock.FormatOptions = CrFormatTypeOptions;
                    rptDocument.Export();
                }

                this.lblError.Text = "";
                this.rptDocument.Close();
                this.rptDocument.Dispose();
            }
            else
            {
                this.lblError.Text = rst.Message.ToString();
                this.lblError.Visible = true;
                this.rptDocument.Close();
                this.rptDocument.Dispose();
            }

        }
        catch (Exception ex)
        {
            this.lblError.Text = ex.ToString();
            this.rptDocument.Close();
            this.rptDocument.Dispose();
        }
    }

    bool LogoExists(string Logofile, ref byte[] LogoImage)
    {
        if ((Logofile == String.Empty))
        {
            return false;
        }
        else if (File.Exists(Server.MapPath(string.Concat("~/", Logofile))))
        {
            FileStream fs = new FileStream(Server.MapPath(string.Concat("~/", Logofile)), FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            LogoImage = br.ReadBytes((int)br.BaseStream.Length);
            br = null;
            fs.Close();
            fs = null;
        }
        else
        {
            return false;
        }

        return true;
    }

    private void showHideBPOItemFooter()
    {
        if (ddlPreparedBy.SelectedValue != Request.QueryString["SentTo"])// HA do not show this when sent back to other than initiator 
        {
            gvBPOItemDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[1].Visible = false;
        }
        else if (ddlPreparedBy.SelectedValue == Request.QueryString["SentTo"] && (txtVersion.Text == "0" || txtVersion.Text == string.Empty))// HA show this when sent back to initiator
        {
            btnAddItemArticle.Visible = true;
            btnBulkUploadItems.Visible = true;
            btnTemplateDownload.Visible = true;
            fupBulkUpload.Visible = true;
            Panl1.Visible = true;

            gvBPOItemDetail.FooterRow.Visible = true;
            gvBPOItemDetail.Columns[1].Visible = true;

        }
        if (ddlPreparedBy.SelectedValue == User.Identity.Name && AppUtility.GetEmployeeBranchID != "1" && chkbx_OneTime.Checked == false && (ViewState["isDistributor"].ToString() == "1"))// HA do not show when isDistributor and parent MC
        {
            gvBPOItemDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[1].Visible = false;
            gvBPOItemDetail.Columns[0].Visible = false;
            btnAddItemArticle.Visible = false;
            btnBulkUploadItems.Visible = false;
            btnTemplateDownload.Visible = false;
            fupBulkUpload.Visible = false;
            Panl1.Visible = false;
        }
        if (ddlPreparedBy.SelectedValue == User.Identity.Name && AppUtility.GetEmployeeBranchID != "1" && chkbx_OneTime.Checked == false && txtParentBPORef.Text != string.Empty && (ViewState["isDistributor"].ToString() == "0"))// HA do not show when isDistributor and parent MC
        {
            btnAddItemArticle.Visible = false;
            btnBulkUploadItems.Visible = false;
            btnTemplateDownload.Visible = false;
            fupBulkUpload.Visible = false;
            Panl1.Visible = false;

            gvBPOItemDetail.FooterRow.Visible = false;
            gvBPOItemDetail.Columns[1].Visible = false;
            gvBPOItemDetail.Columns[0].Visible = false;
        }
        if (chkbx_OneTime.Checked) // do not show when one time only
        {
            gvBPOItemDetail.ShowFooter = false;
            gvBPOItemDetail.FooterRow.Visible = false;

            btnAddItemArticle.Visible = false;
            btnBulkUploadItems.Visible = false;
            btnTemplateDownload.Visible = false;
            fupBulkUpload.Visible = false;
            Panl1.Visible = false;
        }
    }

    //private bool MCBackDateSelection()
    //{
    //    //MC Back Date For PSL Only (31-08-2023 By Zuhair Ali)
    //    if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
    //    {
    //        CalendarExtender1.StartDate = DateTime.Now;
    //        return true;
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //}

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new BPO_BAL();
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightsNew(User.Identity.Name);
        ViewState["QueryString"] = Convert.ToString(Request.QueryString["BPOID"]);

        if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
        {
            CalendarExtender1.StartDate = DateTime.Now;
        }

        if (!IsPostBack)
        {
            if (UserRights == null)
            {
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        ViewState["FileName"] = string.Empty;
                        Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"].ToString();

                        if (UserRights != null)
                        {
                            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                if ((ViewState["QueryString"] == "" || ViewState["QueryString"] == null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Add")
                                {
                                    ViewState["ITEMID"] = string.Empty;
                                    ViewState["isDistributor"] = string.Empty;

                                    Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = CreateBPOAttachmentDetailTable();
                                    LoadBPOAttachmentDetail(Session["BPOAttachmentDetailTable"] as DataTable);

                                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);

                                    Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = CreateBPOTermsConditionsTable();
                                    fillGVgvpaymentTerm(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] as DataTable);

                                    setDefaults();
                                    ddlBranches();
                                    LoadStartupData();
                                    setInputEnabled(true);
                                    btnSave.Visible = true;
                                    btnSaveDraft.Visible = true;
                                    btnCancel.Visible = true;
                                    gvSpecialTerms.ShowFooter = true;
                                    RevisionType.Visible = false;

                                    //History of Items Enabled False on Preparing                                   
                                    pnlHistoryItems.Visible = false;
                                    pnlCollapsible_History.Visible = false;

                                    if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                                    {
                                        txtBranch.Enabled = false;
                                    }
                                }
                            }

                            else if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                btnSave.Visible = false;
                                btnSaveDraft.Visible = false;
                                btnCancel.Visible = false;
                            }

                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                                btnApproved.Visible = false;
                                btnDisApproved.Visible = false;
                                btnSentBack.Visible = false;
                            }

                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                            {
                                Response.Redirect("../default.aspx", true);
                            }

                            else if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                            {
                                //Below if is use for modification on User Level
                                #region Below if is use for modification on User Level
                                if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name == Request.QueryString["SentTo"])
                                {

                                    lbtnRef.Visible = true;
                                    // HA added a button for supplier print
                                    hideFieldsForSupplier();
                                    RevisionType.Visible = false;
                                    btnMCTemplateClone.Visible = false;
                                    PanelMCClone.Visible = false;
                                    fillData();

                                    LoadSignatories();

                                    if (((ddlCheckedBy.Items.Count == 0) && ((ddlApprovedBy.Items.Count == 0) && ((ddlApprovedBy3.Items.Count == 0) && ((User.Identity.Name == Request.QueryString["SentTo"]) && (ddlPreparedBy.SelectedValue == Request.QueryString["SentTo"]))))))
                                    {
                                        if (rdbDateRevision.Checked == true)
                                        {
                                            EnableDisableDateRevision();
                                            btnRevision.Visible = false;
                                            btnCancelBPO.Visible = false;
                                        }
                                        else
                                        {
                                            EnableDisableFullRevision();
                                            btnRevision.Visible = false;
                                            btnCancelBPO.Visible = false;
                                        }

                                        if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
                                        {
                                            //Below lines are for enable/disable date selection on the modification/draft mode Zuhair 19-09-2023
                                            if (!OneTimeApproval)
                                            {
                                                imgEffectiveDate.Visible = true;
                                            }
                                            else
                                            {
                                                imgEffectiveDate.Visible = false;
                                            }
                                        }

                                    }

                                    if (chkbx_OneTime.Checked)
                                    {
                                        gvBPOItemDetail.ShowFooter = false;
                                    }

                                    if (!(bool)chkIsActive.Checked)
                                    {
                                        bpopopup.Hide();
                                        Panl1.Visible = false;
                                        btnApproved.Visible = false;
                                        btnSentBack.Visible = false;
                                        btnDisApproved.Visible = false;
                                        btnSaveDraft.Visible = false;
                                        btnCancel.Visible = false;
                                    }
                                }

                                #endregion

                                else if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "S" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name == Request.QueryString["SentTo"])
                                {
                                    gvBPOItemDetail.Columns[10].Visible = false;
                                    gvBPOItemDetail.Columns[12].Visible = false;
                                    lbtnRef.Visible = true;
                                    // HA added a button for supplier print
                                    hideFieldsForSupplier();
                                    lblGrandTotal.Visible = false;
                                    bltotalprice.Visible = false;
                                    fillData();
                                    LoadSignatories();
                                    RevisionType.Visible = false;
                                    Result rstSupplierValidation = CBO.GetSupplierValidations(txtBPOID.Text.Trim());
                                    if ((bool)rstSupplierValidation.IsSuccessful)
                                    {
                                        if (rstSupplierValidation.ResultSet.Tables[0].Rows.Count > 0)
                                        {
                                            btnSupplierApproved.Visible = true;
                                            btnSupplierDisapproved.Visible = true;
                                            btnSupplierSentBack.Visible = true;
                                            pnlCollapsible_Approvals.Visible = false;
                                            this.gvAttachmentDetail.ShowFooter = false;
                                            this.gvSpecialTerms.ShowFooter = false;
                                        }
                                        else
                                        {
                                            btnSupplierApproved.Visible = false;
                                            btnSupplierDisapproved.Visible = false;
                                            btnSupplierSentBack.Visible = false;
                                            pnlCollapsible_Approvals.Visible = false;
                                            this.gvAttachmentDetail.ShowFooter = false;
                                            this.gvSpecialTerms.ShowFooter = false;
                                        }
                                    }
                                }
                                else if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name != Request.QueryString["SentTo"])
                                {
                                    lbtnRef.Visible = true;
                                    //lbtnPrintSupplier.Visible = false;
                                    btnMCTemplateClone.Visible = false;
                                    CloID.Visible = false;
                                    fillData();
                                    LoadSignatories();

                                    if (!(bool)chkIsActive.Checked)
                                    {
                                        bpopopup.Hide();
                                        Panl1.Visible = false;
                                        btnApproved.Visible = false;
                                        btnSentBack.Visible = false;
                                        btnDisApproved.Visible = false;
                                        btnSaveDraft.Visible = false;
                                        btnCancel.Visible = false;
                                    }

                                    if (ddlPreparedBy.SelectedValue == User.Identity.Name)
                                    {
                                        if (!(bool)chkIsActive.Checked)
                                        {
                                            bpopopup.Hide();
                                            Panl1.Visible = false;
                                            btnApproved.Visible = false;
                                            btnSentBack.Visible = false;
                                            btnDisApproved.Visible = false;
                                            btnSaveDraft.Visible = false;
                                            btnCancel.Visible = false;
                                        }
                                        else
                                        {
                                            //bpopopup.Hide();
                                            //Panl1.Visible = false;
                                            ddlSupplier.Enabled = false;
                                            txtBranch.Enabled = false;
                                            txtQuotationID.Enabled = false;
                                            txtExpiryAlert.Enabled = false;
                                            ddlOverGroupCategory.Enabled = false;
                                            chkbx_OneTime.Enabled = false;
                                            chkbx_Distributor.Enabled = false;
                                            btnApproved.Visible = false;
                                            btnSentBack.Visible = false;
                                            btnDisApproved.Visible = false;
                                            btnSaveDraft.Visible = false;
                                            btnCancel.Visible = false;
                                            gvSpecialTerms.ShowFooter = false;
                                            txtCAvoidance.Enabled = false;
                                            txtCReduction.Enabled = false;

                                            Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim(), User.Identity.Name);

                                            if ((bool)rstValidateRevision.IsSuccessful)
                                            {
                                                if (rstValidateRevision.ResultSet.Tables[0].Rows.Count > 0)
                                                {
                                                    if (chkbx_OneTime.Checked)
                                                    {
                                                        chkbx_OneTime.Enabled = false;
                                                        gvBPOItemDetail.Columns[1].Visible = false;
                                                        gvBPOItemDetail.ShowFooter = false;
                                                        gvBPOItemDetail.FooterRow.Visible = false;
                                                        btnAddItemArticle.Visible = false;
                                                        btnBulkUploadItems.Visible = false;
                                                        btnTemplateDownload.Visible = false;
                                                        txtParentBPORef.Enabled = false;
                                                        fupBulkUpload.Visible = false;
                                                        bpopopup.Hide();
                                                        Panl1.Visible = false;
                                                        RevisionType.Visible = true;
                                                        txtCAvoidance.Enabled = false;
                                                        txtCReduction.Enabled = false;
                                                    }
                                                    btnRevision.Visible = true;
                                                    btnRevision.Enabled = false;
                                                    txtQuotationID.Enabled = false;
                                                    if ((chkIsActive.Checked != false))
                                                    {
                                                        btnCancelBPO.Visible = true;

                                                        chkbx_OneTime.Enabled = false;
                                                        gvBPOItemDetail.Columns[0].Visible = false;
                                                        gvBPOItemDetail.Columns[1].Visible = false;
                                                        gvBPOItemDetail.ShowFooter = false;
                                                        gvBPOItemDetail.FooterRow.Visible = false;
                                                        gvSpecialTerms.ShowFooter = false;
                                                        gvSpecialTerms.Enabled = false;
                                                        //gvAttachmentDetail.Columns[0].Visible = false;
                                                        //gvAttachmentDetail.ShowFooter = false;
                                                        imgEffectiveDate.Visible = false;
                                                        imgValidityDate.Visible = false;
                                                        imgRfqDate.Visible = false;
                                                        txtSubject.Enabled = false;
                                                        ddlRFQType.Enabled = false;
                                                        ddlPaymentTerms.Enabled = false;
                                                        ddlDeliveryTerms.Enabled = false;
                                                        ddlCompetitiveBidding.Enabled = false;
                                                        txtPaymentTerms.Enabled = false;
                                                        txtDeliveryTerms.Enabled = false;
                                                        btnAddItemArticle.Visible = false;
                                                        btnBulkUploadItems.Visible = false;
                                                        btnTemplateDownload.Visible = false;
                                                        txtParentBPORef.Enabled = false;
                                                        fupBulkUpload.Visible = false;
                                                        bpopopup.Hide();
                                                        Panl1.Visible = false;
                                                        txtBranch.Enabled = false;
                                                        RevisionType.Visible = true;
                                                        //if (((ddlCheckedBy.Items.Count == 0) && ((ddlApprovedBy.Items.Count == 0) && ((ddlApprovedBy3.Items.Count == 0)))))
                                                        //{
                                                        //    if (chkbx_Is_LastApproval.Checked == true)
                                                        //    {
                                                        rdbDateRevision.Checked = false;
                                                        rdbFullRevision.Checked = false;
                                                        txtCAvoidance.Enabled = false;
                                                        txtCReduction.Enabled = false;
                                                        //    }    
                                                        //}                              
                                                    }
                                                    if (rstValidateRevision.ResultSet.Tables[1].Rows[0][0].ToString().Equals("1"))
                                                    {
                                                        lblAddMorePropety.Visible = false;
                                                        txtAddMoreBranches.Visible = false;
                                                        pnlAddMoreBranches.Visible = false;
                                                    }
                                                }
                                                else
                                                {
                                                    EnableDisableRevision();
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {

                                    }
                                }
                            }
                        }
                        else
                        {
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }
            }
        }
        if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name != Request.QueryString["SentTo"])
        {
            lbtnRef.Visible = true;
            //lbtnPrintSupplier.Visible = false;
            if (ddlPreparedBy.SelectedValue == User.Identity.Name)
            {
                if (chkbx_OneTime.Checked)
                {
                    chkbx_OneTime.Enabled = false;
                    gvBPOItemDetail.Columns[1].Visible = false;
                    gvBPOItemDetail.ShowFooter = false;
                    gvBPOItemDetail.FooterRow.Visible = false;
                    btnAddItemArticle.Visible = false;
                    btnBulkUploadItems.Visible = false;
                    btnTemplateDownload.Visible = false;
                    txtParentBPORef.Enabled = false;
                    fupBulkUpload.Visible = false;
                    bpopopup.Hide();
                    Panl1.Visible = false;
                    txtBranch.Enabled = false;
                    RevisionType.Visible = true;
                }

                Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim(), User.Identity.Name);
                if ((bool)rstValidateRevision.IsSuccessful)
                {
                    if (rstValidateRevision.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        btnRevision.Visible = true;
                        txtQuotationID.Enabled = true;
                        if ((chkIsActive.Checked != false))
                        {
                            btnCancelBPO.Visible = true;
                            if (!string.IsNullOrEmpty(ExpiryDate))
                            {
                                ValidityTextBox.Text = ExpiryDate;
                            }

                            chkbx_OneTime.Enabled = false;
                            //reshma
                            //gvBPOItemDetail.Columns[1].Visible = false;
                            //gvBPOItemDetail.ShowFooter = false;
                            //gvBPOItemDetail.FooterRow.Visible = false;
                            //reshma
                            btnAddItemArticle.Visible = false;
                            btnBulkUploadItems.Visible = false;
                            btnTemplateDownload.Visible = false;
                            txtParentBPORef.Enabled = false;
                            fupBulkUpload.Visible = false;
                            bpopopup.Hide();
                            Panl1.Visible = false;
                            txtBranch.Enabled = false;
                            RevisionType.Visible = true;

                            if (rdbDateRevision.Checked == true || rdbFullRevision.Checked == false)
                            {
                                if (chkbx_Is_LastApproval.Checked == false)
                                {
                                    rdbDateRevision.Checked = false;
                                    rdbFullRevision.Checked = false;
                                }
                            }
                        }
                        if (rstValidateRevision.ResultSet.Tables[1].Rows[0][0].ToString().Equals("1"))
                        {
                            lblAddMorePropety.Visible = false;
                            txtAddMoreBranches.Visible = false;
                            pnlAddMoreBranches.Visible = false;
                        }
                    }
                    else
                    {
                        EnableDisableRevision();
                    }
                }
            }

            else
            {
                if (Request.QueryString["OperationMode"] == "Edit" && rdbDateRevision.Checked == false && rdbFullRevision.Checked == true)
                {
                    EnableDisableFullRevision();


                    //reshma
                    gvBPOItemDetail.FooterRow.Visible = true;
                    gvBPOItemDetail.Columns[1].Visible = true;
                    gvBPOItemDetail.Columns[0].Visible = true;
                    gvBPOItemDetail.Enabled = true;
                    //for Delete button visible false
                    foreach (GridViewRow row in gvBPOItemDetail.Rows)
                    {
                        LinkButton lbbtnDel = (LinkButton)row.FindControl("btnDel");
                        lbbtnDel.Visible = false;
                    }
                }
            }
        }
    }

    protected void chkAll_CheckedChanged(object sender, EventArgs e)
    {
        bool isAllChecked = true;

        foreach (ListItem item in cblBranch.Items)
        {
            if (chkAll.Checked == false)
            {
                isAllChecked = false;
                txtBranch.Text = string.Empty;
                List<string> values = new List<string>();
                foreach (ListItem cbitem in cblBranch.Items)
                {
                    cbitem.Selected = chkAll.Checked;
                    values.Add(cbitem.Text);
                }
                break;
            }
            else if (chkAll.Checked == true)
            {
                List<string> values = new List<string>();
                foreach (ListItem cbitem in cblBranch.Items)
                {
                    cbitem.Selected = chkAll.Checked;
                    values.Add(cbitem.Text);
                }
                isAllChecked = true;
                txtBranch.Text = String.Join(",", values.ToArray());
                break;
            }
        }

        chkAll.Checked = isAllChecked;
    }

    protected void cblBranch_TextChanged(object sender, EventArgs e)
    {
        bool isAllChecked = true;
        List<string> values = new List<string>();
        foreach (ListItem lst in cblBranch.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }
            if (lst.Selected == false)
            {
                isAllChecked = false;
            }
        }
        txtBranch.Text = String.Join(",", values.ToArray());
        chkAll.Checked = isAllChecked;

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }
    }

    protected void cblAddMoreBranch_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        foreach (ListItem lst in cbl_AddMoreBranches.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }
        }
        txtAddMoreBranches.Text = String.Join(",", values.ToArray());

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;

        try
        {
            Button button = sender as Button;

            if (chkbx_OneTime.Checked != true && Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
            {
                rfvParentBPO.Enabled = false;
                rfvParentBPO.Visible = false;
            }

            //DataTable dtCheckDuplication = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

            foreach (GridViewRow fdr in gvBPOItemDetail.Rows)
            {

                Label lblitemID = ((Label)(fdr.FindControl("lblitemID")));
                TextBox txtitem = ((TextBox)(fdr.FindControl("txtitem")));
                TextBox txtQty = ((TextBox)(fdr.FindControl("txtQty")));
                TextBox txtUnitPrice = ((TextBox)(fdr.FindControl("txtUnitPrice")));
                TextBox txtDays = ((TextBox)(fdr.FindControl("txtDays")));
                if ((txtDays.Text == string.Empty || txtDays.Text == "0.00") || (txtUnitPrice.Text == "0.00" || txtUnitPrice.Text == string.Empty) || (txtQty.Text == "0.00" || txtQty.Text == string.Empty))
                {
                    lblError.Text = "Please enter Quantity, Unit Price & Delivery Lead Time (Days) of item " + lblitemID.Text.Trim() + ".";
                    lblitemID.ForeColor = System.Drawing.Color.Red;
                    lblError.Visible = true;
                    return;
                }
            }

            DataTable dtPaymentTermsAdding;
            foreach (GridViewRow gvr in gvSpecialTerms.Rows)
            {
                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = CreateBPOTermsConditionsTable();
                TextBox txtPayment_Term = ((TextBox)(gvr.FindControl("txtPayment_Term")));
                var txt = txtPayment_Term.Text;
                if (txtPayment_Term.Text != string.Empty || txtPayment_Term.Text != null)
                {
                    dtPaymentTermsAdding = (DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);
                    DataRow dr = dtPaymentTermsAdding.NewRow();

                    dr["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
                    dr["Special_Payment_Terms"] = txtPayment_Term.Text;
                    dr["Checked"] = true;
                    dr["tEnabled"] = false;
                    dtPaymentTermsAdding.Rows.Add(dr);
                    dtPaymentTermsAdding.AcceptChanges();

                    txtPaymentTerm.Text = (txtPaymentTerm.Text + (txtPayment_Term.Text + ","));

                    Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = dtPaymentTermsAdding;
                }
            }

            if (((txtPaymentTerm.Text == ",,") || (txtPaymentTerm.Text == "") || (txtPaymentTerm.Text == ",,,") || (txtPaymentTerm.Text == ",")))
            {
                lblError.Text = "Please select special terms before save.";
                lblError.Visible = true;
                return;
            }

            DataTable dtItemDetails = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

            if (((dtItemDetails).Rows[0]["Item_ID"].ToString() == null) || string.IsNullOrEmpty((dtItemDetails).Rows[0]["Item_ID"].ToString()))
            {
                lblError.Text = "Please add an item to continue.";
                lblError.Visible = true;
                return;
            }

            if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString())))
            {
                lblError.Text = "Please add special terms & conditions to continue.";
                lblError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(this.txtBPOID.Text) && Request.QueryString["OperationMode"] == "Add" && Session["UserType"].ToString() == "E")
            {

                rfvRFQType.Enabled = true;
                rfvRFQType.Visible = true;

                if (chkbx_OneTime.Checked)
                {
                    rfvtxtReasonPO.Enabled = true;
                    rfvParentBPO.Enabled = true;
                }
                else
                {
                    rfvtxtReasonPO.Enabled = false;
                    rfvParentBPO.Enabled = false;
                }

                Page.Validate("FinalSave");

                if (Page.IsValid == true)
                {
                    lblError.Text = "";
                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime RFQDate = DateTime.ParseExact(this.txtRfqDate.Text.Trim(), "dd/MM/yyyy", null);
                    if (EffectiveDate > ValidityTextBox)
                    {
                        lblError.Text = "Effective date must be greater than Expiry date.";
                        lblError.Visible = true;
                        return;
                    }
                    //reshma
                    int CostAvoidance = txtCAvoidance.Text == "" ? 0 : Convert.ToInt32(txtCAvoidance.Text);
                    int CostReduction = txtCReduction.Text == "" ? 0 : Convert.ToInt32(txtCReduction.Text);
                    //reshma

                    Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                    int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                    int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);

                    CBO.Effective_Date = EffectiveDate;
                    CBO.Validity_Date = ValidityTextBox;
                    CBO.RFQ_Date = RFQDate;
                    CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.Allow_Distributors = chkbx_Distributor.Checked;
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.RFQ_No = this.txtQuotationID.Text.Trim();
                    CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                    CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                    CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                    CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                    CBO.BPO_One_Time = chkbx_OneTime.Checked;
                    CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                    CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                    CBO.Parent_BPO_Ref = txtParentBPORef.Text.Trim();
                    CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                    CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                    CBO.RFQType_ID = Convert.ToInt32(ddlRFQType.SelectedValue);
                    CBO.Subject = txtSubject.Text.Trim();
                    CBO.Created_By = User.Identity.Name;
                    CBO.Is_Active = this.chkIsActive.Checked;
                    //reshma
                    CBO.Cost_Avoidance = CostAvoidance;
                    CBO.Cost_Reduction = CostReduction;
                    //reshma
                    if (button.Text == "Save as Draft")
                    {
                        CBO.Is_Draft_Saved = true;
                        CBO.Is_Final_Saved = false;
                        RoutingReason = (int)AMR_ROUTING_REASONS.Draft;
                    }
                    else if (button.Text == "Submit")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                        RoutingReason = (int)AMR_ROUTING_REASONS.Approved1;
                    }

                    Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false, rdbDateRevision.Checked);

                    if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                    {
                        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Prepared;
                        Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                        txtSendTo.Text = rstApprovalUser.ResultSet.Tables[0].Rows[0][5].ToString();
                    }
                    else
                    {
                        lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Master Catalogue cannot be generated.";
                        lblError.Visible = true;
                        return;
                    }

                    Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityTextBox, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
                    if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                    {
                        lblError.Text = "The selected items are already available with same supplier, same effective date or in same property.";
                        lblError.Visible = true;
                        return;
                    }

                    DataTable dtInsertRecord = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

                    if (chkbx_OneTime.Checked || txtParentBPORef.Text.Trim() != string.Empty)
                    {
                        dtInsertRecord.Columns.Remove("GrandTotal");
                    }

                    //clone
                    if (txthdnMCID.Text != "" || txthdnMCID.Text != String.Empty)
                    {
                        dtInsertRecord.Columns.Remove("GrandTotal");

                    }
                    //clone

                    dtInsertRecord.Columns.Remove("Flag");

                    if (dtInsertRecord.Columns.Contains("ItemsCount"))
                    {
                        dtInsertRecord.Columns.Remove("ItemsCount");
                    }

                    rst = CBO.InsertRecord(dtInsertRecord, (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                    Result rst3 = CBO.GetBPOTransactionID(Convert.ToInt32(rst.Identity), "MC");
                    string strTransactionID;
                    if (Convert.ToBoolean(rst3.IsSuccessful))
                    {
                        strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                        txtBPOID.Text = strTransactionID.ToString();
                        string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                        object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                        path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                        string line = ViewState["FileName"].ToString();
                        int i = 0;
                        if (line != string.Empty)
                        {
                            foreach (var ExistingFileName in line.Split(','))
                            {
                                if ((ExistingFileName != ""))
                                {
                                    string NewfileName = string.Concat(strTransactionID + '-' + ExistingFileName);
                                    FileInfo TheFile = new FileInfo((path + ("\\" + ExistingFileName)));
                                    if (TheFile.Exists)
                                    {
                                        File.Move((path + ("\\" + ExistingFileName)), (path + ("\\" + NewfileName)));
                                    }
                                    i = (i + 1);
                                }
                            }
                        }
                    }

                    if ((bool)rst.IsSuccessful)
                    {
                        RemoveSessions();

                        if (button.Text == "Submit")
                        {
                            PendingActionEmail = "Approval 1";
                            Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rst.Identity), FormID, Activity_Type_ID, Sent_To, "Created: " + txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                            sendMail(txtBPOID.Text, ApprovalActionTxt, false);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (rst3.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been submitted successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/CreateMasterCatalogue.aspx?OperationMode=Add\'"))))), true);
                        }
                        else if (button.Text == "Save as Draft")
                        {
                            Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rst.Identity), FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), "Saved as Draft: " + txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (rst3.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been saved as draft successfully.\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))), true);
                        }

                        ClearFileds();
                    }
                }
            }

            else if (!string.IsNullOrEmpty(this.txtBPOID.Text) && Request.QueryString["OperationMode"] == "Edit" && Session["UserType"].ToString() == "E")
            {
                Page.Validate("AddItems");
                Page.Validate("FinalSave");

                if (ddlPreparedBy.SelectedValue == User.Identity.Name)
                {
                    rfvRFQType.Enabled = true;
                    rfvRFQType.Visible = true;
                }
                else
                {
                    rfvRFQType.Enabled = false;
                    rfvRFQType.Visible = false;
                }



                if (Page.IsValid == true)
                {
                    lblError.Text = "";

                    PopulateBusinessObject(CBO);

                    Result DualApprovalCheck = CBO.DualApprovalCheck(txtBPOID.Text, CBO.Approval_Sequence, 0, Convert.ToInt32(AppUtility.GetEmployeeID));

                    if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0"))
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                        btnSave.Visible = false;
                        return;
                    }

                    if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")])).Rows[0]["Item_ID"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")])).Rows[0]["Item_ID"].ToString())))
                    {
                        lblError.Text = "Please add an item to continue.";
                        lblError.Visible = true;
                        return;
                    }

                    DataTable dtPaymentTerms;
                    foreach (GridViewRow gvr in gvSpecialTerms.Rows)
                    {
                        Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = CreateBPOTermsConditionsTable();
                        TextBox txtPayment_Term = ((TextBox)(gvr.FindControl("txtPayment_Term")));
                        var txt = txtPayment_Term.Text;
                        if (txtPayment_Term.Text != string.Empty || txtPayment_Term.Text != null)
                        {
                            dtPaymentTerms = (DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);
                            DataRow dr = dtPaymentTerms.NewRow();

                            dr["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
                            dr["Special_Payment_Terms"] = txtPayment_Term.Text;
                            dr["Checked"] = true;
                            dr["tEnabled"] = false;
                            dtPaymentTerms.Rows.Add(dr);
                            dtPaymentTerms.AcceptChanges();

                            txtPaymentTerm.Text = (txtPaymentTerm.Text + (txtPayment_Term.Text + ","));

                            Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = dtPaymentTerms;
                        }
                    }

                    if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString())))
                    {
                        lblError.Text = "Please add special terms & conditions to continue.";
                        lblError.Visible = true;
                        return;
                    }

                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime RFQDate = DateTime.ParseExact(this.txtRfqDate.Text.Trim(), "dd/MM/yyyy", null);
                    if (EffectiveDate > ValidityTextBox)
                    {
                        lblError.Text = "Effective date must be greater than Expiry date.";
                        lblError.Visible = true;
                        return;
                    }

                    Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                    int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                    int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);
                    //reshma
                    int CostAvoidance = txtCAvoidance.Text == "" ? 0 : Convert.ToInt32(txtCAvoidance.Text);
                    int CostReduction = txtCReduction.Text == "" ? 0 : Convert.ToInt32(txtCReduction.Text);
                    //reshma

                    CBO.BPO_ID = Convert.ToInt32(ViewState["QueryString"]);
                    CBO.Effective_Date = EffectiveDate;
                    CBO.Validity_Date = ValidityTextBox;
                    CBO.RFQ_Date = RFQDate;
                    CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.Allow_Distributors = chkbx_Distributor.Checked;
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.RFQ_No = this.txtQuotationID.Text.Trim();
                    CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                    CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                    CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                    CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                    CBO.BPO_One_Time = chkbx_OneTime.Checked;
                    CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                    CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                    CBO.Parent_BPO_Ref = txtParentBPORef.Text.Trim();
                    CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                    CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                    CBO.RFQType_ID = Convert.ToInt32(ddlRFQType.SelectedValue == "" ? "0" : ddlRFQType.SelectedValue);
                    CBO.Subject = txtSubject.Text.Trim();
                    CBO.Modified_By = User.Identity.Name;
                    CBO.Is_Date_Revision = rdbDateRevision.Checked;
                    CBO.Is_Active = this.chkIsActive.Checked;
                    //reshma
                    CBO.Cost_Avoidance = CostAvoidance;
                    CBO.Cost_Reduction = CostReduction;
                    //reshma

                    CBO.Approved1_By_Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                    CBO.Approved2_By_Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                    CBO.Approved3_By_Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                    CBO.Approved4_By_Date = string.IsNullOrEmpty(txtApproved4Date.Text) ? (DateTime?)null : GetMDYDate(txtApproved4Date.Text);

                    if (button.Text == "Save as Draft")
                    {
                        CBO.Is_Draft_Saved = true;
                        CBO.Is_Final_Saved = false;
                        RoutingReason = (int)AMR_ROUTING_REASONS.Draft;

                    }
                    else if (button.Text == "Submit")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                        RoutingReason = (int)AMR_ROUTING_REASONS.Approved1;
                    }
                    else if (button.Text == "Approve")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                    }

                    Result rstWorkflowCheck = CBO.GetExistsUserInApprovalWorkflowSetup(Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ViewState["BPOID"]), User.Identity.Name);

                    if (((User.Identity.Name == ddlPreparedBy.SelectedValue) && (rstWorkflowCheck.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0")))
                    {
                        Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false, rdbDateRevision.Checked);

                        if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                        {
                            Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Prepared;
                            Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                            txtSendTo.Text = rstApprovalUser.ResultSet.Tables[0].Rows[0][5].ToString();
                        }
                        else
                        {
                            lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Master Catalogue cannot be generated.";
                            lblError.Visible = true;
                            return;
                        }

                        Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityTextBox, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
                        if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                        {
                            lblError.Text = "The selected items are already available with same supplier, same effective date or in same property.";
                            lblError.Visible = true;
                            return;
                        }

                        Result rst3 = CBO.GetBPOTransactionID(CBO.BPO_ID, "MC");
                        string strTransactionID;
                        if (Convert.ToBoolean(rst3.IsSuccessful))
                        {
                            strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                            txtBPOID.Text = strTransactionID.ToString();
                            string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                            object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                            path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                            string line = ViewState["FileName"].ToString();
                            int i = 0;
                            foreach (var ExistingFileName in line.Split(','))
                            {
                                if ((ExistingFileName != ""))
                                {
                                    string NewfileName = string.Concat(ExistingFileName);
                                    FileInfo TheFile = new FileInfo((path + ("\\" + ExistingFileName)));
                                    if (TheFile.Exists)
                                    {
                                        File.Move((path + ("\\" + ExistingFileName)), (path + ("\\" + NewfileName)));
                                    }
                                    i = (i + 1);
                                }
                            }
                        }

                        DataTable dtItems = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];
                        if (dtItems.Columns.Contains("GrandTotal"))
                        {
                            dtItems.Columns.Remove("GrandTotal");
                        }

                        if (dtItems.Columns.Contains("Flag"))
                        {
                            dtItems.Columns.Remove("Flag");
                        }
                        if (dtItems.Columns.Contains("ItemsCount"))
                        {
                            dtItems.Columns.Remove("ItemsCount");
                        }

                        Result rstUpdate = CBO.UpdateRecord(dtItems, (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                        if ((bool)rstUpdate.IsSuccessful)
                        {
                            RemoveSessions();

                            if (button.Text == "Submit")
                            {
                                PendingActionEmail = "Approval 01";
                                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                sendMail(txtBPOID.Text, ApprovalActionTxt, false);
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been approved successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))))), true);
                            }
                            else if (button.Text == "Save as Draft")
                            {
                                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), "Saved as Draft: " + txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been saved as draft successfully.\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))), true);
                            }

                            ClearFileds();
                        }
                    }
                    else
                    {
                        bool LastApproval;

                        Result rst1 = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false, rdbDateRevision.Checked);
                        if ((rst1.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            LastApproval = Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0][2]);
                            CBO.Is_Last_Approved = LastApproval;
                            EmailLastApproved = LastApproval;
                        }
                        else
                        {
                            LastApproval = false;
                        }

                        Result rstGetNextLevelUsers = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence + 1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, LastApproval, rdbDateRevision.Checked);

                        if ((rstGetNextLevelUsers.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Sent_To = Convert.ToInt32(rstGetNextLevelUsers.ResultSet.Tables[0].Rows[0][0]);
                        }

                        if (((rstGetNextLevelUsers.ResultSet.Tables[0].Rows.Count == 0) && ((LastApproval == false) && ((txtApprovals.Text != "Send Back To Initiator") && (txtApprovals.Text != "Disapprove")))))
                        {
                            lblError.Text = "Next level approval authority of Master Catalogue is not defined in Master Catalogue Workflow Setup, please contact Helpdesk to proceed further.";
                            btnApproved.Visible = true;
                            btnDisApproved.Visible = true;
                            btnSentBack.Visible = true;
                            btnSave.Visible = false;
                            lblError.Visible = true;
                            return;
                        }
                        else
                        {
                            string Supplier_Name;
                            bool Value = CheckApprovalHierarchy(txthdnApprovalSequence.Text);
                            if ((Value != false))
                            {
                                DataTable dtItems = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

                                dtItems.Columns.Remove("GrandTotal");
                                dtItems.Columns.Remove("Flag");
                                dtItems.Columns.Remove("ItemsCount");

                                Result rstUpdate = CBO.UpdateRecord(dtItems, (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                                Result islastApproval = CBO.GetLastApproval(Convert.ToInt32(ViewState["QueryString"]));

                                Result rstNextLevelSupplier = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]), rdbDateRevision.Checked);
                                Result rstNextLevelUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence + 1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]), rdbDateRevision.Checked);

                                if (Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]))
                                {
                                    Supplier_Name = rstNextLevelSupplier.ResultSet.Tables[0].Rows[0][1].ToString();
                                    Sent_To = Convert.ToInt32(rstNextLevelSupplier.ResultSet.Tables[0].Rows[0][0]);

                                    Routing = "for Supplier Approval";
                                    RoutingReason = (int)AMR_ROUTING_REASONS.SupplierApproval;
                                    Activity_Type_ID = 23;
                                }
                                else
                                {
                                    Supplier_Name = string.Empty;
                                    Sent_To = Convert.ToInt32(rstNextLevelUser.ResultSet.Tables[0].Rows[0][0]);
                                    txtSendTo.Text = rstNextLevelUser.ResultSet.Tables[0].Rows[0][5].ToString();
                                }

                                if ((Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0])))
                                {
                                    Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, "S", RoutingReason);

                                    GenerateEmailPDF(txtBPOID.Text.Trim());

                                    PendingActionEmail = "Master Catalogue Accepted";
                                    sendSupplierWithMCAttachmentMail(txtBPOID.Text, SenttoSupplier, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]));

                                    int companyid = Convert.ToInt32(UserProfileInfo.GetProfile.CompanyID.ToString());
                                    string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                                    path = (path + ((companyid == 1) ? "PSL/MasterCataloguePDFReport/" : "HHL/MasterCataloguePDFReport/"));

                                    DirectoryInfo directory = new DirectoryInfo(path);
                                    foreach (FileInfo file in directory.GetFiles())
                                    {
                                        if (file.Extension.ToLower().Equals(".pdf"))
                                        {
                                            file.Delete();
                                        }
                                    }

                                    //Supplier Auto Approval & Email Process
                                    //SupplierAutoApproval();

                                    RemoveSessions();

                                    //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been saved successfully and accepted automatically by the system.\'); window.location.href=\'../../default4.aspx\'"))), true);
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text + (" has been approved successfully and sent to " + (Supplier_Name + (" for necessary action" + ".\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))))), true);
                                }
                                else
                                {
                                    Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                    sendMail(txtBPOID.Text, ApprovalActionTxt, false);
                                    IsthislastApproval.Checked = CBO.Is_Last_Approved;
                                    if (Convert.ToBoolean(rstUpdate.IsSuccessful))
                                    {
                                        RemoveSessions();
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text + (" has been approved successfully and sent to " + (rstNextLevelUser.ResultSet.Tables[0].Rows[0][1].ToString() + (" " + (Routing + ".\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'")))))), true);
                                    }
                                    else
                                    {
                                        this.lblError.Visible = true;
                                        this.lblError.Text = rstUpdate.Message.ToString();
                                        return;
                                    }
                                }
                            }
                        }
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

    protected void ddlOverGroupCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rstOvergroup = CBO.GetItemsByOvergroupID(Convert.ToInt32(ddlOverGroupCategory.SelectedValue));
        if (Convert.ToBoolean(rstOvergroup.IsSuccessful))
        {
            Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
            LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
            HttpContext.Current.Session["Item_Detail"] = rstOvergroup.ResultSet.Tables[0];
        }
    }

    protected void gvBPOItemDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            lblError.Text = "";
            TextBox txtitem = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtitem");
            TextBox txtDescription = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtDescription");
            TextBox txtUnitPrice = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtUnitPrice");
            TextBox txtQty = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtQty");
            TextBox txtDays = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtDays");
            CheckBox ItemIsActive = (CheckBox)this.gvBPOItemDetail.FooterRow.FindControl("ItemIsActive");
            Label lblitemID = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblitemID");
            Label lblUoM = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblUoM");
            Label lblExpenseType = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblExpenseType");
            Label lblStockItem = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblStockItem");
            Label lblIsPerishable = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblIsPerishable");
            Label lblIsSerialized = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblIsSerialized");

            RequiredFieldValidator rfvUnitAdd = (RequiredFieldValidator)this.gvBPOItemDetail.FooterRow.FindControl("rfvUnitAdd");
            RequiredFieldValidator rfvItemAdd = (RequiredFieldValidator)this.gvBPOItemDetail.FooterRow.FindControl("rfvItemAdd");
            RequiredFieldValidator rfvDays = (RequiredFieldValidator)this.gvBPOItemDetail.FooterRow.FindControl("rfvDaysAdd");

            rfvUnitAdd.Enabled = true;
            rfvDays.Enabled = true;
            rfvItemAdd.Enabled = true;

            Page.Validate("AddItems");
            if (Page.IsValid == true)
            {
                if ((txtUnitPrice.Text == string.Empty || txtUnitPrice.Text == "0.00" || txtUnitPrice.Text == "0") || txtDays.Text == string.Empty || txtitem.Text == string.Empty || (txtQty.Text == string.Empty || txtQty.Text == "0.00" || txtQty.Text == "0"))
                {
                    lblError.Text = "Item / Article Name, Quantity, Unit Price & Delivery Lead Time (Days) is required.";

                    if (Request.QueryString["OperationMode"] == "Edit")
                    {
                        showHideBPOItemFooter();
                    }

                    return;
                }

                DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];

                if (this.gvBPOItemDetail.Rows[0].Visible == false)
                {
                    dt.Rows.Clear();
                }

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string dtItems = dt.Rows[i]["ITEM_ID"].ToString();
                        if (dtItems.Equals(lblitemID.Text.Trim()))
                        {
                            lblError.Text = "Item already exist.";
                            lblError.Focus();

                            if (Request.QueryString["OperationMode"] == "Edit")
                            {
                                showHideBPOItemFooter();
                            }

                            return;
                        }
                    }
                }

                DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);

                DateTime ValidityDate = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);

                Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityDate, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);

                if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                {
                    lblError.Text = "The selected items are already available with same supplier, same effective date or in same property.";

                    if (Request.QueryString["OperationMode"] == "Edit")
                    {
                        showHideBPOItemFooter();
                    }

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

                dr["BPO_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Detail_ID"]) + 1;
                dr["Item_ID"] = lblitemID.Text.Trim();
                dr["Item_Name"] = txtitem.Text.Trim();
                dr["Measurement_Type"] = lblUoM.Text.Trim();
                dr["Description"] = txtDescription.Text.Trim();
                dr["Expenditure_Type"] = lblExpenseType.Text.Trim();
                dr["Stock_Item"] = lblStockItem.Text.Trim();
                dr["Is_Perishable"] = lblIsPerishable.Text.Trim();
                dr["Is_Serialized"] = lblIsSerialized.Text.Trim();
                dr["Quantity"] = txtQty.Text.Trim();
                dr["Unit_Price"] = txtUnitPrice.Text.Trim();
                dr["Total_Price"] = (Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim()));
                dr["TAT_Days"] = txtDays.Text.Trim();
                dr["Is_Active"] = CheckedStatus;
                dr["Flag"] = "CU";

                dt.Rows.Add(dr);
                dt.AcceptChanges();

                ViewState["BPO_Detail_ID"] = Convert.ToInt64(ViewState["BPO_Detail_ID"]) + 1;
                Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"] = dt;
                this.gvBPOItemDetail.DataSource = dt;
                this.gvBPOItemDetail.ShowFooter = true;
                this.gvBPOItemDetail.DataBind();

                ddlOverGroupCategory.Enabled = false;
                chkbx_OneTime.Enabled = false;

                ViewState["ITEMID"] = (ViewState["ITEMID"] + string.Concat(",", lblitemID.Text));

                lblCalculate.Text = Convert.ToString((Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim())));
                var PendingPrice = bltotalprice.Text == "" ? "0" : bltotalprice.Text;
                var totalvalue = Convert.ToDecimal(PendingPrice) + Convert.ToDecimal(lblCalculate.Text);
                bltotalprice.Text = totalvalue.ToString();
                var noofitem = Convert.ToInt32(lbtCountofItems.Text);
                noofitem = noofitem + 1;
                lbtCountofItems.Text = noofitem.ToString();

                //reshma
                if (Request.QueryString["OperationMode"] == "Edit" || (txthdnMCID.Text != "" || txthdnMCID.Text != String.Empty))
                {
                    btnRevision.Visible = true;
                    btnCancelBPO.Visible = true;

                    foreach (GridViewRow row in gvBPOItemDetail.Rows)
                    {
                        LinkButton lbbtnDel = (LinkButton)row.FindControl("btnDel");
                        lbbtnDel.Visible = false;
                          

                    }

                }
                //reshma
            }
        }
    }

    protected void gvBPOItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int index = e.RowIndex;
        DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();

        var txtUnitPrice = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice"));
        var txtQty = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtQty"));
        hdnPreviousTotalVal.Value = (Convert.ToDecimal(txtUnitPrice.Text.Trim()) * Convert.ToDecimal(txtQty.Text.Trim())).ToString();

        lblCalculate.Text = Convert.ToString((Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim())));
        var PendingPrice = bltotalprice.Text == "" ? "0" : bltotalprice.Text;
        var DeletedTotal = hdnPreviousTotalVal.Value == string.Empty ? "0" : hdnPreviousTotalVal.Value;
        var totalvalue = Convert.ToDecimal(PendingPrice) - Convert.ToDecimal(DeletedTotal);
        bltotalprice.Text = totalvalue.ToString();

        var noofitem = Convert.ToInt32(lbtCountofItems.Text);
        noofitem = noofitem - 1;
        lbtCountofItems.Text = noofitem.ToString();

        Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"] = dt;
        this.LoadCatalogItemDetail(dt);

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }

        //var chk = (CheckBox)(this.gvBPOItemDetail.FooterRow.FindControl("ItemIsActive"));
        //if (Convert.ToBoolean(chk.Checked) == false)
        //{
        //    var temp = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("DeactivationReason"));
        //    temp.Enabled = true;
        //}
        //else
        //{
        //    var temp = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("DeactivationReason"));
        //    temp.Enabled = false;
        //}
    }

    protected void ItemIsActive_CheckedChanged(object sender, EventArgs e)
    {
        var chk = (CheckBox)(this.gvBPOItemDetail.FooterRow.FindControl("ItemIsActive"));
        if (Convert.ToBoolean(chk.Checked) == false)
        {
            var temp = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = true;
        }
        else
        {
            var temp = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("DeactivationReason"));
            temp.Enabled = false;
        }

    }

    protected void chkItemIsActive_CheckedChanged(object sender, EventArgs e)
    {
        if (this.gvBPOItemDetail.EditIndex != -1)
        {
            var chk = (CheckBox)(this.gvBPOItemDetail.Rows[gvBPOItemDetail.EditIndex].FindControl("chkItemIsActive"));
        }
    }

    protected void gvBPOItemDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int index = (e.RowIndex);

        if (index >= 0)
        {
            GridViewRow row = gvBPOItemDetail.Rows[e.RowIndex];
            if (row.RowType == DataControlRowType.DataRow)
            {
                Label lblitemID = (Label)this.gvBPOItemDetail.Rows[index].FindControl("lblitemID");
                TextBox txtitem = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtitem");
                TextBox txtDescription = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtDescription");
                TextBox txtUnitPrice = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice");
                TextBox txtQty = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtQty");
                TextBox txtDays = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("edittxtDays");
                CheckBox ItemIsActive = (CheckBox)this.gvBPOItemDetail.Rows[index].FindControl("chkItemIsActive");

                if (txtUnitPrice.Text == "" || txtDays.Text == "" || (txtQty.Text == "" || txtQty.Text == "0.00" || txtQty.Text == "0"))
                {
                    lblError.Text = "Quantity, Unit Price & Delivery Lead Time (Days) is required.";

                    if (Request.QueryString["OperationMode"] == "Edit")
                    {
                        showHideBPOItemFooter();
                    }

                    return;
                }

                ViewState["BPO_Detail_ID"] = this.gvBPOItemDetail.DataKeys[e.RowIndex].Values[0].ToString();
                DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];

                //if (dt.Rows.Count > 0)
                //{
                //    for (int i = 0; i < dt.Rows.Count; i++)
                //    {
                //        string dtItems = dt.Rows[i]["Item_ID"].ToString();
                //        if (dt.Rows[i]["Item_ID"].ToString() == lblitemID.Text.Trim())
                //        {
                //            lblError.Text = "Item already exist.";
                //            lblError.Focus();
                //            return;
                //        }
                //    }
                //}

                lblError.Text = string.Empty;

                DataRow[] dr = dt.Select("BPO_Detail_ID=" + ViewState["BPO_Detail_ID"]);

                if (txthdnMCID.Text != "" || txthdnMCID.Text != String.Empty)
                {
                    dr[0]["TAT_Days"] = txtDays.Text.Trim();
                    dr[0]["Description"] = HttpUtility.HtmlEncode(txtDescription.Text.Trim());
                    dr[0]["Quantity"] = txtQty.Text.Trim();
                    dr[0]["Unit_Price"] = txtUnitPrice.Text.Trim();
                    dr[0]["Total_Price"] = (Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim()));
                    dr[0]["Is_Active"] = ItemIsActive.Checked == false ? "No" : "Yes";
                    dt.AcceptChanges();

                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtBPOID.Text.Trim()))
                    {
                        dr[0]["TAT_Days"] = txtDays.Text.Trim();
                        dr[0]["Description"] = HttpUtility.HtmlEncode(txtDescription.Text.Trim());
                        dr[0]["Quantity"] = txtQty.Text.Trim();
                        dr[0]["Unit_Price"] = txtUnitPrice.Text.Trim();
                        dr[0]["Total_Price"] = (Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim()));
                        dr[0]["Is_Active"] = ItemIsActive.Checked == false ? "No" : "Yes";
                        dt.AcceptChanges();
                    }
                    else
                    {
                        dr[index]["TAT_Days"] = txtDays.Text.Trim();
                        dr[index]["Description"] = HttpUtility.HtmlEncode(txtDescription.Text.Trim());
                        dr[index]["Quantity"] = txtQty.Text.Trim();
                        dr[index]["Unit_Price"] = txtUnitPrice.Text.Trim();
                        dr[index]["Total_Price"] = (Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim()));
                        dr[index]["Is_Active"] = ItemIsActive.Checked == false ? "No" : "Yes";
                        dt.AcceptChanges();
                    }
                }

                lblCalculate.Text = Convert.ToString((Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim())));
                var PendingPrice = bltotalprice.Text == "" ? "0" : bltotalprice.Text;
                var PreviousTotal = hdnPreviousTotalVal.Value == "" ? "0" : hdnPreviousTotalVal.Value;
                var totalvalue = Convert.ToDecimal(PendingPrice) + Convert.ToDecimal(lblCalculate.Text) - Convert.ToDecimal(PreviousTotal);
                bltotalprice.Text = totalvalue.ToString();

                this.gvBPOItemDetail.ShowFooter = true;
                this.gvBPOItemDetail.EditIndex = -1;
                this.gvBPOItemDetail.DataSource = dt;
                this.gvBPOItemDetail.DataBind();

                if (chkbx_OneTime.Checked) // do not show when one time only
                {
                    gvBPOItemDetail.ShowFooter = false;
                    gvBPOItemDetail.FooterRow.Visible = false;
                }

                if (Request.QueryString["OperationMode"] == "Edit")
                {
                    //reshma
                    if (ddlPreparedBy.SelectedValue != User.Identity.Name)
                    {
                        showHideBPOItemFooter();

                    }
                    else
                    {
                        foreach (GridViewRow row1 in gvBPOItemDetail.Rows)
                        {
                            LinkButton lbbtnDel = (LinkButton)row1.FindControl("btnDel");
                            lbbtnDel.Visible = false;
                        }
                    }

                    //reshma
                }
            }
        }
    }

    protected void gvBPOItemDetail_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int index = e.NewEditIndex;
        DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];
        this.gvBPOItemDetail.ShowFooter = false;
        this.gvBPOItemDetail.EditIndex = e.NewEditIndex;
        LoadCatalogItemDetail(dt);
        var chk = (CheckBox)(this.gvBPOItemDetail.Rows[index].FindControl("chkItemIsActive"));
        var txtDescription = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtDescription"));
        var txtUnitPrice = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice"));
        var txtDays = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("edittxtDays"));
        var txtQty = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtQty"));
        hdnPreviousTotalVal.Value = (Convert.ToDouble(txtQty.Text.Trim()) * Convert.ToDouble(txtUnitPrice.Text.Trim())).ToString();
        if (Convert.ToBoolean(chk.Checked) == true)
        {
            txtDescription.Enabled = true;
            txtUnitPrice.Enabled = true;
            txtDays.Enabled = true;
            txtQty.Enabled = true;
        }
        else
        {
            //var txtDescription = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtDescription"));
            //var txtUnitPrice = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice"));
            //var edittxtDays = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtDays"));
            //var txtQty = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("txtQty"));
            txtDescription.Enabled = false;
            txtUnitPrice.Enabled = false;
            txtDays.Enabled = false;
            txtQty.Enabled = false;
        }
        //reshma
        if (Request.QueryString["OperationMode"] == "Edit")
        {
            //reshma
            if (ddlPreparedBy.SelectedValue != User.Identity.Name)
            {
                showHideBPOItemFooter();
            }
            else
            {
                foreach (GridViewRow row1 in gvBPOItemDetail.Rows)
                {
                    LinkButton lbbtnDel = (LinkButton)row1.FindControl("btnDel");
                    lbbtnDel.Visible = false;
                }
            }
            //reshma
        }
    }

    protected void gvBPOItemDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        this.gvBPOItemDetail.ShowFooter = true;
        this.gvBPOItemDetail.EditIndex = -1;
        this.gvBPOItemDetail.DataSource = ((DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"]);
        this.gvBPOItemDetail.DataBind();
        this.hdnPreviousTotalVal.Value = string.Empty;

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }
    }

    protected void chkbx_OneTime_CheckedChanged(object sender, EventArgs e)
    {
        if (chkbx_OneTime.Checked)
        {
            lblParentBPO.Visible = true;
            txtParentBPORef.Visible = true;
            lblReasonBPO.Visible = true;
            spnParentBPO.Visible = true;
            spanReasonBPO.Visible = true;
            txtReasonBPO.Visible = true;
            rfvtxtReasonPO.Enabled = true;
            rfvtxtReasonPO.Visible = true;
            rfvParentBPO.Enabled = true;
            rfvParentBPO.Visible = true;
            chkbx_Distributor.Checked = false;
            chkbx_Distributor.Visible = false;

            if (Session["UserType"].ToString() == "E")
            {
                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    rfvParentBPO.Enabled = true;
                    rfvParentBPO.Visible = true;
                    spnParentBPO.Visible = true;
                    lblParentBPO.Visible = true;
                    txtParentBPORef.Visible = true;
                }
            }
        }
        else
        {
            lblParentBPO.Visible = false;
            txtParentBPORef.Visible = false;
            lblReasonBPO.Visible = false;
            txtReasonBPO.Visible = false;
            spnParentBPO.Visible = false;
            spanReasonBPO.Visible = false;
            rfvtxtReasonPO.Enabled = false;
            rfvtxtReasonPO.Visible = false;
            rfvParentBPO.Enabled = false;
            rfvParentBPO.Visible = false;

            int Supplier_ID = ddlSupplier.SelectedValue == "" ? 0 : Convert.ToInt32(ddlSupplier.SelectedValue);
            Result rstSupplierDetails = CBO.GetSupplierDetails(Supplier_ID);

            if (rstSupplierDetails.ResultSet.Tables[3].Rows.Count > 0 && Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
            {
                chkbx_Distributor.Visible = true;
            }

            if (Session["UserType"].ToString() == "E")
            {
                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    rfvParentBPO.Enabled = false;
                    rfvParentBPO.Visible = false;
                    spnParentBPO.Visible = false;
                    lblParentBPO.Visible = true;
                    txtParentBPORef.Visible = true;
                }
            }
        }
    }

    protected void ddlSupplier_SelectedIndexChanged(object sender, EventArgs e)
    {
        int Supplier_ID = ddlSupplier.SelectedValue == "" ? 0 : Convert.ToInt32(ddlSupplier.SelectedValue);
        Result rstSupplierDetails = CBO.GetSupplierDetails(Supplier_ID);
        if ((bool)rstSupplierDetails.IsSuccessful)
        {
            lblSupplierDetails.Text = rstSupplierDetails.ResultSet.Tables[0].Rows[0]["Contact_Person"].ToString() + "<br>" + rstSupplierDetails.ResultSet.Tables[1].Rows[0]["Contact_Number"].ToString() + "<br>" + rstSupplierDetails.ResultSet.Tables[2].Rows[0]["Email"].ToString();
            if (rstSupplierDetails.ResultSet.Tables[3].Rows.Count > 0 && Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
            {
                chkbx_Distributor.Visible = true;
            }
            else
            {
                chkbx_Distributor.Visible = false;
                chkbx_Distributor.Checked = false;
            }
        }
    }

    protected void gvSpecialTerms_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            lblError.Text = string.Empty;
            TextBox txtFooterPayment_Term = (TextBox)this.gvSpecialTerms.FooterRow.FindControl("txtPayment_Term");

            if (((txtFooterPayment_Term.Text == string.Empty) || (txtFooterPayment_Term.Text == "")))
            {
                lblError.Text = "Special Terms and Conditions are required.";
                return;
            }
            else
            {
                DataTable dt = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")];
                if ((this.gvSpecialTerms.Rows[0].Visible == false))
                {
                    dt.Rows.Clear();
                }

                DataRow dr = dt.NewRow();
                dr["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
                dr["Special_Payment_Terms"] = txtFooterPayment_Term.Text;
                dr["Checked"] = true;
                dr["tEnabled"] = false;
                txtPaymentTerm.Text = (txtPaymentTerm.Text + (txtFooterPayment_Term.Text + ","));
                dt.Rows.Add(dr);
                dt.AcceptChanges();
                ViewState["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = dt;
                this.gvSpecialTerms.DataSource = dt;
                this.gvSpecialTerms.ShowFooter = false;
                this.gvSpecialTerms.DataBind();
                lblError.Text = string.Empty;
            }
        }
    }

    protected void txtitem_TextChanged(object sender, EventArgs e)
    {
        string[] splitChar = new string[1];
        splitChar[0] = " --- ";

        TextBox txtDescription = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtDescription");
        TextBox txtitem = (TextBox)this.gvBPOItemDetail.FooterRow.FindControl("txtitem");
        HiddenField hdnitemCode = (HiddenField)this.gvBPOItemDetail.FooterRow.FindControl("hdnitemCode");
        Label lblitemID = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblitemID");
        Label lblUoM = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblUoM");
        Label lblExpenseType = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblExpenseType");
        Label lblStockItem = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblStockItem");
        Label lblIsPerishable = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblIsPerishable");
        Label lblIsSerialized = (Label)this.gvBPOItemDetail.FooterRow.FindControl("lblIsSerialized");

        DataTable dt = null;
        DataView dv = null;
        dt = ((DataTable)(HttpContext.Current.Session["Item_Detail"]));
        dv = dt.Copy().DefaultView;
        dv.RowFilter = ("Item_ID like \'%" + (hdnitemCode.Value + "%\' "));
        var temp = dv[0]["Item_Name"].ToString();

        string[] item = temp.Split(splitChar, System.StringSplitOptions.None);

        lblitemID.Text = item[0];
        txtitem.Text = item[1];
        lblUoM.Text = item[2];
        txtDescription.Text = item[3];
        lblExpenseType.Text = item[4];
        lblStockItem.Text = item[5];
        lblIsPerishable.Text = item[6];
        lblIsSerialized.Text = item[7];

        //if (Request.QueryString["OperationMode"] == "Edit")
        //{
        //    showHideBPOItemFooter();
        //}

    }

    protected void btnSupplierApproved_Click(object sender, EventArgs e)
    {
        Button button = sender as Button;

        if (button.Text == "Approve")
        {
            Result SupplierApprovalCheck = CBO.SupplierApprovalCheck(Convert.ToInt32(ViewState["QueryString"]));
            if (SupplierApprovalCheck.ResultSet.Tables[0].Rows[0][0].ToString() == "1")
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                return;
            }
            //if (txtVersion.Text != "0" && txtVersion.Text.Trim() != string.Empty)
            //{
            //    Result rstVersionApproval = CBO.SupplierApprovalRevision(Convert.ToInt32(ViewState["QueryString"]));

            //    if ((bool)rstVersionApproval.IsSuccessful)
            //    {
            //        txtSendTo.Text = ddlPreparedBy.SelectedValue;
            //        RoutingReason = 25;
            //        PendingActionEmail = "Master Catalogue Accepted";
            //        Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(ViewState["QueryString"]), FormID, Activity_Type_ID, Convert.ToInt32(ddlSupplier.SelectedValue), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
            //        if (chkbx_Distributor.Checked)
            //        {
            //            sendMail(txtBPOID.Text, DistributorAllowance, true);
            //        }
            //        else
            //        {
            //            sendMail(txtBPOID.Text, AcceptedFromSupplier, true);
            //        }

            //        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been approved.\'); window.location.href=\'../../default4.aspx\'"))), true);
            //    }
            //}
            //else
            //{
            Result rstSupplierApproval = CBO.SupplierApproval(Convert.ToInt32(ViewState["QueryString"]));
            if ((bool)rstSupplierApproval.IsSuccessful)
            {
                txtSendTo.Text = ddlPreparedBy.SelectedValue;
                RoutingReason = 25;
                PendingActionEmail = "Master Catalogue Accepted";
                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(ViewState["QueryString"]), FormID, Activity_Type_ID, Convert.ToInt32(ddlSupplier.SelectedValue), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                if (chkbx_Distributor.Checked)
                {
                    sendMail(txtBPOID.Text, DistributorAllowance, true);
                }
                else
                {
                    sendMail(txtBPOID.Text, AcceptedFromSupplier, true);
                }

                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been approved.\'); window.location.href=\'../../default4.aspx\'"))), true);
            }
            //}

        }
        else if (button.Text == "Disapprove")
        {
            if (string.IsNullOrWhiteSpace(txtSendingReasonEdit.Text.Trim()))
            {
                spnComments.Visible = true;
                lblCommentsError.Visible = true;
                btnSupplierDisapproved.Visible = true;
                return;
            }

            lblCommentsError.Visible = false;
            spnComments.Visible = false;

            Result rst = this.CBO.UpdateSupplierStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, txtSendingReasonEdit.Text, Session["UserType"].ToString());
            if ((bool)rst.IsSuccessful)
            {
                txtSendTo.Text = ddlPreparedBy.SelectedValue;
                RoutingReason = 26;
                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(ViewState["QueryString"]), FormID, Activity_Type_ID, Convert.ToInt32(PreparedByEmployeeID), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                sendMail(txtBPOID.Text, DisapprovedFromSupplier, true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been cancelled." + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            }
        }
        else if (button.Text == "Send Back To Initiator")
        {
            Result rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
            if ((bool)rst.IsSuccessful)
            {
                txtSendTo.Text = ddlPreparedBy.SelectedValue;
                RoutingReason = 10;
                //Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(ViewState["QueryString"]), FormID, Activity_Type_ID, Convert.ToInt32(PreparedByEmployeeID), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                sendMail(txtBPOID.Text, SentbackfromSupplier, true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            }
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtBPOID.Text.Trim()))
        {
            if (string.IsNullOrWhiteSpace(txtSendingReasonEdit.Text.Trim()))
            {
                spnComments.Visible = true;
                lblCommentsError.Visible = true;
                return;
            }

            lblCommentsError.Visible = false;
            spnComments.Visible = false;

            Result rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
            if ((bool)rst.IsSuccessful)
            {
                RemoveSessions();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))), true);
            }
        }
        else
        {
            Response.Redirect("../../default4.aspx");
        }
    }

    protected void chkPaymentDetail_CheckedChanged(object sender, EventArgs e)
    {
        GridViewRow Row = ((GridViewRow)(((Control)(sender)).Parent.Parent));
        string requestid = gvSpecialTerms.DataKeys[Row.RowIndex].Value.ToString();
        TextBox PaymentDesc = (TextBox)gvSpecialTerms.Rows[Row.RowIndex].FindControl("txtPayment_Term");
        CheckBox chkPaymentTerm = (CheckBox)gvSpecialTerms.Rows[Row.RowIndex].FindControl("chkPaymentDetail");

        if ((chkPaymentTerm.Checked == true))
        {
            txtPaymentTerm.Text = (txtPaymentTerm.Text + (PaymentDesc.Text + ","));
            PaymentDesc.Enabled = false;
        }
        else
        {
            string RemovePayment = txtPaymentTerm.Text.Replace(PaymentDesc.Text, "");
            txtPaymentTerm.Text = RemovePayment;
            PaymentDesc.Enabled = true;
        }

        DataTable dt = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")];
        if ((this.gvSpecialTerms.Rows[0].Visible == false))
        {
            dt.Rows.Clear();
        }

        DataRow dr = dt.NewRow();
        dt.Rows[Row.RowIndex]["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
        dt.Rows[Row.RowIndex]["Checked"] = chkPaymentTerm.Checked;
        dt.Rows[Row.RowIndex]["tEnabled"] = false;
        dt.AcceptChanges();
        ViewState["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
        Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = dt;
    }

    protected void btnRevision_Click(object sender, EventArgs e)
    {
        try
        {
            Button button = sender as Button;
            if (button.Text.Trim() == "Revise Master Catalogue")
            {
                if (((txtPaymentTerm.Text == ",,") || (txtPaymentTerm.Text == "")))
                {
                    lblError.Text = "Please select payment terms before save.";
                    return;
                }

                DataTable dtItemDetails = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

                foreach (GridViewRow fdr in gvBPOItemDetail.Rows)
                {
                    TextBox txtQty = ((TextBox)(fdr.FindControl("txtQty")));
                    TextBox txtUnitPrice = ((TextBox)(fdr.FindControl("txtUnitPrice")));
                    TextBox txtDays = ((TextBox)(fdr.FindControl("txtDays")));
                    if ((txtDays.Text == string.Empty || txtDays.Text == "0.00") || (txtUnitPrice.Text == "0.00" || txtUnitPrice.Text == string.Empty) || (txtQty.Text == "0.00" || txtQty.Text == string.Empty))
                    {
                        lblError.Text = "Please enter Quantity, Unit Price & Delivery Lead Time (Days) is required.";
                        return;
                    }
                }

                DataTable dtPaymentTerms;
                foreach (GridViewRow gvr in gvSpecialTerms.Rows)
                {
                    Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = CreateBPOTermsConditionsTable();
                    TextBox txtPayment_Term = ((TextBox)(gvr.FindControl("txtPayment_Term")));
                    var txt = txtPayment_Term.Text;
                    if (txtPayment_Term.Text != string.Empty || txtPayment_Term.Text != null)
                    {
                        dtPaymentTerms = (DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);
                        DataRow dr = dtPaymentTerms.NewRow();

                        dr["BPO_Special_Terms_Detail_ID"] = Convert.ToInt32(ViewState["BPO_Special_Terms_Detail_ID"]) + 1;
                        dr["Special_Payment_Terms"] = txtPayment_Term.Text;
                        dr["Checked"] = true;
                        dr["tEnabled"] = false;
                        dtPaymentTerms.Rows.Add(dr);
                        dtPaymentTerms.AcceptChanges();

                        txtPaymentTerm.Text = (txtPaymentTerm.Text + (txtPayment_Term.Text + ","));

                        Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = dtPaymentTerms;
                    }
                }

                if (((dtItemDetails).Rows[0]["Item_ID"].ToString() == null) || string.IsNullOrEmpty((dtItemDetails).Rows[0]["Item_ID"].ToString()))
                {
                    lblError.Text = "Please add an item to continue.";
                    return;
                }

                if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString())))
                {
                    lblError.Text = "Please add special terms & conditions to continue.";
                    return;
                }

                if (chkbx_OneTime.Checked)
                {
                    rfvtxtReasonPO.Enabled = true;
                    rfvParentBPO.Enabled = true;
                }
                else
                {
                    rfvtxtReasonPO.Enabled = false;
                    rfvParentBPO.Enabled = false;
                }

                Page.Validate("FinalSave");
                if (Page.IsValid == true)
                {
                    PopulateBusinessObject(CBO);

                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime RFQDate = DateTime.ParseExact(this.txtRfqDate.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime nowdate = DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy"), "dd/MM/yyyy", null);


                    if (EffectiveDate > ValidityTextBox)
                    {
                        lblError.Text = "Effective date must be greater than Expiry date.";
                        return;
                    }


                    Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                    int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                    int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);



                    //reshma
                    int CostAvoidance = txtCAvoidance.Text == "" ? 0 : Convert.ToInt32(txtCAvoidance.Text);
                    int CostReduction = txtCReduction.Text == "" ? 0 : Convert.ToInt32(txtCReduction.Text);
                    //reshma


                    CBO.BPO_ID = Convert.ToInt32(ViewState["QueryString"]);
                    CBO.Effective_Date = EffectiveDate;
                    CBO.Validity_Date = ValidityTextBox;
                    CBO.RFQ_Date = RFQDate;
                    CBO.RFQType_ID = Convert.ToInt64(ddlRFQType.SelectedValue);
                    CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.AddMoreSelectedBranches = txtAddMoreBranches.Text.Trim();
                    CBO.RFQ_No = this.txtQuotationID.Text.Trim();
                    CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                    CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                    CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                    CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                    CBO.BPO_One_Time = chkbx_OneTime.Checked;
                    CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                    CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                    CBO.Parent_BPO_Ref = txtParentBPORef.Text.Trim();
                    CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                    CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                    CBO.Subject = txtSubject.Text.Trim();
                    CBO.Modified_By = User.Identity.Name;
                    CBO.Is_Active = this.chkIsActive.Checked;
                    CBO.Is_Date_Revision = rdbDateRevision.Checked;
                    CBO.Is_Final_Saved = true;
                    CBO.Is_Draft_Saved = false;

                    CBO.Approved1_By_Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                    CBO.Approved2_By_Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                    CBO.Approved3_By_Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                    CBO.Approved4_By_Date = string.IsNullOrEmpty(txtApproved4Date.Text) ? (DateTime?)null : GetMDYDate(txtApproved4Date.Text);


                    //reshma
                    CBO.Cost_Avoidance = CostAvoidance;
                    CBO.Cost_Reduction = CostReduction;
                    //reshma
                    Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false, rdbDateRevision.Checked);

                    if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                    {
                        Activity_Type_ID = 1;
                        RoutingReason = 1;
                        Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Master Catalogue cannot be generated.";
                        return;
                    }

                    Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityTextBox, txtAddMoreBranches.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
                    if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                    {
                        lblError.Text = "The Master Catalogue is already available with the following details " + CheckCatalogue.ResultSet.Tables[0].Rows[0][0].ToString() + " with in the selected property.";
                        return;
                    }

                    Result rst3 = CBO.GetBPOTransactionID(CBO.BPO_ID, "MC");
                    string strTransactionID;
                    if (Convert.ToBoolean(rst3.IsSuccessful))
                    {
                        strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                        string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                        object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                        path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                        string line = ViewState["FileName"].ToString();
                        List<string> arr = new List<string>();
                        int i = 0;
                        foreach (var ExistingFileName in line.Split(','))
                        {
                            if ((ExistingFileName != ""))
                            {
                                string NewfileName = string.Concat(ExistingFileName);
                                FileInfo TheFile = new FileInfo((path + ("\\" + ExistingFileName)));
                                if (TheFile.Exists)
                                {
                                    File.Move((path + ("\\" + ExistingFileName)), (path + ("\\" + NewfileName)));
                                }
                                i = (i + 1);
                            }
                        }
                    }

                    DataTable dtRemoveGrandTotal = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

                    dtRemoveGrandTotal.Columns.Remove("GrandTotal");
                    dtRemoveGrandTotal.Columns.Remove("Flag");
                    dtRemoveGrandTotal.Columns.Remove("ItemsCount");

                    Result rstUpdateVersion = CBO.UpdateRecordVersion(dtRemoveGrandTotal, (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                    if ((bool)rstUpdateVersion.IsSuccessful)
                    {
                        RemoveSessions();

                        Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdateVersion.Identity), FormID, Activity_Type_ID, Sent_To, rdbDateRevision.Checked == true ? "Date Revision: " + txtSendingReasonEdit.Text : "Full Revision: " + txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been revised successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))))), true);

                        ClearFileds();
                    }
                }
            }
            else if (button.Text == "Cancel Master Catalogue")
            {
                if (string.IsNullOrWhiteSpace(txtSendingReasonEdit.Text.Trim()))
                {
                    spnComments.Visible = true;
                    lblCommentsError.Visible = true;
                    btnCancelBPO.Visible = true;
                    return;
                }

                lblCommentsError.Visible = false;
                spnComments.Visible = false;

                Result rstCancelBPO = CBO.UpdateCancelBPO(txtBPOID.Text.Trim(), txtSendingReasonEdit.Text.Trim());
                if ((bool)rstCancelBPO.IsSuccessful)
                {
                    txtSendTo.Text = ddlPreparedBy.SelectedValue;

                    //Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(ViewState["QueryString"]), FormID, Activity_Type_ID, Convert.ToInt32(PreparedByEmployeeID), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                    sendMail(txtBPOID.Text, DisapprovedFromInitiator, true);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been cancelled." + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
                }
            }

        }
        catch (Exception ex)
        {
            throw;
        }
    }

    protected void btnTemplateDownload_Click(object sender, EventArgs e)
    {
        if (ddlOverGroupCategory.SelectedValue == string.Empty)
        {
            lblError.Text = "Over Group category is required.";
            return;
        }

        Result rst = CBO.GetBPOTemplateData(Convert.ToInt32(ddlOverGroupCategory.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                lblError.Text = string.Empty;
                ddlOverGroupCategory.Enabled = false;
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "MasterCatalogueTemplate " + ddlOverGroupCategory.SelectedItem.Text + ".xls");
            }
        }
    }

    protected void btnBulkUploadItems_Click(object sender, EventArgs e)
    {
        try
        {
            if (!fupBulkUpload.HasFile)
            {
                lblError.Text = "Please select file to upload.";
                return;
            }

            if (ddlOverGroupCategory.SelectedValue == string.Empty)
            {
                lblError.Text = "Over Group category is required.";
                return;
            }

            if (System.IO.Path.GetExtension(fupBulkUpload.FileName).ToLower() != ".xlsx")
            {
                lblError.Text = "Please select .xlsx extension file.";
                return;
            }

            lblError.Text = string.Empty;
            string path = ConfigurationManager.AppSettings["BulkUploadAttachPath"].ToString();
            string filePath = fupBulkUpload.PostedFile.FileName.ToString();

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string SaveLocation = (path + ("//" + filePath));

            fupBulkUpload.PostedFile.SaveAs(path + filePath);

            //Open the Excel file using ClosedXML.
            using (XLWorkbook workBook = new XLWorkbook(path + filePath))
            {
                //Read the first Sheet from Excel file.
                IXLWorksheet workSheet = workBook.Worksheet(1);

                //Create a new DataTable.
                DataTable dt = new DataTable();

                //Loop through the Worksheet rows.
                bool firstRow = true;

                foreach (IXLRow row in workSheet.Rows())
                {
                    //Use the first row to add columns to DataTable.
                    if (firstRow)
                    {
                        foreach (IXLCell cell in row.Cells())
                        {
                            dt.Columns.Add(cell.Value.ToString());
                        }
                        firstRow = false;
                    }
                    else
                    {
                        //Add rows to DataTable.
                        dt.Rows.Add();
                        int i = 0;

                        foreach (IXLCell cell in row.Cells())
                        {
                            dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
                            i++;
                        }
                    }

                    dt = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

                    if (dt == null || dt.Rows.Count == 0)
                    {
                        Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                        LoadItemDetailGrid(Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] as DataTable);
                    }
                    else
                    {
                        Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = dt;
                        gvBPOItemDetail.DataSource = dt;
                        gvBPOItemDetail.DataBind();
                    }

                }

                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow dr = dt.Rows[i];
                    if (dr["Total_Price"].ToString() != "0.00" || dr["Total_Price"].ToString() != "0" || dr["Total_Price"].ToString() != string.Empty)
                        dr["Total_Price"] = "0.00";
                    bltotalprice.Text = "0.00";
                }
                dt.AcceptChanges();
            }

            DataTable dtItemDetails = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

            for (int dtCount = 0; dtCount < dtItemDetails.Rows.Count; dtCount++)
            {
                if ((dtItemDetails.Rows[dtCount][2].ToString() == "0" || dtItemDetails.Rows[dtCount][2].ToString() == string.Empty))
                {
                    dtItemDetails.Rows.RemoveAt(dtCount);
                }
            }

            for (int dtCount = 0; dtCount < dtItemDetails.Rows.Count; dtCount++)
            {

                if ((dtItemDetails.Rows[dtCount][0].ToString() != "0" || dtItemDetails.Rows[dtCount][0].ToString() != string.Empty))
                {
                    int n;
                    bool isNumeric = int.TryParse(dtItemDetails.Rows[dtCount][0].ToString(), out n);

                    if (isNumeric == false)
                    {
                        lblError.Text = "S.No. is not defined in proper format " + dtItemDetails.Rows[dtCount][3].ToString() + ".";
                        Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                        LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                        return;
                    }
                }

                if ((dtItemDetails.Rows[dtCount][10].ToString() == "0" || dtItemDetails.Rows[dtCount][10].ToString() == string.Empty))
                {
                    lblError.Text = "Quantity should be greater then zero or not defined on article " + dtItemDetails.Rows[dtCount][3].ToString() + ".";
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                    return;
                }

                if ((dtItemDetails.Rows[dtCount][11].ToString() == "0" || dtItemDetails.Rows[dtCount][11].ToString() == string.Empty))
                {
                    lblError.Text = "Unit Price should be greater then zero or not defined on article " + dtItemDetails.Rows[dtCount][3].ToString() + ".";
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                    return;
                }

                if ((dtItemDetails.Rows[dtCount][12].ToString() == "0" || dtItemDetails.Rows[dtCount][12].ToString() == string.Empty))
                {
                    lblError.Text = "Total Price should be greater then zero or not defined on article " + dtItemDetails.Rows[dtCount][3].ToString() + ".";
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                    return;
                }

                if ((dtItemDetails.Rows[dtCount][13].ToString() == "0" || dtItemDetails.Rows[dtCount][13].ToString() == string.Empty))
                {
                    lblError.Text = "TAT Days should be greater then zero or not defined on article " + dtItemDetails.Rows[dtCount][3].ToString() + ".";
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                    return;
                }

                if (((dtItemDetails.Rows[dtCount][10].ToString() == "0" || dtItemDetails.Rows[dtCount][10].ToString() == string.Empty) || (dtItemDetails.Rows[dtCount][11].ToString() == "0" || dtItemDetails.Rows[dtCount][11].ToString() == string.Empty) || (dtItemDetails.Rows[dtCount][13].ToString() == "0" || dtItemDetails.Rows[dtCount][13].ToString() == string.Empty)))
                {
                    dtItemDetails.Rows.RemoveAt(dtCount);
                }
            }

            for (int dtCount = 0; dtCount < dtItemDetails.Rows.Count; dtCount++)
            {
                if ((dtItemDetails.Rows[dtCount][10].ToString() != "0" && dtItemDetails.Rows[dtCount][11].ToString() != "0" && dtItemDetails.Rows[dtCount][13].ToString() != "0") && (dtItemDetails.Rows[dtCount][10].ToString() != string.Empty && dtItemDetails.Rows[dtCount][11].ToString() != string.Empty && dtItemDetails.Rows[dtCount][13].ToString() != string.Empty))
                {
                    dtItemDetails.Rows[dtCount][12] = Convert.ToDecimal(dtItemDetails.Rows[dtCount][10]) * Convert.ToDecimal(dtItemDetails.Rows[dtCount][11]);

                    lblCalculate.Text = (Convert.ToDecimal(dtItemDetails.Rows[dtCount][10]) * Convert.ToDecimal(dtItemDetails.Rows[dtCount][11])).ToString();
                    var PendingPrice = bltotalprice.Text == "" ? "0" : bltotalprice.Text;
                    var totalvalue = Convert.ToDecimal(PendingPrice) + Convert.ToDecimal(lblCalculate.Text);
                    bltotalprice.Text = totalvalue.ToString();
                    var Count = dtCount + 1;
                    lbtCountofItems.Text = Count.ToString();
                }

                if (dtItemDetails.Rows[dtCount][10].ToString().Trim() != "0" && dtItemDetails.Rows[dtCount][10].ToString().Trim() != string.Empty)
                {
                    if (!Convert.ToString(ViewState["ITEMID"].ToString().Trim()).Trim().Contains(Convert.ToString(dtItemDetails.Rows[dtCount][2]).Trim()))
                    {
                        ViewState["ITEMID"] = (ViewState["ITEMID"] + string.Concat(",", dtItemDetails.Rows[dtCount][2]));
                    }
                }
            }

            for (int i = dtItemDetails.Rows.Count - 1; i >= 0; i--)
            {
                DataRow dr = dtItemDetails.Rows[i];
                if (dr["Item_ID"].ToString() == string.Empty)
                {
                    dr.Delete();
                }

                if (string.IsNullOrEmpty(txtBPOID.Text.Trim()))
                {
                    if (Convert.ToString(ViewState["ITEMID"].ToString().Trim()).Trim().Contains(Convert.ToString(dtItemDetails.Rows[i][2]).Trim()))
                    {
                        if ((dtItemDetails.Rows[i][15] == "CU"))
                        {
                            bltotalprice.Text = Convert.ToString(Convert.ToDouble(bltotalprice.Text) - Convert.ToDouble(Convert.ToString(dtItemDetails.Rows[i][12])));
                            dtItemDetails.Rows.RemoveAt(i);
                            dtItemDetails.AcceptChanges();
                        }
                        else
                        {
                            dtItemDetails.Rows[i][15] = "CU";
                        }
                    }

                }


            }

            if (!string.IsNullOrEmpty(txtBPOID.Text.Trim()))
            {
                for (int dtCount = 0; dtCount < dtItemDetails.Rows.Count; dtCount++)
                {
                    if (!string.IsNullOrEmpty(txtBPOID.Text.Trim()))
                    {
                        var duplicates = dtItemDetails.AsEnumerable().GroupBy(r => r[1]).Where(gr => gr.Count() > 1).ToList();

                        if (Convert.ToString(ViewState["ITEMID"].ToString().Trim()).Trim().Contains(Convert.ToString(dtItemDetails.Rows[dtCount][2]).Trim()))
                        {
                            if (!(Convert.ToString(dtItemDetails.Rows[dtCount][16]).Trim() == "UP"))
                            {
                                dtItemDetails.Rows[dtCount][16] = "CU";
                                //dtItemDetails.Rows[dtCount][16] = "UP";
                            }
                            //else
                            //{
                            //    dtItemDetails.Rows[dtCount][16] = "CU";
                            //}
                        }
                    }
                }
            }

            dtItemDetails.AcceptChanges();

            if (dtItemDetails == null || dtItemDetails.Rows.Count == 0)
            {
                Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
            }
            else
            {
                Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = dtItemDetails;
                gvBPOItemDetail.DataSource = dtItemDetails;
                gvBPOItemDetail.DataBind();
            }

            DataTable DetailTable = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];
            //DetailTable.Columns.Remove("Flag");

            Result CheckItemsStoreValidation = CBO.GetBulkUploadStoreValidations(Convert.ToInt32(ddlOverGroupCategory.SelectedValue), DetailTable);
            if ((bool)CheckItemsStoreValidation.IsSuccessful)
            {
                if (!string.IsNullOrWhiteSpace(CheckItemsStoreValidation.ResultSet.Tables[0].Rows[0][0].ToString()))
                {
                    lblError.Text = "" + CheckItemsStoreValidation.ResultSet.Tables[0].Rows[0]["Item_Details"] + " articles are selected in template does not belongs to the selected Over Group Category.";
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
                    LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
                    bltotalprice.Text = "0.00";
                    return;
                }
            }

            ddlOverGroupCategory.Enabled = false;
            chkbx_OneTime.Enabled = false;
            lblError.Text = string.Empty;
            //Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = dt;
            //gvBPOItemDetail.DataSource = dt;
            //gvBPOItemDetail.DataBind();
            //xlWorkbook.Close();
            System.IO.File.Delete(path + filePath);
        }
        catch (Exception)
        {
            this.lblError.Text = "Uploaded file having some errors. Please check.";
            Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = CreateBPOItemDetailGrid();
            LoadItemDetailGrid(Session["BPOItemDetailGrid"] as DataTable);
        }
    }

    protected void txtParentBPORef_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(hdnParentBPORef.Value))
        {
            List<string> values = new List<string>();
            Result rstParentBPO = CBO.GetBPOSourceRefData(hdnParentBPORef.Value, Convert.ToInt32(AppUtility.GetEmployeeBranchID));

            chkbx_Distributor.Checked = Convert.ToBoolean(rstParentBPO.ResultSet.Tables[1].Rows[0]["Is_Distributor_Allowed"]);

            //if (chkbx_Distributor.Checked && Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
            //{
            //    chkbx_OneTime.Checked = false;
            //    spnParentBPO.Visible = false;
            //    spanReasonBPO.Visible = false;
            //    txtReasonBPO.Text = string.Empty;
            //    lblReasonBPO.Visible = false;
            //    txtReasonBPO.Visible = false;
            //}
            //else if (chkbx_Distributor.Checked && Convert.ToInt32(AppUtility.GetEmployeeBranchID) == 1)
            //{
            //    chkbx_OneTime.Checked = false;
            //    spnParentBPO.Visible = false;
            //    spanReasonBPO.Visible = false;
            //    txtReasonBPO.Text = string.Empty;
            //    lblReasonBPO.Visible = false;
            //    txtReasonBPO.Visible = false;
            //    txtParentBPORef.Visible = false;
            //    txtParentBPORef.Text = string.Empty;
            //    lblParentBPO.Visible = false;
            //}

            if (rstParentBPO.ResultSet.Tables[5].Rows[0]["Competitive_Bidding_ID"].ToString() == "6")
            {
                ddlCompetitiveBidding.SelectedIndex = 0;
            }
            else
            {
                ddlCompetitiveBidding.SelectedValue = rstParentBPO.ResultSet.Tables[5].Rows[0]["Competitive_Bidding_ID"].ToString();
            }

            if (rstParentBPO.ResultSet.Tables[5].Rows[0]["Delivery_Terms_ID"].ToString() == "13")
            {
                ddlDeliveryTerms.SelectedIndex = 0;
            }
            else
            {
                ddlDeliveryTerms.SelectedValue = rstParentBPO.ResultSet.Tables[5].Rows[0]["Delivery_Terms_ID"].ToString();
            }

            ddlPaymentTerms.SelectedValue = rstParentBPO.ResultSet.Tables[5].Rows[0]["CreditTermID"].ToString();

            if (Convert.ToString(rstParentBPO.ResultSet.Tables[5].Rows[0]["RFQType_ID"]) == "3")
            {
                ddlRFQType.SelectedIndex = 0;
            }
            else
            {
                ddlRFQType.SelectedValue = Convert.ToString(rstParentBPO.ResultSet.Tables[5].Rows[0]["RFQType_ID"]);
            }

            txtDeliveryTerms.Text = rstParentBPO.ResultSet.Tables[5].Rows[0]["Delivery_Terms_Description"].ToString();
            txtPaymentTerms.Text = rstParentBPO.ResultSet.Tables[5].Rows[0]["Payment_Terms_Description"].ToString();
            txtExpiryAlert.Text = rstParentBPO.ResultSet.Tables[5].Rows[0]["Expiry_Alert"].ToString();
            txtQuotationID.Text = rstParentBPO.ResultSet.Tables[5].Rows[0]["RFQ_No"].ToString();

            if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.HHL)))
            {
                EffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", rstParentBPO.ResultSet.Tables[5].Rows[0]["Effective_Date"]);
            }
            else
            {
                EffectiveDate.Text = string.Empty;
            }

            ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rstParentBPO.ResultSet.Tables[5].Rows[0]["Validity_Date"]);
            txtRfqDate.Text = string.Format("{0:dd/MM/yyyy}", rstParentBPO.ResultSet.Tables[5].Rows[0]["RFQ_Date"]);
            bltotalprice.Text = rstParentBPO.ResultSet.Tables[0].Rows[0]["GrandTotal"].ToString();

            for (int i = 0; i < rstParentBPO.ResultSet.Tables[7].Rows.Count; i++)
            {
                if (Convert.ToBoolean(rstParentBPO.ResultSet.Tables[7].Rows[i][4]) == true && Convert.ToString(rstParentBPO.ResultSet.Tables[7].Rows[i][2]) == "Yes")
                {
                    cblBranch.Items[i].Selected = true;
                    var BranchName = rstParentBPO.ResultSet.Tables[7].Rows[i][3].ToString();
                    values.Add(BranchName.ToString());
                }
                else
                {
                    cblBranch.Items[i].Selected = false;
                }
            }

            txtBranch.Text = String.Join(",", values.ToArray());

            if (chkbx_Distributor.Checked && chkbx_OneTime.Checked == false)
            {
                //chkbx_Distributor.Visible = true;
                //chkbx_Distributor.Enabled = false;
                if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
                {
                    EffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", rstParentBPO.ResultSet.Tables[5].Rows[0]["Effective_Date"]);
                }
                ddlSupplier.DataSource = rstParentBPO.ResultSet.Tables[4];
                ddlSupplier.DataValueField = "Distributor_ID";
                ddlSupplier.DataTextField = "Supplier_Name";
                ddlSupplier.DataBind();
                ddlSupplier.Items.Insert(0, new ListItem("--Select--", ""));

                lblSupplierDetails.Text = string.Empty;

                gvBPOItemDetail.DataSource = rstParentBPO.ResultSet.Tables[0];
                gvBPOItemDetail.DataBind();
                gvBPOItemDetail.Columns[1].Visible = false;
                gvBPOItemDetail.Columns[0].Visible = false;

                Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = rstParentBPO.ResultSet.Tables[0];

                gvSpecialTerms.DataSource = rstParentBPO.ResultSet.Tables[6];
                gvSpecialTerms.DataBind();

                txtPaymentTerm.Text = (txtPaymentTerm.Text + string.Concat(",", rstParentBPO.ResultSet.Tables[6].Rows[0]["Special_Payment_Terms"].ToString()));

                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = rstParentBPO.ResultSet.Tables[6];
                gvSpecialTerms.ShowFooter = false;

                if (Convert.ToInt32(AppUtility.GetEmployeeBranchID) != 1)
                {
                    ddlCompetitiveBidding.Enabled = false;
                    ddlDeliveryTerms.Enabled = false;
                    ddlPaymentTerms.Enabled = false;
                    ddlRFQType.Enabled = false;
                    txtDeliveryTerms.Enabled = false;
                    txtPaymentTerms.Enabled = false;
                    txtExpiryAlert.Enabled = false;
                    txtQuotationID.Enabled = false;
                    EffectiveDate.Enabled = false;
                    ValidityTextBox.Enabled = false;
                    imgEffectiveDate.Visible = false;
                    imgValidityDate.Visible = false;
                    imgRfqDate.Visible = false;
                }

            }
            else
            {
                gvBPOItemDetail.DataSource = rstParentBPO.ResultSet.Tables[0];
                gvBPOItemDetail.DataBind();

                if (chkbx_OneTime.Checked)
                {
                    gvBPOItemDetail.Columns[1].Visible = true;
                }
                else
                {
                    gvBPOItemDetail.Columns[1].Visible = false;
                    gvBPOItemDetail.Columns[0].Visible = false;
                }

                if (Convert.ToInt32(AppUtility.SelectedCompanyID).Equals(Convert.ToInt32(Companies.PSL)))
                {
                    //MC Back Date Work (By Zuhair 31-8-2023)
                    CalendarExtender1.StartDate = DateTime.Now;
                }

                txtBranch.Enabled = false;

                Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = rstParentBPO.ResultSet.Tables[0];

                if (rstParentBPO.ResultSet.Tables[3].Rows[0][0].ToString() == (ddlSupplier.SelectedValue.ToString()))
                {
                    ddlSupplier.DataSource = rstParentBPO.ResultSet.Tables[2];
                    ddlSupplier.DataValueField = "Supplier_ID";
                    ddlSupplier.DataTextField = "Supplier_Name";
                    ddlSupplier.DataBind();
                    ddlSupplier.Items.Insert(0, new ListItem("--Select--", ""));

                    lblSupplierDetails.Text = string.Empty;
                }

                ddlPaymentTerms.DataSource = rstParentBPO.ResultSet.Tables[8];
                ddlPaymentTerms.DataValueField = "Payment_Terms_ID";
                ddlPaymentTerms.DataTextField = "Payment_Terms";
                ddlPaymentTerms.DataBind();
                ddlPaymentTerms.Items.Insert(0, new ListItem("--Select--", ""));

                ddlSupplier.DataSource = rstParentBPO.ResultSet.Tables[2];
                ddlSupplier.DataValueField = "Supplier_ID";
                ddlSupplier.DataTextField = "Supplier_Name";
                ddlSupplier.DataBind();
                ddlSupplier.Items.Insert(0, new ListItem("--Select--", ""));

                lblSupplierDetails.Text = string.Empty;
            }

            ddlOverGroupCategory.SelectedValue = rstParentBPO.ResultSet.Tables[1].Rows[0][0].ToString();
            ddlOverGroupCategory.Enabled = false;
            btnAddItemArticle.Visible = false;
            btnTemplateDownload.Visible = false;
            btnBulkUploadItems.Visible = false;
            fupBulkUpload.Visible = false;
            //gvBPOItemDetail.Columns[0].Visible = false;

            txtParentBPORef.Enabled = false;
            hdnParentBPORef.Value = string.Empty;
            chkbx_OneTime.Enabled = false;
            bpopopup.Hide();
            Panl1.Visible = false;

            HttpContext.Current.Session["Item_Detail"] = string.Empty;
            HttpContext.Current.Session["Item_Popup_Detail"] = string.Empty;
            gvBPOItemDetail.ShowFooter = false;
            //gvSpecialTerms.ShowFooter = false;
            //gvSpecialTerms.FooterRow.Visible = false;
            gvBPOItemDetail.FooterRow.Visible = false;
            // fixing the total count issue
            lbtCountofItems.Text = rstParentBPO.ResultSet.Tables[0].Rows[0]["ItemsCount"].ToString();
        }
        chkbx_Distributor.Checked = false;
    }

    protected void chkbx_Distributor_CheckedChanged(object sender, EventArgs e)
    {
        if (chkbx_Distributor.Checked)
        {
            chkbx_OneTime.Checked = false;
            chkbx_OneTime.Enabled = false;
            lblParentBPO.Visible = false;
            spnParentBPO.Visible = false;
            txtParentBPORef.Visible = false;
            txtParentBPORef.Text = string.Empty;
            hdnParentBPORef.Value = string.Empty;
            spanReasonBPO.Visible = false;
            lblReasonBPO.Visible = false;
            txtReasonBPO.Visible = false;
            txtReasonBPO.Text = string.Empty;
        }
        else if (chkbx_OneTime.Checked == false)
        {
            if (!string.IsNullOrWhiteSpace(txtBPOID.Text.Trim()) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit")
            {
                chkbx_OneTime.Checked = false;
                chkbx_OneTime.Enabled = false;
            }
            else
            {
                chkbx_OneTime.Checked = false;
                chkbx_OneTime.Enabled = true;
            }
        }

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }
    }

    protected void lbtnRef_Click(object sender, EventArgs e)
    {
        if (((Session["UserType"] == "E") && ((Request.QueryString["SentTo"] == User.Identity.Name) && (ViewState["PreparedByID"] != User.Identity.Name))))
        {
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
            btnSave.Visible = false;
            //gvpaymentTerm.Enabled = false;
        }
        else if (((Session["UserType"] == "S") && (Request.QueryString["SentTo"] == User.Identity.Name)))
        {
            //lbtnRef.Visible = true;
            // HA added a button for supplier print
            hideFieldsForSupplier();
        }

        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), (new Guid().ToString()), ("window.open(\'../Reports/MasterCataloguePrint.aspx?BPOID=" + (this.txtBPOID.Text.Trim() + "\')")), true);
    }

    //protected void lbtnPrintSupplier_Click(object sender, EventArgs e)
    //{
    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), (new Guid().ToString()), ("window.open(\'../Reports/MasterCataloguePrint.aspx?BPOID=" + (this.txtBPOID.Text.Trim() + "&forSP=1\')")), true);
    //}

    protected void rdbDateRevision_CheckedChanged(object sender, EventArgs e)
    {
        if (ddlPreparedBy.SelectedValue == User.Identity.Name)
        {
            EnableDisableDateRevision();
            rdbDateRevision.Enabled = false;
            rdbFullRevision.Enabled = false;
        }
    }
    protected void rdbFullRevision_CheckedChanged(object sender, EventArgs e)
    {
        //if (ddlPreparedBy.SelectedValue == User.Identity.Name)
        //{
        EnableDisableFullRevision();
        rdbDateRevision.Enabled = false;
        rdbFullRevision.Enabled = false;

        //}
    }

    protected void ValidityTextBox_TextChanged(object sender, EventArgs e)
    {
        ExpiryDate = ValidityTextBox.Text;
        //old code
        //if (Request.QueryString["OperationMode"] == "Edit")
        //{

        //    showHideBPOItemFooter();
        //}
        //old code

        //reshma
        if (Request.QueryString["OperationMode"] == "Edit")
        {
            if (ddlPreparedBy.SelectedValue != User.Identity.Name)
            {

                showHideBPOItemFooter();

            }
        }
        //reshma
    }

    // HA added a button for supplier print
    protected void hideFieldsForSupplier()
    {
        if (Session["UserType"] != null && (Session["UserType"].ToString() == "S") && (Request.QueryString["SentTo"] == User.Identity.Name))
        {
            //lbtnPrintSupplier.Visible = true;
            // hidding rfq type and competitive bidding for supplier
            lblRFQType.Visible = false;
            ddlRFQType.Visible = false;
            rfvRFQType.Enabled = false;

            lblCompetitiveBidding.Visible = false;
            ddlCompetitiveBidding.Visible = false;
            rfvCompetitiveBidding.Visible = false;
            txtCAvoidance.Visible = false;
            txtCReduction.Visible = false;
            lblCAvoidance.Visible = false;
            lblCReduction.Visible = false;
        }
        else
        {
            //if (Session["UserType"] != null && (Session["UserType"].ToString() == "E") && (Request.QueryString["SentTo"] == User.Identity.Name)) // show this for MC initiator
            //{
            //   lbtnPrintSupplier.Visible = true;
            //   lbtnPrintSupplier.Text = "Print MC for Supplier";
            //}
            //lbtnRef.Visible = true;
        }
    }
    #endregion

    #region Popup

    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling((totalrows / Convert.ToInt32(ViewState["Page"]))));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ((ViewState["currentPageNumber"] == null) ? "0" : ViewState["currentPageNumber"].ToString());
            ViewState["currentPageNumber"].ToString();
            if (((Int32.Parse(lblCurrentPage.Text) == 0) || (Int32.Parse(lbltotalPages.Text) == 0)))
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

                if ((Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text)))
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
            lblError.Text = ex.ToString();
        }

    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        lblmdynamicChanges.Visible = false;
        lblcdynamicChanges.Visible = false;
        chkbx_MostFrequent.Checked = false;
        int FirstlevelID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
        Result rst1 = CBO.GetBPOPopupSearchItem(hdnItemID.Value, FirstlevelID, FormID);
        gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
        gv_BPO_Popup.DataBind();

        ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
        ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
        if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
        {
            ViewState["currentPageNumber"] = 1;
        }
        setPages();

        bpopopup.Show();
    }
    protected void chkbx_MostFrequent_CheckedChanged(object sender, EventArgs e)
    {
        if ((chkbx_MostFrequent.Checked == true))
        {
            lblmdynamicChanges.Visible = true;
            lblmdynamicChanges.Text = "Most frequently used items";
            lblcdynamicChanges.Visible = false;
            lblcdynamicChanges.Text = String.Empty;
            int FirstlevelID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
            Result Res = CBO.GetCategory(FirstlevelID);
            ListCategorynItem.DataSource = Res.ResultSet.Tables[0];
            ListCategorynItem.DataBind();
            lblsecondlevel_A.Text = Res.ResultSet.Tables[0].Rows[0][2].ToString();
            Result rst1 = CBO.GetBPOMostFrequentItems(FirstlevelID, txtItemsID.Text, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
            if (Convert.ToBoolean(rst1.IsSuccessful))
            {
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;
                chkbx_MostFrequent.Checked = true;
                lblcdynamicChanges.Visible = false;
                lblmdynamicChanges.Visible = false;
                if ((rst1.ResultSet.Tables[0].Rows.Count > 0))
                {
                    lblsecondlevel_A.Text = rst1.ResultSet.Tables[0].Rows[0][7].ToString();
                }

                txtSearchGlobally.Text = "";
                ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
                rst1.ResultSet.Tables[1].Rows.Clear();
                ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
                rst1.ResultSet.Tables[2].Rows.Clear();
                if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
                {
                    ViewState["currentPageNumber"] = 1;
                }

                setPages();
                this.gv_BPO_Popup.Visible = true;
                this.gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
                this.gv_BPO_Popup.DataBind();
                this.lblError.Text = string.Empty;
                bpopopup.Show();
                Result rst2 = CBO.GetBPOPopupSearchItem(hdnItemID.Value, FirstlevelID, FormID);
                DataView view = new DataView(rst2.ResultSet.Tables[0]);
                DataTable distinctValues = view.ToTable(true, "Item_ID", "Item_Name");
                HttpContext.Current.Session["Item_Popup_Detail"] = distinctValues;
            }
        }
        else
        {
            this.gv_BPO_Popup.DataSource = null;
            this.gv_BPO_Popup.DataBind();
            bpopopup.Show();
        }
    }
    protected void AddnClose_Click(object sender, EventArgs e)
    {
        if (((txtItemsID.Text.Trim() == string.Empty) || (txtItemsID.Text.Trim() == "")))
        {
            lblerror2.Text = "Please select any item to continue.";
            bpopopup.Show();
            return;
        }
        else
        {
            Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"] = CreateBPOItemDetailGrid();

            if (ViewState["ITEMID"].ToString().Contains(txtItemsID.Text.Trim()))
            {
                lblError.Text = "Item already exist.";
                lblError.Focus();
                return;
            }

            ViewState["ITEMID"] = txtItemsID.Text;

            int BPO_ID = ((ViewState["QueryString"] == "") ? 0 : Convert.ToInt32(ViewState["QueryString"]));
            Result rst1 = CBO.GET_BPO_SELECTED_ITEM_LIST(ViewState["ITEMID"].ToString(), BPO_ID);

            DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);

            DateTime ValidityDate = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
            Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityDate, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
            if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
            {
                lblerror2.Text = "The selected items are already available with same supplier, same effective date or in same property.";
                bpopopup.Show();
                return;
            }

            Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = rst1.ResultSet.Tables[0];
            DataTable dtBPOItemDetail = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];
            LoadItemDetailGrid(dtBPOItemDetail);
            ddlOverGroupCategory.Enabled = false;
            chkbx_OneTime.Enabled = false;

            // Assigning the row count
            lbtCountofItems.Text = gvBPOItemDetail.Rows.Count.ToString();

            if (Request.QueryString["OperationMode"] == "Edit")
            {
                showHideBPOItemFooter();
            }

        }
    }
    protected void Category_btn_Click1(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        int OverGroupID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
        int CategoryID = ((ClientTxt.Text == "") ? 0 : Convert.ToInt32(ClientTxt.Text));
        Result rst1 = CBO.GETITEMBYCATEGORY(OverGroupID, txtItemsID.Text.Trim(), CategoryID, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
        gv_BPO_Popup.Visible = true;
        gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
        gv_BPO_Popup.DataBind();
        if ((rst1.ResultSet.Tables[1].Rows.Count > 0))
        {
            txtSearchGlobally.Text = string.Empty;
            hdnItemID.Value = string.Empty;
            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;
            lblcdynamicChanges.Text = rst1.ResultSet.Tables[3].Rows[0][0].ToString();
            lblcdynamicChanges.Visible = true;
            lblmdynamicChanges.Visible = false;
            chkbx_MostFrequent.Checked = false;
            ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
            rst1.ResultSet.Tables[1].Rows.Clear();
            ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
            rst1.ResultSet.Tables[2].Rows.Clear();
            if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
            {
                ViewState["currentPageNumber"] = 1;
            }
            setPages();
        }

        bpopopup.Show();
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
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) - 1);
                ViewState["startRowIndex"] = (Convert.ToInt32(ViewState["startRowIndex"]) - Convert.ToInt32(ViewState["Page"]));
                break;
            case "Next":
                ViewState["currentPageNumber"] = (Int32.Parse(lblCurrentPage.Text) + 1);
                ViewState["startRowIndex"] = (Convert.ToInt32(ViewState["startRowIndex"]) + Convert.ToInt32(ViewState["Page"]));
                break;
            case "Last":
                ViewState["startRowIndex"] = (Convert.ToInt32(ViewState["Page"]) * (Int32.Parse(lbltotalPages.Text) - 1));
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }
        if ((chkbx_MostFrequent.Checked == true))
        {
            int OverGroupID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
            Result rst1 = CBO.GetBPOMostFrequentItems(OverGroupID, txtItemsID.Text, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
            gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
            gv_BPO_Popup.DataBind();
            ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
            rst1.ResultSet.Tables[1].Rows.Clear();
            ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
            rst1.ResultSet.Tables[2].Rows.Clear();
            if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
            {
                ViewState["currentPageNumber"] = 1;
            }
        }
        else
        {
            int OverGroupID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
            int CategoryID = ((ClientTxt.Text == "") ? 0 : Convert.ToInt32(ClientTxt.Text));
            Result rst1 = CBO.GETITEMBYCATEGORY(OverGroupID, txtItemsID.Text.Trim(), CategoryID, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
            gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
            gv_BPO_Popup.DataBind();
            ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
            rst1.ResultSet.Tables[1].Rows.Clear();
            ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
            rst1.ResultSet.Tables[2].Rows.Clear();
            if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
            {
                ViewState["currentPageNumber"] = 1;
            }
        }

        setPages();
        bpopopup.Show();
    }
    protected void btnAddItemArticle_Click1(object sender, EventArgs e)
    {
        Page.Validate("AddItems");

        if (Page.IsValid)
        {
            txtItemsID.Text = ViewState["ITEMID"].ToString();
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            int OverGroupID;
            if ((ddlOverGroupCategory.SelectedValue == string.Empty))
            {
                rfvOverGroupID.Enabled = true;
                OverGroupID = 0;
                return;
            }
            else
            {
                OverGroupID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
            }

            Result Res = CBO.GetCategory(OverGroupID);
            ListCategorynItem.DataSource = Res.ResultSet.Tables[0];
            ListCategorynItem.DataBind();
            lblsecondlevel_A.Text = Res.ResultSet.Tables[0].Rows[0][2].ToString();
            Result rst1 = CBO.GetBPOMostFrequentItems(OverGroupID, txtItemsID.Text, FormID, Convert.ToInt32(ViewState["startRowIndex"]));
            if (Convert.ToBoolean(rst1.IsSuccessful))
            {
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;
                lblmdynamicChanges.Text = "Most frequently used items";
                chkbx_MostFrequent.Checked = true;
                lblcdynamicChanges.Visible = false;
                lblmdynamicChanges.Visible = false;

                if ((rst1.ResultSet.Tables[0].Rows.Count > 0))
                {
                    lblsecondlevel_A.Text = rst1.ResultSet.Tables[0].Rows[0][4].ToString();
                }

                ViewState["TotalRows"] = rst1.ResultSet.Tables[1].Rows[0][0];
                ViewState["Page"] = rst1.ResultSet.Tables[2].Rows[0][0];
                if ((Convert.ToInt32(ViewState["currentPageNumber"]) == 0))
                {
                    ViewState["currentPageNumber"] = 1;
                }

                rst1.ResultSet.Tables[1].Rows.Clear();
                rst1.ResultSet.Tables[2].Rows.Clear();
                txtSearchGlobally.Text = "";

                setPages();

                this.gv_BPO_Popup.Visible = true;
                this.gv_BPO_Popup.DataSource = rst1.ResultSet.Tables[0];
                this.gv_BPO_Popup.DataBind();
                this.lblError.Text = "";
                bpopopup.Show();
                Result rst2 = CBO.GetBPOPopupSearchItem(hdnItemID.Value, OverGroupID, FormID);
                DataView view = new DataView(rst2.ResultSet.Tables[0]);
                DataTable distinctValues = view.ToTable(true, "Item_ID", "Item_Name");
                HttpContext.Current.Session["Item_Popup_Detail"] = distinctValues;
            }
        }
    }

    #endregion

    #region EnableNDisableApprovals

    private void EnableNDisableApproval_1()
    {
        this.ddlCheckedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtCheckedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ddlCheckedBy.Visible = true;
        this.ddlCheckedBy.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            //if (txtVersion.Text == "0" || string.IsNullOrWhiteSpace(txtVersion.Text.Trim()))
            //{
            btnSentBack.Visible = true;
            //}
            //else
            //{
            //    btnSentBack.Visible = false;
            //}
        }

        this.ApprovalSequence_1.Text = "1";
        this.txthdnApprovalSequence.Text = "Approval1";
    }

    private void EnableNDisableApproval_2()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            //if (txtVersion.Text == "0" || string.IsNullOrWhiteSpace(txtVersion.Text.Trim()))
            //{
            btnSentBack.Visible = true;
            //}
            //else
            //{
            //    btnSentBack.Visible = false;
            //}
        }

        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        this.ddlApprovedBy.Enabled = false;
        this.txtApprovedDate.Enabled = false;
        this.ddlApprovedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "2";
        this.txthdnApprovalSequence.Text = "Approval2";
    }

    private void EnableNDisableApproval_3()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            //if (txtVersion.Text == "0" || string.IsNullOrWhiteSpace(txtVersion.Text.Trim()))
            //{
            btnSentBack.Visible = true;
            //}
            //else
            //{
            //    btnSentBack.Visible = false;
            //}
        }

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;
        this.ddlApprovedBy3.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate3.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "3";
        this.txthdnApprovalSequence.Text = "Approval3";
    }

    private void EnableNDisableApproval_4()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            //if (txtVersion.Text == "0" || string.IsNullOrWhiteSpace(txtVersion.Text.Trim()))
            //{
            btnSentBack.Visible = true;
            //}
            //else
            //{
            //    btnSentBack.Visible = false;
            //}
        }

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApproved4Date.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApproved4Date.Enabled = false;
        this.ddlApprovedBy4.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApproved4Date.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "4";
        this.txthdnApprovalSequence.Text = "Approval4";
    }

    #endregion

    #region WebMethods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt;
        dt = null;
        DataView dv;
        dv = null;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["Item_Detail"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name like \'%" + (prefixText + "%\' "));
            dv.Sort = "Item_Name Asc";
            string c = prefixText;
            int index = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((index <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Item_Name"].ToString()), dvr["Item_ID"].ToString()));
                    index = (index + 1);
                }
            }
        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetParentBPOWebMethodList(string prefixText, int count)
    {
        DataTable dt;
        dt = null;
        DataView dv;
        dv = null;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["ParentBPORef"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("BPORefDetails LIKE \'%" + (prefixText + "%\' "));
            dv.Sort = "BPORefDetails ASC";
            string c = prefixText;
            int index = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((index <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["BPORefDetails"].ToString()), dvr["BPO_ID"].ToString()));
                    index = (index + 1);
                }
            }
        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetTransactionByItemName(string prefixText, int count)
    {
        DataTable dt;
        dt = null;
        DataView dv;
        dv = null;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["Item_Popup_Detail"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name like \'%" + (prefixText + "%\' "));
            dv.Sort = "Item_Name Asc";
            string c = prefixText;
            double Num = 0;
            int index = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((index <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Item_ID"].ToString() + " --- " + dvr["Item_Name"].ToString()), dvr["Item_ID"].ToString()));
                    index = (index + 1);
                }

            }

        }

        return suggestions.ToArray();
    }

    #endregion

    #region Attachment

    public DataTable fillddlAMRAttachmentType()
    {
        try
        {
            Result rst = CBO.GetStartUpData(Convert.ToInt32(AppUtility.GetEmployeeID), Request.QueryString["OperationMode"], txtBPOID.Text.Trim(), Session["UserType"].ToString());
            //reshma
            if (rst != null)
            {
                Session["BPOAttachmentTypeTable"] = rst.ResultSet.Tables[3];
            }
        }
        catch
        {

        }
        return (DataTable)Session["BPOAttachmentTypeTable"];
    }

    protected void gvAttachmentDetail_OnRowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        DataTable dt = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")];
        int companyid = UserProfileInfo.GetProfile.CompanyID;
        string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
        path = (path + ((companyid == 1) ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
        string SaveLocation = (path + ("\\" + dt.Rows[e.RowIndex]["Attachment"].ToString()));
        System.IO.File.Delete(SaveLocation);
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = dt;
        LoadBPOAttachmentDetail(dt);

        if (Request.QueryString["OperationMode"] == "Edit")
        {
            showHideBPOItemFooter();
        }
    }

    protected void gvAttachmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string fileName;
        if (e.CommandName.Equals("Add"))
        {
            DropDownList ddlAMRAttachmentType = (DropDownList)this.gvAttachmentDetail.FooterRow.FindControl("ddlAMRAttachmentTypeAdd");

            RequiredFieldValidator rfvAMRAttachmentType = (RequiredFieldValidator)this.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd");
            rfvAMRAttachmentType.Enabled = true;

            FileUpload fuAttachment = (FileUpload)this.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd");

            RequiredFieldValidator rfvAttachment = (RequiredFieldValidator)this.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd");
            rfvAttachment.Enabled = true;

            TextBox txtAttachmentRefNo = (TextBox)this.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd");
            CheckBox txtSupplier_Show = (CheckBox)(this.gvAttachmentDetail.FooterRow.FindControl("txtSupplier_Show"));

            int companyid = UserProfileInfo.GetProfile.CompanyID;
            if ((Page.IsValid == true))
            {
                lblError.Text = string.Empty;
                if (fuAttachment.HasFile)
                {
                    int filesize = fuAttachment.PostedFile.ContentLength;
                    int LengthValue = Convert.ToInt32(ConfigurationManager.AppSettings["AttachmentLimits"]);
                    if ((filesize <= LengthValue))
                    {
                        DataTable dt = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")];
                        string path = ConfigurationManager.AppSettings["ProcurementAttachPath"];
                        path = (path + ((companyid == 1) ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                        if ((this.gvAttachmentDetail.Rows[0].Visible == false))
                        {
                            dt.Rows.Clear();
                        }

                        DataRow dr = dt.NewRow();
                        dr["BPO_Attachment_ID"] = Convert.ToInt32(ViewState["BPOAttachmentDetailID"]) + 1;
                        dr["BPO_Attachment_Type_ID"] = ddlAMRAttachmentType.SelectedValue;
                        dr["BPO_Attachment_Type_Name"] = ddlAMRAttachmentType.SelectedItem.Text;
                        dr["Attachment_Ref_No"] = txtAttachmentRefNo.Text.Trim();
                        dr["Is_Supplier_Visible"] = txtSupplier_Show.Checked;

                        if (fuAttachment.HasFile)
                        {
                            // fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)
                            fileName = fuAttachment.FileName;
                            if ((Request.QueryString["OperationMode"] == "Edit"))
                            {
                                fileName = string.Concat((txtBPOID.Text.Trim() + "-"), ((ViewState["BPO_Attachment_ID"]) + "1" + ("-" + fileName)));
                            }
                            else
                            {
                                fileName = string.Concat(((ViewState["BPO_Attachment_ID"]) + "1" + ("-" + fileName)));
                            }

                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            string SaveLocation = (path + ("\\" + fileName));
                            fuAttachment.PostedFile.SaveAs(SaveLocation);
                            ViewState["FileName"] = (ViewState["FileName"] + ("," + fileName));
                            dr["Attachment"] = fileName;
                        }

                        dt.Rows.Add(dr);
                        dt.AcceptChanges();
                        ViewState["BPO_Attachment_ID"] = Convert.ToInt32(ViewState["BPO_Attachment_ID"]) + 1;
                        Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = dt;
                        this.gvAttachmentDetail.DataSource = dt;
                        // 'gvItemDetail.Columns(10).Visible = False
                        this.gvAttachmentDetail.DataBind();
                        this.lblError.Text = string.Empty;
                        this.lblError.Visible = false;
                        if (Request.QueryString["OperationMode"] == "Edit")
                        {
                            showHideBPOItemFooter();
                        }

                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = "File size must be equals or less than 15MB";
                        if (Request.QueryString["OperationMode"] == "Edit")
                        {
                            showHideBPOItemFooter();
                        }
                        return;
                    }
                }
                else
                {
                    lblError.Text = "Please select a file to upload.";
                    if (Request.QueryString["OperationMode"] == "Edit")
                    {
                        showHideBPOItemFooter();
                    }
                    return;
                }
            }
            else
            {
                if (Request.QueryString["OperationMode"] == "Edit")
                {
                    showHideBPOItemFooter();
                }
            }

        }
    }

    protected void hlAttachmentView_Click(object sender, EventArgs e)
    {
        LinkButton lnk = ((LinkButton)(sender));
        string filename = lnk.CommandArgument.ToString();
        Response.ContentType = "application\\octet-stream";
        System.IO.FileInfo file = new System.IO.FileInfo(filename);
        Response.AddHeader("Content-Disposition", ("attachment; filename=" + file.Name));
        //Response.AddHeader("Content-Length", file.Length.ToString());
        Response.ContentType = "application/octet-stream";
        //Response.Write("<script>window.open('" + file.Name + "','_blank').focus();</script>");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "show window", "shwwindow('" + file.Name + "');", true);
        Response.WriteFile(file.FullName);
        Response.End();
        Response.Flush();
    }

    public void LoadBPOAttachmentDetail(DataTable dtAMRAttachment)
    {
        this.gvAttachmentDetail.Visible = true;

        if (dtAMRAttachment.Rows.Count == 0)
        {
            DataRow dr = dtAMRAttachment.NewRow();
            dtAMRAttachment.Rows.Add(dr);
            dtAMRAttachment.AcceptChanges();

            this.gvAttachmentDetail.DataSource = dtAMRAttachment;
            this.gvAttachmentDetail.ShowFooter = true;
            this.gvAttachmentDetail.DataBind();

            this.gvAttachmentDetail.Rows[0].Visible = false;
            this.gvAttachmentDetail.Rows[0].Controls.Clear();
            this.gvAttachmentDetail.Rows[0].Cells.Clear();
        }
        else
        {
            if ((ddlPreparedBy.SelectedValue == User.Identity.Name) && (Request.QueryString["OperationMode"] == "Add" || Request.QueryString["OperationMode"] == "Edit"))
            {
                this.gvAttachmentDetail.DataSource = dtAMRAttachment;
                this.gvAttachmentDetail.ShowFooter = true;
                this.gvAttachmentDetail.DataBind();

            }
            else
            {
                this.gvAttachmentDetail.DataSource = dtAMRAttachment;
                this.gvAttachmentDetail.DataBind();
            }
        }

        ViewState["BPOAttachmentDetailID"] = dtAMRAttachment.Rows[dtAMRAttachment.Rows.Count - 1]["BPO_Attachment_ID"];

        if (string.IsNullOrEmpty(ViewState["BPOAttachmentDetailID"].ToString()))
        {
            ViewState["BPOAttachmentDetailID"] = 0;
        }
    }

    #endregion

    #region BPO Work Flow Approval Settings

    private void CodeRefactoredSelectedValue01()
    {
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Master Catalogue";
        ddlIsApproved1.SelectedValue = "1";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }
    }

    private bool CodeRefactoredSendBack()
    {
        Result rst;
        Routing = "Sent Back to Initiator";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        PendingActionEmail = "Modification";
        RoutingReason = (int)AMR_ROUTING_REASONS.Modification;
        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.SentBacked;
        ddlIsApproved1.SelectedValue = "2";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, "Sent Back to Initiator: " + txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Sentbackfromapprovalauthority, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }
    }

    private bool CodeRefactoredDisapproval()
    {
        if (string.IsNullOrWhiteSpace(txtSendingReasonEdit.Text.Trim()))
        {
            spnComments.Visible = true;
            lblCommentsError.Visible = true;
            btnDisApproved.Visible = true;
            return false;
        }

        lblCommentsError.Visible = false;
        spnComments.Visible = false;

        Result rst;
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Initiator";
        RoutingReason = (int)AMR_ROUTING_REASONS.CancelledMasterCatalogue;
        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Cancelled;
        PendingActionEmail = "Cancelled Master Catalogue";
        ddlIsddlApproval4.SelectedValue = "0";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, "Disapproved: " + txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Disapprovedfromapprovalauthorit, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Master Catalogue ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'/Procurement/Transaction/MasterCatalogueList.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }
    }

    protected bool Approval1_ddlIsApproved1_SelectedValue_1()
    {
        // ' For First Approval        
        Routing = "for Approval 2";
        PendingActionEmail = "Approval 2";
        RoutingReason = (int)AMR_ROUTING_REASONS.Approved2;
        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Approved2;
        CodeRefactoredSelectedValue01();

        return true;
    }

    protected bool Approval1_ddlIsApproved1_SelectedValue_2()
    {
        // ' For First Approval Sent to Initiator
        return CodeRefactoredSendBack();
    }

    protected bool Approval1_ddlIsApproved1_SelectedValue_3()
    {
        //For First Approval Cancelled
        return CodeRefactoredDisapproval();
    }


    protected bool Approval2_ddlIsApproved2_SelectedValue_1()
    {
        // ' For Second Approval
        Routing = "for Approval 3";
        PendingActionEmail = "Approval 3";
        RoutingReason = (int)AMR_ROUTING_REASONS.Approved3;
        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Approved3;
        CodeRefactoredSelectedValue01();

        return true;
    }

    protected bool Approval2_ddlIsApproved2_SelectedValue_2()
    {
        // ' For Second Approval Sent to Initiator
        return CodeRefactoredSendBack();
    }

    protected bool Approval2_ddlIsApproved2_SelectedValue_3()
    {
        // ' For Second Approval Cancelled
        return CodeRefactoredDisapproval();
    }


    protected bool Approval3_ddlIsApproved3_SelectedValue_1()
    {
        // ' For Third Approval       
        Routing = "for Approval 4";
        PendingActionEmail = "Approval 4";
        RoutingReason = (int)AMR_ROUTING_REASONS.Approved4;
        Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Approved4;
        CodeRefactoredSelectedValue01();

        return true;
    }

    protected bool Approval3_ddlIsApproved3_SelectedValue_2()
    {
        // ' For Third Approval Sent to Initiator
        return CodeRefactoredSendBack();
    }

    protected bool Approval3_ddlIsApproved3_SelectedValue_3()
    {
        // ' For Third Approval Cancelled
        return CodeRefactoredDisapproval();
    }


    protected bool Approval4_ddlIsApproved4_SelectedValue_1()
    {
        // ' For Four Approval
        if (_IsLastApproval)
        {
            Routing = "for Supplier Approval";
            RoutingReason = (int)AMR_ROUTING_REASONS.SupplierApproval;
            Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.LastApproved;
        }
        else
        {
            Routing = "Approval 5";
            RoutingReason = (int)AMR_ROUTING_REASONS.Approved5;
            Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Approved5;
        }

        if ((EmailLastApproved == true))
        {
            PendingActionEmail = "Supplier Approval";
        }
        else
        {
            PendingActionEmail = "Approval 5";
        }

        CodeRefactoredSelectedValue01();

        return true;
    }

    protected bool Approval4_ddlIsApproved4_SelectedValue_2()
    {
        // ' For Four Approval Sent to Initiator
        return CodeRefactoredSendBack();
    }

    protected bool Approval4_ddlIsApproved4_SelectedValue_3()
    {
        // ' For Four Approval Cancelled
        return CodeRefactoredDisapproval();
    }

    #endregion


    #region MC CLONE

    protected void btnMCTemplateClone_Click(object sender, EventArgs e)
    {



        if (txtBranch.Text == string.Empty)
        {
            //this.dvMsg.Visible = true;
            this.lblError.Visible = true;
            this.lblError.Text = "Please Select Property";
            // txtBranch.Text = "Islamabad Marriott Hotel";
        }
        else if (ddlOverGroupCategory.SelectedIndex <= 0)
        {
            // this.dvMsg.Visible = true;
            this.lblError.Visible = true;
            this.lblError.Text = "Please Select Over Group Category";
            // ddlOverGroupCategory.SelectedIndex = 3;

        }
        else
        {

            //hdnItemID.Value = string.Empty;

            int Supplier_ID = ddlSupplier.SelectedValue == "" ? 0 : Convert.ToInt32(ddlSupplier.SelectedValue);
            if (ddlSupplier.SelectedValue == string.Empty)
                Supplier_ID = 0;
            else
                Supplier_ID = Convert.ToInt32(ddlSupplier.SelectedValue);

            // secondndlevelID = SecondLevelCategory.SelectedValue = "", 

            Result rst2 = CBO.GetItemByMCClone(txtBranch.Text.Trim(), Supplier_ID, ddlOverGroupCategory.SelectedValue, User.Identity.Name);
            //Result rst2 = CBO.GetItemByMCClone("Islamabad Marriott Hotel", Supplier_ID, "3");
            HttpContext.Current.Session["Item_Category_Detail"] = rst2.ResultSet.Tables[0];

            PanelMCClone.Visible = true;
            //Result rst1 = AMRBO.GetSearchItemPRClone(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(lblDepartmentID.Text), txtPRItemSearch.Text.Trim);

            gvMCClone.DataSource = rst2.ResultSet.Tables[0];
            gvMCClone.DataBind();

            mpClone.Show();
        }
    }
    protected void btnClone_Click(object sender, EventArgs e)
    {

        if (txthdnMCID.Text == "" || txthdnMCID.Text == String.Empty)
        {
            lblErrorClone.Text = "Select any MC to Clone.";
            mpClone.Show();

        }

        else
        {

            try
            {
              
                List<string> values = new List<string>();
                Result rst = CBO.GetBPORequestData(Convert.ToInt32(txthdnMCID.Text), Session["UserType"].ToString(), User.Identity.Name);
                if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                {

                    spanBPOID.Visible = true;
                    ddlOverGroupCategory.Enabled = false;
                    chkbx_OneTime.Enabled = true;
                    btnCancel.Text = "Cancel";
                    lbtnRef.Visible = true;

                    lbl_PreparedBy_BranchId.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Branch_ID"]);


                    //if (ExpiryDate == string.Empty)
                    //{
                    //    ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Validity_Date"]);
                    //}
                    //else
                    //{
                    //    ValidityTextBox.Text = ExpiryDate;
                    //}

                    chkbx_Is_LastApproval.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Last_Approved"]);
                    txtBPOID.Text = "";
                    // EffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Effective_Date"]);
                    //ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Validity_Date"]);
                    //txtRfqDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["RFQ_Date"]);
                    lbtCountofItems.Text = rst.ResultSet.Tables[1].Rows[0]["ItemsCount"].ToString();
                    //reshma
                    txtCAvoidance.Text = rst.ResultSet.Tables[0].Rows[0]["CostAvoidance"].ToString();


                    txtCReduction.Text = rst.ResultSet.Tables[0].Rows[0]["CostReduction"].ToString();
                    //reshma

                    if ((rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString() != ""))
                    {
                        ViewState["PreparedName"] = rst.ResultSet.Tables[0].Rows[0]["Created_By"];
                        ddlPreparedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString()));
                    }

                    txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Created_Date"]);
                    this.LoadStartupData();
                    // ddlSupplier.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Supplier_ID"].ToString();

                    //ddlBranches();
                    LoadBranches();

                    //Result rst1 = CBO.GetMappingData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.SelectedCompanyID), Convert.ToInt32(AppUtility.GetEmployeeID), Session["UserType"].ToString());

                    //for (int i = 0; i < rst1.ResultSet.Tables[0].Rows.Count; i++)
                    //{
                    //    if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[i][4]) == true && Convert.ToString(rst1.ResultSet.Tables[0].Rows[i][2]) == "Yes")
                    //    {
                    //        cblBranch.Items[i].Selected = true;
                    //        var BranchName = rst1.ResultSet.Tables[0].Rows[i][3].ToString();
                    //        values.Add(BranchName.ToString());
                    //    }
                    //    else
                    //    {
                    //        cblBranch.Items[i].Selected = false;
                    //    }
                    //}

                    //txtBranch.Text = String.Join(",", values.ToArray());

                    ddlAddMoreBranches();

                    txtQuotationID.Text = rst.ResultSet.Tables[0].Rows[0]["RFQ_No"].ToString();
                    //lblSupplierDetails.Text = rst.ResultSet.Tables[5].Rows[0]["Contact_Person"].ToString() + "<br>" + rst.ResultSet.Tables[6].Rows[0]["Mobile_No"].ToString() + "<br>" + rst.ResultSet.Tables[7].Rows[0]["Email"].ToString();
                    txtExpiryAlert.Text = rst.ResultSet.Tables[0].Rows[0]["Expiry_Alert"].ToString();
                    ddlOverGroupCategory.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["OverGroup_Category_ID"].ToString();
                    ddlPaymentTerms.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["CreditTermID"].ToString();
                    txtPaymentTerms.Text = rst.ResultSet.Tables[0].Rows[0]["Payment_Terms_Description"].ToString();
                    chkbx_OneTime.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["BPO_One_Time"]);
                    Prepare_By_Employee_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString();
                    PreparedByEmployeeID = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Created_By_Employee"]);
                    chkbx_Distributor.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Distributor_Allowed"]);
                    // ddlRFQType.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["RFQType_ID"].ToString();

                    if ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Version"]) > 0))
                    {
                        if (Session["UserType"].ToString() == "E")
                        {
                            if (!chkbx_Distributor.Checked)
                            {
                                //History of Items Enabled False on Preparing                                   
                                pnlHistoryItems.Visible = true;
                                pnlCollapsible_History.Visible = true;
                                gv_History.DataSource = rst.ResultSet.Tables[10];
                                gv_History.DataBind();
                            }

                            if (chkbx_Distributor.Checked)
                            {
                                //History of Items Enabled False on Preparing                                   
                                pnlHistoryItems.Visible = true;
                                pnlCollapsible_History.Visible = true;
                                gv_History.DataSource = rst.ResultSet.Tables[11];
                                gv_History.DataBind();
                            }

                            if (Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Date_Revision"]))
                            {
                                rdbDateRevision.Checked = true;
                                RevisionType.Visible = true;
                            }
                            else
                            {
                                rdbFullRevision.Checked = true;
                                RevisionType.Visible = true;
                            }

                            if (chkbx_Is_LastApproval.Checked == false)
                            {
                                rdbFullRevision.Enabled = false;
                                rdbDateRevision.Enabled = false;
                            }
                        }
                        else
                        {
                            RevisionType.Visible = false;
                        }

                    }




                    if (rst.ResultSet.Tables[0].Rows[0]["Version"].ToString() != "0")
                    {
                        lblVersion.Visible = true;
                        txtVersion.Visible = true;
                        txtVersion.Text = rst.ResultSet.Tables[0].Rows[0]["Version"].ToString();
                    }

                    if (Session["UserType"].ToString() == "E")
                    {
                        if (Convert.ToInt32(rst.ResultSet.Tables[8].Rows[0]["Branch_ID"]) != 1)
                        {
                            lblParentBPO.Visible = true;
                            spnParentBPO.Visible = false;
                            txtParentBPORef.Visible = true;
                            txtBranch.Enabled = false;
                            //rfvParentBPO.Enabled = true;
                            //rfvParentBPO.Visible = true;
                            txtParentBPORef.Text = rst.ResultSet.Tables[0].Rows[0]["Parent_BPO_Ref"].ToString();
                        }
                    }

                    //ddlDeliveryTerms.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Delivery_Terms_ID"].ToString();
                  //  txtDeliveryTerms.Text = rst.ResultSet.Tables[0].Rows[0]["Delivery_Terms_Description"].ToString();
                    //ddlCompetitiveBidding.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Competitive_Bidding_ID"].ToString();
                    chkIsActive.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Active"]);
                    txtSubject.Text = rst.ResultSet.Tables[0].Rows[0]["Subject"].ToString();
                    ViewState["RecFound"] = "1";
                    txtBPOID.ReadOnly = true;
                    Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = rst.ResultSet.Tables[1];
                    this.LoadItemDetailGrid((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")]);


                    /// For Item Load
                    /////  this.gvBPOItemDetail.Visible = true;

                    //if (rst.ResultSet.Tables[1].Rows.Count > 0)
                    //{
                    //    gvBPOItemDetail.Visible = true;
                    //    DataRow dr = rst.ResultSet.Tables[1].NewRow();
                    //    rst.ResultSet.Tables[1].Rows.Add(dr);
                    //    rst.ResultSet.Tables[1].AcceptChanges();
                    //    //; // add empty row
                    //    this.gvBPOItemDetail.DataSource = rst.ResultSet.Tables[1];
                    //    //this.gvBPOItemDetail.ShowFooter = true;
                    //    this.gvBPOItemDetail.DataBind();
                    //    //this.gvBPOItemDetail.Rows[0].Visible = false;
                    //    //this.gvBPOItemDetail.Rows[0].Controls.Clear();
                    //    //this.gvBPOItemDetail.Rows[0].Cells.Clear();
                    //}
                    //foreach (GridViewRow row in gvBPOItemDetail.Rows)
                    //{
                    //    LinkButton lbbtnDel = (LinkButton)row.FindControl("btnDel");
                    //    lbbtnDel.Visible = false;
                    //    LinkButton lbbtnAdd = (LinkButton)row.FindControl("btnAdd");
                    //    lbbtnAdd.Visible = true;




                    //}

                    /// For Item Load




                    if (chkbx_Distributor.Checked)
                    {
                        if ((rst.ResultSet.Tables[11].Rows.Count > 0))
                        {
                            ViewState["isDistributor"] = (Convert.ToBoolean(rst.ResultSet.Tables[11].Rows[0]["Is_Distributor_Allowed"])) ? "1" : "0";
                        }
                        else
                        {
                            ViewState["isDistributor"] = chkbx_Distributor.Checked ? "1" : "0";
                        }
                    }
                    else
                    {
                        ViewState["isDistributor"] = "0";
                    }



                    Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = rst.ResultSet.Tables[2];
                    this.LoadBPOAttachmentDetail((DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")]);







                    gvBPOItemDetail.FooterRow.Visible = true;
                    gvBPOItemDetail.Columns[1].Visible = true;
                    gvBPOItemDetail.Columns[0].Visible = true;
                    gvBPOItemDetail.Enabled = true;
                    //for Delete button visible false
                    foreach (GridViewRow row in gvBPOItemDetail.Rows)
                    {
                        LinkButton lbbtnDel = (LinkButton)row.FindControl("btnDel");
                        lbbtnDel.Visible = false;
                           //LinkButton lbbtnAdd = (LinkButton)row.FindControl("btnAdd");
                           //lbbtnAdd.Visible = true;
                    }




                    //Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = rst.ResultSet.Tables[3];
                    //this.fillGVgvpaymentTerm((DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);
                    //fillGeneralgvpaymentTerm();


                    if (chkbx_Distributor.Checked)
                    {
                        if (rst.ResultSet.Tables[10].Rows.Count > 0)
                        {
                            this.gvBPOParentRefDetail.DataSource = rst.ResultSet.Tables[10];
                            this.gvBPOParentRefDetail.DataBind();
                        }
                    }
                    else if (!chkbx_Distributor.Checked)
                    {
                        if (rst.ResultSet.Tables[9].Rows.Count > 0)
                        {
                            this.gvBPOParentRefDetail.DataSource = rst.ResultSet.Tables[9];
                            this.gvBPOParentRefDetail.DataBind();
                        }
                    }

                    bltotalprice.Text = rst.ResultSet.Tables[1].Rows[0]["GrandTotal"].ToString();
                }

                lbtnRef.Visible = false;
                lblBPOID.Visible = false;
                txtBPOID.Visible = false;
                RevisionType.Visible = false;
                spanBPOID.Visible = false;
              

            }
            catch (Exception ex)
            {
                lblError.Text = ex.ToString();
            }


        }

    }
    protected void rbdMCIds_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton selectButton = (RadioButton)sender;
        GridViewRow row = (GridViewRow)selectButton.Parent.Parent;
        int a = row.RowIndex;
        foreach (GridViewRow rw in gvMCClone.Rows)
        {
            if (selectButton.Checked)
            {
                if ((rw.RowIndex != a))
                {
                    RadioButton rd = (RadioButton)rw.FindControl("rbdMCIds");
                    rd.Checked = false;
                }
            }
        }
        mpClone.Show();


    }
    #endregion MC CLONE

    protected void btnMcCloneSearch_Click(object sender, EventArgs e)
    {
       
        PanelMCClone.Visible = true;
        Result rst1 = CBO.GetSearchItemGPClone(txtMcItemSearch.Text);
        gvMCClone.DataSource = rst1.ResultSet.Tables[0];
        gvMCClone.DataBind();
        mpClone.Show();
    }
}