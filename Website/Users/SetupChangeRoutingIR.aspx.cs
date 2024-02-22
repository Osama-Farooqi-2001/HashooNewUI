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

public partial class Users_SetupChangeRoutingIR : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 419;
    private SetupWorkFlowsBO SWFBO;
    string CompanyName = string.Empty;

    string ApprovalActionTxt = "An Issue Request is pending in your bucket for necessary approval. Details are as follows:"; //sent To Approval 
    string Disapprovedfromapprovalauthorit = "Your Issue Request has been disapproved and cancelled by approval authority. Details are as follows:"; // DisApproved  From Approval Authority
    string Senttoprocurementuser = "An Issue Request is pending in your bucket for Issue Note generation. Details are as follows:"; // Sent to procurement User 
    string SentBackfromApprovalAuthority = "Your Issue Request has been sent back by approval authority for necessary action. Details are as follows:";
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
    private void LoadStartUpData(string User_ID)
    {
        Result rst = SWFBO.StartUpDataIR(User_ID);
        ddlReason.DataSource = rst.ResultSet.Tables[0];
        ddlReason.DataValueField = "Reason_ID";
        ddlReason.DataTextField = "Reason_Name";
        ddlReason.DataBind();
        ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
               
        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[1];
    }
    private void fillGVList()
    {
        Result rst = SWFBO.RoutingDataIR(txtLastSentTo.Text.Trim(), txtTransactionID.Text.Trim());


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
                    Session["dataTable"] = rst.ResultSet.Tables[0];
                    this.gvList.DataSource = rst.ResultSet.Tables[0];
                    this.gvList.DataBind();
                }
                else
                {
                    this.clearFields();
                    gvList.DataBind();
                }
            }
        }
        else
        {
            //this.lblError.Visible = true;
            //this.lblError.Text = rst.Message.ToString();
        }
    }
    private void clearFields()
    {
        //lblError.Text = string.Empty;
        txtSentTo.Text = string.Empty;
        ddlReason.SelectedIndex = -1;
        txtRoutingComments.Text = string.Empty;
        txtLastSentTo.Text = string.Empty;
        txtTransactionID.Text = string.Empty;
        gvList.DataBind();
    }

    private void sendMail(string TransactionID, string txtProperty, string txtDepartment, string ApprovalAction, string requestDate, string requiredDate, string requiredType, string requiredFor, string store, string SentTo, string PreparedBy)
    {
        try
        {
            string Prefix = TransactionID.Substring(0, 3);
            if (Prefix == "PSL")
                CompanyName = "Pakistan Services Limited";
            else if (Prefix == "HHL")
                CompanyName = "Hashwani Hotels Limited";
            else
            {
                CompanyName = "";
                Prefix = "";
            }
            int IsSuccessfull;
            string RoutedName;

            string EmailAddress, Subject;

            Result rst = SWFBO.GetEmailtableIR(SentTo, PreparedBy);
            if (rst.ResultSet.Tables[0].Rows.Count == 0)
            {
                this.lblError.Visible = true;
                this.lblError.Text = "Email Address is not exist.";
                return;
            }
            else
            {
                EmailAddress = rst.ResultSet.Tables[0].Rows[0][0].ToString(); // 'Get Email of Sendto
                RoutedName = rst.ResultSet.Tables[0].Rows[0][1].ToString(); // 'Get Email of Sendto
            }
            Subject = Prefix + "-P2P-Issue Request ID:" + TransactionID;
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, ApprovalAction, txtProperty, txtDepartment, requestDate, requiredDate, requiredType, requiredFor, store);
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }

    public int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string txtProperty, string txtDepartment, string requestDate, string requiredDate, string requiredType, string requiredFor, string store)
    {
        try
        {
            string[] MailBody = new string[20];
            MailBody[0] = ActionText;
            MailBody[1] = "Issue Request No.:";
            MailBody[2] = TransactionID;

            MailBody[3] = "Corporate office/Property: ";
            MailBody[4] = txtProperty.Trim();

            MailBody[5] = "Department: ";
            MailBody[6] = txtDepartment.Trim();

            MailBody[7] = "Request Date: ";
            MailBody[8] = requestDate.Trim();

            MailBody[9] = "Required Date: ";
            MailBody[10] = requiredDate.Trim();


            MailBody[11] = "Required Type: ";
            MailBody[12] = requiredType.Trim();


            MailBody[13] = "Required For: ";
            MailBody[14] = requiredFor.Trim();

            MailBody[15] = "Store: ";
            MailBody[16] = store.Trim();

            MailBody[17] = "Please click following link to view details of your Issue Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";
            MailBody[18] = CompanyName;

            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 7, "", string.Empty, string.Empty, string.Empty, true);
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
        SWFBO = new SetupWorkFlowsBO();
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
                        this.LoadStartUpData(User.Identity.Name);
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }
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

                        DataTable dtTable = (DataTable)Session["dataTable"];

                        foreach (GridViewRow row in gvList.Rows)
                        {
                            CheckBox check = (CheckBox)row.FindControl("CheckBox1");

                            if (check.Checked)
                            {
                                count++;
                                var _transactionID = ((Literal)row.FindControl("litIR_ID")).Text.ToString().Trim();
                                var _lastSentTo = txtSentTo.Text.Trim();
                                var _Reason = ddlReason.SelectedValue.Trim();
                                var _Comments = txtRoutingComments.Text.Trim();
                                rst = this.SWFBO.InsertRecordIR(_lastSentTo, _transactionID, User.Identity.Name, Int64.Parse(_Reason), _Comments);

                                if ((bool)rst.IsSuccessful)
                                {
                                    lblError.Text = "IR Routing has been changed successfully.";
                                    DataRow rst2 = dtTable.AsEnumerable().FirstOrDefault(x => x["IR_ID"].ToString() == _transactionID);
                                    if (rst2 != null)
                                    {
                                        string actionTxt = "";
                                        if ((Convert.ToInt32(ddlReason.SelectedValue) >= 1 && Convert.ToInt32(ddlReason.SelectedValue) <= 8) || (Convert.ToInt32(ddlReason.SelectedValue) >= 18))
                                        {
                                            actionTxt = ApprovalActionTxt;
                                        }
                                        else if (Convert.ToInt32(ddlReason.SelectedValue) == 9)
                                        {
                                            actionTxt = Disapprovedfromapprovalauthorit;
                                        }
                                        else if (Convert.ToInt32(ddlReason.SelectedValue) == 10)
                                        {
                                            actionTxt = SentBackfromApprovalAuthority;
                                        }
                                        else if (Convert.ToInt32(ddlReason.SelectedValue) == 12)
                                        {
                                            actionTxt = Senttoprocurementuser;
                                        }
                                        sendMail(_transactionID, rst2["Branch"].ToString().Trim(), rst2["Department"].ToString().Trim(), actionTxt, rst2["Request_Date"].ToString().Trim(), rst2["Required_Date"].ToString().Trim(), rst2["Required_Type"].ToString().Trim(), rst2["Required_For"].ToString().Trim(), rst2["Store"].ToString().Trim(), rst2["LastSentTo"].ToString().Trim(), rst2["Prepared_By"].ToString().Trim());

                                    }
                                }
                                else
                                {
                                    lblError.Text = "Attachment is required for routing.";
                                }
                            }

                        }
                        if (count == 0)
                        {
                            lblError.Text = "Please select a IR from the table.";
                            return;
                        }
                        fillGVList();
                        clearFields();
                    }
                    else
                    {
                        lblError.Text = "Please select a IR from the table.";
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
            lblError.Text = "Please enter valid Last Sent To or IR ID.";
            lblError.Focus();
        }
    }
    #endregion

    #region Web Methods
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
