using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Procurement_Lib.BAL;
using System.IO;
using EMP_Service;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using Security.SecurityBOL;

public partial class PRTrackingScreen : System.Web.UI.Page
{
    #region "Declaration"
    int FORMID = 308;
    private TrackingScreenBAL objTrack;
    private int pageSize = 30;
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

    private void ClearFields()
    {
        gvList.DataSource = null;
        gvList.DataBind();
        gvList.Visible = false;

        txtPRID.Text = string.Empty;
        txtPRIDFirlter.Text = string.Empty;
        txtSRNo.Text = string.Empty;
        txtSRNOFilter.Text = string.Empty;
        txtComment.Text = string.Empty;
        txtFromDate.Text = string.Empty;
        txtToDate.Text = string.Empty;
        lblError.Text = string.Empty;
        btnSave.Text = "Save";
    }

    private void setEnableControls(Boolean status)
    {
        //Search disable
        txtPRID.ReadOnly = !status;
        txtSRNo.ReadOnly = !status;
        //  lblSupNam.Visible = true;
        txtComment.ReadOnly = !status;
        btnReset.Visible = status;
        btnSave.Visible = status;
    }



    private void LoadData()
    {
        objTrack = new TrackingScreenBAL();
        string sDate = null;
        string eDate = null;

        if (this.txtFromDate.Text.Trim() != string.Empty)
        {
            try
            {
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(txtFromDate.Text).ToString()).ToString();

            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;

            }
        }
        if (this.txtToDate.Text.Trim() != string.Empty)
        {
            try
            {
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text).ToString()).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        Result rst = objTrack.SelectAllRecords(
            txtPRIDFirlter.Text == null ? null : txtPRIDFirlter.Text,
            txtSRNOFilter.Text == null ? null : txtSRNOFilter.Text,
            sDate == null ? null : sDate,
            eDate == null ? null : eDate
            );
        //Convert.ToInt32(ViewState["startRowIndex"].ToString()),
        //pageSize,
        //sDate == null ? null : sDate,
        //eDate == null ? null : eDate

        //);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                this.gvList.Visible = true;
                this.gvList.DataSource = rst.ResultSet.Tables[0];
                this.gvList.DataBind();

                this.lblError.Text = "";
            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    #endregion

    #region Methods
    protected void Page_Load(object sender, EventArgs e)
    {
        objTrack = new TrackingScreenBAL();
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
            //UtilityMethods method is used for to check if user have below rights
            //User rights,Form id,View
            //If not then user redirect to default page...
            if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanView") == true)
            {
                if (UtilityMethods.IsRightAllowed(UserRights, FORMID, "CanPrepare") == true)
                //User have canPrepare rights
                {
                    this.setEnableControls(true);

                }
                else
                {
                    this.setEnableControls(false);
                }
            }
            else
            {
                Response.Redirect("~/default.aspx", true);
            }

        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        objTrack = new TrackingScreenBAL();
        string CurrentUserId = AppUtility.GetEmployeeID;
        string[] _ReturnValue = null;
        string _RetVal = null;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSave.Text == "Save")
                {

                    //hdnFCode.Value = ddlDesignation.SelectedValue.Split(splitChar, System.StringSplitOptions.None)[1].Trim();
                    objTrack.PR_ID = txtPRID.Text;
                    objTrack.SR_No = txtSRNo.Text;
                    objTrack.Comments = txtComment.Text;
                    objTrack.CreatedBy = CurrentUserId;
                    objTrack.CreatedDate = DateTime.Now;
                    //            SEPB.InsertRecord();
                    _RetVal = objTrack.InsertRecord();

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1];
                    }
                    else
                    {
                        lblError.Text = "Record saved successfully!";
                        ClearFields();
                    }
                }
                else if (btnSave.Text == "Update")
                {

                    objTrack.Tracking_ID = int.Parse(hdnTrackingID.Value);
                    objTrack.PR_ID = txtPRID.Text;
                    objTrack.SR_No = txtSRNo.Text;
                    objTrack.Comments = txtComment.Text;
                    _RetVal = objTrack.UpdateRecord();

                    _ReturnValue = _RetVal.Split(';');
                    if (_ReturnValue[0] == "0")
                    {
                        lblError.Text = _ReturnValue[1];
                    }
                    else
                    {
                        lblError.Text = "Record updated successfully!";
                        ClearFields();
                        //LoadData(this.txtFind.Text.Trim());
                        //           LoadData(this.txtFind.Text.Trim(), this.txtUserEmail.Text.Trim(), this.txtEmployeeName.Text.Trim(), this.txtUsername.Text.Trim());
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
    protected void btnView_Click(object sender, System.EventArgs e)
    {
        LoadData();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFields();
        gvList.SelectedIndex = -1;
        btnSave.Text = "Save";
    }
    protected void gvList_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow row = gvList.SelectedRow;
        this.hdnTrackingID.Value = row.Cells[1].Text;
        string PRID = (row.FindControl("lnkPRID") as HyperLink).Text;
        this.txtPRID.Text = PRID;
        this.txtSRNo.Text = row.Cells[3].Text;
        this.txtComment.Text = row.Cells[4].Text.Trim();
        this.btnSave.Text = "Update";
    }

    //Below code is commented due to golive activity. So no new activity placed.

    // For bypassing the SSL Error
    public static void BypassCertificateError()
    {
        //ServicePointManager.ServerCertificateValidationCallback +=

        //    delegate(
        //        Object sender1,
        //        X509Certificate certificate,
        //        X509Chain chain,
        //        SslPolicyErrors sslPolicyErrors)
        //    {
        //        return true;
        //    };
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3;
        // allows for validation of SSL conversations
        ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
    }


    //}


    #endregion
}