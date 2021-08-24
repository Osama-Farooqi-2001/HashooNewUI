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
using System.Runtime.InteropServices;
using System.Data.OleDb;
using Security.SecurityBOL;
using SecurityCS.BAL;
using Modules.Common;
using System.Text;
using System.Data;
using System.Reflection;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using Microsoft.Vbe.Interop;

public partial class CreateBPO : System.Web.UI.Page
{
    #region Declaration

    int FormID = 390;
    private BPO_BAL CBO;
    string Routing = string.Empty;
    int RoutingReason;
    int Activity_Type_ID;
    int Sent_To = 0;
    bool _IsLastApproval = false;
    string PendingActionEmail = string.Empty;
    string EmailRole = string.Empty;
    string EmailSentToName = string.Empty;
    string CompanyName;
    bool EmailLastApproved = false;
    string ApprovalActionTxt = "A Blanket Purchase Order is pending in your bucket for necessary approval. Details are as follows:";
    string Sentbackfromapprovalauthority = "Your Blanket Purchase Order has been sent back by approval authority for necessary action. Details are as follows:";
    string Disapprovedfromapprovalauthorit = "Your Blanket Purchase Order has been disapproved and cancelled by approval authority. Details are as follows:";
    string SentbackfromSupplier = "Your Blanket Purchase Order has been sent back by supplier for modification. Details are as follows:";
    string SenttoSupplier = "A Blanket Purchase Order is pending in your bucket for necessary action. Details are as follows:";
    string DisapprovedFromSupplier = "Your Blanket Purchase Order has been disapproved and cancelled by supplier. Details are as follows:";
    string AcceptedFromSupplier = "Your Blanket Purchase Order has been accepted by supplier. Details are as follows:";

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
        dt.Columns.Add("Unit_Price");
        dt.Columns.Add("TAT_Days");
        dt.Columns.Add("Is_Active");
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
                this.gvSpecialTerms.ShowFooter = true;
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
                    this.gvSpecialTerms.ShowFooter = true;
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

