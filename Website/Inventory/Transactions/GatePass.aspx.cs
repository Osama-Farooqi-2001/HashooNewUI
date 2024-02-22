using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Data;
using Inventory.InventoryBOL;
using Security.SecurityBOL;
using System.Web.Services;
using System.Collections;
using InventoryData.BLL;
using System.Configuration;
using System.IO;
using Modules.Common;

public partial class Inventory_Transactions_GatePass : System.Web.UI.Page
{
    #region Declartion
    clsSetup _cls;
    GatePassBO objMRR;
    SqlConnection _myCnn;
    DataSet _myDs;
    SqlTransaction _myTrans;
    int GatePassFormID = 322;
    string Routing = String.Empty;
    string EmailRole = String.Empty;
    string EmailSentToName = String.Empty;
    int RoutingReason;
    int Activity_Type_ID;
    decimal TotalReceivingQuantity;
    int Sent_To = 0;
    bool IsItemCheckedOut = false;
    bool _IsLastApproval = false;
    bool _IsSequencedLastApproval = false;
    bool _IsSecondLastApproval = false;
    bool _IsThirdLastApproval = false;
    bool IsTransactionAlreadyLastApproved = false;
    int lastApprovalNumber = -1;
    int intvalReadyForCheckOut;
    int secondLastApprovalNumber = -1;
    bool _itemCheckIn = false;
    string CompanyName = string.Empty;
    string ApprovalActionTxt = "The Gate Pass is pending in your bucket for necessary approval. Details are as follows:";
    string FinalApprovalActionTxt = "Your article opening request has been approved and the article has been added in P2P System. Details are as follows:";
    string DisapprovedActionTxt = "Your Gate Pass has been Disapproved. Details are as follows:";
    string SentBackActionTxt = "Your Gate Pass has been Sent back for modification. Details are as follows:";
    #endregion

    #region Procedure

    public DataTable CreateGPAttachmentDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("GatePassAttachmentId");
        dt.Columns.Add("AttachmentTypeId");
        dt.Columns.Add("AttachmentTypeName");
        dt.Columns.Add("Attachment");
        dt.Columns.Add("AttachmentRefNo");

