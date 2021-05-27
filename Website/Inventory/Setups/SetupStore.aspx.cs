using InventoryData.BLL;
using Modules.Common;
using Security.SecurityBOL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Inventory_Setups_Setup_Store : System.Web.UI.Page
{
    #region Declaration
    int FormID = 171;
    private SetupStoreBO stpStore;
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

    public DataTable InventoryUserRights
    {
        get
        {
            return (DataTable)ViewState["InventoryUserRights"];
        }
        set
        {
            ViewState["InventoryUserRights"] = value;
        }
    }

    private void FillCategory1(int Mode, int Warehouse_Id)
    {
        stpStore = new SetupStoreBO();
        Result rst = stpStore.GetCategory1Data(Mode, Warehouse_Id);
        cblCategoryList.DataSource = rst.ResultSet.Tables[0];
        cblCategoryList.DataTextField = "Category_Name";
        cblCategoryList.DataValueField = "Category_ID";
        cblCategoryList.DataBind();
    }

    private void FillProperty()
    {
        stpStore = new SetupStoreBO();
        Result rst = stpStore.GetPropertyData(Convert.ToInt32(AppUtility.SelectedCompanyID));
        ddlProperty.DataSource = rst.ResultSet.Tables[0];
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("--Select---", "0"));
    }

    private void fillGridView1(string _strFilter)
    {
        Result rst = stpStore.GetALLListData(_strFilter);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            this.GridView1.Visible = true;
            this.GridView1.DataSource = rst.ResultSet.Tables[0];
            this.GridView1.DataBind();

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    private void txtClear()
    {
        txtWarehouseID.ReadOnly = true;
        txtCategory1.Text = "";
        txtWarehouseID.Text = "";
        txtWarehouseName.Text = "";
        txtAddress1.Text = "";
        txtAddress2.Text = "";
        txtAddress3.Text = "";
        txtPhone.Text = "";
        txtFax.Text = "";
        lblError.Text = "";
        this.chkbx_IsActive.Checked = true;
        ddlProperty.SelectedIndex = 0;
        btnSave.Text = "Save";
        cblCategoryList.ClearSelection();
    }

    #endregion

    #region Events
    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }

    }

    private void Page_Load(object sender, System.EventArgs e)
    {
        stpStore = new SetupStoreBO();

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

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == false)
            {
                Response.Redirect("~/default.aspx", true);
            }

            FillCategory1(0, 0);
            FillProperty();
            fillGridView1("");
        }
    }

    protected void cblCategoryList_TextChanged(object sender, EventArgs e)
    {
        List<string> values = new List<string>();
        List<string> stringval = new List<string>();
        for (int crt = 0; crt <= cblCategoryList.Items.Count - 1; crt++)
        {
            if (cblCategoryList.Items[crt].Selected)
            {
                values.Add(cblCategoryList.Items[crt].Text);
                stringval.Add(cblCategoryList.Items[crt].Value);
            }
        }
        string Temp = string.Join(",", stringval.ToArray());
        string str = string.Join(",", values.ToArray());
        txtCategory1.Text = str;
        txtCategoryValues.Text = Temp;
    }

    protected void btnSave_Click(object sender, System.EventArgs e)
    {
        Result rst;
        try
        {
            Page.Validate();
            if (Page.IsValid == true)
            {
                if (btnSave.Text == "Save")
                {
                    lblError.Text = "";
                    stpStore.Warehouse_Name = txtWarehouseName.Text.Trim();
                    stpStore.Address1 = txtAddress1.Text.Trim();
                    stpStore.Address2 = txtAddress2.Text.Trim();
                    stpStore.Address3 = txtAddress3.Text.Trim();
                    stpStore.Phone_No = txtPhone.Text.Trim();
                    stpStore.Fax_no = txtFax.Text.Trim();
                    stpStore.Category_ID = txtCategoryValues.Text;
                    stpStore.BranchId = Convert.ToInt32(ddlProperty.SelectedItem.Value);
                    stpStore.User_Name = AppUtility.GetEmployeeID.ToString();
                    stpStore.IsActive = chkbx_IsActive.Checked;
                    rst = stpStore.InsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        fillGridView1("");
                        txtClear();
                        lblError.Text = "Record has been saved successfully.";
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    lblError.Text = "";
                    stpStore.Warehouse_ID = Convert.ToInt32(txtWarehouseID.Text.Trim());
                    stpStore.Warehouse_Name = txtWarehouseName.Text.Trim();
                    stpStore.Address1 = txtAddress1.Text.Trim();
                    stpStore.Address2 = txtAddress2.Text.Trim();
                    stpStore.Address3 = txtAddress3.Text.Trim();
                    stpStore.Phone_No = txtPhone.Text.Trim();
                    stpStore.Fax_no = txtFax.Text.Trim();
                    stpStore.BranchId = Convert.ToInt32(ddlProperty.SelectedItem.Value);
                    stpStore.Category_ID = txtCategoryValues.Text;
                    stpStore.User_Name = AppUtility.GetEmployeeID.ToString();
                    stpStore.IsActive = chkbx_IsActive.Checked;
                    rst = stpStore.UpdateRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        fillGridView1("");
                        txtClear();
                        lblError.Text = "Record has been updated successfully.";
                    }
                    btnSave.Text = "Save";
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

    protected void btnReset_Click(object sender, System.EventArgs e)
    {
        txtClear();
        rfvAddress.Text = string.Empty;
        rfvCategory.Text = string.Empty;
        rfvWarehouse.Text = string.Empty;
    }

    protected void btnFind_Click(object sender, System.EventArgs e)
    {
        fillGridView1(txtFind.Text.Trim());
    }

    protected void GridView1_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        stpStore = new SetupStoreBO();
        lblError.Text = string.Empty;
        GridViewRow row = GridView1.SelectedRow;

        this.txtWarehouseID.Text = row.Cells[1].Text;

        this.txtWarehouseName.Text = row.Cells[2].Text.Trim();

        this.ddlProperty.SelectedValue = row.Cells[9].Text.Trim() == "&nbsp;" || row.Cells[9].Text.Trim() == null ? "0" : row.Cells[9].Text.Trim();

        this.txtAddress1.Text = row.Cells[4].Text.Trim();

        this.txtAddress2.Text = row.Cells[5].Text.Trim() == "&nbsp;" ? "" : row.Cells[5].Text.Trim();

        this.txtAddress3.Text = row.Cells[6].Text.Trim() == "&nbsp;" ? "" : row.Cells[6].Text.Trim(); ;

        this.txtPhone.Text = row.Cells[7].Text.Trim() == "&nbsp;" ? "" : row.Cells[7].Text.Trim(); ;

        this.txtFax.Text = row.Cells[8].Text.Trim() == "&nbsp;" ? "" : row.Cells[8].Text.Trim(); ;

        this.chkbx_IsActive.Checked = row.Cells[14].Text.Trim() == "Yes" ? true : false;
        btnSave.Text = "Update";
        Result rst = stpStore.GetCategory1Data(1, Convert.ToInt32(this.txtWarehouseID.Text));
        List<int> Values = new List<int>();
        List<string> ValuesString = new List<string>();

        string a = rst.ResultSet.Tables[0].Rows[0]["Mode"].ToString();

        for (int i = 0; i < rst.ResultSet.Tables[0].Rows.Count; i++)
        {
            if (a == "1")
            {
                Values.Add(Convert.ToInt32(rst.ResultSet.Tables[0].Rows[i]["Category_ID"]));
                ValuesString.Add(rst.ResultSet.Tables[0].Rows[i]["Category_Name"].ToString());
                cblCategoryList.Items[i].Selected = true;
            }
            else
            {
                cblCategoryList.Items[i].Selected = false;
            }
        }

        string str = string.Join(",", ValuesString.ToArray());
        string intVal = string.Join(",", Values.ToArray());
        txtCategory1.Text = str;
        txtCategoryValues.Text = intVal;
        ViewState["RecFound"] = "1";
        this.lblError.Text = "";
    }

    #endregion
}