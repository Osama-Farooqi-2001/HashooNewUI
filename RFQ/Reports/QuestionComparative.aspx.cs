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

public partial class RFQ_Reports_QuestionComparative : System.Web.UI.Page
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
    
    private RFQBO RFQBO;
    private SystemActivityBusinessObject saBO;
    int FormID = 352;
    string AntiXsrfTokenKey = "__AntiXsrfToken";
    string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    bool UserIsAuthentic = true;
    #endregion
    #region Procedure
    public void ShowCompatritiveStatment()
    {
        string Item_html = string.Empty;
        string Supplier_html = string.Empty;
        string Supplier_Item_html = string.Empty;
        int grandtotal1 = 0;
        string grandtotal = string.Empty;
        Result rst;
        rst = RFQBO.GetComparitiveQuestionStatment(int.Parse(hdnRFQID.Value));
        if ((bool)rst.IsSuccessful)
        {


           
        }
        


       
          
    }
    public void ShowCompatritiveStatmentCommercial()
    {


        string Item_htmlTec = string.Empty;
        string Item_htmlCom = string.Empty;

        string Supplier_html_Tec = string.Empty;
              string Supplier_html_Com = string.Empty;
        string Supplier_Item_html = string.Empty;
        int grandtotal1 = 0;
        string grandtotal = string.Empty;
        Result rst;
        rst = RFQBO.GetComparitiveQuestionStatment(int.Parse(hdnRFQID.Value));

        if ((bool)rst.IsSuccessful)
        {
            lbrfqid.Text = rst.ResultSet.Tables[4].Rows[0][5].ToString();
            lbrfqid.Text = rst.ResultSet.Tables[4].Rows[0][1].ToString();
            lbrfqtitle.Text = rst.ResultSet.Tables[4].Rows[0][3].ToString();
            lbproject.Text = rst.ResultSet.Tables[4].Rows[0][2].ToString();
            lblclosingdate.Text = Convert.ToDateTime(rst.ResultSet.Tables[4].Rows[0][4]).ToString("dd/MM/yyyy hh:mm tt");


           

            if (rst.ResultSet.Tables[3].Rows[0][1].ToString() == "True")
            {
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    Item_htmlTec += "<table id='customers' runat='server' class='ah-content-items' >" +
                                       "<thead><tr>" +


                                           "<th>Question</th>" +
                                       "</tr></thead>";
                    for (int i = 0; i < rst.ResultSet.Tables[0].Rows.Count; i++)
                    {
                        Item_htmlTec += "<tr>" +

                                                "<td>" + rst.ResultSet.Tables[0].Rows[i]["Question"].ToString() + "</td> " +

                                          "</tr> ";




                    }
                    Item_htmlTec += "</table>";

                    ah_main_content.InnerHtml = Item_htmlTec;


                    for (int i = 0; i < rst.ResultSet.Tables[2].Rows.Count; i++)
                    {
                        Supplier_html_Tec += "<table id='Supplier' class='ah-content-items' >" +
                                       "<thead>" +
                                       "<tr><th colspan=3>" + rst.ResultSet.Tables[2].Rows[i]["Supplier_Name"].ToString() + " </th></tr>" +
                                       "<tr>" +
                                       "<th>Response</th>" +

                                       "</tr>" +
                                       "</thead>";

                        //color.Replace('"', ' ').Trim();

                        //Supplier_html += "<table id='Supplier' class='ah-content-items'><thead><tr>" +
                        //               "<th>Response</th>" +
                        //               "<th>Bid</th>" +
                        //               "</tr></thead>";
                        for (int j = 0; j < rst.ResultSet.Tables[0].Rows.Count; j++)
                        {
                            if ((rst.ResultSet.Tables[0].Rows[j][i + 2]).ToString() != "")
                            {


                                Supplier_html_Tec += "<tr >" +


                                              "<td>" + rst.ResultSet.Tables[0].Rows[j][i + 2].ToString() + "</td> " +

                                                "</tr>";




                            }
                            else
                            {
                                Supplier_html_Tec += "<tr>" +

                                                   "<td>" + "" + "</td>" +

                                                   "</tr>";



                            }


                        }
                        // grandtotal1 = Convert.ToInt32(grandtotal);


                        Supplier_html_Tec += "</table>";


                    }
                    ah_main_content.InnerHtml += Supplier_html_Tec;
                }
            }
            if (rst.ResultSet.Tables[3].Rows[0][0].ToString() == "True")
            {
                if (rst.ResultSet.Tables[1].Rows.Count > 0)
                {

                    Item_htmlCom += "<table id='customers' runat='server' class='CommercialenvdivChild' >" +
                                                "<thead><tr>" +


                                                    "<th>Question</th>" +
                                                "</tr></thead>";
                    for (int m = 0; m < rst.ResultSet.Tables[1].Rows.Count; m++)
                    {
                        Item_htmlCom += "<tr>" +

                                                "<td>" + rst.ResultSet.Tables[1].Rows[m]["Question"].ToString() + "</td> " +

                                          "</tr> ";




                    }
                    Item_htmlCom += "</table>";

                    Commercialenvdiv.InnerHtml = Item_htmlCom;


                    for (int i = 0; i < rst.ResultSet.Tables[2].Rows.Count; i++)
                    {
                        Supplier_html_Com += "<table id='Supplier' class='CommercialenvdivChild' >" +
                                       "<thead>" +
                                       "<tr><th colspan=3>" + rst.ResultSet.Tables[2].Rows[i]["Supplier_Name"].ToString() + " </th></tr>" +
                                       "<tr>" +
                                       "<th>Response</th>" +

                                       "</tr>" +
                                       "</thead>";

                        //color.Replace('"', ' ').Trim();

                        //Supplier_html += "<table id='Supplier' class='ah-content-items'><thead><tr>" +
                        //               "<th>Response</th>" +
                        //               "<th>Bid</th>" +
                        //               "</tr></thead>";
                        for (int j = 0; j < rst.ResultSet.Tables[1].Rows.Count; j++)
                        {
                            if ((rst.ResultSet.Tables[1].Rows[j][i + 2]).ToString() != "")
                            {


                                Supplier_html_Com += "<tr >" +


                                              "<td>" + rst.ResultSet.Tables[1].Rows[j][i + 2].ToString() + "</td> " +

                                                "</tr>";




                            }
                            else
                            {
                                Supplier_html_Com += "<tr>" +

                                                   "<td>" + "NULL" + "</td>" +

                                                   "</tr>";



                            }


                        }
                        // grandtotal1 = Convert.ToInt32(grandtotal);


                        Supplier_html_Com += "</table>";


                    }
                    Commercialenvdiv.InnerHtml += Supplier_html_Com;

                }


            }
        }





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
                        hdnRFQID.Value = Session["RFQ_ID"].ToString().Trim();
                        
                            ShowCompatritiveStatmentCommercial();
                      
                       
                    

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
    protected void linksignout_Click(object sender, System.EventArgs e)
    {
        MembershipUser currentuser = Membership.GetUser(Context.User.Identity.Name);
        if ((UserIsAuthentic == true))
        {
            LoginBusinessObject LoginBO = new LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name));
            string UserSessionId = Request.Cookies["UserSessionId"].Value;
            Result rst2 = LoginBO.ValidateIsUserLoggedIn(Context.User.Identity.Name, UserSessionId, true);
        }

        // Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)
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
        //if (Request.Cookies["ASP.NET_SessionId"]) {

        //    Response.Cookies["ASP.NET_SessionId"].Value = String.Empty;
        //    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
        //}

        Response.Redirect("~/login.aspx");

    }
    protected void linkview_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
    }












    #endregion
 
}