using Modules.Common;
using RFQ.BAL.Transaction;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Security.SecurityBOL;
using System.Data.SqlClient;
using System.Text;
using System.Data.SqlClient;
using System.Web.Services;
using System.Net.Mail;
using System.IO;
using System.Web.Security;
using InventoryData;
using InventoryData.BLL;
using System.Runtime.CompilerServices;
using Microsoft.Office.Interop.Excel;


public partial class RFQ_Reports_ComparativeStatement : System.Web.UI.Page
{
    #region Declaration
    public System.Data.DataTable UserRights
    {
        get
        {
            return (System.Data.DataTable)ViewState["UserRights"];
        }
        set
        {
            ViewState["UserRights"] = value;
        }
    }
    string FirstLastName = string.Empty;
    string _TransactionID;
    bool UserIsAuthentic = true;
    string AntiXsrfTokenKey = "__AntiXsrfToken";
    string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    string Routing = string.Empty;
    string EmailRole = string.Empty;
    string EmailSentToName = string.Empty;
    string CompanyName;
    int RoutingReason;
    string RFQCode;
    string ApprovalActionTxt = "A RFQ is pending in your bucket for necessary approval. Details are as follows:";
    string Disapprovedfromapprovalauthorit = "Your RFQ Request has been disapproved and cancelled by approval authority. Details are as follows:";
    string Senttoprocurementuser = "A RFQ Request is pending in your bucket for RFQ generation. Details are as follows:";

    int Activity_Type_ID;


    private RFQBO RFQBO;
    private SystemActivityBusinessObject saBO;
    int FormID = 340;
    #endregion

