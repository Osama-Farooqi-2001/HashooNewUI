using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityBOL;
using Procurement_Lib.BAL;
using System.Data;
using Modules.Common;
using Procurement_Lib.BAL;
using System.Data;
using System.IO;

public partial class Procurement_Reports_PurchaseRegisterReport : System.Web.UI.Page
{
    #region "Declaration"
    int PRKIPRpt = 351;
    int pageSize = 0;
    private PRegisterBO objPRegister;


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
    #region Procedures

    private void LoadStartUpData()
    {
        Result rst = objPRegister.GetStartupData(User.Identity.Name);
        HttpContext.Current.Session["Supplier"] = rst.ResultSet.Tables[0];
        HttpContext.Current.Session["Store"] = rst.ResultSet.Tables[2];
       // HttpContext.Current.Session["Property"] = rst.ResultSet.Tables[3];


        ddlProperty.DataSource = rst.ResultSet.Tables[3];
        ddlProperty.DataValueField = "BranchId";
        ddlProperty.DataTextField = "BranchName";
        ddlProperty.DataBind();
        ddlProperty.Items.Insert(0, new ListItem("All", ""));
        ddlProperty.SelectedValue = rst.ResultSet.Tables[3].Rows[0]["BranchId"].ToString();

        ddlStore.DataSource = rst.ResultSet.Tables[2];
        ddlStore.DataValueField = "Warehouse_ID";
        ddlStore.DataTextField = "Warehouse_Name";
        ddlStore.DataBind();
        ddlStore.Items.Insert(0, new ListItem("All", ""));
       // ddlProperty.SelectedValue = rst.ResultSet.Tables[3].Rows[0]["BranchId"].ToString();


        

        txtFromDate.Text = rst.ResultSet.Tables[1].Rows[0]["From_Date"].ToString();

        txtToDate.Text = rst.ResultSet.Tables[1].Rows[0]["To_Date"].ToString();
    }
    #endregion

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            objPRegister = new PRegisterBO();
            LoginBusinessObject userBO = new LoginBusinessObject();
            Result rst = userBO.GetUserRightsNew(User.Identity.Name);

