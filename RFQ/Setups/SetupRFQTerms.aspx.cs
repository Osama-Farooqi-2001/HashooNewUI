using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RFQ.BAL.Setups;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;

public partial class RFQ_Setups_SetupRFQTerms : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 371;
    private SetupRFQTermsBO SRTB;

    #endregion

    private void setEnableControls(Boolean status)
    {
        this.txtTermsConditions.ReadOnly = !status;
        this.chkIsActive.Enabled = status;
        this.btnReset.Visible = status;
        this.btnSave.Visible = status;
    }
    private void fillGVList()
    {
        Result rst = SRTB.GetAllRecords();
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            else
            {
                gvList.DataSource = rst.ResultSet.Tables[0];
                gvList.DataBind();
            }
        }
        else 
        {
            lblError.Text = rst.Message.ToString();
        }
    }
    private void ClearValues()
    {
        txtTermsConditions.Text = "";
        chkIsActive.Checked = true;
        btnSave.Text = "Save";
        gvList.SelectedIndex = -1;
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
    protected void Page_Load(object sender, EventArgs e)
    {
        SRTB = new SetupRFQTermsBO();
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
            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
            {
                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == true)
                //User have canPrepare rights
                {
                    setEnableControls(true);
                    fillGVList();
                }
                else
                {
                    setEnableControls(false);
                }
            }
            else
            {
                Alert.Show("You aren't allowed to access the page!");
                Response.Redirect("~/default.aspx", true);
            }
        }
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
                if (btnSave.Text == "Save")
                {
                    _RetVal = SRTB.InsertRecord(txtTermsConditions.Text, chkIsActive.Checked, AppUtility.GetEmployeeID, DateTime.Now);
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1].ToString();
                    }
                    else
                    {
                        lblError.Text = "Record has been saved successfully!";
                        ClearValues();
                        fillGVList();
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    _RetVal = SRTB.UpdateRecord(int.Parse(hdnRFQTermID.Value), txtTermsConditions.Text, chkIsActive.Checked, AppUtility.GetEmployeeID, DateTime.Now);
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1].ToString();
                    }
                    else
                    {
                        lblError.Text = "Record has been saved successfully!";
                        ClearValues();
                        fillGVList();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearValues();
        fillGVList();
    }
    protected void gvList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            int row = int.Parse(e.CommandArgument.ToString());
            hdnRFQTermID.Value = gvList.DataKeys[row].Values[0].ToString();
            txtTermsConditions.Text = gvList.Rows[row].Cells[1].Text.Trim();
            chkIsActive.Checked = Convert.ToBoolean(gvList.Rows[row].Cells[2].Text.Trim() == "Yes" ? "True" : "False");
            btnSave.Text = "Update";
        }

    }
}
