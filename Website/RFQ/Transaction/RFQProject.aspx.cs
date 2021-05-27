using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using RFQ.BAL.Transaction;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;

public partial class RFQ_Setups_RFQProject : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 365;
    private SetupRFQProjectBO SRPBO;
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

    #region "Procedures"
    private void setEnableControls(Boolean status)
    {
        this.txtProjectDescription.ReadOnly = !status;
        this.txtProjectTitle.Enabled = status;
        this.btnSave.Visible = status;
    }

    private void loadRFQData(DataSet ds)
    {
        hdnProjectID.Value = ds.Tables[0].Rows[0]["Project_ID"].ToString();
        txtProjectTitle.Text = ds.Tables[0].Rows[0]["Project_Title"].ToString();
        txtProjectDescription.Text = ds.Tables[0].Rows[0]["Project_Description"].ToString();
        chkisactive.Checked = Convert.ToBoolean(ds.Tables[0].Rows[0]["Is_Active"]);
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        SRPBO = new SetupRFQProjectBO();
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
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                     
                    }
                }
            }
            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
            {
                setEnableControls(false);
                if (Request.QueryString["OperationMode"] == "Add")
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare") == true)
                    {
                        setEnableControls(true);
                        chkisactive.Visible = false;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
                else if (Request.QueryString["OperationMode"] == "Edit")
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                    {
                        Result rst = new Result();
                        setEnableControls(false);
                       // int ProjectID = int.Parse(Request.QueryString["ProjectID"]);
                        int ProjectID = Convert.ToInt32(Session["ProjectID"]);
                        rst = SRPBO.GetRFQProjectData(ProjectID);
                        loadRFQData(rst.ResultSet);
                        btnEdit.Visible = true;
                    }
                    else
                    {
                     
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../RFQProjectList.aspx';", true);
                        
                    }
                }
                else
                {
                 
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
              
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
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
                    _RetVal = SRPBO.InsertRecord(txtProjectTitle.Text, txtProjectDescription.Text, AppUtility.GetEmployeeID, DateTime.Now);
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1].ToString();
                    }
                    else
                    {
                        lblError.Text = "Record has been saved successfully!";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Project has been saved successfully! '); window.location.href='../../RFQ/Transaction/RFQProjectList.aspx'", true);
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    _RetVal = SRPBO.UpdateRecord(int.Parse(hdnProjectID.Value), txtProjectTitle.Text, txtProjectDescription.Text, AppUtility.GetEmployeeID, DateTime.Now,chkisactive.Checked);
                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1].ToString();
                    }
                    else
                    {
                        //lblError.Text = "Record has been saved successfully!";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The Project has been updated successfully! '); window.location.href='../../RFQ/Transaction/RFQProjectList.aspx'", true);
                    }
                }
            }
           
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (btnEdit.Text == "Cancel")
        {
            Response.Redirect("../../RFQ/Transaction/RFQProjectList.aspx");
            //btnEdit.Text = "Edit";
            //btnSave.Visible = false;
        }
        else if (btnEdit.Text == "Edit")
        {
            btnEdit.Text = "Cancel";
            setEnableControls(true);
            btnSave.Text = "Update";
        }
    }
    #endregion
}