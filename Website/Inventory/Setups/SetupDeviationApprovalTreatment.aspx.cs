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

public partial class SetupFinacialMatrix : System.Web.UI.Page
{

    #region declaration
    //set form ID and Declare object of business class
    int FormID = 266;
    private SetupDeviationApprovalTreatmentBO _objData;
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
        ddlMinimumGradeAbbr.DataSource = rst.ResultSet.Tables[0];
        ddlMinimumGradeAbbr.DataValueField = "Grade_ID";
        ddlMinimumGradeAbbr.DataTextField = "Abbreviation";
        ddlMinimumGradeAbbr.DataBind();
        ddlMinimumGradeAbbr.Items.Insert(0, new ListItem("--Select--", ""));

        ddlApprover1FLevel.DataSource = rst.ResultSet.Tables[1];
        ddlApprover1FLevel.DataValueField = "F_Level";
        ddlApprover1FLevel.DataTextField = "F_Level";
        ddlApprover1FLevel.DataBind();
        ddlApprover1FLevel.Items.Insert(0, new ListItem("--Select--", ""));

        ddlApprover2Designation.DataSource = rst.ResultSet.Tables[2];
        ddlApprover2Designation.DataValueField = "Designation";
        ddlApprover2Designation.DataTextField = "Designation";
        ddlApprover2Designation.DataBind();
        ddlApprover2Designation.Items.Insert(0, new ListItem("--Select--", ""));

        Session["ItemList"] = rst.ResultSet.Tables[3];

    }

    public void clearFeild()
    {
        ddlApprover1FLevel.SelectedIndex = -1;
        ddlApprover2Designation.SelectedIndex = -1;
        ddlMinimumGradeAbbr.SelectedIndex = -1;
        txtDeviationApprovalID.Text = string.Empty;
        txtExceptionalItemID.Text = string.Empty;
        btnSave.Text = "Save";
        gvDeviationApprovalTreatment.SelectedIndex = -1;
    }
    public void fillGrid()
    {
        Result rst = new Result();
        rst = _objData.GetMasterData();
        gvDeviationApprovalTreatment.DataSource = rst.ResultSet;
        gvDeviationApprovalTreatment.DataBind();
        //gvDeviationApprovalTreatment.Columns[0].Visible = false;
        //gvDeviationApprovalTreatment.Columns[3].Visible = false;
    }

    #endregion

    #region Events
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            _objData = new SetupDeviationApprovalTreatmentBO();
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
            _objData.Approver1_F_Level = ddlApprover1FLevel.SelectedValue;
            _objData.Approver2_Designation= ddlApprover2Designation.SelectedValue;
            _objData.Minimum_Grade_Abbr = ddlMinimumGradeAbbr.SelectedValue;
            _objData.Exceptional_Item_ID = txtExceptionalItemID.Text.Trim();

            _objData.PreparedBy = Convert.ToInt32(AppUtility.GetEmployeeID);
            _objData.PreparedDate = DateTime.Now;
            _objData.InsertRecord();
            clearFeild();
        }
        else if (btnSave.Text == "Update")
        {
            _objData.Deviation_Approval_ID = Convert.ToInt32(txtDeviationApprovalID.Text);
            _objData.Approver1_F_Level = ddlApprover1FLevel.SelectedValue;
            _objData.Approver2_Designation = ddlApprover2Designation.SelectedValue;
            _objData.Minimum_Grade_Abbr = ddlMinimumGradeAbbr.SelectedValue;
            _objData.Exceptional_Item_ID = txtExceptionalItemID.Text.Trim();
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
            this.txtDeviationApprovalID.Text = row.Cells[1].Text;
            this.txtExceptionalItemID.Text = row.Cells[2].Text.Trim();
            this.ddlMinimumGradeAbbr.SelectedValue = row.Cells[4].Text.Trim();
            this.ddlApprover1FLevel.SelectedValue = row.Cells[6].Text;
            this.ddlApprover2Designation.SelectedValue = row.Cells[7].Text;   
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

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;

        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name like  '%" + prefixText + "%' OR Item_ID Like '%" + prefixText + "%'";
            dv.Sort = "Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " ---  " + dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }


    #endregion

}