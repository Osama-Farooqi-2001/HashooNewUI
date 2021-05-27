using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.Web.Services;

public partial class SetupSrManagementApprovalTreatment : System.Web.UI.Page
{

    #region declaration
    //set form ID and Declare object of business class
    int FormID = 267;
    private SetupSrManagementApprovalTreatmentBO _objData;
    #endregion

    #region Methods
    //Property for load All user rigths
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

    //function to fill all startup data
    public void LoadStartupData()
    {
        Result rst = _objData.GetStartUpData();

        ddlFunctionalTitle.DataSource = rst.ResultSet.Tables[0];
        ddlFunctionalTitle.DataValueField = "Designation";
        ddlFunctionalTitle.DataTextField = "Designation";
        ddlFunctionalTitle.DataBind();
        ddlFunctionalTitle.Items.Insert(0, new ListItem("--Select--", ""));

        ddlApproverFunctionalTitle.DataSource = rst.ResultSet.Tables[0];
        ddlApproverFunctionalTitle.DataValueField = "Designation";
        ddlApproverFunctionalTitle.DataTextField = "Designation";
        ddlApproverFunctionalTitle.DataBind();
        ddlApproverFunctionalTitle.Items.Insert(0, new ListItem("--Select--", ""));
    }

    public void clearFeild()
    {
        ddlApproverFunctionalTitle.SelectedIndex = -1;
        ddlFunctionalTitle.SelectedIndex = -1;
        txtSrManagementID.Text = string.Empty;
        btnSave.Text = "Save";
        gvDeviationApprovalTreatment.SelectedIndex = -1;
    }
    public void fillGrid()
    {
        Result rst = new Result();
        rst = _objData.GetMasterData();
        gvDeviationApprovalTreatment.DataSource = rst.ResultSet;
        gvDeviationApprovalTreatment.DataBind();

    }

    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            _objData = new SetupSrManagementApprovalTreatmentBO();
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
                            Response.Redirect("../default.aspx", true);
                        }
                    }
                }
                if (!UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView"))
                {
                    Alert.Show("You aren't allowed to access the page!");
                    Response.Redirect("../default.aspx", true);
                }

                //if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanPrepare"))
                //{

                //}
                //else
                //{
                //    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a Indent!')</Script>");
                //    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>");
                //}
                LoadStartupData();
                fillGrid();
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (btnSave.Text == "Save")
        {
            _objData.Order_For_Designation = ddlFunctionalTitle.SelectedValue;
            _objData.Approver_Designation = ddlApproverFunctionalTitle.SelectedValue;
            _objData.PreparedBy = Convert.ToInt32(AppUtility.GetEmployeeID);
            _objData.PreparedDate = DateTime.Now;
            _objData.InsertRecord();
            clearFeild();
        }
        else if (btnSave.Text == "Update")
        {
            _objData.ID = Convert.ToInt32(txtSrManagementID.Text);            
            _objData.Order_For_Designation = ddlFunctionalTitle.SelectedValue;
            _objData.Approver_Designation = ddlApproverFunctionalTitle.SelectedValue;
            _objData.ModifyBy = Convert.ToInt32(AppUtility.GetEmployeeID);
            _objData.ModifyDate = DateTime.Now;
            _objData.UpdateRecord();
            clearFeild();
        }
       fillGrid();
    }
    protected void gvDeviationApprovalTreatment_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow row = gvDeviationApprovalTreatment.SelectedRow;
        try
        {
            this.txtSrManagementID.Text = row.Cells[1].Text;
            this.ddlApproverFunctionalTitle.SelectedValue = row.Cells[3].Text;
            this.ddlFunctionalTitle.SelectedValue = row.Cells[2].Text;

            

            btnSave.Text = "Update";

        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        clearFeild();
    }

    #endregion

}