    #region Procedure
    public void LoadStartupData(string UserID)
    {
        Result rst = RFQBO.GetStartUpData(UserID); 
        if ((bool)rst.IsSuccessful)
        {
            lblProperty.Text = Convert.ToString(rst.ResultSet.Tables[0].Rows[0][0].ToString());
            Hdnpropertyid.Value = Convert.ToString(rst.ResultSet.Tables[0].Rows[0][1].ToString());}
        }
    public void ShowCompatritiveStatment()
    {
        string Item_html = string.Empty;
        string Supplier_html = string.Empty;
        string Supplier_Item_html = string.Empty;
        int grandtotal1 = 0;
        string grandtotal = string.Empty;
        Result rst;
        rst = RFQBO.GetComparitiveStatment(int.Parse(hdnRFQID.Value));
        if ((bool)rst.IsSuccessful)
        {
            lbrfqid.Text = rst.ResultSet.Tables[2].Rows[0][5].ToString();
            lbrfqid.Text = rst.ResultSet.Tables[2].Rows[0][1].ToString();
            lbrfqtitle.Text = rst.ResultSet.Tables[2].Rows[0][3].ToString();
            lbproject.Text = rst.ResultSet.Tables[2].Rows[0][2].ToString();
            lblclosingdate.Text = Convert.ToDateTime(rst.ResultSet.Tables[2].Rows[0][4]).ToString("dd/MM/yyyy hh:mm tt");
            Item_html += "<table id='customers' runat='server' class='ah-content-items' >" +
                                        "<thead><tr>" +
                                            "<th>Item ID</th>" +
                                            "<th>Item Name</th>" +
                                         
                                            "<th>Quantity</th>" +
                                        "</tr></thead>";
            for (int i = 0; i < rst.ResultSet.Tables[0].Rows.Count; i++)
            {
                Item_html += "<tr>" +
                                      "<td>" + rst.ResultSet.Tables[0].Rows[i]["Item_ID"].ToString() + "</td> " +
                                      "<td>" + rst.ResultSet.Tables[0].Rows[i]["Item_Name"].ToString() + "</td> " +
                                   
                                      "<td align=' right '>" + Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[i]["Quantity"].ToString()).ToString("###") + "</td> " +
                                  "</tr> ";
            }
            Item_html += "</table>";
            ah_main_content.InnerHtml = Item_html;
            for (int i = 0; i < rst.ResultSet.Tables[1].Rows.Count; i++)
            {
                Supplier_html += "<table id='Supplier' class='ah-content-items' >" +
                               "<thead>" +
                               "<tr><th colspan=3>" + rst.ResultSet.Tables[1].Rows[i]["Supplier_Name"].ToString() + " </th></tr>" +
                               "<tr>" +
                               "<th>Response</th>" +
                               "<th>Bid</th>" +
                               "<th>Total</th>" +
                               "</tr>" +
                               "</thead>";
                string color = Server.HtmlEncode(System.Configuration.ConfigurationManager.AppSettings["bgcolor"].ToString()).ToString();
                for (int j = 0; j < rst.ResultSet.Tables[0].Rows.Count; j++)
                {
                    if ((rst.ResultSet.Tables[0].Rows[j][i + 5]).ToString() != "")
                    {
                        if (Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j]["minvas"].ToString()) == Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j][i + 5].ToString()))
                        {
                            Supplier_html += "<tr bgcolor='" + color + "'>" +
                                            "<td align=' center '>Yes</td>" +
                                            "<td align=' Right '>" + Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j][i + 5].ToString()).ToString("###,##0.00") + "</td>" +
                                            "<td align=' Right ' >" + Convert.ToDecimal(Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j]["Quantity"].ToString()) * Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j][i + 5].ToString())).ToString("###,##0.##") + "</td>" +
                                          
                                            "</tr>";
                            grandtotal1 +=  Convert.ToInt32(rst.ResultSet.Tables[0].Rows[j]["Quantity"]) * Convert.ToInt32(rst.ResultSet.Tables[0].Rows[j][i + 5]);
                        }
                        else
                        {
                            Supplier_html += "<tr>" +
                                            "<td align=' center '>Yes</td>" +
                                            "<td align=' Right '>" + Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j][i + 5].ToString()).ToString("###,##0.00") + "</td>" +
                                            "<td align=' Right '>" + Convert.ToDecimal(Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j]["Quantity"].ToString()) * Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[j][i + 5].ToString())).ToString("###,##0.##") + "</td>" +
                                           
                                            "</tr>";
                            grandtotal1 += Convert.ToInt32(rst.ResultSet.Tables[0].Rows[j]["Quantity"]) * Convert.ToInt32(rst.ResultSet.Tables[0].Rows[j][i + 5]);
                        }
                    }
                    else
                    {
                        Supplier_html += "<tr>" +
                                           "<td align=' center '>No</td>" +
                                           "<td>" + "" + "</td>" +
                                           "<td>" + "" + "</td>" +
                                           "</tr>";
                    }
                }
               
                if (Convert.ToDecimal(grandtotal1.ToString()) == Convert.ToDecimal(rst.ResultSet.Tables[3].Rows[0][0].ToString()))
                {
                    Supplier_html += "<tr  >" +
                       "<td colspan='2' >Grand Total</td>" +

                                           "<td align=' center ' bgcolor='" + color + "'>" + grandtotal1.ToString("###,##0.##") + "</td>" +

                                          "</tr>";

                    Supplier_html += "</table>";
                }
                else {
                    Supplier_html += "<tr>" +
                           "<td colspan='2'>Grand Total</td>" +

                                               "<td align=' center '>" + grandtotal1.ToString("###,##0.##") + "</td>" +

                                              "</tr>";
                    Supplier_html += "</table>";
                }
                grandtotal1 = 0;
                grandtotal = "";
            }
            ah_main_content.InnerHtml += Supplier_html;
        }
    }

    #region EnabledisabledApproval

    private void EnableNDisableApproval_1()
    {
        this.ddlApproved1By.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApproved1Date.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
        this.ddlApproved1By.Visible = true;
        this.ddlApproved1By.Enabled = false;
        this.txtApproved1Date.Visible = true;
        this.ddlApproved1By.Visible = true;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            this.ddlIsApproved1.Visible = false;
        }
        else
        {
            this.ddlIsApproved1.Visible = true;
        }

        this.ddlIsApproved1.Enabled = false;
        this.lblApprovedBy1.Visible = true;
        this.ApprovalSequence_1.Text = "1";
        this.txthdnApprovalSequence.Text = "Approval1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
        }
    }

    private void EnableNDisableApproval_2()
    {
        this.ddlApproved1By.Enabled = false;
        this.ddlApproved1By.Visible = true;
        this.txtApproved1Date.Enabled = false;
        this.txtApproved1Date.Visible = true;
        this.ddlIsApproved1.Enabled = false;
        this.ddlIsApproved1.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp btnDisApproved.Visible = true;

        }

        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            this.ddlIsddlApproval2.Visible = false;
        }
        else
        {
            this.ddlIsddlApproval2.Visible = true;
        }
        this.ddlApproved2By.Visible = true;
        this.ddlApproved2By.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApproved2Date.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
        this.ddlApproved2By.Visible = true;
        this.lblApproval2Df.Visible = true;
        this.ApprovalSequence_1.Text = "2";
        this.txthdnApprovalSequence.Text = "Approval2";
        this.ddlIsddlApproval2.Enabled = false;
        this.txtApproved2Date.Visible = true;
        this.txtApproved2Date.Enabled = false;
    }

    private void EnableNDisableApproval_3()
    {
        this.ddlApproved1By.Enabled = false;
        this.ddlApproved1By.Visible = true;
        this.txtApproved1Date.Enabled = false;
        this.txtApproved1Date.Visible = true;
        this.ddlIsApproved1.Enabled = false;
        this.ddlIsApproved1.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp btnDisApproved.Visible = true;
        }
        this.ddlApproved2By.Visible = true;
        this.ddlApproved2By.Enabled = false;
        this.lblApproval2Df.Visible = true;
        this.ddlIsddlApproval2.Visible = true;
        this.ddlIsddlApproval2.Enabled = false;
        this.txtApproved2Date.Visible = true;
        this.txtApproved2Date.Enabled = false;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            this.ddlIsddlApproval3.Visible = false;
        }
        else
        {
            this.ddlIsddlApproval3.Visible = true;
        }

        this.ddlApproved3By.Visible = true;
        this.ddlApproved3By.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApproved3Date.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
        this.ddlApproved3By.Enabled = false;
        this.lblApproval3GM.Visible = true;
        this.ApprovalSequence_1.Text = "3";
        this.txthdnApprovalSequence.Text = "Approval3";
        this.ddlIsddlApproval3.Enabled = false;
        this.txtApproved3Date.Visible = true;
        this.txtApproved3Date.Enabled = false;
    }

    private void EnableNDisableApproval_4()
    {
        this.ddlApproved1By.Enabled = false;
        this.ddlApproved1By.Visible = true;
        this.txtApproved1Date.Enabled = false;
        this.txtApproved1Date.Visible = true;
        this.ddlIsApproved1.Enabled = false;
        this.ddlIsApproved1.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp btnDisApproved.Visible = true;
        }

        this.ddlApproved2By.Visible = true;
        this.ddlApproved2By.Enabled = false;
        this.lblApproval2Df.Visible = true;
        this.ddlIsddlApproval2.Visible = true;
        this.ddlIsddlApproval2.Enabled = false;
        this.txtApproved2Date.Visible = true;
        this.txtApproved2Date.Enabled = false;
        this.ddlApproved3By.Visible = true;
        this.ddlApproved3By.Enabled = false;
        this.lblApproval3GM.Visible = true;
        this.ddlIsddlApproval3.Visible = true;
        this.ddlIsddlApproval3.Enabled = false;
        this.txtApproved3Date.Visible = true;
        this.txtApproved3Date.Enabled = false;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            this.ddlIsddlApproval4.Visible = false;
        }
        else
        {
            this.ddlIsddlApproval4.Visible = true;
        }

        this.ddlApproved4By.Visible = true;
        this.ddlApproved4By.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApproved4Date.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
        this.ddlApproved4By.Enabled = false;
        this.lblApproval4DFOPS.Visible = true;
        this.ApprovalSequence_1.Text = "4";
        this.txthdnApprovalSequence.Text = "Approval4";
        this.ddlIsddlApproval4.Enabled = false;
        this.txtApproved4Date.Visible = true;
        this.txtApproved4Date.Enabled = false;
    }

    private void EnableNDisableApproval_5()
    {
        this.ddlApproved1By.Enabled = false;
        this.ddlApproved1By.Visible = true;
        this.txtApproved1Date.Enabled = false;
        this.txtApproved1Date.Visible = true;
        this.ddlIsApproved1.Enabled = false;
        this.ddlIsApproved1.Visible = true;
        this.lblApprovedBy1.Visible = true;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp  btnDisApproved.Visible = true;
        }

        this.ddlApproved2By.Visible = true;
        this.ddlApproved2By.Enabled = false;
        this.lblApproval2Df.Visible = true;
        this.ddlIsddlApproval2.Visible = true;
        this.ddlIsddlApproval2.Enabled = false;
        this.txtApproved2Date.Visible = true;
        this.txtApproved2Date.Enabled = false;
        this.ddlApproved3By.Visible = true;
        this.ddlApproved3By.Enabled = false;
        this.lblApproval3GM.Visible = true;
        this.ddlIsddlApproval3.Visible = true;
        this.ddlIsddlApproval3.Enabled = false;
        this.txtApproved3Date.Visible = true;
        this.txtApproved3Date.Enabled = false;
        this.ddlApproved4By.Visible = true;
        this.ddlApproved4By.Enabled = false;
        this.lblApproval4DFOPS.Visible = true;
        this.ddlIsddlApproval4.Visible = true;
        this.ddlIsddlApproval4.Enabled = false;
        this.txtApproved4Date.Visible = true;
        this.txtApproved4Date.Enabled = false;
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            this.ddlIsddlApproval5.Visible = false;
        }
        else
        {
            this.ddlIsddlApproval5.Visible = true;
        }

        this.ddlApproved5By.Visible = true;
        this.ddlApproved5By.Items.Add(new ListItem(User.Identity.Name, AppUtility.GetEmployeeID));
        this.txtApproved5Date.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
        this.ddlApproved5By.Enabled = false;
        this.lblApproval5CorpHOD.Visible = true;
        this.ApprovalSequence_1.Text = "5";
        this.txthdnApprovalSequence.Text = "Approval5";
        this.ddlIsddlApproval5.Enabled = false;
        this.txtApproved5Date.Visible = true;
        this.txtApproved5Date.Enabled = false;
    }

    #endregion

    #region "RFQ Work Flow Approval Settings"

    protected bool Approval1_ddlIsApproved1_SelectedValue_1()
    {
        // ' For First Approval
        txtSendTo.Text = User.Identity.Name;
        Routing = "for Approval 2";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "RFQ Request";
        RoutingReason = 2;
        Activity_Type_ID = 2;
        ddlIsApproved1.SelectedValue = "1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp   btnDisApproved.Visible = true;
        }
        return true;
    }
    protected bool Approval2_ddlIsApproved2_SelectedValue_1()
    {
        // ' For Second Approval
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "RFQ Request";
        Routing = "for Approval 3";
        Activity_Type_ID = 3;
        RoutingReason = 3;
        ddlIsddlApproval2.SelectedValue = "1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp   btnDisApproved.Visible = true;
        }
        return true;
    }
    protected bool Approval3_ddlIsApproved3_SelectedValue_1()
    {
        // ' For Third Approval
        txtSendTo.Text = User.Identity.Name;
        Routing = "for Approval 4";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "RFQ Request";
        RoutingReason = 4;
        Activity_Type_ID = 3;
        ddlIsddlApproval3.SelectedValue = "1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp    btnDisApproved.Visible = true;
        }
        return true;
    }
    protected bool Approval4_ddlIsApproved4_SelectedValue_1()
    {
        // ' For Four Approval
        Routing = "for Approval 5";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "RFQ Request";
        RoutingReason = 5;
        Activity_Type_ID = 4;
        ddlIsddlApproval4.SelectedValue = "1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp     btnDisApproved.Visible = true;
        }
        return true;
    }
    protected bool Approval5_ddlIsApproved5_SelectedValue_1()
    {
        // ' For Fifth Approval
        txtSendTo.Text = User.Identity.Name;
        Routing = "for Approval 6";
        EmailSentToName = ddlPreparedBy.SelectedItem.Text;
        EmailRole = "RFQ Request";
        RoutingReason = 6;
        Activity_Type_ID = 5;
        ddlIsddlApproval5.SelectedValue = "1";
        if ((Session["usernamecs"].ToString() == User.Identity.Name))
        {
            btnSubmit.Visible = false;
            btnApproved.Visible = true;
            ///temp   btnDisApproved.Visible = true;
        }

        return true;
    }
    #endregion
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
    protected void Page_Load(object sender, EventArgs e)
    {

        RFQBO = new RFQBO();
        saBO = new SystemActivityBusinessObject();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                Security.SecurityBOL.LoginBusinessObject userBO = new Security.SecurityBOL.LoginBusinessObject();
                Result rst = userBO.GetUserRightsNew(User.Identity.Name);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"].ToString();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
                if (Request.QueryString["OperationMode"] == "Edit")
                {
                    //if (Request.QueryString["RFQID"].ToString() != "")
                    //{
                    //    Session["RFQ_ID"] = Request.QueryString["RFQID"].ToString();
                    //}
                }



                //if (!string.IsNullOrEmpty(Request.QueryString["RFQID"].ToString()))
                if (!string.IsNullOrEmpty(Session["RFQ_ID"].ToString()))
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                    {
                        if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                        {
                            if (Session["RFQ_ID"] != null)
                            {
                                hdnRFQID.Value = Session["RFQ_ID"].ToString().Trim();
                                ShowCompatritiveStatment();
                                LoadStartupData(User.Identity.Name.ToString());
                                Session["usernamecs"] = User.Identity.Name;
                                if (Request.QueryString["OperationMode"] == "Edit")
                                {

                                    string _ID;
                                    btnSubmit.Visible = false;
                                    _TransactionID = hdnRFQID.Value;

                                    rst = this.RFQBO.GetRFQData(int.Parse(hdnRFQID.Value));
                                    // if calling from other List Forms
                                    if ((bool)rst.IsSuccessful)
                                    {
                                        this.LoadRFQData(rst.ResultSet);

                                        if (Session["usersendto"] != "")
                                        {

                                            if (User.Identity.Name != Session["usersendto"])
                                            {
                                                btnSentBack.Visible = false;
                                                btnApproved.Visible = false;
                                                btnSubmit.Visible = false;
                                                return;


                                            }
                                        }

                                        string userid = AppUtility.GetEmployeeID.ToString();
                                        if (ddlApproved5By.SelectedValue == userid
                                            || ddlApproved4By.SelectedValue == userid
                                            || ddlApproved3By.SelectedValue == userid
                                            || ddlApproved2By.SelectedValue == userid
                                            || ddlApproved1By.SelectedValue == userid || ddlPreparedBy.SelectedValue == userid)
                                        {

                                        }
                                        else
                                        {
                                            LoadSignatories();
                                        }




                                     //   if ((Session["usernamecs"].ToString() != User.Identity.Name))
                                            if ((Session["usernamecs"].ToString() != User.Identity.Name))
                                        {

                                            btnSubmit.Visible = false;

                                        }

                                    }
                                    else
                                    {
                                        this.lblerror.Visible = true;
                                        this.lblerror.Text = rst.Message.ToString().ToString();
                                    }



                                }
                                else
                                {
                                    ShowCompatritiveStatment();


                                    rst = this.RFQBO.GetRFQData(Convert.ToInt32(hdnRFQID.Value));
                                    // if calling from other List Forms
                                    if ((bool)rst.IsSuccessful)
                                    {
                                        if (rst.ResultSet.Tables[1].Rows.Count > 0)
                                        {
                                            if (rst.ResultSet.Tables[0].Rows[0][20].ToString() == User.Identity.Name)
                                            {
                                                btnSubmit.Visible = false;
                                                btnApproved.Visible = false;
                                                btnSentBack.Visible = false;
                                                txtSendingReason.Visible = false;
                                                lblComment.Visible = false;
                                                this.LoadRFQData(rst.ResultSet);
                                            }

                                            else
                                            {

                                                btnApproved.Visible = false;
                                                btnSentBack.Visible = false;
                                                txtSendingReason.Visible = false;
                                                lblComment.Visible = false;
                                                this.LoadRFQData(rst.ResultSet);

                                            }
                                        }
                                        else
                                        {

                                            btnSubmit.Visible = true;
                                            btnApproved.Visible = false;
                                            btnSentBack.Visible = false;
                                            txtSendingReason.Visible = true;
                                            lblComment.Visible = true;
                                            this.LoadRFQData(rst.ResultSet);

                                        }


                                    }

                                }


                            }
                            //long RFQID = long.Parse(hdnRFQID.Value);
                            //long RFQID = long.Parse(Request.QueryString["RFQID"].ToString().Trim());


                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                }
            }
        }
    }
    private void  SetSignatoriesEnableStatus(bool status)
    {
        this.ddlPreparedBy.Enabled = status;
        this.txtPreparedDate.ReadOnly = true;
        this.ddlModifiedBy.Enabled = status;
        this.txtModifiedDate.ReadOnly = true;
        this.ddlStatusChangedBy.Enabled = status;
        this.txtStatusChangedDate.ReadOnly = true;
        this.ddlApproved1By.Enabled = status;
        this.txtApproved1Date.ReadOnly = true;
        this.ddlIsApproved1.Enabled = status;
        this.ddlApproved2By.Enabled = status;
        this.txtApproved2Date.ReadOnly = true;
        this.ddlIsddlApproval2.Enabled = status;
        this.ddlApproved3By.Enabled = status;
        this.txtApproved3Date.ReadOnly = true;
        this.ddlIsddlApproval3.Enabled = status;
        this.ddlApproved4By.Enabled = status;
        this.txtApproved4Date.ReadOnly = true;
        this.ddlIsddlApproval4.Enabled = status;
        this.ddlApproved5By.Enabled = status;
        this.txtApproved5Date.ReadOnly = true;
        this.ddlIsddlApproval5.Enabled = status;

    }
    protected void LoadRFQData(DataSet ds)
    {
        Result rst;
        if ((ds.Tables[0].Rows.Count > 0))
        {
            ViewState["RFQID"] = ds.Tables[0].Rows[0]["RFQ_ID"];


            RFQCode = ds.Tables[0].Rows[0]["RFQ_Code"].ToString();

            this.IsthislastApproval.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Is_Last_Approval"]);

            gvRoutingSummary.Visible = true;
            gvRoutingSummary.DataSource = ds.Tables[4];
            gvRoutingSummary.DataBind();



            if ((ds.Tables[0].Rows[0]["Created_By_ID"]) != DBNull.Value)
            {
                ViewState["username"] = ds.Tables[0].Rows[0]["username"];
                ViewState["CreatedByID"] = ds.Tables[0].Rows[0]["Created_By_ID"];
                Prepare_By_Employee_ID.Text = ds.Tables[0].Rows[0]["Created_By_ID"].ToString();
                this.ddlPreparedBy.Items.Clear();
                this.ddlPreparedBy.Items.Add(new ListItem(ds.Tables[0].Rows[0]["username"].ToString(), ds.Tables[0].Rows[0]["Created_By_ID"].ToString()));
                this.txtPreparedDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Created_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
            }



            if (IsthislastApproval.Checked == false)
            {
                if (ds.Tables[2].Rows.Count > 0)
                {
                    if ((ds.Tables[2].Rows[0]["Employee_ID"]) != DBNull.Value && (Request.QueryString["OperationMode"] == "Edit"))
                    {

                        this.ddsentBack.Items.Clear();
                        ddsentBack.DataSource = ds.Tables[2];
                        ddsentBack.DataValueField = "Employee_ID";
                        ddsentBack.DataTextField = "User_ID";
                        ddsentBack.DataBind();
                        ddsentBack.Items.Insert(0, new ListItem("---Select---", "-1"));
                        lblSentBackTo.Visible = true;
                        ddsentBack.Visible = true;
                        btnSentBack.Visible = true;

                    }
                    else
                    {

                        ddsentBack.Visible = false;
                        btnSentBack.Visible = false;
                    }
                }

            }
            if (ds.Tables[1].Rows.Count > 0)
            {

                if (Convert.ToInt32(ds.Tables[1].Rows[0][6]) == Convert.ToInt32(ddlPreparedBy.SelectedValue) && (Convert.ToInt32(ds.Tables[1].Rows[0][9]) == 18))
                {
                    if (ddlPreparedBy.SelectedItem.Text == User.Identity.Name)
                    {


                        btnApproved.Visible = false;
                        btnSentBack.Text = "Submit";
                        lblSentBackTo.Visible = false;
                        ddsentBack.Visible = false;
                    }
                }
                else if (Convert.ToInt32(ds.Tables[1].Rows[0][6]) == Convert.ToInt32(ddlPreparedBy.SelectedValue) && ((ds.Tables[1].Rows[0][9]) != "18"))
                {
                    btnSentBack.Visible = false;
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    txtSendingReason.Visible = false;
                    lblComment.Visible = false;
                    btnApproved.Visible = false;
                }
            }




            //if (!IsDBNull(ds.Tables[0].Rows[0]["Mod ified_By_ID"]))

            //{
            //    this.ddlModifiedBy.Items.Clear();
            //    this.ddlModifiedBy.Items.Add(new ListItem(ds.Tables[0].Rows[0]["Modified_Emp_Name"], ds.Tables[0].Rows[0]["Modified_By_ID"]));
            //    this.txtModifiedDate.Text = Format(ds.Tables[0].Rows[0]["Modified_Date"], "dd/MM/yyyy hh:mm tt");
            //}

            //if (!IsDBNull(ds.Tables[0].Rows[0]["Status_Changed_By_ID"]))
            //{
            //    this.ddlStatusChangedBy.Items.Clear();
            //    this.ddlStatusChangedBy.Items.Add(new ListItem(ds.Tables[0].Rows[0]["Status_Changed_Emp_Name"], ds.Tables[0].Rows[0]["Status_Changed_By_ID"]));
            //    this.txtStatusChangedDate.Text = Format(ds.Tables[0].Rows[0]["Status_Changed_Date"], "dd/MM/yyyy hh:mm tt");
            //}

            //DateTime sdate = (DateTime) reader2["Date"];
            if ((ds.Tables[0].Rows[0]["Approval1_By_ID"]) != DBNull.Value)
            {
                if ((Session["usernamecs"].ToString() == ds.Tables[0].Rows[0]["empuserid1"].ToString()))
                {

                    btnSentBack.Text = "Submit";
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    btnApproved.Visible = false;
                }
                this.ddlApproved1By.Items.Clear();
                this.ddlApproved1By.Items.Add(new ListItem(ds.Tables[0].Rows[0]["empusername1"].ToString(), ds.Tables[0].Rows[0]["Approval1_By_ID"].ToString()));


                //this.txtApproved1Date.Text = string.Format("{0}", ds.Tables[0].Rows[0]["Approval1_Date"]);
                this.txtApproved1Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Approval1_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");

                this.ddlIsApproved1.SelectedValue = (ds.Tables[0].Rows[0].IsNull("Is_Approval1") ? "" : ((ds.Tables[0].Rows[0]["Is_Approval1"].ToString() == "True") ? "1" : "0"));
                this.ddlApproved1By.Visible = true;
                this.txtApproved1Date.Visible = true;
                this.ddlIsApproved1.Visible = true;
                this.lblApprovedBy1.Visible = true;
                this.lblApprovedBy1.Text = ("Approval 1 By " + ds.Tables[0].Rows[0]["DesignationAPP1"]);
            }
            else
            {
                this.lblApprovedBy1.Text = ("Approval 1 By " + AppUtility.GetEmployeeDesignation.ToString());
            }


            if ((ds.Tables[0].Rows[0]["Approval2_By_ID"]) != DBNull.Value)
            {

                if ((Session["usernamecs"].ToString() == ds.Tables[0].Rows[0]["empuserid2"].ToString()))
                {
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    btnSentBack.Text = "Submit";
                    btnApproved.Visible = false;

                }
                this.ddlApproved2By.Items.Clear();
                this.ddlApproved2By.Items.Add(new ListItem(ds.Tables[0].Rows[0]["empusername2"].ToString(), ds.Tables[0].Rows[0]["Approval2_By_ID"].ToString()));
                this.txtApproved2Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Approval2_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                this.ddlIsddlApproval2.SelectedValue = (ds.Tables[0].Rows[0].IsNull("Is_Approval2") ? "" : ((ds.Tables[0].Rows[0]["Is_Approval2"].ToString() == "True") ? "1" : "0"));

                this.ddlApproved2By.Visible = true;
                this.txtApproved2Date.Visible = true;
                this.ddlIsddlApproval2.Visible = true;
                this.lblApproval2Df.Visible = true;
                this.lblApproval2Df.Text = ("Approval 2 By " + ds.Tables[0].Rows[0]["DesignationAPP2"]);
            }
            else
            {
                this.lblApproval2Df.Text = ("Approval 2 By " + AppUtility.GetEmployeeDesignation.ToString());
            }


            if ((ds.Tables[0].Rows[0]["Approval3_By_ID"]) != DBNull.Value)
            {
                if (Session["usernamecs"].ToString() == ds.Tables[0].Rows[0]["empuserid3"].ToString())
                {

                    btnSentBack.Text = "Submit";
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    btnApproved.Visible = false;
                }
                this.ddlApproved3By.Items.Clear();
                this.ddlApproved3By.Items.Add(new ListItem(ds.Tables[0].Rows[0]["empusername3"].ToString(), ds.Tables[0].Rows[0]["Approval3_By_ID"].ToString()));
                this.txtApproved3Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Approval3_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                this.ddlIsddlApproval3.SelectedValue = (ds.Tables[0].Rows[0].IsNull("Is_Approval3") ? "" : ((ds.Tables[0].Rows[0]["Is_Approval3"].ToString() == "True") ? "1" : "0"));
                this.ddlApproved3By.Visible = true;
                this.txtApproved3Date.Visible = true;
                this.ddlIsddlApproval3.Visible = true;
                this.lblApproval3GM.Visible = true;
                this.lblApproval3GM.Text = ("Approval 3 By " + ds.Tables[0].Rows[0]["DesignationAPP3"]);
            }
            else
            {
                this.lblApproval3GM.Text = ("Approval 3 By " + AppUtility.GetEmployeeDesignation.ToString());
            }

            if ((ds.Tables[0].Rows[0]["Approval4_By_ID"]) != DBNull.Value)
            {
                if ((Session["usernamecs"].ToString() == ds.Tables[0].Rows[0]["empuserid4"].ToString()))
                {

                    btnSentBack.Text = "Submit";
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    btnApproved.Visible = false;

                }
                this.ddlApproved4By.Items.Clear();
                this.ddlApproved4By.Items.Add(new ListItem(ds.Tables[0].Rows[0]["empusername4"].ToString(), ds.Tables[0].Rows[0]["Approval4_By_ID"].ToString()));
                this.txtApproved4Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Approval4_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                this.ddlIsddlApproval4.SelectedValue = (ds.Tables[0].Rows[0].IsNull("Is_Approval4") ? "" : ((ds.Tables[0].Rows[0]["Is_Approval4"].ToString() == "True") ? "1" : "0"));
                this.ddlApproved4By.Visible = true;
                this.txtApproved4Date.Visible = true;
                this.ddlIsddlApproval4.Visible = true;
                this.lblApproval4DFOPS.Visible = true;
                this.lblApproval4DFOPS.Text = ("Approval 4 By " + ds.Tables[0].Rows[0]["DesignationAPP4"]);
            }
            else
            {
                this.lblApproval4DFOPS.Text = ("Approval 4 By " + AppUtility.GetEmployeeDesignation.ToString());
            }

            if ((ds.Tables[0].Rows[0]["Approval5_By_ID"]) != DBNull.Value)
            {
                if ((Session["usernamecs"].ToString() == ds.Tables[0].Rows[0]["empuserid5"].ToString()))
                {

                    btnSentBack.Text = "Submit";
                    lblSentBackTo.Visible = false;
                    ddsentBack.Visible = false;
                    btnApproved.Visible = false;

                }
                this.ddlApproved5By.Items.Clear();
                this.ddlApproved5By.Items.Add(new ListItem(ds.Tables[0].Rows[0]["empusername5"].ToString(), ds.Tables[0].Rows[0]["Approval5_By_ID"].ToString()));
                this.txtApproved5Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Approval5_Date"].ToString()).ToString("dd/MM/yyyy hh:mm tt");
                this.ddlIsddlApproval5.SelectedValue = (ds.Tables[0].Rows[0].IsNull("Is_Approval5") ? "" : ((ds.Tables[0].Rows[0]["Is_Approval5"].ToString() == "True") ? "1" : "0"));
                this.ddlApproved5By.Visible = true;
                this.txtApproved5Date.Visible = true;
                this.ddlIsddlApproval5.Visible = true;
                this.lblApproval5CorpHOD.Visible = true;
                this.lblApproval5CorpHOD.Text = ("Approval 5 By " + ds.Tables[0].Rows[0]["DesignationAPP5"]);
            }
            else
            {
                this.lblApproval5CorpHOD.Text = ("Approval 5 By " + AppUtility.GetEmployeeDesignation.ToString());
            }


            ////if ((UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanEdit")
            ////            && ((User.Identity.Name == this.ddlPreparedBy.SelectedValue)
            ////            && ((this.ddlApproved1By.Items.Count == 0)
            ////            && (Session["usernamecs"].ToString() == User.Identity.Name)))))
            ////{
            ////    this.LoadDetailStartupData();
            ////    this.gvItemDetail.ShowFooter = true;
            ////    this.gvAttachmentDetail.ShowFooter = true;
            ////}
            ////else
            ////{
            ////    this.LoadDetailStartupData();
            ////    this.gvItemDetail.ShowFooter = true;
            ////    this.gvAttachmentDetail.ShowFooter = false;
            ////}

            //ViewState("Item_ID") = ds.Tables[1].Rows[0]["Item_ID"].ToString();
            //Session((txtTransactionID.Text.Trim + "AMRItemDetailTable")) = ds.Tables[1];
            //rst = this.RFQBO.LoadItemCostEstimationDetail(ViewState("AMRID"), lblPropertyID.Text, hdnDepartmentCode.Value);
            //if ((ds.Tables[1].Rows.Count == 1))
            //{
            //    this.gvItemDetail.ShowFooter = true;
            //    gvItemDetail.DataSource = rst.ResultSet.Tables[0];
            //    gvItemDetail.DataBind();
            //    this.gvItemDetail.FooterRow.Cells(10).Text = "Total";
            //    this.gvItemDetail.FooterRow.Cells(10).Font.Bold = true;
            //    this.gvItemDetail.FooterRow.Cells(10).HorizontalAlign = HorizontalAlign.Right;
            //    this.gvItemDetail.FooterRow.Cells(12).Text = string.Format("{0:#,##0.##}", Convert.ToInt64(ds.Tables[0].Rows[0]["Total_Price"]));
            //    gvItemDetail.FooterRow.Cells[12].Font.Bold = true;
            //}
            //else
            //{
            //    this.LoadAMRItemDetail(rst.ResultSet.Tables[0]);
            //}

            //if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            //{
            //    this.LoadItemCostEstimationDetail(rst.ResultSet.Tables[0]);
            //}

            //foreach (GridViewRow gvrItemCost in gvItemDetail.Rows)
            //{
            //    if ((rst.ResultSet.Tables[0].Rows[Convert.ToInt16(gvrItemCost.DataItemIndex)][7] == "Non-Budgeted"))
            //    {
            //        gvrItemCost.Cells[17].ForeColor = System.Drawing.Color.Red;
            //    }

            //}

            //this.gvForwardSummary.Visible = true;
            //this.gvForwardSummary.DataSource = ds.Tables[3];
            //this.gvForwardSummary.DataBind();
            //Session((txtTransactionID.Text.Trim + "AttachmentDetailTable")) = CreateAMRAttachmentDetailTable();
            //Session((txtTransactionID.Text.Trim + "AttachmentDetailTable")) = ds.Tables[5];
            //this.LoadAMRAttachmentDetail(ds.Tables[5]);
            //if ((ds.Tables[4].Rows.Count > 0))
            //{
            //    btnGeneratePO.Visible = false;
            //}

            //if ((ds.Tables[8].Rows.Count > 0))
            //{
            //    gvPODetail.DataSource = ds.Tables[8];
            //    gvPODetail.DataBind();
            //}



            Result rst2 = RFQBO.GetExistsUserInRFQApprovalWorkflowSetup(Convert.ToInt32(Hdnpropertyid.Value), Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(hdnRFQID.Value));
            if (((User.Identity.Name == this.ddlPreparedBy.SelectedItem.Text) && ((Convert.ToInt32(rst2.ResultSet.Tables[1].Rows[0]["forupdate"]) == 1) && (Session["usernamecs"].ToString() == User.Identity.Name))))
            {
                if ((this.IsthislastApproval.Checked == true))
                {

                    this.SetSignatoriesEnableStatus(false);
                }
                else if ((this.IsthislastApproval.Checked == false))
                {

                    this.SetSignatoriesEnableStatus(true);
                }

            }
            else
            {

                this.SetSignatoriesEnableStatus(false);
            }

            //if ((rdbUnListedItems.Checked == true))
            //{
            //    gvAttachmentDetail.Visible = true;
            //    foreach (GridViewRow gvr in gvItemDetail.Rows)
            //    {
            //        TextBox txtUnitPrice;
            //        gvr.FindControl("txtUnitPrice");
            //        TextBox;
            //        txtUnitPrice.Enabled = true;
            //    }

            //}

            this.lblerror.Text = "";
        }
        else
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = "The record couldn\'t be fetched!";
            return;
        }

    }

    public string ReturnExcelRTS(string FromDir, string ToDir)
    {
        try
        {
            System.Diagnostics.Process[] pProcess = System.Diagnostics.Process.GetProcessesByName("Excel");
            foreach (System.Diagnostics.Process p in pProcess)
            {
                p.Kill();
            }

            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dt1 = new System.Data.DataTable();
            if (File.Exists(ToDir))
            {
                File.Delete(ToDir);
            }

            //My.Computer.FileSystem.CopyFile(FromDir, ToDir);
            System.IO.File.Copy(FromDir, ToDir);
            Microsoft.Office.Interop.Excel.Application xlApp = new Microsoft.Office.Interop.Excel.Application();
            Workbook xlBook = xlApp.Workbooks.Open(ToDir);
            Worksheet xlWorkSheet = (Worksheet)xlBook.Worksheets["Sheet1"];
            Range formatRange;
            formatRange = xlWorkSheet.Range["B3", "C7"];
            formatRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(192, 192, 192));

            formatRange.Cells.BorderAround2(XlLineStyle.xlContinuous, XlBorderWeight.xlMedium, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
            xlWorkSheet.Range["B3"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B4"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B5"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B6"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B7"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeBottom].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B3"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B7"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeTop].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B4"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B5"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B6"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;
            xlWorkSheet.Range["B7"].Cells.Borders[Microsoft.Office.Interop.Excel.XlBordersIndex.xlEdgeRight].Weight = Microsoft.Office.Interop.Excel.XlBorderWeight.xlMedium;

            xlWorkSheet.Cells[3, 2] = "Property:";
            xlWorkSheet.Cells[4, 2] = "RFQ ID:";
            xlWorkSheet.Cells[5, 2] = "RFQ Title:";
            xlWorkSheet.Cells[6, 2] = "Project:";
            xlWorkSheet.Cells[7, 2] = "Closing Date:";
            xlWorkSheet.Range["B3", "B3"].ColumnWidth = 15;
            xlWorkSheet.Range["B4", "B4"].ColumnWidth = 15;
            xlWorkSheet.Range["B5", "B5"].ColumnWidth = 15;
            xlWorkSheet.Range["B6", "B6"].ColumnWidth = 15;
            xlWorkSheet.Range["B7", "B7"].ColumnWidth = 15;
            xlWorkSheet.Range["C3", "C3"].ColumnWidth = 40;
            xlWorkSheet.Range["C4", "C4"].ColumnWidth = 40;
            xlWorkSheet.Range["C5", "C5"].ColumnWidth = 40;
            xlWorkSheet.Range["C6", "C6"].ColumnWidth = 40;
            xlWorkSheet.Range["C7", "C7"].ColumnWidth = 40;

            xlWorkSheet.Cells[3, 3] = lblProperty.Text;
            xlWorkSheet.Cells[4, 3] = lbrfqid.Text;
            xlWorkSheet.Cells[5, 3] = lbrfqtitle.Text;
            xlWorkSheet.Cells[6, 3] = lbproject.Text;
            xlWorkSheet.Cells[7, 3] = lblclosingdate.Text;
            xlWorkSheet.Cells[10, 2] = "Item ID";
            xlWorkSheet.Cells[10, 3] = "Item Name";
            xlWorkSheet.Cells[10, 4] = "Item Description";
            xlWorkSheet.Cells[10, 5] = "Quantity";

            formatRange = xlWorkSheet.Range["B10", "E10"];
            xlWorkSheet.Range["B10", "E10"].RowHeight = 20;
            formatRange.HorizontalAlignment = XlHAlign.xlHAlignCenter;
            formatRange.VerticalAlignment = XlVAlign.xlVAlignCenter;
            formatRange.Cells.Font.Bold = true;
            //xlWorkSheet.Range["C8:D8"].Merge(true);
            formatRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
            formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);

            Result rst = RFQBO.GetComparitiveStatment(int.Parse(hdnRFQID.Value));
            dt = rst.ResultSet.Tables[0];

            int j = 11;
            int k = 11;
            for (int index = 0; (index <= (dt.Rows.Count - 1)); index++)
            {
                xlWorkSheet.Range[("B" + j), ("B" + j)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[("B" + j), ("B" + j)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[("B" + j), ("B" + j)].Cells.Font.Bold = true;
                xlWorkSheet.Range[("B" + j), ("B" + j)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Cells[j, 2] = dt.Rows[index]["Item_ID"];
                xlWorkSheet.Range[("B" + k), ("B" + j)].ColumnWidth = 15;
                xlWorkSheet.Range[("B" + k), ("B" + j)].RowHeight = 20;
                xlWorkSheet.Range[("C" + j), ("C" + j)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Range[("C" + j), ("C" + j)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[("C" + j), ("C" + j)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[("C" + j), ("C" + j)].Cells.Font.Bold = true;
                xlWorkSheet.Cells[j, 3] = dt.Rows[index]["Item_Name"];
                xlWorkSheet.Range[("C" + k), ("C" + j)].ColumnWidth = 45;
                // xlWorkSheet.Range[("C" + j), ("D" + j)].Merge(true);

                xlWorkSheet.Range[("D" + j), ("D" + j)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Range[("D" + j), ("D" + j)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[("D" + j), ("D" + j)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[("D" + j), ("D" + j)].Cells.Font.Bold = true;
                xlWorkSheet.Cells[j, 4] = dt.Rows[index]["Item_Description"];
                xlWorkSheet.Range[("D" + k), ("D" + j)].ColumnWidth = 45;

                xlWorkSheet.Range[("E" + j), ("E" + j)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Range[("E" + j), ("E" + j)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[("E" + j), ("E" + j)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[("E" + j), ("E" + j)].Cells.Font.Bold = true;
                xlWorkSheet.Cells[j, 5] = dt.Rows[index]["Quantity"];
                xlWorkSheet.Range[("E" + k), ("E" + j)].ColumnWidth = 10;

                xlWorkSheet.Range[("B" + k), ("E" + j)].Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
                j = (j + 1);
            }

            string[] xcells = { "", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
                                "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ",
                                "BA", "BB", "BC", "BD", "BE", "BF", "BG", "BH", "BI", "BJ", "BK", "BL", "BM", "BN", "BO", "BP", "BQ", "BR", "BS", "BT", "BU", "BV", "BW", "BX", "BY", "BZ",
                                "CA", "CB", "CC", "CD", "CE", "CF", "CG", "CH", "CI", "CJ", "CK", "CL", "CM", "CN", "CO", "CP", "CQ", "CR", "CS", "CT", "CU", "CV", "CW", "CX", "CY", "CZ",
                                "DA", "DB", "DC", "DD", "DE", "DF", "DG", "DH", "DI", "DJ", "DK", "DL", "DM", "DN", "DO", "DP", "DQ", "DR", "DS", "DT", "DU", "DV", "DW", "DX", "DY", "DZ"
                              };

            int G = 7;
            int G1 = 10;

            for (int i = 0; i < rst.ResultSet.Tables[1].Rows.Count; i++)
            {
                //xlWorkSheet.Range["G7:I7"].Merge(true);
                xlWorkSheet.Range[xcells[G] + "9", xcells[G + 2] + "9"].Merge(true);
                xlWorkSheet.Cells[9, G] = rst.ResultSet.Tables[1].Rows[i]["Supplier_Name"].ToString();

                xlWorkSheet.Cells[10, G] = "Response";
                xlWorkSheet.Cells[10, G + 1] = "Bid";
                xlWorkSheet.Cells[10, G + 2] = "Total";

                formatRange = xlWorkSheet.Range[xcells[G] + "9", xcells[G + 2] + "10"];
                formatRange.HorizontalAlignment = XlHAlign.xlHAlignCenter;
                formatRange.VerticalAlignment = XlVAlign.xlVAlignCenter;
                formatRange.Cells.Font.Bold = true;
                //xlWorkSheet.Range["C8:D8"].Merge(true);
                formatRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
                formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                int ind = 11;
                int grandtotal1 = 0;
                for (int l = 0; l < rst.ResultSet.Tables[0].Rows.Count; l++)
                {
                    if ((rst.ResultSet.Tables[0].Rows[l][i + 5]).ToString() != "")
                    {
                        if (Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l]["minvas"].ToString()) == Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l][i + 5].ToString()))
                        {
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G] = "Yes";
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].ColumnWidth = 15;

                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G + 1] = Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l][i + 5].ToString()).ToString("###,##0.##");
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G] + ind)].ColumnWidth = 15;

                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G + 2] = Convert.ToDecimal(Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l]["Quantity"].ToString()) * Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l][i + 5].ToString())).ToString("###,##0.##");
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].ColumnWidth = 15;
                            grandtotal1 += Convert.ToInt32(rst.ResultSet.Tables[0].Rows[l]["Quantity"]) * Convert.ToInt32(rst.ResultSet.Tables[0].Rows[l][i + 5]);
                            formatRange = xlWorkSheet.Range[xcells[G] + ind, xcells[G + 2] + ind];
                            formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));

                            formatRange = xlWorkSheet.Range[xcells[G] + ind, xcells[G + 2] + ind];
                            formatRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(250, 191, 143));
                        }
                        else
                        {
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G] = "Yes";
                            xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].ColumnWidth = 15;

                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G + 1] = Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l][i + 5].ToString()).ToString("###,##0.##");
                            xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].ColumnWidth = 15;

                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].Cells.Font.Bold = true;
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                            xlWorkSheet.Cells[ind, G + 2] = Convert.ToDecimal(Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l]["Quantity"].ToString()) * Convert.ToDecimal(rst.ResultSet.Tables[0].Rows[l][i + 5].ToString())).ToString("###,##0.##");
                            xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].ColumnWidth = 15;
                            grandtotal1 += Convert.ToInt32(rst.ResultSet.Tables[0].Rows[l]["Quantity"]) * Convert.ToInt32(rst.ResultSet.Tables[0].Rows[l][i + 5]);
                            formatRange = xlWorkSheet.Range[xcells[G] + ind, xcells[G + 2] + ind];
                            formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
                        }
                    }
                    else
                    {
                        xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                        xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                        xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].Cells.Font.Bold = true;
                        xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                        xlWorkSheet.Cells[ind, G] = "No";
                        xlWorkSheet.Range[(xcells[G] + ind), (xcells[G] + ind)].ColumnWidth = 15;

                        xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                        xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                        xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].Cells.Font.Bold = true;
                        xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G + 1] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                        xlWorkSheet.Cells[ind, G + 1] = "";
                        xlWorkSheet.Range[(xcells[G + 1] + ind), (xcells[G] + ind)].ColumnWidth = 15;

                        xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                        xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].VerticalAlignment = XlVAlign.xlVAlignTop;
                        xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].Cells.Font.Bold = true;
                        xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                        xlWorkSheet.Cells[ind, G + 2] = "";
                        xlWorkSheet.Range[(xcells[G + 2] + ind), (xcells[G + 2] + ind)].ColumnWidth = 15;

                        formatRange = xlWorkSheet.Range[xcells[G] + ind, xcells[G + 2] + ind];
                        formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
                    }
                    ind = ind + 1;
                }
                xlWorkSheet.Range[(xcells[G + 2] + 15), (xcells[G + 2] + 15)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[(xcells[G + 2] + 15), (xcells[G + 2] + 15)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[(xcells[G + 2] + 15), (xcells[G + 2] + 15)].Cells.Font.Bold = true;
                xlWorkSheet.Range[(xcells[G + 2] + 15), (xcells[G + 2] + 15)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Range[(xcells[G + 1] + 15), (xcells[G + 1] + 15)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[(xcells[G + 1] + 15), (xcells[G + 1] + 15)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[(xcells[G + 1] + 15), (xcells[G + 1] + 15)].Cells.Font.Bold = true;
                xlWorkSheet.Range[(xcells[G + 1] + 15), (xcells[G + 1] + 15)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                xlWorkSheet.Range[(xcells[G] + 15), (xcells[G] + 15)].HorizontalAlignment = XlHAlign.xlHAlignLeft;
                xlWorkSheet.Range[(xcells[G] + 15), (xcells[G] + 15)].VerticalAlignment = XlVAlign.xlVAlignTop;
                xlWorkSheet.Range[(xcells[G] + 15), (xcells[G] + 15)].Cells.Font.Bold = true;
                xlWorkSheet.Range[(xcells[G] + 15), (xcells[G] + 15)].BorderAround(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlColorIndex.xlColorIndexAutomatic, XlColorIndex.xlColorIndexAutomatic);
                formatRange = xlWorkSheet.Range[xcells[G] + 15, xcells[G + 2] + 15];
                formatRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(0, 125, 197));
                xlWorkSheet.Range[xcells[G] + "15", xcells[G + 1] + "15"].Merge(true);    
                xlWorkSheet.Cells[15, G] = "Grand Total";

                xlWorkSheet.Cells[15, G + 2] = grandtotal1.ToString("###,##0.##");
                G = G + 4;

            }
            xlBook.Save();
            xlBook.Close();
            ////CommonFunc.WriteLog("Check 14", CommonFunc.LogType.Errorslog, "frmDateRange", Server.MapPath(""));
            releaseObject(xlWorkSheet);
            releaseObject(xlBook);
            releaseObject(xlBook);
            releaseObject(xlApp);
            //CommonFunc.WriteLog("Check 15", CommonFunc.LogType.Errorslog, "frmDateRange", Server.MapPath(""));
        }
        catch (Exception ex)
        {
            return (ex.Message + (" Stack Trace : " + ex.StackTrace));
        }
        return "Success";
    }
    private void releaseObject(object obj)
    {
        try
        {
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
            obj = null;
        }
        catch (Exception ex)
        {
            obj = null;
        }
        finally
        {
            GC.Collect();
        }

    }
    protected void btnExcel_Click(object sender, System.EventArgs e)
    {
        string fname = "";
        string path = "";
        string url = "";
        string msg = "";

        fname = "244-RTS-502-A.XLS";
        path = Server.MapPath("");
        url = (path + ("\\" + fname));
        string url2 = (path + ("\\Rpt2\\" + fname));


        DirectoryInfo outputDir = new DirectoryInfo((path));
        if (!outputDir.Exists)
        {
            throw new Exception("Output Directory doesn\'t exists");
        }

        msg = ReturnExcelRTS(url, url2);

        if ((msg == "Success"))
        {
            lblerror.Visible = false;
            lblerror.Text = "";
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("content-disposition", "attachment;filename=" + "" + lbrfqid.Text + " - Comparative Statement.XLS");
            Response.WriteFile(url2);
            Response.Flush();
            Response.End();
        }
        else
        {
            lblerror.Text = msg;
            lblerror.Visible = true;
            lblerror.ForeColor = System.Drawing.Color.Red;
        }
    }
    protected void linkview_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
    }
    protected void btnSubmit_Click(object sender, System.EventArgs e)
    {
        Result rst;
        Result rstSupervisor;
        Result rstApprovalSequence;
        rstApprovalSequence = RFQBO.getFirstApproval(Convert.ToInt32(Hdnpropertyid.Value), 0);
        if (rstApprovalSequence.ResultSet.Tables[0].Rows[0][5].ToString() == "True")
        {
            rstSupervisor = RFQBO.GetSupervisor(User.Identity.Name);
            if (rstSupervisor.ResultSet.Tables[0].Rows.Count > 0)
            {
                if (rstSupervisor.ResultSet.Tables[0].Rows[0][3].ToString() != "" & rstSupervisor.ResultSet.Tables[0].Rows[0][3].ToString() != null)
                {
                    txtSendTo.Text = rstSupervisor.ResultSet.Tables[0].Rows[0][3].ToString();
                    EmailSentToName = rstSupervisor.ResultSet.Tables[0].Rows[0][2].ToString();
                    EmailRole = "HOD Approval";
                    Routing = "for HOD Approval";
                    RoutingReason = 1;
                    Activity_Type_ID = 1;
                    FirstLastName = rstSupervisor.ResultSet.Tables[0].Rows[0][2].ToString();
                }
                else
                {
                    lblerror.Text = "P2P ID of next level supervisor is not available or may not be active.";
                    return;
                }
            }
            else
            {
                lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active.";
                return;
            }
        }

        else
        {
            if (rstApprovalSequence.ResultSet.Tables[1].Rows.Count > 0)
            {
                if (rstApprovalSequence.ResultSet.Tables[1].Rows[0][2].ToString() != "" & rstApprovalSequence.ResultSet.Tables[1].Rows[0][2].ToString() != null)
                {
                    txtSendTo.Text = rstApprovalSequence.ResultSet.Tables[0].Rows[0][3].ToString();
                    EmailSentToName = rstApprovalSequence.ResultSet.Tables[0].Rows[0][2].ToString();
                    EmailRole = "Approval 1";
                    Routing = "for Approval 1";
                    RoutingReason = 1;
                    Activity_Type_ID = 1;
                    FirstLastName = rstApprovalSequence.ResultSet.Tables[0].Rows[0][5].ToString();
                }
                else
                {
                    lblerror.Text = "P2P ID of next level supervisor is not available or may not be active.";
                    return;
                }
            }
            else
            {
                lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active.";
                return;
            }
        }
        rst = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 29, Convert.ToInt32(this.txtSendTo.Text.Trim()), this.txtSendingReason.Text.Trim(), 1);

        if ((bool)rst.IsSuccessful)
        {
            Result rst2 = RFQBO.GetRFQCode(Convert.ToInt32(hdnRFQID.Value));
            sendMail(rst2.ResultSet.Tables[0].Rows[0][0].ToString(), lblProperty.Text, "C", Routing, false, FormID, 2);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'Comparative Statement of the RFQ has been routed  " 
                + (FirstLastName + (" for " + (Routing + ".\');window.location.href=\'../../Dashboard.aspx\'")))), true);
        }
        else
        {
            this.lblerror.Visible = true;
            this.lblerror.Text = rst.Message.ToString();
            return;
        }
    }
    private void sendMail(string TransactionID, string txtProperty, string Request_Type, string ApprovalAction, bool LastApproval, int Formid, int Activityid)
    {
        try
        {
            string Subject = "";
            string body = "";
            int IsSuccessfull;
            string RoutedName;
            string EmailAddress;
            string CcEmail;
            CcEmail = "";
            string Prefix = TransactionID.Substring(0, 3);
            if ((Prefix == "PSL"))
            {
                CompanyName = "Pakistan Services Limited";
            }
            else
            {
                CompanyName = "Hashwani Hotels Limited";
            }
            Result rst = RFQBO.GetsubjectBodyforEmail(Formid, Activityid);
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                Subject = "P2P - '" + TransactionID + "'" + " " + rst.ResultSet.Tables[0].Rows[0][0].ToString() + "";
                body = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                Result rst1 = RFQBO.GetEmailtable(this.txtSendTo.Text, Prepare_By_Employee_ID.Text, 0, Convert.ToInt32(hdnRFQID.Value));
                if (((rst1.ResultSet.Tables[0].Rows.Count == 0)
                            || (rst1.ResultSet.Tables[4].Rows.Count == 0)))
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Email Address is not exist.";
                    return;
                }
                else if ((LastApproval == false))
                {
                    EmailAddress = rst1.ResultSet.Tables[0].Rows[0][0].ToString();
                    RoutedName = rst1.ResultSet.Tables[0].Rows[0][1].ToString();}
                else
                {
                    EmailAddress = rst1.ResultSet.Tables[0].Rows[0][0].ToString();
                    // 'Get Email of Sendto
                    RoutedName = rst1.ResultSet.Tables[0].Rows[0][1].ToString();
                    // 'Get Email of Sendto
                    CcEmail = rst1.ResultSet.Tables[4].Rows[0][0].ToString();
                }
                IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, body, txtProperty, RoutedName,ApprovalAction, CcEmail);
            if ((IsSuccessfull == 1))
            {
                RFQBO.InsertEmailLogs(Convert.ToInt32(FormID), TransactionID, Convert.ToInt32(AppUtility.GetEmployeeID), EmailAddress, "E", "E");
            }
            }

             this.lblerror.Text = "";
        }
        catch (Exception ex)
        {
            this.lblerror.Text = "SMTP problem , email is not sent!";
        }
    }
    public int SendEmailToAllApproval(string ToEmail, string subject, string TransactionID, string ActionText, string txtProperty, string RoutedName, string PendingAction, string CcEmail = "")
    {
        try
        {
            string[] MailBody = new string[25];
            // Warning!!! Optional parameters not supported
            MailBody[0] = ActionText;
            MailBody[1] = "RFQ ID.";
            MailBody[2] = TransactionID;
            MailBody[3] = "RFQ Title: ";
            MailBody[4] = lbrfqtitle.Text;
            MailBody[5] = "Project: ";
            MailBody[6] = lbproject.Text;
            MailBody[7] = "Status: ";
            MailBody[8] = "Commercial Evaluation";
            MailBody[9] = "Closingdate and time: ";
            MailBody[10] = lblclosingdate.Text;
            MailBody[11] = "Prepared By: ";
            MailBody[12] = ddlPreparedBy.SelectedItem.Text;
            MailBody[13] = "Prepared Date: ";
            MailBody[14] = txtPreparedDate.Text;
            MailBody[15] = "Sent By: ";
            MailBody[16] = User.Identity.Name;
            MailBody[17] = "Sent Date: ";
            MailBody[18] = DateTime.Now.ToString("dd/MM/yyyy");
            MailBody[19] = "Pending Action: ";
            MailBody[20] = PendingAction;
            MailBody[21] = "Comment: ";
            MailBody[22] = this.txtSendingReason.Text;
            MailBody[23] = ("Please click following link to view details of your RFQ Request:" + ("<br>" + ("<a href= "
                        + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + (" > "
                        + (System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>"))))));
            MailBody[24] = CompanyName;
            EmailFormating EmailFormating = new EmailFormating();
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 10, CcEmail); 
            return 1;
        }
        catch (Exception ex)
        {
            return 0;
        }
    }
    protected void LoadSignatories()
    {

       
        if ((UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanEdit")
                    && (Session["usernamecs"].ToString() == User.Identity.Name)))
        {
            this.ddlModifiedBy.Items.Clear();
            this.ddlModifiedBy.Items.Add(new ListItem(User.Identity.Name, User.Identity.Name));
            this.txtModifiedDate.Text = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy hh:mm tt");
            this.ddlModifiedBy.Enabled = true;
        }
        Result rst = RFQBO.GetExistsUserInRFQApprovalWorkflowSetup(Convert.ToInt32(Hdnpropertyid.Value), Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(hdnRFQID.Value));

        if (((this.ddlApproved1By.Items.Count == 0)
                    && (UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanApprove1")
                    && ((User.Identity.Name == Session["usernamecs"].ToString())
                    && ((Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0]["count_for_approval_system_enable_disabled"]) == 1)
                    && ((IsthislastApproval.Checked == false)
                    && (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["forupdate"]) == 0)))))))
        {
            EnableNDisableApproval_1();
        }
        else if (((this.ddlApproved2By.Items.Count == 0)
                    && (UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanApprove2")
                    && ((User.Identity.Name == Session["usernamecs"].ToString())
                    && ((IsthislastApproval.Checked == false)
           && ((Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0]["count_for_approval_system_enable_disabled"]) == 1)
                    && ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["CheckValueinRFQSetup"]) != 0)
                    && (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["forupdate"]) == 0))))))))
        {
            EnableNDisableApproval_2();
        }
        else if (((this.ddlApproved3By.Items.Count == 0)
                    && (UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanApprove3")
                    && ((User.Identity.Name == Session["usernamecs"].ToString())
                    && ((IsthislastApproval.Checked == false)
           && ((Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0]["count_for_approval_system_enable_disabled"]) == 1)
                    && ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["CheckValueinRFQSetup"]) != 0)
                    && (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["forupdate"]) == 0))))))))
        {
            EnableNDisableApproval_3();
        }
        else if (((this.ddlApproved4By.Items.Count == 0)
                    && (UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanApprove4")
                    && ((User.Identity.Name == Session["usernamecs"].ToString())
                    && ((IsthislastApproval.Checked == false)
              && ((Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0]["count_for_approval_system_enable_disabled"]) == 1)
                    && ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["CheckValueinRFQSetup"]) != 0)
                    && (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["forupdate"]) == 0))))))))
        {
            EnableNDisableApproval_4();
        }
        else if (((this.ddlApproved5By.Items.Count == 0)
                    && (UtilityMethods.IsRightAllowed((System.Data.DataTable)Session["UserRights"], FormID, "CanApprove5")
                    && ((User.Identity.Name == Session["usernamecs"].ToString())
                    && ((IsthislastApproval.Checked == false)
              && ((Convert.ToInt32(rst.ResultSet.Tables[2].Rows[0]["count_for_approval_system_enable_disabled"]) == 1)
                    && ((Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["CheckValueinRFQSetup"]) != 0)
                    && (Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0]["forupdate"]) == 0))))))))
        {
            EnableNDisableApproval_5();
        }

        else
        {
            btnSubmit.Visible = false;
            return;
        }

    }
    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/"
                        + (sp[0] + ("/" + sp[2])))));
    }
    protected void btnSentBack_Click(object sender, System.EventArgs e)
    {
        if ((Request.QueryString["OperationMode"] == "Edit"))
        {
            if ((Page.IsValid == true))
            {
                //  btnSentBack.Text = "Submit";
                if (ddsentBack.SelectedItem.Text != "---Select---" || ddsentBack.Visible == false)
                {
                    Result rst2 = RFQBO.GetRFQCode(Convert.ToInt32(hdnRFQID.Value));
                    if (ddsentBack.Visible == false)
                    {
                        string sentname = ddsentBack.SelectedItem.Text;
                        Result rst1 = this.RFQBO.GetRFQData(int.Parse(hdnRFQID.Value));
                        Result rst = this.RFQBO.GetActivityId(rst1.ResultSet.Tables[3].Rows[0][1].ToString(), int.Parse(hdnRFQID.Value));
                        Result rst5 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 30, Convert.ToInt32(rst1.ResultSet.Tables[3].Rows[0][0]), this.txtSendingReason.Text.Trim(), Convert.ToInt32(rst2.ResultSet.Tables[1].Rows[0][0]));
                        if ((bool)rst5.IsSuccessful)
                        {
                            txtSendTo.Text = rst1.ResultSet.Tables[3].Rows[0][0].ToString();
                            sendMail(rst2.ResultSet.Tables[0].Rows[0][0].ToString(), lblProperty.Text, "C", rst2.ResultSet.Tables[1].Rows[0][1].ToString(), false, FormID, 30);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The RFQ ID: " + rst2.ResultSet.Tables[0].Rows[0][0].ToString() + " has been saved successfully and sent to " + rst1.ResultSet.Tables[3].Rows[0][1] + " "  + "For " + rst2.ResultSet.Tables[1].Rows[0][1].ToString() + ".'); window.location.href='../../Dashboard.aspx'", true);
                        }
                        else
                        {
                            this.lblerror.Visible = true;
                            this.lblerror.Text = rst2.Message.ToString();
                            return;
                        }
                    }
                    else
                    {
                        bool Value = CheckApprovalHierarchy(txthdnApprovalSequence.Text);
                        int sentto = Convert.ToInt32(ddsentBack.SelectedValue);
                        string sentname = ddsentBack.SelectedValue;
                        Result insertrecord = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 17, sentto, this.txtSendingReason.Text.Trim(), 18);
                        if ((bool)insertrecord.IsSuccessful)
                        {
                            txtSendTo.Text = sentname;
                            sendMail(rst2.ResultSet.Tables[0].Rows[0][0].ToString(), lblProperty.Text, "C", " For Enquiry", false, FormID, 17);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'Comparative Statement of the RFQ has been routed to  "
         + (ddsentBack.SelectedItem.Text + (" " + "for Enquiry.\');window.location.href=\'../../Dashboard.aspx\'"))), true);
                        }
                        else
                        {
                            this.lblerror.Visible = true;
                            this.lblerror.Text = insertrecord.Message.ToString();
                            return;
                        }
                    }
                }
                else
                {
                    //this.Label8.Visible = true;
                    this.lblerror.Text = "Please select Sent back";
                }
            }
        }
    }
    protected void linksignout_Click(object sender, System.EventArgs e)
    {
        MembershipUser currentuser = Membership.GetUser(Context.User.Identity.Name);
    if ((UserIsAuthentic == true)) {
        LoginBusinessObject LoginBO = new LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name));
        string UserSessionId = Request.Cookies["UserSessionId"].Value;
        Result rst2 = LoginBO.ValidateIsUserLoggedIn(Context.User.Identity.Name, UserSessionId, true);
    } // Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)
    currentuser.Comment = String.Empty;
    Membership.UpdateUser(currentuser);
    LogoutBusinessObject LogoutBO = new LogoutBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name));
    LogoutBO.UserID = Context.User.Identity.Name;
    LogoutBO.LogoutDate = DateTime.Now;
    Result rst = LogoutBO.UpdateUserLogDetailRecord();
    Session.Clear();
    Session.Abandon();
    Session.RemoveAll();
    Response.Cookies["UserSessionId"].Expires = DateTime.Now.AddMonths(-20);
    Response.Cookies["ERPSystem.ASPXAUTH"].Expires = DateTime.Now.AddMonths(-20);
    Response.Cookies[AntiXsrfTokenKey].Value = String.Empty;
    Response.Cookies[AntiXsrfTokenKey].Expires = DateTime.Now.AddMonths(-20);
    Response.Redirect("~/login.aspx");

    }
    protected void btnApproved_Click(object sender, System.EventArgs e)
    {
        if ((Request.QueryString["OperationMode"] == "Edit"))
        {
            if ((Page.IsValid == true))
            {
                PopulateBusinessObject(this.RFQBO);
                bool LastApproval = false;
                Result rst;
                rst = RFQBO.GetApprovalSequenceAftertheApproval(Convert.ToInt32(Hdnpropertyid.Value), (RFQBO.ApprovalSequence + 1));
                Result rst1 = RFQBO.GetApprovalSequenceAftertheApproval(Convert.ToInt32(Hdnpropertyid.Value), RFQBO.ApprovalSequence);
                if ((rst1.ResultSet.Tables[1].Rows.Count > 0))
                {
                    LastApproval = Convert.ToBoolean(rst1.ResultSet.Tables[1].Rows[0][1]);
                    // ' Set Last Approval into current user
                }
                if (((rst.ResultSet.Tables[1].Rows.Count == 0) && (((LastApproval) == false))))
                {
                    // ' Check condition for next level user
                    lblerror.Text = "Next level approval authority of RFQ is not defined in RFQ Workflow Setup, please contact Helpdesk to " +
                    "proceed further.";
                    btnApproved.Visible = true;
                   ///temp btnDisApproved.Visible = true;
                    //btnSentBack.Visible = true;
                    btnSubmit.Visible = false;
                    return;
                }
                string Employeename;
                bool Value = CheckApprovalHierarchy(txthdnApprovalSequence.Text);
                if ((Value != false))
                {
                    rst = this.RFQBO.UpdateApprovalRecord(User.Identity.Name, FormID, this.txtSendTo.Text, txtSendingReason.Text, RoutingReason, Convert.ToInt32(Hdnpropertyid.Value), RFQBO.ApprovalSequence, LastApproval, Activity_Type_ID);
                    if ((bool)rst.IsSuccessful)
                    {
                        rst = this.RFQBO.UpdateIsLastApproval(LastApproval);
                    }
                }

                Result rstNextLevelUser;
                // ' for Approval Users
                rstNextLevelUser = RFQBO.GetApprovalSequenceAftertheApproval(Convert.ToInt32(Hdnpropertyid.Value), (RFQBO.ApprovalSequence + 1));
                Result islastApproval;
                islastApproval = RFQBO.GetLastApproval(Convert.ToInt32(hdnRFQID.Value));
                if ((Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]) == true))
                {
                    rst = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 6, Convert.ToInt32(ViewState["CreatedByID"]), this.txtSendingReason.Text.Trim(), 28);
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rst2 = RFQBO.GetRFQCode(Convert.ToInt32(hdnRFQID.Value));
                        txtSendTo.Text = ViewState["CreatedByID"].ToString();
                        sendMail(rst2.ResultSet.Tables[0].Rows[0][0].ToString(), lblProperty.Text, "C", "Awarding", false, FormID, 23);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", ("alert(\'The RFQ ID: "
                            + (rst2.ResultSet.Tables[0].Rows[0][0].ToString() + (" has been sent to "
                            + (ViewState["username"] + (" "
                            + ("for Awarding" + ".\'); window.location.href=\'../../Dashboard.aspx\'")))))), true);
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = rst.Message.ToString();
                        return;
                    }
                }
                else
                {
                    Result rst3 = RFQBO.GetRFQCode(Convert.ToInt32(hdnRFQID.Value));
                    txtSendTo.Text = rstNextLevelUser.ResultSet.Tables[1].Rows[0][2].ToString();
                    sendMail(rst3.ResultSet.Tables[0].Rows[0][0].ToString(), lblProperty.Text, "C", Routing, false, FormID, 2);
                    IsthislastApproval.Checked = Convert.ToBoolean(islastApproval.ResultSet.Tables[0].Rows[0][0]);
                    if ((bool)rst.IsSuccessful)
                    {
                        Result rst2;
                         if (ddlApproved1By.Visible == true && ddlApproved2By.Visible == false)
                         {
                             rst2 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 2, Convert.ToInt32(rstNextLevelUser.ResultSet.Tables[1].Rows[0][2]), this.txtSendingReason.Text.Trim(), 2);
                         }
                         else if (ddlApproved2By.Visible == true && ddlApproved3By.Visible == false)
                         {
                             rst2 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 3, Convert.ToInt32(rstNextLevelUser.ResultSet.Tables[1].Rows[0][2]), this.txtSendingReason.Text.Trim(), 3);
                         }
                         else if (ddlApproved3By.Visible == true && ddlApproved4By.Visible == false)
                         {
                             rst2 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 4, Convert.ToInt32(rstNextLevelUser.ResultSet.Tables[1].Rows[0][2]), this.txtSendingReason.Text.Trim(), 4); 
                         }
                         else if (ddlApproved4By.Visible == true && ddlApproved5By.Visible == false)
                         {
                             rst2 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 5, Convert.ToInt32(rstNextLevelUser.ResultSet.Tables[1].Rows[0][2]), this.txtSendingReason.Text.Trim(), 5);
                         }
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The RFQ ID: " + rst3.ResultSet.Tables[0].Rows[0][0].ToString() + " has been saved successfully and sent to " + " (" + rstNextLevelUser.ResultSet.Tables[1].Rows[0][4].ToString() + ")" + " " + Routing + ".'); window.location.href='../../Dashboard.aspx'", true);
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = rst.Message.ToString();
                        return;
                    }
                }
            }
        }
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
        }
        else if ((txthdnApprovalSequence.Text == "Approval2"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1();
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
        }
        else if ((txthdnApprovalSequence.Text == "Approval4"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_1();
                return ReturnedValue;
            }
        }
        else if ((txthdnApprovalSequence.Text == "Approval5"))
        {
            if ((btnApproved.Text == txtApprovals.Text))
            {
                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_1();
                return ReturnedValue;
            }
        }
        return true;
    }

    private void PopulateBusinessObject(RFQBO RFQBO)
    {



        if ((Request.QueryString["OperationMode"] == "Edit"))
        {
            RFQBO.RFQ_ID = int.Parse(hdnRFQID.Value);
            RFQBO.ApprovalSequence = Convert.ToInt32(ApprovalSequence_1.Text);
            if ((txthdnApprovalSequence.Text == "Approval1"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsApproved1.SelectedValue = "1";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval2"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval2.SelectedValue = "1";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval3"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval3.SelectedValue = "1";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval4"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval4.SelectedValue = "1";
                }
            }

            if ((txthdnApprovalSequence.Text == "Approval5"))
            {
                if ((btnApproved.Text == txtApprovals.Text))
                {
                    ddlIsddlApproval5.SelectedValue = "1";
                }
            }
            if ((ddlIsApproved1.SelectedValue != ""))
            {
                if (ddlIsApproved1.Enabled == true)
                {
                    RFQBO.Approval1_By_ID = Convert.ToInt32(this.ddlApproved1By.SelectedValue);
                    RFQBO.Approval1_Date = GetMDYDate(this.txtApproved1Date.Text);

                    RFQBO.Is_Approval1 = (Convert.ToBoolean((ddlIsApproved1.SelectedValue == "1") ? 1 : 0));
                }
                else if (this.ddlIsApproved1.Enabled == false && ddlApproved1By.Enabled == false)
                {
                    RFQBO.Approval1_By_ID = Convert.ToInt32(this.ddlApproved1By.SelectedValue);
                    // RFQBO.Approval1_Date = string.Format(this.txtApproved1Date.Text);

                    RFQBO.Approval1_Date = GetMDYDate(txtApproved1Date.Text);

                    RFQBO.Is_Approval1 = (Convert.ToBoolean((this.ddlIsApproved1.SelectedValue == "1") ? 1 : 0));
                }
            }

            if ((ddlIsddlApproval2.SelectedValue != ""))
            {
                if ((ddlIsddlApproval2.Enabled == true))
                {
                    RFQBO.Approval2_By_ID = Convert.ToInt32(this.ddlApproved2By.SelectedValue);
                    RFQBO.Approval2_Date = GetMDYDate(this.txtApproved2Date.Text);
                    RFQBO.Is_Approval2 = (Convert.ToBoolean((ddlIsddlApproval2.SelectedValue == "1") ? 1 : 0));
                }
                else if (this.ddlIsddlApproval2.Enabled == false && ddlApproved2By.Enabled == false)
                {
                    RFQBO.Approval2_By_ID = Convert.ToInt32(this.ddlApproved2By.SelectedValue);
                    RFQBO.Approval2_Date = GetMDYDate(txtApproved2Date.Text);
                    RFQBO.Is_Approval2 = (Convert.ToBoolean((this.ddlIsddlApproval2.SelectedValue == "1") ? 1 : 0));
                }

            }

            if ((ddlIsddlApproval3.SelectedValue != ""))
            {
                if ((ddlIsddlApproval3.Enabled == true))
                {
                    RFQBO.Approval3_By_ID = Convert.ToInt32(this.ddlApproved3By.SelectedValue);
                    RFQBO.Approval3_Date = Convert.ToDateTime(this.txtApproved3Date.Text);

                    RFQBO.Is_Approval3 = (Convert.ToBoolean((this.ddlIsddlApproval3.SelectedValue == "1") ? 1 : 0));
                }
                else if (((this.ddlIsddlApproval3.Enabled == false)
                            && (ddlApproved3By.Enabled == false)))
                {
                    RFQBO.Approval3_By_ID = Convert.ToInt32(this.ddlApproved3By.SelectedValue);
                    RFQBO.Approval3_Date = GetMDYDate(txtApproved3Date.Text);
                    RFQBO.Is_Approval3 = (Convert.ToBoolean((this.ddlIsddlApproval3.SelectedValue == "1") ? 1 : 0));
                }

            }

            if ((ddlIsddlApproval4.SelectedValue != ""))
            {
                if ((ddlIsddlApproval4.Enabled == true))
                {
                    RFQBO.Approval4_By_ID = Convert.ToInt32(this.ddlApproved4By.SelectedValue);
                    RFQBO.Approval4_Date = Convert.ToDateTime(this.txtApproved4Date.Text);

                    RFQBO.Is_Approval4 = (Convert.ToBoolean((this.ddlIsddlApproval4.SelectedValue == "1") ? 1 : 0));
                }
                else if (((this.ddlIsddlApproval4.Enabled == false)
                            && (ddlApproved4By.Enabled == false)))
                {
                    RFQBO.Approval4_By_ID = Convert.ToInt32(this.ddlApproved4By.SelectedValue);
                    RFQBO.Approval4_Date = Convert.ToDateTime(txtApproved4Date.Text);
                    RFQBO.Is_Approval4 = (Convert.ToBoolean((this.ddlIsddlApproval4.SelectedValue == "1") ? 1 : 0));
                }

            }

            if ((ddlIsddlApproval5.SelectedValue != ""))
            {
                if ((ddlIsddlApproval5.Enabled == true))
                {
                    RFQBO.Approval5_By_ID = Convert.ToInt32(this.ddlApproved5By.SelectedValue);
                    RFQBO.Approval5_Date = Convert.ToDateTime(this.txtApproved5Date.Text);

                    RFQBO.Is_Approval5 = (Convert.ToBoolean((this.ddlIsddlApproval5.SelectedValue == "1") ? 1 : 0));
                }
                else if (((this.ddlIsddlApproval5.Enabled == false)
                            && (ddlApproved5By.Enabled == false)))
                {
                    RFQBO.Approval5_By_ID = Convert.ToInt32(this.ddlApproved5By.SelectedValue);
                    RFQBO.Approval5_Date = Convert.ToDateTime(txtApproved5Date.Text);
                    RFQBO.Is_Approval5 = (Convert.ToBoolean((this.ddlIsddlApproval5.SelectedValue == "1") ? 1 : 0));
                }
            }
        }
    }
    #endregion


  
}
