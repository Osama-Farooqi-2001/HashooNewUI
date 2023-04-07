using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using System.Web.Script.Services;
using System.Web.Services;
using System.Globalization;
using Procurement.ProcurementBOL;
using System.Web.UI.HtmlControls;
using System.Configuration;

public partial class Dashboard : System.Web.UI.Page
{
    #region "Declaration"

    private LoginBusinessObject LoginBO;
    Result rst;
    private CatalogViewBO CVBO;
    private AdministrativeMaterialRequestBusinessObject AMRBO;
    private DashboardBO DBBO;
    private RHReportBO RRBO;

    #endregion

    #region "Procedures"

    public void logintejari(string strUserName)
    {

        if ((Membership.FindUsersByName(strUserName).Count > 0))
        {
            UserProfileInfo.Reset();
            HttpContext.Current.Session["UserRights"] = null;
            HttpContext.Current.Session["InvoicingUserRights"] = null;
            HttpContext.Current.Session["PMSUserRights"] = null;
            HttpContext.Current.Session["InventoryUserRights"] = null;
            HttpContext.Current.Session["EFinancialUserRights"] = null;
            HttpContext.Current.Session["HomeUserRights"] = null;
            HttpContext.Current.Session["HRUserRights"] = null;

            string PCIP = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            string PublicIP = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            LoginBusinessObject LoginBO = new LoginBusinessObject(UtilityMethods.GetConnectionStringByUserID(strUserName));
            LoginBO.UserID = strUserName;
            LoginBO.IPAddress = (PCIP == null ? "127.0.0.1" : PCIP);
            LoginBO.LogInDate = DateTime.Now;
            Result rst = LoginBO.InsertUserLogDetailRecord();
            if (!(bool)rst.IsSuccessful)
            {
            }

            //Allow Successfull login
            FormsAuthentication.SetAuthCookie(strUserName, false);
            Response.Redirect("dashboard.aspx", true);
        }
        else
        {
            Response.Redirect("login.aspx");
        }
    }

    public DataTable LoadSignatories(DataTable dt)
    {
        DataTable dt1 = dt.Clone();

        foreach (DataRow dr in dt.Rows)
        {
            //'Financial Approval Rigths Check
            if (UtilityMethods.IsRightAllowed((DataTable)Session["SecurityUserRights"], 102, "CanApprove1") + dr["Reason_ID"].ToString() == "3" + (string.IsNullOrEmpty(dr["Approved1_By_ID"].ToString())) || dr["Approved1_By_ID"].ToString() == string.Empty)
            {
                //'dr("Amount") = Financial Limit | dr("Total_Price") = PR Amount
                if (Convert.ToDecimal(dr["Amount"]) >= Convert.ToDecimal(dr["Total_Price"]))
                {
                    hypApprovePR.Text = "Pending PR";
                }
                //'Non-Budget Approval Rigths Check
            }

            else
            {
                hypApprovePR.Text = "Pending PR";
            }
        }
        return dt1;
    }

    private void PendingAction()
    {
        //Pending Action show pending/resolved PO status and Invoice status
        Result rst5 = this.DBBO.Get_AMR_List_PENDING_COUNT(User.Identity.Name, Convert.ToInt32(AppUtility.SelectedCompanyID));

        if (rst5.ResultSet.Tables[1] != null)
        {
            if (rst5.ResultSet.Tables[1].Rows.Count > 0)
            {
                this.gvTransactionsList.DataSource = rst5.ResultSet.Tables[1];
                this.gvTransactionsList.DataBind();
            }
            else
            {
                this.gvTransactionsList.DataSource = null;
                this.gvTransactionsList.DataBind();
            }
        }
        else
        {
            this.gvTransactionsList.DataSource = null;
            this.gvTransactionsList.DataBind();
        }
    }

