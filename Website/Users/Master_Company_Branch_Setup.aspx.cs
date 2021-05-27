using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Configuration;
using Modules.Common;
using HRMS.Data;
using HRMS.Data.BLL;
using Security.SecurityBOL;
using System.Globalization;
using Modules.Common;

public partial class HRM_Setup_Master_Company_Branch_Setup : System.Web.UI.Page
{
    int FormID = 3;
    private MasterCompanyBranchBO CompBLL;
    private EmployeePersonalBO EmpBLL;
    protected void Page_Load(object sender, EventArgs e)
    {
        CompBLL = new MasterCompanyBranchBO();
        EmpBLL = new EmployeePersonalBO();
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
        if (!IsPostBack)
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
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                            {
                                BtnSaveCompanyBranch.Visible = false;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                                GrdCompanyBranch.Columns[0].Visible = false;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                            {
                                Alert.Show("You aren't allowed to access the page!");
                                Response.Redirect("../default.aspx", true);
                            }
                        }
                        else
                        {
                            Alert.Show("You aren't allowed to access the page!");
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }
            }
            BindCity();
            BindRootBranch();
            BindMainGridView();
            ddlCompany.Items.Insert(0, new ListItem(UserProfileInfo.GetProfile.CompanyName, UserProfileInfo.GetProfile.CompanyID.ToString()));            
        }
    }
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
    protected void GrdCompanyBranch_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (e.CommandName == "Select")
        {
            HdnContactPerson1.Value = string.Empty;
            BtnSaveCompanyBranch.Text = "Update";
            long BranchID = Convert.ToInt64(e.CommandArgument);
            SetupBranchMaster BranchMaster = CompBLL.GetBranchDataByID(BranchID);
            BID = BranchMaster.BranchID.ToString();
            txtBranchID.Text = BID;
            //txtBranchID.Enabled = false;
            txtBranchName.Text = BranchMaster.Branch_Name;
            ddlCompany.SelectedValue = BranchMaster.CompanyID.ToString();
            ddlRootBranch.SelectedValue = BranchMaster.RootBranchID.Value == 0 ? string.Empty : BranchMaster.RootBranchID.Value.ToString();
            ddlBranchType.SelectedValue = BranchMaster.BranchType;
            if (BranchMaster.Contact_PersonID1 != null) TxtContactPerson1.Text = EmpBLL.GetEmployeeByID(BranchMaster.Contact_PersonID1.Value); else TxtContactPerson1.Text = string.Empty;
            if (BranchMaster.Contact_PersonID2 != null) TxtContactPerson2.Text = EmpBLL.GetEmployeeByID(BranchMaster.Contact_PersonID2.Value); else TxtContactPerson2.Text = string.Empty;
            HdnContactPerson1.Value = BranchMaster.Contact_PersonID1.ToString();
            HdnContactPerson2.Value = BranchMaster.Contact_PersonID2.ToString();
            txtAddress1.Text = BranchMaster.Address1;
            txtAddress2.Text = BranchMaster.Address2;
            ddlCity.SelectedValue = BranchMaster.CityID.ToString();
            txtPhoneNo.Text = BranchMaster.PhoneNo;
            TxtMobile.Text = BranchMaster.MobileNo;
            txtFaxNo.Text = BranchMaster.FaxNo;
            txtPostalCode.Text = BranchMaster.PostalCode;
            txtEmail.Text = BranchMaster.Email;
            txtURL.Text = BranchMaster.URL;
            txtAccountCode.Text = BranchMaster.COAID;
            chkIsActive.Checked = BranchMaster.IsActive;
        }
    }
    protected void BtnSaveCompanyBranch_Click(object sender, EventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (BtnSaveCompanyBranch.Text == "Update")
        {
            long BranchID = Convert.ToInt64(BID);
            SetupBranchMaster CompanyBranch = CompBLL.GetBranchDataByID(BranchID);
            if (!string.IsNullOrEmpty(txtBranchName.Text.Trim())) CompanyBranch.Branch_Name = txtBranchName.Text.Trim(); else CompanyBranch.Branch_Name = null;
            if (!string.IsNullOrEmpty(HdnContactPerson1.Value)) CompanyBranch.Contact_PersonID1 = Convert.ToInt64(HdnContactPerson1.Value); else CompanyBranch.Contact_PersonID1 = null;
            if (!string.IsNullOrEmpty(HdnContactPerson2.Value.Trim())) CompanyBranch.Contact_PersonID2 = Convert.ToInt64(HdnContactPerson2.Value); else CompanyBranch.Contact_PersonID2 = null;
            if (!string.IsNullOrEmpty(txtAddress1.Text.Trim())) CompanyBranch.Address1 = txtAddress1.Text.Trim(); else CompanyBranch.Address1 = null;
            if (!string.IsNullOrEmpty(txtAddress2.Text.Trim())) CompanyBranch.Address2 = txtAddress2.Text.Trim(); else CompanyBranch.Address2 = null;
            if (!string.IsNullOrEmpty(txtPhoneNo.Text.Trim())) CompanyBranch.PhoneNo = txtPhoneNo.Text.Trim(); else CompanyBranch.PhoneNo = null;
            if (!string.IsNullOrEmpty(TxtMobile.Text.Trim())) CompanyBranch.MobileNo = TxtMobile.Text.Trim(); else CompanyBranch.MobileNo = null;
            if (!string.IsNullOrEmpty(txtFaxNo.Text.Trim())) CompanyBranch.FaxNo = txtFaxNo.Text.Trim(); else CompanyBranch.FaxNo = null;
            if (!string.IsNullOrEmpty(txtPostalCode.Text.Trim())) CompanyBranch.PostalCode = txtPostalCode.Text.Trim(); else CompanyBranch.PostalCode = null;
            if (!string.IsNullOrEmpty(txtEmail.Text.Trim())) CompanyBranch.Email = txtEmail.Text.Trim(); else CompanyBranch.Email = null;
            if (!string.IsNullOrEmpty(txtURL.Text.Trim())) CompanyBranch.URL = txtURL.Text.Trim(); else CompanyBranch.URL = null;
            if (!string.IsNullOrEmpty(txtAccountCode.Text.Trim())) CompanyBranch.COAID = txtAccountCode.Text.Trim(); else CompanyBranch.COAID = null;
            if (!string.IsNullOrEmpty(ddlRootBranch.SelectedValue)) CompanyBranch.RootBranchID = Convert.ToInt64(ddlRootBranch.SelectedValue); else CompanyBranch.RootBranchID = 0;
            CompanyBranch.CompanyID = Convert.ToInt64(ddlCompany.SelectedValue);
            CompanyBranch.BranchType = ddlBranchType.SelectedValue;
            CompanyBranch.CityID = Convert.ToInt64(ddlCity.SelectedValue);
            CompanyBranch.IsActive = chkIsActive.Checked;
            CompanyBranch.ModifiedByID = AppUtility.GetEmployeeID.ToString();
            CompanyBranch.ModifiedDate = DateTime.Now;
            try
            {
                long result = CompBLL.UpdateCompanyBranch(CompanyBranch);
                if (result > 0)
                {
                    BindGridBranchCompanyMaster();
                    ResetControl();
                    dvMsgMaster.Visible = true;
                    imgMaster.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                    dvMsgMaster.Attributes.Add("class", "show-sucsses");
                    lblError.Text = "Record Updated Successfully";
                }
                else
                {
                    dvMsgMaster.Visible = true;
                    imgMaster.ImageUrl = "~/App_Themes/Main/error.png";
                    dvMsgMaster.Attributes.Add("class", "show-error");
                    lblError.Text = "Error Occured!";
                }
            }
            catch (Exception ex)
            {
                dvMsgMaster.Visible = true;
                imgMaster.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                dvMsgMaster.Attributes.Add("class", "show-error");
                lblError.Text = ex.Message;
            }
        }
        else if (BtnSaveCompanyBranch.Text == "Save")
        {
            // long checkbranch = CompBLL.CheckBranchExists(Convert.ToInt64(txtBranchID.Text.Trim()));
            // if (checkbranch == 0 && Convert.ToInt64(txtBranchID.Text.Trim()) != 0)
            // {
            SetupBranchMaster BranchMaster = new SetupBranchMaster();
            //BranchMaster.BranchID = Convert.ToInt64(txtBranchID.Text.Trim());
            if (!string.IsNullOrEmpty(txtBranchName.Text.Trim())) BranchMaster.Branch_Name = txtBranchName.Text.Trim();
            if (!string.IsNullOrEmpty(HdnContactPerson1.Value)) BranchMaster.Contact_PersonID1 = Convert.ToInt64(HdnContactPerson1.Value);
            if (!string.IsNullOrEmpty(HdnContactPerson2.Value.Trim())) BranchMaster.Contact_PersonID2 = Convert.ToInt64(HdnContactPerson2.Value);
            if (!string.IsNullOrEmpty(txtAddress1.Text.Trim())) BranchMaster.Address1 = txtAddress1.Text.Trim();
            if (!string.IsNullOrEmpty(txtAddress2.Text.Trim())) BranchMaster.Address2 = txtAddress2.Text.Trim();
            if (!string.IsNullOrEmpty(txtPhoneNo.Text.Trim())) BranchMaster.PhoneNo = txtPhoneNo.Text.Trim();
            if (!string.IsNullOrEmpty(TxtMobile.Text.Trim())) BranchMaster.MobileNo = TxtMobile.Text.Trim();
            if (!string.IsNullOrEmpty(txtFaxNo.Text.Trim())) BranchMaster.FaxNo = txtFaxNo.Text.Trim();
            if (!string.IsNullOrEmpty(txtPostalCode.Text.Trim())) BranchMaster.PostalCode = txtPostalCode.Text.Trim();
            if (!string.IsNullOrEmpty(txtEmail.Text.Trim())) BranchMaster.Email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(txtURL.Text.Trim())) BranchMaster.URL = txtURL.Text.Trim();
            if (!string.IsNullOrEmpty(txtAccountCode.Text.Trim())) BranchMaster.COAID = txtAccountCode.Text.Trim();
            if (!string.IsNullOrEmpty(ddlRootBranch.SelectedValue)) BranchMaster.RootBranchID = Convert.ToInt64(ddlRootBranch.SelectedValue); else BranchMaster.RootBranchID = 0;

            BranchMaster.CompanyID = Convert.ToInt64(ddlCompany.SelectedValue);
            BranchMaster.BranchType = ddlBranchType.SelectedValue;

            BranchMaster.CityID = Convert.ToInt64(ddlCity.SelectedValue);
            BranchMaster.IsActive = chkIsActive.Checked;
            BranchMaster.CreatedByID = AppUtility.GetEmployeeID.ToString();
            BranchMaster.CreatedDate = DateTime.Now;
            try
            {
                long result = CompBLL.InsertCompanyBranch(BranchMaster);
                if (result > 0)
                {
                    ResetControl();
                    dvMsgMaster.Visible = true;
                    imgMaster.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                    dvMsgMaster.Attributes.Add("class", "show-sucsses");
                    lblError.Text = "Record Added Successfully";
                }
                else
                {
                    dvMsgMaster.Visible = true;
                    imgMaster.ImageUrl = "~/App_Themes/Main/error.png";
                    dvMsgMaster.Attributes.Add("class", "show-error");
                    lblError.Text = "Error Occured!";
                }
            }
            catch (Exception ex)
            {
                dvMsgMaster.Visible = true;
                imgMaster.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                dvMsgMaster.Attributes.Add("class", "show-error");
                lblError.Text = ex.Message;
            }
            //}
            //else
            //{
            //    dvMsgMaster.Visible = true;
            //    imgMaster.ImageUrl = "~/App_Themes/Main/img/error.png";
            //    dvMsgMaster.Attributes.Add("class", "show-error");
            //    lblError.Text = "Branch ID already exists!";
            //}
        }
    }
    protected void btnResetCompanyBranch_Click(object sender, EventArgs e)
    {
        dvMsgMaster.Visible = false;
        ResetControl();
    }
    protected void GrdCompanyBranch_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GrdCompanyBranch.PageIndex = e.NewPageIndex;
        BindMainGridView();
    }
    public string BID
    {
        get { return ViewState["BID"].ToString(); }
        set { ViewState["BID"] = value; }
    }
    public string YesNo(bool active)
    {
        return active ? "Yes" : "No";
    }
    private void ResetControl()
    {
        //txtBranchID.Enabled = true;
        txtBranchID.Text = string.Empty;
        txtBranchName.Text = string.Empty;
        ddlCompany.SelectedIndex = 0;
        ddlRootBranch.SelectedIndex = 0;
        ddlBranchType.SelectedIndex = 0;
        TxtContactPerson1.Text = string.Empty;
        TxtContactPerson2.Text = string.Empty;
        txtAddress1.Text = string.Empty;
        txtAddress2.Text = string.Empty;
        ddlCity.SelectedIndex = 0;
        txtPhoneNo.Text = string.Empty;
        TxtMobile.Text = string.Empty;
        txtFaxNo.Text = string.Empty;
        txtPostalCode.Text = string.Empty;
        txtEmail.Text = string.Empty;
        txtURL.Text = string.Empty;
        txtAccountCode.Text = string.Empty;
        BtnSaveCompanyBranch.Text = "Save";
        GrdCompanyBranch.SelectedIndex = -1;

        GrdCompanyBranch.DataSource = null;
        GrdCompanyBranch.DataBind();

        GrdCompanyBranch.Visible = false;

        txtBranchFind.Text = string.Empty;

    }
    private void BindCity()
    {
        ddlCity.DataSource = EmpBLL.GetCity();
        ddlCity.DataTextField = "CityName";
        ddlCity.DataValueField = "CityID";
        ddlCity.DataBind();
        ddlCity.Items.Insert(0, new ListItem("--Select--", ""));
    }
    private void BindRootBranch()
    {
        ddlRootBranch.DataSource = CompBLL.GetRootBranch();
        ddlRootBranch.DataTextField = "Branch_Name";
        ddlRootBranch.DataValueField = "BranchID";
        ddlRootBranch.DataBind();
        ddlRootBranch.Items.Insert(0, new ListItem("--None--", ""));
    }
    private void BindMainGridView()
    {
    }
    protected void btnFind_Click(object sender, EventArgs e)
    {
        BindGridBranchCompanyMaster();
    }
    private void BindGridBranchCompanyMaster()
    {
        GrdCompanyBranch.Visible = true;
        GrdCompanyBranch.DataSource = odsCompanyBranch;
        GrdCompanyBranch.DataBind();
    }
    protected void odsCompanyBranch_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        e.InputParameters["BranchName"] = txtBranchFind.Text.Trim();
    }

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetCOAList(string prefixText, int count)
    //{
    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["COACodes"];

    //    if (dt == null)
    //    {
    //        ChartOfAccountBusinessObject _obj = new ChartOfAccountBusinessObject();
    //        dt = _obj.GetCOA().ResultSet.Tables[0];
    //        HttpContext.Current.Session["COACodes"] = dt;
    //    }

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        //dv.RowFilter = "Name like  '%" & prefixText & "%'"
    //        dv.RowFilter = "COA_Name like  '%" + prefixText + "%' OR COA_ID Like '%" + prefixText + "%'";

    //        //dv.RowFilter = "Item_ID '" & prefixText & "%'"
    //        dv.Sort = "COA_Name Asc";

    //        string c = prefixText.First().ToString();
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["COA_Name"] + " | " + dvr["COA_ID"], dvr["COA_ID"].ToString()));
    //                indx += 1;
    //            }
    //        }
    //    }
    //    return suggestions.ToArray();
    //}
}