using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using Inventory.InventoryBOL;
using System.IO;
using System.Web.Security;
using System.Collections.Generic;
// added by zubaid for pdf convertion
//using iTextSharp.text;
//using iTextSharp.text.pdf;
//using iTextSharp.text.html.simpleparser;

public partial class CashMemorandumInvoice : Page
{

    #region Declaration
    int CashMemoInvoiceFormID = 324;
    string _TransactionID;
    long _InvoiceID;
    string CompanyName;
    CashMemorandumInvoiceBO CashMemoBO;
    clsSetup _cls;
    MailMessage mail;
    SmtpClient smtp;
    #endregion

    #region Procedures

    private void InputsEnablenDisable(bool status)
    {
        this.txtSupplier.Enabled = status;
        this.txtPOID.Enabled = status;
        this.txtRefNo.Enabled = status;
        this.ddlStatus.Enabled = status;
        this.ddlStatus.Visible = !status;
        this.lblStatus.Visible = !status;
        this.btnAddItem.Visible = status;
        this.btnCalculateTotalSaleAmount.Visible = status;
        this.gvSalesTaxInvoiceItemDetail.Enabled = status;
        this.ddlPreparedBy.Enabled = status;
        this.txtPreparedDate.Enabled = status;
        this.txtSendingReason.Enabled = status;
        btnSubmit.Visible = status;
    }