    private void StartupData()
    {
        //Show employee detail of logged in user functionallity on Dashboard
        var _EmployeeID = User.Identity.Name;
        Result rst1 = this.DBBO.DashboardStartupData(_EmployeeID);
        this.lblEmployeeID.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Employee_ID"].ToString() : string.Empty;
        this.lblEmail.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Email"].ToString() : string.Empty;
        this.lblContactNo.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Contact_No"].ToString() : string.Empty;
        this.lblCRC.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Designation"].ToString() : string.Empty;
        this.lblBranch.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(rst1.ResultSet.Tables[0].Rows[0]["Branch_Name"].ToString().ToLower()) : string.Empty;
        this.lblSupervisor.Text = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Supervisor_Name"].ToString() : string.Empty;
        string level = rst1.ResultSet.Tables[0].Rows.Count > 0 ? rst1.ResultSet.Tables[0].Rows[0]["Group_Level"].ToString() : string.Empty;
        if (level != string.Empty && level.Equals("Level1"))
        {
            hypApprovePR.Text = "Pending PR";
        }
        else
        {
            hypApprovePR.Text = "Pending PR";
        }
        //Available budget assigned for user's CRC
        this.ddlGetBudgetHead.DataSource = rst1.ResultSet.Tables[1];
        this.ddlGetBudgetHead.DataValueField = "Expense_Budget_ID";
        this.ddlGetBudgetHead.DataTextField = "Budget_Head";
        this.ddlGetBudgetHead.DataBind();
        this.ddlGetBudgetHead.Items.Insert(0, new ListItem("-- Select --", "0"));

        this.PendingPRPO();

        HttpContext.Current.Session["Transactions"] = rst1.ResultSet.Tables[2];

    }

    #endregion

    #region "Events"

