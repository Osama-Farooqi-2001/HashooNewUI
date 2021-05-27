using Modules.Common;
using RFQ.BAL.Transaction;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RFQ_Transaction_RFQList : System.Web.UI.Page
{
    #region "Declaration"
    int FormID = 364;
    private RFQBO RFQBO;
    private int pageSize = 30;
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
    #endregion

    #region "Procedure"
    private void LoadStartupData()
    {
        string UserType = Session["UserType"].ToString();

        bool VisableToBuyer = false;
        bool VisableToSupplier = false;
        if (UserType == "E")
            VisableToBuyer = true;
        if (UserType == "S")
            VisableToSupplier = true;

        Result rst = RFQBO.GetRFQListStartupData(VisableToBuyer, VisableToSupplier);
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                if (UserType == "E")
                { Session["Employee"] = rst.ResultSet.Tables[0];


                ddlStatus.DataSource = rst.ResultSet.Tables[2];
                ddlStatus.DataTextField = "RFQ_Status";
                ddlStatus.DataValueField = "RFQ_Status_ID";
              

                ddlStatus.DataBind();
                ddlStatus.Items.Insert(0, new ListItem("All", "-1"));

                }
                 
               
                ddlRFQStatus.DataSource = rst.ResultSet.Tables[1];
                ddlRFQStatus.DataTextField = "RFQ_List_Status_Name";
                ddlRFQStatus.DataValueField = "RFQ_List_Status_ID";
                if (UserType == "E")
                {
                    ddlRFQStatus.DataBind();
                    ddlRFQStatus.SelectedIndex = 1;
                }
                else
                {
                    ddlRFQStatus.DataBind();
                    ddlRFQStatus.Items.Insert(0, new ListItem("All", "-1"));
                   
                }

                
            }
        }
    }
    private void fillGVList()
    {
        string UserType = Session["UserType"].ToString();
        Result rst = new Result();

        string sDate, eDate, closingsDate, ClosingeDate, PublicationsDate, PublicationeDate = string.Empty;
        if (txtFromDate.Text == "")
        {
            txtFromDate.Text = "";
        }
        if (txtToDate.Text == "")
        {
            txtToDate.Text = "";
        }
        if (txtclosingdatefrom.Text == "")
        {
            txtclosingdatefrom.Text = "";
        }
        if (txtClosingto.Text == "")
        {
            txtClosingto.Text = "";
        }
        if (txtPublicationfrom.Text == "")
        {
            txtPublicationfrom.Text = "";
        }
        if (txtPublicationTo.Text == "")
        {
            txtPublicationTo.Text = "";
        }
        if ((this.txtclosingdatefrom.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                closingsDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtclosingdatefrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        else
        {
            closingsDate = string.Empty;
        }
        if ((this.txtClosingto.Text.Trim() != String.Empty))
        {
            try
            {
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                ClosingeDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtClosingto.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            ClosingeDate = string.Empty;
        }
        if ((this.txtPublicationfrom.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                PublicationsDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtPublicationfrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        else
        {
            PublicationsDate = string.Empty;
        }
        if ((this.txtPublicationTo.Text.Trim() != String.Empty))
        {
            try
            {
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                PublicationeDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtPublicationTo.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            PublicationeDate = string.Empty;
        }






        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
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
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            eDate = string.Empty;
        }
        if (UserType == "E")
        {
            
            rst = RFQBO.GetAllMyRFQListRecords(
                                            Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                                            pageSize,
                                            int.Parse(ddlRFQStatus.SelectedValue),
                                            long.Parse(AppUtility.GetEmployeeID),
                                            
                                            txtRFQID.Text,txtRFQTitle.Text,
                                          sDate,eDate,
                                            int.Parse(ddlStatus.SelectedValue),closingsDate,ClosingeDate,PublicationsDate,PublicationeDate,txtproject.Text

                                            );
        }
        else
        {
            rst = RFQBO.GetAllMyRFQListSupplierRecords(Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                                            pageSize,
                                            int.Parse(ddlRFQStatus.SelectedValue),
                                            long.Parse(AppUtility.GetSupplierID), txtRFQID.Text, txtRFQTitle.Text, closingsDate, ClosingeDate
                                            );
        }


        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                btnFirst.Visible = true;
                btnPrevious.Visible = true;
                btnNext.Visible = true;
                btnLast.Visible = true;
                lblCurrentPage.Visible = true;
                lbltotalPages.Visible = true;
                lblPageText1.Visible = true;
                lblPageText2.Visible = true;

                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    ViewState["TotalRows"] = rst.ResultSet.Tables[0].Rows[0]["TotalCount"];
                }
                else
                {
                    ViewState["TotalRows"] = 0;
                }

                //rst.ResultSet.Tables[1].Rows.Clear();

                if (Convert.ToInt32(ViewState["currentPageNumber"]) == 0)
                {
                    ViewState["currentPageNumber"] = 1;
                }
                setPages();
                if (UserType == "E")
                {
                    gvMyRFQList.Columns[4].Visible = false;
                }
                else
                {

                    
                    gvMyRFQList.Columns[6].Visible = false;

                   
                    gvMyRFQList.Columns[14].Visible = false;
                    gvMyRFQList.Columns[9].Visible = false;
                }
               
                gvMyRFQList.Columns[6].ItemStyle.Wrap = true;
                gvMyRFQList.Columns[10].ItemStyle.Wrap = true;
                gvMyRFQList.DataSource = rst.ResultSet.Tables[0];
                gvMyRFQList.DataBind();

            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private int CalculateTotalPages(double totalrows)
    {
        return Convert.ToInt32(Math.Ceiling(totalrows / pageSize));
    }
    private void setPages()
    {
        lbltotalPages.Text = "";
        lblCurrentPage.Text = "";
        try
        {
            lbltotalPages.Text = CalculateTotalPages(double.Parse(ViewState["TotalRows"].ToString())).ToString();
            lblCurrentPage.Text = (ViewState["currentPageNumber"] == null ? "0" : ViewState["currentPageNumber"].ToString());

            if (lblCurrentPage.Text == "0" | lbltotalPages.Text == "0")
            {
                this.btnPrevious.Enabled = false;
                this.btnFirst.Enabled = false;
                this.btnNext.Enabled = false;
                this.btnLast.Enabled = false;
            }
            else
            {
                if (ViewState["currentPageNumber"].ToString() == "1")
                {
                    this.btnPrevious.Enabled = false;
                    this.btnFirst.Enabled = false;

                    if (int.Parse(lbltotalPages.Text) > 1)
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
            lblError.Text = ex.Message.ToString();
        }
    }
    private void setPagesOpenToAllSupplier()
    {
        lbltotalPagesOpenToallSupplier.Text = "";
        lblCurrentPageOpenToallSupplier.Text = "";
        try
        {
            lbltotalPagesOpenToallSupplier.Text = CalculateTotalPages(double.Parse(ViewState["TotalRowsOpenToallSupplier"].ToString())).ToString();
            lblCurrentPageOpenToallSupplier.Text = (ViewState["currentPageNumberOpenToallSupplier"] == null ? "0" : ViewState["currentPageNumberOpenToallSupplier"].ToString());

            if (lblCurrentPageOpenToallSupplier.Text == "0" | lbltotalPagesOpenToallSupplier.Text == "0")
            {
                this.btnPreviousOpenToallSupplier.Enabled = false;
                this.btnFirstOpenToallSupplier.Enabled = false;
                this.btnNextOpenToallSupplier.Enabled = false;
                this.btnLastOpenToallSupplier.Enabled = false;
            }
            else
            {
                if (ViewState["currentPageNumberOpenToallSupplier"].ToString() == "1")
                {
                    this.btnPreviousOpenToallSupplier.Enabled = false;
                    this.btnFirstOpenToallSupplier.Enabled = false;

                    if (int.Parse(lbltotalPagesOpenToallSupplier.Text) > 0)
                    {
                        this.btnNextOpenToallSupplier.Enabled = true;
                        this.btnLastOpenToallSupplier.Enabled = true;
                    }
                    else
                    {
                        this.btnNextOpenToallSupplier.Enabled = false;
                        this.btnLastOpenToallSupplier.Enabled = false;
                    }
                }
                else
                {
                    btnPreviousOpenToallSupplier.Enabled = true;
                    btnFirstOpenToallSupplier.Enabled = true;
                }


                if (int.Parse(ViewState["currentPageNumberOpenToallSupplier"].ToString()) == int.Parse(lbltotalPagesOpenToallSupplier.Text))
                {
                    btnNextOpenToallSupplier.Enabled = false;
                    btnLastOpenToallSupplier.Enabled = false;
                }
                else
                {
                    btnNextOpenToallSupplier.Enabled = true;
                    btnLastOpenToallSupplier.Enabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message.ToString();
        }
    }
    private void fillGVListRFQOpenToALL()
    {
        string UserType = Session["UserType"].ToString();
        Result rst = new Result();
        rst = RFQBO.GetRFQOpenToAllSupplierData(
                                        Convert.ToInt32(ViewState["startRowIndex"].ToString()),
                                        pageSize,
                                        long.Parse(AppUtility.GetSupplierID));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                btnFirstOpenToallSupplier.Visible = true;
                btnPreviousOpenToallSupplier.Visible = true;
                btnNextOpenToallSupplier.Visible = true;
                btnLastOpenToallSupplier.Visible = true;
                lblCurrentPageOpenToallSupplier.Visible = true;
                lbltotalPagesOpenToallSupplier.Visible = true;
                lblPageText1OpenToallSupplier.Visible = true;
                lblPageText2OpenToallSupplier.Visible = true;

                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    ViewState["TotalRowsOpenToallSupplier"] = rst.ResultSet.Tables[0].Rows[0]["TotalCount"];
                }
                else
                {
                    ViewState["TotalRowsOpenToallSupplier"] = 0;
                }

                //rst.ResultSet.Tables[1].Rows.Clear();

                if (Convert.ToInt32(ViewState["currentPageNumberOpenToallSupplier"]) == 0)
                {
                    ViewState["currentPageNumberOpenToallSupplier"] = 1;
                }
                setPagesOpenToAllSupplier();
                gvOpenToallSupplier.DataSource = rst.ResultSet.Tables[0];
                gvOpenToallSupplier.DataBind();
            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }

    private void ClearFields()
    {
        btnNext.Enabled = false;
        btnLast.Enabled = false;
        btnFirst.Enabled = false;
        btnPrevious.Enabled = false;
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        pageSize = Convert.ToInt32(pageSize);
        RFQBO = new RFQBO();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                LoginBusinessObject userBO = new LoginBusinessObject();
                Result rst = userBO.GetUserRightsNew(User.Identity.Name);
                if ((bool)rst.IsSuccessful)
                {
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                    {
                        UserRights = rst.ResultSet.Tables[0];
                        Session["UserType"] = rst.ResultSet.Tables[1].Rows[0]["UserType"].ToString();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
            {
                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                {
                    if (Session["UserType"].ToString() == "E")
                    {
                  
                        TPRFQOpenToAllSupplier.Visible = false;
                        txtFromDate.Visible = true;
                        txtToDate.Visible = true;
                        txtRFQTitle.Visible = true;
                        txtRFQID.Visible = true;
                        ddlStatus.Visible = true;
                        txtclosingdatefrom.Visible = true;
                        txtClosingto.Visible = true;
                        txtPublicationfrom.Visible = true;
                        txtPublicationTo.Visible = true;
                        txtproject.Visible = true;
                    }
                    else if (Session["UserType"].ToString() == "S")
                    {
                        ViewState["startRowIndex"] = 0;
                        ViewState["currentPageNumber"] = 0;
                        TPRFQOpenToAllSupplier.Visible = true;
                        txtFromDate.Visible = false;
                        txtToDate.Visible = false;
                        txtRFQTitle.Visible = true;
                        lbtitle.Visible = true;
                        txtRFQID.Visible = true;
                        lbfrmdate.Visible = false;
                        lbid.Visible = true;
                      
                        lbtodate.Visible = false;
                        lbrstatus.Visible = false;
                        txtclosingdatefrom.Visible = true;
                        lblclosing.Visible = true;
                        Image1.Visible = true;
                        Image2.Visible = true;
                        lblPublication.Visible = false;
                        lblPublicationTo.Visible = false;
                        Image3.Visible = false;
                        Image4.Visible = false;
                        Label2.Visible = false;

                        Label1.Visible = true;
                        txtClosingto.Visible = true;
                        txtPublicationfrom.Visible = false;
                        txtPublicationTo.Visible = false;
                        txtproject.Visible = false;
                      //  imgCommercialResponse.Visible = false;
                      //  ddd.Visible = false;
                        //pnAddtionalHeaderAdvanceSearch.Visible = false;
                        ToDateImage.Visible = false;
                        FromDateImage.Visible = false;
                        ddlStatus.Visible = false;
                        
                        fillGVListRFQOpenToALL();
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
            }
            ViewState["startRowIndex"] = 0;
            ViewState["currentPageNumber"] = 0;
            LoadStartupData();
            fillGVList();
        }
    }
    protected void ChangePage(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {

            case "First":
                ViewState["currentPageNumber"] = 1;
                ViewState["startRowIndex"] = 0;
                break;

            case "Previous":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) - 1;
                ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] - pageSize;
                break;

            case "Next":
                ViewState["currentPageNumber"] = Int32.Parse(lblCurrentPage.Text) + 1;
                ViewState["startRowIndex"] = (int)ViewState["startRowIndex"] + pageSize;
                break;

            case "Last":
                ViewState["startRowIndex"] = pageSize * (Int32.Parse(lbltotalPages.Text) - 1);
                ViewState["currentPageNumber"] = lbltotalPages.Text;
                break;
        }

        this.fillGVList();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["startRowIndex"] = 0;
        ViewState["currentPageNumber"] = 0;
        fillGVList();
    }
    protected void btnCreate_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQBasic.aspx'", true);

    }

    protected void ChangePageOpenToallSupplier(object sender, CommandEventArgs e)
    {
        switch (e.CommandName)
        {

            case "First":
                ViewState["currentPageNumberOpenToallSupplier"] = 1;
                ViewState["startRowIndexOpenToallSupplier"] = 0;
                break;

            case "Previous":
                ViewState["currentPageNumberOpenToallSupplier"] = Int32.Parse(lblCurrentPageOpenToallSupplier.Text) - 1;
                ViewState["startRowIndexOpenToallSupplier"] = (int)ViewState["startRowIndexOpenToallSupplier"] - pageSize;
                break;

            case "Next":
                ViewState["currentPageNumberOpenToallSupplier"] = Int32.Parse(lblCurrentPageOpenToallSupplier.Text) + 1;
                ViewState["startRowIndexOpenToallSupplier"] = (int)ViewState["startRowIndexOpenToallSupplier"] + pageSize;
                break;

            case "Last":
                ViewState["startRowIndexOpenToallSupplier"] = pageSize * (Int32.Parse(lbltotalPagesOpenToallSupplier.Text) - 1);
                ViewState["currentPageNumberOpenToallSupplier"] = lbltotalPagesOpenToallSupplier.Text;
                break;
        }

        this.fillGVList();
    }
    protected void gvOpenToallSupplier_RowCommand(object sender, GridViewCommandEventArgs e)
    {
            if (e.CommandName == "Add")
        {
            RFQBO.RFQ_ID = Convert.ToInt64(e.CommandArgument.ToString());
            RFQBO.SupplierID = long.Parse(AppUtility.GetSupplierID);
            Result rst = RFQBO.RFQInsertSelfInvite();
            if ((bool)rst.IsSuccessful)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are invited to submit bid against the RFQ.');window.location='RFQList.aspx';", true);
            }

        }

    }
    //protected void lbView_Command(object sender, CommandEventArgs e)
    //{
    //    var commandArg = e.CommandArgument.ToString();
    //    Session["RFQ_ID"] = Convert.ToInt64((Regex.Match(commandArg.ToString(), @"\d+").Value));
    //    //ScriptManager.RegisterClientScriptBlock(this.Page, this.GetType(), "click", "window.open('RFQ.aspx', '_parent')", true);

    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
    //}
    protected void gvOpenToallSupplier_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //  Session["RFQ_ID"] = Int32.Parse(gvMyRFQList.DataKeys[e.Row.RowIndex].Values[0].ToString());
            e.Row.Attributes.Add("onmouseover", "this.style.cursor='pointer'");
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvOpenToallSupplier, "Select$" + e.Row.RowIndex);
            //e.Row.ToolTip = "Click to select this row.";
        }
    }
    protected void gvOpenToallSupplier_SelectedIndexChanged(object sender, EventArgs e)
    {

        Session["RFQ_ID"] = gvOpenToallSupplier.SelectedDataKey["RFQ_ID"].ToString();
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
    }
  
    protected void gvMyRFQList_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
          //  Session["RFQ_ID"] = Int32.Parse(gvMyRFQList.DataKeys[e.Row.RowIndex].Values[0].ToString());
            e.Row.Attributes.Add("onmouseover", "this.style.cursor='pointer'");
            e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvMyRFQList, "Select$" + e.Row.RowIndex);
            //e.Row.ToolTip = "Click to select this row.";
        }
    }
    protected void gvMyRFQList_SelectedIndexChanged(object sender, EventArgs e)
    {
        Session["RFQ_ID"] = gvMyRFQList.SelectedDataKey["RFQ_ID"].ToString();
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
    }
    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        string UserType = Session["UserType"].ToString();
        Result rst = new Result();
        string sDate, eDate, closingsDate, ClosingeDate, PublicationsDate, PublicationeDate = string.Empty;
        if (txtFromDate.Text == "")
        {
            txtFromDate.Text = "";
        }
        if (txtToDate.Text == "")
        {
            txtToDate.Text = "";
        }
        if (txtclosingdatefrom.Text == "")
        {
            txtclosingdatefrom.Text = "";
        }
        if (txtClosingto.Text == "")
        {
            txtClosingto.Text = "";
        }
        if (txtPublicationfrom.Text == "")
        {
            txtPublicationfrom.Text = "";
        }
        if (txtPublicationTo.Text == "")
        {
            txtPublicationTo.Text = "";
        }
        if ((this.txtclosingdatefrom.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                closingsDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtclosingdatefrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        else
        {
            closingsDate = string.Empty;
        }
        if ((this.txtClosingto.Text.Trim() != String.Empty))
        {
            try
            {
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                ClosingeDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtClosingto.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            ClosingeDate = string.Empty;
        }
        if ((this.txtPublicationfrom.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                PublicationsDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtPublicationfrom.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
                return;
            }
        }
        else
        {
            PublicationsDate = string.Empty;
        }
        if ((this.txtPublicationTo.Text.Trim() != String.Empty))
        {
            try
            {
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                PublicationeDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtPublicationTo.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            PublicationeDate = string.Empty;
        }






        if ((this.txtFromDate.Text.Trim() != String.Empty))
        {
            try
            {
                //sDate = (UtilityMethods.GetMDYFormat(this.txtFromDate.Text.Trim());
                sDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtFromDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid From Date format!";
                this.lblError.Visible = true;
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
                //eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(this.txtToDate.Text.Trim()));
                eDate = Convert.ToDateTime(UtilityMethods.GetMDYFormat(this.txtToDate.Text)).ToString();
            }
            catch (Exception ex)
            {
                this.lblError.Text = "Invalid To Date format!";
                this.lblError.Visible = true;
                return;
            }

        }
        else
        {
            eDate = string.Empty;
        }
        if (UserType == "E")
        {
           
            rst = RFQBO.GetAllMyRFQListExcelRecords(

                                            int.Parse(ddlRFQStatus.SelectedValue),
                                            long.Parse(AppUtility.GetEmployeeID),
                                            
                                            txtRFQID.Text,txtRFQTitle.Text,
                                          sDate,eDate,
                                            int.Parse(ddlStatus.SelectedValue),closingsDate,ClosingeDate,PublicationsDate,PublicationeDate,txtproject.Text

                                            );
        }
        else
        {
            rst = RFQBO.GetAllMyRFQListSupplierExcelRecords(
                                            int.Parse(ddlRFQStatus.SelectedValue),
                                            long.Parse(AppUtility.GetSupplierID), txtRFQID.Text, txtRFQTitle.Text, closingsDate, ClosingeDate
                                            );
        }


        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {



                GridViewExportUtil.Export(rst.ResultSet.Tables[0], "RFQList.xls");

            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }

    }
    #endregion

  
   
}