    public void LoadStartupData()
    {
        Result rst = CashMemoBO.GetStartUpData(User.Identity.Name);
        if ((bool)rst.IsSuccessful)
        {
            Session["SupplierList"] = rst.ResultSet.Tables[0];

            this.lblProperty.Text = rst.ResultSet.Tables[1].Rows[0]["Property_Name"].ToString();
            this.lblPropertyID.Text = rst.ResultSet.Tables[1].Rows[0]["Property_ID"].ToString();
            this.lblDepartment.Text = rst.ResultSet.Tables[1].Rows[0]["Deparment_Name"].ToString();
            this.lblDepartmentID.Text = rst.ResultSet.Tables[1].Rows[0]["Department_ID"].ToString();

            this.lblerror.Text = "";
        }
        else
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = rst.Message.ToString().Trim();
            return;
        }
    }

    protected void LoadCashMemoInvoiceData(DataSet ds)
    {
        if ((ds.Tables[0].Rows.Count > 0))
        {
            this.txtTransactionDate.Text = string.Format("{0:dd/MM/yyy}", ds.Tables[0].Rows[0]["Cash_Memo_Date"]);
            this.txtTransactionID.Text = ds.Tables[0].Rows[0]["Transaction_ID"].ToString();
            this.txtSupplier.Text = ds.Tables[0].Rows[0]["Supplier_Name"].ToString();
            this.hdnSupplier.Value = ds.Tables[0].Rows[0]["Supplier_ID"].ToString();
            this.lblDepartment.Text = ds.Tables[0].Rows[0]["Department_Name"].ToString();
            this.lblDepartmentID.Text = ds.Tables[0].Rows[0]["Department_ID"].ToString();
            this.lblProperty.Text = ds.Tables[0].Rows[0]["Property"].ToString();
            this.lblPropertyID.Text = ds.Tables[0].Rows[0]["Property_ID"].ToString();
            this.txtPOID.Text = ds.Tables[0].Rows[0]["Purchase_Order_ID"].ToString();
            this.hdnPOID.Value = ds.Tables[0].Rows[0]["PO_ID"].ToString();
            this.txtRefNo.Text = ds.Tables[0].Rows[0]["Ref_No"].ToString();
            this.ddlStatus.SelectedValue = ds.Tables[0].Rows[0]["Is_Ative"].ToString();
            if (ds.Tables[0].Rows[0]["Prepared_By_ID"] != DBNull.Value)
            {
                this.ddlPreparedBy.Items.Clear();
                this.ddlPreparedBy.Items.Add(new ListItem(ds.Tables[0].Rows[0]["Prepared_EMP_Name"].ToString().Trim(), ds.Tables[0].Rows[0]["Prepared_By_ID"].ToString().Trim()));
                this.txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables[0].Rows[0]["Prepared_Date"]);
            }
            if (ds.Tables[0].Rows[0]["Modified_By_ID"] != DBNull.Value)
            {
                this.ddlModifiedBy.Items.Clear();
                this.ddlModifiedBy.Items.Add(new ListItem(ds.Tables[0].Rows[0]["Modified_Emp_Name"].ToString(), ds.Tables[0].Rows[0]["Modified_By_ID"].ToString().Trim()));
                this.txtModifiedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables[0].Rows[0]["Modified_Date"]);
            }
            this.gvSalesTaxInvoiceItemDetail.DataSource = ds.Tables[1];
            this.gvSalesTaxInvoiceItemDetail.DataBind();
            this.gvForwardSummary.DataSource = ds.Tables[2];
            this.gvForwardSummary.DataBind();
            this.lblerror.Text = "";
        }
        else
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = "The record couldn't be fetched!";
        }

    }

    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/" + (sp[0] + ("/" + sp[2])))));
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
        try
        {
            CashMemoBO = new CashMemorandumInvoiceBO();
            if ((_cls == null))
            {
                _cls = new clsSetup();
            }

            if (!Page.IsPostBack)
            {
                ViewState["str"] = "";
                Session["UserName"] = User.Identity.Name;
                if ((Session["InvoicingUserRights"] == null))
                {
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    // 'Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Invoicing)
                    Result rst = userBO.GetUserRightsNew(User.Identity.Name);
                    if ((bool)rst.IsSuccessful)
                    {
                        if ((rst.ResultSet.Tables[0].Rows.Count > 0))
                        {
                            Session["InvoicingUserRights"] = rst.ResultSet.Tables[0];
                            Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"];
                        }
                        else
                        {
                            Alert.Show("You aren't allowed to access the page!");
                            Response.Redirect("../../Default4.aspx", true);
                        }
                    }
                }

                aceAB.ContextKey = CashMemoInvoiceFormID.ToString();
                if ((UtilityMethods.IsRightAllowed((DataTable)Session["InvoicingUserRights"], CashMemoInvoiceFormID, "CanView") == false))
                {
                    Response.Write("<Script Language=JavaScript>alert('You don't have view rights of this form!')</Script>");
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../Default4.aspx'</Script>");
                }
                if ((Request.QueryString["OperationMode"] == "Add"))
                {
                    RemoveSession();
                    if (!(this.ddlPreparedBy.Items.Count > 0))
                    {
                        if (UtilityMethods.IsRightAllowed((DataTable)Session["InvoicingUserRights"], CashMemoInvoiceFormID, "CanPrepare"))
                        {
                            this.ddlPreparedBy.Items.Clear();
                            this.ddlPreparedBy.Items.Add(new System.Web.UI.WebControls.ListItem(User.Identity.Name, User.Identity.Name));
                            this.txtPreparedDate.Text = string.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
                            this.ddlPreparedBy.Enabled = true;
                            this.txtTransactionDate.Text = string.Format("{0:dd/MM/yyyy}", DateTime.Now);
                            this.LoadStartupData();
                            this.InputsEnablenDisable(true);
                        }
                        else
                        {
                            Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a Cash Memorandum Invoice!')</Script>");
                            Response.Write("<Script Language=JavaScript>parent.location.href='../../Default4.aspx'</Script>");
                        }

                    }

                }

                if ((Request.QueryString["OperationMode"] == "Edit"))
                {
                    Result rst = new Result();
                    // here load all data
                    if (!string.IsNullOrEmpty(Session["RoutingCashMemoID"].ToString()))
                    {
                        this.hdnRoutingID.Value = Session["RoutingCashMemoID"].ToString();
                        if (!string.IsNullOrEmpty(hdnRoutingID.Value))
                        {
                            _InvoiceID = Convert.ToInt64(this.hdnRoutingID.Value);
                        }
                    }

                    rst = CashMemoBO.GetCashMemoInvoiceData(_InvoiceID);

                    if ((bool)rst.IsSuccessful)
                    {
                        //Session["CashmemosentTo"] = "p2padmin";
                        if (!string.IsNullOrEmpty(Session["CashmemosentTo"].ToString()))
                        {
                            this.hdnRoutingSentTo.Value = Session["CashmemosentTo"].ToString();
                        }

                        this.LoadStartupData();
                        this.LoadCashMemoInvoiceData(rst.ResultSet);
                        InputsEnablenDisable(false);
                        this.lblerror.Text = "";
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = rst.Message.ToString();
                    }

                }
            }

        }
        catch (Exception ex)
        {
            lblerror.Text = ex.Message.ToString().Trim();
        }

    }

    private void sendMail(string Transaction_ID)
    {
        try
        {
            string Prefix = Transaction_ID.Substring(0, 3);
            if ((Prefix == "PSL"))
            {
                CompanyName = "Pakistan Services Limited";
            }
            else
            {
                CompanyName = "Hashwani Hotels Limited";
            }

            DataTable dt = (DataTable)Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"];
            string _emailDomain = AppUtility.GetEmailDomain;
            string SupplierEmail;
            string EmailTo;
            string Subject;
            Result rst = new Result();
            //this.SalesTaxInvoiceBO.Get_Employee_Email(this.txtSendTo.Text.Trim());
            // Dim rstEmailInitiator As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(ViewState("POID"))
            Result rstPRID_InitiatorEmail = new Result();
            //this.SalesTaxInvoiceBO.GetPRIDByPOID(ViewState["POID"].ToString(), Session["RNTransactionID"].ToString());
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                EmailTo = rst.ResultSet.Tables[0].Rows[0]["Email"].ToString();
                this.lblerror.Text = "";
            }
            else
            {
                this.lblerror.Text = "Employee email address is not defined in profile!";
                return;
            }

            // If Request.QueryString("OperationMode") = "Add" Then
            //     ''Purchase Order Initator
            //     Subject = "Invoice No." & Transaction_ID & ""
            //     Dim MailBody(7) As String
            //     MailBody(0) = "Dear User"
            //     MailBody(1) = "The following Invoice on UBL P2P Portal has been arrived into your Pending Action for necessary approval and processing:"
            //     MailBody(2) = "Invoice No.:"
            //     MailBody(3) = Transaction_ID
            //     MailBody(4) = "Purchase Order No.:"
            //     MailBody(5) = ViewState("POID")
            //     MailBody(6) = "Please access the Invoice by Invoice No. at the following link: " + "<br>" +
            //                     System.Configuration.ConfigurationManager.AppSettings("TestDashboardLink")
            //     Dim EmailFormating As EmailFormating = New EmailFormating
            //     EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4, ConfigurationManager.AppSettings("InvoiceAccountOfficer"))
            //     SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, ddlCustomer.SelectedValue, EmailTo, "S", "E")
            if ((Request.QueryString["OperationMode"] == "Auto"))
            {
                Result rst2 = new Result();
                //this.SalesTaxInvoiceBO.Get_Supplier_Email(Convert.ToInt32(this.ddlCustomer.SelectedValue));
                if ((rst2.ResultSet.Tables[0].Rows.Count > 0))
                {
                    SupplierEmail = rst2.ResultSet.Tables[0].Rows[0]["Email"].ToString();
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Text = "Supplier email address is not defined in profile!";
                    return;
                }

                // 'Purchase Order Initator
                // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " "
                // Subject = CompanyName & "-P2P-" & Transaction_ID
                // Subject = "Invoice No. " & Transaction_ID & " generated!"
                string[] MailBody = new string[15];
                // MailBody(0) = "Respected User"
                // MailBody(1) = "Payment Advice against your PR has been generated successfully and is pending in your bucket for necessary acceptance and processing. The attached payment advice has also been forwarded to supplier."
                // MailBody(2) = "Payment Advice No.: "
                // MailBody(3) = Transaction_ID
                // MailBody(4) = "PO No.: "
                // MailBody(5) = ViewState("POID")
                // MailBody(6) = "PR No.: "
                // MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
                // MailBody(8) = "Item: "
                // MailBody(9) = dt.Rows(0)("Item_Name")
                // MailBody(10) = "Total Price (PKR): "
                // MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
                // MailBody(12) = "Supplier: "
                // MailBody(13) = ddlCustomer.SelectedItem.Text
                // MailBody(14) = "Please click following link to view details of Payment Advice: " + "<br>" +
                //                 System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "<br>"
                EmailFormating EmailFormating = new EmailFormating();
                // EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4, ConfigurationManager.AppSettings("InvoiceAccountOfficer"), Transaction_ID.ToString())
                // 'EmailFormating.SendEmail("aa.tejari@zahdangroup.com", Subject, MailBody, 4, ConfigurationManager.AppSettings("InvoiceAccountOfficer"), Transaction_ID.ToString())
                // SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, EmailTo, "S", "E")
                // SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, "aa.tejari@zahdangroup.com", "S", "E")
                // 'Email For Supplier 
                // MailBody(0) = "Dear Supplier"
                // MailBody(1) = "The attached Invoice on UBL P2P Portal has been generated and forwarded to buyer for acceptance and payment processing."
                // MailBody(2) = "Invoice No.:"
                // MailBody(3) = Transaction_ID
                // MailBody(4) = "Purchase Order No.:"
                // MailBody(5) = ViewState("POID")
                // MailBody(6) = " "
                // Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Invoice No. " & Transaction_ID & " generated!"
                // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " "
                Subject = (CompanyName + (" -P2P- " + Transaction_ID));
                MailBody[0] = "Respected Supplier";
                MailBody[1] = "The attached Payment Advice on Hashoo P2P Portal has been generated and forwarded to buyer for acceptanc" +
                "e and payment processing.";
                MailBody[2] = "Payment Advice No.: ";
                MailBody[3] = Transaction_ID;
                MailBody[4] = "PO No.: ";
                MailBody[5] = ViewState["POID"].ToString();
                MailBody[6] = "PR No.: ";
                MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                MailBody[8] = "Item: ";
                MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                MailBody[10] = "Total Price (PKR): ";
                //MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                MailBody[12] = "Supplier: ";
                MailBody[13] = String.Empty;//ddlCustomer.SelectedItem.Text;
                MailBody[14] = CompanyName;
                EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables[1].Rows[0]["Email"].ToString(), Transaction_ID.ToString());
                //SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), SupplierEmail, 'S', 'E');
            }
            else if ((Request.QueryString["OperationMode"] == "Edit"))
            {
                Result rst2 = new Result();
                //this.SalesTaxInvoiceBO.Get_Supplier_Email(Convert.ToInt32(this.ddlCustomer.SelectedValue));
                if ((rst2.ResultSet.Tables[0].Rows.Count > 0))
                {
                    //if (((chkApproved1.Checked == true) && (chkApproved1.Enabled == true)))
                    //{
                    //    EmailFormating EmailFormating = new EmailFormating();
                    //    //  Email to Initiator
                    //    // Subject = "Invoice No. " & Transaction_ID & " Accepted!"
                    //    // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Accepted! "
                    //    Subject = ("UBL Procure-To-Pay " + Transaction_ID);
                    //    string[] MailBody = new string[15];
                    //    MailBody[0] = "Respected User";
                    //    MailBody[1] = "Payment Advice against your PR has been accepted successfully. Details are as follows:";
                    //    MailBody[2] = "Payment Advice No.: ";
                    //    MailBody[3] = Transaction_ID;
                    //    MailBody[4] = "PO No.: ";
                    //    MailBody[5] = ViewState["POID"].ToString();
                    //    MailBody[6] = "PR No.: ";
                    //    MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    MailBody[8] = "Item: ";
                    //    MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                    //    MailBody[10] = "Total Price (PKR): ";
                    //    MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                    //    MailBody[12] = "Supplier: ";
                    //    MailBody[13] = ddlCustomer.SelectedItem.Text;
                    //    MailBody[14] = ("Please click following link to view details of Payment Advice: " + ("<br>" + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "<br>")));
                    //    EmailFormating.SendEmail(rstPRID_InitiatorEmail.ResultSet.Tables[1].Rows[0][0].ToString(), Subject, MailBody, 4);
                    //    SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), EmailTo, 'E', 'E');
                    //    //  Email to Payment Approver
                    //    // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Accepted!"
                    //    Subject = ("UBL Procure-To-Pay " + Transaction_ID);
                    //    MailBody[0] = "Respected User";
                    //    MailBody[1] = "A Payment Advice is pending in your bucket for necessary payment. Details are as follows:";
                    //    MailBody[2] = "Payment Advice No.: ";
                    //    MailBody[3] = Transaction_ID;
                    //    MailBody[4] = "PO No.: ";
                    //    MailBody[5] = ViewState["POID"].ToString();
                    //    MailBody[6] = "PR No.: ";
                    //    MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    MailBody[8] = "Item: ";
                    //    MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                    //    MailBody[10] = "Total Price (PKR): ";
                    //    MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                    //    MailBody[12] = "Supplier: ";
                    //    MailBody[13] = ddlCustomer.SelectedItem.Text;
                    //    MailBody[14] = ("Please click following link to view details of Payment Advice: " + ("<br>" + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "<br>")));
                    //    EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4);
                    //    SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), EmailTo, 'E', 'E');
                    //    //  Email to Supplier
                    //    SupplierEmail = rst2.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    // Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Invoice No. " & Transaction_ID & " Accepted!"
                    //    // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Accepted! "
                    //    Subject = ("UBL Procure-To-Pay " + Transaction_ID);
                    //    MailBody[0] = "Respected Supplier";
                    //    MailBody[1] = "Payment Advice on UBL P2P Portal has been accepted and processed for payment. Details are as follows:" +
                    //    "";
                    //    MailBody[2] = "Payment Advice No.: ";
                    //    MailBody[3] = Transaction_ID;
                    //    MailBody[4] = "PO No.: ";
                    //    MailBody[5] = ViewState["POID"].ToString();
                    //    MailBody[6] = "PR No.: ";
                    //    MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    MailBody[8] = "Item: ";
                    //    MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                    //    MailBody[10] = "Total Price (PKR): ";
                    //    MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                    //    MailBody[12] = "Supplier: ";
                    //    MailBody[13] = ddlCustomer.SelectedItem.Text;
                    //    MailBody[14] = "";
                    //    EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4);
                    //    SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), rst2.ResultSet.Tables[0].Rows[0][0].ToString(), 'E', 'S');
                    //}
                    //else if (((chkApproved2.Checked == true)
                    //            && (chkApproved2.Enabled == true)))
                    //{
                    //    string PreparedEmail = "";
                    //    Result rst3 = this.SalesTaxInvoiceBO.Get_Employee_Email(this.ddlApproved1By.SelectedValue);
                    //    if ((rst3.ResultSet.Tables[0].Rows.Count > 0))
                    //    {
                    //        PreparedEmail = rst3.ResultSet.Tables[0].Rows[0]["Email"].ToString();
                    //        this.lblerror.Text = "";
                    //    }
                    //    else
                    //    {
                    //        this.lblerror.Text = "Employee email address is not defined in profile!";
                    //        return;
                    //    }

                    //    //  Email To Purchase Order Initator and cc to order for
                    //    // Subject = "Invoice No. " & Transaction_ID & " Paid!"
                    //    // Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Paid! "
                    //    Subject = ("UBL Procure-To-Pay " + Transaction_ID);
                    //    string[] MailBody = new string[15];
                    //    MailBody[0] = "Respected User";
                    //    MailBody[1] = "Payment against your PR has been processed successfully. Details are as follows: ";
                    //    MailBody[2] = "Payment Advice No.: ";
                    //    MailBody[3] = Transaction_ID;
                    //    MailBody[4] = "PO No.: ";
                    //    MailBody[5] = ViewState["POID"].ToString();
                    //    MailBody[6] = "PR No.: ";
                    //    MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    MailBody[8] = "Item: ";
                    //    MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                    //    MailBody[10] = "Total Price (PKR): ";
                    //    MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                    //    MailBody[12] = "Supplier: ";
                    //    MailBody[13] = ddlCustomer.SelectedItem.Text;
                    //    MailBody[14] = ("Please click following link to view details of Payment Advice: " + ("<br>" + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "<br>")));
                    //    EmailFormating EmailFormating = new EmailFormating();
                    //    EmailFormating.SendEmail(PreparedEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables[2].Rows[0][0].ToString());
                    //    SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), EmailTo, 'E', 'E');
                    //    //  Email To Supplier
                    //    SupplierEmail = rst2.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    // Subject = "UBL Procure-To-Pay Invoice No. " & Transaction_ID & " Paid!"
                    //    // Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Invoice No. " & Transaction_ID & " Paid!"
                    //    Subject = ("UBL Procure-To-Pay " + Transaction_ID);
                    //    MailBody[0] = "Respected Supplier";
                    //    MailBody[1] = "Payment Advice on UBL P2P Portal has been paid. Details are as follows:";
                    //    MailBody[2] = "Payment Advice No.: ";
                    //    MailBody[3] = Transaction_ID;
                    //    MailBody[4] = "PO No.: ";
                    //    MailBody[5] = ViewState["POID"].ToString();
                    //    MailBody[6] = "PR No.: ";
                    //    MailBody[7] = rstPRID_InitiatorEmail.ResultSet.Tables[0].Rows[0][0].ToString();
                    //    MailBody[8] = "Item: ";
                    //    MailBody[9] = dt.Rows[0]["Item_Name"].ToString();
                    //    MailBody[10] = "Total Price (PKR): ";
                    //    MailBody[11] = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##");
                    //    MailBody[12] = "Supplier: ";
                    //    MailBody[13] = ddlCustomer.SelectedItem.Text;
                    //    MailBody[14] = "";
                    //    EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4);
                    //    SalesTaxInvoiceBO.InsertEmailLogs(CashMemoInvoiceFormID, Transaction_ID, Convert.ToInt64(AppUtility.GetEmployeeID), rst2.ResultSet.Tables[0].Rows[0][0].ToString(), 'E', 'S');
                    //}

                }

            }

            // Dim _Mail As New MailMessage(User.Identity.Name & "@" & _emailDomain, EmailTo)
        }
        catch (Exception ex)
        {
            // Me.lblerror.Text = ex.ToString
            this.lblerror.Text = "SMTP problem , email is not sent!";
        }

    }

    protected void btnSubmit_Click(object sender, System.EventArgs e)
    {
        Result rst = new Result();
        try
        {
            if ((Request.QueryString["OperationMode"] == "Add"))
            {
                Page.Validate();
                if ((Page.IsValid == true))
                {
                    DataTable dt = (DataTable)Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"];
                    dt.Columns.Remove("Item_Name");
                    dt.Columns.Remove("PO_Qty");
                    dt.Columns.Remove("Measurement_Type");
                    dt.Columns.Remove("Total_Amount");
                    dt.AcceptChanges();
                    Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"] = dt;

                    rst = CashMemoBO.InsertRecord(DateTime.ParseExact(txtTransactionDate.Text, "dd/MM/yyyy", null), Convert.ToInt32(hdnSupplier.Value), Convert.ToInt32(lblDepartmentID.Text), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(hdnPOID.Value), txtRefNo.Text.Trim(), txtSendingReason.Text.Trim(), ddlPreparedBy.SelectedItem.ToString().Trim(), ddlPreparedBy.SelectedItem.ToString().Trim(), ddlPreparedBy.SelectedItem.ToString().Trim(), CashMemoInvoiceFormID, Convert.ToInt32(AppUtility.GetEmployeeID), dt);
                    if ((bool)rst.IsSuccessful)
                    {
                        RemoveSession();
                        ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "click1", "alert('The Cash Memo Invoice ID: " + txtTransactionID.Text.Trim() + " has been saved and closed successfully.');window.location.href='../../default4.aspx'", true);
                    }
                    else
                    {
                        lblerror.Text = rst.Message.ToString().Trim();
                    }
                }

            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.Message.ToString();
        }

    }

    protected void btnCalculateTotalSaleAmount_Click(object sender, System.EventArgs e)
    {
        DataTable dtItemdetail = (DataTable)Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"];
        if ((gvSalesTaxInvoiceItemDetail.Rows.Count > 0))
        {
            foreach (GridViewRow row in gvSalesTaxInvoiceItemDetail.Rows)
            {
                TextBox UnitPrice = ((TextBox)(row.FindControl("txtUnitAmountEdit")));
                TextBox Qty = ((TextBox)(row.FindControl("txtQuantityEdit")));
                if ((!string.IsNullOrEmpty(Qty.Text) && !string.IsNullOrEmpty(UnitPrice.Text)) && (Convert.ToDecimal(Qty.Text) > 0 && Convert.ToDecimal(UnitPrice.Text) > 0))
                {
                    if (Convert.ToDecimal(Qty.Text) <= Convert.ToDecimal(dtItemdetail.Rows[row.RowIndex]["PO_Qty"]))
                    {
                        dtItemdetail.Rows[row.RowIndex]["Total_Amount"] = (Convert.ToDecimal(UnitPrice.Text) * Convert.ToDecimal(Qty.Text)).ToString("###,##0.#0");
                        dtItemdetail.Rows[row.RowIndex]["Quantity"] = Convert.ToDecimal(Qty.Text).ToString("###,##0.#0");
                        dtItemdetail.Rows[row.RowIndex]["Unit_Amount"] = Convert.ToDecimal(UnitPrice.Text).ToString("###,##0.#0");
                        lblerror.Text = string.Empty;
                    }
                    else
                    {
                        lblerror.Text = "Quantity must be less then or equals to available quantity.";
                        return;
                    }
                }
                else
                {
                    lblerror.Text = "Zero quantity/unit price not allowed.";
                    return;
                }
                dtItemdetail.AcceptChanges();
                Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"] = dtItemdetail;
                gvSalesTaxInvoiceItemDetail.DataSource = dtItemdetail;
                gvSalesTaxInvoiceItemDetail.DataBind();
            }
        }

    }

    protected void gvSalesTaxInvoiceItemDetail_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            Page.Validate();
            if (Page.IsValid)
            {
                DataTable dt = (DataTable)Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"];
                TextBox txtItem = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtitem");
                HiddenField hdnItem = (HiddenField)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("hdnItemCode");
                TextBox txtDescriptionAdd = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtDescriptionAdd");
                TextBox txtItemQuantityAdd = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtItemQuantityAdd");
                TextBox txtUnitAmountAdd = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtUnitAmountAdd");
                TextBox txtGSTPercentageAdd = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtGSTPercentageAdd");
                TextBox txtAdditionalTaxPercentageAdd = (TextBox)this.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtAdditionalTaxPercentageAdd");
                // If IsItemValid(hdnItem.Value) = False Then
                //     Me.lblerror.Text = "The item does not exist in the inventory!"
                //     Exit Sub
                // End If
                if ((this.gvSalesTaxInvoiceItemDetail.Rows[0].Visible == false))
                {
                    dt.Rows.Clear();
                }

                DataRow dr = dt.NewRow();
                dr["SNO"] = (dt.Rows[dt.Rows.Count - 1]["SNO"].ToString() + 1);
                dr["Sales_Tax_Invoice_Item_Detail_ID"] = (ViewState["SalesTaxInvoiceItemDetailID"].ToString() + 1);
                dr["Item_ID"] = hdnItem.Value;
                // ddlItemAdd.SelectedValue
                dr["Item_Name"] = txtItem.Text.Substring((hdnItem.Value.Length + 6), (txtItem.Text.Length - (hdnItem.Value.Length + 6)));
                dr["Description"] = txtDescriptionAdd.Text.Trim();
                dr["Quantity"] = txtItemQuantityAdd.Text;
                dr["Unit_Amount"] = txtUnitAmountAdd.Text;
                dr["Total_Amount"] = (Convert.ToDouble(txtItemQuantityAdd.Text) * Convert.ToDouble(txtUnitAmountAdd.Text));
                dr["GST_Percentage"] = txtGSTPercentageAdd.Text;
                dr["GST_Amount"] = ((Convert.ToDouble(txtItemQuantityAdd.Text) * Convert.ToDouble(txtUnitAmountAdd.Text)) * (Convert.ToDouble(txtGSTPercentageAdd.Text) / 100));
                dr["Additional_Tax_Percentage"] = txtAdditionalTaxPercentageAdd.Text;
                dr["Additional_Tax_Amount"] = (((Convert.ToDouble(txtItemQuantityAdd.Text) * Convert.ToDouble(txtUnitAmountAdd.Text)) * (Convert.ToDouble(txtGSTPercentageAdd.Text) / 100)) * (Convert.ToDouble(txtAdditionalTaxPercentageAdd.Text) / 100));
                dr["Total_Amount_Including_Tax"] = ((((Convert.ToDouble(txtItemQuantityAdd.Text) * Convert.ToDouble(txtUnitAmountAdd.Text)) * (Convert.ToDouble(txtGSTPercentageAdd.Text) / 100)) * (Convert.ToDouble(txtAdditionalTaxPercentageAdd.Text) / 100)) + (Convert.ToDouble(txtItemQuantityAdd.Text) * Convert.ToDouble(txtUnitAmountAdd.Text)));
                dt.Rows.Add(dr);
                dt.AcceptChanges();
                ViewState["SalesTaxInvoiceItemDetailID"] = (ViewState["SalesTaxInvoiceItemDetailID"].ToString() + 1);
                Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"] = dt;
                // Me.gvItemDetail.FooterRow.FindControl("txtAvailablequantit") = Convert.ToString(AMRBO.GetAvailablequantity())
                this.gvSalesTaxInvoiceItemDetail.DataSource = dt;
                this.gvSalesTaxInvoiceItemDetail.DataBind();
            }

        }

    }

    protected void ddlCustomer_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        Result rst = new Result();
        //SalesTaxInvoiceBO.GetSalesTaxInvoiceCustomerData(Convert.ToInt64(ddlCustomer.SelectedValue));
        if ((bool)rst.IsSuccessful)
        {
            //this.txtContactPerson.Text = rst.ResultSet.Tables[0].Rows[0]["ContactPerson"].ToString();
            //this.txtAddress.Text = rst.ResultSet.Tables[0].Rows[0]["Address"].ToString();
            //this.txtContactNo.Text = rst.ResultSet.Tables[0].Rows[0]["Phone"].ToString();
            //this.txtSalesTaxNo.Text = rst.ResultSet.Tables[0].Rows[0]["Sales_Tax_No"].ToString();
            //this.txtNTNNo.Text = rst.ResultSet.Tables[0].Rows[0]["NTR_No"].ToString();
        }
        else
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = rst.Message.ToString();
            return;
        }

    }

    protected void RemoveSession() // ' Remove All Session Value into All Session Variable
    {
        Session["SupplierList"] = null;
        Session["MySupplier"] = null;
        Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"] = null;
    }

    protected void btnAddItem_Click(object sender, System.EventArgs e)
    {
        Result rst;
        try
        {
            if (!string.IsNullOrEmpty(hdnPOID.Value))
            {
                rst = CashMemoBO.GetItemDetail(Convert.ToInt32(hdnPOID.Value));
                if ((bool)rst.IsSuccessful)
                {
                    Session[this.txtTransactionID.Text.Trim() + "SalesTaxInvoiceItemDetail"] = rst.ResultSet.Tables[0];
                    gvSalesTaxInvoiceItemDetail.DataSource = rst.ResultSet.Tables[0];
                    gvSalesTaxInvoiceItemDetail.DataBind();
                    lblerror.Text = string.Empty;
                }
                else
                {
                    lblerror.Text = "Please select valid PO.";
                }
            }
            else
            {
                lblerror.Text = "Please select valid PO.";
            }
        }
        catch (Exception ex)
        {
            lblerror.Text = ex.ToString();
        }
    }
    protected void txtSupplier_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(hdnSupplier.Value))
        {
            Session["MySupplier"] = hdnSupplier.Value;
        }
        else
        {
            Session["MySupplier"] = string.Empty;
        }

    }

    #endregion

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetSuppliers(string prefixText, int count)
    {
        DataTable dt;
        DataView dv;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["SupplierList"];
        dv = dt.Copy().DefaultView;
        dv.RowFilter = ("Supplier_Name like  '%" + prefixText + "%'");
        dv.Sort = "Supplier_Name Asc";
        string c = prefixText;
        double Num = 0;
        bool isNum = double.TryParse(c, out Num);
        int indx = 0;
        foreach (DataRowView dvr in dv)
        {
            if ((indx <= count))
            {
                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Supplier_ID"].ToString() + " | " + dvr["Supplier_Name"].ToString(), dvr["Supplier_ID"].ToString()));
                indx++;
            }

        }

        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod()]
    public static string[] GetPOS(string prefixText, int count)
    {
        int Supplier = Convert.ToInt32(HttpContext.Current.Session["MySupplier"]);
        CashMemorandumInvoiceBO CashMemoBO = new CashMemorandumInvoiceBO();
        DataTable dt = CashMemoBO.GetPOS(Supplier).ResultSet.Tables[0];
        DataView dv;
        List<string> suggestions = new List<string>();
        dv = dt.Copy().DefaultView;
        dv.RowFilter = ("Transaction_ID like  '%" + prefixText + "%'");
        dv.Sort = "Transaction_ID Asc";
        string c = prefixText;
        double Num = 0;
        bool isNum = double.TryParse(c, out Num);
        int indx = 0;
        foreach (DataRowView dvr in dv)
        {
            if ((indx <= count))
            {
                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Purchase_Order_ID"].ToString() + " | " + dvr["Transaction_ID"].ToString(), dvr["Purchase_Order_ID"].ToString()));
                indx++;
            }

        }

        return suggestions.ToArray();
    }
    #endregion

}