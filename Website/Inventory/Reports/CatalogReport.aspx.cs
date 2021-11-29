using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
//using Procurement_Lib.BLL;
using InventoryData.BLL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;

public partial class CatalogReport : System.Web.UI.Page
{
    #region "Declaration"
    int SOListID = 168;
    private CatalogBO CBO;
    #endregion

    #region "Procedure"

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
    private void LoadStartUpData()
    {
        Result rst = CBO.GetStartUpReportData(Convert.ToInt32(AppUtility.GetEmployeeID));

        HttpContext.Current.Session["Catalog_Title"] = rst.ResultSet.Tables[0];

        ddlSupplierID.DataSource = rst.ResultSet.Tables[1];
        ddlSupplierID.DataValueField = "Supplier_ID";
        ddlSupplierID.DataTextField = "Supplier_Name";
        ddlSupplierID.DataBind();
        ddlSupplierID.Items.Insert(0, new ListItem("All", "0"));

        ddlProperty.DataSource = rst.ResultSet.Tables[2];
        ddlProperty.DataValueField = "Branch_ID";
        ddlProperty.DataTextField = "Branch_Name";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", "-1"));

        int Property_ID = Convert.ToInt16(rst.ResultSet.Tables[3].Rows[0][0]);
        ddlProperty.SelectedValue = Property_ID.ToString();

        HttpContext.Current.Session["MCID"] = rst.ResultSet.Tables[4];
        HttpContext.Current.Session["Items"] = rst.ResultSet.Tables[5];
    }
    private void fillGVList()
    {
        string efDate = string.Empty, etDate = string.Empty, vfDate = string.Empty, vtDate = string.Empty, quoteref = string.Empty, BPO_ID = string.Empty, Item_ID = string.Empty, ValidityDate = string.Empty;

        if (this.txtEffectiveFrom.Text.Trim() != String.Empty)
        {
            try
            {
                efDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveFrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        if (this.txtEffectiveTo.Text.Trim() != String.Empty)
        {
            try
            {
                etDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtEffectiveTo.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format.";
                this.LblError.Visible = true;
                return;
            }
        }
        if (this.txtValidityFrom.Text.Trim() != String.Empty)
        {
            try
            {
                vfDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityFrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format.";
                this.LblError.Visible = true;
                return;
            }
        }
        if (this.txtValidityTo.Text.Trim() != String.Empty)
        {
            try
            {
                vtDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityTo.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format.";
                this.LblError.Visible = true;
                return;
            }
        }

        if (this.txtValidityDate.Text.Trim() != String.Empty)
        {
            try
            {
                ValidityDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtValidityDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid Date format.";
                this.LblError.Visible = true;
                return;
            }
        }

        if (hdnMCID.Value != string.Empty)        
        {
            BPO_ID = hdnMCID.Value;
        }
        if (hdnMCID.Value == string.Empty || txtBPOID.Text.Trim() == string.Empty)
        {
            BPO_ID = "-1";
        }

        if (hdnItemID.Value != string.Empty)
        {
            Item_ID = hdnItemID.Value;
        }
        if (hdnItemID.Value == string.Empty || txtItemArticle.Text.Trim() == string.Empty)
        {
            Item_ID = "-1";
        }

        quoteref = txtQuotationRef.Text.Trim() == string.Empty ? "-1" : txtQuotationRef.Text.Trim();

        Result rst = CBO.GetCBReport(txtCatalog.Text, Convert.ToInt64(ddlSupplierID.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID), Convert.ToInt32(ddlProperty.SelectedValue), efDate, etDate, vfDate, vtDate, quoteref, BPO_ID, ddlCatalogueActive.SelectedValue, Item_ID, ddlExpiredValid.SelectedItem.Text, ValidityDate);
        
        if ((bool)rst.IsSuccessful)
        {
            this.gvReport.Visible = true;
            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }
    }


    #endregion

    #region "Events"

    protected void Page_Load(object sender, EventArgs e)
    {
        CBO = new CatalogBO();
        if (!Page.IsPostBack)
        {

            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightByForm(User.Identity.Name, SOListID);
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

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("../default.aspx", true);
            }
            LoadStartUpData();
        }
    }

    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        Result rst = CBO.GetCatalogByBranch(ddlProperty.SelectedValue);

        HttpContext.Current.Session["Catalog_Title"] = rst.ResultSet.Tables[0];
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //pageSize = Convert.ToInt32(txtPageSize.Text.Trim());
        //ViewState["startRowIndex"] = 0;
        //ViewState["currentPageNumber"] = 0;
        this.fillGVList();
    }

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (gvReport.Rows.Count == 0) return;
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "CatalogueReport.xls"));
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        //Change the Header Row back to white color
        gvReport.HeaderRow.Style.Add("background-color", "#FFFFFF");
        //Applying stlye to gridview header cells
        for (int i = 0; i < gvReport.HeaderRow.Cells.Count; i++)
        {
            gvReport.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
            gvReport.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            gvReport.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
        }
        int j = 1;
        //This loop is used to apply stlye to cells based on particular row
        foreach (GridViewRow gvrow in gvReport.Rows)
        {
            gvrow.BackColor = System.Drawing.Color.White;
            if (j <= gvReport.Rows.Count)
            {
                if (j % 2 != 0)
                {
                    for (int k = 0; k < gvrow.Cells.Count; k++)
                    {
                        gvrow.Cells[k].Style.Add("background-color", "#FFFFFF");
                        gvrow.Cells[k].Style.Add("border", "1px solid #999999");
                    }
                }
            }
            j++;
        }
        gvReport.RenderControl(htw);
        Response.Write(sw.ToString());
        gvReport.AllowPaging = false;
        gvReport.DataBind();
        Response.End();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    #endregion

    #region "WebServices"

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetCRCCodeList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Catalog_Title"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Catalog_Title like  '%" + prefixText + "%' ";
            dv.Sort = "Catalog_Title Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Catalog_Title"].ToString(), dvr["Catalog_Title"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetMCIDList(string prefixText, int count)
    {
        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["MCID"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Transaction_ID LIKE '%" + prefixText + "%' ";
            dv.Sort = "Transaction_ID ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Transaction_ID"].ToString(), dvr["BPO_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemsList(string prefixText, int count)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Name"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    #endregion

}