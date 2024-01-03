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

public partial class Users_SetupChangeRoutingGP : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 282;
    private SetupWorkFlowsBO SWFBO;
    string CompanyName = string.Empty;
    string ApprovalActionTxt = "The Gate Pass is pending in your bucket for necessary approval. Details are as follows:"; //sent To Approval 
    string FinalApprovalActionTxt = "Your Gate Pass request has been approved and the article has been added in P2P System. Details are as follows:"; // Closed
    string DisapprovedActionTxt = "Your Gate Pass has been Disapproved. Details are as follows:"; // Closed
    string SentBackActionTxt = "Your Gate Pass has been Sent back for modification. Details are as follows:"; // Closed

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
        Result rst = SWFBO.StartUpDataGP(User_ID);
        ddlReason.DataSource = rst.ResultSet.Tables[0];
        ddlReason.DataValueField = "Reason_ID";
        ddlReason.DataTextField = "Reason_Name";
        ddlReason.DataBind();
        ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
               
        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[1];
    }
    private void fillGVList()
    {
        Result rst = SWFBO.RoutingDataGP(txtLastSentTo.Text.Trim(), txtTransactionID.Text.Trim());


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

    private void sendMail(string TransactionID, string ApprovalAction, string Property, string Department, string IssueTo, string Reason, string ExpectedReturndate, string ActualReturnDate, string SentTo, string PreparedBy)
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

            Result rst = SWFBO.GetEmailtableGP(SentTo, PreparedBy);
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
            Subject = Prefix + "-P2P-Gate Pass ID:" + TransactionID;
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, ApprovalAction, Property, Department, IssueTo, Reason, ExpectedReturndate, ActualReturnDate);
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }

    public int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string Property, string Department, string IssueTo, string Reason, string ExpectedReturndate, string ActualReturnDate)
    {
        try
        {
            string[] MailBody = new string[17];

            MailBody[0] = "Respected User,";
            MailBody[1] = ActionText.ToString().Trim();

            MailBody[2] = "HO / Property,";
            MailBody[3] = Property;

            MailBody[4] = "Department,";
            MailBody[5] = Department;

            MailBody[6] = "Gate Pass ID: ";
            MailBody[7] = TransactionID;

            MailBody[8] = "Issue To: ";
            MailBody[9] = IssueTo;

            MailBody[10] = "Reason: ";
            MailBody[11] = Reason;

            MailBody[12] = "Expected Return Date: ";
            MailBody[13] = ExpectedReturndate;

            MailBody[14] = "Actual Return Date: ";
            MailBody[15] = ActualReturnDate;

            MailBody[16] = "Please click following link to view details of Gate Pass:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";


            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 11, "", string.Empty, string.Empty, string.Empty, true);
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
                                var _transactionID = ((Literal)row.FindControl("litGP_ID")).Text.ToString().Trim();
                                var _lastSentTo = txtSentTo.Text.Trim();
                                var _Reason = ddlReason.SelectedValue.Trim();
                                var _Comments = txtRoutingComments.Text.Trim();
                                rst = this.SWFBO.InsertRecordGP(_lastSentTo, _transactionID, User.Identity.Name, Int64.Parse(_Reason), _Comments);

                                if ((bool)rst.IsSuccessful)
                                {
                                    lblError.Text = "GP Routing has been changed successfully.";
                                    DataRow rst2 = dtTable.AsEnumerable().FirstOrDefault(x => x["GP_ID"].ToString() == _transactionID);
                                    if (rst2 != null)
                                    {
                                        string actionTxt = "";
                                        if ((Convert.ToInt32(ddlReason.SelectedValue) >= 1 && Convert.ToInt32(ddlReason.SelectedValue) <= 8) || (Convert.ToInt32(ddlReason.SelectedValue) >= 18))
                                        {
                                            actionTxt = ApprovalActionTxt;
                                        }
                                        else if (Convert.ToInt32(ddlReason.SelectedValue) == 9)
                                        {
                                            actionTxt = DisapprovedActionTxt;
                                        }
                                        else if (Convert.ToInt32(ddlReason.SelectedValue) == 10)
                                        {
                                            actionTxt = SentBackActionTxt;
                                        }
                                        sendMail(_transactionID, actionTxt, rst2["Property"].ToString().Trim(), rst2["Department"].ToString().Trim(), rst2["IssueTo"].ToString().Trim(), rst2["Reason"].ToString().Trim(), rst2["ExpectedReturndate"].ToString().Trim(), rst2["ActualReturnDate"].ToString().Trim(), rst2["LastSentTo"].ToString().Trim(), rst2["Prepared_By"].ToString().Trim());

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
                            lblError.Text = "Please select a GP from the table.";
                            return;
                        }
                        fillGVList();
                        clearFields();
                    }
                    else
                    {
                        lblError.Text = "Please select a GP from the table.";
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
            lblError.Text = "Please enter valid Last Sent To or GP ID.";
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