    protected void Page_Init(object sender, System.EventArgs e)
    {
        try
        {
            if (Request.QueryString["p"] != null & !User.Identity.IsAuthenticated)
            {
                string username = AppUtility.Decrypt(Request.QueryString["p"]).ToString().Trim();
                //logintejari(username);
            }
            else if (Request.QueryString["p"] == null & !User.Identity.IsAuthenticated)
            {
                Response.Redirect("Login.aspx");
            }
        }
        catch (Exception ex)
        {
            //Response.Redirect("Login.aspx");
        }
    }
    protected void Page_Load(object sender, System.EventArgs e)
    {
        LoginBO = new LoginBusinessObject();
        CVBO = new CatalogViewBO();
        DBBO = new DashboardBO();
        RRBO = new RHReportBO();
        AMRBO = new AdministrativeMaterialRequestBusinessObject();
        if (!Page.IsPostBack)
        {
            Session["UserName"] = User.Identity.Name;
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = default(Result);
            bool blnLogin = false;

            ProfileCommon objProfile = default(ProfileCommon);
            objProfile = Profile.GetProfile(Context.User.Identity.Name);
            rst = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name);
            if (Convert.ToString(objProfile.Member.User_Type) == "S")
            {
                Response.Redirect("~/DashboardSupplier.aspx");
            }

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[1].Rows.Count > 0)
                {
                    if (rst.ResultSet.Tables[0].Rows[0]["Role_ID"].ToString() == ConfigurationManager.AppSettings["PRInitiator"])
                    {
                        ddlCreatePO.Visible = false;
                        ddlPendingPO.Visible = false;
                        ddlPOStatus.Visible = false;
                        //Section7.Visible = false;
                        Section8.Visible = false;
                        //btnMyPendingPOS.Visible = false;
                        //mypendingPos.Visible = false;
                        btnPOApproved.Visible = false;
                        PoApproval.Visible = false;
                    }
                    if (rst.ResultSet.Tables[0].Rows[0]["Role_ID"].ToString() == ConfigurationManager.AppSettings["POInitiator"])
                    {
                        ddlCreatePO.Visible = true;
                        ddlPendingPO.Visible = true;
                        ddlPOStatus.Visible = true;
                        //Section7.Visible = true;
                        Section8.Visible = true;
                        //btnMyPendingPOS.Visible = true;
                        //mypendingPos.Visible = true;
                        btnPOApproved.Visible = true;
                        PoApproval.Visible = true;
                    }
                    Session["SecurityUserRights"] = rst.ResultSet.Tables[0];
                    blnLogin = true;
                }
                else
                {
                    blnLogin = false;
                }
                this.StartupData();
            }
            if (blnLogin == false)
            {
                Response.Write("<Script Language=JavaScript>alert('Access restricted or your session has expired!')</Script>");
                return;
            }
        }
    }
    protected void ddlGetBudgetHead_SelectedIndexChanged(object sender, EventArgs e)
    {
        //User will select a Budget Head (that is assigned for user's CRC) 
        //from dropdown list then Budget CRC and Available budget amount of 
        //that particular Budget Head will appear
        if (Convert.ToInt16(ddlGetBudgetHead.SelectedValue) != 0)
        {
            Result rst = this.DBBO.GetAvailableBudget(Convert.ToInt64(ddlGetBudgetHead.SelectedValue.ToString()));
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.lblDepartment.Text = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                this.lblDepartment.Visible = true;
                this.lblProperty.Text = rst.ResultSet.Tables[0].Rows[0][2].ToString();
                this.lblProperty.Visible = true;
                this.lblBudgetAmount.Text = string.Format("{0:n0}", rst.ResultSet.Tables[0].Rows[0][0]);
                this.lblBudgetAmount.Visible = true;
            }
        }
        else
        {
            this.lblDepartment.Text = string.Empty;
            this.lblDepartment.Visible = false;
            this.lblBudgetAmount.Text = string.Empty;
            this.lblBudgetAmount.Visible = false;
        }
    }
    protected void gvTransactionsList_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            HyperLink hlnk = default(HyperLink);
            hlnk = (HyperLink)e.Row.FindControl("hlnkURL");


            var url = (DataRowView)e.Row.DataItem;
            hlnk.NavigateUrl = url["URL"].ToString();


            HyperLink Count = default(HyperLink);
            Count = (HyperLink)e.Row.FindControl("hlnkTrans");

            HyperLink hlnkCompletedOnPreparedByTrans = default(HyperLink);
            hlnkCompletedOnPreparedByTrans = (HyperLink)e.Row.FindControl("hlnkCompletedOnPreparedByTrans");

            HyperLink hlnkNextLevelActionTrans = default(HyperLink);
            hlnkNextLevelActionTrans = (HyperLink)e.Row.FindControl("hlnkNextLevelActionTrans");


            if (hlnk.Text == "Purchase Request")
            {
                Count.NavigateUrl = "~/Procurement/Transaction/AdministrativeMaterialRequestList.aspx";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Procurement/Transaction/AdministrativeMaterialRequestList.aspx?Status=NextLevelAction";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Procurement/Transaction/AdministrativeMaterialRequestList.aspx?Status=Completed";
            }


            if (Session["UserType"] == "S")
            {
                if (hlnk.Text == "Purchase Order")
                {
                    Count.NavigateUrl = "~/Procurement/Transaction/PurchaseOrderList.aspx?Status=VendorPending";
                    hlnkNextLevelActionTrans.Visible = false;
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Procurement/Transaction/PurchaseOrderList.aspx?Status=VendorResolved";
                }
            }
            else
            {
                if (hlnk.Text == "Purchase Order")
                {
                    Count.NavigateUrl = "~/Procurement/Transaction/PurchaseOrderList.aspx";
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Procurement/Transaction/PurchaseOrderList.aspx?Status=NextLevelAction";
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Procurement/Transaction/PurchaseOrderList.aspx?Status=Completed";
                }
            }

            if (hlnk.Text == "Receipt Note")
            {
                Count.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/ReceiptList.aspx?Status=NextLevelAction";
            }

            if (hlnk.Text == "Issue Note")
            {
                Count.NavigateUrl = "~/Inventory/Transactions/IssueList.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/IssueList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/IssueList.aspx?Status=NextLevelAction";
            }

            if (hlnk.Text == "Issue Request")
            {
                Count.NavigateUrl = "~/Inventory/Transactions/mrrlist.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/mrrlist.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/mrrlist.aspx?Status=NextLevelAction";
            }

            if (hlnk.Text == "Gate Pass")
            {
                Count.NavigateUrl = "~/Inventory/Transactions/GatePassList.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/GatePassList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/GatePassList.aspx?Status=NextLevelAction";
            }
            if (hlnk.Text == "Cash Memorandum Invoice")
            {
                Count.Visible = false;
                Count.NavigateUrl = "#";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Invoicing/Transaction/CashMemorandumInvoiceList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "#";
                hlnkNextLevelActionTrans.Visible = false;
            }

            if (Session["UserType"] == "S")
            {
                //if (hlnk.Text == "Sales Tax Invoice")
                if (hlnk.Text == "Payment Advice")
                {
                    Count.Visible = false;
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=VendorNextLevelAction";
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=VendorNextResolved";

                }
            }
            else
            {
                //if (hlnk.Text == "Invoice")
                if (hlnk.Text == "Payment Advice")
                {
                    Count.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx";
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=Completed";
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Invoicing/Transaction/SalesTaxInvoicelist.aspx?Status=NextLevelAction";
                }

            }

            if (hlnk.Text == "Article Opening")
            {
                Count.NavigateUrl = "~/Inventory/Transactions/ArticleOpeningList.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Inventory/Transactions/ArticleOpeningList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Inventory/Transactions/ArticleOpeningList.aspx?Status=NextLevelAction";
            }

            if (hlnk.Text == "Supplier Request")
            {
                Count.NavigateUrl = "~/Supplier/Transaction/SupplierRequestList.aspx";
                hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Supplier/Transaction/SupplierRequestList.aspx?Status=Completed";
                hlnkNextLevelActionTrans.NavigateUrl = "~/Supplier/Transaction/SupplierRequestList.aspx?Status=NextLevelAction";
            }

            if (Session["UserType"] == "S")
            {                
                if (hlnk.Text == "Master Catalogue")
                {
                    hlnkNextLevelActionTrans.Visible = false;
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Procurement/Transaction/MasterCatalogueList.aspx?Status=VendorPending";
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Procurement/Transaction/MasterCatalogueList.aspx?Status=VendorResolved";
                }
            }
            else
            {
                if (hlnk.Text == "Master Catalogue")
                {
                    Count.NavigateUrl = "~/Procurement/Transaction/MasterCatalogueList.aspx";
                    hlnkNextLevelActionTrans.NavigateUrl = "~/Procurement/Transaction/MasterCatalogueList.aspx?Status=NextLevelAction";
                    hlnkCompletedOnPreparedByTrans.NavigateUrl = "~/Procurement/Transaction/MasterCatalogueList.aspx?Status=Completed";
                }
            }

            var FormID = Convert.ToInt16(DataBinder.Eval(e.Row.DataItem, "Form_ID").ToString());

            if (UtilityMethods.IsRightAllowed((DataTable)Session["SecurityUserRights"], FormID, "CanView") == false)
            {
                e.Row.Visible = false;
            }

        }
    }
    protected void BtnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            if (this.txtSearchGlobally.Text.Trim() != string.Empty)
            {
                var arr = this.txtSearchGlobally.Text.Split('|');
                var prefix = arr[0].Substring(3, 2);
                Result rst = DBBO.Get_Searched_Transaction(arr[0].Trim(), prefix, this.User.Identity.Name);
                if (prefix == "GP")
                {
                    if (rst.ResultSet.Tables[0] != null && rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        string sentTo = string.Empty;
                        if (rst.ResultSet.Tables[1] != null && rst.ResultSet.Tables[1].Rows.Count > 0)
                        {
                            sentTo = rst.ResultSet.Tables[1].Rows[0][0].ToString();
                        }
                        Response.Redirect("Inventory/Transactions/GatePass.aspx?OperationMode=Edit&SentTo=" + sentTo + "&GPID=" + rst.ResultSet.Tables[0].Rows[0][0].ToString());
                    }
                    else
                    {
                        Alert.Show("Kindly type a valid PR in search box");
                    }
                }
                else if (prefix == "PR" || prefix == "CR")
                {
                    if (rst.ResultSet.Tables[0] != null && rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        Response.Redirect("Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" + rst.ResultSet.Tables[0].Rows[0][0].ToString() + "&SenTTo=" + rst.ResultSet.Tables[1].Rows[0][0].ToString());
                    }
                    else
                    {
                        Alert.Show("Kindly type a valid PR in search box");
                    }
                }
                else if (prefix == "PO")
                {
                    if (rst.ResultSet.Tables[0] != null && rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        Response.Redirect("Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" + rst.ResultSet.Tables[0].Rows[0][0].ToString() + "&SenTTo=" + rst.ResultSet.Tables[1].Rows[0][0].ToString());
                    }
                    else
                    {
                        Alert.Show("Kindly type a valid PO in search box");
                    }
                }
                else
                {
                    Alert.Show("PR enter valid PR ID / PO ID / Item");
                }
            }
            else
            {
                Alert.Show("PR enter valid PR ID / PO ID / Item");
            }
        }
        catch (Exception)
        {
            Alert.Show("PR enter valid PR ID / PO ID / Item");
        }
    }
    protected void btnPendingAction_Click(object sender, EventArgs e)
    {
        this.Section1.Visible = true;

        this.PendingAction();

        this.Section1.Style["display"] = "block";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
    }
    protected void btnLastPending_Click(object sender, EventArgs e)
    {
        PendingPRPO();
    }

    private void PendingPRPO()
    {
        this.Section2.Visible = true;

        //My Last 10 Pending PR(s)
        Result rst3 = this.DBBO.Get_AMR_PENDING_List(0, 7, "Pending Your Action", User.Identity.Name);
        if (rst3.ResultSet.Tables[0] != null)
        {
            if (rst3.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.gvMyBucketPendingTransactionsList.DataSource = rst3.ResultSet.Tables[0];
                this.gvMyBucketPendingTransactionsList.DataBind();
            }
            else
            {
                this.gvMyBucketPendingTransactionsList.DataSource = null;
                this.gvMyBucketPendingTransactionsList.DataBind();
            }
        }
        else
        {
            this.gvMyBucketPendingTransactionsList.DataSource = null;
            this.gvMyBucketPendingTransactionsList.DataBind();
        }

        Result rst4 = this.DBBO.Get_PO_List_MY_PENDING_PO(User.Identity.Name);

        if ((bool)rst4.IsSuccessful)
        {
            if (rst4.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.MyPendtingPO.DataSource = rst4.ResultSet.Tables[0];
                this.MyPendtingPO.DataBind();
            }
            else
            {
                this.MyPendtingPO.DataSource = null;
                this.MyPendtingPO.DataBind();
            }
        }

        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "block";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
    }
    protected void btnMyLastPending_Click(object sender, EventArgs e)
    {
        this.Section4.Visible = true;
        //My Last 10 Generated PR(s)
        Result rst2 = this.DBBO.Get_AMR_GENERATED_List(0, 7, "Pending Next Level Action", User.Identity.Name);
        if (rst2.ResultSet.Tables[0] != null)
        {
            if (rst2.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.gvMyGeneratedTransactionsList.DataSource = rst2.ResultSet.Tables[0];
                this.gvMyGeneratedTransactionsList.DataBind();
            }
            else
            {
                this.gvMyGeneratedTransactionsList.DataSource = null;
                this.gvMyGeneratedTransactionsList.DataBind();
            }
        }
        else
        {
            this.gvMyGeneratedTransactionsList.DataSource = null;
            this.gvMyGeneratedTransactionsList.DataBind();
        }



        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "block";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        //this.Section7.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
    }
    protected void btnLastApproved_Click(object sender, EventArgs e)
    {
        this.Section3.Visible = true;
        //PRs that signed in user has recently approved/disapproved
        Result rst4 = this.DBBO.Get_AMR_List_MY_APPROVAL_DISAPPROVAL(User.Identity.Name);
        if (rst4.ResultSet.Tables[0] != null)
        {
            if (rst4.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.gvMyApprovedandDisapprovedList.DataSource = rst4.ResultSet.Tables[0];
                this.gvMyApprovedandDisapprovedList.DataBind();
            }
            else
            {
                this.gvMyApprovedandDisapprovedList.DataSource = null;
                this.gvMyApprovedandDisapprovedList.DataBind();
            }
        }
        else
        {
            this.gvMyApprovedandDisapprovedList.DataSource = null;
            this.gvMyApprovedandDisapprovedList.DataBind();
        }
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "block";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        //this.Section7.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
    }
    protected void btnShowAvailableBudget_Click(object sender, EventArgs e)
    {
        this.Section5.Visible = true;
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "block";
        this.Section6.Style["display"] = "none";
        //this.Section7.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
    }
    protected void btnEmployeeHierarchy_Click(object sender, EventArgs e)
    {
        this.Section6.Visible = true;
        Result rst = RRBO.GetRHReport(Convert.ToInt32(AppUtility.GetEmployeeID));
        if ((bool)rst.IsSuccessful)
        {
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();
        }
        else
        {
            this.gvList.DataSource = null;
            this.gvList.DataBind();
        }
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section6.Style["display"] = "block";
        this.Section10.Style["display"] = "none";
    }

    protected void btnPOApproved_Click(object sender, EventArgs e)
    {
        Section8.Visible = true;

        Result rst4 = this.DBBO.Get_AMR_List_MY_PO_APPROVAL_DISAPPROVAL(User.Identity.Name);
        if (rst4.ResultSet.Tables[0] != null)
        {
            if (rst4.ResultSet.Tables[0].Rows.Count > 0)
            {
                this.gvPoApprovalDisapprovalHistory.DataSource = rst4.ResultSet.Tables[0];
                this.gvPoApprovalDisapprovalHistory.DataBind();
            }
            else
            {
                this.gvPoApprovalDisapprovalHistory.DataSource = null;
                this.gvPoApprovalDisapprovalHistory.DataBind();
            }
        }
        else
        {
            this.gvPoApprovalDisapprovalHistory.DataSource = null;
            this.gvPoApprovalDisapprovalHistory.DataBind();
        }
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        //this.Section7.Style["display"] = "none";
        this.Section8.Style["display"] = "block";
        this.Section10.Style["display"] = "none";
    }
    protected void btnReceipt_Click(object sender, EventArgs e)
    {
        this.Section9.Visible = true;
        Result rst4 = this.DBBO.Get_PO_List_MY_RECEIPT(User.Identity.Name);

        if ((bool)rst4.IsSuccessful)
        {
            this.gv_Receipt.DataSource = rst4.ResultSet.Tables[0];
            this.gv_Receipt.DataBind();
        }
        else
        {
            this.gv_Receipt.DataSource = null;
            this.gv_Receipt.DataBind();
        }
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        this.Section9.Style["display"] = "block";
        //this.Section7.Style["display"] = "none";
        this.Section10.Style["display"] = "none";
    }
    protected void btnIssue_Click(object sender, EventArgs e)
    {
        this.Section10.Visible = true;
        Result rst4 = this.DBBO.Get_List_MY_ISSUE(User.Identity.Name);

        if ((bool)rst4.IsSuccessful)
        {
            this.gv_Issue.DataSource = rst4.ResultSet.Tables[0];
            this.gv_Issue.DataBind();
        }
        else
        {
            this.gv_Issue.DataSource = null;
            this.gv_Issue.DataBind();
        }
        this.Section1.Style["display"] = "none";
        this.Section2.Style["display"] = "none";
        this.Section3.Style["display"] = "none";
        this.Section4.Style["display"] = "none";
        this.Section5.Style["display"] = "none";
        this.Section6.Style["display"] = "none";
        this.Section8.Style["display"] = "none";
        //this.Section7.Style["display"] = "none";
        this.Section9.Style["display"] = "none";
        this.Section10.Style["display"] = "block";
    }
    #endregion

    #region WebMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetTransactionByItemName(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Transactions"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Transaction_ID like  '%" + prefixText + "%' ";
            dv.Sort = "Transaction_ID Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString(), dvr["Transaction_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }


    //public static DataTable getItems(int categoryID)
    //{
    //    DataTable dt = new DataTable();
    //    CatalogViewBO CVBO = new CatalogViewBO();
    //    Result rst = CVBO.CatalogViewGETITEMS(categoryID);
    //    return rst.ResultSet.Tables[0];
    //}

    //[WebMethod()]
    //[ScriptMethod(UseHttpGet = true, ResponseFormat = ResponseFormat.Json)]
    //public static List<items> elist(int catId)
    //{
    //    List<items> data = getItems(catId).AsEnumerable()
    //        .Select(row => new items
    //        {
    //            Name = row.Field<string>("Name"),
    //            Description = row.Field<string>("Description"),
    //            ItemPic_url = row.Field<string>("ItemPic_url"),
    //            Unit_Price = "ID: " + row.Field<string>("Item_ID") + " / " + "PKR: " + String.Format(System.Globalization.CultureInfo.GetCultureInfo("de-DE"), "{0:0#}", row.Field<string>("Unit_Price"))
    //        }).ToList();
    //    return data;
    //}
    #endregion

}
public class items
{
    public string Name
    {
        get { return m_Name; }
        set { m_Name = value; }
    }
    private string m_Name;
    public string Description
    {
        get { return m_Description; }
        set { m_Description = value; }
    }
    private string m_Description;
    public string Unit_Price
    {
        get { return m_Unit_Price; }
        set { m_Unit_Price = value; }
    }
    private string m_Unit_Price;
    public string ItemPic_url
    {
        get { return m_ItemPic_url; }
        set { m_ItemPic_url = value; }
    }
    private string m_ItemPic_url;
}