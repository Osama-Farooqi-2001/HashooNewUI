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

public partial class Users_BusinessUnit : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 302;
    private SetupDepartmentBO SDBO;
    private int pageSize = 30;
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
    private void fillGVList()
    {
        Result rst = SDBO.GetAllRecords(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize, txtFindDepartmentName.Text);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            btnFirst.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            btnLast.Visible = true;
            lblCurrentPage.Visible = true;
            lbltotalPages.Visible = true;
            lblPageText1.Visible = true;
            lblPageText2.Visible = true;

            ViewState["TotalRows"] = rst.ResultSet.Tables[1].Rows[0][0];
            rst.ResultSet.Tables[1].Rows.Clear();

            if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
            {
                ViewState["currentPageNumber"] = 1;
            }
            setPages();

            this.gvDepartment.Visible = true;
            this.gvDepartment.DataSource = rst.ResultSet.Tables[0];
            this.gvDepartment.DataBind();
            this.gvDepartment.Columns[0].Visible = false;
            this.gvDepartment.Columns[4].Visible = false;
            this.gvDepartment.Columns[5].Visible = false;
            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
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

    private void ClearValues()
    {
        txtDepartmentCode.Text = string.Empty;
        txtDepartmentCode.ReadOnly = false;
        txtFindDepartmentName.Text = string.Empty;
        txtDepartmentName.Text = string.Empty;
        chkIsActive.Checked = true;
        chkIsProject.Checked = false;
        gvDepartment.SelectedIndex = -1;
        btnSave.Text = "Save";
    }

    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        SDBO = new SetupDepartmentBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, FormID);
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
            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }
            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == false)
            {
                btnSave.Enabled = false;
            }
            pageSize = Convert.ToInt32(pageSize);
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGVList();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearValues();
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        string[] _ReturnValue = null;
        string _RetVal = null;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSave.Text == "Save")
                {
                    _RetVal = this.SDBO.InsertRecords(txtDepartmentName.Text, 1, User.Identity.Name, DateTime.Now, "", chkIsActive.Checked, "", 1, txtDepartmentCode.Text,chkIsProject.Checked);                    
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Visible = true;
                        if (_ReturnValue[1].ToString().Contains("Cannot insert duplicate key row in object"))
                        {
                            lblError.Text = "The Department Code already exists.";
                        }
                        else
                        {
                            lblError.Text = _ReturnValue[1].ToString();
                        }
                    }
                    else
                    {
                        ClearValues();
                        this.fillGVList();
                        lblError.Text = "Record has been saved successfully.";
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    _RetVal = this.SDBO.UpdateRecords(Convert.ToInt32(hdnRegionID.Value), txtDepartmentName.Text, 1, User.Identity.Name, DateTime.Now, "", chkIsActive.Checked, "", 1, txtDepartmentCode.Text,chkIsProject.Checked);
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1];
                    }
                    else
                    {
                        ClearValues();
                        this.fillGVList();
                        lblError.Text = "Record has been updated successfully.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        this.fillGVList();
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
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;

                break;
            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;

                break;
            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();
    }

    protected void gvDepartment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            txtDepartmentCode.ReadOnly = true;
            int row = int.Parse(e.CommandArgument.ToString());
            hdnRegionID.Value = gvDepartment.DataKeys[row].Values[0].ToString();
            txtDepartmentName.Text = gvDepartment.Rows[row].Cells[4].Text.Trim();
            txtDepartmentCode.Text = gvDepartment.Rows[row].Cells[3].Text.Trim();
            //ddlBusniessUnit.SelectedValue = gvDepartment.Rows[row].Cells[5].Text.Trim();
            chkIsActive.Checked = Convert.ToBoolean(gvDepartment.Rows[row].Cells[11].Text.Trim() == "Yes" ? "True" : "False");
            chkIsProject.Checked = Convert.ToBoolean(gvDepartment.Rows[row].Cells[12].Text.Trim() == "True" ? "True" : "False");
            btnSave.Text = "Update";
        }
    }

    #endregion
}
