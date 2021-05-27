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
using HRMS.Data;
using HRMS.Data.BLL;
using Security.SecurityBOL;
using System.Globalization;
using Modules.Common;

public partial class HRM_Setup_Master_Company_Setup : System.Web.UI.Page
{
    int FormID = 2;
    protected void Page_Load(object sender, EventArgs e)
    {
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
                                btnSave.Text = "Update";
                                btnSave.Visible = true;
                            }
                            if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit"))
                            {
                                dgCompany.Columns[0].Visible = false;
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
            BindGridCompanyMaster();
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (btnSave.Text == "Save")
        {
            InsertCompanyData();
        }
        else if (btnSave.Text == "Update")
        {
            UpdateCompanyData();
        }
    }
    private void UpdateCompanyData()
    {
        CultureInfo ci = new CultureInfo("en-GB");
        SetupCompanyMaster Company = new SetupCompanyMaster();
        Company.CompanyID = Convert.ToInt64(hdnID.Value);
        Company.CompanyName = txtCompanyName.Text.Trim();
        if (!string.IsNullOrEmpty(txtSalesTax.Text.Trim())) Company.SalesTaxNo = txtSalesTax.Text.Trim(); else Company.SalesTaxNo = null;
        if (!string.IsNullOrEmpty(txtNtNo.Text.Trim())) Company.NTNo = txtNtNo.Text.Trim(); else Company.NTNo = null;
        if (!string.IsNullOrEmpty(txtTradeMark.Text.Trim())) Company.TradeMark = txtTradeMark.Text.Trim(); else Company.TradeMark = null;
        if (!string.IsNullOrEmpty(ddlCompanyType.SelectedValue)) Company.CompanyType = ddlCompanyType.SelectedValue; else Company.CompanyType = null;
        if (!string.IsNullOrEmpty(ddlCompanyNature.SelectedValue)) Company.CompanyNature = ddlCompanyNature.SelectedValue; else Company.CompanyNature = null;
        if (!string.IsNullOrEmpty(txtRegistrationDate.Text.Trim())) Company.RegistrationDate = Convert.ToDateTime(txtRegistrationDate.Text.Trim(), ci); else Company.RegistrationDate = null;
        if (!string.IsNullOrEmpty(txtRegistrationNo.Text.Trim())) Company.RegistrationNo = txtRegistrationNo.Text.Trim(); else Company.RegistrationNo = null;
        if (!string.IsNullOrEmpty(txtOtherInformation.Text.Trim())) Company.OtherInformation = txtOtherInformation.Text.Trim(); else Company.OtherInformation = null;
        if (!string.IsNullOrEmpty(txtWebSiteAddress.Text.Trim())) Company.URL = txtWebSiteAddress.Text.Trim(); else Company.URL = null;
        if (!string.IsNullOrEmpty(txtRegisteredAddress.Text.Trim())) Company.RegisteredAddress = txtRegisteredAddress.Text.Trim(); else Company.RegisteredAddress = null;
        Company.IsActive = chkIsActive.Checked;
        Company.ModifiedByID = AppUtility.GetEmployeeID.ToString();
        Company.ModifiedDate = DateTime.Now;
        try
        {
            MasterCompanySetupBO CompanyBO = new MasterCompanySetupBO();
            int result = CompanyBO.updateCompany(Company);
            if (result == 1)
            {
                ClearFields();
                BindGridCompanyMaster();
                lblError.Text = "Record has been updated successfully.";
            }
            else
            {
                lblError.Text = "Error Occured!";
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
    private void InsertCompanyData()
    {
        CultureInfo ci = new CultureInfo("en-GB");
        SetupCompanyMaster CompanyMaster = new SetupCompanyMaster();
        if (!string.IsNullOrEmpty(txtCompanyName.Text.Trim())) CompanyMaster.CompanyName = txtCompanyName.Text.Trim();
        if (!string.IsNullOrEmpty(txtSalesTax.Text.Trim())) CompanyMaster.SalesTaxNo = txtSalesTax.Text.Trim();
        if (!string.IsNullOrEmpty(txtNtNo.Text.Trim())) CompanyMaster.NTNo = txtNtNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtTradeMark.Text.Trim())) CompanyMaster.TradeMark = txtTradeMark.Text.Trim();
        if (!string.IsNullOrEmpty(ddlCompanyType.SelectedValue)) CompanyMaster.CompanyType = ddlCompanyType.SelectedValue;
        if (!string.IsNullOrEmpty(ddlCompanyNature.SelectedValue)) CompanyMaster.CompanyNature = ddlCompanyNature.SelectedValue;
        if (!string.IsNullOrEmpty(txtRegistrationDate.Text.Trim())) CompanyMaster.RegistrationDate = Convert.ToDateTime(txtRegistrationDate.Text, ci);
        if (!string.IsNullOrEmpty(txtRegistrationNo.Text.Trim())) CompanyMaster.RegistrationNo = txtRegistrationNo.Text.Trim();
        if (!string.IsNullOrEmpty(txtOtherInformation.Text.Trim())) CompanyMaster.OtherInformation = txtOtherInformation.Text.Trim();
        if (!string.IsNullOrEmpty(txtWebSiteAddress.Text.Trim())) CompanyMaster.URL = txtWebSiteAddress.Text.Trim();
        if (!string.IsNullOrEmpty(txtRegisteredAddress.Text.Trim())) CompanyMaster.RegisteredAddress = txtRegisteredAddress.Text.Trim();
        CompanyMaster.IsActive = chkIsActive.Checked;
        
        //CompanyMaster.CreatedByID = UserProfileInfo.GetProfile.UserName;
        CompanyMaster.CreatedByID = AppUtility.GetEmployeeID.ToString();
        CompanyMaster.CreatedDate = DateTime.Now;
        try
        {
            MasterCompanySetupBO objCompany = new MasterCompanySetupBO();
            int result = objCompany.InsertCompany(CompanyMaster);
            if (result == 1)
            {
                BindGridCompanyMaster();
                ClearFields();
                lblError.Text = "Record has been saved successfully.";
            }
            else
            {
                lblError.Text = "Error Occured!";
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
    }
    private void BindGridCompanyMaster()
    {
        dgCompany.DataBind();
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
    }
    protected void dgCompany_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            btnSave.Text = "Update";
            int row = int.Parse(dgCompany.Rows[0].Cells[1].Text.Trim());
            long CompanyID = row;
            hdnID.Value = CompanyID.ToString();
            MasterCompanySetupBO objCompanyBO = new MasterCompanySetupBO();
            SetupCompanyMaster Company = objCompanyBO.GetCompanyData(Convert.ToInt32(hdnID.Value));
            txtCompanyName.Text = Company.CompanyName;
            txtSalesTax.Text = Company.SalesTaxNo;
            txtNtNo.Text = Company.NTNo;
            txtTradeMark.Text = Company.TradeMark;
            if (Company.CompanyType != null) ddlCompanyType.SelectedValue = Company.CompanyType;
            if (Company.CompanyNature != null) ddlCompanyNature.SelectedValue = Company.CompanyNature;
            txtRegistrationDate.Text = Convert.ToDateTime(Company.RegistrationDate).ToString("dd/MM/yyyy");
            txtRegistrationNo.Text = Company.RegistrationNo;
            txtOtherInformation.Text = Company.OtherInformation;
            txtWebSiteAddress.Text = Company.URL;
            txtRegisteredAddress.Text = Company.RegisteredAddress;
            chkIsActive.Checked = Company.IsActive;
        }
    }
    public string YesNo(bool active)
    {
        return active ? "Yes" : "No";
    }
    private void ClearFields()
    {
        txtCompanyName.Text = string.Empty;
        txtSalesTax.Text = string.Empty;
        txtNtNo.Text = string.Empty;
        txtTradeMark.Text = string.Empty;
        ddlCompanyType.SelectedIndex = 0;
        ddlCompanyNature.SelectedIndex = 0;
        txtRegistrationDate.Text = string.Empty;
        txtRegistrationNo.Text = string.Empty;
        txtWebSiteAddress.Text = string.Empty;
        txtRegisteredAddress.Text = string.Empty;
        txtOtherInformation.Text = string.Empty;
        dgCompany.SelectedIndex = -1;
        lblError.Text = string.Empty;
        chkIsActive.Checked = true;
        btnSave.Text = "Save";
    }
    protected void dgCompany_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgCompany.PageIndex = e.NewPageIndex;
        BindGridCompanyMaster();
    }
    protected void dgCompany_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnSave.Text = "Update";
        GridViewRow row = dgCompany.SelectedRow;
        long CompanyID = Convert.ToInt64(row.Cells[1].Text);
        hdnID.Value = CompanyID.ToString();
        MasterCompanySetupBO objCompanyBO = new MasterCompanySetupBO();
        SetupCompanyMaster Company = objCompanyBO.GetCompanyData(Convert.ToInt32(hdnID.Value));
        txtCompanyName.Text = Company.CompanyName;
        txtSalesTax.Text = Company.SalesTaxNo;
        txtNtNo.Text = Company.NTNo;
        txtTradeMark.Text = Company.TradeMark;
        if (Company.CompanyType != null) ddlCompanyType.SelectedValue = Company.CompanyType;
        if (Company.CompanyNature != null) ddlCompanyNature.SelectedValue = Company.CompanyNature;
        txtRegistrationDate.Text = Convert.ToDateTime(Company.RegistrationDate).ToString("dd/MM/yyyy");
        txtRegistrationNo.Text = Company.RegistrationNo;
        txtOtherInformation.Text = Company.OtherInformation;
        txtWebSiteAddress.Text = Company.URL;
        txtRegisteredAddress.Text = Company.RegisteredAddress;
        chkIsActive.Checked = Company.IsActive;
    }
}