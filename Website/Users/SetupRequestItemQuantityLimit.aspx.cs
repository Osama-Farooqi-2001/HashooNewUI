using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Modules.Common;
using SecurityCS.BAL;
using Security.SecurityBOL;

public partial class Users_SetupRequestItemQuantityLimit : System.Web.UI.Page
{
    #region "Declaration"
    RequestItemQtyLimitBO RIQLBO;
    Int32 FormID = 301;
    #endregion

    #region "Procedure"
    private DataTable UserRights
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

    private void LoadStartUpData()
    {
        Result rst = RIQLBO.RIQL_StartUpData();
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                ddlItem.DataSource = rst.ResultSet.Tables[0];
                ddlItem.DataValueField = "category_id";
                ddlItem.DataTextField = "Category_Name";
                ddlItem.DataBind();
                ddlItem.Items.Insert(0, new ListItem("Select", "0"));

                this.GridView1.Visible = true;
                this.GridView1.DataSource = rst.ResultSet.Tables[1];
                this.GridView1.DataBind();
            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    private void ClearFeilds()
    {
        hdnCategoryID.Value = "";
        ddlItem.SelectedIndex = 0;
        txtMaxQty.Text = "";
        btnSave.Text = "Save";
        chkIsActive.Checked = true;
        GridView1.SelectedIndex = -1;
    }

    private void fillGVList()
    {
        Result rst = RIQLBO.RIQL_StartUpData();
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }

            this.GridView1.Visible = true;
            this.GridView1.DataSource = rst.ResultSet.Tables[1];
            this.GridView1.DataBind();

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    #endregion

    #region "Web Methods"
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        RIQLBO = new RequestItemQtyLimitBO();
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
            //UtilityMethods method is used for to check if user have below rights
            //User rights,Form id,View
            //If not then user redirect to default page...
            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            this.LoadStartUpData();
        }
    }
    protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            Result rst;
            if(btnSave.Text == "Save"){
                rst = RIQLBO.InsertData(Convert.ToInt64(ddlItem.SelectedValue), Convert.ToInt64(txtMaxQty.Text.Trim()),User.Identity.Name,chkIsActive.Checked);
                if ((bool)rst.IsSuccessful){
                    ClearFeilds();
                    fillGVList();
                }
                else {
                    lblError.Text = rst.Message.ToString();
                }
            }
            else if(btnSave.Text == "Update"){
                rst = RIQLBO.UpdateData(Convert.ToInt64(hdnCategoryID.Value.Trim()), Convert.ToInt64(ddlItem.SelectedValue), Convert.ToInt64(txtMaxQty.Text.Trim()), User.Identity.Name, chkIsActive.Checked);
                if ((bool)rst.IsSuccessful)
                {
                    ClearFeilds();
                    fillGVList();
                }
                else
                {
                    lblError.Text = rst.Message.ToString();
                }
            }
        }
        catch (Exception)
        {
            
            throw;
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        ClearFeilds();
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        var row = GridView1.SelectedRow;
        hdnCategoryID.Value = row.Cells[1].Text;
        ddlItem.SelectedValue = row.Cells[1].Text;
        txtMaxQty.Text = row.Cells[4].Text;
        chkIsActive.Checked = row.Cells[5].Text.Trim().Equals("True") ? true:false;
        //Me.ddlUserID.SelectedValue = row.Cells[1].Text;
        btnSave.Text = "Update";
    }
    #endregion
}