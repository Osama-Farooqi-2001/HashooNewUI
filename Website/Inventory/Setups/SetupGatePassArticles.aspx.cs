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

public partial class Inventory_Setups_Setup_GatePass_Articles : System.Web.UI.Page
{
    #region Declaration
    int FormID = 410;
    private GatePassBO GatePassBO;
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

    private void LoadStartupData()
    {
        Result rst = GatePassBO.GetSetupStartUpData(User.Identity.Name);

        ddlMajorGroup.DataSource = rst.ResultSet.Tables[0];
        ddlMajorGroup.DataValueField = "Category_ID";
        ddlMajorGroup.DataTextField = "Category_Name";
        ddlMajorGroup.DataBind();
        ddlMajorGroup.Items.Insert(0, new ListItem("All", "-1"));

        txtProperty.Text = Convert.ToString(rst.ResultSet.Tables[1].Rows[0][1]);
        hdnPropertyId.Value = Convert.ToString(rst.ResultSet.Tables[1].Rows[0][0]);
        txtDepartment.Text = Convert.ToString(rst.ResultSet.Tables[2].Rows[0][0]);
    }

    private void fillGridView1(int PropertyId, string ItemName, [System.Runtime.InteropServices.Optional] int MajorGroupId, [System.Runtime.InteropServices.Optional] int ItemGroupId)
    {
        Result rst = GatePassBO.GetALLListData(PropertyId, ItemName, MajorGroupId, ItemGroupId);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                return;
            }
            this.gvGatePassArticles.Visible = true;
            this.gvGatePassArticles.DataSource = rst.ResultSet.Tables[0];
            this.gvGatePassArticles.DataBind();

            this.lblError.Text = "";
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    private void LoadItemGroupCategories()
    {
        Result rstItemGroupCategories = GatePassBO.GetItemGroupData(Convert.ToInt32(ddlMajorGroup.SelectedValue));
        ddlItemGroup.DataSource = rstItemGroupCategories.ResultSet.Tables[0];
        ddlItemGroup.DataValueField = "Category_ID";
        ddlItemGroup.DataTextField = "Category_Name";
        ddlItemGroup.DataBind();
        ddlItemGroup.Items.Insert(0, new ListItem("All", "-1"));
    }

    private void txtClear()
    {
        txtProperty.ReadOnly = true;
        txtDepartment.ReadOnly = true;
        txtItemArticle.Text = string.Empty;
        hdnItemArticle.Value = string.Empty;
        hdnSubArticleId.Value = string.Empty;
        txtSubItemArticleName.Text = string.Empty;
        txtUoM.Text = string.Empty;
        txtUnitPrice.Text = string.Empty;
        lblError.Text = string.Empty;
        this.chkbx_IsActive.Checked = true;
        ddlMajorGroup.SelectedIndex = 0;
        ddlMajorGroup.Enabled = true;
        ddlItemGroup.SelectedIndex = 0;
        btnSave.Text = "Save";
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
        GatePassBO = new GatePassBO();

        divHideUP.Visible = false;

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

            LoadStartupData();
        }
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
                    lblError.Text = string.Empty;
                    rst = GatePassBO.InsertArticleRecord(Convert.ToInt32(hdnPropertyId.Value), Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue), hdnItemArticle.Value, txtSubItemArticleName.Text.Trim(), txtUoM.Text.Trim(), txtUnitPrice.Text.Trim() == string.Empty? "0.00" : txtUnitPrice.Text.Trim(), Convert.ToInt32(AppUtility.GetEmployeeID), chkbx_IsActive.Checked);
                    
                    if ((bool)rst.IsSuccessful)
                    {
                        fillGridView1(Convert.ToInt32(hdnPropertyId.Value), "", Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue));
                        txtClear();
                        lblError.Text = "Record has been saved successfully.";
                    }
                    else
                    {
                        string errortext = Convert.ToString(rst.Message).Substring(24, 18);
                        lblError.Text = "Item already exist with Item Id " + errortext;
                        return;
                    }
                }
                else if (btnSave.Text == "Update")
                {
                    lblError.Text = "";
                    rst = GatePassBO.UpdateArticleRecord(hdnSubArticleId.Value, Convert.ToInt32(hdnPropertyId.Value), Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue), hdnItemArticle.Value, txtSubItemArticleName.Text.Trim(), txtUoM.Text.Trim(), txtUnitPrice.Text.Trim() == string.Empty ? "0.00" : txtUnitPrice.Text.Trim(), Convert.ToInt32(AppUtility.GetEmployeeID), chkbx_IsActive.Checked);
                    
                    if ((bool)rst.IsSuccessful)
                    {
                        fillGridView1(Convert.ToInt32(hdnPropertyId.Value), "", Convert.ToInt32(ddlMajorGroup.SelectedValue), Convert.ToInt32(ddlItemGroup.SelectedValue));
                        txtClear();
                        lblError.Text = "Record has been updated successfully.";
                    }
                    else
                    {
                        string errortext = Convert.ToString(rst.Message).Substring(24, 18);
                        lblError.Text = "Item already exist with Item Id " + errortext;
                        return;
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

    protected void gvGatePassArticles_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblError.Text = string.Empty;
        GridViewRow row = gvGatePassArticles.SelectedRow;

        hdnPropertyId.Value = row.Cells[3].Text.Trim();
        ddlMajorGroup.SelectedValue = row.Cells[5].Text.Trim();
        ddlMajorGroup.Enabled = false;

        LoadItemGroupCategories();

        ddlItemGroup.SelectedValue = row.Cells[7].Text.Trim();
        ddlItemGroup.Enabled = false;

        hdnItemArticle.Value = row.Cells[8].Text.Trim();
        txtItemArticle.Text = row.Cells[9].Text.Trim();

        hdnSubArticleId.Value = row.Cells[10].Text.Trim();
        txtSubItemArticleName.Text = row.Cells[11].Text.Trim();
        txtSubItemArticleName.Enabled = true;

        txtUoM.Text = row.Cells[12].Text.Trim();
        txtUoM.Enabled = true;

        txtUnitPrice.Text = row.Cells[13].Text.Trim();
        txtUnitPrice.Enabled = true;

        chkbx_IsActive.Checked = row.Cells[18].Text.Trim() == "Yes" ? true : false;

        btnSave.Text = "Update";
    }

    protected void ddlMajorGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadItemGroupCategories();

        ddlItemGroup.Enabled = true;
    }

    protected void ddlItemGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rstLoadArticles = GatePassBO.GetItemsData(Convert.ToInt32(ddlItemGroup.SelectedValue));
        HttpContext.Current.Session["Items"] = rstLoadArticles.ResultSet.Tables[0];
        txtItemArticle.Enabled = true;
    }
    protected void txtItemArticle_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(hdnItemArticle.Value))
        {
            txtSubItemArticleName.Enabled = true;
            txtUnitPrice.Enabled = true;
            txtUoM.Enabled = true;
        }
    }

    protected void btnReset_Click(object sender, System.EventArgs e)
    {
        txtClear();
    }

    protected void btnFind_Click(object sender, System.EventArgs e)
    {
        fillGridView1(Convert.ToInt32(hdnPropertyId.Value), txtFind.Text.Trim());
    }

    #endregion

    #region Web Methods

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Items"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " | " + dvr["Name"].ToString(), dvr["Name"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    #endregion

}