        return dt;
    }
    public DataTable fillddlGPAttachmentType()
    {
        return (DataTable)Session["GPAttachmentTypeTable"];
    }
    public void LoadStartupData()
    {
        //fillddlRequiredForType();
        Result rst = objMRR.GetStartUpData(User.Identity.Name, Convert.ToString(ViewState["QueryString"]));
        if (Convert.ToBoolean(rst.IsSuccessful))
        {
            if ((rst.ResultSet.Tables.Count > 0))
            {
                lblProperty.Text = rst.ResultSet.Tables[0].Rows[0][0].ToString();
                lblPropertyID.Text = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                lblDepartment.Text = rst.ResultSet.Tables[0].Rows[0][2].ToString();
                lblDepartmentID.Text = rst.ResultSet.Tables[0].Rows[0][3].ToString();


                hdnRequestForDepartment.Value = rst.ResultSet.Tables[0].Rows[0][3].ToString();
                txtRequestForDepartment.Text = rst.ResultSet.Tables[0].Rows[0][2].ToString();

                DataTable dataddlReason = rst.ResultSet.Tables[5];
                if (!string.IsNullOrEmpty(ddlRFTypeID.SelectedValue))
                {
                    dataddlReason.DefaultView.RowFilter = "Issue_Type = '" + ddlRFTypeID.SelectedValue + "'";
                    dataddlReason = dataddlReason.DefaultView.ToTable();
                }
                else // first load empty
                {
                    dataddlReason = null;
                }
                ddlReason.DataSource = dataddlReason;
                ddlReason.DataTextField = "Name";
                ddlReason.DataValueField = "id";
                ddlReason.DataBind();
                //ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
                ddlReason.Enabled = false;

                Session["EmployeeORDepart"] = "S";
                HttpContext.Current.Session["RequiredSuppliers"] = rst.ResultSet.Tables[1];
                HttpContext.Current.Session["RequiredProperty"] = rst.ResultSet.Tables[4];
                HttpContext.Current.Session["RequiredOther"] = rst.ResultSet.Tables[6];

                Session["GPAttachmentTypeTable"] = rst.ResultSet.Tables[7];
            }
        }
    }
    private void fillDDL()
    {
        try
        {
            HttpContext.Current.Session["SuppliersList"] = Session["RequiredSuppliers"];
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
        }
    }
    private void CheckOnLastApprovalSequence()
    {
        Result rstSequencedLastApproval = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue);

        if (rstSequencedLastApproval.ResultSet.Tables[0].Rows.Count > 0)
        {
            _IsSequencedLastApproval = Convert.ToBoolean(rstSequencedLastApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
        }

        object SequenceOnLastApproval;

        if ((_IsSequencedLastApproval))
        {
            SequenceOnLastApproval = (Convert.ToInt32(ApprovalSequence_1.Text));
        }
        else
        {
            SequenceOnLastApproval = (Convert.ToInt32(ApprovalSequence_1.Text) + 1);
        }

        Result rstLastApprovalSequence = objMRR.GetLastApprovalSequence(Convert.ToInt32(SequenceOnLastApproval), txtTransactionID.Text);

        if (rstLastApprovalSequence.ResultSet.Tables[0].Rows.Count > 0)
        {
            //To Editable Quantity on Non-Returnable When User Pending Action Ready For Check Out.
            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))) && chkIsClosed.Checked == false && _IsSequencedLastApproval)
            {
                foreach (GridViewRow item in gvItemDetail.Rows)
                {
                    gvItemDetail.Enabled = true;
                    TextBox txtReceivedItemQuantityEdit = ((TextBox)(item.FindControl("txtReceivedItemQuantityEdit")));
                    TextBox txtItemQuantityEdit = ((TextBox)(item.FindControl("txtItemQuantityEdit")));
                    TextBox txtItemDescriptionEdit = ((TextBox)(item.FindControl("txtItemDescriptionEdit")));
                    Label lblBalanceQuantity = ((Label)(item.FindControl("lblBalanceQuantity")));

                    txtReceivedItemQuantityEdit.Enabled = false;
                    txtItemQuantityEdit.Enabled = true;
                    txtItemDescriptionEdit.Enabled = false;

                    txtTotalAmount.Enabled = true;

                    isClosed.Visible = false;
                    chkIsClosed.Visible = false;
                    chkIsClosed.Enabled = false;
                }
            }
        }

    }
    private void setDefaults()
    {
        this.ddlPreparedBy.Items.Clear();
        this.ddlPreparedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtPreparedDate.Text = string.Format("dd/MM/yyyy hh:mm tt", DateTime.Now);
        this.ddlPreparedBy.Enabled = true;
        txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
        txtGatePassDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
        txtTransactionID.ReadOnly = true;
    }
    private void OnCheckInButtonDisappear()
    {
        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && chkIsClosed.Checked == false)
        {
            Result rstFillData = objMRR.GetGatePassRequestData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.GetEmployeeID));

            IsItemCheckedOut = Convert.ToBoolean(rstFillData.ResultSet.Tables[0].Rows[0]["IsCheckedOut"]);

            if (IsItemCheckedOut)
            {
                btnApproved.Visible = true;
            }
            //if (hdnReadyForCheckOut.Value.Equals("39"))
            //{
            if (hdnLoggedInUserReasonId.Value.Equals(Convert.ToString(Convert.ToInt32(AMR_ROUTING_REASONS.ReadyforCheckout))))
            {
                btnApproved.Visible = true;
                btnDisApproved.Visible = true;
                btnSentBack.Visible = true;
            }
        }
        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))) && chkIsClosed.Checked == false)
        {
            Result rstSequencedLastApproval = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue);

            if (rstSequencedLastApproval.ResultSet.Tables[0].Rows.Count > 0)
            {
                _IsSequencedLastApproval = Convert.ToBoolean(rstSequencedLastApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
            }

            object SequenceOnLastApproval;

            if ((_IsSequencedLastApproval))
            {
                SequenceOnLastApproval = (Convert.ToInt32(ApprovalSequence_1.Text));
            }
            else
            {
                SequenceOnLastApproval = (Convert.ToInt32(ApprovalSequence_1.Text) + 1);
            }

            Result rstLastApprovalSequence = objMRR.GetLastApprovalSequence(Convert.ToInt32(SequenceOnLastApproval), txtTransactionID.Text);
            if (rstLastApprovalSequence.ResultSet.Tables[0].Rows.Count > 0)
            {
                if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))) && chkIsClosed.Checked == false && _IsSequencedLastApproval)
                {

                    btnApproved.Visible = true;
                    btnDisApproved.Visible = true;
                    btnSentBack.Visible = true;
                }
            }

        }
    }
    private void sendMail(string Transaction_ID, string EmailTo, string ActionText)
    {
        try
        {
            string Subject = string.Empty;
            string Prefix = AppUtility.SelectedCompanyID;
            if ((Prefix == "1"))
                CompanyName = "Pakistan Services Limited";
            else
                CompanyName = "Hashwani Hotels Limited";

            string[] MailBody = new string[17];

            EmailFormating EmailFormating = new EmailFormating();

            Subject = "P2P-Gate Pass ID:" + Transaction_ID;
            MailBody[0] = "Respected User,";
            MailBody[1] = ActionText.ToString().Trim();

            MailBody[2] = "HO / Property,";
            MailBody[3] = lblProperty.Text;

            MailBody[4] = "Department,";
            MailBody[5] = lblDepartment.Text;

            MailBody[6] = "Gate Pass ID: ";
            MailBody[7] = Transaction_ID;

            MailBody[8] = "Issue To: ";
            MailBody[9] = txtIssueTo.Text;

            MailBody[10] = "Reason: ";
            MailBody[11] = ddlReason.SelectedItem.Text;

            MailBody[12] = "Expected Return Date: ";
            MailBody[13] = txtExpectedReturndate.Text;

            MailBody[14] = "Actual Return Date: ";
            MailBody[15] = txtActualReturnDate.Text;

            MailBody[16] = "Please click following link to view details of Gate Pass:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";

            EmailFormating.SendEmail(EmailTo, Subject, MailBody, 11, string.Empty, Transaction_ID.ToString().Trim());
            //AOBO.InsertEmailLogs(FormID, Transaction_ID, Convert.ToInt32(AppUtility.GetEmployeeID), EmailTo, 'E', 'E');
        }
        catch (Exception ex)
        {
            lblerror.Text = "SMTP problem , email is not sent!";
        }
    }
    private void txtClear()
    {
        txtTransactionID.Text = "";
        ddlRFTypeID.SelectedIndex = 0;
        txtCheckedDate.Text = "";
        txtApprovedDate.Text = "";
        txtReceivedDate.Text = "";
        setDefaults();
    }
    private void setInputEnabled(bool _value)
    {
        this.gvItemDetail.Columns[0].Visible = _value;
        this.gvItemDetail.ShowFooter = _value;
        this.gvItemDetail.Enabled = _value;

        this.gvAttachmentDetail.Columns[0].Visible = _value;
        this.gvAttachmentDetail.ShowFooter = _value;

        this.gvSourceDetail.Columns[0].Visible = _value;
        this.gvSourceDetail.ShowFooter = _value;
        this.gvSourceDetail.Enabled = _value;
        this.ddlRFTypeID.Enabled = _value;
        txtGatePassDate.ReadOnly = true;
        txtIssueTo.Enabled = _value;
        rblIsReturnable.Enabled = _value;
        ddlReason.Enabled = _value;
        txtPreparedDate.ReadOnly = true;
        ddlReceivedBy.Enabled = false;
        txtReceivedDate.ReadOnly = true;
        ddlPreparedBy.Enabled = false;
        ddlCheckedBy.Enabled = false;
        txtCheckedDate.ReadOnly = true;
        ddlApprovedBy.Enabled = false;
        txtApprovedDate.ReadOnly = true;
        revMRRDate.Enabled = false;
        rfvMRRDate.Enabled = false;
        rfvRFTypeID.Enabled = false;
        rfvTransactionID.Enabled = false;
        rfvPreparedBy.Enabled = false;
        revPreparedDate.Enabled = false;
        rfvPreparedDate.Enabled = false;
        txtGatePassInstructions.Enabled = _value;
        txtExpectedReturndate.Enabled = _value;
        txtRequestForDepartment.Enabled = _value;
        imgExpectedReturndate.Visible = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);

    }
    private void VisibleApprovals(bool Visibility)
    {
        dvApprovals.Visible = Visibility;
    }
    private void fillGVSource(DataTable _dt)
    {
        this.gvSourceDetail.Visible = (ddlRFTypeID.SelectedValue == "O") ? false : true;
        this.gvSourceDetail.ShowFooter = ((ViewState["RecFound"].ToString() == "0" || hdnIsEditable.Value == "1") ? true : ((Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)) ? true : false));
        if ((_dt.Rows.Count == 0) || (_dt.Rows.Count == 1 && string.IsNullOrEmpty(_dt.Rows[0]["Issue_Name"].ToString())))
        {
            _dt.Rows.Add(_dt.NewRow());
            this.gvSourceDetail.DataSource = _dt;
            this.gvSourceDetail.DataBind();
            this.gvSourceDetail.Rows[0].Visible = false;
            this.gvSourceDetail.Rows[0].Controls.Clear();
            this.gvSourceDetail.Rows[0].Cells.Clear();
        }
        else
        {
            _dt = _dt.AsEnumerable()
                    .GroupBy(x => x.Field<string>("Issue_Name"))
                    .Select(y => y.First())
                    .CopyToDataTable();
            this.gvSourceDetail.DataSource = _dt;
            this.gvSourceDetail.DataBind();
            //this.gvSourceDetail.Rows[0].Visible = false;
            //this.gvSourceDetail.Rows[0].Controls.Clear();
            //this.gvSourceDetail.Rows[0].Cells.Clear();
            btnAddItem.Visible = ((ViewState["RecFound"].ToString() == "0" || hdnIsEditable.Value == "1") ? true : ((Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)) ? true : false));
        }
        //this.gvSourceDetail.ShowFooter = true;
        Session[(this.txtTransactionID.Text + "SourceDetailTable")] = _dt;
    }
    private void fillGVMRRItem(DataTable _dt)
    {
        this.gvItemDetail.Visible = true;
        this.gvItemDetail.ShowFooter = ((ViewState["RecFound"].ToString() == "0" || hdnIsEditable.Value == "1") ? true : ((Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)) ? true : false));
        if ((_dt.Rows.Count == 0) || (_dt.Rows.Count == 1 && string.IsNullOrEmpty(_dt.Rows[0]["Item_ID"].ToString())))
        {
            _dt.Rows.Add(_dt.NewRow());
            this.gvItemDetail.DataSource = _dt;
            this.gvItemDetail.DataBind();
            this.gvItemDetail.Rows[0].Visible = false;
            this.gvItemDetail.Rows[0].Controls.Clear();
            this.gvItemDetail.Rows[0].Cells.Clear();

            lbtCountofItems.Text = "0";
            lbtQuantityofItems.Text = "0";
        }
        else
        {
            _dt = _dt.AsEnumerable()
                     .GroupBy(x => x.Field<string>("Item_ID"))
                     .Select(y => y.First())
                     .CopyToDataTable();
            this.gvItemDetail.DataSource = _dt;
            this.gvItemDetail.DataBind();
            decimal quantity = _dt.AsEnumerable().Select(x => Convert.ToDecimal(x["Quantity"])).Sum();
            lbtQuantityofItems.Text = quantity.ToString();
            lbtCountofItems.Text = gvItemDetail.Rows.Count.ToString();
        }

        ViewState["CatalogItemDetailID"] = _dt.Rows[_dt.Rows.Count - 1]["SNO"];

        if (string.IsNullOrEmpty(ViewState["CatalogItemDetailID"].ToString()))
        {
            ViewState["CatalogItemDetailID"] = 0;
        }

        //this.gvItemDetail.ShowFooter = true;
        Session[(this.txtTransactionID.Text + "TempItemDetail")] = _dt;
    }
    private void ReturnableNonReturbale()
    {
        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
        {
            lblExpectedReturndate.Visible = true;
            txtExpectedReturndate.Visible = true;
            imgExpectedReturndate.Visible = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);
            rfvExpectedReturndate.Enabled = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);

            lblTotalAmount.Visible = false;
            txtTotalAmount.Visible = false;
            txtTotalAmount.Text = string.Empty;

            lblActualreturndate.Visible = false;
            txtActualReturnDate.Visible = false;
            imgActualReturnDate.Visible = false;
            rfvActualReturnDate.Enabled = false;
        }
        else
        {
            lblExpectedReturndate.Visible = false;
            txtExpectedReturndate.Visible = false;
            imgExpectedReturndate.Visible = false;
            rfvExpectedReturndate.Enabled = false;

            lblTotalAmount.Visible = true;
            txtTotalAmount.Visible = true;

            lblActualreturndate.Visible = false;
            txtActualReturnDate.Visible = false;
            imgActualReturnDate.Visible = false;
            rfvActualReturnDate.Enabled = false;
        }

        ItemDetailFillUnfill();
    }
    private void ItemDetailFillUnfill()
    {
        if (hdnCloneGatePass.Value.Equals("1"))
        {
            DataTable dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

            if (dt == null || dt.Rows.Count == 0)
            {
                dt = CreateMRRItemDetailTable();
            }

            fillGVMRRItem(dt);
        }
    }
    private void fillData()
    {
        Result rst = new Result();
        try
        {
            this.rfvTransactionID.Enabled = true;

            rst = objMRR.GetGatePassRequestData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.GetEmployeeID));

            IsTransactionAlreadyLastApproved = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Last_Approved"]);
            IsItemCheckedOut = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["IsCheckedOut"]);
            lbtnRef.Visible = true;
            chkIsClosed.Checked = Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Closed"]);

            if (rst.ResultSet.Tables[4].Rows.Count > 0)
            {
                lastApprovalNumber = Convert.ToInt32(rst.ResultSet.Tables[4].Rows[0]["lastApproval"]);
                hdnItemOut.Value = Convert.ToString(rst.ResultSet.Tables[4].Rows[0]["lastApproval"]);
                secondLastApprovalNumber = Convert.ToInt32(rst.ResultSet.Tables[4].Rows[0]["secondLastApproval"]);
                hdnLoggedInUserReasonId.Value = Convert.ToString(rst.ResultSet.Tables[4].Rows[0]["CurrentUserReasonId"]);
            }

            if (rst.ResultSet.Tables[5].Rows.Count > 0)
            {
                isLastSentToLogedInUser.Value = rst.ResultSet.Tables[5].Rows[0]["isLastSentToLogedInUser"].ToString();
            }

            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                txtTransactionID.Text = rst.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString();
                txtGatePassDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Created_Date"]);
                if ((rst.ResultSet.Tables[0].Rows[0]["Created_By_ID"] != ""))
                {
                    ViewState["PreparedName"] = rst.ResultSet.Tables[0].Rows[0]["Make_Name"];
                    ddlPreparedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Make_Name"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Make_Name"].ToString()));
                }

                txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Created_Date"]);
                ddlRFTypeID.SelectedValue = (rst.ResultSet.Tables[0].Rows[0].IsNull("Issue_Type") ? "S" : rst.ResultSet.Tables[0].Rows[0]["Issue_Type"].ToString().Trim());
                this.LoadStartupData();

                hdnRequestForDepartment.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["RequestForDepartment"]);
                txtRequestForDepartment.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Requested_For_Department_Name"]);


                //if (hdnDepartmentId.Value.Equals("49") && lblPropertyID.Text.Equals(rst.ResultSet.Tables[0].Rows[0]["Property_ID"].ToString()))
                //{

                lblProperty.Text = rst.ResultSet.Tables[0].Rows[0]["Property_Name"].ToString();
                lblPropertyID.Text = rst.ResultSet.Tables[0].Rows[0]["Property_ID"].ToString();
                lblDepartment.Text = rst.ResultSet.Tables[0].Rows[0]["Requested_By_Department_Name"].ToString();
                lblDepartmentID.Text = rst.ResultSet.Tables[0].Rows[0]["Department_ID"].ToString();
                rblIsReturnable.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Is_Returnable"].ToString() == "False" ? "0" : "1";

                if (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                {
                    lblTotalAmount.Visible = true;
                    txtTotalAmount.Visible = true;
                    txtTotalAmount.Enabled = false;

                    txtTotalAmount.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["TotalAmount"]);
                }

                ddlReason.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Gatepass_Reason_ID"].ToString();
                txtIssueTo.Text = rst.ResultSet.Tables[0].Rows[0]["Required_For"].ToString();
                hdnIssueToID.Value = rst.ResultSet.Tables[0].Rows[0]["Issue_To_ID"].ToString();
                Sent_To = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["Created_By_ID"]);
                hdnCreatedById.Value = Sent_To.ToString();
                txtActualReturnDate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Actual_Return_Date"]).ToString();
                txtExpectedReturndate.Text = string.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables[0].Rows[0]["Expected_Return_Date"]).ToString();

                if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                {
                    lblExpectedReturndate.Visible = true;
                    txtExpectedReturndate.Visible = true;
                    imgExpectedReturndate.Visible = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);
                    rfvExpectedReturndate.Enabled = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);
                }
                else
                {
                    lblExpectedReturndate.Visible = false;
                    txtExpectedReturndate.Visible = false;
                    imgExpectedReturndate.Visible = false;
                    rfvExpectedReturndate.Enabled = false;
                }

                txtGatePassInstructions.Text = rst.ResultSet.Tables[0].Rows[0]["Gatepass_Instructions"].ToString();
                hdnIsClosed.Value = (Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Closed"])) ? "1" : "0";
                hdnActive.Value = (Convert.ToBoolean(rst.ResultSet.Tables[0].Rows[0]["Is_Active"])) ? "1" : "0";

                #region Approvals Tab

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval1_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 1) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 1) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 1) ? "(Item check-out)" : itemInOutTxt;

                    if (!string.IsNullOrEmpty((rst.ResultSet.Tables[0].Rows[0]["Approval1_By_ID"].ToString().Trim())))
                    {
                        ddlCheckedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString()));
                        ddlCheckedBy.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval1Name"].ToString();
                        txtCheckedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval1_Date"]);
                        lblApprovedBy1.Text = ("Approval 1 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_1"]);
                        ddlCheckedBy.Visible = true;
                        txtCheckedDate.Visible = true;
                        lblApprovedBy1.Visible = true;
                        this.lblStatusApproved1.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy1.Text = ("Approval 1 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval2_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 2) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 2) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 2) ? "(Item check-out)" : itemInOutTxt;


                    if (!string.IsNullOrEmpty((rst.ResultSet.Tables[0].Rows[0]["Approval2_By_ID"].ToString().Trim())))
                    {
                        ddlApprovedBy.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString(), rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString()));
                        ddlApprovedBy.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval2Name"].ToString();
                        txtApprovedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval2_Date"]);
                        lblApprovedBy2.Text = ("Approval 2 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_2"]);

                        ddlApprovedBy.Visible = true;
                        txtApprovedDate.Visible = true;
                        lblApprovedBy2.Visible = true;
                        this.lblStatusApproved2.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy2.Text = ("Approval 2 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }


                if ((rst.ResultSet.Tables[0].Rows[0]["Approval3_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 3) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 3) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 3) ? "(Item check-out)" : itemInOutTxt;



                    if (!string.IsNullOrEmpty(rst.ResultSet.Tables[0].Rows[0]["Approval3_By_ID"].ToString().Trim()))
                    {
                        ddlApprovedBy3.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim()));
                        ddlApprovedBy3.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval3Name"].ToString().Trim();
                        txtApprovedDate3.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval3_Date"]);
                        lblApprovedBy3.Text = ("Approval 3 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_3"]);

                        ddlApprovedBy3.Visible = true;
                        txtApprovedDate3.Visible = true;
                        lblApprovedBy3.Visible = true;
                        this.lblStatusApproved3.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy3.Text = ("Approval 3 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }


                if ((rst.ResultSet.Tables[0].Rows[0]["Approval4_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 4) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 4) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 4) ? "(Item check-out)" : itemInOutTxt;


                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval4_By_ID"].ToString()))
                    {
                        ddlApprovedBy4.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim()));
                        ddlApprovedBy4.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval4Name"].ToString().Trim();
                        txtApprovedDate4.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval4_Date"]);
                        lblApprovedBy4.Text = ("Approval 4 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_4"]);

                        ddlApprovedBy4.Visible = true;
                        txtApprovedDate4.Visible = true;
                        lblApprovedBy4.Visible = true;
                        this.lblStatusApproved4.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy4.Text = ("Approval 4 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }


                if ((rst.ResultSet.Tables[0].Rows[0]["Approval5_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 5) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 5) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 5) ? "(Item check-out)" : itemInOutTxt;



                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval5_By_ID"].ToString()))
                    {
                        ddlApprovedBy5.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval5Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval5Name"].ToString().Trim()));
                        ddlApprovedBy5.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval5Name"].ToString().Trim();
                        txtApprovedDate5.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval5_Date"]);
                        lblApprovedBy5.Text = ("Approval 5 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_5"]);

                        ddlApprovedBy5.Visible = true;
                        txtApprovedDate5.Visible = true;
                        lblApprovedBy5.Visible = true;
                        this.lblStatusApproved5.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy5.Text = ("Approval 5 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval6_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 6) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 6) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 6) ? "(Item check-out)" : itemInOutTxt;

                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval6_By_ID"].ToString()))
                    {
                        ddlApprovedBy6.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval6Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval6Name"].ToString().Trim()));
                        ddlApprovedBy6.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval6Name"].ToString().Trim();
                        txtApprovedDate6.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval6_Date"]);
                        lblApprovedBy6.Text = ("Approval 6 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_6"]);

                        ddlApprovedBy6.Visible = true;
                        txtApprovedDate6.Visible = true;
                        lblApprovedBy6.Visible = true;
                        this.lblStatusApproved6.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy6.Text = ("Approval 6 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval7_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 7) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 7) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 7) ? "(Item check-out)" : itemInOutTxt;

                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval7_By_ID"].ToString()))
                    {
                        ddlApprovedBy7.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval7Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval7Name"].ToString().Trim()));
                        ddlApprovedBy7.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval7Name"].ToString().Trim();
                        txtApprovedDate7.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval7_Date"]);
                        lblApprovedBy7.Text = ("Approval 7 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_7"]);

                        ddlApprovedBy7.Visible = true;
                        txtApprovedDate7.Visible = true;
                        lblApprovedBy7.Visible = true;
                        this.lblStatusApproved7.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy7.Text = ("Approval 7 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval8_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 8) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 8) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 8) ? "(Item check-out)" : itemInOutTxt;

                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval8_By_ID"].ToString()))
                    {
                        ddlApprovedBy8.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval8Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval8Name"].ToString().Trim()));
                        ddlApprovedBy8.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval8Name"].ToString().Trim();
                        txtApprovedDate8.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval8_Date"]);
                        lblApprovedBy8.Text = ("Approval 8 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_8"]);

                        ddlApprovedBy8.Visible = true;
                        txtApprovedDate8.Visible = true;
                        lblApprovedBy8.Visible = true;
                        this.lblStatusApproved8.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy8.Text = ("Approval 8 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval9_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 9) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 9) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 9) ? "(Item check-out)" : itemInOutTxt;


                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval9_By_ID"].ToString()))
                    {
                        ddlApprovedBy9.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval9Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval9Name"].ToString().Trim()));
                        ddlApprovedBy9.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval9Name"].ToString().Trim();
                        txtApprovedDate9.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval9_Date"]);
                        lblApprovedBy9.Text = ("Approval 9 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_9"]);

                        ddlApprovedBy9.Visible = true;
                        txtApprovedDate9.Visible = true;
                        lblApprovedBy9.Visible = true;
                        this.lblStatusApproved9.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy9.Text = ("Approval 9 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                if ((rst.ResultSet.Tables[0].Rows[0]["Approval10_By_ID"]) != string.Empty)
                {
                    string itemInOutTxt = "";
                    itemInOutTxt = (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 10) ? "(Item check-in)" : ((rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && secondLastApprovalNumber == 10) ? "(Item check-out)" : "");
                    itemInOutTxt = (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == 10) ? "(Item check-out)" : itemInOutTxt;



                    if (!string.IsNullOrWhiteSpace(rst.ResultSet.Tables[0].Rows[0]["Approval10_By_ID"].ToString()))
                    {
                        ddlApprovedBy10.Items.Add(new ListItem(rst.ResultSet.Tables[0].Rows[0]["Approval10Name"].ToString().Trim(), rst.ResultSet.Tables[0].Rows[0]["Approval10Name"].ToString().Trim()));
                        ddlApprovedBy10.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Approval10Name"].ToString().Trim();
                        txtApprovedDate10.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[0].Rows[0]["Approval10_Date"]);
                        lblApprovedBy10.Text = ("Approval 10 " + itemInOutTxt + " By " + rst.ResultSet.Tables[0].Rows[0]["Designation_Approval_10"]);

                        ddlApprovedBy10.Visible = true;
                        txtApprovedDate10.Visible = true;
                        lblApprovedBy10.Visible = true;
                        this.lblStatusApproved10.Text = "Approved";
                    }
                    else
                    {
                        lblApprovedBy10.Text = ("Approval 10 " + itemInOutTxt + " By " + AppUtility.GetEmployeeDesignation);
                    }
                }

                #endregion

                int SACount = rst.ResultSet.Tables[3].Rows.Count;
                if (hdnActive.Value == "0" && SACount > 0) // show for disapproved
                {
                    string disapprovedBy = rst.ResultSet.Tables[3].Rows[SACount - 1]["User_ID"].ToString();
                    string disapprovedDate = string.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables[3].Rows[SACount - 1]["Sent_Date"]);
                    if (!string.IsNullOrEmpty(disapprovedBy))
                    {
                        ddlDisapproved.Items.Add(new ListItem(disapprovedBy, disapprovedBy));
                        ddlDisapproved.SelectedValue = disapprovedBy;
                        txtDisapproved.Text = disapprovedDate;
                        lblDisapproved.Text = ("Disapproved By ");
                        this.lblStatusDisapproved.Text = "Disapproved";

                        ddlDisapproved.Visible = true;
                        txtDisapproved.Visible = true;
                        lblDisapproved.Visible = true;
                    }
                }
                Session["EmployeeORDepart"] = rst.ResultSet.Tables[0].Rows[0]["Issue_Type"];
                ViewState["RecFound"] = "1";
                txtTransactionID.ReadOnly = true;
                this.fillGVSource(rst.ResultSet.Tables[1]);
                this.fillGVMRRItem(rst.ResultSet.Tables[2]);

                Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")] = rst.ResultSet.Tables[6];
                this.LoadGPAttachmentDetail((DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")]);

                this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = false;
                this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = false;
                this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = false;

                if (chkIsClosed.Checked)
                {
                    chkIsClosed.Visible = true;
                    isClosed.Visible = true;
                    chkIsClosed.Enabled = false;

                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                    {
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = true;
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = false;
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = true;
                    }
                }

                //For Loggedin User From GatePassManualRights Table Closed Check Enabled For Them By Zuhair 16-10-2023
                hdnDepartmentId.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["ClosingManualRights"]);

                if (hdnDepartmentId.Value.Equals("1"))
                {
                    if (chkIsClosed.Checked)
                    {
                        chkIsClosed.Visible = true;
                        isClosed.Visible = true;
                        chkIsClosed.Enabled = false;
                    }
                    else
                    {
                        chkIsClosed.Visible = true;
                        isClosed.Visible = true;
                        chkIsClosed.Enabled = true;
                        btnSave.Visible = true;
                    }

                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                    {
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = true;
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = false;
                        this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = true;
                    }
                }

                Result rstIsCheckout = objMRR.GetHistoryGatePassData(Convert.ToInt32(ViewState["QueryString"]), Convert.ToInt32(AppUtility.GetEmployeeID));
                if (rstIsCheckout.ResultSet.Tables[0].Rows.Count > 0)
                {
                    gvHistory.DataSource = rstIsCheckout.ResultSet.Tables[0];
                    gvHistory.DataBind();
                    pnlCollapsible_HistoryItemDetails.Visible = true;
                    pnlHistoryItemDetails.Visible = true;
                }

                //To Editable Row of Item Recieved While Check-in

                if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.CheckIn))) || (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.PartialCheckIn))))
                {
                    foreach (GridViewRow item in gvItemDetail.Rows)
                    {
                        gvItemDetail.Enabled = true;
                        TextBox txtReceivedItemQuantityEdit = ((TextBox)(item.FindControl("txtReceivedItemQuantityEdit")));
                        TextBox txtItemQuantityEdit = ((TextBox)(item.FindControl("txtItemQuantityEdit")));
                        TextBox txtItemDescriptionEdit = ((TextBox)(item.FindControl("txtItemDescriptionEdit")));
                        Label lblBalanceQuantity = ((Label)(item.FindControl("lblBalanceQuantity")));

                        txtReceivedItemQuantityEdit.Enabled = true;
                        txtItemQuantityEdit.Enabled = false;
                        txtItemDescriptionEdit.Enabled = false;

                        isClosed.Visible = true;
                        chkIsClosed.Visible = true;
                        chkIsClosed.Enabled = true;

                        if (lblBalanceQuantity.Text.Equals("0.00") || lblBalanceQuantity.Text.Equals("0.00"))
                        {
                            txtReceivedItemQuantityEdit.Enabled = false;
                        }
                    }

                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = true;
                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = true;
                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = true;

                }

                //To Editable Quantity on Returnable When User Pending Action Ready For Check Out.
                if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && !IsItemCheckedOut && chkIsClosed.Checked == false && Convert.ToInt32(hdnLoggedInUserReasonId.Value.Equals(string.Empty) ? 0 : Convert.ToInt32(hdnLoggedInUserReasonId.Value)) == (int)AMR_ROUTING_REASONS.ReadyforCheckout)
                {
                    foreach (GridViewRow item in gvItemDetail.Rows)
                    {
                        gvItemDetail.Enabled = true;
                        TextBox txtReceivedItemQuantityEdit = ((TextBox)(item.FindControl("txtReceivedItemQuantityEdit")));
                        TextBox txtItemQuantityEdit = ((TextBox)(item.FindControl("txtItemQuantityEdit")));
                        TextBox txtItemDescriptionEdit = ((TextBox)(item.FindControl("txtItemDescriptionEdit")));
                        Label lblBalanceQuantity = ((Label)(item.FindControl("lblBalanceQuantity")));

                        txtReceivedItemQuantityEdit.Enabled = false;
                        txtItemQuantityEdit.Enabled = true;
                        txtItemDescriptionEdit.Enabled = false;

                        isClosed.Visible = false;
                        chkIsClosed.Visible = false;
                        chkIsClosed.Enabled = false;
                    }
                }


                this.gvForwardSummary.DataSource = rst.ResultSet.Tables[3];
                this.gvForwardSummary.DataBind();
            }
            else
            {
                Alert.Show("The record does not exist!");
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void RemoveSession()
    {
        // ' Remove All Session Value into All Session Variable
        Session["RequiredEmployees"] = null;
        Session["RequiredDepartments"] = null;
        Session["EmployeeORDepart"] = null;
        Session[(this.txtTransactionID.Text + "TempItemDetail")] = null;
        Session[(this.txtTransactionID.Text + "SourceDetailTable")] = null;
    }
    private void fillDGMRRDetail2()
    {
        DataTable _dt;
        // If Me.txtReceivedBy.Text.Length > 0 Then
        _dt = _cls.QueryTable(("select i.Transaction_ID, d.Description Document_Name from issue_master i,inventory_setup_form_master " +
            "d where i.Document_ID = d.Form_ID and i.External_Ref_No1=\'"
                        + (txtTransactionID.Text + "\'")));
        // NEW
        // _dt = _cls.QueryTable("select i.Transaction_ID, d.Description Document_Name from issue_master i,SECURITY_FORMS d where i.Document_ID = d.Form_ID and i.External_Ref_No1='" & txtTransactionID.Text & "'")
        if ((_dt.Rows.Count > 0))
        {
            dgMRRDetail2.DataSource = _dt;
            dgMRRDetail2.DataMember = _dt.TableName;
            dgMRRDetail2.DataBind();
        }
    }
    private bool IsRowValid(GridViewRow row)
    {
        DataTable dt = (DataTable)Session[(this.txtTransactionID.Text + "TempItemDetail")];
        DataRow[] dr = dt.Select(("SNO =\'" + (row.Cells[1].Text + "\'")));
        if ((dr.Length == 0))
        {
            return true;
            // TODO: Exit Function: Warning!!! Need to return the value
        }

        TextBox txtItemQuantity = ((TextBox)(row.FindControl("txtItemQuantityEdit")));
        RequiredFieldValidator rfvItemQuantity = ((RequiredFieldValidator)(row.FindControl("rfvItemQuantityEdit")));
        rfvItemQuantity.Enabled = true;
        Page.Validate();
        if ((Page.IsValid == true))
        {
            // set data into row
            dr[0]["SNO"] = row.Cells[1].Text;
            dr[0]["Quantity"] = decimal.Parse(txtItemQuantity.Text.ToString());
            return true;
        }

        return false;
    }
    private bool SaveItemRecord()
    {
        string _RetVal;
        string[] _ReturnValue;
        ArrayList param = new ArrayList();
        ArrayList paramValues = new ArrayList();
        try
        {
            if (!(Session[(this.txtTransactionID.Text + "TempItemDetail")] == null))
            {
                //  Verify whther Item detail exists
                // fetch data from Grid controls
                foreach (GridViewRow row in this.gvItemDetail.Rows)
                {
                    if (!IsRowValid(row))
                    {
                        return false;
                        // TODO: Exit Function: Warning!!! Need to return the value
                    }
                }

                // _myCnn.Open()
                // _myTrans = _myCnn.BeginTransaction
                // First delete all items from DB
                param.Add("Transaction_ID");
                paramValues.Add(this.txtTransactionID.Text);
                _RetVal = _cls.InsertSP(_myCnn, _myTrans, "SP_MRR_ITEM_DETAIL_DELETE", param, paramValues);
                _ReturnValue = _RetVal.Split(';');
                if ((_ReturnValue[0] == "0"))
                {
                    lblerror.Text = _ReturnValue[1];
                    _myTrans.Rollback();
                    return false;
                }

                DataTable dt = (DataTable)Session[this.txtTransactionID.Text + "TempItemDetail"];
                if (dt.Rows[0].IsNull(0))
                {
                    return true;
                    // TODO: Exit Function: Warning!!! Need to return the value
                }

                foreach (DataRow row in dt.Rows)
                {
                    param.Clear();
                    paramValues.Clear();
                    param.Add("Transaction_ID");
                    paramValues.Add(this.txtTransactionID.Text);
                    param.Add("Item_ID");
                    paramValues.Add(row["Item_ID"]);
                    param.Add("Quantity");
                    paramValues.Add(row["Quantity"]);
                    param.Add("Description");
                    paramValues.Add(row["Description"]);
                    _RetVal = _cls.InsertSP(_myCnn, _myTrans, "SP_MRR_ITEM_DETAIL_INSERT", param, paramValues);
                    _ReturnValue = _RetVal.Split(';');
                    if ((_ReturnValue[0] == "0"))
                    {
                        lblerror.Text = _ReturnValue[1];
                        _myTrans.Rollback();
                        return false;
                    }
                }
                //  _myTrans.Commit()
                return true;
            }
            return true;
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
            return false;
        }
    }
    public DataTable CreateSourceTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Issue_ID");
        dt.Columns.Add("Issue_Name");
        dt.Columns.Add("Required_For");
        Session[txtTransactionID.Text.Trim() + "SourceDetailTable"] = dt;
        return dt;
    }
    public DataTable CreateMRRItemDetailTable()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("SNO");
        dt.Columns.Add("Item_ID");
        dt.Columns.Add("Item_Name");
        dt.Columns.Add("Serial_No");
        dt.Columns.Add("Quantity");
        dt.Columns.Add("IssueQuantity");
        dt.Columns.Add("Pre_Receive_Quantity");
        dt.Columns.Add("ReceivedQuantity");
        dt.Columns.Add("Is_IN");
        dt.Columns.Add("IN_ID");
        dt.Columns.Add("Description");
        dt.Columns.Add("Balance_Quantity");
        dt.Columns.Add("Measurement_Type");
        Session[(this.txtTransactionID.Text + "TempItemDetail")] = dt;
        return dt;
    }
    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/"
                        + (sp[0] + ("/" + sp[2])))));
    }
    public void LoadGPAttachmentDetail(DataTable dtAMRAttachment)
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
            if ((ddlPreparedBy.SelectedValue == User.Identity.Name) && ((Request.QueryString["SentTo"].Contains(User.Identity.Name)) && (Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue))))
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

            //if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.CheckIn))) || (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.PartialCheckIn))))
            //{
            //    this.gvAttachmentDetail.ShowFooter = true;
            //}

            ////To Editable Quantity on Returnable When User Pending Action Ready For Check Out.
            //if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && !IsItemCheckedOut && chkIsClosed.Checked == false && Convert.ToInt32(hdnLoggedInUserReasonId.Value.Equals(string.Empty) ? 0 : Convert.ToInt32(hdnLoggedInUserReasonId.Value)) == (int)AMR_ROUTING_REASONS.ReadyforCheckout)
            //{
            //    this.gvAttachmentDetail.ShowFooter = true;
            //}
        }

        ViewState["GPAttachmentDetailID"] = dtAMRAttachment.Rows[dtAMRAttachment.Rows.Count - 1]["GatePassAttachmentId"];

        if (string.IsNullOrEmpty(ViewState["GPAttachmentDetailID"].ToString()))
        {
            ViewState["GPAttachmentDetailID"] = 0;
        }
    }
    public void AttachmentColumnFooterDisable(bool Status)
    {
        this.gvAttachmentDetail.Columns[0].Visible = Status;
        this.gvAttachmentDetail.ShowFooter = Status;
    }
    private void HideAttachmentDeleteOption()
    {
        if (gvAttachmentDetail.Rows.Count > 0)
        {
            if (!string.IsNullOrWhiteSpace(Convert.ToString(ViewState["FileName"])))
            {
            foreach (GridViewRow fdr in gvAttachmentDetail.Rows)
            {
                LinkButton btnAttachmentDel = ((LinkButton)(fdr.FindControl("btnAttachmentDel")));
                btnAttachmentDel.Visible = false;
            }
            }
        }
    }
    #endregion

    #region Events

    protected void Page_Load(object sender, EventArgs e)
    {
        DataTable _myTable = null;
        bool isHOD = false;
        try
        {
            // ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))
            ViewState["QueryString"] = Convert.ToString(Request.QueryString["GPID"]);

            hdnCompanyId.Value = AppUtility.SelectedCompanyID.ToString();
            _cls = new clsSetup();
            objMRR = new GatePassBO();
            _myCnn = new SqlConnection(Connections.INVENTORY);
            cxExpectedReturndate.StartDate = DateTime.Now;
            cxActualReturnDate.StartDate = DateTime.Now;
            if (!Page.IsPostBack)
            {
                ViewState["FileName"] = string.Empty;
                Session["UserName"] = User.Identity.Name;
                bool blnLogin = false;
                if ((Session["InventoryUserRights"] == null))
                {
                    // FROM MASTER SETUP
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Convert.ToInt32(Modules.Common.Modules.Inventory));
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InventoryUserRights"] = rst.ResultSet.Tables[0];
                            _myTable = ((DataTable)(Session["InventoryUserRights"]));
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
                    _myTable = ((DataTable)(Session["InventoryUserRights"]));
                }

                if (!blnLogin)
                {
                    Response.Write("<Script Language=JavaScript>alert(\'You are not allowed to access the page!\')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href=\'../default.aspx\'</Script>");
                    return;
                }

                setInputEnabled(false);
                if (ViewState["QueryString"] == "" || ViewState["QueryString"] == null)
                {
                    txtClear();
                    ViewState["RecFound"] = "0";
                    if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], GatePassFormID, "CanPrepare"))
                    {
                        Session[txtTransactionID.Text.Trim() + "SourceDetailTable"] = CreateSourceTable();
                        Session[(this.txtTransactionID.Text + "TempItemDetail")] = CreateMRRItemDetailTable();

                        setDefaults();
                        LoadStartupData();
                        VisibleApprovals(false);
                        setInputEnabled(true);
                        txtExpectedReturndate.Enabled = true;
                        btnGPTemplateClone.Visible = true;
                        Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")] = CreateGPAttachmentDetailTable();
                        LoadGPAttachmentDetail(Session["GPAttachmentDetailTable"] as DataTable);
                    }
                }
                else
                {
                    this.pnlCollapsible_Approvals.Visible = true;
                    txtTransactionID.ReadOnly = true;
                    txtTransactionID.Visible = true;
                    lblGatePassID.Visible = true;
                    gvItemDetail.ShowFooter = false;
                    btnSave.Visible = true;
                    btnGPTemplateClone.Visible = false;
                    PanelGPClone.Visible = false;
                    mpClone.Hide();
                    if (UtilityMethods.IsRightAllowed((DataTable)Session["InventoryUserRights"], GatePassFormID))
                    {
                        DataRow[] rows;
                        rows = ((DataTable)(Session["InventoryUserRights"])).Select(("Form_ID=" + GatePassFormID.ToString()));
                        fillData();
                        if ((ddlPreparedBy.SelectedValue != User.Identity.Name))
                        {
                            VisibleApprovals(true);

                            //if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.CheckIn))) || (Convert.ToInt32(hdnLoggedInUserReasonId.Value).Equals(Convert.ToInt32(AMR_ROUTING_REASONS.PartialCheckIn))))
                            //{
                            //    HideAttachmentDeleteOption();
                            //    AttachmentColumnFooterDisable(true);
                            //}

                            ////To Editable Quantity on Returnable When User Pending Action Ready For Check Out.
                            //else if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && !IsItemCheckedOut && chkIsClosed.Checked == false && Convert.ToInt32(hdnLoggedInUserReasonId.Value.Equals(string.Empty) ? 0 : Convert.ToInt32(hdnLoggedInUserReasonId.Value)) == (int)AMR_ROUTING_REASONS.ReadyforCheckout)
                            //{
                            //    HideAttachmentDeleteOption();
                            //    AttachmentColumnFooterDisable(true);
                            //}

                            //else
                            //{
                                AttachmentColumnFooterDisable(false);
                            //}
                        }
                        else if (((ddlPreparedBy.SelectedValue == User.Identity.Name) && ((ddlCheckedBy.Items.Count != 0) || ((ddlApprovedBy.Items.Count != 0) || (ddlApprovedBy3.Items.Count != 0) || (ddlDisapproved.Items.Count != 0)))))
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
                        if (((ddlCheckedBy.Items.Count == 0 && hdnActive.Value != "0") && ((ddlApprovedBy.Items.Count == 0) && ((ddlApprovedBy3.Items.Count == 0) && ((Request.QueryString["SentTo"].Contains(User.Identity.Name)) && (Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)))))))
                        {
                            setInputEnabled(true);
                            btnSave.Visible = true;
                            btnApproved.Visible = false;
                            btnDisApproved.Visible = false;
                            btnSentBack.Visible = false;

                            if (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                            {
                                lblTotalAmount.Visible = true;
                                txtTotalAmount.Visible = true;
                                txtTotalAmount.Enabled = true;
                            }

                            if (ViewState["RecFound"] == "1" && (Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)) && ddlRFTypeID.SelectedValue != "O")
                            {
                                Result rstSourceDetail = objMRR.GetGatePassSourceDetailData(ddlRFTypeID.SelectedValue, hdnIssueToID.Value, Convert.ToInt32(lblPropertyID.Text));
                                if (Convert.ToBoolean(rstSourceDetail.IsSuccessful))
                                {
                                    HttpContext.Current.Session["IssueIDs"] = rstSourceDetail.ResultSet.Tables[0];
                                }
                            }
                            if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                            {
                                btnSave.Visible = false;
                                btnApproved.Visible = false;
                                btnDisApproved.Visible = false;
                                btnSentBack.Visible = false;
                                AttachmentColumnFooterDisable(false);
                            }
                            return;

                        }
                        else if (((this.ddlCheckedBy.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove1") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_1();

                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 1);
                        }

                        else if (((this.ddlApprovedBy.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove2") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_2();

                            CheckOnLastApprovalSequence();


                            showHideActualReturnDate(lastApprovalNumber, 2);
                        }
                        else if (((this.ddlApprovedBy3.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove3") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_3();

                            CheckOnLastApprovalSequence();


                            showHideActualReturnDate(lastApprovalNumber, 3);
                        }
                        else if (((this.ddlApprovedBy4.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove4") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_4();

                            CheckOnLastApprovalSequence();


                            showHideActualReturnDate(lastApprovalNumber, 4);
                        }
                        else if (((this.ddlApprovedBy5.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove5") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_5();

                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 5);
                        }
                        else if (((this.ddlApprovedBy6.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove6") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_6();

                            CheckOnLastApprovalSequence();


                            showHideActualReturnDate(lastApprovalNumber, 6);
                        }
                        else if (((this.ddlApprovedBy7.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove7") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_7();
                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 7);
                        }
                        else if (((this.ddlApprovedBy8.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove8") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_8();
                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 8);
                        }
                        else if (((this.ddlApprovedBy9.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove9") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_9();
                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 9);
                        }
                        else if (((this.ddlApprovedBy10.Items.Count == 0 && hdnActive.Value != "0" && !chkIsClosed.Checked) && (UtilityMethods.IsRightAllowed(rows[0], "CanApprove10") && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))))
                        {
                            EnableNDisableApproval_10();
                            CheckOnLastApprovalSequence();

                            showHideActualReturnDate(lastApprovalNumber, 10);
                        }
                        else
                        {
                            btnSave.Visible = false;
                            if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                            {
                                btnSave.Visible = false;
                                btnApproved.Visible = false;
                                btnDisApproved.Visible = false;
                                btnSentBack.Visible = false;
                            }
                            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))
                            {
                                btnApproved.Visible = true;
                            }

                            if (hdnDepartmentId.Value.Equals("1"))
                            {
                                if (!chkIsClosed.Checked)
                                {
                                    btnSave.Visible = true;
                                }
                            }
                            return;
                        }

                        // in case of last approval
                        Result rstLastApproval = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), (Convert.ToInt32(ApprovalSequence_1.Text)), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue);
                        if (rstLastApproval.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            _IsLastApproval = Convert.ToBoolean(rstLastApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
                            isHOD = Convert.ToBoolean(rstLastApproval.ResultSet.Tables[0].Rows[0]["isHOD"]);
                        }
                        // 'Input allowed only in Pending Transactions
                        if (!(Request.QueryString["SentTo"].ToString().Contains(User.Identity.Name)))
                        {
                            setInputEnabled(false);
                            if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                            {
                                btnSave.Visible = false;
                                btnApproved.Visible = false;
                                btnDisApproved.Visible = false;
                                btnSentBack.Visible = false;
                            }
                            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && Request.QueryString["SentTo"].Contains(User.Identity.Name))
                            {
                                btnApproved.Visible = true;
                            }
                            return;
                        }

                        //if ((UtilityMethods.IsRightAllowed(rows[0], "CanPrepare") && (ddlPreparedBy.SelectedValue == Session["UserName"])))
                        //{
                        //    if (((ddlApprovedBy.SelectedValue == "")
                        //                && (ddlReceivedBy.SelectedValue == "")))
                        //    {
                        //        setInputEnabled(true);
                        //    }
                        //}

                        if (UtilityMethods.IsRightAllowed(rows[0], "CanCheck"))
                        {
                            if ((ddlCheckedBy.SelectedValue == ""))
                            {
                                this.ddlCheckedBy.Items.Clear();
                                this.ddlCheckedBy.Items.Add(new ListItem(Session["UserName"].ToString(), Session["UserName"].ToString()));
                                txtCheckedDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
                                if ((ddlReceivedBy.SelectedValue == ""))
                                {
                                    setInputEnabled(true);
                                }
                            }
                        }

                        // If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 6=Verified By MRR 
                        //     If txtVerifiedBy.Text = "" Then
                        //         txtVerifiedBy.Text = Session("UserName")
                        //         txtVerifiedBy.ToolTip = Session("UserName")
                        //         txtVerifiedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                        //         chkVerifiedByApproved.Enabled = True
                        //         If txtReceivedBy.Text = "" Then
                        //             setInputEnabled(True)
                        //         End If
                        //     End If
                        // End If
                        //if (UtilityMethods.IsRightAllowed(rows[0], "CanApprove2"))
                        //{
                        //    // ' 3=Approved By (Approved By)
                        //    // If txtApprovedBy.Text = "" Then
                        //    //     txtApprovedBy.Text = Session("UserName")
                        //    //     txtApprovedBy.ToolTip = Session("UserName")
                        //    if ((ddlApprovedBy.SelectedValue == ""))
                        //    {
                        //        this.ddlCheckedBy.Items.Clear();
                        //        this.ddlCheckedBy.Items.Add(new ListItem(Session["UserName"].ToString(), Session["UserName"].ToString()));
                        //        txtApprovedDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
                        //        // If txtReceivedBy.Text = "" Then
                        //        if ((ddlReceivedBy.SelectedValue == ""))
                        //        {
                        //            setInputEnabled(true);
                        //        }

                        //        // chkApprovedByApproved.Enabled = True
                        //    }

                        //}

                        if (UtilityMethods.IsRightAllowed(rows[0], "CanReceive"))
                        {
                            // ' 4=Received By MRR (Received By)
                            // If txtReceivedBy.Text = "" Then
                            if ((ddlReceivedBy.SelectedValue == ""))
                            {
                                // txtReceivedBy.Text = Session("UserName")
                                // txtReceivedBy.ToolTip = Session("UserName")
                                ddlReceivedBy.Items.Add(new ListItem(Session["UserName"].ToString(), Session["UserName"].ToString()));
                                txtReceivedDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Today);
                                // chkReceivedByApproved.Enabled = True
                                // Else
                                //     ddlSendTo.Enabled = False
                                //     btnSave.Visible = False
                                //     Exit For
                            }

                            // If Me.txtVerifiedBy.Text.Trim.Length > 0 Then
                            // End If
                        }

                    }

                    if (!string.IsNullOrEmpty(ViewState["QueryString"].ToString()))
                    {
                        ddlRFTypeID.Enabled = false;
                    }

                    if (isHOD)
                    {
                        hdnIsHOD.Value = "1";
                        showEditable();
                    }
                    if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                    {
                        btnSave.Visible = false;
                        btnApproved.Visible = false;
                        btnDisApproved.Visible = false;
                        btnSentBack.Visible = false;
                    }
                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false)
                    {
                        btnApproved.Visible = true;
                    }

                }
            }
            else // button is not visible after postback through ajax
            {
                if (ViewState["QueryString"] == "" || ViewState["QueryString"] == null)
                {
                    btnSave.Visible = true;
                }
                else
                {
                    btnSave.Visible = true;
                    DataRow[] rows;
                    rows = ((DataTable)(Session["InventoryUserRights"])).Select(("Form_ID=" + GatePassFormID.ToString()));
                    if (((ddlCheckedBy.Items.Count == 0) && ((ddlApprovedBy.Items.Count == 0) && ((ddlApprovedBy3.Items.Count == 0) && ((Request.QueryString["SentTo"].Contains(User.Identity.Name)) && (Request.QueryString["SentTo"].Contains(ddlPreparedBy.SelectedValue)))))))
                    {
                        btnSave.Visible = true;
                        btnApproved.Visible = false;
                        btnDisApproved.Visible = false;
                        btnSentBack.Visible = false;
                        if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                        {
                            btnSave.Visible = false;
                            btnApproved.Visible = false;
                            btnDisApproved.Visible = false;
                            btnSentBack.Visible = false;
                        }
                        OnCheckInButtonDisappear();
                        return;
                    }
                    else if (
                        (
                        (this.ddlCheckedBy.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove1"))
                        || (this.ddlApprovedBy.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove2"))
                        || (this.ddlApprovedBy3.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove3"))
                        || (this.ddlApprovedBy4.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove4"))
                        || (this.ddlApprovedBy5.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove5"))
                        || (this.ddlApprovedBy6.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove6"))
                        || (this.ddlApprovedBy6.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove7"))
                        || (this.ddlApprovedBy6.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove8"))
                        || (this.ddlApprovedBy6.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove9"))
                        || (this.ddlApprovedBy6.Items.Count == 0 && UtilityMethods.IsRightAllowed(rows[0], "CanApprove10"))
                        )
                        && (Request.QueryString["SentTo"].Contains(User.Identity.Name)))
                    {
                        btnSave.Visible = false;
                        btnApproved.Visible = true;
                        btnDisApproved.Visible = true;
                        btnSentBack.Visible = true;
                    }
                    else
                    {
                        btnSave.Visible = false;
                        if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                        {
                            btnSave.Visible = false;
                            btnApproved.Visible = false;
                            btnDisApproved.Visible = false;
                            btnSentBack.Visible = false;
                        }
                        OnCheckInButtonDisappear();
                        return;
                    }

                    if (hdnIsClosed.Value == "1" || isLastSentToLogedInUser.Value == "0" || hdnActive.Value == "0")
                    {
                        btnSave.Visible = false;
                        btnApproved.Visible = false;
                        btnDisApproved.Visible = false;
                        btnSentBack.Visible = false;
                    }
                    OnCheckInButtonDisappear();

                }

            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }


    protected void ddlRFTypeID_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        Result rst = objMRR.GetStartUpData(User.Identity.Name, Convert.ToString(ViewState["QueryString"]));

        HttpContext.Current.Session["RequiredDepartments"] = rst.ResultSet.Tables[2];

        if ((ddlRFTypeID.SelectedValue == "S"))
        {
            Session["EmployeeORDepart"] = "S";
            HttpContext.Current.Session["RequiredSuppliers"] = rst.ResultSet.Tables[1];
        }
        else if ((ddlRFTypeID.SelectedValue == "B"))
        {
            Session["EmployeeORDepart"] = "B";
            HttpContext.Current.Session["RequiredProperty"] = rst.ResultSet.Tables[4];
        }
        else if ((ddlRFTypeID.SelectedValue == "O"))
        {
            Session["EmployeeORDepart"] = "O";
            HttpContext.Current.Session["RequiredOther"] = rst.ResultSet.Tables[6];
        }

        txtIssueTo.Text = string.Empty;

        gvSourceDetail.DataSource = CreateSourceTable();
        gvSourceDetail.DataBind();
        gvItemDetail.DataSource = CreateMRRItemDetailTable();
        gvItemDetail.DataBind();
        btnAddItem.Visible = false;

        Result rstReason = objMRR.GetGPReasonMasterData(Convert.ToInt32(lblPropertyID.Text), ddlRFTypeID.SelectedValue, "", 1);
        ddlReason.DataSource = rstReason.ResultSet.Tables[0];
        ddlReason.DataTextField = "Gatepass_Reason";
        ddlReason.DataValueField = "Gatepass_Reason_ID";
        ddlReason.DataBind();
        ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
        ddlReason.Enabled = true;
    }
    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        string[] _MRDate;

        Result rstSupervisor;
        Result rst;

        try
        {
            rfvMRRDate.Enabled = true;
            revMRRDate.Enabled = true;
            rfvRFTypeID.Enabled = true;
            rfvPreparedBy.Enabled = true;
            rfvPreparedDate.Enabled = true;
            revPreparedDate.Enabled = true;
            Button button = sender as Button;
            Page.Validate("Save");
            if ((Page.IsValid == true) || (button.Text == "Send Back To Initiator"))
            {

                _MRDate = txtGatePassDate.Text.Split('/');
                _MRDate[0] = (_MRDate[2] + ("-" + (_MRDate[1] + ("-" + _MRDate[0]))));

                #region Add/Insert

                if ((ViewState["RecFound"].ToString() == "0"))
                {
                    DataTable dtItemCheck = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

                    //To Remove Balance Quantity Column While Saving Because We are not Saving this Column into the Database. By Zuhair 24-08-2023
                    dtItemCheck.Columns.Remove("Balance_Quantity");


                    dtItemCheck.DefaultView.RowFilter = "Item_ID <> ''";
                    dtItemCheck = dtItemCheck.DefaultView.ToTable();
                    if (dtItemCheck.Rows.Count == 0) // Item is mandatory
                    {
                        lblerror.Text = "Gate Pass cannot be generated without Items/Articles!";
                        return;
                    }

                    DataTable dtSession = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                    if (dtSession == null || dtSession.Rows.Count == 0)
                    {
                        Session[(this.txtTransactionID.Text + "TempItemDetail")] = CreateMRRItemDetailTable();
                    }
                    foreach (GridViewRow gvr in gvItemDetail.Rows)
                    {
                        Label lblItemID = ((Label)(gvr.FindControl("lblItemID")));
                        TextBox txtDescription = ((TextBox)(gvr.FindControl("txtItemDescriptionEdit")));
                        TextBox txtItemQuantityEdit = ((TextBox)(gvr.FindControl("txtItemQuantityEdit")));
                        Label lblIs_IN = ((Label)(gvr.FindControl("lblIs_IN")));
                        Label lblQuantity = ((Label)(gvr.FindControl("lblQuantity")));
                        if (string.IsNullOrEmpty(txtItemQuantityEdit.Text))
                        {
                            lblerror.Text = "Item is not added please click on add button.";
                            lblerror.Focus();
                            return;
                        }
                        else if (!string.IsNullOrEmpty(txtItemQuantityEdit.Text) && (Convert.ToDecimal(txtItemQuantityEdit.Text.Trim()) > 0) && (Convert.ToDecimal(txtItemQuantityEdit.Text) <= Convert.ToDecimal(lblQuantity.Text) || lblIs_IN.Text == "False"))
                        {
                            DataRow[] resultupdate = dtSession.Select("Item_ID ='" + lblItemID.Text.Trim() + "'");
                            if (resultupdate.Count() > 0)
                            {
                                resultupdate[0]["Quantity"] = txtItemQuantityEdit.Text;
                                resultupdate[0]["Description"] = txtDescription.Text;
                                dtSession.AcceptChanges();
                            }
                            Session[(this.txtTransactionID.Text + "TempItemDetail")] = dtSession;
                        }
                        else
                        {
                            lblerror.Text = "Quantity must be non-zero and less then or equal to issue quantity.";
                            return;
                        }
                    }
                    // Session(Me.txtTransactionID.Text & "TempItemDetail") = CreateMRRItemDetailTable()
                    DataTable dtSOItems = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                    //rstSupervisor = objMRR.GetSupervisor(User.Identity.Name);
                    rstSupervisor = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), 1, txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue, User.Identity.Name);
                    if ((rstSupervisor.ResultSet.Tables[0].Rows.Count > 0))
                    {
                        if (((rstSupervisor.ResultSet.Tables[0].Rows[0][3].ToString() != "") && (rstSupervisor.ResultSet.Tables[0].Rows[0][3].ToString() != null)))
                        {
                            EmailSentToName = rstSupervisor.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString();
                            EmailRole = rstSupervisor.ResultSet.Tables[0].Rows[0]["Designation"].ToString();
                            Routing = rstSupervisor.ResultSet.Tables[0].Rows[0]["Designation"].ToString();
                            if (rstSupervisor.ResultSet.Tables[0].Rows[0]["isHOD"].ToString() == "True")
                            {
                                Routing += " (HOD)";
                            }
                            RoutingReason = (int)AMR_ROUTING_REASONS.Approved1;
                            Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Prepared;
                        }
                        else
                        {
                            lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence Gate Pass cannot be generated.";
                            return;
                        }
                    }
                    else
                    {
                        lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence Gate Pass cannot be generated.";
                        return;
                    }
                    var expectedRetrundate = "";
                    var actualreturndate = "";
                    if (txtExpectedReturndate.Text != "")
                    {
                        expectedRetrundate = GetMDYDate(txtExpectedReturndate.Text).ToString();
                    }
                    if (txtActualReturnDate.Text != "")
                    {
                        actualreturndate = GetMDYDate(txtActualReturnDate.Text).ToString();
                    }
                    DataTable dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                    //for multiple approvals
                    string approvars = string.Empty;
                    if (rstSupervisor.ResultSet.Tables[0].Rows.Count > 1)
                    {
                        var ApprovarList = rstSupervisor.ResultSet.Tables[0].AsEnumerable().Select(r => r["Employee_ID"].ToString());
                        approvars = string.Join(",", ApprovarList);
                    }
                    //if (dt.Rows.Count != 0) // IN is not mandatory
                    rst = objMRR.InsertMasterRecord(Convert.ToInt32(lblPropertyID.Text), Convert.ToDateTime(_MRDate[0]), Convert.ToInt32(lblDepartmentID.Text), Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), Convert.ToInt32(hdnIssueToID.Value), ddlRFTypeID.SelectedValue, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ddlReason.SelectedValue), Convert.ToInt32(hdnCompanyId.Value == "" ? 0 : Convert.ToInt32(hdnCompanyId.Value)), ((DataTable)Session[(this.txtTransactionID.Text + "SourceDetailTable")]), ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")])), User.Identity.Name, GatePassFormID, Activity_Type_ID, Convert.ToInt32(rstSupervisor.ResultSet.Tables[0].Rows[0]["Employee_ID"]), txtSendingReasonEdit.Text.Trim(), RoutingReason, Convert.ToString(expectedRetrundate) == "" ? (DateTime?)null : Convert.ToDateTime(expectedRetrundate), Convert.ToString(actualreturndate) == "" ? (DateTime?)null : Convert.ToDateTime(actualreturndate), txtGatePassInstructions.Text.Trim(), approvars, (DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")], !string.IsNullOrWhiteSpace(txtTotalAmount.Text.Trim()) ? txtTotalAmount.Text.Trim() : "0.00", hdnRequestForDepartment.Value);
                    if (Convert.ToBoolean(rst.IsSuccessful))
                    {
                        approvars = (string.IsNullOrEmpty(approvars)) ?
                                rstSupervisor.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString()
                                : string.Join(",", rstSupervisor.ResultSet.Tables[0].AsEnumerable().Select(r => r["Employee_Name"].ToString()));
                        Result rst2 = objMRR.GetIRTransactionID(Convert.ToInt32(rst.Identity), "GP");

                        string strTransactionID;
                        if (Convert.ToBoolean(rst2.IsSuccessful))
                        {
                            strTransactionID = rst2.ResultSet.Tables[0].Rows[0][0].ToString();
                            txtTransactionID.Text = strTransactionID.ToString();
                            string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                            object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                            path = (path + ((companyid == "1") ? "PSL/GPAttachment" : "HHL/GPAttachment"));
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

                        RemoveSession();

                        // sent to multiple approvars
                        var approvarsList = rstSupervisor.ResultSet.Tables[0].AsEnumerable().Select(r => r["Email"].ToString().Trim());
                        foreach (var email in approvarsList)
                        {
                            sendMail(rst2.ResultSet.Tables[0].Rows[0]["Transaction_ID"].ToString().Trim(), email, ApprovalActionTxt);
                        }

                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (rst2.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been saved successfully and sent to " + (approvars + (".\'); window.location.href=\'../../default4.aspx\'"))))), true);
                    }
                }

                #endregion Add/Insert

                #region Main of Update
                if ((ViewState["RecFound"].ToString() == "1"))
                {
                    if ((button.Text == "Approve") || (button.Text.Trim() == "Save"))
                    {
                        //Close if Department of Cost Control Need to Be Close any GatePass
                        if (hdnDepartmentId.Value.Equals("1") && chkIsClosed.Checked)
                        {
                            Result rstClosed = objMRR.CloseManualGatePass(Convert.ToInt32(Request.QueryString["GPID"]), User.Identity.Name, txtSendingReasonEdit.Text.Trim());
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been closed successfully." + ".\'); window.location.href=\'../../default4.aspx\'")), true);
                            return;
                        }

                        this.txtSendingReasonEdit.Text = this.txtSendingReasonEdit.Text.Replace("\'", "\'\'");

                        Result rstLastApproval = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue);

                        if (rstLastApproval.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            _IsLastApproval = Convert.ToBoolean(rstLastApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
                        }

                        object Sequence;

                        if ((_IsLastApproval))
                        {
                            Sequence = (Convert.ToInt32(ApprovalSequence_1.Text));
                        }
                        else
                        {
                            Sequence = (Convert.ToInt32(ApprovalSequence_1.Text) + 1);
                        }

                        if ((button.Text.Trim() == "Save")) // for modification, after send back
                        {
                            hdnIsEditable.Value = "1"; // initiator will update the data
                            Sequence = (int)SETUP_ACTIVITY_TYPES.Prepared;
                        }
                        if (hdnIsEditable.Value == "1")
                        {
                            DataTable dtSession = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                            if (dtSession == null || dtSession.Rows.Count == 0)
                            {
                                Session[(this.txtTransactionID.Text + "TempItemDetail")] = CreateMRRItemDetailTable();
                            }

                            foreach (GridViewRow gvr in gvItemDetail.Rows)
                            {
                                Label lblItemID = ((Label)(gvr.FindControl("lblItemID")));
                                TextBox txtDescription = ((TextBox)(gvr.FindControl("txtItemDescriptionEdit")));
                                TextBox txtItemQuantityEdit = ((TextBox)(gvr.FindControl("txtItemQuantityEdit")));
                                Label lblIs_IN = ((Label)(gvr.FindControl("lblIs_IN")));
                                Label lblQuantity = ((Label)(gvr.FindControl("lblQuantity")));


                                if (string.IsNullOrEmpty(txtItemQuantityEdit.Text))
                                {
                                    lblerror.Text = "Item is not added please click on add button.";
                                    lblerror.Focus();
                                    return;
                                }
                                else if (!string.IsNullOrEmpty(txtItemQuantityEdit.Text) && (Convert.ToDecimal(txtItemQuantityEdit.Text.Trim()) > 0) && (Convert.ToDecimal(txtItemQuantityEdit.Text) <= Convert.ToDecimal(lblQuantity.Text) || lblIs_IN.Text == "False"))
                                {
                                    DataRow[] resultupdate = dtSession.Select("Item_ID ='" + lblItemID.Text.Trim() + "'");
                                    if (resultupdate.Count() > 0)
                                    {
                                        resultupdate[0]["Quantity"] = txtItemQuantityEdit.Text;
                                        resultupdate[0]["Description"] = txtDescription.Text;
                                        resultupdate[0]["ReceivedQuantity"] = txtItemQuantityEdit.Text;
                                        dtSession.AcceptChanges();
                                    }
                                    Session[(this.txtTransactionID.Text + "TempItemDetail")] = dtSession;
                                }
                                else
                                {
                                    lblerror.Text = "Quantity must be non-zero and less then or equal to issue quantity.";
                                    return;
                                }
                            }
                            DataTable dtItemCheck = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

                            //To Remove Balance Quantity Column While Saving Because We are not Saving this Column into the Database. By Zuhair 24-08-2023
                            dtItemCheck.Columns.Remove("Balance_Quantity");


                            dtItemCheck.DefaultView.RowFilter = "Item_ID <> ''";
                            dtItemCheck = dtItemCheck.DefaultView.ToTable();
                            if (dtItemCheck.Rows.Count == 0) // Item is mandatory
                            {
                                lblerror.Text = "Gate Pass cannot be generated without Items/Articles!";
                                return;
                            }
                        }

                        Result DualApprovalCheck = objMRR.DualApprovalCheck(txtTransactionID.Text, Convert.ToInt32(Sequence), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(AppUtility.GetEmployeeID));
                        if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "2"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been disapproved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "3"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been sent back.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }

                        Result rstApprovalUser = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(Sequence), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue, User.Identity.Name);


                        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                        {
                            if (Convert.ToString(Sequence) == hdnItemOut.Value)
                            {
                                IsItemCheckedOut = true;
                            }
                        }

                        if (Convert.ToBoolean(rstApprovalUser.IsSuccessful))
                        {
                            if (rstApprovalUser.ResultSet.Tables[0].Rows.Count > 0)
                            {
                                if ((!string.IsNullOrEmpty(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"].ToString()) && !string.IsNullOrEmpty(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString())))
                                {
                                    _IsSecondLastApproval = Convert.ToBoolean(rstApprovalUser.ResultSet.Tables[0].Rows[0]["isSecondLastApproval"]);
                                    _IsThirdLastApproval = Convert.ToBoolean(rstApprovalUser.ResultSet.Tables[0].Rows[0]["isThirdLastApproval"]);
                                    EmailSentToName = rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString();
                                    EmailRole = rstApprovalUser.ResultSet.Tables[0].Rows[0]["Designation"].ToString();
                                    Routing = rstApprovalUser.ResultSet.Tables[0].Rows[0]["Designation"].ToString();

                                    if (!_IsLastApproval)
                                    {
                                        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                                        {
                                            if (_IsThirdLastApproval)
                                            {
                                                RoutingReason = (int)AMR_ROUTING_REASONS.GatePassApproved;
                                                Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.GatePassApproved;
                                            }
                                            else if (_IsSecondLastApproval)
                                            {
                                                RoutingReason = (int)AMR_ROUTING_REASONS.ReadyforCheckout;
                                                Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.ReadyforCheckout;
                                            }
                                            else
                                            {
                                                RoutingReason = Convert.ToInt32(lblRoutingReason.Text);
                                                Activity_Type_ID = Convert.ToInt32(Sequence);
                                            }
                                        }

                                        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))))
                                        {
                                            if (_IsThirdLastApproval)
                                            {
                                                RoutingReason = (int)AMR_ROUTING_REASONS.ReadyforCheckout;
                                                Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.ReadyforCheckout;
                                            }
                                            else
                                            {
                                                RoutingReason = Convert.ToInt32(lblRoutingReason.Text);
                                                Activity_Type_ID = Convert.ToInt32(Sequence);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    lblerror.Text = "P2P profile of next level approver is not available or may not be active, hence Gate Pass cannot be approved.";
                                    return;
                                }
                            }
                            else
                            {
                                lblerror.Text = "P2P profile of next level approver is not available or may not be active, hence Gate Pass cannot be approved.";
                                return;
                            }
                        }
                        else
                        {
                            lblerror.Text = "P2P profile of next level approver is not available or may not be active, hence Gate Pass cannot be approved.";
                            return;
                        }

                        objMRR.Approval1Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                        objMRR.Approval2Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                        objMRR.Approval3Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                        objMRR.Approval4Date = string.IsNullOrEmpty(txtApprovedDate4.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate4.Text);
                        objMRR.Approval5Date = string.IsNullOrEmpty(txtApprovedDate5.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate5.Text);
                        objMRR.Approval6Date = string.IsNullOrEmpty(txtApprovedDate6.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate6.Text);
                        objMRR.Approval7Date = string.IsNullOrEmpty(txtApprovedDate7.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate7.Text);
                        objMRR.Approval8Date = string.IsNullOrEmpty(txtApprovedDate8.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate8.Text);
                        objMRR.Approval9Date = string.IsNullOrEmpty(txtApprovedDate9.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate9.Text);
                        objMRR.Approval10Date = string.IsNullOrEmpty(txtApprovedDate10.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate10.Text);
                        //for multiple approvals
                        string approvars = string.Empty;
                        if (rstApprovalUser.ResultSet.Tables[0].Rows.Count > 1)
                        {
                            var ApprovarList = rstApprovalUser.ResultSet.Tables[0].AsEnumerable().Select(r => r["Employee_ID"].ToString());
                            approvars = string.Join(",", ApprovarList);
                        }

                        bool transactionSuccessfull = true;
                        bool transactionSuccessfull1 = true;

                        if (hdnIsEditable.Value == "1")
                        {
                            var expectedRetrundate = "";
                            var actualreturndate = "";
                            if (txtExpectedReturndate.Text != "")
                            {
                                expectedRetrundate = GetMDYDate(txtExpectedReturndate.Text).ToString();
                            }
                            if (txtActualReturnDate.Text != "")
                            {
                                actualreturndate = GetMDYDate(txtActualReturnDate.Text).ToString();
                            }

                            Result rst3 = objMRR.GetIRTransactionID(Convert.ToInt32(Request.QueryString["GPID"]), "GP");
                            string strTransactionID;
                            if (Convert.ToBoolean(rst3.IsSuccessful))
                            {
                                strTransactionID = rst3.ResultSet.Tables[0].Rows[0][0].ToString();
                                txtTransactionID.Text = strTransactionID.ToString();
                                string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();
                                object path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
                                path = (path + ((companyid == "1") ? "PSL/GPAttachment" : "HHL/GPAttachment"));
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

                            rst = objMRR.UpdateGPMasterRecord(Convert.ToInt32(Request.QueryString["GPID"]), Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), Convert.ToInt32(hdnIssueToID.Value), ddlRFTypeID.SelectedValue, Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ddlReason.SelectedValue), ((DataTable)Session[(this.txtTransactionID.Text + "SourceDetailTable")]), ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")])), User.Identity.Name, GatePassFormID, Activity_Type_ID, Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]), txtSendingReasonEdit.Text.Trim(), RoutingReason, Convert.ToString(expectedRetrundate) == "" ? (DateTime?)null : Convert.ToDateTime(expectedRetrundate), Convert.ToString(actualreturndate) == "" ? (DateTime?)null : Convert.ToDateTime(actualreturndate), txtGatePassInstructions.Text.Trim(), approvars, (hdnIsHOD.Value == "1"), (DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")], IsItemCheckedOut, !string.IsNullOrWhiteSpace(txtTotalAmount.Text.Trim()) ? txtTotalAmount.Text.Trim() : "0.00", hdnRequestForDepartment.Value);

                            transactionSuccessfull = Convert.ToBoolean(rst.IsSuccessful);

                        }
                        if (transactionSuccessfull)
                        {
                            if (Convert.ToString(Sequence) != hdnItemOut.Value && rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                            {
                                rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, Activity_Type_ID
                                    , ((_IsLastApproval) ? Convert.ToInt32(AppUtility.GetEmployeeID) : Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]))
                                    , txtSendingReasonEdit.Text, RoutingReason, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue, _IsLastApproval, approvars, IsItemCheckedOut, hdnItemOut.Value);
                            }

                            if (Convert.ToString(Sequence).Equals(hdnItemOut.Value) && rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))) && !_IsLastApproval || !Convert.ToString(Sequence).Equals(hdnItemOut.Value) && rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))) && !_IsLastApproval)
                            {
                                rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, Activity_Type_ID
                                    , ((_IsLastApproval) ? Convert.ToInt32(AppUtility.GetEmployeeID) : Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]))
                                    , txtSendingReasonEdit.Text, RoutingReason, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue, _IsLastApproval, approvars, IsItemCheckedOut, hdnItemOut.Value);
                            }

                            #region On Returnable Partial Receiving
                            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut)
                            {
                                var RoutingText = string.Empty;
                                var expectedRetrundate = string.Empty;
                                var actualreturndate = string.Empty;
                                if (!string.IsNullOrWhiteSpace(txtExpectedReturndate.Text))
                                {
                                    expectedRetrundate = GetMDYDate(txtExpectedReturndate.Text).ToString();
                                }
                                if (!string.IsNullOrWhiteSpace(txtActualReturnDate.Text))
                                {
                                    actualreturndate = GetMDYDate(txtActualReturnDate.Text).ToString();
                                }

                                DataTable dtReturnQty = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                                dtReturnQty = CreateMRRItemDetailTable();

                                foreach (GridViewRow gvr in gvItemDetail.Rows)
                                {
                                    //Session[(txtTransactionID.Text.Trim() + "TempItemDetail")] = CreateMRRItemDetailTable();
                                    TextBox txtReceivedItemQuantityEdit = ((TextBox)(gvr.FindControl("txtReceivedItemQuantityEdit")));
                                    TextBox txtItemQuantityEdit = ((TextBox)(gvr.FindControl("txtItemQuantityEdit")));
                                    Label lblQuantity = ((Label)(gvr.FindControl("lblQuantity")));
                                    Label lblIs_IN = ((Label)(gvr.FindControl("lblIs_IN")));
                                    Label lblSerialNo = ((Label)(gvr.FindControl("lblSerialNo")));
                                    TextBox txtItemDescriptionEdit = ((TextBox)(gvr.FindControl("txtItemDescriptionEdit")));
                                    Label lblItemID = ((Label)(gvr.FindControl("lblItemID")));
                                    Label lblMeasurementType = ((Label)(gvr.FindControl("lblMeasurementType")));
                                    Label lblItemName = ((Label)(gvr.FindControl("lblItemName")));
                                    Label lblReceivedQuantity = ((Label)(gvr.FindControl("lblReceivedQuantity")));
                                    Label lblBalanceQuantity = ((Label)(gvr.FindControl("lblBalanceQuantity")));

                                    //if (txtReceivedItemQuantityEdit.Text.Equals("0") && !lblBalanceQuantity.Text.Equals("0") && (hdnForCheckIn.Value.Equals("34") || hdnPartialCheckIn.Value.Equals("36")))
                                    //{
                                    if (Convert.ToDecimal(txtReceivedItemQuantityEdit.Text) < 0 && !lblBalanceQuantity.Text.Equals("0") && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                    {
                                        lblerror.Text = "Received Quantity of Item <strong>" + lblItemName.Text + "</strong> must be greater than or equal to zero (0).";
                                        //btnApproved.Visible = true;
                                        //btnDisApproved.Visible = false;
                                        //btnSentBack.Visible = false;
                                        return;
                                    }

                                    //if (Convert.ToInt32(txtReceivedItemQuantityEdit.Text) > Convert.ToInt32(txtItemQuantityEdit.Text) && (hdnForCheckIn.Value.Equals("34") || hdnPartialCheckIn.Value.Equals("36")))
                                    //{

                                    if (Convert.ToDecimal(txtReceivedItemQuantityEdit.Text) > Convert.ToDecimal(txtItemQuantityEdit.Text) && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                    {
                                        lblerror.Text = "Received Quantity of Item <strong>" + lblItemName.Text + "</strong> cannot be greater than Quantity.";
                                        //btnApproved.Visible = true;
                                        //btnDisApproved.Visible = false;
                                        //btnSentBack.Visible = false;
                                        return;
                                    }

                                    //if (Convert.ToInt32(txtReceivedItemQuantityEdit.Text) > (Convert.ToInt32(lblBalanceQuantity.Text)) && (hdnForCheckIn.Value.Equals("34") || hdnPartialCheckIn.Value.Equals("36")))
                                    //{
                                    if (Convert.ToDecimal(txtReceivedItemQuantityEdit.Text) > (Convert.ToDecimal(lblBalanceQuantity.Text)) && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                    {
                                        lblerror.Text = "Received Quantity of Item <strong>" + lblItemName.Text + "</strong> cannot be greater than Balance Quantity.";
                                        //btnApproved.Visible = true;
                                        //btnDisApproved.Visible = false;
                                        //btnSentBack.Visible = false;
                                        return;
                                    }

                                    //if (Convert.ToInt32(txtItemQuantityEdit.Text) > Convert.ToInt32(txtReceivedItemQuantityEdit.Text) && hdnReadyForCheckOut.Value.Equals("39"))
                                    //{
                                    if (Convert.ToDecimal(txtItemQuantityEdit.Text) > Convert.ToDecimal(txtReceivedItemQuantityEdit.Text) && hdnLoggedInUserReasonId.Value.Equals("41"))
                                    {
                                        lblerror.Text = "Quantity of Item <strong>" + lblItemName.Text + "</strong> cannot be exceed.";
                                        return;
                                    }

                                    if (!string.IsNullOrWhiteSpace(txtReceivedItemQuantityEdit.Text))
                                    {
                                        dtReturnQty = (DataTable)(Session[(txtTransactionID.Text.Trim() + "TempItemDetail")]);

                                        DataRow dr = dtReturnQty.NewRow();

                                        dr["SNO"] = Convert.ToInt32(ViewState["SNO"]) + 1;
                                        dr["Item_ID"] = lblItemID.Text;
                                        dr["Item_Name"] = lblItemName.Text;
                                        dr["Serial_No"] = lblSerialNo.Text;
                                        dr["Quantity"] = txtItemQuantityEdit.Text;
                                        dr["IssueQuantity"] = lblQuantity.Text;

                                        //if ((Convert.ToInt32(lblReceivedQuantity.Text) + Convert.ToInt32(txtReceivedItemQuantityEdit.Text)).Equals(0) && !Convert.ToString(Sequence).Equals(Convert.ToString(hdnItemOut.Value)) && chkIsClosed.Visible == true && (hdnForCheckIn.Value.Equals("34") || hdnPartialCheckIn.Value.Equals("36")))
                                        //{
                                        if ((Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text)).Equals(0) && !Convert.ToString(Sequence).Equals(Convert.ToString(hdnItemOut.Value)) && chkIsClosed.Visible == true && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                        {
                                            dr["Pre_Receive_Quantity"] = txtReceivedItemQuantityEdit.Text;
                                            dr["ReceivedQuantity"] = txtReceivedItemQuantityEdit.Text;
                                        }

                                        else if ((Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text)).Equals(0) && Convert.ToString(Sequence).Equals(Convert.ToString(hdnItemOut.Value)) && chkIsClosed.Visible == true && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                        {
                                            dr["Pre_Receive_Quantity"] = txtReceivedItemQuantityEdit.Text;
                                            dr["ReceivedQuantity"] = txtReceivedItemQuantityEdit.Text;
                                        }

                                        //else if (!(Convert.ToInt32(lblReceivedQuantity.Text) + Convert.ToInt32(txtReceivedItemQuantityEdit.Text)).Equals(0) && Convert.ToString(Sequence).Equals(Convert.ToString(hdnItemOut.Value)) && chkIsClosed.Visible == true && (hdnForCheckIn.Value.Equals("34") || hdnPartialCheckIn.Value.Equals("36")))
                                        //{
                                        else if (!(Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text)).Equals(0) && Convert.ToString(Sequence).Equals(Convert.ToString(hdnItemOut.Value)) && chkIsClosed.Visible == true && (hdnLoggedInUserReasonId.Value.Equals("36") || hdnLoggedInUserReasonId.Value.Equals("38")))
                                        {
                                            dr["Pre_Receive_Quantity"] = Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text);
                                            dr["ReceivedQuantity"] = Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text);
                                        }
                                        //else if (Convert.ToInt32(lblReceivedQuantity.Text).Equals(0) && chkIsClosed.Visible == false && !hdnReadyForCheckOut.Value.Equals("39"))
                                        //{
                                        else if (Convert.ToDecimal(lblReceivedQuantity.Text).Equals(0) && chkIsClosed.Visible == false)
                                        {
                                            dr["Pre_Receive_Quantity"] = 0.00;
                                            dr["ReceivedQuantity"] = 0.00;
                                        }
                                        dr["Is_IN"] = lblIs_IN.Text;
                                        dr["Description"] = txtItemDescriptionEdit.Text;
                                        dr["Measurement_Type"] = lblMeasurementType.Text;

                                        dtReturnQty.Rows.Add(dr);
                                        dtReturnQty.AcceptChanges();

                                        Session[(txtTransactionID.Text.Trim() + "TempItemDetail")] = dtReturnQty;

                                        TotalReceivingQuantity += Convert.ToDecimal(lblReceivedQuantity.Text) + Convert.ToDecimal(txtReceivedItemQuantityEdit.Text);
                                    }
                                }
                                DataTable dtItemCheck = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

                                ////To Remove Balance Quantity Column While Saving Because We are not Saving this Column into the Database. By Zuhair 24-08-2023
                                //dtItemCheck.Columns.Remove("Balance_Quantity");

                                dtItemCheck.DefaultView.RowFilter = "Item_ID <> ''";
                                dtItemCheck = dtItemCheck.DefaultView.ToTable();
                                if (dtItemCheck.Rows.Count == 0) // Item is mandatory
                                {
                                    lblerror.Text = "Gate Pass cannot be generated without Items/Articles!";
                                    return;
                                }

                                //if (TotalReceivingQuantity.Equals(Convert.ToInt32(lbtQuantityofItems.Text)) && !chkIsClosed.Checked && chkIsClosed.Visible == false && IsItemCheckedOut && hdnReadyForCheckOut.Value.Equals("39"))
                                //{
                                //if (!chkIsClosed.Checked && chkIsClosed.Visible == false && IsItemCheckedOut && hdnReadyForCheckOut.Value.Equals("39"))
                                //{
                                if (!chkIsClosed.Checked && chkIsClosed.Visible == false && IsItemCheckedOut && Convert.ToDecimal(hdnLoggedInUserReasonId.Value).Equals(Convert.ToDecimal(AMR_ROUTING_REASONS.ReadyforCheckout)))
                                {
                                    RoutingReason = (int)AMR_ROUTING_REASONS.CheckIn;
                                    RoutingText = "Check-In";
                                    Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.CheckIn;
                                }

                                else if (!TotalReceivingQuantity.Equals(Convert.ToDecimal(lbtQuantityofItems.Text)) && !chkIsClosed.Checked || !TotalReceivingQuantity.Equals(Convert.ToDecimal(lbtQuantityofItems.Text)) && chkIsClosed.Checked)
                                {
                                    RoutingReason = (int)AMR_ROUTING_REASONS.PartialCheckIn;
                                    RoutingText = "Partial Check-In";
                                    Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.PartialCheckIn;
                                }

                                else if (TotalReceivingQuantity.Equals(Convert.ToDecimal(lbtQuantityofItems.Text)) && chkIsClosed.Checked || TotalReceivingQuantity.Equals(Convert.ToDecimal(lbtQuantityofItems.Text)))
                                {
                                    RoutingReason = (int)AMR_ROUTING_REASONS.CheckedIn;
                                    RoutingText = "Checked-In";
                                    chkIsClosed.Checked = true;
                                    Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.CheckedIn;
                                }

                                //To Remove Balance Quantity Column on Update, Because We aren't Saving this Column in to the Database. Zuhair Ali 24-08-2023
                                dtReturnQty.Columns.Remove("Balance_Quantity");

                                //Result rstUpdateonReturnable = objMRR.UpdateGPMasterRecordOnReturnable(Convert.ToInt32(Request.QueryString["GPID"]), Convert.ToInt32(AppUtility.GetEmployeeID), ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")])), Convert.ToString(actualreturndate) == "" ? (DateTime?)null : Convert.ToDateTime(actualreturndate), Convert.ToString(RoutingReason), (DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")]);
                                Result rstUpdateonReturnable = objMRR.UpdateGPMasterRecordOnReturnable(Convert.ToInt32(Request.QueryString["GPID"]), Convert.ToInt32(AppUtility.GetEmployeeID), ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")])), Convert.ToString(actualreturndate) == "" ? (DateTime?)null : Convert.ToDateTime(actualreturndate), Convert.ToString(RoutingReason));

                                rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, Activity_Type_ID
                                , ((_IsLastApproval) ? Convert.ToInt32(AppUtility.GetEmployeeID) : Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]))
                                , RoutingText + ": " + txtSendingReasonEdit.Text, RoutingReason, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue, _IsLastApproval, approvars, IsItemCheckedOut, hdnItemOut.Value);

                                transactionSuccessfull1 = Convert.ToBoolean(rst.IsSuccessful);

                            }

                            #endregion

                            if (Convert.ToBoolean(transactionSuccessfull1))
                            {

                                if (Request.QueryString["SentTo"].Contains(User.Identity.Name) && ddlApprovedBy6.SelectedValue != string.Empty)
                                {
                                    sendMail(txtTransactionID.Text.Trim(), rstApprovalUser.ResultSet.Tables[1].Rows[0]["InitiatorHODEmail"].ToString().Trim(), ApprovalActionTxt);
                                }
                                else
                                {
                                    // sent to multiple approvars
                                    var approvarsList = rstApprovalUser.ResultSet.Tables[0].AsEnumerable().Select(r => r["Email"].ToString().Trim());
                                    foreach (var item in approvarsList)
                                    {
                                        sendMail(txtTransactionID.Text.Trim(), item, ApprovalActionTxt);
                                    }
                                }

                                Result rstLastApprovalCheck = objMRR.GetLastApproval(Convert.ToInt32(Request.QueryString["GPID"]));
                                //_IsLastApproval = Convert.ToBoolean(rstLastApprovalCheck.ResultSet.Tables[0].Rows[0][0]);
                                _itemCheckIn = Convert.ToBoolean(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
                                if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                                {
                                    _IsSecondLastApproval = Convert.ToBoolean(rstApprovalUser.ResultSet.Tables[0].Rows[0]["isSecondLastApproval"]);
                                }
                                var expectedRetrundate = "";
                                var actualreturndate = "";
                                if (txtExpectedReturndate.Text != "")
                                {
                                    expectedRetrundate = GetMDYDate(txtExpectedReturndate.Text).ToString();
                                }
                                if (txtActualReturnDate.Text != "")
                                {
                                    actualreturndate = GetMDYDate(txtActualReturnDate.Text).ToString();
                                }
                                if ((_IsLastApproval))
                                {
                                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))))
                                    {
                                        expectedRetrundate = (string.IsNullOrEmpty(expectedRetrundate)) ? ("01/01/1800") : expectedRetrundate;
                                        actualreturndate = (string.IsNullOrEmpty(actualreturndate)) ? ("01/01/1800") : actualreturndate;

                                        //DataTable dtOnClose = (DataTable)Session[(this.txtTransactionID.Text + "TempItemDetail")];

                                        DataTable dtOnClose = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                                        dtOnClose = CreateMRRItemDetailTable();

                                        foreach (GridViewRow gvr in gvItemDetail.Rows)
                                        {
                                            //Session[(txtTransactionID.Text.Trim() + "TempItemDetail")] = CreateMRRItemDetailTable();
                                            TextBox txtReceivedItemQuantityEdit = ((TextBox)(gvr.FindControl("txtReceivedItemQuantityEdit")));
                                            TextBox txtItemQuantityEdit = ((TextBox)(gvr.FindControl("txtItemQuantityEdit")));
                                            Label lblQuantity = ((Label)(gvr.FindControl("lblQuantity")));
                                            Label lblIs_IN = ((Label)(gvr.FindControl("lblIs_IN")));
                                            Label lblSerialNo = ((Label)(gvr.FindControl("lblSerialNo")));
                                            TextBox txtItemDescriptionEdit = ((TextBox)(gvr.FindControl("txtItemDescriptionEdit")));
                                            Label lblItemID = ((Label)(gvr.FindControl("lblItemID")));
                                            Label lblMeasurementType = ((Label)(gvr.FindControl("lblMeasurementType")));
                                            Label lblItemQuantityEdit = ((Label)(gvr.FindControl("lblItemQuantityEdit")));
                                            Label lblItemName = ((Label)(gvr.FindControl("lblItemName")));
                                            Label lblReceivedQuantity = ((Label)(gvr.FindControl("lblReceivedQuantity")));
                                            Label lblBalanceQuantity = ((Label)(gvr.FindControl("lblBalanceQuantity")));

                                            if (Convert.ToDecimal(txtItemQuantityEdit.Text) < 0 || Convert.ToDecimal(txtItemQuantityEdit.Text) == 0)
                                            {
                                                lblerror.Text = "Quantity of Item <strong>" + lblItemName.Text + "</strong> must be greater than <strong>zero (0)</strong>.";
                                                return;
                                            }

                                            if (Convert.ToDecimal(txtItemQuantityEdit.Text) > Convert.ToDecimal(lblItemQuantityEdit.Text))
                                            {
                                                lblerror.Text = "Quantity of Item <strong>" + lblItemName.Text + "</strong> cannot be greater than original quantity <strong>" + lblItemQuantityEdit.Text + "</strong>.";
                                                return;
                                            }

                                            if (!string.IsNullOrWhiteSpace(txtItemQuantityEdit.Text))
                                            {
                                                dtOnClose = (DataTable)(Session[(txtTransactionID.Text.Trim() + "TempItemDetail")]);

                                                DataRow dr = dtOnClose.NewRow();

                                                dr["SNO"] = Convert.ToInt32(ViewState["SNO"]) + 1;
                                                dr["Item_ID"] = lblItemID.Text;
                                                dr["Item_Name"] = lblItemName.Text;
                                                dr["Serial_No"] = lblSerialNo.Text;
                                                dr["Quantity"] = txtItemQuantityEdit.Text;
                                                dr["IssueQuantity"] = lblQuantity.Text;
                                                dr["Pre_Receive_Quantity"] = 0.00;
                                                dr["ReceivedQuantity"] = 0.00;
                                                dr["Is_IN"] = lblIs_IN.Text;
                                                dr["Description"] = txtItemDescriptionEdit.Text;
                                                dr["Measurement_Type"] = lblMeasurementType.Text;

                                                dtOnClose.Rows.Add(dr);
                                                dtOnClose.AcceptChanges();

                                                Session[(txtTransactionID.Text.Trim() + "TempItemDetail")] = dtOnClose;

                                            }
                                        }

                                        dtOnClose.Columns.Remove("Balance_Quantity");

                                        Result rstClosed = objMRR.UpdateClosedGatePass(Convert.ToInt32(Request.QueryString["GPID"]), User.Identity.Name, Convert.ToDateTime(expectedRetrundate), Convert.ToDateTime(actualreturndate), (DataTable)(Session[(txtTransactionID.Text.Trim() + "TempItemDetail")]), Convert.ToInt32(AMR_ROUTING_REASONS.ReadyforCheckout), txtTotalAmount.Text.Trim());

                                        rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, (int)SETUP_ACTIVITY_TYPES.GatePassApproved
                                              , ((_IsLastApproval) ? Convert.ToInt32(AppUtility.GetEmployeeID) : Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]))
                                              , "Checked Out: " + txtSendingReasonEdit.Text, (int)AMR_ROUTING_REASONS.Checkedout, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue, _IsLastApproval, approvars, IsItemCheckedOut, hdnItemOut.Value);


                                        if (Convert.ToBoolean(rstClosed.IsSuccessful))
                                        {
                                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + (" has been checked-out and saved successfully.\'); window.location.href=\'../../default4.aspx\'"))), true);
                                        }
                                    }
                                    else if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
                                    {
                                        expectedRetrundate = (string.IsNullOrEmpty(expectedRetrundate)) ? ("01/01/1800") : expectedRetrundate;
                                        actualreturndate = (string.IsNullOrEmpty(actualreturndate)) ? ("01/01/1800") : actualreturndate;
                                        //Commented out Closing on Returnable
                                        //Result rstClosed = objMRR.UpdateClosedGatePass(Convert.ToInt32(Request.QueryString["GPID"]), User.Identity.Name, Convert.ToDateTime(expectedRetrundate), Convert.ToDateTime(actualreturndate));
                                        //if (Convert.ToBoolean(rstClosed.IsSuccessful))
                                        //{
                                        //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been checked-in and saved successfully" + ".\'); window.location.href=\'../../default4.aspx\'")), true);
                                        //}

                                        if (chkIsClosed.Checked)
                                        {
                                            objMRR.Approval1Date = string.IsNullOrEmpty(txtCheckedDate.Text) ? (DateTime?)null : GetMDYDate(txtCheckedDate.Text);
                                            objMRR.Approval2Date = string.IsNullOrEmpty(txtApprovedDate.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate.Text);
                                            objMRR.Approval3Date = string.IsNullOrEmpty(txtApprovedDate3.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate3.Text);
                                            objMRR.Approval4Date = string.IsNullOrEmpty(txtApprovedDate4.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate4.Text);
                                            objMRR.Approval5Date = string.IsNullOrEmpty(txtApprovedDate5.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate5.Text);
                                            objMRR.Approval6Date = string.IsNullOrEmpty(txtApprovedDate6.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate6.Text);
                                            objMRR.Approval7Date = string.IsNullOrEmpty(txtApprovedDate7.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate7.Text);
                                            objMRR.Approval8Date = string.IsNullOrEmpty(txtApprovedDate8.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate8.Text);
                                            objMRR.Approval9Date = string.IsNullOrEmpty(txtApprovedDate9.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate9.Text);
                                            objMRR.Approval10Date = string.IsNullOrEmpty(txtApprovedDate10.Text) ? (DateTime?)null : GetMDYDate(txtApprovedDate10.Text);

                                            Result rstClosed = objMRR.UpdateClosedReturnableGatePass(Convert.ToInt32(Request.QueryString["GPID"]), User.Identity.Name, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue);
                                            if (Convert.ToBoolean(rstClosed.IsSuccessful))
                                            {
                                                //rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, (int)SETUP_ACTIVITY_TYPES.CheckedIn
                                                //, ((_IsLastApproval) ? Convert.ToInt32(AppUtility.GetEmployeeID) : Convert.ToInt32(rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_ID"]))
                                                //, txtSendingReasonEdit.Text, (int)AMR_ROUTING_REASONS.CheckedIn, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, ddlApprovedBy4.SelectedValue, ddlApprovedBy5.SelectedValue, ddlApprovedBy6.SelectedValue, ddlApprovedBy7.SelectedValue, ddlApprovedBy8.SelectedValue, ddlApprovedBy9.SelectedValue, ddlApprovedBy10.SelectedValue, _IsLastApproval, approvars, IsItemCheckedOut, hdnItemOut.Value);

                                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been completely checked-in and auto closed successfully" + ".\'); window.location.href=\'../../default4.aspx\'")), true);
                                            }
                                        }

                                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been checked-in and saved successfully" + ".\'); window.location.href=\'../../default4.aspx\'")), true);
                                    }
                                }
                                else
                                {
                                    string approvalText = "Approval";

                                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && _IsSecondLastApproval)
                                    {
                                        approvalText = "Item Ready for check-out";
                                    }
                                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && _itemCheckIn)
                                    {
                                        approvalText = "Item check-in";
                                    }
                                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && _itemCheckIn)
                                    {
                                        approvalText = "Item check-out";
                                    }
                                    if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && _IsThirdLastApproval)
                                    {
                                        approvalText = "further approval process";
                                    }

                                    approvars = (string.IsNullOrEmpty(approvars)) ?
                                        rstApprovalUser.ResultSet.Tables[0].Rows[0]["Employee_Name"].ToString()
                                        : string.Join(",", rstApprovalUser.ResultSet.Tables[0].AsEnumerable().Select(r => r["Employee_Name"].ToString()));
                                    if (rstApprovalUser.ResultSet.Tables[0].Rows[0]["isHOD"].ToString() == "True")
                                    {
                                        approvars += " (HOD)";
                                    }
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + (" has been saved successfully and sent to " + (approvars + " for " + approvalText + ".\'); window.location.href=\'../../default4.aspx\'")))), true);
                                }

                                RemoveSession();
                            }

                        }
                    }
                    else if ((button.Text == "Disapprove"))
                    {
                        Routing = "For Disapproval";

                        Result rstLastApproval = objMRR.GetApprovalSequence(Convert.ToInt32(GatePassFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ApprovalSequence_1.Text), txtTransactionID.Text, Convert.ToBoolean(rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) ? true : false), ddlRFTypeID.SelectedValue);

                        if (rstLastApproval.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            _IsLastApproval = Convert.ToBoolean(rstLastApproval.ResultSet.Tables[0].Rows[0]["Is_Last_Approval"]);
                        }

                        object Sequence;

                        if ((_IsLastApproval))
                        {
                            Sequence = (Convert.ToInt32(ApprovalSequence_1.Text));
                        }
                        else
                        {
                            Sequence = (Convert.ToInt32(ApprovalSequence_1.Text) + 1);
                        }

                        Result DualApprovalCheck = objMRR.DualApprovalCheck(txtTransactionID.Text, Convert.ToInt32(Sequence), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(AppUtility.GetEmployeeID));
                        if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "2"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been disapproved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "3"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been sent back.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }

                        rst = objMRR.UpdateStatusForCancel(Convert.ToInt32(Request.QueryString["GPID"]), User.Identity.Name);
                        if (Convert.ToBoolean(rst.IsSuccessful))
                        {
                            // adding record in system activity
                            RoutingReason = (int)AMR_ROUTING_REASONS.Cancelled;
                            Activity_Type_ID = (int)SETUP_ACTIVITY_TYPES.Cancelled;
                            rst = objMRR.InsertRecord(User.Identity.Name, Request.QueryString["GPID"].ToString(), GatePassFormID, Activity_Type_ID, Convert.ToInt32(hdnCreatedById.Value), "Disapproved: " + txtSendingReasonEdit.Text, ddlRFTypeID.SelectedValue, RoutingReason);

                            RemoveSession();
                            //comment out because email is not getting in case of first approval
                            //sendMail(txtTransactionID.Text.Trim(), rstLastApproval.ResultSet.Tables[0].Rows[0]["Email"].ToString().Trim(), DisapprovedActionTxt);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been cancelled. \'); window.location.href=\'../../default4.aspx\'")), true);
                        }
                    }
                    else if ((button.Text == "Send Back To Initiator"))
                    {
                        Routing = "For Send Back To Initiator";
                        int approvalSequence = (int)SETUP_ACTIVITY_TYPES.SentBacked;

                        EmailSentToName = ddlPreparedBy.SelectedValue;
                        EmailRole = "";
                        string emailTo = "";
                        Result userRst = objMRR.GetUserData(ddlPreparedBy.SelectedValue);
                        if (userRst != null && userRst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            emailTo = userRst.ResultSet.Tables[0].Rows[0]["Email"].ToString();
                            EmailSentToName = userRst.ResultSet.Tables[0].Rows[0]["FullName"].ToString();
                            EmailRole = userRst.ResultSet.Tables[0].Rows[0]["Designation"].ToString();
                        }
                        RoutingReason = (int)AMR_ROUTING_REASONS.Modification;
                        Activity_Type_ID = approvalSequence;

                        Result DualApprovalCheck = objMRR.DualApprovalCheck(txtTransactionID.Text, approvalSequence, Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(AppUtility.GetEmployeeID));
                        if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "2"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been disapproved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "3"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been sent back.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }
                        else if ((DualApprovalCheck.ResultSet.Tables[0].Rows[0]["VAL"].ToString() == "0"))
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has already been approved.\'); window.location.href=\'../../default4.aspx\'")), true);
                            btnSave.Visible = false;
                            return;
                        }

                        rst = objMRR.MarkApprovals(Convert.ToInt32(Request.QueryString["GPID"]), ddlRFTypeID.SelectedValue, User.Identity.Name, GatePassFormID, Activity_Type_ID, Convert.ToInt32(hdnCreatedById.Value), "Send Back to Initiator: " + txtSendingReasonEdit.Text, RoutingReason, "", "", "", "", "", "", "", "", "", "", false, "", false, hdnItemOut.Value);

                        if (Convert.ToBoolean(rst.IsSuccessful))
                        {
                            RemoveSession();
                            sendMail(txtTransactionID.Text.Trim(), emailTo, SentBackActionTxt);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The Gate Pass ID: " + (txtTransactionID.Text.Trim() + " has been sent back to " + EmailSentToName + " for modification. \'); window.location.href=\'../../default4.aspx\'")), true);
                        }
                    }
                }
                #endregion Main of Update
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
        finally
        {
            _myCnn.Close();
            _myCnn.Dispose();
        }
    }
    protected void lbtnRef_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), (new Guid().ToString()), ("window.open(\'../Reports/rptGatePass.aspx?Gatepass_ID=" + (this.Request.QueryString["GPID"].ToString() + "\')")), true);
    }
    protected void btnAddItem_Click(object sender, EventArgs e)
    {
        try
        {
            lblerror.Text = string.Empty;

            DataTable dt = new DataTable();
            //dt = CreateMRRItemDetailTable();
            dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

            //dt = dt.AsEnumerable()
            //        .Where(x => !string.IsNullOrEmpty(x.Field<string>("Item_ID").ToString()))
            //        .CopyToDataTable();
            dt.DefaultView.RowFilter = "Item_ID <> ''";
            dt = dt.DefaultView.ToTable();
            gvItemDetail.DataSource = dt;
            gvItemDetail.DataBind();

            foreach (GridViewRow rows in gvSourceDetail.Rows)
            {
                Label lblIssueID = (Label)rows.FindControl("lblIssueID");
                TextBox txtIssueID = (TextBox)rows.FindControl("txtIssueID");
                if (!string.IsNullOrEmpty(lblIssueID.Text))
                {
                    Result rstLoadItemDetail = objMRR.GetItemDetailData(lblIssueID.Text);
                    int index = 0;
                    if (Convert.ToBoolean(rstLoadItemDetail.IsSuccessful))
                    {
                        gvItemDetail.DataSource = rstLoadItemDetail.ResultSet.Tables[0];
                        gvItemDetail.DataBind();
                        foreach (var item in gvItemDetail.Rows)
                        {
                            if (gvItemDetail.Rows.Count > 0)
                            {
                                DataRow dr = dt.NewRow();
                                // set data into
                                if ((dt.Rows.Count == 0))
                                {
                                    dr["SNO"] = 1;
                                }
                                else
                                {
                                    dr["SNO"] = ((Convert.ToInt32(dt.Rows[(dt.Rows.Count - 1)]["SNO"])) + 1);
                                }

                                dr["Item_ID"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Item_ID"].ToString();
                                dr["Item_Name"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Item_Name"].ToString();
                                dr["Serial_No"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Serial_No"].ToString();
                                dr["Quantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Quantity"].ToString());
                                dr["IssueQuantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["IssueQuantity"].ToString());
                                dr["Pre_Receive_Quantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Pre_Receive_Quantity"].ToString());
                                dr["ReceivedQuantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["ReceivedQuantity"].ToString());
                                dr["Is_IN"] = Convert.ToBoolean(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Is_IN"].ToString());
                                dr["IN_ID"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["IN_ID"].ToString();
                                dr["Description"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Description"].ToString();
                                dr["Balance_Quantity"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Balance_Quantity"].ToString();
                                dr["Measurement_Type"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Measurement_Type"].ToString();
                                // add row int
                                dt.Rows.Add(dr);
                                dt.AcceptChanges();
                                Session[(this.txtTransactionID.Text + "TempItemDetail")] = dt;
                                this.fillGVMRRItem(dt);

                                foreach (GridViewRow gvr in gvItemDetail.Rows)
                                {
                                    TextBox txtItemQuantityEdit = (TextBox)gvr.FindControl("txtItemQuantityEdit");
                                    txtItemQuantityEdit.Text = "0";
                                    txtItemQuantityEdit.Enabled = true;
                                }
                                index = index + 1;
                            }
                        }
                    }
                }

                //this.gvItemDetail.Visible = t
                //this.gvItemDetail.ShowFooter = t
                this.fillGVMRRItem(dt);
            }
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
        }
    }
    public void txtitem_TextChanged(object sender, System.EventArgs e)
    {
        try
        {
            DataTable dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
            Label lblSNo = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblSNo")));
            Label lblItemID = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblItemID")));
            TextBox txtitem = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtitem")));
            //Label lblDescription = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblDescription")));
            TextBox txtDescription = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtItemDescriptionEdit")));
            TextBox txtItemQuantityEdit = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtItemQuantityEdit")));
            TextBox txtReceivedItemQuantityEdit = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtReceivedItemQuantityEdit")));
            Label lblMeasurementType = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblMeasurementType")));
            Label lblBalanceQuantity = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblBalanceQuantity")));

            string[] splitChar = new string[2];
            splitChar[0] = "|";
            string[] item = hdnitemCode.Value.Split(splitChar, StringSplitOptions.None);

            if (((item[0] != "") && (item.Count() > 1)))
            {
                lblSNo.Text = "";
                lblItemID.Text = item[0].ToString().Trim();
                //lblDescription.Text = item[2].ToString().Trim();
                txtDescription.Text = item[2].ToString().Trim();
                txtItemQuantityEdit.Text = item[3].ToString().Trim();
                lblMeasurementType.Text = item[4].ToString().Trim();
                lblerror.Text = String.Empty;
            }
            else
            {
                //lblSNo.Text = String.Em
                lblItemID.Text = String.Empty;
                //lblDescription.Text = String.Empty;
                txtDescription.Text = String.Empty;
                txtItemQuantityEdit.Text = String.Empty;
                lblMeasurementType.Text = String.Empty;
                hdnitemCode.Value = "";
                lblerror.Text = "Item is not valid.";
                return;
            }

            gvItemDetail.FooterRow.Visible = true;
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
        }
    }
    private void dgMRRDetail2_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
    {
        LinkButton _FormID;
        string _IssueRef;
        try
        {
            _IssueRef = ((string)(dgMRRDetail2.DataKeys[e.Item.ItemIndex]));
            _FormID = (LinkButton)e.Item.FindControl("btnDocument");
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("window.open(\'issue.aspx?TransactionID="
                            + (_IssueRef + ("&FormID="
                            + (_FormID.Text + "\')")))), true);
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    protected void gvItemDetail_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        DataTable dt;
        int index = 0;
        if (e.CommandName.Equals("Add"))
        {
            Label lblSNo = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblSNo")));
            Label lblItemID = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblItemID")));
            TextBox txtitem = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtitem")));
            TextBox txtSerialNoEdit = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtSerialNoEdit")));
            RequiredFieldValidator rfvItem = (RequiredFieldValidator)(this.gvItemDetail.FooterRow.FindControl("rfvItem"));
            rfvItem.Enabled = true;
            //Label lblDescription = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblDescription")));
            TextBox txtDescription = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtItemDescriptionEdit")));
            TextBox txtItemQuantityEdit = ((TextBox)(this.gvItemDetail.FooterRow.FindControl("txtItemQuantityEdit")));
            RequiredFieldValidator rfvItemQuantityEdit = (RequiredFieldValidator)this.gvItemDetail.FooterRow.FindControl("rfvItemQuantityEdit");
            rfvItemQuantityEdit.Enabled = true;
            Label lblMeasurementType = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblMeasurementType")));
            Label lblBalanceQuantity = ((Label)(this.gvItemDetail.FooterRow.FindControl("lblBalanceQuantity")));

            string[] splitChar = new string[2];
            splitChar[0] = "|";
            string[] item = hdnitemCode.Value.Split(splitChar, StringSplitOptions.None);

            Page.Validate("gvItemDetail");
            if ((Page.IsValid == true))
            {
                if (txtSerialNoEdit.Text != "")
                {
                    if (Convert.ToDecimal(txtItemQuantityEdit.Text.Trim()) > 1)
                    {
                        lblerror.Text = "Serialized quantity not more than 1.";
                        return;
                    }
                }
                if ((Convert.ToDecimal(txtItemQuantityEdit.Text.Trim()) < 1))
                {
                    this.lblerror.Text = "Quantity must be greater than <strong>0</strong>.";
                    return;
                }
                else
                {
                    lblerror.Text = String.Empty;
                }

                dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

                if (dt == null || dt.Rows.Count == 0)
                {
                    dt = CreateMRRItemDetailTable();
                }

                if ((this.gvItemDetail.Rows[0].Visible == false && dt.Rows.Count > 0))
                {
                    dt.Rows[0].Delete();
                }

                if ((dt.Rows.Count > 0))
                {
                    for (int i = 0; (i <= (dt.Rows.Count - 1)); i++)
                    {
                        string dtItems = dt.Rows[i]["ITEM_ID"].ToString();
                        string dtSerialNo = dt.Rows[i]["Serial_No"].ToString();
                        if ((dtItems == item[0].ToString().Trim()))
                        {
                            lblerror.Text = "The same item is already available in this item detail.";
                            lblerror.Focus();
                            return;
                        }
                        else
                        {

                        }
                    }
                }

                DataRow dr = dt.NewRow();
                // set data into
                if ((dt.Rows.Count == 0))
                {
                    dr["SNO"] = 1;
                }
                else
                {
                    dr["SNO"] = ((Convert.ToInt32(dt.Rows[(dt.Rows.Count - 1)]["SNO"])) + 1);
                }

                dr["Item_ID"] = lblItemID.Text;
                dr["Item_Name"] = txtitem.Text;
                dr["Serial_No"] = txtSerialNoEdit.Text;
                dr["Quantity"] = decimal.Parse(txtItemQuantityEdit.Text.Trim());
                dr["IssueQuantity"] = 0;
                dr["Pre_Receive_Quantity"] = 0;
                dr["ReceivedQuantity"] = decimal.Parse(txtItemQuantityEdit.Text.Trim());
                dr["Is_IN"] = false;
                dr["IN_ID"] = "";
                dr["Description"] = txtDescription.Text.Trim();
                dr["Balance_Quantity"] = decimal.Parse(txtItemQuantityEdit.Text.Trim());
                dr["Measurement_Type"] = lblMeasurementType.Text.Trim();
                // add row int
                dt.Rows.Add(dr);
                dt.AcceptChanges();
                Session[(this.txtTransactionID.Text + "TempItemDetail")] = dt;
                this.fillGVMRRItem(dt);
            }
        }
    }
    private void gvSourceDetail_ItemCommand(object source, System.Web.UI.WebControls.DataGridCommandEventArgs e)
    {
        LinkButton _FormID;
        string _IssueRef;
        try
        {
            _IssueRef = ((string)(dgMRRDetail2.DataKeys[e.Item.ItemIndex]));
            _FormID = (LinkButton)e.Item.FindControl("btnDocument");
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("window.open(\'issue.aspx?TransactionID="
                            + (_IssueRef + ("&FormID="
                            + (_FormID.Text + "\')")))), true);
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }

    }
    protected void gvSourceDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        DataTable dt;
        if (e.CommandName.Equals("Add"))
        {
            TextBox txtIssueID = ((TextBox)(this.gvSourceDetail.FooterRow.FindControl("txtIssueID")));
            Label lblIssueTo = ((Label)(this.gvSourceDetail.FooterRow.FindControl("lblIssueTo")));
            Label lblIssueID = ((Label)(this.gvSourceDetail.FooterRow.FindControl("lblIssueID")));
            //Label lblSentTo = ((Label)(this.gvSourceDetail.FooterRow.FindControl("lblSentTo"
            RequiredFieldValidator rfvIssueID = (RequiredFieldValidator)(this.gvSourceDetail.FooterRow.FindControl("rfvIssueID"));

            rfvIssueID.Enabled = true;
            rfvIssueTo.Enabled = true;

            string[] splitChar = new string[2];
            splitChar[0] = "|";
            string[] IssueID = txtIssueID.Text.Split(splitChar, StringSplitOptions.None);

            dt = ((DataTable)(Session[(this.txtTransactionID.Text + "SourceDetailTable")]));
            if (string.IsNullOrWhiteSpace(dt.Rows[0]["Issue_ID"].ToString()) && string.IsNullOrWhiteSpace(dt.Rows[0]["Issue_Name"].ToString()) && string.IsNullOrWhiteSpace(dt.Rows[0]["Required_For"].ToString()))
            {
                dt.Rows.Clear();
            }
            if ((dt.Rows.Count > 0))
            {
                for (int i = 0; (i <= (dt.Rows.Count - 1)); i++)
                {
                    string dtIssueID = dt.Rows[i]["Issue_Name"].ToString();
                    if ((dtIssueID == IssueID[0].ToString().Trim()))
                    {
                        lblerror.Text = "The same Issue Note ID is already available in this issue detail.";
                        lblerror.Focus();
                        return;
                    }
                }
            }
            DataRow dr = dt.NewRow();
            // set data into
            dr["Issue_ID"] = string.IsNullOrEmpty(hdnIssueID.Value) ? lblIssueID.Text : hdnIssueID.Value;
            dr["Issue_Name"] = txtIssueID.Text;
            dr["Required_For"] = lblIssueTo.Text.Trim();
            // add row int
            dt.Rows.Add(dr);
            dt.AcceptChanges();
            Session[(this.txtTransactionID.Text + "SourceDetailTable")] = dt;
            fillGVSource(dt);

            // adding items automatically (instead of load button click)
            lblerror.Text = string.Empty;
            DataTable dtItem = new DataTable();
            dtItem = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
            dtItem.DefaultView.RowFilter = "Item_ID <> ''";
            dtItem = dtItem.DefaultView.ToTable();
            gvItemDetail.DataSource = dtItem;
            gvItemDetail.DataBind();

            if (!string.IsNullOrEmpty(txtIssueID.Text))
            {
                Result rstLoadItemDetail = objMRR.GetItemDetailData(txtIssueID.Text);
                int index = 0;
                if (Convert.ToBoolean(rstLoadItemDetail.IsSuccessful))
                {
                    gvItemDetail.DataSource = rstLoadItemDetail.ResultSet.Tables[0];
                    gvItemDetail.DataBind();
                    foreach (var item in gvItemDetail.Rows)
                    {
                        if (gvItemDetail.Rows.Count > 0)
                        {
                            DataRow drItem = dtItem.NewRow();
                            // set data into
                            if ((dtItem.Rows.Count == 0))
                            {
                                drItem["SNO"] = 1;
                            }
                            else
                            {
                                drItem["SNO"] = ((Convert.ToInt32(dtItem.Rows[(dtItem.Rows.Count - 1)]["SNO"])) + 1);
                            }

                            drItem["Item_ID"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Item_ID"].ToString();
                            drItem["Item_Name"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Item_Name"].ToString();
                            drItem["Serial_No"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Serial_No"].ToString();
                            drItem["Quantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Quantity"].ToString());
                            drItem["IssueQuantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["IssueQuantity"].ToString());
                            drItem["Pre_Receive_Quantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Pre_Receive_Quantity"].ToString());
                            drItem["ReceivedQuantity"] = Convert.ToDecimal(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["ReceivedQuantity"].ToString());
                            drItem["Is_IN"] = Convert.ToBoolean(rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Is_IN"]);
                            drItem["IN_ID"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["IN_ID"].ToString();
                            drItem["Description"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Description"].ToString();
                            drItem["Balance_Quantity"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Balance_Quantity"].ToString();
                            drItem["Measurement_Type"] = rstLoadItemDetail.ResultSet.Tables[0].Rows[index]["Measurement_Type"].ToString();
                            // add row int
                            dtItem.Rows.Add(drItem);
                            dtItem.AcceptChanges();
                            Session[(this.txtTransactionID.Text + "TempItemDetail")] = dtItem;
                            this.fillGVMRRItem(dtItem);

                            foreach (GridViewRow gvr in gvItemDetail.Rows)
                            {
                                TextBox txtItemQuantityEdit = (TextBox)gvr.FindControl("txtItemQuantityEdit");
                                txtItemQuantityEdit.Text = "0";
                                txtItemQuantityEdit.Enabled = true;
                            }
                            index = index + 1;
                        }
                    }
                }
            }
            this.fillGVMRRItem(dtItem);
        }
    }
    protected void gvSourceDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt, dtDetail;
        dt = (DataTable)Session[(this.txtTransactionID.Text + "SourceDetailTable")];
        string IssueID = dt.Rows[e.RowIndex]["Issue_Name"].ToString();
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        fillGVSource(dt);

        dtDetail = (DataTable)Session[(this.txtTransactionID.Text + "TempItemDetail")];
        // remove data from item details
        if (dtDetail.Select("IN_ID <>'" + IssueID + "'").Count() > 0) // there is other IN data in the list
        {
            dtDetail = dtDetail.Select("IN_ID <>'" + IssueID + "'").CopyToDataTable();
        }
        else  // only current IN data in the list
        {
            dtDetail.Rows.Clear();
            dtDetail.Clear();
        }
        dtDetail.AcceptChanges();
        fillGVMRRItem(dtDetail);
    }
    protected void gvItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        DataTable dt, dtSource;
        dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
        string IssueID = dt.Rows[e.RowIndex]["IN_ID"].ToString();
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        fillGVMRRItem(dt);
        if (!string.IsNullOrEmpty(IssueID) && dt.Select("IN_ID ='" + IssueID + "'").Count() < 1)
        {
            dtSource = (DataTable)Session[(this.txtTransactionID.Text + "SourceDetailTable")];
            if (dtSource.Select("Issue_Name <>'" + IssueID + "'").Count() > 0)
            {
                dtSource = dtSource.Select("Issue_Name <>'" + IssueID + "'").CopyToDataTable();
            }
            else
            {
                dtSource.Rows.Clear();
                dtSource.Clear();
            }
            dtSource.AcceptChanges();
            fillGVSource(dtSource);
        }
    }
    protected void txtIssueTo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(hdnIssueToID.Value))
            {
                Result rstSourceDetail = objMRR.GetGatePassSourceDetailData(ddlRFTypeID.SelectedValue, hdnIssueToID.Value, Convert.ToInt32(lblPropertyID.Text));
                if (Convert.ToBoolean(rstSourceDetail.IsSuccessful))
                {
                    //btnAddItem.Visible = true;
                    if (ddlRFTypeID.SelectedValue != "O")
                    {
                        DataTable _dt = CreateSourceTable();
                        fillGVSource(_dt);
                    }
                    else
                    {
                        gvSourceDetail.Visible = false;
                        //gvSourceDetail.FooterRow.Visible = false;
                    }


                    ItemDetailFillUnfill();


                    //DataTable dt = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));

                    //if (dt == null || dt.Rows.Count == 0)
                    //{
                    //    dt = CreateMRRItemDetailTable();
                    //}


                    //if ((this.gvItemDetail.Rows[0].Visible == false && dt.Rows.Count > 0))
                    //{
                    //    dt.Rows[0].Delete();
                    //}

                    if (hdnCloneGatePass.Value.Equals("0"))
                    {
                        DataTable dt = CreateMRRItemDetailTable();
                        fillGVMRRItem(dt);
                    }
                    // ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
                    //fillGVMRRItem(dt);

                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = false;
                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = false;
                    this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = false;

                    HttpContext.Current.Session["IssueIDs"] = rstSourceDetail.ResultSet.Tables[0];
                }
            }
        }
        catch (Exception ex)
        {
            ex.Message.ToString();
        }
    }
    protected void txtIssueID_TextChanged(object sender, EventArgs e)
    {
        Label lblIssueTo = ((Label)(this.gvSourceDetail.FooterRow.FindControl("lblIssueTo")));
        TextBox txtIssueID = ((TextBox)(this.gvSourceDetail.FooterRow.FindControl("txtIssueID")));
        Label lblIssueID = (Label)this.gvSourceDetail.FooterRow.FindControl("lblIssueID");
        string[] splitChar = new string[3];
        splitChar[0] = "|";
        string[] item = txtIssueID.Text.Split(splitChar, StringSplitOptions.None);
        if (item.Count() > 1)
        {
            txtIssueID.Text = item[0].ToString().Trim();
            lblIssueTo.Text = item[1].ToString().Trim();
            lblIssueID.Text = item[2].ToString().Trim();
            lblerror.Text = string.Empty;
        }
        else
        {
            lblerror.Text = "Please select Issue Note from list.";
            return;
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
    protected void gvAttachmentDetail_OnRowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        DataTable dt = (DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")];
        int companyid = UserProfileInfo.GetProfile.CompanyID;
        string path = System.Configuration.ConfigurationManager.AppSettings["ProcurementAttachPath"];
        path = (path + ((companyid == 1) ? "PSL/GPAttachment" : "HHL/GPAttachment"));
        string SaveLocation = (path + ("\\" + dt.Rows[e.RowIndex]["Attachment"].ToString()));
        System.IO.File.Delete(SaveLocation);
        dt.Rows[e.RowIndex].Delete();
        dt.AcceptChanges();
        Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")] = dt;
        LoadGPAttachmentDetail(dt);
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

            int companyid = UserProfileInfo.GetProfile.CompanyID;
            if ((Page.IsValid == true))
            {
                lblerror.Text = string.Empty;
                if (fuAttachment.HasFile)
                {
                    int filesize = fuAttachment.PostedFile.ContentLength;
                    int LengthValue = Convert.ToInt32(ConfigurationManager.AppSettings["AttachmentLimits"]);
                    if ((filesize <= LengthValue))
                    {
                        DataTable dt = (DataTable)Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")];
                        string path = ConfigurationManager.AppSettings["ProcurementAttachPath"];
                        path = (path + ((companyid == 1) ? "PSL/GPAttachment" : "HHL/GPAttachment"));
                        if ((this.gvAttachmentDetail.Rows[0].Visible == false))
                        {
                            dt.Rows.Clear();
                        }

                        DataRow dr = dt.NewRow();
                        dr["GatePassAttachmentId"] = Convert.ToInt32(ViewState["GPAttachmentDetailID"]) + 1;
                        dr["AttachmentTypeID"] = ddlAMRAttachmentType.SelectedValue;
                        dr["AttachmentTypeName"] = ddlAMRAttachmentType.SelectedItem.Text;
                        dr["AttachmentRefNo"] = txtAttachmentRefNo.Text.Trim();

                        if (fuAttachment.HasFile)
                        {
                            // fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)
                            fileName = fuAttachment.FileName;
                            if ((ViewState["RecFound"].ToString() == "1"))
                            {
                                fileName = string.Concat((txtTransactionID.Text.Trim() + "-"), ((ViewState["GatePassAttachmentId"]) + "1" + ("-" + fileName)));
                            }
                            else
                            {
                                fileName = string.Concat(((ViewState["GatePassAttachmentId"]) + "1" + ("-" + fileName)));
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
                        ViewState["GatePassAttachmentId"] = Convert.ToInt32(ViewState["GatePassAttachmentId"]) + 1;
                        Session[(txtTransactionID.Text.Trim() + "GPAttachmentDetailTable")] = dt;
                        this.gvAttachmentDetail.DataSource = dt;
                        this.gvAttachmentDetail.DataBind();
                        this.lblerror.Text = string.Empty;
                        this.lblerror.Visible = false;
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = "File size must be equals or less than 15MB";
                        return;
                    }
                }
                else
                {
                    lblerror.Text = "Please select a file to upload.";
                    return;
                }
            }
        }
    }
    protected void rblIsReturnable_SelectedIndexChanged(object sender, EventArgs e)
    {
        ReturnableNonReturbale();
    }
    private void showHideActualReturnDate(int lastApprovalNumber, int currentApprovalNumber)
    {
        if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && lastApprovalNumber == currentApprovalNumber)
        {
            lblActualreturndate.Visible = true;
            txtActualReturnDate.Visible = true;
            imgActualReturnDate.Visible = true;
            txtActualReturnDate.Enabled = true;
            rfvActualReturnDate.Enabled = true;
            //txtExpectedReturndate.Enabled = true;
        }
    }
    protected void txtItemQuantityEdit_TextChanged(object sender, EventArgs e)
    {
        TextBox txtBox = sender as TextBox;
        DataTable dtSession = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
        GridViewRow gvr = (GridViewRow)txtBox.NamingContainer;
        int rowindex = gvr.RowIndex;
        string lblItemID = ((Label)gvItemDetail.Rows[rowindex].FindControl("lblItemID")).Text;
        DataRow[] resultupdate = dtSession.Select("Item_ID ='" + lblItemID + "'");

        if (resultupdate.Count() > 0)
        {
            resultupdate[0]["Quantity"] = txtBox.Text;
            dtSession.AcceptChanges();
        }
        Session[(this.txtTransactionID.Text + "TempItemDetail")] = dtSession;

        decimal quantity = dtSession.AsEnumerable().Select(x => Convert.ToDecimal(x["Quantity"])).Sum();
        lbtQuantityofItems.Text = quantity.ToString();
    }
    protected void txtItemDescriptionEdit_TextChanged(object sender, EventArgs e)
    {
        TextBox txtBox = sender as TextBox;
        DataTable dtSession = ((DataTable)(Session[(this.txtTransactionID.Text + "TempItemDetail")]));
        GridViewRow gvr = (GridViewRow)txtBox.NamingContainer;
        int rowindex = gvr.RowIndex;
        string lblItemID = ((Label)gvItemDetail.Rows[rowindex].FindControl("lblItemID")).Text;
        DataRow[] resultupdate = dtSession.Select("Item_ID ='" + lblItemID + "'");

        if (resultupdate.Count() > 0)
        {
            resultupdate[0]["Description"] = txtBox.Text;
            dtSession.AcceptChanges();
        }
        Session[(this.txtTransactionID.Text + "TempItemDetail")] = dtSession;
    }

    #endregion

    #region PopUp Work

    protected void btnGPTemplateClone_Click(object sender, EventArgs e)
    {
        hdnItemID.Value = String.Empty;
        txtGPItemSearch.Text = null;
        txtGPItemSearch.Text = String.Empty;
        Result rst2 = objMRR.GetItemByGPClone(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(lblDepartmentID.Text), User.Identity.Name);
        HttpContext.Current.Session["Item_Category_Detail"] = rst2.ResultSet.Tables[0];
        PanelGPClone.Visible = true;
        Result rst1 = objMRR.GetSearchItemGPClone(Convert.ToInt32(lblPropertyID.Text), txtGPItemSearch.Text.Trim(), hdnItemID.Value, User.Identity.Name);
        gvGPClone.DataSource = rst1.ResultSet.Tables[0];
        gvGPClone.DataBind();
        mpClone.Show();
    }

    protected void btnClone_Click(object sender, EventArgs e)
    {
        if (((txthdnGPID.Text == "") || (txthdnGPID.Text == null)))
        {
            lblErrorClone.Text = "Select any GP to Clone.";
            mpClone.Show();
        }
        else
        {
            Result rst = objMRR.PRCloneByGPID(Convert.ToInt32(txthdnGPID.Text.Trim()));

            ddlRFTypeID.SelectedValue = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Required_For_Type"]);
            txtRequestForDepartment.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["RequestForDepartmentName"]);
            hdnRequestForDepartment.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["RequestForDepartmentId"]);
            rblIsReturnable.SelectedValue = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Is_Returnable"].ToString() == "False" ? "0" : "1");

            //On Clone Load Data
            #region On Clone Data

            Result rstClone = objMRR.GetStartUpData(User.Identity.Name, Convert.ToString(ViewState["QueryString"]));

            HttpContext.Current.Session["RequiredDepartments"] = rstClone.ResultSet.Tables[2];

            if ((ddlRFTypeID.SelectedValue.Equals("S")))
            {
                HttpContext.Current.Session["EmployeeORDepart"] = "S";
                HttpContext.Current.Session["RequiredSuppliers"] = rstClone.ResultSet.Tables[1];

                hdnIssueToID.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Issue_To_ID"]);
                txtIssueTo.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Required_For_Name"]);
            }
            else if ((ddlRFTypeID.SelectedValue.Equals("B")))
            {
                HttpContext.Current.Session["EmployeeORDepart"] = "B";
                HttpContext.Current.Session["RequiredProperty"] = rstClone.ResultSet.Tables[4];

                hdnIssueToID.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Issue_To_ID"]);
                txtIssueTo.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Required_For_Name"]);
            }
            else if ((ddlRFTypeID.SelectedValue.Equals("O")))
            {
                HttpContext.Current.Session["EmployeeORDepart"] = "O";
                HttpContext.Current.Session["RequiredOther"] = rstClone.ResultSet.Tables[6];

                hdnIssueToID.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Issue_To_ID"]);
                txtIssueTo.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Required_For_Name"]);
            }

            gvSourceDetail.DataSource = CreateSourceTable();
            gvSourceDetail.DataBind();
            gvItemDetail.DataSource = CreateMRRItemDetailTable();
            gvItemDetail.DataBind();
            btnAddItem.Visible = false;

            Result rstReason = objMRR.GetGPReasonMasterData(Convert.ToInt32(lblPropertyID.Text), ddlRFTypeID.SelectedValue, "", 1);
            ddlReason.DataSource = rstReason.ResultSet.Tables[0];
            ddlReason.DataTextField = "Gatepass_Reason";
            ddlReason.DataValueField = "Gatepass_Reason_ID";
            ddlReason.DataBind();
            ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
            ddlReason.Enabled = true;

            ddlReason.SelectedValue = rst.ResultSet.Tables[0].Rows[0]["Gatepass_Reason_ID"].ToString();

            #endregion

            ReturnableNonReturbale();

            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.NonReturnable))))
            {
                txtTotalAmount.Text = rst.ResultSet.Tables[0].Rows[0]["TotalAmount"].ToString();
            }

            txtGatePassInstructions.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0]["Gatepass_Instructions"]);

            Result rst2 = objMRR.GetItemByGPClone(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(lblDepartmentID.Text), User.Identity.Name);
            HttpContext.Current.Session["Item_Category_Detail"] = rst2.ResultSet.Tables[0];

            Session[(this.txtTransactionID.Text + "TempItemDetail")] = rst.ResultSet.Tables[1];
            fillGVMRRItem((DataTable)Session[(this.txtTransactionID.Text + "TempItemDetail")]);

            this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Received Quantity").Visible = false;
            this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Receive Quantity").Visible = false;
            this.gvItemDetail.Columns.Cast<DataControlField>().First(c => c.HeaderText == "Balance Quantity").Visible = false;

            mpClone.Hide();
            txthdnGPID.Text = "";
            hdnCloneGatePass.Value = "1";
        }
    }

    protected void btnGPCloneSearch_Click(object sender, EventArgs e)
    {
        PanelGPClone.Visible = true;
        Result rst1 = objMRR.GetSearchItemGPClone(Convert.ToInt32(lblPropertyID.Text), txtGPItemSearch.Text.Trim(), txtGPItemSearch.Text.Equals(string.Empty) ? hdnItemID.Value = string.Empty : hdnItemID.Value, User.Identity.Name);
        gvGPClone.DataSource = rst1.ResultSet.Tables[0];
        gvGPClone.DataBind();
        mpClone.Show();
    }

    protected void rbdGPIds_CheckedChanged(object sender, EventArgs e)
    {
        RadioButton selectButton = ((RadioButton)(sender));
        GridViewRow row = ((GridViewRow)(selectButton.Parent.Parent));
        int a = row.RowIndex;
        foreach (GridViewRow rw in gvGPClone.Rows)
        {
            if (selectButton.Checked)
            {
                if ((rw.RowIndex != a))
                {
                    RadioButton rd = ((RadioButton)(rw.FindControl("rbdGPIds")));
                    rd.Checked = false;
                }
            }
        }
        mpClone.Show();
    }

    #endregion

    #region EnableNDisableApproval

    private void EnableNDisableApproval_1()
    {
        this.ddlCheckedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtCheckedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ddlCheckedBy.Visible = true;
        this.ddlCheckedBy.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        ButtonAppDisAppShowHide();

        this.ApprovalSequence_1.Text = "1";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved2).ToString();
        imgExpectedReturndate.Visible = false;
    }

    private void EnableNDisableApproval_2()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        this.ddlApprovedBy.Enabled = false;
        this.txtApprovedDate.Enabled = false;
        this.ddlApprovedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "2";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved3).ToString();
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
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;
        this.ddlApprovedBy3.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate3.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "3";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved4).ToString();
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
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;
        this.ddlApprovedBy4.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate4.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "4";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved5).ToString();
    }

    private void EnableNDisableApproval_5()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;
        this.ddlApprovedBy5.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate5.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "5";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved6).ToString();
    }

    private void EnableNDisableApproval_6()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;

        this.ddlApprovedBy6.Visible = true;
        this.txtApprovedDate6.Visible = true;
        this.lblApprovedBy6.Visible = true;
        this.ddlApprovedBy6.Enabled = false;
        this.txtApprovedDate6.Enabled = false;
        this.ddlApprovedBy6.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate6.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "6";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved7).ToString();

    }

    private void EnableNDisableApproval_7()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;

        this.ddlApprovedBy6.Visible = true;
        this.txtApprovedDate6.Visible = true;
        this.lblApprovedBy6.Visible = true;
        this.ddlApprovedBy6.Enabled = false;
        this.txtApprovedDate6.Enabled = false;

        this.ddlApprovedBy7.Visible = true;
        this.txtApprovedDate7.Visible = true;
        this.lblApprovedBy7.Visible = true;
        this.ddlApprovedBy7.Enabled = false;
        this.txtApprovedDate7.Enabled = false;
        this.ddlApprovedBy7.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate7.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "7";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved8).ToString();

    }

    private void EnableNDisableApproval_8()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;

        this.ddlApprovedBy6.Visible = true;
        this.txtApprovedDate6.Visible = true;
        this.lblApprovedBy6.Visible = true;
        this.ddlApprovedBy6.Enabled = false;
        this.txtApprovedDate6.Enabled = false;

        this.ddlApprovedBy7.Visible = true;
        this.txtApprovedDate7.Visible = true;
        this.lblApprovedBy7.Visible = true;
        this.ddlApprovedBy7.Enabled = false;
        this.txtApprovedDate7.Enabled = false;

        this.ddlApprovedBy8.Visible = true;
        this.txtApprovedDate8.Visible = true;
        this.lblApprovedBy8.Visible = true;
        this.ddlApprovedBy8.Enabled = false;
        this.txtApprovedDate8.Enabled = false;
        this.ddlApprovedBy8.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate8.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "8";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved9).ToString();

    }

    private void EnableNDisableApproval_9()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;

        this.ddlApprovedBy6.Visible = true;
        this.txtApprovedDate6.Visible = true;
        this.lblApprovedBy6.Visible = true;
        this.ddlApprovedBy6.Enabled = false;
        this.txtApprovedDate6.Enabled = false;

        this.ddlApprovedBy7.Visible = true;
        this.txtApprovedDate7.Visible = true;
        this.lblApprovedBy7.Visible = true;
        this.ddlApprovedBy7.Enabled = false;
        this.txtApprovedDate7.Enabled = false;

        this.ddlApprovedBy8.Visible = true;
        this.txtApprovedDate8.Visible = true;
        this.lblApprovedBy8.Visible = true;
        this.ddlApprovedBy8.Enabled = false;
        this.txtApprovedDate8.Enabled = false;

        this.ddlApprovedBy9.Visible = true;
        this.txtApprovedDate9.Visible = true;
        this.lblApprovedBy9.Visible = true;
        this.ddlApprovedBy9.Enabled = false;
        this.txtApprovedDate9.Enabled = false;
        this.ddlApprovedBy9.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate9.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "9";
        lblRoutingReason.Text = ((int)AMR_ROUTING_REASONS.Approved10).ToString();

    }

    private void EnableNDisableApproval_10()
    {
        this.ddlCheckedBy.Enabled = false;
        this.ddlCheckedBy.Visible = true;
        this.txtCheckedDate.Enabled = false;
        this.txtCheckedDate.Visible = true;
        this.lblApprovedBy1.Visible = true;
        this.ddlApprovedBy.Visible = true;
        this.txtApprovedDate.Visible = true;
        this.lblApprovedBy2.Visible = true;
        ButtonAppDisAppShowHide();

        this.ddlApprovedBy3.Visible = true;
        this.txtApprovedDate3.Visible = true;
        this.lblApprovedBy3.Visible = true;
        this.ddlApprovedBy3.Enabled = false;
        this.txtApprovedDate3.Enabled = false;

        this.ddlApprovedBy4.Visible = true;
        this.txtApprovedDate4.Visible = true;
        this.lblApprovedBy4.Visible = true;
        this.ddlApprovedBy4.Enabled = false;
        this.txtApprovedDate4.Enabled = false;

        this.ddlApprovedBy5.Visible = true;
        this.txtApprovedDate5.Visible = true;
        this.lblApprovedBy5.Visible = true;
        this.ddlApprovedBy5.Enabled = false;
        this.txtApprovedDate5.Enabled = false;

        this.ddlApprovedBy6.Visible = true;
        this.txtApprovedDate6.Visible = true;
        this.lblApprovedBy6.Visible = true;
        this.ddlApprovedBy6.Enabled = false;
        this.txtApprovedDate6.Enabled = false;

        this.ddlApprovedBy7.Visible = true;
        this.txtApprovedDate7.Visible = true;
        this.lblApprovedBy7.Visible = true;
        this.ddlApprovedBy7.Enabled = false;
        this.txtApprovedDate7.Enabled = false;

        this.ddlApprovedBy8.Visible = true;
        this.txtApprovedDate8.Visible = true;
        this.lblApprovedBy8.Visible = true;
        this.ddlApprovedBy8.Enabled = false;
        this.txtApprovedDate8.Enabled = false;

        this.ddlApprovedBy9.Visible = true;
        this.txtApprovedDate9.Visible = true;
        this.lblApprovedBy9.Visible = true;
        this.ddlApprovedBy9.Enabled = false;
        this.txtApprovedDate9.Enabled = false;

        this.ddlApprovedBy10.Visible = true;
        this.txtApprovedDate10.Visible = true;
        this.lblApprovedBy10.Visible = true;
        this.ddlApprovedBy10.Enabled = false;
        this.txtApprovedDate10.Enabled = false;
        this.ddlApprovedBy10.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
        this.txtApprovedDate10.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
        this.ApprovalSequence_1.Text = "10";

    }

    private void ButtonAppDisAppShowHide()
    {
        if ((Request.QueryString["SentTo"].Contains(User.Identity.Name)))
        {
            btnSave.Visible = false;
            btnGPTemplateClone.Visible = false;
            PanelGPClone.Visible = false;
            btnApproved.Visible = true;
            if (rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))) && IsItemCheckedOut && chkIsClosed.Checked == false && Request.QueryString["SentTo"].Contains(User.Identity.Name))
            {
                btnDisApproved.Visible = false;
                btnSentBack.Visible = false;
            }
            else
            {
                btnDisApproved.Visible = true;
                btnSentBack.Visible = true;
            }
        }
    }

    private void showEditable()
    {
        rblIsReturnable.Enabled = false;

        this.gvItemDetail.Columns[0].Visible = true;
        this.gvItemDetail.ShowFooter = true;
        this.gvItemDetail.Enabled = true;

        this.gvSourceDetail.Columns[0].Visible = true;
        this.gvSourceDetail.ShowFooter = true;
        this.gvSourceDetail.Enabled = true;
        this.gvSourceDetail.FooterRow.Visible = true;

        this.gvAttachmentDetail.Columns[0].Visible = true;
        this.gvAttachmentDetail.ShowFooter = true;
        this.gvAttachmentDetail.Enabled = true;
        this.gvAttachmentDetail.FooterRow.Visible = true;

        HideAttachmentDeleteOption();

        if (!rblIsReturnable.SelectedValue.Equals(Convert.ToString(Convert.ToInt32(EnumGatePass.Returnable))))
        {
            lblTotalAmount.Visible = true;
            txtTotalAmount.Visible = true;
            txtTotalAmount.Enabled = true;
        }

        txtIssueTo.Enabled = true;
        ddlReason.Enabled = true;
        txtGatePassInstructions.Enabled = true;

        txtRequestForDepartment.Enabled = true;

        Session["EmployeeORDepart"] = ddlRFTypeID.SelectedValue;
        hdnIsEditable.Value = "1";

        gvItemDetail.FooterRow.Visible = true;
        Result rstSourceDetail = objMRR.GetGatePassSourceDetailData(ddlRFTypeID.SelectedValue, hdnIssueToID.Value, Convert.ToInt32(lblPropertyID.Text));
        if (Convert.ToBoolean(rstSourceDetail.IsSuccessful))
        {
            HttpContext.Current.Session["IssueIDs"] = rstSourceDetail.ResultSet.Tables[0];
        }
        //btnAddItem.Visible = true;
        txtExpectedReturndate.Enabled = true;
        imgExpectedReturndate.Visible = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);
        rfvExpectedReturndate.Enabled = (txtExpectedReturndate.Visible && txtExpectedReturndate.Enabled);

    }

    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [WebMethod()]
    public static string[] GetEmployeeORSupplierList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        object requesttype = HttpContext.Current.Session["EmployeeORDepart"];
        List<string> suggestions = new List<string>();
        if (!string.IsNullOrEmpty(requesttype.ToString()))
        {
            if ((requesttype.ToString().Equals("S") && requesttype != null))
            {
                dt = ((DataTable)(HttpContext.Current.Session["RequiredSuppliers"]));
            }
            else if (((requesttype.ToString().Equals("B")) && requesttype != null))
            {
                dt = ((DataTable)(HttpContext.Current.Session["RequiredProperty"]));
            }
            else if (((requesttype.ToString().Equals("O")) && requesttype != null))
            {
                dt = ((DataTable)(HttpContext.Current.Session["RequiredOther"]));
            }
        }

        if (dt != null && requesttype.ToString().Equals("S"))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Name Like  \'%" + (prefixText + "%\' "));
            dv.Sort = "Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Name"].ToString()), dvr["ID"].ToString()));
                    indx++;
                }
            }
        }

        if (dt != null && requesttype.ToString().Equals("B"))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Name Like  \'%" + (prefixText + "%\' "));
            dv.Sort = "Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Name"].ToString()), dvr["ID"].ToString()));
                    indx++;
                }
            }
        }
        if (dt != null && requesttype.ToString().Equals("O"))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Name Like  \'%" + (prefixText + "%\' "));
            dv.Sort = "Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Name"].ToString()), dvr["ID"].ToString()));
                    indx++;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetIssueIDList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        dt = ((DataTable)(HttpContext.Current.Session["IssueIDs"]));

        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Transaction_ID like  \'%" + (prefixText + ("%\' OR Transaction_ID Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Transaction_ID Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString() + " | " + dvr["Required_For"].ToString() + " | " + dvr["Issue_ID"].ToString(), dvr["Issue_ID"].ToString()));
                    indx++;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetItemsByCategoryId(string prefixText, int count)
    {
        DataTable dt;
        dt = null;
        DataView dv;
        dv = null;
        List<string> suggestions = new List<string>();
        dt = ((DataTable)(HttpContext.Current.Session["Item_Category_Detail"]));
        if (!(dt == null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name LIKE \'%"
                        + (prefixText + "%\' "));
            dv.Sort = "Item_Name ASC";
            string c = prefixText;
            decimal Num = 0;
            int index = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((index <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem((dvr["Item_ID"].ToString() + (" | " + dvr["Item_Name"].ToString())), dvr["Item_ID"].ToString()));
                    index = (index + 1);
                }
            }
        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        GatePassBO objMRR = new GatePassBO();
        dt = objMRR.GetItemAllData(AppUtility.GetEmployeeBranchID).ResultSet.Tables[0];
        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Item_Name LIKE \'%" + (prefixText + ("%\' OR Item_ID Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Item_Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_Name"].ToString(), dvr["Item"].ToString()));
                    indx++;
                }

            }
        }

        return suggestions.ToArray();


    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetDepartmentList(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();

        GatePassBO objMRR = new GatePassBO();
        dt = objMRR.GetDepartmentAllData().ResultSet.Tables[0];
        if ((!(dt == null) || (dt.Rows.Count == 0)))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = ("Department_Name LIKE \'%" + (prefixText + ("%\' OR Department_Name Like \'%" + (prefixText + "%\'"))));
            dv.Sort = "Department_Name Asc";
            string c = prefixText;
            int indx = 0;
            foreach (DataRowView dvr in dv)
            {
                if ((indx <= count))
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Department_Name"].ToString(), dvr["Department"].ToString()));
                    indx++;
                }

            }
        }

        return suggestions.ToArray();


    }
}
    #endregion