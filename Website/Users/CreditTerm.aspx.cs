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
using Procurement_Lib.BAL;

public partial class Users_CreditTerm : System.Web.UI.Page
{
    #region declaration
    int SOFFormID = 311;
    private CreditTermBAL GTB;

    private clsSetup _cls;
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
        if (_cls == null)
        {
            GTB = new CreditTermBAL();
            _cls = new clsSetup();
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
        Result rst = GTB.GetALLCreditTermData();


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
        Result rst;
        try
        {
            if (Page.IsValid == true)
            {
                Page.Validate();
                if (btnSubmit.Text == "Save")
                {
                    string Term = txtDays.Text.Trim();
                    string Description = TextDescription.Text.Trim();
                    
                    rst = GTB.SetupGeneralTermSaveRecord(Term, Description, User.Identity.Name);
                    if ((bool)rst.IsSuccessful)
                    {                        
                        this.clearFields();
                        lblError.Text = "Record has been saved successfully.";
                    }
                }
                else
                {
                    string Term = txtDays.Text.Trim();
                    string Description = TextDescription.Text.Trim();
                  
                    rst = GTB.SetupGeneralTermUpdateRecord(Convert.ToInt32(ID.Value), Term, Description, User.Identity.Name);
                    if ((bool)rst.IsSuccessful)
                    {                        
                        this.clearFields();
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

    private void clearFields()
    {
        lblError.Text = string.Empty;
        txtDays.Text = string.Empty;
        TextDescription.Text = string.Empty;
        btnSubmit.Text = "Save";
        this.LoadData();
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            int row = int.Parse(e.CommandArgument.ToString());
            ID.Value = GridView1.Rows[row].Cells[1].Text.Trim();
            txtDays.Text = GridView1.Rows[row].Cells[2].Text.Trim();
            TextDescription.Text = GridView1.Rows[row].Cells[3].Text.Trim() == "&nbsp;" ? "" : GridView1.Rows[row].Cells[3].Text.Trim();
            btnSubmit.Text = "Update";
        }
    }
}