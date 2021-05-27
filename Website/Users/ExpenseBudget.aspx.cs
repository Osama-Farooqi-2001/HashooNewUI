using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.Web.Services;
using Procurement_Lib.BLL;
using Inventory.InventoryBOL;   
public partial class ExpenseBudget : System.Web.UI.Page
{
    #region Declaration
        int SOFFormID = 198;
        private ExpenseBudgetBLL EBBO;
        string _TransactionID;

        private clsSetup _cls;    
    #endregion

    #region Procedure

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
        private void SetControlsEnableStatus(bool status)
        {
            txtTransactionID.ReadOnly = true;
            imgBudgetDate.Visible = status;
            txtBudgetDate.Enabled = status;
            ddlDepartmentID.Enabled = status;
            ddlBranchID.Enabled = status;
            txtProjectID.Enabled = status;
            txtStartDate.Enabled = status;
            imgStartDate.Visible = status;
            txtEndDate.Enabled = status;
            imgEndDate.Visible = status;
            txtDescription.Enabled = status;
            ddlRegion.Enabled = status;
            ddlBudgetType.Enabled = status;
           // chkIsActive.Enabled = status;
            //Item Detail Controls//
            ddlCategory.Enabled = status;
            gvBudgetExpenseDetail.Columns[0].Visible = status;
            gvBudgetExpenseDetail.Columns[1].Visible = status;
            //gvBudgetExpenseDetail.ShowFooter = status;
            tblApproved.Visible = true;
        }

        //private void SetSignatoriesEnableStatus(bool status)
        //{
        //    txtPreparedBy.ReadOnly = !status;
        //    txtPreparedDate.ReadOnly = !status;

        //    txtApproved1.ReadOnly = !status;
        //    txtApproved1Date.ReadOnly = !status;
        //    chkApproved1.Enabled = status;
        //}

        public void LoadStartupData()
        {
            Result rst = EBBO.GetStartUpData(Convert.ToInt32(AppUtility.SelectedCompanyID));
            ddlDepartmentID.DataSource = rst.ResultSet.Tables[0];
            ddlDepartmentID.DataValueField = "Department_ID";
            ddlDepartmentID.DataTextField = "Name";
            ddlDepartmentID.DataBind();
            ddlDepartmentID.Items.Insert(0, new ListItem("--Select--", ""));

            ddlBranchID.DataSource = rst.ResultSet.Tables[1];
            ddlBranchID.DataValueField = "Branch_ID";
            ddlBranchID.DataTextField = "Branch_Name";
            ddlBranchID.DataBind();
            ddlBranchID.Items.Insert(0, new ListItem("--Select--", ""));

            ddlRegion.DataSource = rst.ResultSet.Tables[4];
            ddlRegion.DataValueField = "Region_Code";
            ddlRegion.DataTextField = "Region_Name";
            ddlRegion.DataBind();
            ddlRegion.Items.Insert(0, new ListItem("--Select--", ""));

            ddlCategory.DataSource = rst.ResultSet.Tables[7];
            ddlCategory.DataValueField = "Category_ID";
            ddlCategory.DataTextField = "Category_Name";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new ListItem("--Select--", ""));
            
            Session["EmployeeList"] = rst.ResultSet.Tables[3];