        ViewState["BPO_Detail_ID"] = dtItemDetail.Rows[dtItemDetail.Rows.Count - 1]["BPO_Detail_ID"];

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
        btnSentBack.Visible = false;
    }
    public void LoadStartupData()
    {
        Result rst = CBO.GetStartUpData(Convert.ToInt32(AppUtility.GetEmployeeID));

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
    public void ddlBranches()
    {
        Result rst = CBO.GetddlBranches(Convert.ToInt32(AppUtility.SelectedCompanyID));

        cblBranch.DataSource = rst.ResultSet.Tables[0];
        cblBranch.DataValueField = "Branch_ID";
        cblBranch.DataTextField = "Branch_Name";
        cblBranch.DataBind();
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
        this.gvAttachmentDetail.Enabled = _value;

        this.gvSpecialTerms.ShowFooter = _value;
        this.gvSpecialTerms.Columns[0].Visible = _value;
        this.gvSpecialTerms.Enabled = _value;

        this.ddlSupplier.Enabled = _value;
        this.txtBranch.Enabled = _value;
        this.txtQuotationID.Enabled = _value;
        this.txtExpiryAlert.Enabled = _value;
        this.ddlOverGroupCategory.Enabled = _value;
        this.ddlPaymentTerms.Enabled = _value;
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
        this.imgEffectiveDate.Visible = _value;
        this.btnAddItemArticle.Visible = _value;
        this.btnBulkUploadItems.Visible = _value;
        this.btnTemplateDownload.Visible = _value;
    }
    private void fillData()
    {
        try
        {
            List<string> values = new List<string>();
            Result rst = CBO.GetBPORequestData(Convert.ToInt32(ViewState["QueryString"]), Session["UserType"].ToString());
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                txtBPOID.Visible = true;
                lblBPOID.Visible = true;
                spanBPOID.Visible = true;

                txtBPOID.Text = rst.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
                EffectiveDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Effective_Date"]);
                ValidityTextBox.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Validity_Date"]);
                if ((rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString() != ""))
                {
                    ViewState["PreparedName"] = rst.ResultSet.Tables[0].Rows[0]["Created_By"];
                    ddlPreparedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString()));
                }

                txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Created_Date"]);
                this.LoadStartupData();
                ddlSupplier.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Supplier_ID"].ToString();

                ddlBranches();
                Result rst1 = CBO.GetMappingData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.SelectedCompanyID));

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

                txtQuotationID.Text = rst.ResultSet.Tables[0].Rows[0]["RFQ_No"].ToString();
                lblSupplierDetails.Text = rst.ResultSet.Tables[5].Rows[0]["Contact_Person"].ToString() + "<br>" + rst.ResultSet.Tables[6].Rows[0]["Mobile_No"].ToString() + "<br>" + rst.ResultSet.Tables[7].Rows[0]["Email"].ToString();
                txtExpiryAlert.Text = rst.ResultSet.Tables[0].Rows[0]["Expiry_Alert"].ToString();
                ddlOverGroupCategory.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["OverGroup_Category_ID"].ToString();
                ddlPaymentTerms.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["CreditTermID"].ToString();
                txtPaymentTerms.Text = rst.ResultSet.Tables[0].Rows[0]["Payment_Terms_Description"].ToString();
                chkbx_OneTime.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["BPO_One_Time"]);
                Prepare_By_Employee_ID.Text = rst.ResultSet.Tables[0].Rows[0]["Created_By"].ToString();

                if (rst.ResultSet.Tables[0].Rows[0]["Version"].ToString() != "0")
                {
                    lblVersion.Visible = true;
                    txtVersion.Visible = true;
                    txtVersion.Text = rst.ResultSet.Tables[0].Rows[0]["Version"].ToString();
                }

                if (chkbx_OneTime.Checked)
                {
                    txtParentBPORef.Visible = true;
                    txtReasonBPO.Visible = true;
                    txtReasonBPO.Text = rst.ResultSet.Tables[0].Rows[0]["Reason_BPO_One_Time"].ToString();
                    txtParentBPORef.Text = rst.ResultSet.Tables[0].Rows[0]["Parent_BPO_Ref"].ToString();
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

                Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")] = rst.ResultSet.Tables[2];
                this.LoadBPOAttachmentDetail((DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")]);

                Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")] = rst.ResultSet.Tables[3];
                this.fillGVgvpaymentTerm((DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                this.gvForwardSummary.DataSource = rst.ResultSet.Tables[4];
                this.gvForwardSummary.DataBind();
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

        Result rstOvergroup = CBO.GetItemsByOvergroupID(Convert.ToInt32(ddlOverGroupCategory.SelectedValue));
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
        }
    }
    private void sendMail(string TransactionID, string ApprovalAction, bool LastApproval)
    {
        try
        {
            string Prefix = TransactionID.Substring(0, 3);
            if ((Prefix == "PSL"))
            {
                CompanyName = "Pakistan Services Limited";
            }
            else
            {
                CompanyName = "Hashwani Hotels Limited";
            }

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

                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString();
                // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                // 'Get Email of Sendto
                CcEmail = rst.ResultSet.Tables[1].Rows[0][0].ToString();
                Supplier = rst.ResultSet.Tables[1].Rows[0][0].ToString();
                Property = string.Empty;
            }

            Subject = (Prefix + ("-P2P-" + ("-" + TransactionID)));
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
    private int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string Property, string Supplier, string RoutedName, string CcEmail = null)
    {
        try
        {
            string[] MailBody = new string[20];
            // Warning!!! Optional parameters not supported
            MailBody[0] = ActionText;
            MailBody[1] = "BPO No.";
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
            MailBody[17] = "";
            MailBody[18] = "";
            MailBody[19] = ("Please click following link to view details of your Blanket Purchase Order:" + ("<br>" + ("<a href= " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + (" > " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>"))))));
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

    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new BPO_BAL();
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightsNew(User.Identity.Name);
        ViewState["QueryString"] = Convert.ToString(Request.QueryString["BPOID"]);

        if (!IsPostBack)
        {
            if (UserRights == null)
            {
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        ViewState["str"] = string.Empty;
                        Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"].ToString();

                        if (UserRights != null)
                        {
                            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                if ((ViewState["QueryString"] == "" || ViewState["QueryString"] == null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Add")
                                {
                                    ViewState["ITEMID"] = string.Empty;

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
                                if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name == Request.QueryString["SentTo"])
                                {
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
                                }

                                else if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "S" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name == Request.QueryString["SentTo"])
                                {
                                    fillData();
                                    LoadSignatories();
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
                                        }
                                        else
                                        {
                                            btnSupplierApproved.Visible = false;
                                            btnSupplierDisapproved.Visible = false;
                                            btnSupplierSentBack.Visible = false;
                                            pnlCollapsible_Approvals.Visible = false;
                                            this.gvAttachmentDetail.ShowFooter = false;
                                        }
                                    }
                                }
                                else if ((ViewState["QueryString"] != "" || ViewState["QueryString"] != null) && Session["UserType"].ToString() == "E" && Request.QueryString["OperationMode"] == "Edit" && User.Identity.Name != Request.QueryString["SentTo"])
                                {
                                    fillData();
                                    LoadSignatories();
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
                                            btnApproved.Visible = false;
                                            btnSentBack.Visible = false;
                                            btnDisApproved.Visible = false;
                                            btnSaveDraft.Visible = false;
                                            btnCancel.Visible = false;
                                            Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim());
                                            if ((bool)rstValidateRevision.IsSuccessful)
                                            {
                                                if (rstValidateRevision.ResultSet.Tables[0].Rows.Count > 0)
                                                {
                                                    btnRevision.Visible = true;
                                                }
                                            }
                                        }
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
            if (ddlPreparedBy.SelectedValue == User.Identity.Name)
            {
                Result rstValidateRevision = CBO.GetRevisionValidations(txtBPOID.Text.Trim());
                if ((bool)rstValidateRevision.IsSuccessful)
                {
                    if (rstValidateRevision.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        btnRevision.Visible = true;
                    }
                }
            }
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

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Result rst;

        try
        {
            Button button = sender as Button;

            if (((txtPaymentTerm.Text == ",,") || (txtPaymentTerm.Text == "")))
            {
                lblError.Text = "Please select special terms before save.";
                return;
            }

            DataTable dtItemDetails = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

            //foreach (GridViewRow fdr in gvBPOItemDetail.Rows)
            //{
            //    TextBox txtDays = (TextBox)fdr.FindControl("txtDays");
            //    TextBox txtUnitPrice = (TextBox)fdr.FindControl("txtUnitPrice");
            //    if ((txtDays.Text == string.Empty || txtDays.Text == "0.00") || (txtUnitPrice.Text == "0.00"))
            //    {
            //        lblError.Text = "Please enter unit price and delivery lead time.";
            //        return;
            //    }
            //}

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

            if (string.IsNullOrEmpty(this.txtBPOID.Text) && Request.QueryString["OperationMode"] == "Add" && Session["UserType"].ToString() == "E")
            {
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
                    if (EffectiveDate > ValidityTextBox)
                    {
                        lblError.Text = "Effective date must be greater than Validity date.";
                        return;
                    }

                    Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                    int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                    int ParentBPORef = txtParentBPORef.Text.Trim() == "" ? 0 : Convert.ToInt32(txtParentBPORef.Text.Trim());
                    int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);

                    CBO.Effective_Date = EffectiveDate;
                    CBO.Validity_Date = ValidityTextBox;
                    CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.RFQ_No = Convert.ToInt32(this.txtQuotationID.Text.Trim());
                    CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                    CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                    CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                    CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                    CBO.BPO_One_Time = chkbx_OneTime.Checked;
                    CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                    CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                    CBO.Parent_BPO_Ref = Convert.ToInt32(ParentBPORef);
                    CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                    CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                    CBO.Subject = txtSubject.Text.Trim();
                    CBO.Created_By = User.Identity.Name;
                    CBO.Is_Active = this.chkIsActive.Checked;

                    if (button.Text == "Save as Draft")
                    {
                        CBO.Is_Draft_Saved = true;
                        CBO.Is_Final_Saved = false;
                        RoutingReason = 24;
                    }
                    else if (button.Text == "Save")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                        RoutingReason = 1;
                    }

                    Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false);

                    if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                    {
                        Activity_Type_ID = 1;                        
                        Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                    }
                    else
                    {
                        lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Blanket Purchase Order cannot be generated.";
                        return;
                    }

                    Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityTextBox, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
                    if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                    {
                        lblError.Text = "The selected items are already available with same supplier, same effective date or in same property.";
                        return;
                    }

                    rst = CBO.InsertRecord((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                    Result rst3 = CBO.GetBPOTransactionID(Convert.ToInt32(rst.Identity), "BP");
                    string strTransactionID;
                    if (Convert.ToBoolean(rst3.IsSuccessful))
                    {
                        strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                        string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                        object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                        path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                        string line = ViewState["str"].ToString();
                        int i = 0;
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

                    if ((bool)rst.IsSuccessful)
                    {
                        RemoveSessions();

                        if (button.Text == "Save")
                        {
                            Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rst.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (rst3.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been saved successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/BPOList.aspx\'"))))), true);
                        }
                        else if (button.Text == "Save as Draft")
                        {
                            Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rst.Identity), FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (rst3.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been saved as draft successfully.\'); window.location.href=\'/Procurement/Transaction/BPOList.aspx\'"))), true);
                        }

                        ClearFileds();
                    }
                }
            }

            else if (!string.IsNullOrEmpty(this.txtBPOID.Text) && Request.QueryString["OperationMode"] == "Edit" && Session["UserType"].ToString() == "E")
            {
                Page.Validate("AddItems");
                Page.Validate("FinalSave");

                if (Page.IsValid == true)
                {
                    lblError.Text = "";

                    PopulateBusinessObject(CBO);

                    Result DualApprovalCheck = CBO.DualApprovalCheck(txtBPOID.Text, CBO.Approval_Sequence, 0, Convert.ToInt32(AppUtility.GetEmployeeID));

                    if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0"))
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                        btnSave.Visible = false;
                        return;
                    }

                    if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")])).Rows[0]["Item_ID"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")])).Rows[0]["Item_ID"].ToString())))
                    {
                        lblError.Text = "Please add an item to continue.";
                        return;
                    }

                    if (((((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString() == null) || string.IsNullOrEmpty(((DataTable)(Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")])).Rows[0]["Special_Payment_Terms"].ToString())))
                    {
                        lblError.Text = "Please add special terms & conditions to continue.";
                        return;
                    }

                    DateTime ValidityTextBox = DateTime.ParseExact(this.ValidityTextBox.Text.Trim(), "dd/MM/yyyy", null);
                    DateTime EffectiveDate = DateTime.ParseExact(this.EffectiveDate.Text.Trim(), "dd/MM/yyyy", null);
                    if (EffectiveDate > ValidityTextBox)
                    {
                        lblError.Text = "Effective date must be greater than Validity date.";
                        return;
                    }

                    Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                    int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                    int ParentBPORef = txtParentBPORef.Text.Trim() == "" ? 0 : Convert.ToInt32(txtParentBPORef.Text.Trim());
                    int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);

                    CBO.BPO_ID = Convert.ToInt32(ViewState["QueryString"]);
                    CBO.Effective_Date = EffectiveDate;
                    CBO.Validity_Date = ValidityTextBox;
                    CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                    CBO.SelectedBranches = txtBranch.Text.Trim();
                    CBO.RFQ_No = Convert.ToInt32(this.txtQuotationID.Text.Trim());
                    CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                    CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                    CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                    CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                    CBO.BPO_One_Time = chkbx_OneTime.Checked;
                    CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                    CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                    CBO.Parent_BPO_Ref = Convert.ToInt32(ParentBPORef);
                    CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                    CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                    CBO.Subject = txtSubject.Text.Trim();
                    CBO.Modified_By = User.Identity.Name;
                    CBO.Is_Active = this.chkIsActive.Checked;

                    CBO.Approved1_By_Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                    CBO.Approved2_By_Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                    CBO.Approved3_By_Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                    CBO.Approved4_By_Date = string.IsNullOrEmpty(txtApproved4Date.Text) ? (DateTime?)null : GetMDYDate(txtApproved4Date.Text);

                    if (button.Text == "Save as Draft")
                    {
                        CBO.Is_Draft_Saved = true;
                        CBO.Is_Final_Saved = false;
                        RoutingReason = 24;

                    }
                    else if (button.Text == "Save")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                        RoutingReason = 1;
                    }
                    else if (button.Text == "Approve")
                    {
                        CBO.Is_Final_Saved = true;
                        CBO.Is_Draft_Saved = false;
                    }

                    Result rstWorkflowCheck = CBO.GetExistsUserInApprovalWorkflowSetup(Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ViewState["BPOID"]), User.Identity.Name);

                    if (((User.Identity.Name == ddlPreparedBy.SelectedValue) && (rstWorkflowCheck.ResultSet.Tables[1].Rows[0]["forupdate"].ToString() == "0")))
                    {
                        Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false);

                        if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                        {
                            Activity_Type_ID = 1;                            
                            Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                        }
                        else
                        {
                            lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Blanket Purchase Order cannot be generated.";
                            return;
                        }

                        Result CheckCatalogue = this.CBO.GetValidDateValueWithMultipleItems(EffectiveDate, ViewState["ITEMID"].ToString(), ValidityTextBox, txtBranch.Text.Trim(), Convert.ToInt32(ddlSupplier.SelectedValue), txtBPOID.Text.Trim(), chkbx_OneTime.Checked);
                        if ((CheckCatalogue.ResultSet.Tables[0].Rows.Count) > 0 && (CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"].ToString() != string.Empty && CheckCatalogue.ResultSet.Tables[0].Rows[0]["Details"] != null))
                        {
                            lblError.Text = "The selected items are already available with same supplier, same effective date or in same property.";
                            return;
                        }

                        Result rst3 = CBO.GetBPOTransactionID(CBO.BPO_ID, "BP");
                        string strTransactionID;
                        if (Convert.ToBoolean(rst3.IsSuccessful))
                        {
                            strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                            string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                            object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                            path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                            string line = ViewState["str"].ToString();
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

                        Result rstUpdate = CBO.UpdateRecord((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                        if ((bool)rstUpdate.IsSuccessful)
                        {
                            RemoveSessions();

                            if (button.Text == "Save")
                            {
                                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been saved successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/BPOList.aspx\'"))))), true);
                            }
                            else if (button.Text == "Save as Draft")
                            {
                                Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Convert.ToInt32(AppUtility.GetEmployeeID), txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been saved as draft successfully.\'); window.location.href=\'/Procurement/Transaction/BPOList.aspx\'"))), true);
                            }

                            ClearFileds();
                        }
                    }
                    else
                    {
                        bool LastApproval;

                        Result rst1 = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false);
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

                        Result rstGetNextLevelUsers = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence + 1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, LastApproval);

                        if ((rstGetNextLevelUsers.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Sent_To = Convert.ToInt32(rstGetNextLevelUsers.ResultSet.Tables[0].Rows[0][0]);
                        }

                        if (((rstGetNextLevelUsers.ResultSet.Tables[0].Rows.Count == 0) && ((LastApproval == false) && ((txtApprovals.Text != "Send Back To Initiator") && (txtApprovals.Text != "Disapprove")))))
                        {
                            lblError.Text = "Next level approval authority of Blanket Purchase Order is not defined in BPO Workflow Setup, please contact Helpdesk to proceed further.";
                            btnApproved.Visible = true;
                            btnDisApproved.Visible = true;
                            btnSentBack.Visible = true;
                            btnSave.Visible = false;
                            return;
                        }
                        else
                        {
                            string Supplier_Name;
                            bool Value = CheckApprovalHierarchy(txthdnApprovalSequence.Text);
                            if ((Value != false))
                            {
                                Result rstUpdate = CBO.UpdateRecord((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                                Result islastApproval = CBO.GetLastApproval(Convert.ToInt32(ViewState["QueryString"]));

                                Result rstNextLevelSupplier = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]));
                                Result rstNextLevelUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(CBO.Approval_Sequence + 1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]));
                                if (Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]))
                                {
                                    Supplier_Name = rstNextLevelSupplier.ResultSet.Tables[0].Rows[0][1].ToString();
                                    Sent_To = Convert.ToInt32(rstNextLevelSupplier.ResultSet.Tables[0].Rows[0][0]);
                                }
                                else
                                {
                                    Supplier_Name = string.Empty;
                                }

                                if ((Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0])))
                                {
                                    Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, "S", RoutingReason);
                                    RemoveSessions();
                                    sendMail(txtBPOID.Text, SenttoSupplier, Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]));
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text + (" has been saved successfully and sent to " + (Supplier_Name + (" for necessary action." + ".\'); window.location.href=\'../../default4.aspx\'"))))), true);
                                }
                                else
                                {
                                    Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdate.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                                    sendMail(txtBPOID.Text, ApprovalActionTxt, false);
                                    IsthislastApproval.Checked = CBO.Is_Last_Approved;
                                    if (Convert.ToBoolean(rstUpdate.IsSuccessful))
                                    {
                                        RemoveSessions();
                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text + (" has been saved successfully and sent to " + (rstNextLevelUser.ResultSet.Tables[0].Rows[0][3].ToString() + (" " + (Routing + ".\'); window.location.href=\'../../default4.aspx\'")))))), true);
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
                if (txtUnitPrice.Text == "" || txtDays.Text == "" || txtitem.Text == "")
                {
                    lblError.Text = "Item / Article Name, Unit Price & Delivery Lead Time (Days) is required.";
                    return;
                }

                string[] splitChar = new string[8];
                splitChar[0] = " --- ";
                string[] item = txtitem.Text.Split(splitChar, System.StringSplitOptions.None);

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
                        if (dtItems == item[0].ToString())
                        {
                            lblError.Text = "The same item is already available.";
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
                    lblError.Text = "The same item is already available with same supplier, same effective date or in same property.";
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
                dr["Description"] = txtDescription.Text.Trim();//.Substring(0,2000);
                dr["Expenditure_Type"] = lblExpenseType.Text.Trim();
                dr["Stock_Item"] = lblStockItem.Text.Trim();
                dr["Is_Perishable"] = lblIsPerishable.Text.Trim();
                dr["Is_Serialized"] = lblIsSerialized.Text.Trim();
                dr["Unit_Price"] = txtUnitPrice.Text.Trim();
                dr["TAT_Days"] = txtDays.Text.Trim();
                dr["Is_Active"] = CheckedStatus;

                dt.Rows.Add(dr);
                dt.AcceptChanges();
                ViewState["BPO_Detail_ID"] = Convert.ToInt64(ViewState["BPO_Detail_ID"]) + 1;
                Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"] = dt;
                this.gvBPOItemDetail.DataSource = dt;
                this.gvBPOItemDetail.ShowFooter = true;
                this.gvBPOItemDetail.DataBind();

                ViewState["ITEMID"] = (ViewState["ITEMID"] + string.Concat(",", lblitemID.Text));
            }
        }
    }

    protected void gvBPOItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"] = dt;
        this.LoadCatalogItemDetail(dt);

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

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFileds();
    }

    protected void gvBPOItemDetail_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = true;
        }

        if (e.Row.RowType == DataControlRowType.Header)
        {
            e.Row.Cells[8].Visible = false;
            e.Row.Cells[9].Visible = true;
        }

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

            //if (Convert.ToBoolean(chk.Checked) == false)
            //{
            //    var temp = (TextBox)(this.gvBPOItemDetail.Rows[gvBPOItemDetail.EditIndex].FindControl("DeactivationReasons"));
            //    temp.Enabled = true;
            //}
            //else
            //{
            //    var temp = (TextBox)(this.gvBPOItemDetail.Rows[gvBPOItemDetail.EditIndex].FindControl("DeactivationReasons"));
            //    temp.Enabled = false;
            //}
        }
    }

    protected void gvBPOItemDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int index = e.RowIndex;
        Label lblitemID = (Label)this.gvBPOItemDetail.Rows[index].FindControl("lblitemID");
        TextBox txtitem = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtitem");
        TextBox txtDescription = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtDescription");
        TextBox txtUnitPrice = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice");
        TextBox txtDays = (TextBox)this.gvBPOItemDetail.Rows[index].FindControl("edittxtDays");
        CheckBox ItemIsActive = (CheckBox)this.gvBPOItemDetail.Rows[index].FindControl("chkItemIsActive");

        if (txtUnitPrice.Text == "" || txtDays.Text == "")
        {
            lblError.Text = "Unit Price & Delivery Lead Time (Days) is required.";
            return;
        }

        ViewState["BPO_Detail_ID"] = this.gvBPOItemDetail.DataKeys[e.RowIndex].Values[0].ToString();
        DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];

        if (dt.Rows.Count > 0)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string dtItems = dt.Rows[i]["Item_ID"].ToString();
                if (dtItems == lblitemID.ToString())
                {
                    lblError.Text = "Item already exist.";
                    lblError.Focus();
                    return;
                }
            }
        }

        DataRow[] dr = dt.Select("BPO_Detail_ID=" + ViewState["BPO_Detail_ID"]);

        dr[index]["TAT_Days"] = txtDays.Text.Trim();
        dr[index]["Description"] = txtDescription.Text.Trim();
        dr[index]["Unit_Price"] = txtUnitPrice.Text.Trim();
        dr[index]["Is_Active"] = ItemIsActive.Checked == false ? "No" : "Yes";
        dt.AcceptChanges();

        this.gvBPOItemDetail.ShowFooter = true;
        this.gvBPOItemDetail.EditIndex = -1;
        this.gvBPOItemDetail.DataSource = dt;
        this.gvBPOItemDetail.DataBind();
    }

    protected void gvBPOItemDetail_RowEditing(object sender, GridViewEditEventArgs e)
    {
        int index = e.NewEditIndex;
        DataTable dt = (DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"];
        this.gvBPOItemDetail.ShowFooter = false;
        this.gvBPOItemDetail.EditIndex = e.NewEditIndex;
        LoadCatalogItemDetail(dt);
        var chk = (CheckBox)(this.gvBPOItemDetail.Rows[index].FindControl("chkItemIsActive"));

        if (Convert.ToBoolean(chk.Checked) == true)
        {
            var txtDescription = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("txtDescription"));
            var txtUnitPrice = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("txtUnitPrice"));
            var txtDays = (TextBox)(this.gvBPOItemDetail.FooterRow.FindControl("txtDays"));
            txtDescription.Enabled = true;
            txtUnitPrice.Enabled = true;
            txtDays.Enabled = true;
        }
        else
        {
            var txtDescription = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtDescription"));
            var txtUnitPrice = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtUnitPrice"));
            var edittxtDays = (TextBox)(this.gvBPOItemDetail.Rows[index].FindControl("txtDays"));
            txtDescription.Enabled = false;
            txtUnitPrice.Enabled = false;
            edittxtDays.Enabled = false;
        }
    }

    protected void gvBPOItemDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        this.gvBPOItemDetail.ShowFooter = true;
        this.gvBPOItemDetail.EditIndex = -1;
        this.gvBPOItemDetail.DataSource = ((DataTable)Session[txtBPOID.Text.Trim() + "BPOItemDetailGrid"]);
        this.gvBPOItemDetail.DataBind();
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
        }
    }

    protected void ddlSupplier_SelectedIndexChanged(object sender, EventArgs e)
    {
        int Supplier_ID = ddlSupplier.SelectedValue == "" ? 0 : Convert.ToInt32(ddlSupplier.SelectedValue);
        Result rstSupplierDetails = CBO.GetSupplierDetails(Supplier_ID);
        if ((bool)rstSupplierDetails.IsSuccessful)
        {
            lblSupplierDetails.Text = rstSupplierDetails.ResultSet.Tables[0].Rows[0]["Contact_Person"].ToString() + "<br>" + rstSupplierDetails.ResultSet.Tables[1].Rows[0]["Contact_Number"].ToString() + "<br>" + rstSupplierDetails.ResultSet.Tables[2].Rows[0]["Email"].ToString();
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
    }

    protected void btnSupplierApproved_Click(object sender, EventArgs e)
    {
        Result rstSupplierApproval = CBO.SupplierApproval(Convert.ToInt32(ViewState["QueryString"]));
        if ((bool)rstSupplierApproval.IsSuccessful)
        {
            txtSendTo.Text = ddlPreparedBy.SelectedValue;
            sendMail(txtBPOID.Text, AcceptedFromSupplier, true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been approved.\'); window.location.href=\'../../default4.aspx\'"))), true);
        }
    }

    protected void btnSupplierSentBack_Click(object sender, EventArgs e)
    {
        Result rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if ((bool)rst.IsSuccessful)
        {
            txtSendTo.Text = ddlPreparedBy.SelectedValue;
            sendMail(txtBPOID.Text, SentbackfromSupplier, true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
        }
    }

    protected void btnSupplierDisapproved_Click(object sender, EventArgs e)
    {
        Result rst = this.CBO.UpdateSupplierStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if ((bool)rst.IsSuccessful)
        {
            txtSendTo.Text = ddlPreparedBy.SelectedValue;
            sendMail(txtBPOID.Text, DisapprovedFromSupplier, true);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled." + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
        }
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtBPOID.Text.Trim()))
        {
            Result rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
            if ((bool)rst.IsSuccessful)
            {
                RemoveSessions();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"), true);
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

            if (((txtPaymentTerm.Text == ",,") || (txtPaymentTerm.Text == "")))
            {
                lblError.Text = "Please select payment terms before save.";
                return;
            }

            DataTable dtItemDetails = (DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")];

            //foreach (GridViewRow fdr in gvBPOItemDetail.Rows)
            //{
            //    TextBox txtDays = (TextBox)fdr.FindControl("txtDays");
            //    TextBox txtUnitPrice = (TextBox)fdr.FindControl("txtUnitPrice");
            //    if ((txtDays.Text == string.Empty || txtDays.Text == "0.00") || (txtUnitPrice.Text == "0.00"))
            //    {
            //        lblError.Text = "Please enter unit price and delivery lead time.";
            //        return;
            //    }
            //}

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
                if (EffectiveDate > ValidityTextBox)
                {
                    lblError.Text = "Effective date must be greater than Validity date.";
                    return;
                }

                Int64 CreditTerms = ddlPaymentTerms.SelectedValue == "" ? 0 : Convert.ToInt64(ddlPaymentTerms.SelectedValue);
                int DeliveryTerms = ddlDeliveryTerms.SelectedValue == "" ? 0 : Convert.ToInt32(ddlDeliveryTerms.SelectedValue);
                int ParentBPORef = txtParentBPORef.Text.Trim() == "" ? 0 : Convert.ToInt32(txtParentBPORef.Text.Trim());
                int CompetitiveBidding = ddlCompetitiveBidding.SelectedValue == "" ? 0 : Convert.ToInt32(ddlCompetitiveBidding.SelectedValue);

                CBO.BPO_ID = Convert.ToInt32(ViewState["QueryString"]);
                CBO.Effective_Date = EffectiveDate;
                CBO.Validity_Date = ValidityTextBox;
                CBO.Supplier_ID = Convert.ToInt64(ddlSupplier.SelectedValue);
                CBO.SelectedBranches = txtBranch.Text.Trim();
                CBO.RFQ_No = Convert.ToInt32(this.txtQuotationID.Text.Trim());
                CBO.Expiry_Alert = Convert.ToInt32(txtExpiryAlert.Text.Trim());
                CBO.OverGroup_Category_ID = Convert.ToInt32(ddlOverGroupCategory.SelectedValue);
                CBO.CreditTermID = Convert.ToInt64(CreditTerms);
                CBO.Payment_Terms_Description = txtPaymentTerms.Text.Trim();
                CBO.BPO_One_Time = chkbx_OneTime.Checked;
                CBO.Delivery_Terms_ID = Convert.ToInt32(DeliveryTerms);
                CBO.Delivery_Terms_Description = txtDeliveryTerms.Text.Trim();
                CBO.Parent_BPO_Ref = Convert.ToInt32(ParentBPORef);
                CBO.Reason_BPO_One_Time = txtReasonBPO.Text.Trim();
                CBO.Competitive_Bidding_ID = Convert.ToInt32(CompetitiveBidding);
                CBO.Subject = txtSubject.Text.Trim();
                CBO.Modified_By = User.Identity.Name;
                CBO.Is_Active = this.chkIsActive.Checked;
                CBO.Is_Final_Saved = true;
                CBO.Is_Draft_Saved = false;

                CBO.Approved1_By_Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                CBO.Approved2_By_Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                CBO.Approved3_By_Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                CBO.Approved4_By_Date = string.IsNullOrEmpty(txtApproved4Date.Text) ? (DateTime?)null : GetMDYDate(txtApproved4Date.Text);

                Result rstApprovalUser = CBO.GetApprovalSequence(User.Identity.Name, Convert.ToInt32(1), txtBPOID.Text.Trim(), Convert.ToInt32(ddlOverGroupCategory.SelectedValue), chkbx_OneTime.Checked, false);

                if (rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != string.Empty && rstApprovalUser.ResultSet.Tables[0].Rows[0][0].ToString() != null)
                {
                    Activity_Type_ID = 1;
                    RoutingReason = 1;
                    Sent_To = Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0][0]);
                }
                else
                {
                    lblError.Text = "P2P ID of next level approval hierarchy is not available or may not be active, hence Blanket Purchase Order cannot be generated.";
                    return;
                }

                Result rst3 = CBO.GetBPOTransactionID(CBO.BPO_ID, "BP");
                string strTransactionID;
                if (Convert.ToBoolean(rst3.IsSuccessful))
                {
                    strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                    string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                    object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                    path = (path + ((companyid == "1") ? "PSL/BPOAttachment" : "HHL/BPOAttachment"));
                    string line = ViewState["str"].ToString();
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

                Result rstUpdateVersion = CBO.UpdateRecordVersion((DataTable)Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOAttachmentDetailTable")], (DataTable)Session[(txtBPOID.Text.Trim() + "BPOSpecialPaymentTermsDetail")]);

                if ((bool)rstUpdateVersion.IsSuccessful)
                {
                    RemoveSessions();

                    Result rstInsertProcurement = CBO.InsertProcurementActivities(User.Identity.Name, Convert.ToInt32(rstUpdateVersion.Identity), FormID, Activity_Type_ID, Sent_To, txtSendingReasonEdit.Text, Session["UserType"].ToString(), RoutingReason);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been revised successfully and sent to " + (rstApprovalUser.ResultSet.Tables[0].Rows[0][1].ToString() + (".\'); window.location.href=\'/Procurement/Transaction/BPOList.aspx\'"))))), true);

                    ClearFileds();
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
            lblError.Text = "Overgroup category is required.";
            return;
        }
        
        Result rst = CBO.GetBPOTemplateData(Convert.ToInt32(ddlOverGroupCategory.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                lblError.Text = string.Empty;
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "BPOTemplate.xls");
            }
        }
    }

    protected void btnBulkUploadItems_Click(object sender, EventArgs e)
    {

        if (!fupBulkUpload.HasFile)
        {
            lblError.Text = "Please select file to upload.";
            return;
        }

        Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
        object missing = Type.Missing;
        Microsoft.Office.Interop.Excel.Range xlRange;
        Microsoft.Office.Interop.Excel.Range UnitPriceValue;
        Microsoft.Office.Interop.Excel.Range TAT_Days;
        Microsoft.Office.Interop.Excel.Sheets xlSheets = null;
        Microsoft.Office.Interop.Excel.Worksheet xlSheet = null;
        Microsoft.Office.Interop.Excel.Workbook xlWorkbook = null;

        string path = ConfigurationManager.AppSettings["BulkUploadAttachPath"].ToString();
        string fileName = Path.GetFileName(fupBulkUpload.PostedFile.FileName.ToString());

        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }

        string SaveLocation = (path + ("//" + fileName));
        fupBulkUpload.PostedFile.SaveAs(SaveLocation);

        string FullPath = Path.GetFullPath(SaveLocation);

        xlWorkbook = excelApp.Workbooks.Open(SaveLocation, missing, missing, missing,
                                        missing, missing, missing, missing, missing, missing, missing,
                                        missing, missing, missing, missing);


        xlSheets = (Microsoft.Office.Interop.Excel.Sheets)xlWorkbook.Sheets;
        xlSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlSheets[1];
        xlRange = xlSheet.UsedRange;
        UnitPriceValue = xlSheet.UsedRange;
        TAT_Days = xlSheet.UsedRange;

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
        dt.Columns.Add("Unit_Price");
        dt.Columns.Add("TAT_Days");
        dt.Columns.Add("Is_Active");

        if (xlRange != null)
        {
            int nRows = xlRange.Rows.Count;
            int nCols = xlRange.Columns.Count;

            for (int iRow = 2; iRow <= nRows; iRow++)
            {
                UnitPriceValue = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 11];
                TAT_Days = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 12];
                DataRow dr = dt.NewRow();
                if ((UnitPriceValue.Text != "" && UnitPriceValue.Text != "0") && (TAT_Days.Text != "" && TAT_Days.Text != "0"))
                {
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 1];
                    dr["SNO"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 2];
                    dr["BPO_Detail_ID"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 3];
                    dr["Item_ID"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 4];
                    dr["Item_Name"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 5];
                    dr["Measurement_Type"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 6];
                    dr["Description"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 7];
                    dr["Expenditure_Type"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 8];
                    dr["Stock_Item"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 9];
                    dr["Is_Perishable"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 10];
                    dr["Is_Serialized"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 11];
                    dr["Unit_Price"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 12];
                    dr["TAT_Days"] = xlRange.Text;
                    xlRange = (Microsoft.Office.Interop.Excel.Range)xlSheet.Cells[iRow, 13];
                    dr["Is_Active"] = xlRange.Text;

                    dt.Rows.Add(dr);
                    dt.AcceptChanges();
                }
            }
        }

        Session[(txtBPOID.Text.Trim() + "BPOItemDetailGrid")] = dt;
        gvBPOItemDetail.DataSource = dt;
        gvBPOItemDetail.DataBind();
        xlWorkbook.Close();
        System.IO.File.Delete(SaveLocation);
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
            btnSentBack.Visible = true;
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
            btnSentBack.Visible = true;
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
            btnSentBack.Visible = true;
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
            btnSentBack.Visible = true;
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
        Result rst = CBO.GetStartUpData(Convert.ToInt32(AppUtility.GetEmployeeID));

        Session["BPOAttachmentTypeTable"] = rst.ResultSet.Tables[3];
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
                            ViewState["str"] = (ViewState["str"] + ("," + fileName));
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
                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = "File size must be equals or less than 15MB";
                        return;
                    }
                }
                else
                {
                    lblError.Text = "Please select a file to upload.";
                    return;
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
        Response.ContentType = "application/octet-stream";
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

    protected bool Approval1_ddlIsApproved1_SelectedValue_1()
    {
        // ' For First Approval
        txtSendTo.Text = User.Identity.Name;
        Routing = "for BPO Approval 2";
        PendingActionEmail = "Approval 2";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Blanket Purchase Order";
        RoutingReason = 2;
        Activity_Type_ID = 2;
        ddlIsApproved1.SelectedValue = "1";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        return true;
    }

    protected bool Approval1_ddlIsApproved1_SelectedValue_2()
    {
        // ' For First Approval Sent to Initiator
        Result rst;
        Routing = "Sent Back to Initiator";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        PendingActionEmail = "Modification";
        RoutingReason = 10;
        Activity_Type_ID = 17;
        ddlIsApproved1.SelectedValue = "2";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Sentbackfromapprovalauthority, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }
    }

    protected bool Approval1_ddlIsApproved1_SelectedValue_3()
    {
        //For First Approval Cancelled
        Result rst;
        txtSendTo.Text = ddlPreparedBy.SelectedValue;
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Initiator";
        RoutingReason = 27;
        PendingActionEmail = "Cancelled BPO";
        Activity_Type_ID = 21;
        ddlIsApproved1.SelectedValue = "0";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Disapprovedfromapprovalauthorit, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }
    }

    protected bool Approval2_ddlIsApproved2_SelectedValue_1()
    {
        // ' For Second Approval
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Blanket Purchase Order";
        Routing = "for BPO Approval 3";
        PendingActionEmail = "Approval 3";
        Activity_Type_ID = 3;
        RoutingReason = 3;
        ddlIsddlApproval.SelectedValue = "1";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        return true;
    }

    protected bool Approval2_ddlIsApproved2_SelectedValue_2()
    {
        // ' For Second Approval Sent to Initiator
        Result rst;
        txtSendTo.Text = User.Identity.Name;
        Routing = "Sent Back to Initiator";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        PendingActionEmail = "Modification";
        EmailRole = "Blanket Purchase Order";
        RoutingReason = 10;
        Activity_Type_ID = 17;
        ddlIsddlApproval.SelectedValue = "2";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Sentbackfromapprovalauthority, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }

    }

    protected bool Approval2_ddlIsApproved2_SelectedValue_3()
    {
        // ' For Second Approval Cancelled
        Result rst;
        txtSendTo.Text = ddlPreparedBy.SelectedValue;
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Initiator";
        RoutingReason = 27;
        Activity_Type_ID = 21;
        PendingActionEmail = "Cancelled BPO";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        ddlIsddlApproval.SelectedValue = "0";
        rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["AMRID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Disapprovedfromapprovalauthorit, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }

    }

    protected bool Approval3_ddlIsApproved3_SelectedValue_1()
    {
        // ' For Third Approval
        txtSendTo.Text = User.Identity.Name;
        Routing = "for BPO Approval 4";
        PendingActionEmail = "Approval 4";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Blanket Purchase Order";
        RoutingReason = 4;
        Activity_Type_ID = 3;
        ddlIsddlApproval3.SelectedValue = "1";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        return true;
    }

    protected bool Approval3_ddlIsApproved3_SelectedValue_2()
    {
        // ' For Third Approval Sent to Initiator
        Result rst;
        txtSendTo.Text = User.Identity.Name;
        Routing = "Sent Back to Initiator";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        PendingActionEmail = "Modification";
        EmailRole = "Blanket Purchase Order";
        RoutingReason = 10;
        Activity_Type_ID = 17;
        ddlIsddlApproval3.SelectedValue = "2";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            RemoveSessions();
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Sentbackfromapprovalauthority, false);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }

    }

    protected bool Approval3_ddlIsApproved3_SelectedValue_3()
    {
        // ' For Third Approval Cancelled
        Result rst;
        txtSendTo.Text = ddlPreparedBy.SelectedValue;
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Initiator";
        RoutingReason = 27;
        PendingActionEmail = "Cancelled BPO";
        Activity_Type_ID = 21;
        ddlIsddlApproval3.SelectedValue = "0";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Disapprovedfromapprovalauthorit, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }

    }

    protected bool Approval4_ddlIsApproved4_SelectedValue_1()
    {
        // ' For Four Approval
        Routing = "for Supplier Approval";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        if ((EmailLastApproved == true))
        {
            PendingActionEmail = "Supplier Approval";
        }
        else
        {
            PendingActionEmail = "Approval 5";
        }

        EmailRole = "Blanket Purchase Order";
        RoutingReason = 5;
        Activity_Type_ID = 4;
        ddlIsddlApproval4.SelectedValue = "1";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        return true;
    }

    protected bool Approval4_ddlIsApproved4_SelectedValue_2()
    {
        // ' For Four Approval Sent to Initiator
        Result rst;
        txtSendTo.Text = User.Identity.Name;
        Routing = "Sent Back to Initiator";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        PendingActionEmail = "Modification";
        EmailRole = "Blanket Purchase Order";
        RoutingReason = 10;
        Activity_Type_ID = 17;
        ddlIsddlApproval4.SelectedValue = "2";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.SentBackForInitiator(Convert.ToInt32(Request.QueryString["BPOID"]), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Sentbackfromapprovalauthority, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been sent back to initiator for modification" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }

    }

    protected bool Approval4_ddlIsApproved4_SelectedValue_3()
    {
        // ' For Four Approval Cancelled
        Result rst;
        txtSendTo.Text = ddlPreparedBy.SelectedValue;
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "Initiator";
        RoutingReason = 27;
        Activity_Type_ID = 21;
        PendingActionEmail = "Cancelled BPO";
        ddlIsddlApproval4.SelectedValue = "0";
        if ((Request.QueryString["SentTo"] == User.Identity.Name))
        {
            btnSave.Visible = false;
            btnApproved.Visible = true;
            btnDisApproved.Visible = true;
            btnSentBack.Visible = true;
        }

        rst = this.CBO.UpdateStatusForCancelBPO(Convert.ToInt32(Request.QueryString["BPOID"]), ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, Session["UserType"].ToString());
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            txtSendTo.Text = Prepare_By_Employee_ID.Text;
            sendMail(txtBPOID.Text, Disapprovedfromapprovalauthorit, false);
            RemoveSessions();
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Blanket Purchase Order ID: " + (txtBPOID.Text.Trim() + (" has been cancelled" + ". \'); window.location.href=\'../../default4.aspx\'"))), true);
            return false;
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
            return true;
        }
    }

    #endregion


}