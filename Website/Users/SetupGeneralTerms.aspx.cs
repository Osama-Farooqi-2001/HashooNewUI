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
public partial class Users_SetupGeneralTerms : System.Web.UI.Page
{
    #region Declaration

    int SOFFormID = 310;
    private GeneralTermBAL GTB;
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
            GTB = new GeneralTermBAL();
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
        Result rst = GTB.GetALLGeneralTermData();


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
                    string Term = txtTerm.Text.Trim();
                    string Description = TextDescription.Text.Trim();
                    bool Active = chkIsActive.Checked;
                    bool Default = chkbx_Default.Checked;

                    rst = GTB.SetupGeneralTermSaveRecord(Term, Description, Active, User.Identity.Name, Default);
                    if ((bool)rst.IsSuccessful)
                    {                        
                        this.clearFields();
                        lblError.Text = "Record has been saved successfully.";
                    }
                    else
                    {
                        lblError.Text = rst.Message.ToString();
                    }
                }
                else
                {
                    string Term = txtTerm.Text.Trim();
                    string Description = TextDescription.Text.Trim();
                    bool Active = chkIsActive.Checked;
                    bool Default = chkbx_Default.Checked;

                    rst = GTB.SetupGeneralTermUpdateRecord(Convert.ToInt32(ID.Value), Term, Description, Active, User.Identity.Name, Default);
                    if ((bool)rst.IsSuccessful)
                    {
                        this.clearFields();
                        lblError.Text = "Record has been updated successfully.";
                    }
                    else
                    {
                        lblError.Text = rst.Message.ToString();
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
        txtTerm.Text = string.Empty;
        TextDescription.Text = string.Empty;
        chkIsActive.Checked = true;
        chkbx_Default.Checked = false;
        btnSubmit.Text = "Save";
        this.LoadData();
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            lblError.Text = string.Empty;
            int row = int.Parse(e.CommandArgument.ToString());
            ID.Value = GridView1.Rows[row].Cells[1].Text.Trim();
            txtTerm.Text = GridView1.Rows[row].Cells[2].Text.Trim();
            TextDescription.Text = GridView1.Rows[row].Cells[3].Text.Trim() == "" || GridView1.Rows[row].Cells[3].Text.Trim() == "&nbsp;" ? "" : GridView1.Rows[row].Cells[3].Text.Trim();
            chkbx_Default.Checked = Convert.ToBoolean(GridView1.Rows[row].Cells[4].Text.Trim() == "Yes" ? "True" : "False");
            chkIsActive.Checked = Convert.ToBoolean(GridView1.Rows[row].Cells[5].Text.Trim() == "Yes" ? "True" : "False");
            btnSubmit.Text = "Update";
        }
    }


}