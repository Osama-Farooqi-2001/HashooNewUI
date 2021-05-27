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
    int FormID = 282;
    private SetupBusniessUnitBO SBUBO;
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
        Result rst = SBUBO.GetAllRecords(Convert.ToInt32(ViewState["startRowIndex"].ToString()), pageSize, txtFindBusinessUnitName.Text);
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


            this.gvBusniessUnit.Visible = true;
            this.gvBusniessUnit.DataSource = rst.ResultSet.Tables[0];
            this.gvBusniessUnit.DataBind();
            this.gvBusniessUnit.Columns[0].Visible = false;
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

    private void ClearValues() {
        txtBusinessUnitCode.Text = string.Empty;
        txtBusinessUnitCode.ReadOnly = false;
        //txtFindBusinessUnitName.Text = string.Empty;
        txtBusinessUnitName.Text = string.Empty;
        chkIsActive.Checked = false;
        gvBusniessUnit.SelectedIndex = -1;
        btnSave.Text = "Save";
    }

    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        SBUBO = new SetupBusniessUnitBO();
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
                //Response.Redirect("~/default.aspx", true);
            }
            pageSize = Convert.ToInt32(pageSize);
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            this.fillGVList();
        }
    }
    protected void btnReset_Click(object sender,EventArgs e) 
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
                    _RetVal = this.SBUBO.InsertRecords(txtBusinessUnitName.Text, txtBusinessUnitCode.Text.ToUpper(), User.Identity.Name, DateTime.Now, chkIsActive.Checked, 1);

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        if (_ReturnValue[1].ToString().Contains("Cannot insert duplicate key row in object"))
                        {
                            lblError.Text = "The Group Code already exists.";
                        }
                        else
                        {
                            lblError.Text = _ReturnValue[1].ToString();
                        }
                    }
                    else
                    {
                        lblError.Text = "Record has been saved successfully!";
                        ClearValues();
                        this.fillGVList();
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    _RetVal = this.SBUBO.UpdateRecords(Convert.ToInt32(hdnRegionID.Value), txtBusinessUnitName.Text, txtBusinessUnitCode.Text.ToUpper(), User.Identity.Name, DateTime.Now, chkIsActive.Checked, 1);

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1];
                    }
                    else
                    {
                        lblError.Text = "Record has been updated successfully!";
                        ClearValues();
                        this.fillGVList();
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
    protected void gvBusniessUnit_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            txtBusinessUnitCode.ReadOnly = true;
            int row = int.Parse(e.CommandArgument.ToString());
            hdnRegionID.Value = gvBusniessUnit.DataKeys[row].Values[0].ToString();
            txtBusinessUnitCode.Text = gvBusniessUnit.Rows[row].Cells[3].Text.Trim();
            txtBusinessUnitName.Text = gvBusniessUnit.Rows[row].Cells[4].Text.Trim();
            //chkIsActive.Checked = Convert.ToBoolean(gvBusniessUnit.Rows[row].Cells[5].Text.Trim());
            chkIsActive.Checked = Convert.ToBoolean(gvBusniessUnit.Rows[row].Cells[9].Text.Trim() == "Yes" ? "True" : "False");
            btnSave.Text = "Update";
        }
    }
    #endregion
}
