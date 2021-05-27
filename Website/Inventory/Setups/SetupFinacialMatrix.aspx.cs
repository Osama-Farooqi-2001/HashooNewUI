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

public partial class SetupFinacialMatrix : System.Web.UI.Page
{

    #region declaration
    //set form ID and Declare object of business class
    int FormID = 197;
    private SetupFinacialMatrixBO _objData;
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
                ddlFinancialHeadID.DataSource = rst.ResultSet.Tables[0];
                ddlFinancialHeadID.DataValueField = "Financial_Head_ID";
                ddlFinancialHeadID.DataTextField = "Financial_Head";
                ddlFinancialHeadID.DataBind();
                ddlFinancialHeadID.Items.Insert(0, new ListItem("--Select--", ""));

                ddlLevel.DataSource = rst.ResultSet.Tables[1];
                ddlLevel.DataValueField = "F_level";
                ddlLevel.DataTextField = "F_level";
                ddlLevel.DataBind();
                ddlLevel.Items.Insert(0, new ListItem("--Select--", ""));
            }

        public void clearFeild()
        {
            ddlLevel.SelectedIndex = -1;
            ddlFinancialHeadID.SelectedIndex = -1;
            txtLimitAmount.Text = string.Empty;
            txtFinancialMatrixID.Text = string.Empty;
            btnSave.Text = "Save";
            gvFinacialMatrix.SelectedIndex = -1;
        }
        public void fillGrid()
        {
            Result rst = new Result();
            rst = _objData.GetMasterData();
            gvFinacialMatrix.DataSource = rst.ResultSet;
            gvFinacialMatrix.DataBind();

        }

    #endregion

    #region Events
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                _objData = new SetupFinacialMatrixBO();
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
            if(btnSave.Text == "Save")
            {
                _objData.Financial_Head_ID = Convert.ToInt64(ddlFinancialHeadID.SelectedValue);
                _objData.Limit_Amount = Convert.ToDecimal(txtLimitAmount.Text);
                _objData.F_Level= ddlLevel.SelectedValue;
                _objData.PreparedBy= Convert.ToInt32( AppUtility.GetEmployeeID);
                _objData.PreparedDate= DateTime.Now;
                _objData.InsertRecord();
                clearFeild();
            }
            else if (btnSave.Text == "Update")
            {
                _objData.Financial_Matrix_ID = Convert.ToInt32(txtFinancialMatrixID.Text);
                _objData.Financial_Head_ID = Convert.ToInt64(ddlFinancialHeadID.SelectedValue);
                _objData.Limit_Amount = Convert.ToDecimal(txtLimitAmount.Text);
                _objData.F_Level = ddlLevel.SelectedValue;
                _objData.ModifyBy = Convert.ToInt32(AppUtility.GetEmployeeID);
                _objData.ModifyDate = DateTime.Now;
                _objData.UpdateRecord();
                clearFeild();
            }
            fillGrid();
        }
        protected void gvFinacialMatrix_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvFinacialMatrix.SelectedRow;
            try
            {
                this.txtFinancialMatrixID.Text = row.Cells[1].Text;
                this.ddlFinancialHeadID.SelectedValue = row.Cells[2].Text.Trim();
                this.ddlLevel.SelectedValue = row.Cells[4].Text.Trim();
                this.txtLimitAmount.Text = row.Cells[5].Text.Trim();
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