            Session["Expense"] = rst.ResultSet.Tables[2];
        }
        public DataTable fillddlExpenseBudget()
        {
            return (DataTable)Session["Expense"];
        }
        public bool IsSentToValid(string SentTo)
        {
            DataTable dt = null;
            dt = (DataTable)HttpContext.Current.Session["EmployeeList"];
            DataRow[] foundRows = dt.Select("EMP_Name='" + SentTo + "'", "", DataViewRowState.OriginalRows);

            if (foundRows.Length <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        protected DateTime GetMDYDate(string dt)
        {
            string[] sp = dt.Split('/');
            return DateTime.Parse(sp[1] + "/" + sp[0] + "/" + sp[2]);
        }
        public DataTable CreateExpenseBudgetDetailTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Expense_Budget_Detail_ID");
            dt.Columns.Add("Expense_Budget_Type_ID");
            dt.Columns.Add("Expense_Budget_Type_Name");
            dt.Columns.Add("Amount", typeof(Decimal));
            dt.Columns.Add("OrignalAmount", typeof(Decimal));
            dt.Columns.Add("Description");
            dt.Columns.Add("SL_Code");
            dt.Columns.Add("Expense_Budget_ID");
            dt.Columns.Add("Last_Modified_By");
            dt.Columns.Add("last_Modified_Date");
            dt.Columns.Add("Last_Modified_By_ID");
            dt.Columns.Add("History_last_Modified_Date");
            dt.Columns.Add("History_Last_Modified_By_ID");
            dt.Columns.Add("Last_Approved_By_ID");
            dt.Columns.Add("Last_Approved_By_Date");
            return dt;
        }
        public void LoadExpenseBudgetDetail(DataTable dtExpenseBudgetDetail)
        {
            this.gvBudgetExpenseDetail.Visible = true;

            if (dtExpenseBudgetDetail.Rows.Count == 0)
            {
                dtExpenseBudgetDetail.Rows.Add(dtExpenseBudgetDetail.NewRow());
                //; // add empty row
                this.gvBudgetExpenseDetail.DataSource = dtExpenseBudgetDetail;
                this.gvBudgetExpenseDetail.DataBind();
                this.gvBudgetExpenseDetail.Rows[0].Visible = false;
                this.gvBudgetExpenseDetail.Rows[0].Controls.Clear();
                this.gvBudgetExpenseDetail.Rows[0].Cells.Clear();
                
            }
            else
            {
                this.gvBudgetExpenseDetail.DataSource = dtExpenseBudgetDetail;
                this.gvBudgetExpenseDetail.ShowFooter = false;
                this.gvBudgetExpenseDetail.DataBind();
            }
            ViewState["Expense_Budget_Detail_ID"] = dtExpenseBudgetDetail.Rows[dtExpenseBudgetDetail.Rows.Count - 1]["Expense_Budget_Detail_ID"];
            if (string.IsNullOrEmpty(ViewState["Expense_Budget_Detail_ID"].ToString()))
            {
                ViewState["Expense_Budget_Detail_ID"] = 0;
            }
        }
        public void populateBusniessObject()
        {
            EBBO.TransactionDate = Convert.ToDateTime(GetMDYDate(txtBudgetDate.Text));
            if (ddlDepartmentID.SelectedIndex != 0 || ddlBranchID.SelectedIndex != 0 || txtProjectID.Text != string.Empty)
            {
                if (ddlDepartmentID.SelectedIndex != 0)
                {
                    EBBO.Department_ID = Convert.ToInt64(ddlDepartmentID.SelectedValue);
                }
                if (ddlBranchID.SelectedIndex != 0)
                {
                    EBBO.Branch_ID = Convert.ToInt64(ddlBranchID.SelectedValue);
                }
            }

            EBBO.Project_ID = txtProjectID.Text.Trim() != string.Empty ? txtProjectID.Text.Trim() : null;
            EBBO.Start_Date = GetMDYDate(txtStartDate.Text.Trim());
            EBBO.End_Date = GetMDYDate(txtEndDate.Text.Trim());
            EBBO.Description = txtDescription.Text.Trim();
            EBBO.IsActive = chkIsActive.Checked;

            EBBO.CRCCode = lblCRCCode.Text.Trim();
            EBBO.Category_ID = ddlCategory.SelectedValue;
            EBBO.BudgettypeID =  Convert.ToInt64(ddlBudgetType.SelectedValue);    

            if (Request.QueryString["OperationMode"] == "Add")
            {
                EBBO.PreparedBy = AppUtility.GetEmployeeID;
                EBBO.PreparedDate = GetMDYDate(txtPreparedDate.Text);
            }
            if (Request.QueryString["OperationMode"] == "Edit")
            {
                EBBO.Expense_Budget_ID = Convert.ToInt64(ViewState["EBID"]);
                EBBO.Transaction_ID = txtTransactionID.Text.Trim();

                if (this.txtModifiedBy.Text != string.Empty)
                {
                    EBBO.ModifiedBy = AppUtility.GetEmployeeID;
                    EBBO.ModifiedDate = GetMDYDate(txtModifiedDate.Text);
                }
                if (this.txtApproved1.Text != string.Empty)
                {
                    if (chkApproved1.Enabled == true || chkApproved1.Checked == true) 
                    {
                        EBBO.Approved1By = AppUtility.GetEmployeeID;
                        EBBO.Approved1Date = GetMDYDate(txtApproved1Date.Text);
                        EBBO.IsApproved1Approved = chkApproved1.Checked;
                        hdnApproved.Value = AppUtility.GetEmployeeID;
                    }

                    if (chkApproved1.Enabled == false || chkApproved1.Checked == true)
                    {
                        EBBO.Approved1By = hdnApproved.Value;
                        EBBO.Approved1Date = GetMDYDate(txtApproved1Date.Text);
                        EBBO.IsApproved1Approved = chkApproved1.Checked;
                    }                    
                }
            }
        }
        private void SetSignatoriesEnableStatus(bool status)
        {
            this.txtPreparedBy.Enabled = false;
            this.txtPreparedDate.ReadOnly = true;

            this.txtModifiedBy.Enabled = false;
            this.txtModifiedDate.ReadOnly = true;

            this.txtApproved1.Enabled = false;
            this.txtApproved1Date.ReadOnly = true;
            this.chkApproved1.Enabled = status;

        }
        protected void LoadExpenseBudgetData(DataSet ds)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                ViewState["EBID"] = ds.Tables[0].Rows[0]["Expense_Budget_ID"];
                this.txtTransactionID.Text = ds.Tables[0].Rows[0]["Transaction_ID"].ToString();
                this.txtBudgetDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Transaction_Date"]).ToString("dd/MM/yyyy");
                this.ddlDepartmentID.SelectedValue = ds.Tables[0].Rows[0]["Department_ID"].ToString();
                this.ddlCategory.SelectedValue = ds.Tables[0].Rows[0]["Category_ID"].ToString();
                this.ddlBranchID.SelectedValue = ds.Tables[0].Rows[0]["Branch_ID"].ToString();
                this.txtProjectID.Text = ds.Tables[0].Rows[0]["Project_ID"].ToString();
                if (ds.Tables[0].Rows[0]["Start_Date"] != DBNull.Value)
                    this.txtStartDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Start_Date"].ToString()).ToString("dd/MM/yyyy");
                if (ds.Tables[0].Rows[0]["End_Date"] != DBNull.Value)
                    this.txtEndDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["End_Date"].ToString()).ToString("dd/MM/yyyy");
                this.txtDescription.Text = ds.Tables[0].Rows[0]["Description"].ToString();
                this.chkIsActive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Is_Active"].ToString());
                if (ds.Tables[0].Rows[0]["CRC_Code"] != DBNull.Value && ds.Tables[0].Rows[0]["CRC_Code"] != string.Empty) 
                this.lblCRCCode.Text = ds.Tables[0].Rows[0]["CRC_Code"].ToString();
                    
                if (ds.Tables[0].Rows[0]["CRC_Code"] != DBNull.Value && ds.Tables[0].Rows[0]["CRC_Code"].ToString().Trim() != string.Empty) 
                {   
                    ddlRegion.SelectedValue = lblCRCCode.Text.Substring(0, 2);
                    ddlBusinessUnit.SelectedValue = lblCRCCode.Text.Substring(2, 3);
                    ddlDepartmentID.SelectedValue = lblCRCCode.Text.Substring(5, 3);
                }
                if (ds.Tables[0].Rows[0]["Budget_Type_ID"] != DBNull.Value || ds.Tables[0].Rows[0]["Budget_Type_ID"].ToString().Trim() != string.Empty)
                {
                    ddlBudgetType.SelectedValue = ds.Tables[0].Rows[0]["Budget_Type_ID"].ToString(); 
                }

                ViewState["PreparedByID"] = ds.Tables[0].Rows[0]["Prepared_By_ID"].ToString();

                this.txtPreparedBy.Text = ds.Tables[0].Rows[0]["Prepared_EMP_Name"].ToString();
                this.txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables[0].Rows[0]["Prepared_Date"]);
                if (ds.Tables[0].Rows[0]["Modified_by_ID"] != DBNull.Value)
                {
                    this.txtModifiedBy.Text = ds.Tables[0].Rows[0]["Modified_EMP_Name"].ToString();
                    this.txtModifiedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables[0].Rows[0]["Modified_Date"]);
                }
                if (ds.Tables[0].Rows[0]["Approved1_By_ID"] != DBNull.Value)
                {
                    this.hdnApproved.Value = ds.Tables[0].Rows[0]["Approved1_By_ID"].ToString();
                    this.txtApproved1.Text = ds.Tables[0].Rows[0]["Approved1_EMP_Name"].ToString();
                    this.txtApproved1Date.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables[0].Rows[0]["Approved1_Date"]);
                    this.chkApproved1.Checked = true;
                }
                if (ds.Tables[0].Rows[0]["Last_Approved1_By_ID"] != DBNull.Value)
                {
                    this.hdnLastApprovel.Value = ds.Tables[0].Rows[0]["Last_Approved1_By_ID"].ToString();
                }
                if (ds.Tables[0].Rows[0]["Last_Approved1_Date"] != DBNull.Value)
                {
                    this.hdnLastApprove1Date.Value = ds.Tables[0].Rows[0]["Last_Approved1_Date"].ToString();
                }

                if (UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanEdit") & this.txtApproved1.Text.Trim() == string.Empty & Request.QueryString["SentTo"] == AppUtility.GetEmployeeID.ToString())
                {                    
                    gvBudgetExpenseDetail.Columns[0].Visible = true;
                    gvBudgetExpenseDetail.Columns[1].Visible = true;
                    //gvBudgetExpenseDetail.ShowFooter = true;
                    tblApproved.Visible = true;
                }
                else
                {
                    gvBudgetExpenseDetail.Columns[0].Visible = false;
                    gvBudgetExpenseDetail.Columns[1].Visible = false;
                    //gvBudgetExpenseDetail.ShowFooter = false;
                    tblApproved.Visible = true;
                }
                Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = ds.Tables[1];
                LoadExpenseBudgetDetail(ds.Tables[1]);
                gvForwardSummary.Visible = true;
                gvForwardSummary.DataSource = ds.Tables[2];
                gvForwardSummary.DataBind();
                gvExpenseBudgetHistory.DataSource = ds.Tables[3];
                gvExpenseBudgetHistory.DataBind();
                this.lblerror.Text = "";
            }
            else
            {
                this.lblerror.Visible = true;
                this.lblerror.Text = "The record couldn't be fetched!";
                return;
            }
        }
        protected void LoadSignatories()
        {
            if (UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanEdit") & Request.QueryString["SentTo"] == AppUtility.GetEmployeeID.ToString() & this.txtApproved1.Text == string.Empty)
            {
                SetControlsEnableStatus(true);
                txtModifiedBy.Text = User.Identity.Name; //AppUtility.GetEmployeeName;
                txtModifiedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
                txtModifiedBy.Enabled = false;
            }

            if (this.txtApproved1.Text == string.Empty & UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanApprove1"))
            {
                this.txtApproved1.Text = User.Identity.Name;
                this.txtApproved1Date.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
                this.chkApproved1.Enabled = true;
            }
            else
            {
                if (UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanEdit") == false)
                {
                    ViewState["isForwardOnly"] = 1;
                    this.SetControlsEnableStatus(false);
                }
            }
        }
       
    #endregion
        
    #region Events

        protected void Page_Load(object sender, EventArgs e)
        {
            if (_cls == null)
            {
                _cls = new clsSetup();
            }

            EBBO = new ExpenseBudgetBLL();
            if (!Page.IsPostBack)
            {
                hdnExpenseBudget.Value = "0";

                if (UserRights == null)
                {
                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOFFormID);
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];
                        }
                        else
                        {
                            Alert.Show("You aren't allowed to access the page!");
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }
                if (!UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanView"))
                {
                    Alert.Show("You aren't allowed to access the page!");
                    Response.Redirect("../default.aspx", true);
                }

                this.SetControlsEnableStatus(false);
                this.SetSignatoriesEnableStatus(false);

                if (Request.QueryString["OperationMode"] == "Add")
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanPrepare"))
                    {
                        txtPreparedBy.Text = AppUtility.GetEmployeeName;
                        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now);
                        this.txtBudgetDate.Text = String.Format("{0:dd/MM/yyyy}", DateTime.Now);
                        SetControlsEnableStatus(true);
                        LoadStartupData();
                        Random rnd = new Random();
                        this.txtTransactionID.Text = "new" + rnd.Next(1000, 99999999).ToString();
                        Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = CreateExpenseBudgetDetailTable();
                        LoadExpenseBudgetDetail((DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"]);
                    }
                    else
                    {
                        Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a Indent!')</Script>");
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>");
                    }
                }
                if (Request.QueryString["OperationMode"] == "Edit")
                {
                    Result rst;
                    _TransactionID = Request.QueryString["SOTransactionID"];
                    if (_TransactionID != null)
                    {
                        rst = EBBO.GetExpenseBudgetData(_TransactionID);
                    }
                    else
                    {
                        rst = EBBO.GetExpenseBudgetData(Convert.ToInt64(Request.QueryString["EBID"]));
                    }
                    if ((bool)rst.IsSuccessful)
                    {
                        this.LoadStartupData();
                        this.LoadExpenseBudgetData(rst.ResultSet);
                        if (Request.QueryString["SentTo"] != AppUtility.GetEmployeeID.ToString())
                        {
                            ViewState["isForwardOnly"] = 1;
                            this.SetControlsEnableStatus(false);
                        }
                        if (Convert.ToInt32(ViewState["isForwardOnly"]) != 1)
                        {
                            LoadSignatories();
                        }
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
        protected void gvBudgetExpenseDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Add"))
            {
                hdnExpenseBudget.Value = "1";
                //DropDownList ddlExpenseBudgetType = (DropDownList)this.gvBudgetExpenseDetail.FooterRow.FindControl("ddlExpenseBudgetTypeAdd");
                //RequiredFieldValidator rfvExpenseBudgetType = (RequiredFieldValidator)this.gvBudgetExpenseDetail.FooterRow.FindControl("rfvExpenseBudgetTypeAdd");
                //rfvExpenseBudgetType.Enabled = true;
                TextBox txtDescription = (TextBox)this.gvBudgetExpenseDetail.FooterRow.FindControl("txtDescriptionAdd");
                TextBox txtSLCode = (TextBox)this.gvBudgetExpenseDetail.FooterRow.FindControl("txtSLCodeAdd");
                TextBox txtAmount = (TextBox)this.gvBudgetExpenseDetail.FooterRow.FindControl("txtAmountAdd");
                RequiredFieldValidator rfvAmount = (RequiredFieldValidator)this.gvBudgetExpenseDetail.FooterRow.FindControl("rfvAmountAdd");
                RequiredFieldValidator rfvSLCode = (RequiredFieldValidator)this.gvBudgetExpenseDetail.FooterRow.FindControl("rfvSLCodeAdd");
                RegularExpressionValidator revAmount = (RegularExpressionValidator)this.gvBudgetExpenseDetail.FooterRow.FindControl("revAmountAdd");
                RequiredFieldValidator rfBudgetAdd = (RequiredFieldValidator)this.gvBudgetExpenseDetail.FooterRow.FindControl("rfBudgetAdd");
                rfvAmount.Enabled = true;
                revAmount.Enabled = true;
                rfvSLCode.Enabled = true;
                rfBudgetAdd.Enabled = true;
                Page.Validate("ExpenseBudget");
                if (Page.IsValid == true)
                {
                    DataTable dt = (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
                    if (this.gvBudgetExpenseDetail.Rows[0].Visible == false)
                    {
                        dt.Rows.Clear();
                    }
                    DataRow dr = dt.NewRow();
                    dr["Expense_Budget_Detail_ID"] = Convert.ToInt32(ViewState["Expense_Budget_Detail_ID"]) + 1;
                    //dr["Expense_Budget_ID"] = ViewState["EBID"];  
                    //dr["Expense_Budget_Type_ID"] = ddlExpenseBudgetType.SelectedValue;
                    //dr["Expense_Budget_Type_Name"] = ddlExpenseBudgetType.SelectedItem.Text;
                    dr["Amount"] = Convert.ToDecimal(txtAmount.Text.Trim());
                    dr["Description"] = txtDescription.Text.Trim();
                    dr["SL_Code"] = txtSLCode.Text.Trim();
                    dt.Rows.Add(dr);
                    dt.AcceptChanges();
                    ViewState["Expense_Budget_Detail_ID"] = Convert.ToInt64(ViewState["Expense_Budget_Detail_ID"]) + 1;
                    Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = dt;
                    this.gvBudgetExpenseDetail.DataSource = dt;
                    this.gvBudgetExpenseDetail.ShowFooter = false;
                    this.gvBudgetExpenseDetail.DataBind();

                }
            }

        }
        protected void gvBudgetExpenseDetail_RowEditing(object sender, GridViewEditEventArgs e)
        {
            hdnExpenseBudget.Value = "1";
            DataTable dt = (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
            this.gvBudgetExpenseDetail.ShowFooter = false;
            this.gvBudgetExpenseDetail.EditIndex = e.NewEditIndex;
            LoadExpenseBudgetDetail(dt);
        }
        protected void gvBudgetExpenseDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
          

            hdnExpenseBudget.Value = "1";
            //DropDownList ddlExpenseBudgetTypeEdit = (DropDownList)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("ddlExpenseBudgetTypeEdit");
            //RequiredFieldValidator rfvExpenseBudgetTypeEdit = (RequiredFieldValidator)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("rfvExpenseBudgetTypeEdit");
            //rfvExpenseBudgetTypeEdit.Enabled = true;
            //TextBox txtDescriptionEdit = (TextBox)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("txtDescriptionEdit");
            Label txtDescriptionEdit = (Label)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("txtDescriptionEdit");
            TextBox txtAmountEdit = (TextBox)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("txtAmountEdit");
            RequiredFieldValidator rfvAmountEdit = (RequiredFieldValidator)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("rfvAmountEdit");
            RegularExpressionValidator revAmountEdit = (RegularExpressionValidator)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("revAmountEdit");
            HiddenField hdnAmountEdit = (HiddenField)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("hdnAmount");

            Label lbl_LastModifiedBy = (Label)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("lbl_LastModifiedBy");
            HiddenField hdn_lastModifiedByID = (HiddenField)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("hdn_lastModifiedByID");
            Label lbl_lastModifiedDate = (Label)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("lbl_lastModifiedDate");

            // GridViewRow row = gvBudgetExpenseDetail.Rows[e.RowIndex];
            //HiddenField lbl = (HiddenField)row.TemplateControl.FindControl("hdnAmountEdit");
            // HiddenField hdnAmountEdit = (HiddenField)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("hdnAmountEdit");
            //TextBox txtSLCode = (TextBox)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("txtSLCodeEdit");
            //RequiredFieldValidator rfvSLCode = (RequiredFieldValidator)this.gvBudgetExpenseDetail.Rows[e.RowIndex].FindControl("rfvSLCodeEdit");
            //rfvSLCode.Enabled = true;
            rfvAmountEdit.Enabled = true;
            revAmountEdit.Enabled = true;
            Page.Validate("ExpenseBudget");
            if (Page.IsValid == true)
            {
              //  hdnAmountEdit.Value = txtAmountEdit.Text;
             
                    //ViewState["Selected_Expense_Budget_Detail_ID"] = this.gvBudgetExpenseDetail.DataKeys[e.RowIndex].ToString();
                    ViewState["Selected_Expense_Budget_Detail_ID"] = this.gvBudgetExpenseDetail.DataKeys[e.RowIndex].Values[0].ToString();
                    DataTable dt = (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
                    //DataRow[] dr = dt.Select("Expense_Budget_Type_ID=" + ViewState["Selected_Expense_Budget_Detail_ID"]);
                    DataRow[] dr = dt.Select("Expense_Budget_Detail_ID=" + ViewState["Selected_Expense_Budget_Detail_ID"]);
                    dr[0]["Expense_Budget_Detail_ID"] = ViewState["Selected_Expense_Budget_Detail_ID"];
                    //dr[0]["Expense_Budget_Type_ID"] = ddlExpenseBudgetTypeEdit.SelectedValue;
                    //dr[0]["Expense_Budget_Type_Name"] = ddlExpenseBudgetTypeEdit.SelectedItem.Text;
                    dr[0]["Amount"] = Convert.ToDecimal(txtAmountEdit.Text.Trim());
                    //if (hdn_lastModifiedByID.Value == string.Empty && hdn_lastModifiedByID.Value == null)
                    //{
                    dr[0]["Last_Modified_By"] = AppUtility.GetEmployeeName;
                    dr[0]["Last_Modified_By_ID"] = AppUtility.GetEmployeeID;
                    dr[0]["last_Modified_Date"] = DateTime.Now;
                    if (txtAmountEdit.Text != hdnAmountEdit.Value)
                    {
                        if (hdnLastApprovel.Value != null && hdnLastApprovel.Value != string.Empty)
                        {
                            //EBBO.Expense_Budget_ID = Convert.ToInt32(ViewState["EBID"]);
                            //EBBO.OLD_Amount = Convert.ToDecimal(hdnAmountEdit.Value);
                            //EBBO.Last_Description = txtDescriptionEdit.Text;
                            dr[0]["Last_Approved_By_ID"] = Convert.ToInt32(hdnLastApprovel.Value);
                            dr[0]["Last_Approved_By_Date"] = Convert.ToDateTime(hdnLastApprove1Date.Value);

                            ////EBBO.Last_Approved_By_ID = Convert.ToInt32(hdnLastApprovel.Value);
                            ////EBBO.Last_Approved_By_Date = Convert.ToDateTime(hdnLastApprove1Date.Value);
                            if (hdn_lastModifiedByID.Value == string.Empty || hdn_lastModifiedByID.Value == null)
                            {
                                dr[0]["History_Last_Modified_By_ID"] = Convert.ToInt32(ViewState["PreparedByID"].ToString());
                                dr[0]["History_last_Modified_Date"] = GetMDYDate(txtPreparedDate.Text); 
                                //EBBO.Last_Modified_By_ID = Convert.ToInt32(ViewState["PreparedByID"].ToString());
                                //EBBO.Last_Modified_Date = Convert.ToDateTime(txtPreparedDate.Text);
                            }
                            else
                            {
                                dr[0]["History_Last_Modified_By_ID"] = Convert.ToInt32(hdn_lastModifiedByID.Value);
                                dr[0]["History_last_Modified_Date"] = GetMDYDate(lbl_lastModifiedDate.Text);
                                //EBBO.Last_Modified_By_ID = Convert.ToInt32(hdn_lastModifiedByID.Value);
                                //EBBO.Last_Modified_Date = Convert.ToDateTime(lbl_lastModifiedDate.Text);
                            }


                            //if (txtModifiedBy.Text == User.Identity.Name)
                            //{
                            //    EBBO.Last_Modified_By_ID = Convert.ToInt32(txtPreparedBy.Text);
                            //    EBBO.Last_Modified_Date = Convert.ToDateTime(txtPreparedDate.Text);
                            //}
                            //else
                            //{
                            //    EBBO.Last_Modified_By_ID = Convert.ToInt32(txtModifiedBy.Text);
                            //    EBBO.Last_Modified_Date = Convert.ToDateTime(txtModifiedDate.Text);
                            //}
                            // EBBO.InsertExpenseBudgetMappingDetailRecord();
                        }
                    }
                    //}
                    //dr[0]["Description"] = txtDescriptionEdit.Text.Trim();
                    //dr[0]["SL_Code"] = txtSLCode.Text.Trim();
                    dt.AcceptChanges();
                    Session[txtTransactionID.Text.Trim() + "SOPaymentTermsDetailTable"] = dt;
                    this.gvBudgetExpenseDetail.ShowFooter = true;
                    this.gvBudgetExpenseDetail.EditIndex = -1;
                    this.gvBudgetExpenseDetail.DataSource = dt;
                    this.gvBudgetExpenseDetail.DataBind();

                
            }
        }
        protected void gvBudgetExpenseDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            this.gvBudgetExpenseDetail.ShowFooter = true;
            this.gvBudgetExpenseDetail.EditIndex = -1;
            this.gvBudgetExpenseDetail.DataSource = Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
            this.gvBudgetExpenseDetail.DataBind();
        }
        protected void gvBudgetExpenseDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            hdnExpenseBudget.Value = "1";
            DataTable dt = (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
            dt.Rows[e.RowIndex].Delete();
            dt.AcceptChanges();
            Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = dt;
            this.LoadExpenseBudgetDetail(dt);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = null;
            Session["ExpenseBudgetDetailTable"] = null;
            Session["Expense"] = null;
            Response.Redirect("ExpenseBudgetList.aspx");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Result rst;
            lblerror.Enabled = true;
            if (string.IsNullOrEmpty(txtSendTo.Text.Trim()))
            {
                this.lblerror.Text = "Please enter Send To Employee!";
                return;
            }
            else
            {
                if (IsSentToValid(txtSendTo.Text.Trim()))
                {
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Text = "Send To Employee does not exist!";
                    return;
                }
            }
            if (Request.QueryString["OperationMode"] == "Add")
            {
                populateBusniessObject();
                DataTable dt = (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"];
                if (dt.Rows[0]["Expense_Budget_Detail_ID"].ToString() != null && dt.Rows[0]["Expense_Budget_Detail_ID"].ToString() != "")
                {
                    rst = EBBO.InsertRecord(
                    (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"],
                    User.Identity.Name,
                    Convert.ToInt32(AppUtility.GetEmployeeID),
                    SOFFormID, Convert.ToInt32(hdnSendToId.Value),
                    txtSendingReason.Text.Trim()
                    );
                    if ((bool)rst.IsSuccessful)
                    {
                        Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = null;
                        Session["ExpenseBudgetDetailTable"] = null;
                        Session["Expense"] = null;
                        Response.Redirect("ExpenseBudgetList.aspx");
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = "Budget for the same Property, Department and Category is already exist.";
                        return;
                    }
                }
                else
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Please insert expense budget detail.";
                    return;
                }
                
            }
            if (Request.QueryString["OperationMode"] == "Edit")
            {
                if (Convert.ToInt32(ViewState["isForwardOnly"]) == 1)
                {
                    if (Request.QueryString["EBID"] == null)
                    {
                        Response.Write("<Script Language=JavaScript>alert('Couldn't find EBID in Query String!')</Script>");
                        return;
                    }
                    rst = this.EBBO.InsertForwardRecord(User.Identity.Name, Request.QueryString["EBID"], SOFFormID, Convert.ToInt32(hdnSendToId.Value), this.txtSendingReason.Text);

                    if ((bool)rst.IsSuccessful)
                    {
                        Response.Redirect("ExpenseBudgetList.aspx");
                        return;
                    }
                    else
                    {
                        this.lblerror.Visible = true;
                        this.lblerror.Text = rst.Message.ToString();
                        return;
                    }
                }
                if (Page.IsValid == true)
                {
                    populateBusniessObject();
                    rst = this.EBBO.UpdateRecord(
                         (DataTable)Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"], 
                        User.Identity.Name, 
                        SOFFormID,
                        Convert.ToInt32(hdnSendToId.Value), 
                        txtSendingReason.Text,
                        hdnExpenseBudget.Value);

                    if ((bool)rst.IsSuccessful)
                    {
                        Session[txtTransactionID.Text.Trim() + "ExpenseBudgetDetailTable"] = null;
                        Session["ExpenseBudgetDetailTable"] = null;
                        Session["Expense"] = null;
                        Response.Redirect("ExpenseBudgetList.aspx");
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
        protected void ddlDepartment_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            this.lblCRCCode.Text = ddlRegion.SelectedValue + "" + ddlBusinessUnit.SelectedValue + "" + ddlDepartmentID.SelectedValue;

        } 
        protected void ddlRegion_SelectedIndexChanged(object sender, System.EventArgs e) 
        {
            //Me.lblCRCCode.Text = ddlRegion.SelectedValue + "" + ddlBusinessUnit.SelectedValue + "" + ddlDepartment.SelectedValue
            //DataSet _myDs = new DataSet();
            //'_myDs = _cls.Query("SELECT Form_ID, Name From setup_form_master WHERE (Type = 4) and Form_ID in (select Form_ID from setup_group_detail where Group_ID IN (Select Group_ID from setup_assign_user_group where User_ID='" & User.Identity.Name & "')) ; select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2 ; select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from MASTERSETUP.dbo.setup_employee_personal_master where User_ID in (Select distinct User_ID from [inventoryautomation].[dbo].[setup_assign_user_group] where Group_ID in (Select distinct Group_ID from [inventoryautomation].[dbo].[setup_group_detail] where Group_Type_ID in (2,3) And Form_ID In (Select Form_ID from setup_form_master where Type=4))) order by 1 "

            //_myDs = _cls.Query("select Distinct SBUM.BusinessUnitCode,SBUM.Business_Unit_Name from setup_business_unit_master  SBUM inner join setup_CRC_Master CRC on CRC.BusinessUnitCode  = SBUM.BusinessUnitCode where CRC.Region_Code = '" + ddlRegion.SelectedValue + "' AND SBUM.BusinessUnitCode = CRC.BusinessUnitCode order by 2");
            //this.ddlBusinessUnit.DataSource = _myDs.Tables[0];
            //this.ddlBusinessUnit.DataValueField = "BusinessUnitCode";
            //this.ddlBusinessUnit.DataTextField = "Business_Unit_Name";
            //this.ddlBusinessUnit.DataBind();
            //ddlBusinessUnit.Items.Insert(0, new ListItem("--Select--", ""));

            Result rst = EBBO.REGIONGET(ddlRegion.SelectedValue);

            this.ddlBusinessUnit.DataSource = rst.ResultSet.Tables[0];
            this.ddlBusinessUnit.DataValueField = "BusinessUnitCode";
            this.ddlBusinessUnit.DataTextField = "Business_Unit_Name";
            this.ddlBusinessUnit.DataBind();
            ddlBusinessUnit.Items.Insert(0, new ListItem("--Select--", ""));
            this.lblCRCCode.Text = ddlRegion.SelectedValue;
            this.ddlBusinessUnit.SelectedValue = "";
            this.ddlDepartmentID.SelectedValue = "";

        }
        protected void ddlBusinessUnit_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            //DataSet _myDs2 = new DataSet();
            ////'_myDs = _cls.Query("SELECT Form_ID, Name From setup_form_master WHERE (Type = 4) and Form_ID in (select Form_ID from setup_group_detail where Group_ID IN (Select Group_ID from setup_assign_user_group where User_ID='" & User.Identity.Name & "')) ; select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2 ; select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from MASTERSETUP.dbo.setup_employee_personal_master where User_ID in (Select distinct User_ID from [inventoryautomation].[dbo].[setup_assign_user_group] where Group_ID in (Select distinct Group_ID from [inventoryautomation].[dbo].[setup_group_detail] where Group_Type_ID in (2,3) And Form_ID In (Select Form_ID from setup_form_master where Type=4))) order by 1 "

            //_myDs2 = _cls.Query("select Distinct sdm.deptcode,name from setup_department_master sdm,  setup_CRC_Master CRC where CRC.BusinessUnitCode = '" + ddlBusinessUnit.SelectedValue + "' and sdm.deptcode = CRC.DeptCode order by 2");

            //this.ddlDepartment.DataSource = _myDs2.Tables[0];
            //this.ddlDepartment.DataValueField = "deptcode";
            //this.ddlDepartment.DataTextField = "name";
            //this.ddlDepartment.DataBind();
            //ddlDepartment.Items.Insert(0, new ListItem("--Select--", ""));

            //this.lblCRCCode.Text = ddlRegion.SelectedValue + "" + ddlBusinessUnit.SelectedValue + "" + ddlDepartment.SelectedValue;

            Result rst = EBBO.DEPARTMENTGET(ddlBusinessUnit.SelectedValue);

            this.ddlDepartmentID.DataSource = rst.ResultSet.Tables[0];
            this.ddlDepartmentID.DataValueField = "deptcode";
            this.ddlDepartmentID.DataTextField = "name";
            this.ddlDepartmentID.DataBind();
            ddlDepartmentID.Items.Insert(0, new ListItem("--Select--", ""));

            this.lblCRCCode.Text = ddlRegion.SelectedValue + "" + ddlBusinessUnit.SelectedValue + "" + ddlDepartmentID.SelectedValue;

        }

    #endregion

    #region AutoExtenderMethods
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployee(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeeList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "EMP_Name LIKE '%" + prefixText + "%'";
            dv.Sort = "EMP_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["EMP_Name"].ToString() + " | " + dvr["Employee_ID"].ToString(), dvr["EMP_Name"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetItemList(string prefixText, int count)
    //{
    //    DataTable dt = null;
    //    DataView dv = null;

    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["Items"];

    //    if (dt == null)
    //    {
    //        SampleRequestBO _objDetail = new SampleRequestBO();
    //        dt = _objDetail.GetItemMasterData("").ResultSet.Tables[0];
    //        HttpContext.Current.Session["Items"] = dt;
    //    }

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
    //        dv.Sort = "Name Asc";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " ---  " + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}
      
    #endregion
 
}