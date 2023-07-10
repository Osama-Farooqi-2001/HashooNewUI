using Financial_Integration.BAL;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;

public partial class FinancialIntegration_FxFinancePosting : System.Web.UI.Page
{
    #region "Declaration"
    int Formid = 405;
   
    private FinancialIntBAL objFIB;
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
    #endregion

    #region Procedures

    private void LoadStartUpData()
    {
        Result rst = objFIB.GetPostFxFinanceStartupData(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));

         if ((bool)rst.IsSuccessful == true)
         {
             txtCompany.Text = rst.ResultSet.Tables[0].Rows[0][1].ToString();
             txtCompanyid.Text = rst.ResultSet.Tables[0].Rows[0][0].ToString();

             ddlproperty.DataSource = rst.ResultSet.Tables[2];
             ddlproperty.DataValueField = "Branch_ID";
             ddlproperty.DataTextField = "Branch_Name";
             ddlproperty.DataBind();
             ddlproperty.Items.Insert(0, new ListItem("--- Select ---", "-1"));
             ddlproperty.SelectedValue = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
             
             PropertyId.Text = rst.ResultSet.Tables[1].Rows[0]["Branch_ID"].ToString();
             
             int isMonthlyPosted =Convert.ToInt32(rst.ResultSet.Tables[3].Rows[0]["Month_Closed"]);

             if (isMonthlyPosted == 0)
             {
                 btnPostFxFinance.Visible=false;
                 //btnUnPostFXFinance.Visible = true;
                 //lblError.Text = "Month is not closed yet! You cannot proceed.";
             }
         }
         else
         {
             lblError.Text = rst.Message.ToString();

         }
    }
    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objFIB = new FinancialIntBAL();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];


                            if (UserRights != null)
                            {
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanEdit") == false)
                                {
                                    //btnSubmit.Visible = false;
                                }
                                if (UtilityMethods.IsRightAllowed(UserRights, Formid, "CanView") == false)
                                {
                                    Response.Redirect("../default.aspx", true);
                                }
                            }
                            else
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                    }
                }
                LoadStartUpData();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnPostFxFinance_Click(object sender, EventArgs e)
    {
       Result rst= objFIB.PostFxFinanceDATA(Convert.ToInt32(PropertyId.Text), User.Identity.Name);
       string ErrorOccured = rst.ResultSet.Tables[0].Rows[0]["ErrorOccured"].ToString();
       if (ErrorOccured != "0")
       {
           string suppliers = rst.ResultSet.Tables[0].Rows[0]["Suppliers"].ToString();
           Response.Write("<Script Language=JavaScript>alert('Following supplier/s do not have COA code! You cannot proceed.\\n" + suppliers + "')</Script>");
       }
       else
       {
           Response.Write("<Script Language=JavaScript>alert('Financial service has been started to post data onto FX finance!')</Script>");
           Response.Write("<Script Language=JavaScript>parent.location.href='../FinancialIntegration/FxFinancePosting.aspx'</Script>");
       }
    }

    //protected void btnUnPostFXFinance_Click(object sender, EventArgs e)
    //{
    //    Result rst = objFIB.UnPostFxFinanceDATA(Convert.ToInt32(PropertyId.Text));
    //    Response.Write("<Script Language=JavaScript>alert('Data has been un-posted.')</Script>");
    //    Response.Write("<Script Language=JavaScript>parent.location.href='../FinancialIntegration/FxFinancePosting.aspx'</Script>");
    //}
    #endregion    

}
