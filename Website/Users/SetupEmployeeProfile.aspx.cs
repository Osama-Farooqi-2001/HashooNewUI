using Modules.Common;
using Security.SecurityBOL;
using SecurityCS.BAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SecurityCS.BAL;
using System.IO;
using EMP_Service;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;

public partial class Users_SetupEmployeeProfile : System.Web.UI.Page
{
    #region "Declaration"
    int FORMID = 275;
    private SetupEmployeeProfileBO SEPB;
    private RoleBusinessObject RoleBO;
    private int pageSize = 30;
    private Boolean isdataAvailableinUconnect = false;
    private Boolean isdataAvailableinP2P = false;
    private string UserType = "E";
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

    private void loadStatupdata()
    {
        Result rst = new Result();
        rst = SEPB.GetStartupData(Convert.ToInt32(AppUtility.SelectedCompanyID));

        ddlDesignation.DataSource = rst.ResultSet.Tables[0];
        ddlDesignation.DataTextField = "Designation";
        ddlDesignation.DataValueField = "F_Code";
        ddlDesignation.DataBind();
        ddlDesignation.Items.Insert(0, new ListItem("-- Select --", ""));

        ddlGroupLevel.DataSource = rst.ResultSet.Tables[1];
        ddlGroupLevel.DataTextField = "F_Level";
        ddlGroupLevel.DataValueField = "F_Level";
        ddlGroupLevel.DataBind();
        ddlGroupLevel.Items.Insert(0, new ListItem("-- Select --", ""));

        ddlGrade.DataSource = rst.ResultSet.Tables[2];
        ddlGrade.DataTextField = "Grade";
        ddlGrade.DataValueField = "Abbreviation";
        ddlGrade.DataBind();
        ddlGrade.Items.Insert(0, new ListItem("-- Select --", ""));

        ddlProperty.DataSource = rst.ResultSet.Tables[4];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "0"));
        ddlBranches();
        HttpContext.Current.Session["EmployeeName"] = rst.ResultSet.Tables[5];

        HttpContext.Current.Session["Department"] = rst.ResultSet.Tables[6];
    }

    private void ClearFields()
    {
        hdnFCode.Value = "";
        this.txtEmployeeID.Text = "";
        this.txtEmployeeID.Enabled = true;
        this.txtEmployeeID.ReadOnly = false;
        this.ddlDesignation.SelectedIndex = 0;
        this.txtFirstName.Text = "";
        this.txtEmpID.Text = "";
        this.txtOptionalSupervisorId.Text = string.Empty;
        this.txtOptionalSupNam.Text = string.Empty;
        this.txtMiddleName.Text = "";
        this.ddlGroupLevel.SelectedIndex = 0;
        this.txtLastName.Text = "";
        this.ddlGrade.SelectedIndex = 0;
        this.txtFatherName.Text = "";
        this.txtAddress1.Text = "";
        this.txtAddress2.Text = "";
        this.ddlProperty.SelectedIndex = 0;
        this.chkActive.Checked = false;
        this.txtCity.Text = "";
        this.chkLockedOut.Checked = false;
        this.txtPhoneNo.Text = "";
        this.txtMobileNo.Text = "";
        this.txtDepartment.Text = "";
        this.txtEmail.Text = "";
        this.btnSave.Text = "Save";
        this.lblError.Text = "";
        this.lblLock.Visible = true;
        this.chkLockedOut.Visible = true;
        this.chkActive.Checked = true;
        this.txtSupNam.Text = "";
        this.btnPrevious.Visible = false;
        this.btnFirst.Visible = false;
        this.lbltotalPages.Visible = false;
        this.lblCurrentPage.Visible = false;
        this.lblPageText1.Visible = false;
        this.lblPageText2.Visible = false;
        this.btnNext.Visible = false;
        this.btnLast.Visible = false;
        GridView1.DataSource = null;
        GridView1.DataBind();
        GridView1.DataBind();
        GridView1.Visible = false;
        txtFind.Text = string.Empty;
        txtUserEmail.Text = string.Empty;
        txtEmployeeName.Text = string.Empty;
        txtCatalogueProperty.Text = string.Empty;
        ddlBranches();
    }

    private void setEnableControls(Boolean status)
    {
        //Search disable
        this.txtSupNam.Enabled = status;
        this.txtEmployeeID.Enabled = status;
        this.ddlDesignation.Enabled = status;
        this.txtFirstName.Enabled = status;
        this.txtEmpID.Enabled = status;
        this.txtOptionalSupervisorId.Enabled = status;
        this.txtOptionalSupNam.Enabled = status;
        this.txtMiddleName.Enabled = status;
        this.ddlGroupLevel.Enabled = status;
        this.txtLastName.Enabled = status;
        this.ddlGrade.Enabled = status;
        this.txtFatherName.Enabled = status;
        this.txtAddress1.Enabled = status;
        this.txtAddress2.Enabled = status;
        this.txtDepartment.Enabled = status;
        this.chkActive.Enabled = status;
        this.txtCity.Enabled = status;
        this.txtPhoneNo.Enabled = status;
        this.txtMobileNo.Enabled = status;
        this.txtEmail.Enabled = status;
        this.chkLockedOut.Enabled = status;
        this.txtCatalogueProperty.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }

    private void setViewOnlyControls(Boolean status)
    {
        //Search disable
        //lblEmpNam.Visible = status;
        txtFind.Visible = status;
        //  lblSupNam.Visible = true;
        txtSupNam.Enabled = status;
        this.ddlProperty.Enabled = status;
        this.txtEmployeeID.Enabled = status;
        this.ddlDesignation.Enabled = status;
        this.txtFirstName.Enabled = status;
        this.txtEmpID.Enabled = status;
        this.txtOptionalSupervisorId.Enabled = status;
        this.txtOptionalSupNam.Enabled = status;
        this.txtMiddleName.Enabled = status;
        this.ddlGroupLevel.Enabled = status;
        this.txtLastName.Enabled = status;
        this.ddlGrade.Enabled = status;
        this.txtFatherName.Enabled = status;
        this.txtAddress1.Enabled = status;
        this.txtAddress2.Enabled = status;
        this.txtDepartment.Enabled = status;
        this.chkActive.Enabled = status;
        this.txtCity.Enabled = status;
        this.chkLockedOut.Enabled = status;
        this.txtPhoneNo.Enabled = status;
        this.txtMobileNo.Enabled = status;
        this.txtEmail.Enabled = status;
        this.chkLockedOut.Enabled = status;
        this.chkActive.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
        this.btnFind.Visible = status;
        this.HideOnReadOnly.Visible = status;
        txtCatalogueProperty.Enabled = status;
    }

    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / Convert.ToInt32(ViewState["Page"])));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (Int32.Parse(lblCurrentPage.Text) == 0 | Int32.Parse(lbltotalPages.Text) == 0)
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 1)
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 0)
                    {
                        this.btnNext.Enabled = true;
                        this.btnLast.Enabled = true;
                    }
                    else
                    {
                        this.btnNext.Enabled = false;
                        this.btnLast.Enabled = false;
                    }
                }
                else
                {
                    btnPrevious.Enabled = true;
                    btnFirst.Enabled = true;

                }

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == int.Parse(lbltotalPages.Text))
                {
                    btnNext.Enabled = false;
                    btnLast.Enabled = false;
                }
                else
                {
                    btnNext.Enabled = true;
                    btnLast.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    private void LoadData(Int32 StartRowIndex, Int32 Form_Id, String Employee_ID, String EmployeeEmail, String EmployeeName, String Username, Int32 SupervisorID)
    {
        lblError.Text = string.Empty;
        Employee_ID = Employee_ID == string.Empty ? "0" : Employee_ID;
        try
        {
            Result rst = SEPB.SelectAllRecords(StartRowIndex, Form_Id, Convert.ToInt64(Employee_ID), EmployeeEmail, EmployeeName, Username, SupervisorID);
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            else
            {
                if (this.txtFind.Text.Trim() != "" || Employee_ID == "0")
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        btnFirst.Visible = true;
                        btnPrevious.Visible = true;
                        btnNext.Visible = true;
                        btnLast.Visible = true;
                        lblCurrentPage.Visible = true;
                        lbltotalPages.Visible = true;
                        lblPageText1.Visible = true;
                        lblPageText2.Visible = true;
                        isdataAvailableinP2P = true;

                        ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
                        rst.ResultSet.Tables[1].Rows.Clear();

                        ViewState["Page"] = rst.ResultSet.Tables[2].Rows[0][0];
                        rst.ResultSet.Tables[2].Rows.Clear();

                        if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                        {
                            ViewState["currentPageNumber"] = 1;
                        }

                        setPages();

                        this.GridView1.Visible = true;
                        this.GridView1.DataSource = rst.ResultSet.Tables[0];
                        this.GridView1.DataBind();

                        if (GridView1.Visible == true && GridView1.Rows.Count > 0)
                        {
                            if (!isdataAvailableinUconnect)
                            {
                                LinkButton gv1_lbl = (LinkButton)GridView1.Rows[0].Cells[0].Controls[0];
                                gv1_lbl.Visible = true;
                            }
                            else
                            {

                            }
                        }
                    }
                    else
                    {
                        isdataAvailableinP2P = false;
                        this.GridView1.DataSource = null;
                        this.GridView1.DataBind();
                        lblError.Text = "No records found.";
                    }
                }
                else if (this.txtEmployeeID.Text.Trim() != "")
                {
                    List<string> values = new List<string>();
                    Result rstViewOnly = SEPB.SelectViewOnlyRecords(Convert.ToInt32(this.txtEmployeeID.Text.Trim()));
                    this.txtFirstName.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["First_Name"].ToString();
                    this.txtMiddleName.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Middle_Name"].ToString();
                    this.txtLastName.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Last_Name"].ToString();
                    this.txtFatherName.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Father_Name"].ToString();
                    this.txtAddress1.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Address1"].ToString();
                    this.txtAddress2.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Address2"].ToString();
                    this.txtCity.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["City"].ToString();
                    this.txtPhoneNo.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Phone_No"].ToString();
                    this.txtMobileNo.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Mobile_No"].ToString();
                    this.txtEmail.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Email"].ToString();
                    this.ddlDesignation.SelectedValue = rstViewOnly.ResultSet.Tables[0].Rows[0]["F_Code"].ToString();
                    this.txtEmpID.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Root_Employee_ID"].ToString(); // rOUTE EMPLOYEE ID
                    this.ddlGroupLevel.SelectedValue = rstViewOnly.ResultSet.Tables[0].Rows[0]["Group_Level"].ToString();
                    this.ddlGrade.SelectedValue = rstViewOnly.ResultSet.Tables[0].Rows[0]["Grade"].ToString();
                    this.txtDepartment.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Department_Name"].ToString();
                    this.ddlProperty.SelectedValue =  rstViewOnly.ResultSet.Tables[0].Rows[0]["Branch_Id"].ToString();
                    this.txtSupNam.Text = rstViewOnly.ResultSet.Tables[0].Rows[0]["Supervisor"].ToString();
                    this.chkActive.Checked = Convert.ToBoolean(rstViewOnly.ResultSet.Tables[0].Rows[0]["Active"].ToString());

                    Result rst1 = SEPB.Employe_Catalog_Get_Mapping_Data(this.txtEmployeeID.Text.Trim());

                    for (int i = 0; i < rst1.ResultSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[i][4]) == true && Convert.ToString(rst1.ResultSet.Tables[0].Rows[i][2]) == "Yes")
                        {
                            cblCatalogProperty.Items[i].Selected = true;
                            var BranchName = rst1.ResultSet.Tables[0].Rows[i][3].ToString();
                            values.Add(BranchName.ToString());
                        }
                        else
                        {
                            cblCatalogProperty.Items[i].Selected = false;
                        }
                    }
                    txtCatalogueProperty.Text = String.Join(",", values.ToArray());
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "An error has been occured, please contact System Administrator.";
        }
    }

    #endregion

    #region Methods

    protected void Page_Load(object sender, EventArgs e)
    {
        SEPB = new SetupEmployeeProfileBO();
        RoleBO = new RoleBusinessObject();

        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FORMID);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                    }
                    else
                    {
                        Alert.Show("You aren't allowed to access the page!");
                        Response.Redirect("~/default.aspx", true);
                    }
                }
            }

            Boolean readOnly = Convert.ToBoolean(Request.QueryString["viewModeReadOnly"]);
            if (readOnly)
            {
                ViewState["startRowIndex"] = 0;
                ViewState["currentPageNumber"] = 0;
                this.loadStatupdata();
                this.txtEmployeeID.Text = AppUtility.GetEmployeeID;
                LoadData(Convert.ToInt32(ViewState["startRowIndex"]), FORMID, this.txtEmployeeID.Text.Trim(), this.txtUserEmail.Text.Trim(), this.txtEmployeeName.Text.Trim(), this.txtUsername.Text.Trim(), Convert.ToInt32(txtSupervisorID.Text.Trim()));
                this.HideOnReadOnly.Visible = false;
                this.setViewOnlyControls(false);
            }
            else
            {
                if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanView") == true)
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanPrepare") == true)
                    //User have canPrepare rights
                    {
                        this.setEnableControls(true);
                        this.btnFind.Visible = true;
                        this.loadStatupdata();
                    }
                    else
                    {
                        this.setEnableControls(false);
                        this.btnFind.Visible = true;
                        this.loadStatupdata();
                    }
                }
                else
                {
                    Alert.Show("You aren't allowed to access the page!");
                    Response.Redirect("~/default.aspx", true);
                }
            }
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        bool contains = txtCatalogueProperty.Text.Contains(Convert.ToString(ddlProperty.SelectedItem));
        if (contains == false)
        {
            lblError.Text = "Please select Catalogue Property as per selected Own Property.";
            return;
        }

        string[] _ReturnValue = null;
        string _RetVal = null;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSave.Text == "Save")
                {

                    hdnFCode.Value = ddlDesignation.SelectedValue;

                    SEPB.Employee_ID = Convert.ToInt64(this.txtEmployeeID.Text);
                    SEPB.First_Name = this.txtFirstName.Text;
                    SEPB.Middle_Name = this.txtMiddleName.Text;
                    SEPB.Last_Name = this.txtLastName.Text;
                    SEPB.Father_Name = this.txtFatherName.Text;
                    SEPB.Address1 = this.txtAddress1.Text;
                    SEPB.Address2 = this.txtAddress2.Text;
                    SEPB.Phone_No = this.txtPhoneNo.Text;
                    SEPB.Mobile_No = this.txtMobileNo.Text;
                    SEPB.Created_By_ID = User.Identity.Name;
                    SEPB.Created_Date = DateTime.Now;
                    SEPB.Email = this.txtEmail.Text;
                    SEPB.IsActive = Convert.ToByte((this.chkActive.Checked == true ? 1 : 0));
                    SEPB.City = this.txtCity.Text;
                    SEPB.Branch_Id = Convert.ToInt64(this.ddlProperty.SelectedValue);
                    SEPB.Department_Detail_ID = 1;
                    SEPB.Designation = ddlDesignation.SelectedItem.Text;
                    SEPB.Root_Employee_ID = Convert.ToInt64(this.txtEmpID.Text);
                    SEPB.Secondary_Root_Employee_ID = Convert.ToInt64(this.txtOptionalSupervisorId.Text.Trim().Equals(string.Empty) ? 0 : Convert.ToInt64(this.txtOptionalSupervisorId.Text.Trim()));
                    SEPB.Group_Level = this.ddlGroupLevel.SelectedValue;
                    SEPB.Grade = this.ddlGrade.SelectedValue;
                    SEPB.Employment_Status_ID = 1;
                    SEPB.Company_ID = Convert.ToInt32(AppUtility.SelectedCompanyID);
                    SEPB.FCode = Convert.ToInt64(hdnFCode.Value);
                    SEPB.Department_Id = Convert.ToInt64(this.hdnDepartmentCode.Value);
                    SEPB.Catalog_Property = this.txtCatalogueProperty.Text;
                    SEPB.Is_HOD = chkhod.Checked;

                    _RetVal = SEPB.InsertRecord();

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = "No record inserted, Email or Employee ID already exist.";
                    }
                    else
                    {
                        ClearFields();
                        lblError.Text = "Record has been saved successfully.";
                    }
                }
                else if (btnSave.Text == "Update")
                {

                    hdnFCode.Value = ddlDesignation.SelectedValue;
                    SEPB.Employee_ID = Convert.ToInt64(this.txtEmployeeID.Text);
                    SEPB.First_Name = this.txtFirstName.Text;
                    SEPB.Middle_Name = this.txtMiddleName.Text;
                    SEPB.Last_Name = this.txtLastName.Text;
                    SEPB.Father_Name = this.txtFatherName.Text;
                    SEPB.Address1 = this.txtAddress1.Text;
                    SEPB.Address2 = this.txtAddress2.Text;
                    SEPB.Phone_No = this.txtPhoneNo.Text;
                    SEPB.Mobile_No = this.txtMobileNo.Text;
                    SEPB.Modified_By_ID = User.Identity.Name;
                    SEPB.Modified_Date = DateTime.Now;
                    SEPB.Email = this.txtEmail.Text;
                    SEPB.IsActive = Convert.ToByte((this.chkActive.Checked == true ? 1 : 0));
                    SEPB.IsLocked = Convert.ToByte((this.chkLockedOut.Checked == true ? 1 : 0));
                    SEPB.City = this.txtCity.Text;
                    SEPB.CRC_Code = "";
                    SEPB.Branch_Id = Convert.ToInt64(this.ddlProperty.SelectedValue);
                    SEPB.Designation = ddlDesignation.SelectedItem.Text;
                    SEPB.Root_Employee_ID = Convert.ToInt64(this.txtEmpID.Text);
                    SEPB.Secondary_Root_Employee_ID = Convert.ToInt64(this.txtOptionalSupervisorId.Text);
                    SEPB.Group_Level = this.ddlGroupLevel.SelectedValue;
                    SEPB.Grade = this.ddlGrade.SelectedValue;
                    this.lblLock.Visible = false;
                    this.chkLockedOut.Visible = false;
                    SEPB.FCode = Convert.ToInt64(hdnFCode.Value);
                    SEPB.Department_Id = Convert.ToInt64(this.hdnDepartmentCode.Value);
                    SEPB.Catalog_Property = this.txtCatalogueProperty.Text;
                    SEPB.Is_HOD = chkhod.Checked;
                    _RetVal = SEPB.UpdateRecord();

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = "No record updated, Email Or Employee ID already exist.";
                    }
                    else
                    {
                        ClearFields();
                        lblError.Text = "Record has been updated successfully.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
        finally
        {
        }
    }
    protected void btnFind_Click(object sender, System.EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        LoadData(Convert.ToInt32(ViewState["startRowIndex"]), FORMID, this.txtFind.Text.Trim(), this.txtUserEmail.Text.Trim(), this.txtEmployeeName.Text.Trim(), this.txtUsername.Text.Trim(), Convert.ToInt32(this.txtSupervisorID.Text.Trim()));
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;

                break;
            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - Convert.ToInt32(ViewState["Page"]);

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + Convert.ToInt32(ViewState["Page"]);

                break;
            case "Last":
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["Page"]) * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.LoadData(Convert.ToInt32(ViewState["startRowIndex"]), FORMID, this.txtEmployeeID.Text.Trim(), this.txtUserEmail.Text.Trim(), this.txtEmployeeName.Text.Trim(), this.txtUsername.Text.Trim(), Convert.ToInt32(txtSupervisorID.Text.Trim()));
    }

    //Below code is commented due to golive activity. So no new activity placed.
    protected void btnFindUConnect_Click(object sender, System.EventArgs e)
    {

        //LoadData(this.txtFind.Text.Trim());
        //int Status = GetDataFromUconnectByEmployeeID();
        //if (Status == 1)
        //{


        //    if (GridView1.Visible == true && GridView1.Rows.Count > 0)
        //    {
        //        Caption_P2P.Visible = true;
        //        if (isdataAvailableinUconnect == false)
        //        {
        //            //GridViewRow gv1_lbl = ((LinkButton)sender).NamingContainer as GridViewRow;
        //            //Label lblID = (Label)gv1_lbl.FindControl("btnEdit");

        //            LinkButton gv1_lbl = (LinkButton)GridView1.Rows[0].Cells[0].Controls[0];
        //            gv1_lbl.Visible = true;
        //        }
        //        else
        //        {
        //            //LinkButton gv2_lbl = (LinkButton)GridView2.Rows[0].Cells[0].Controls[0];
        //            //GridViewRow gv2_lbl = ((LinkButton)sender).NamingContainer as GridViewRow;
        //            //Label lblID = (Label)gv2_lbl.FindControl("btnEdit");

        //            //gv2_lbl.Visible = false;
        //            //UConnect_Data.Visible = true;
        //            this.btnSave.Text = "Update";
        //        }
        //    }
        //    //else if (GridView2.Visible == true || GridView2.Rows.Count > 0)
        //    //{
        //    //    GridView2.Visible = true;
        //    //    UConnect_Data.Visible = true;
        //    //    if (isdataAvailableinP2P == false)
        //    //    {
        //    //        LinkButton gv2_lbl = (LinkButton)GridView2.Rows[0].Cells[0].Controls[0];
        //    //        gv2_lbl.Visible = true;
        //    //        this.btnSave.Text = "Save";
        //    //    }
        //    //    else
        //    //    {
        //    //        LinkButton gv2_lbl = (LinkButton)GridView2.Rows[0].Cells[0].Controls[0];
        //    //        gv2_lbl.Visible = false;
        //    //    }
        //    //}
        //}
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        GridView1.SelectedIndex = -1;
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();

        GridViewRow row = GridView1.SelectedRow;

        this.txtEmployeeID.Text = row.Cells[1].Text;
        this.txtFirstName.Text = row.Cells[2].Text;
        this.txtMiddleName.Text = row.Cells[3].Text.Trim();
        this.txtLastName.Text = row.Cells[4].Text.Trim();
        this.txtFatherName.Text = row.Cells[5].Text.Trim();
        this.ddlDesignation.SelectedValue = String.IsNullOrEmpty(row.Cells[6].Text.Trim()) ? "0" : row.Cells[6].Text.Trim();
        hdnFCode.Value = row.Cells[6].Text;
        this.ddlProperty.SelectedValue = String.IsNullOrEmpty(row.Cells[8].Text.Trim()) ? "0" : row.Cells[8].Text.Trim();
        this.hdnDepartmentCode.Value = row.Cells[10].Text.Trim();
        this.txtDepartment.Text = row.Cells[11].Text.Trim();
        this.txtEmpID.Text = row.Cells[12].Text.Trim(); // rOUTE EMPLOYEE ID
        this.txtSupNam.Text = row.Cells[13].Text.Trim();

        this.txtOptionalSupervisorId.Text = row.Cells[14].Text.Trim().Equals(string.Empty) ? "0" : row.Cells[14].Text.Trim();
        this.txtOptionalSupNam.Text = row.Cells[15].Text.Trim();

        this.txtAddress1.Text = row.Cells[16].Text.Trim();
        this.txtAddress2.Text = row.Cells[17].Text.Trim();
        this.txtCity.Text = row.Cells[18].Text.Trim();
        this.txtPhoneNo.Text = row.Cells[19].Text.Trim();
        this.txtMobileNo.Text = row.Cells[20].Text.Trim() == "&nbsp;" ? "" : row.Cells[20].Text.Trim();
        this.txtEmail.Text = row.Cells[21].Text.Trim();

        this.lblLock.Visible = true;
        this.chkLockedOut.Visible = true;
        this.chkLockedOut.Checked = row.Cells[26].Text.Trim() == "Yes" ? true : false;

        this.chkActive.Checked = row.Cells[27].Text == "Yes" ? true : false;

        this.btnSave.Text = "Update";
        this.txtEmployeeID.ReadOnly = true;
        this.lblSupNam.Visible = true;
        this.txtSupNam.Visible = true;
        this.chkhod.Checked = row.Cells[28].Text == "Yes" ? true : false;
        Result rst1 = SEPB.Employe_Catalog_Get_Mapping_Data(row.Cells[1].Text);

        for (int i = 0; i < rst1.ResultSet.Tables[0].Rows.Count; i++)
        {
            if (Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[i][4]) == true && Convert.ToString(rst1.ResultSet.Tables[0].Rows[i][2]) == "Yes")
            {
                cblCatalogProperty.Items[i].Selected = true;
                var BranchName = rst1.ResultSet.Tables[0].Rows[i][3].ToString();
                values.Add(BranchName.ToString());
            }
            else
            {
                cblCatalogProperty.Items[i].Selected = false;
            }
        }
        txtCatalogueProperty.Text = String.Join(",", values.ToArray());
    }
    protected void ddlDesignation_SelectedIndexChanged(object sender, EventArgs e)
    {
        hdnFCode.Value = ddlDesignation.SelectedValue;
    }
    protected void cblCatalogProperty_TextChanged(object sender, EventArgs e)
    {

        List<string> values = new List<string>();
        foreach (ListItem lst in cblCatalogProperty.Items)
        {
            if (lst.Selected == true)
            {
                values.Add(lst.Text);
            }

        }

        txtCatalogueProperty.Text = String.Join(",", values.ToArray());



    }
    public void ddlBranches()
    {
        Result rst = SEPB.GetStartupData(-1);

        cblCatalogProperty.DataSource = rst.ResultSet.Tables[4];
        cblCatalogProperty.DataValueField = "Branch_ID";
        cblCatalogProperty.DataTextField = "Branch_Name";
        cblCatalogProperty.DataBind();
    }

    #endregion

    #region "Web Methods"
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeeCRCList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["CRC"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "CRC like  '%" + prefixText + "%' ";
            dv.Sort = "CRC Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["CRC"].ToString(), dvr["CRC"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetDepartmentList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Department"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name Like  '%" + prefixText + "%' ";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Department_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Name"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetSupervisorList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeeName"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "UserName like  '%" + prefixText + "%' ";
            dv.Sort = "UserName Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["UserName"].ToString(), dvr["UserName"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetOptionalSupervisorList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeeName"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "UserName like  '%" + prefixText + "%' ";
            dv.Sort = "UserName Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Employee_ID"].ToString() + " | " + dvr["UserName"].ToString(), dvr["UserName"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    #endregion
}