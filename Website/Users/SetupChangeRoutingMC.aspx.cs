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

public partial class Users_SetupChangeRoutingMC : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 282;
    private SetupWorkFlowsBO SWFBO;
    string CompanyName = string.Empty;
    string ApprovalActionTxt = "A Master Catalogue is pending in your bucket for necessary approval. Details are as follows:";
    string Sentbackfromapprovalauthority = "Your Master Catalogue has been sent back by approval authority for necessary action. Details are as follows:";
    string Disapprovedfromapprovalauthorit = "Your Master Catalogue has been disapproved and cancelled by approval authority. Details are as follows:";
    string SentbackfromSupplier = "Your Master Catalogue has been sent back by supplier for modification. Details are as follows:";
    string SenttoSupplier = "A Master Catalogue of Hashoo Group of Hotels has been issued to you. Details are as follows:";
    string DisapprovedFromSupplier = "Your Master Catalogue has been disapproved and cancelled by supplier. Details are as follows:";
    string DisapprovedFromInitiator = "Your Master Catalogue has been cancelled by Initiator. Details are as follows:";
    string AcceptedFromSupplier = "Your Master Catalogue has been accepted by supplier and the catalogue has been incorporated into P2P. Details are as follows:";
    string DistributorAllowance = "Corporate Office has created a Master Catalogue and marked your property for further action. You are requested to please create a Master Catalogue of your property with your respective distributor. Required details are as follows:";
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
        Result rst = SWFBO.StartUpDataMC(User_ID);
        ddlReason.DataSource = rst.ResultSet.Tables[0];
        ddlReason.DataValueField = "Reason_ID";
        ddlReason.DataTextField = "Reason_Name";
        ddlReason.DataBind();
        ddlReason.Items.Insert(0, new ListItem("--Select--", ""));
               
        HttpContext.Current.Session["Employees"] = rst.ResultSet.Tables[1];
    }
    private void fillGVList()
    {
        Result rst = SWFBO.RoutingDataMC(txtLastSentTo.Text.Trim(), txtTransactionID.Text.Trim());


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

    private void sendMail(string TransactionID, string ApprovalAction, string SupplierName, string Property, string MCSubject, string PendingAction, string SentTo, string PreparedBy, string SendBy)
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

            Result rst = SWFBO.GetEmailtableMC(SentTo, PreparedBy);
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
            Subject = Prefix + "-P2P-Master Catalogue ID:" + TransactionID;
            this.lblError.Text = "";
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, ApprovalAction, SupplierName, Property, RoutedName, MCSubject, PendingAction, SendBy);
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }

    public int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string Supplier, string Property, string RoutedName, string MCSubject, string PendingAction, string SendBy)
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
            MailBody[12] = MCSubject;
            MailBody[13] = "Send By: ";
            MailBody[14] = SendBy;
            MailBody[15] = "Pending Action: ";
            MailBody[16] = PendingAction;
            MailBody[17] = "Note: ";
            MailBody[18] = "If the Master Catalogue is not declined within 48 hours it will be considered as accepted.";
            MailBody[19] = ("Please click following link to view details of your Master Catalogue:" + ("<a href= " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + (" > " + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>")))));
            MailBody[20] = CompanyName;

            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 12, "", string.Empty, string.Empty, string.Empty, true);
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
                                var _transactionID = ((Literal)row.FindControl("litMC_ID")).Text.ToString().Trim();
                                var _lastSentTo = txtSentTo.Text.Trim();
                                var _Reason = ddlReason.SelectedValue.Trim();
                                var _Comments = txtRoutingComments.Text.Trim();
                                rst = this.SWFBO.InsertRecordMC(_lastSentTo, _transactionID, User.Identity.Name, Int64.Parse(_Reason), _Comments);

                                if ((bool)rst.IsSuccessful)
                                {
                                    lblError.Text = "MC Routing has been changed successfully.";
                                    DataRow rst2 = dtTable.AsEnumerable().FirstOrDefault(x => x["MC_ID"].ToString() == _transactionID);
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
                                            actionTxt = Sentbackfromapprovalauthority;
                                        }
                                        sendMail(_transactionID, actionTxt, rst2["SupplierName"].ToString().Trim(), rst2["Property"].ToString().Trim(), rst2["Subject"].ToString().Trim(), rst2["Reason_Name"].ToString().Trim(), rst2["LastSentTo"].ToString().Trim(), rst2["Prepared_By"].ToString().Trim(), rst2["Sent_To"].ToString().Trim());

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
                            lblError.Text = "Please select a MC from the table.";
                            return;
                        }
                        fillGVList();
                        clearFields();
                    }
                    else
                    {
                        lblError.Text = "Please select a MC from the table.";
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
            lblError.Text = "Please enter valid Last Sent To or MC ID.";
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