            if (!Page.IsPostBack)
            {
                if (UserRights == null)
                {
                    if ((bool)rst.IsSuccessful)
                    {
                        if (rst.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            UserRights = rst.ResultSet.Tables[0];
                            Session["ItemReorderLevelUserRights"] = rst.ResultSet.Tables[0];

                            if (UserRights != null)
                            {
                                if (!UtilityMethods.IsRightAllowed(UserRights, PRKIPRpt, "CanView"))
                                {
                                    Response.Redirect("../../default4.aspx", true);
                                }
                            }
                            else
                            {
                                Response.Redirect("../../default4.aspx", true);
                            }
                        }
                    }
                }
                LoadStartUpData();
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
        }
       

    }


    private int CalculateTotalPages(double totalrows)
    {
        return (int.Parse(Math.Ceiling(totalrows / pageSize).ToString()));
    }

    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(Convert.ToInt64(ViewState["TotalRows"])).ToString();
            lblCurrentPage.Text = ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString();

            if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (int.Parse(ViewState["currentPageNumber"].ToString()) == 1)
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 0)
                    {
                        this.btnNext.Enabled = true;
                        this.btnLast.Enabled = true;
                    }
                    else
                    {
                        this.btnNext.Enabled = false;
                        this.btnLast.Enabled = false;
                    }
                }
                else
                {
                    btnPrevious.Enabled = true;
                    btnFirst.Enabled = true;
                }

                if (int.Parse(ViewState["currentPageNumber"].ToString()) == int.Parse(lbltotalPages.Text))
                {
                    btnNext.Enabled = false;
                    btnLast.Enabled = false;
                }
                else
                {
                    btnNext.Enabled = true;
                    btnLast.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            LblError.Text = ex.ToString();
        }
    }

    private void fillGVList()
    {
        try
        {
            string sDate, eDate;

            Session["startRowIndex"] = ViewState["startRowIndex"];
            Session["currentPageNumber"] = ViewState["currentPageNumber"];
            if (txtSupplier.Text == "")
            {
                hdnSupplier.Value = "";
            }
            //if (txtStore.Text == "")
            //{
            //    hdnStore.Value = "";
            //}
            //if (txtProperty.Text == "")
            //{
            //    hdnProperty.Value = "";
            //}

            if ((this.txtFromDate.Text.Trim() != String.Empty))
            {
                try
                {
                    sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid From Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                sDate = string.Empty;
            }

            if ((this.txtToDate.Text.Trim() != String.Empty))
            {
                try
                {
                    eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
                }
                catch (Exception ex)
                {
                    this.LblError.Text = "Invalid To Date format!";
                    this.LblError.Visible = true;
                    return;
                }
            }
            else
            {
                eDate = string.Empty;
            }
            //if (ddlStore.SelectedValue!="-1")
            //{
            //    hdnStore.Value = ddlStore.SelectedValue;
            //}


            Result rst = objPRegister.GetPRegisterData(sDate, eDate, Convert.ToInt32(ViewState["startRowIndex"].ToString()), hdnSupplier.Value, ddlStore.SelectedValue, ddlProperty.SelectedValue);
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.gvReport.Visible = true;
                    this.gvReport.DataSource = rst.ResultSet.Tables[0];
                    this.gvReport.DataBind();
                    return;
                }
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;

               ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["Count"];
               pageSize = Convert.ToInt32(rst.ResultSet.Tables[0].Rows[0]["PageSize"]);

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                setPages();
            }

            Session["GVTransaction"] = rst.ResultSet.Tables[0];

            this.gvReport.DataSource = rst.ResultSet.Tables[0];
            this.gvReport.DataBind();
            this.LblError.Text = string.Empty;
        }
        catch (Exception ex)
        {
            this.LblError.Text = ex.Message.ToString();
            this.LblError.Visible = true;
            return;
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        DataTable _dtTemp = (DataTable)Session["GVTransaction"];
        pageSize = int.Parse(_dtTemp.Rows[0]["PageSize"].ToString());
        switch (e.CommandName)
        {
            case "First":
                {
                    ViewState["currentPageNumber"] = 1;
                    ViewState["startRowIndex"] = 0;
                    break;
                }

            case "Previous":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) - pageSize;
                    break;
                }

            case "Next":
                {
                    ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                    ViewState["startRowIndex"] = Convert.ToInt32(ViewState["startRowIndex"]) + pageSize;
                    break;
                }

            case "Last":
                {
                    ViewState["startRowIndex"] = pageSize * (Convert.ToInt32(lbltotalPages.Text) - 1);
                    ViewState["currentPageNumber"] = lbltotalPages.Text;
                    break;
                }
        }

        fillGVList();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;

        this.fillGVList();



    }
    #region "WebServices"


    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetSupplierList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Supplier"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Supplier_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Supplier_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Supplier_ID"].ToString() + " | " + dvr["Supplier_Name"].ToString(), dvr["Supplier_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetStoreList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["Store"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Warehouse_Name LIKE  '%" + prefixText + "%' ";
            dv.Sort = "Warehouse_Name ASC";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Warehouse_ID"].ToString() + " | " + dvr["Warehouse_Name"].ToString(), dvr["Warehouse_Name"].ToString()));
                    indx += 1;
                }

            }
        }
        return suggestions.ToArray();
    }

    //[System.Web.Script.Services.ScriptMethod()]
    //[System.Web.Services.WebMethod]
    //public static string[] GetPropertyList(string prefixText, int count)
    //{

    //    DataTable dt = null;
    //    DataView dv = null;
    //    List<string> suggestions = new List<string>();
    //    dt = (DataTable)HttpContext.Current.Session["Property"];

    //    if ((dt != null))
    //    {
    //        dv = dt.Copy().DefaultView;
    //        dv.RowFilter = "BranchName LIKE  '%" + prefixText + "%' ";
    //        dv.Sort = "BranchName ASC";

    //        string c = prefixText;
    //        double Num = 0;
    //        bool isNum = double.TryParse(c, out Num);
    //        int indx = 0;

    //        foreach (DataRowView dvr in dv)
    //        {
    //            if (indx <= count)
    //            {
    //                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["BranchId"].ToString() + " | " + dvr["BranchName"].ToString(), dvr["BranchName"].ToString()));
    //                indx += 1;
    //            }

    //        }
    //    }
    //    return suggestions.ToArray();
    //}


    #endregion
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        string sDate, eDate,  dDate = string.Empty;
        

       
        if (txtFromDate.Text == "")
        {
            txtFromDate.Text = "";
        }
        if (txtToDate.Text == "")
        {
            txtToDate.Text = "";
        }
       
        //if (txtStore.Text == "")
        //{
        //    hdnStore.Value = "";
        //}
        if (txtSupplier.Text == "")
        {
            hdnSupplier.Value = "";
        }
        //if (txtProperty.Text == "")
        //{
        //    hdnProperty.Value = "";
        //}
       

        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid From Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            sDate = string.Empty;
        }

        if ((this.txtToDate.Text.Trim() != String.Empty))
        {
            try
            {
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.LblError.Text = "Invalid To Date format!";
                this.LblError.Visible = true;
                return;
            }
        }
        else
        {
            eDate = string.Empty;
        }


        Result rst = objPRegister.GetPRegisterExcelData(sDate, eDate, hdnSupplier.Value, ddlStore.SelectedValue, ddlProperty.SelectedValue);
        if ((bool)rst.IsSuccessful)
        {
            if ((rst.ResultSet.Tables[0].Rows.Count > 0))
            {
                this.LblError.Text = string.Empty;

                 
              
                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "PurchaseRegisterReport.xls");
            }

            this.LblError.Text = "";
        }
        else
        {
            this.LblError.Visible = true;
            this.LblError.Text = rst.Message.ToString();
        }

    }
    protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlProperty.SelectedValue != "" && ddlProperty.SelectedValue!="1")
        {
            Result rstWarehouse = objPRegister.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue));
            ddlStore.DataSource = rstWarehouse.ResultSet.Tables[0]; ;
            ddlStore.DataTextField = "Warehouse_Name";
            ddlStore.DataValueField = "Warehouse_ID";
            ddlStore.DataBind();
            this.ddlStore.Items.Insert(0, new ListItem(" All ", "-1"));
        }
        else
        {
            DataTable dt = null;
            dt = (DataTable)HttpContext.Current.Session["Store"];
            ddlStore.DataSource = dt;
            ddlStore.DataValueField = "Warehouse_ID";
            ddlStore.DataTextField = "Warehouse_Name";
            ddlStore.DataBind();
            ddlStore.Items.Insert(0, new ListItem("All", ""));

        }
        //tdStore.Visible = false;
        //txtStore.Visible = false;

    }
    protected void ddlStore_SelectedIndexChanged(object sender, EventArgs e)
    {
        //hdnStore.Value = ddlStore.SelectedValue;
        

    }
}