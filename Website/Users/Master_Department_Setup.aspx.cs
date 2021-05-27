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

public partial class HRM_Setup_Master_Department_Setup : System.Web.UI.Page
{
    int FormID = 5;
    MasterDepartmentBO DeptBLL;
    private MasterDepartmentDetailBO objDeptDetailBO;
    private EmployeePersonalBO EmpBLL;
    protected void Page_Load(object sender, EventArgs e)
    {
        LoginBusinessObject userBO = new LoginBusinessObject();
        Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
        DeptBLL = new MasterDepartmentBO();
        objDeptDetailBO = new MasterDepartmentDetailBO();
        EmpBLL = new EmployeePersonalBO();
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
                                btnSave.Visible = false;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                                dgDepartment.Columns[0].Visible = false;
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
            PopulateBusinessUnit();
            BindGridDepartmentMaster();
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
    public string DepartmentID
    {
        get { return ViewState["DepartmentID"].ToString(); }
        set { ViewState["DepartmentID"] = value; }
    }
    public string DepartmentDetailID
    {
        get { return ViewState["DepartmentDetailID"].ToString(); }
        set { ViewState["DepartmentDetailID"] = value; }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (btnSave.Text == "Save")
        {
            InsertDepartmentData();
        }
        else if (btnSave.Text == "Update")
        {
            UpdateDepartmentData();
        }
    }
    private void UpdateDepartmentData()
    {
        CultureInfo ci = new CultureInfo("en-GB");
        long FGDID = Convert.ToInt64(DepartmentID);
        MasterDepartmentBO DeptBLL = new MasterDepartmentBO();
        SetupDepartmentMaster objDept = DeptBLL.GetDeptDataByID(FGDID);
        objDept.Name = txtDeptName.Text;
        if (!string.IsNullOrEmpty(ddlBusinessUnit.SelectedValue)) objDept.BusinessUnitID = Convert.ToInt64(ddlBusinessUnit.SelectedValue); else objDept.BusinessUnitID = null;
        if (!string.IsNullOrEmpty(txtAccountCode.Text)) objDept.COAID = txtAccountCode.Text; else objDept.COAID = null;
        objDept.IsActive = chkIsActive.Checked;
        objDept.EditBy = AppUtility.GetEmployeeID.ToString();
        objDept.EditDate = DateTime.Now;
        try
        {
            long result = DeptBLL.UpdateDepartment(objDept);
            if (result > 0)
            {
                BindGridDepartmentMaster();
                ClearFields();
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
    protected void dgDepartment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgDepartment.PageIndex = e.NewPageIndex;
        BindGridDepartmentMaster();
    }
    private void InsertDepartmentData()
    {
        SetupDepartmentMaster DeptMaster = new SetupDepartmentMaster();
        DeptMaster.CompanyID = UserProfileInfo.GetProfile.CompanyID;
        DeptMaster.Name = txtDeptName.Text.Trim();
        if (!string.IsNullOrEmpty(ddlBusinessUnit.SelectedValue)) DeptMaster.BusinessUnitID = Convert.ToInt64(ddlBusinessUnit.SelectedValue);
        if (!string.IsNullOrEmpty(txtAccountCode.Text.Trim())) DeptMaster.COAID = txtAccountCode.Text.Trim();
        DeptMaster.MakeID = AppUtility.GetEmployeeID.ToString();
        DeptMaster.MakeDate = DateTime.Now;
        DeptMaster.IsActive = chkIsActive.Checked;
        try
        {
            MasterDepartmentBO objDept = new MasterDepartmentBO();
            int result = objDept.InsertDepartment(DeptMaster);
            if (result == 1)
            {
                DepartmentID = DeptMaster.DepartmentID.ToString();
                lblDeptName.Text = "Department Name : " + txtDeptName.Text.Trim();
                lblDeptName.CssClass = "showMasterLabel";
                BindGridDepartmentMaster();

                btnSave.Text = "Update";

                //BIND BRANCH
                PopulateBranches();

                tpDepartmentDetail.Visible = true;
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
    }
    private void BindGridDepartmentMaster()
    {
        dgDepartment.DataBind();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        dvMsgMaster.Visible = false;
        ClearFields();
    }
    protected void dgDepartment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (e.CommandName == "Select")
        {
            btnSave.Text = "Update";
            long DeptID = Convert.ToInt64(e.CommandArgument);
            DepartmentID = DeptID.ToString();
            SetupDepartmentMaster objDept = DeptBLL.GetDeptDataByID(DeptID);
            if (objDept.Name != null) txtDeptName.Text = objDept.Name;
            if (objDept.COAID != null) txtAccountCode.Text = objDept.COAID; else txtAccountCode.Text = string.Empty;
            chkIsActive.Checked = Convert.ToBoolean(objDept.IsActive);
            if (objDept.BusinessUnitID != null) ddlBusinessUnit.SelectedValue = objDept.BusinessUnitID.ToString();

            //BIND BRANCH
            PopulateBranches();

            //BIND DETAIL GRID
            BindDepartmentDetailGrid();

            //VISIBLE TRUE DEPARTMENT DETAIL TAB CONTENT
            tpDepartmentDetail.Visible = true;

            //SHOW DEPARTMENT NAME
            lblDeptName.Text = "Department Name : " + objDept.Name;
            lblDeptName.CssClass = "showMasterLabel";

            ResetControlDetail();
        }
    }
    public string YesNo(bool active)
    {
        return active ? "Yes" : "No";
    }
    private void PopulateBusinessUnit()
    {
        var businessunit = new MasterDepartmentBO().GetBusinessUnit();
        ddlBusinessUnit.DataSource = businessunit;
        ddlBusinessUnit.DataTextField = "BusinessUnitName";
        ddlBusinessUnit.DataValueField = "BusinessUnitID";
        ddlBusinessUnit.DataBind();
        ddlBusinessUnit.Items.Insert(0, new ListItem("--Select--", ""));
    }
    private void ClearFields()
    {
        txtAccountCode.Text = string.Empty;
        txtDeptName.Text = string.Empty;

        ddlBusinessUnit.SelectedIndex = 0;
        lblError.Text = string.Empty;
        btnSave.Text = "Save";
        dgDepartment.SelectedIndex = -1;
        tpDepartmentDetail.Visible = false;

        lblDeptName.Text = string.Empty;

        dgDeptDetail.DataSource = null;
        dgDeptDetail.DataBind();

        ResetControlDetail();

    }

    //DEPARTMENT DETAIL SECTION
    private void BindGridDeptDetail()
    {
        dgDeptDetail.DataBind();
    }
    private void PopulateBranches()
    {
        objDeptDetailBO = new MasterDepartmentDetailBO();
        var branches = objDeptDetailBO.GetBranchMaster();
        ddlBranch.DataSource = branches;
        ddlBranch.DataTextField = "Branch_Name";
        ddlBranch.DataValueField = "BranchID";
        ddlBranch.DataBind();
        ddlBranch.Items.Insert(0, new ListItem("--Select--", ""));
    }
    protected void btnSaveDetail_Click(object sender, EventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (btnSaveDetail.Text == "Save")
        {
            InsertDeptDetailData();
            BindDepartmentDetailGrid();
        }
        else if (btnSaveDetail.Text == "Update")
        {
            UpdateDeptDetailData();
            BindDepartmentDetailGrid();
        }
    }
    private void UpdateDeptDetailData()
    {
        long DeptID = Convert.ToInt64(DepartmentID);
        SetupDepartmentDetails DeptDetail = objDeptDetailBO.GetDeptDetailDataByID(Convert.ToInt64(DepartmentDetailID));
        DeptDetail.DepartmentID = Convert.ToInt64(DeptID);
        DeptDetail.BranchID = Convert.ToInt64(ddlBranch.SelectedValue);
        if (!string.IsNullOrEmpty(hdnEmployeeID.Value)) DeptDetail.ContactPersonID1 = Convert.ToInt64(hdnEmployeeID.Value); else DeptDetail.ContactPersonID1 = null;
        if (!string.IsNullOrEmpty(txtExtensionNo.Text)) DeptDetail.ExtensionNo = txtExtensionNo.Text.Trim(); else DeptDetail.ExtensionNo = null;
        if (!string.IsNullOrEmpty(txtPhoneNo.Text)) DeptDetail.PhoneNo = txtPhoneNo.Text.Trim(); else DeptDetail.PhoneNo = null;
        if (!string.IsNullOrEmpty(txtMobileNo.Text)) DeptDetail.MobileNo = txtMobileNo.Text.Trim(); else DeptDetail.MobileNo = null;
        if (!string.IsNullOrEmpty(txtFaxNo.Text)) DeptDetail.FaxNo = txtFaxNo.Text.Trim(); else DeptDetail.FaxNo = null;
        if (!string.IsNullOrEmpty(txtURL.Text)) DeptDetail.URL = txtURL.Text.Trim(); else DeptDetail.URL = null;
        if (!string.IsNullOrEmpty(txtEmail.Text)) DeptDetail.Email = txtEmail.Text.Trim(); else DeptDetail.Email = null;
        if (!string.IsNullOrEmpty(hdnEmployeeID2.Value)) DeptDetail.ContactPersonID2 = Convert.ToInt64(hdnEmployeeID2.Value); else DeptDetail.ContactPersonID2 = null;
        DeptDetail.IsActive = chkActiveDetail.Checked;
        DeptDetail.ModifiedByID = AppUtility.GetEmployeeID.ToString();
        DeptDetail.ModifiedDate = DateTime.Now;
        try
        {
            MasterDepartmentDetailBO objDeptDetail = new MasterDepartmentDetailBO();
            long result = objDeptDetail.EditDeptDetail(DeptDetail);
            if (result > 0)
            {
                ResetControlDetail();
                dvDetail.Visible = true;
                BindDepartmentDetailGrid();
                imgDetail.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                dvDetail.Attributes.Add("class", "show-sucsses");
                lblDetail.Text = "Record Updated Successfully";
            }
            else
            {
                dvDetail.Visible = true;
                imgDetail.ImageUrl = "~/App_Themes/Main/error.png";
                dvDetail.Attributes.Add("class", "show-error");
                lblDetail.Text = "Error Occured!";
            }
        }
        catch (Exception ex)
        {
            dvDetail.Visible = true;
            imgDetail.ImageUrl = "~/App_Themes/Main/error.png";
            dvDetail.Attributes.Add("class", "show-error");
            lblDetail.Text = ex.Message;
        }
    }
    private void InsertDeptDetailData()
    {
        long? contactPerson1 = null;
        long? contactPerson2 = null;
        SetupDepartmentDetails objDeptDetail = new SetupDepartmentDetails();
        objDeptDetail.DepartmentID = Convert.ToInt64(DepartmentID);
        objDeptDetail.BranchID = Convert.ToInt64(ddlBranch.SelectedValue);
        if (!string.IsNullOrEmpty(hdnEmployeeID.Value)) objDeptDetail.ContactPersonID1 = Convert.ToInt64(hdnEmployeeID.Value); else objDeptDetail.ContactPersonID1 = contactPerson1;
        if (!string.IsNullOrEmpty(hdnEmployeeID2.Value)) objDeptDetail.ContactPersonID2 = Convert.ToInt64(hdnEmployeeID2.Value); else objDeptDetail.ContactPersonID2 = contactPerson2;
        if (!string.IsNullOrEmpty(txtExtensionNo.Text)) objDeptDetail.ExtensionNo = txtExtensionNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtPhoneNo.Text)) objDeptDetail.PhoneNo = txtPhoneNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtMobileNo.Text)) objDeptDetail.MobileNo = txtMobileNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtFaxNo.Text)) objDeptDetail.FaxNo = txtFaxNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtURL.Text)) objDeptDetail.URL = txtURL.Text.Trim();
        if (!string.IsNullOrEmpty(txtEmail.Text)) objDeptDetail.Email = txtEmail.Text.Trim();
        objDeptDetail.CreatedByID = AppUtility.GetEmployeeID.ToString();
        objDeptDetail.CreatedDate = DateTime.Now;
        objDeptDetail.IsActive = chkActiveDetail.Checked;
        objDeptDetail.Company_ID = UserProfileInfo.GetProfile.CompanyID;
        try
        {
            MasterDepartmentDetailBO objDepartmentDetail = new MasterDepartmentDetailBO();
            int result = objDepartmentDetail.InsertDeptDetailRecord(objDeptDetail);
            if (result > 0)
            {
                BindDepartmentDetailGrid();
                ResetControlDetail();
                dvDetail.Visible = true;
                imgDetail.ImageUrl = "~/App_Themes/Main/img/correct.gif";
                dvDetail.Attributes.Add("class", "show-sucsses");
                lblDetail.Text = "Record Added Successfully";
            }
            else
            {
                dvDetail.Visible = true;
                imgDetail.ImageUrl = "~/App_Themes/Main/error.png";
                dvDetail.Attributes.Add("class", "show-error");
                lblDetail.Text = "Error Occured!";
            }
        }
        catch (Exception ex)
        {
            dvDetail.Visible = true;
            imgDetail.ImageUrl = "~/App_Themes/Main/error.png";
            dvDetail.Attributes.Add("class", "show-error");
            lblDetail.Text = ex.Message;
        }
    }
    protected void dgDeptDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        dvMsgMaster.Visible = false;
        if (e.CommandName == "Select")
        {
            btnSaveDetail.Text = "Update";
            long DeptDetailID = Convert.ToInt64(e.CommandArgument);
            MasterDepartmentDetailBO DeptDetail = new MasterDepartmentDetailBO();
            SetupDepartmentDetails objDeptDetail = DeptDetail.GetDeptDetailDataByID(DeptDetailID);
            //ddlDepartment.SelectedValue = objDeptDetail.DepartmentID.ToString();
            ddlBranch.SelectedValue = objDeptDetail.BranchID.ToString();
            if (objDeptDetail.ExtensionNo != null) txtExtensionNo.Text = objDeptDetail.ExtensionNo;
            if (objDeptDetail.PhoneNo != null) txtPhoneNo.Text = objDeptDetail.PhoneNo;
            if (objDeptDetail.MobileNo != null) txtMobileNo.Text = objDeptDetail.MobileNo;
            if (objDeptDetail.FaxNo != null) txtFaxNo.Text = objDeptDetail.FaxNo;
            if (objDeptDetail.Email != null) txtEmail.Text = objDeptDetail.Email;
            if (objDeptDetail.URL != null) txtURL.Text = objDeptDetail.URL;
            if (objDeptDetail.ContactPersonID1 != null) txtEmployeeName.Text = EmpBLL.GetEmployeeByIDNullable(objDeptDetail.ContactPersonID1);
            if (objDeptDetail.ContactPersonID2 != null) txtEmployeeName2.Text = EmpBLL.GetEmployeeByIDNullable(objDeptDetail.ContactPersonID2);
            //DepartmentID = objDeptDetail.DepartmentID.ToString();
            if (objDeptDetail.ContactPersonID1 != null) txtEmployeeName.Text = EmpBLL.GetEmployeeByIDNullable(objDeptDetail.ContactPersonID1);
            chkActiveDetail.Checked = objDeptDetail.IsActive;
            DepartmentDetailID = objDeptDetail.DepartmentDetailID.ToString();
            hdnEmployeeID.Value = objDeptDetail.ContactPersonID1.ToString();
            hdnEmployeeID2.Value = objDeptDetail.ContactPersonID2.ToString();
        }
    }
    protected void dgDeptDetail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgDeptDetail.PageIndex = e.NewPageIndex;
        BindGridDeptDetail();
    }
    protected void btnResetDetail_Click(object sender, EventArgs e)
    {
        dvDetail.Visible = false;
        ResetControlDetail();
    }
    private void ResetControlDetail()
    {
        txtExtensionNo.Text = string.Empty;
        txtPhoneNo.Text = string.Empty;
        txtMobileNo.Text = string.Empty;
        txtFaxNo.Text = string.Empty;
        txtEmail.Text = string.Empty;
        txtURL.Text = string.Empty;
        lblDetail.Text = string.Empty;
        txtEmployeeName.Text = string.Empty;
        txtEmployeeName2.Text = string.Empty;
        hdnEmployeeID.Value = string.Empty;
        hdnEmployeeID2.Value = string.Empty;
        ddlBranch.SelectedIndex = 0;
        dgDeptDetail.SelectedIndex = -1;
        btnSaveDetail.Text = "Save";
        dvDetail.Visible = false;
        lblDetail.Text = string.Empty;

    }
    private void BindDepartmentDetailGrid()
    {
        dgDeptDetail.DataSource = odsDepartmentDetail;
        dgDeptDetail.DataBind();
    }
    protected void odsDepartmentDetail_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
    {
        long DeptID = Convert.ToInt64(DepartmentID);
        e.InputParameters["deptID"] = DeptID.ToString();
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
    //        dv.RowFilter = "Name like  '%" & prefixText & "%'"
    //        dv.RowFilter = "COA_Name like  '%" + prefixText + "%' OR COA_ID Like '%" + prefixText + "%'";

    //        dv.RowFilter = "Item_ID '" & prefixText & "%'"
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