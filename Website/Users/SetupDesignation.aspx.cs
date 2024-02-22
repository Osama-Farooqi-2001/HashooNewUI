using Inventory.InventoryBOL;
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
public partial class Users_SetupDesignation : System.Web.UI.Page
{
    #region Declaration

    int SOFFormID = 416;
    private SetupDesignationBO SDBO;
    
    #endregion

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
        if (SDBO == null)
        {
            SDBO = new SetupDesignationBO();
            if (!Page.IsPostBack)
            {

                if (UserRights == null)
                {

                    LoginBusinessObject userBO = new LoginBusinessObject();
                    Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOFFormID);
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
                if (!UtilityMethods.IsRightAllowed(UserRights, SOFFormID, "CanView"))
                {
                    Alert.Show("You aren't allowed to access the page!");
                    Response.Redirect("../default.aspx", true);
                }
                this.LoadData();

            }

        }

    }

    protected void LoadData()
    {
        Result rst = SDBO.GetAllRecords();


        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables[0].Rows.Count > 0)
            {
                GridView1.DataSource = rst.ResultSet.Tables[0];
                GridView1.DataBind();

            }
            else
            {
                GridView1.EmptyDataText = "Data Not Found!";
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }
        else
        {
            lblError.Visible = true;
            lblError.Text = rst.Message.ToString();
        }

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        clearFields();
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        string rst;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSubmit.Text == "Save")
                {
                    rst = SDBO.InsertRecords(txtDesignation.Text, User.Identity.Name);
                    if (rst.Contains("success"))
                    {                        
                        this.clearFields();
                        lblError.Text = "Record has been saved successfully.";
                    }
                    else
                    {
                        lblError.Text = rst;
                    }
                }
                else
                {
                    rst = SDBO.UpdateRecords(Convert.ToInt32(hdnF_Code.Value),txtDesignation.Text, User.Identity.Name);
                    if (rst.Contains("success"))
                    {
                        this.clearFields();
                        lblError.Text = "Record has been saved successfully.";
                    }
                    else
                    {
                        lblError.Text = rst;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    private void clearFields()
    {
        lblError.Text = string.Empty;
        hdnF_Code.Value = string.Empty;
        txtDesignation.Text = string.Empty;
        btnSubmit.Text = "Save";
        this.LoadData();
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblError.Text = string.Empty;
            int row = int.Parse(e.CommandArgument.ToString());
            hdnF_Code.Value = GridView1.Rows[row].Cells[2].Text.Trim();
            txtDesignation.Text = GridView1.Rows[row].Cells[3].Text.Trim();
            btnSubmit.Text = "Update";
        }
    }


}