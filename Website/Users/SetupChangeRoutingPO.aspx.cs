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

public partial class Users_SetupChangeRouting : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 317;
    private PRStatusReportBO PRSRBO;

    string CompanyName = string.Empty;
    string ApprovalActionTxt = "A Purchase Order is pending in your bucket for necessary approval. Details are as follows:"; //''sent to approver
    string SentBackfromApprovalAuthority = "Your Purchase Order is pending in your bucket for necessary action. Details are as follows:";
    string Disapprovedfromapprovalauthorit = "Your Purchase Order has been disapproved and cancelled by approval authority. Details are as follows:";
    string SentToSupplier = "A Purchase Order of Hashoo Group of Hotels is pending in your bucket for necessary deliveries. Details are as follows:";
    string Is_Closed_Purchase_order = "Your Purchase Order has been closed by PO initiator. Details are as follows:";
    string Accepted_by_Supplier = "Your Purchase Order has been accepted by supplier. Details are as follows:";
    string Declined_by_Supplier = "Your Purchase Order has been declined and cancelled by supplier. Details are as follows:";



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
        Result rst = PRSRBO.SCRPOStartUpData(User.Identity.Name);
        ddlReason.DataSource = rst.ResultSet.Tables[0];
        ddlReason.DataValueField = "Reason_ID";
        ddlReason.DataTextField = "Reason_Name";
        ddlReason.DataBind();
        ddlReason.Items.Insert(0, new ListItem("--Select--", ""));

        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[1];
    }
    private void fillGVList()
    {
        Result rst = PRSRBO.RoutingDataPO(txtLastSentTo.Text.Trim(), txtTransactionID.Text.Trim());

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                gvList.DataSource = null;
                gvList.DataBind();
                return;
            }
            else
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    this.gvList.DataSource = rst.ResultSet.Tables[0];
                    this.gvList.DataBind();
                }
                else
                {
                    this.clearFields();
                    gvList.DataBind();
                    //lblError.Text = "No Data Found!";
                }
            }
            //this.LblError.Text = "";
        }
        else
        {
            //this.LblError.Visible = true;
            //this.LblError.Text = rst.Message.ToString();
        }
    }
    private void clearFields()
    {
        //lblError.Text = string.Empty;
        txtSentTo.Text = string.Empty;
        ddlReason.SelectedIndex = -1;
        txtRoutingComments.Text = string.Empty;
        //txtLastSentTo.Text = string.Empty;
        //gvList.DataBind();
    }

    private void sendMail(string TransactionID, string txtProperty, string txtDepartment, string PrType, string Expensetype, string Request_Type, string ApprovalAction, bool LastApproval, string IsBudgeted, string Catalogue, double TotalPrice, string SentTo, string PreparedBy, int PropertyID, int SupplierID)
    {
        try
        {
            string Prefix = TransactionID.Substring(0, 3);
            if ((Prefix == "PSL"))
                CompanyName = "Pakistan Services Limited";
            else
                CompanyName = "Hashwani Hotels Limited";
            int IsSuccessfull;
            string RoutedName;
            DataTable dt = (DataTable)Session["AMRTable"];

            string EmailAddress, CcEmail, Subject;
            CcEmail = "";

            Result rst = PRSRBO.GetEmailtable(SentTo, PreparedBy, SupplierID, PropertyID, "PO", TransactionID);
            //if (rst.ResultSet.Tables[0].Rows.Count == 0 | rst.ResultSet.Tables[1].Rows.Count == 0)
            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                this.lblError.Visible = true;
                this.lblError.Text = "Email Address is not exist.";
                return;
            }
            else if ((LastApproval == false))
            {
                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString(); // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString(); // 'Get Email of Sendto
            }
            else
            {
                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString(); // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString(); // 'Get Email of Sendto
                CcEmail = rst.ResultSet.Tables[1].Rows[0][0].ToString();
            }
            Subject = Prefix + "-P2P-" + PrType + "-" + TransactionID;
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, dt, Convert.ToDecimal(TotalPrice), ApprovalAction, txtProperty, txtDepartment, Catalogue, IsBudgeted, PrType, Expensetype, RoutedName, "", CcEmail);
            //if (IsSuccessfull == 1)
            //    AMRBO.InsertEmailLogs(AMRFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E");
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }

    public int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, DataTable dt, decimal TotalPrice, string ActionText, string txtProperty, string txtDepartment, string Catalogue, string IsBudgeted, string PrType, string ExpenseType, string RoutedName, string Comment, string CcEmail = null)
    {
        try
        {
            string[] MailBody = new string[31];
            MailBody[0] = ActionText;
            MailBody[1] = "PO No. ";
            MailBody[2] = TransactionID;

            MailBody[3] = "Corporate office/Property: ";
            MailBody[4] = txtProperty;

            MailBody[5] = "Department: ";
            MailBody[6] = txtDepartment;

            MailBody[7] = "Budgeted: ";
            MailBody[8] = IsBudgeted;

            MailBody[9] = "PR Type: ";
            MailBody[10] = PrType;


            MailBody[11] = "Catalogue: ";
            MailBody[12] = Catalogue;


            MailBody[13] = "Expenditure Type: ";
            MailBody[14] = ExpenseType;

            MailBody[15] = "Total Price (PKR): ";
            MailBody[16] = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##");
            MailBody[17] = "Routed to: ";
            MailBody[18] = RoutedName;

            MailBody[19] = "Comment: ";
            MailBody[20] = Comment;

            MailBody[21] = "Subject:";
            MailBody[22] = subject;
            MailBody[23] = "Sent By: ";
            MailBody[24] = User.Identity.Name;
            MailBody[25] = (Convert.ToInt32(ddlReason.SelectedValue) == 13 ? "Respected Supplier" : "");
            MailBody[26] = "";
            MailBody[27] = "";
            MailBody[28] = "";
            MailBody[29] = "Please click following link to view details of your Purchase Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";
            MailBody[30] = CompanyName;
            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 2, CcEmail, string.Empty, string.Empty, string.Empty, true);
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
            
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        PRSRBO = new PRStatusReportBO();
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
                        this.LoadStartUpData();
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
            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        clearFields();
        lblError.Text = "";
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        Result rst = new Result();
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSave.Text == "Save")
                {
                    var count = 0;
                    
                    if (gvList.Rows.Count > 0)
                    {
                        foreach (GridViewRow row in gvList.Rows)
                        {

                            CheckBox check = (CheckBox)row.FindControl("CheckBox1");

                            if (check.Checked)
                            {
                                count++;
                                var _transactionID = ((Literal)row.FindControl("litPR_ID")).Text.ToString().Trim();
                                var _lastSentTo = txtSentTo.Text.Trim();
                                var _Reason = ddlReason.SelectedValue.Trim();
                                var _Comments = txtRoutingComments.Text.Trim();
                                rst = this.PRSRBO.InsertRecordPO(_lastSentTo, _transactionID, User.Identity.Name, Int64.Parse(_Reason), _Comments);

                                if ((bool)rst.IsSuccessful)
                                {                                 
                                    lblError.Text = "PO Routing has been changed successfully.";
                                    Result rst2 = PRSRBO.GetPRRoutingEmailData(_transactionID);
                                    if ((Convert.ToInt32(ddlReason.SelectedValue) >= 1 &&  Convert.ToInt32(ddlReason.SelectedValue) <= 8) || (Convert.ToInt32(ddlReason.SelectedValue) >= 18))
                                    {
                                        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", ApprovalActionTxt, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    }
                                    else if (Convert.ToInt32(ddlReason.SelectedValue) == 10)
                                    {
                                        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", SentBackfromApprovalAuthority, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    }
                                    else if (Convert.ToInt32(ddlReason.SelectedValue) == 13)
                                    {
                                        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", SentToSupplier, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    }
                                    else if (Convert.ToInt32(ddlReason.SelectedValue) == 14)
                                    {
                                        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", Disapprovedfromapprovalauthorit, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    }
                                    else if (Convert.ToInt32(ddlReason.SelectedValue) == 16)
                                    {
                                        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", Accepted_by_Supplier, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    }
                                    //switch (Convert.ToInt32(ddlReason.SelectedValue))
                                    //{
                                    //    case 1:
                                    //        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", SentBackfromApprovalAuthority, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    //        break;
                                    //    case 12:
                                    //        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", ApprovalActionTxt, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    //        break;
                                    //    case 13:
                                    //        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", SentToSupplier, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    //        break;
                                    //    case 14:
                                    //        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", Disapprovedfromapprovalauthorit, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    //        break;
                                    //    case 15:
                                    //        sendMail(_transactionID, rst2.ResultSet.Tables[0].Rows[0]["Branch"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Department"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["PR_Type"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Expense_Type"].ToString().Trim(), "PR", Declined_by_Supplier, false, rst2.ResultSet.Tables[0].Rows[0]["Budgeted"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Catalogue"].ToString().Trim(), Convert.ToDouble(rst2.ResultSet.Tables[0].Rows[0]["Total_Price"]), rst2.ResultSet.Tables[0].Rows[0]["LastSentTo"].ToString().Trim(), rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"].ToString().Trim(), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Prepared_By"]), Convert.ToInt32(rst2.ResultSet.Tables[0].Rows[0]["Supplier_ID"]));
                                    //        break;
                                    //}
                                }
                                else
                                {
                                    lblError.Text = "Attachment is required for routing.";
                                }
                            }
                        }
                        if (count == 0)
                        {
                            lblError.Text = "Please select a PO from the table.";
                            return;
                        }
                        fillGVList();
                        clearFields();
                    }
                    else
                    {
                        lblError.Text = "Please select a PO from the table.";
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        if (txtLastSentTo.Text.Trim() != string.Empty || txtTransactionID.Text.Trim() != string.Empty)
        {
            this.fillGVList();
        }
        else
        {
            lblError.Text = "Please enter valid Last Sent To or PO ID.";
        }
    }
    #endregion

    #region Web Method
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeesList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Employees"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Employee_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Employee_Name Asc";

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
