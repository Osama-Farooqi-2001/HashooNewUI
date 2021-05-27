using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Security.SecurityDAL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.IO;
using InventoryData.BLL;
using OFAMSService;


public partial class ADD_OFAM : System.Web.UI.Page
{
    #region "Declaration"
    /// <summary> 
    /// intialize the form ID for this Form
    /// </summary> 

    int SOListID = 265;
    /// <summary> 
    /// Create the Object of this form BO
    /// </summary> 

    private ADD_OFAM_BO AOBO;
    #endregion

    #region "Procedure"
    /// <summary> 
    /// create the property for User Rigths
    /// </summary> 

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
    /// <summary> 
    /// create the method for fill the Grid View
    /// </summary> 

    private void fillGVList()
    {
        Result rst = AOBO.GetOFAMData(User.Identity.Name,txtInvoiceSearch.Text.Trim());

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                btnAddInOFAMS.Visible = false;
                return;
            }
            this.gvList.Visible = true;
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();

            //this.LblError.Text = "";
        }
        else
        {
            //this.LblError.Visible = true;
            //this.LblError.Text = rst.Message.ToString();
        }
    }
    #endregion

    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        //pageSize = 1000;
        AOBO = new ADD_OFAM_BO();
        if (!Page.IsPostBack)
        {
            //Session["UserName"] = User.Identity.Name;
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
                        Response.Redirect("../../default.aspx", true);
                    }
                }
            }

            if (UtilityMethods.IsRightAllowed(UserRights, SOListID, "CanView") == false)
            {
                Response.Redirect("../../default.aspx", true);
            }

            //ViewState["startRowIndex"] = 0;
            //ViewState["currentPageNumber"] = 0;
            fillGVList();
            //LoadStartUpData();
        }
    }
    /// <summary> 
    /// Create the btnExcel_Click event to export grid view data in to Excel File
    /// </summary>

    protected void btnExcel_Click(object sender, ImageClickEventArgs e)
    {
        if (gvList.Rows.Count == 0) return;
        Response.ClearContent();
        Response.Buffer = true;
        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "ADD OFAM.xls"));
        Response.ContentType = "application/ms-excel";
        StringWriter sw = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(sw);
        //Change the Header Row back to white color
        gvList.HeaderRow.Style.Add("background-color", "#FFFFFF");
        //Applying stlye to gridview header cells
        for (int i = 0; i < gvList.HeaderRow.Cells.Count; i++)
        {

            gvList.HeaderRow.Cells[0].Visible = false;
            gvList.HeaderRow.Cells[0].FindControl("checkAll").Visible = false;

            gvList.HeaderRow.Cells[i].Style.Add("background-color", "#7CB2D9");
            gvList.HeaderRow.Cells[i].Style.Add("color", "#FFFFFF");
            gvList.HeaderRow.Cells[i].Style.Add("border", "1px solid #619FCC");
        }
        int j = 1;
        //This loop is used to apply stlye to cells based on particular row
        foreach (GridViewRow gvrow in gvList.Rows)
        {
            gvrow.Cells[0].Visible = false;
            gvrow.Cells[0].FindControl("CheckBox1").Visible = false;
            gvrow.BackColor = System.Drawing.Color.White;
            if (j <= gvList.Rows.Count)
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
        gvList.RenderControl(htw);
        Response.Write(sw.ToString());
        gvList.AllowPaging = false;
        gvList.DataBind();
        Response.End();
    }
    /// <summary> 
    /// Create the VerifyRenderingInServerForm event help to geneate the excel File
    /// </summary>
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }
    protected void btnAddInOFAMS_Click(object sender, EventArgs e)
    {
        if (btnAddInOFAMS.Text == "Add in OFAMS")
        {
            if (gvList.Rows.Count > 0)
            {
                int count = 0;
                foreach (GridViewRow row in gvList.Rows)
                {

                    CheckBox check = (CheckBox)row.FindControl("CheckBox1");

                    if (check.Checked)
                    {

                        Literal litPOTransactionID = (Literal)row.FindControl("litPOTransactionID");
                        Literal litSupplierName = (Literal)row.FindControl("litSupplierName");
                        Literal litIssueTransactionID = (Literal)row.FindControl("litIssueTransactionID");
                        Literal litIssueDetailID = (Literal)row.FindControl("litIssueDetailID");
                        Literal litItemID = (Literal)row.FindControl("litItemID");
                        Literal litItemDescription = (Literal)row.FindControl("litItemDescription");
                        Literal litMajor = (Literal)row.FindControl("litMajor");
                        Literal litMinor = (Literal)row.FindControl("litMinor");
                        Literal litSubMinor = (Literal)row.FindControl("litSubMinor");
                        Literal litUnitPrice = (Literal)row.FindControl("litUnitPrice");
                        Literal litDeliveryDate = (Literal)row.FindControl("litDeliveryDate");
                        Literal litBranchCode = (Literal)row.FindControl("litBranchCode");
                        Literal litEmployeeID = (Literal)row.FindControl("litEmployeeID");
                        Literal litCRCRegion = (Literal)row.FindControl("litCRCRegion");
                        Literal litCRCBusiness = (Literal)row.FindControl("litCRCBusiness");
                        Literal litCRCDepartment = (Literal)row.FindControl("litCRCDepartment");
                        Literal litQuantity = (Literal)row.FindControl("litQuantity");
                        Literal litSerialNo = (Literal)row.FindControl("litSerialNo");
                        Literal litUserID = (Literal)row.FindControl("litUserID");
                        Literal litUserName = (Literal)row.FindControl("litUserName");
                        Literal litError = (Literal)row.FindControl("litError");

                        string Employee_ID;
                        Result rest1 = new Result();
                        rest1 = AOBO.CheckEmployeeItemTaging(litItemID.Text);
                        if (rest1.ResultSet.Tables[0].Rows.Count > 0)
                        {
                            Employee_ID = litEmployeeID.Text;
                        }
                        else
                        {
                            Employee_ID = string.Empty;
                        }

                        OFAMSService.OFAMWebExClient clt = new OFAMWebExClient();
                        OFAMSService.FAAdditionReqMsg reqMsg = new FAAdditionReqMsg();

                        reqMsg.Header = new SOAHeader();
                        reqMsg.Header.UserID = "principia.esb";
                        reqMsg.Header.Password = "esbprincipia";
                        reqMsg.Header.ChannelCode = "";

                        reqMsg.Description = litItemDescription.Text;
                        reqMsg.Major = litMajor.Text;
                        reqMsg.Minor = litMinor.Text;
                        reqMsg.SubMinor = litSubMinor.Text;
                        reqMsg.Cost = litUnitPrice.Text;
                        reqMsg.DatePIC = Convert.ToDateTime(litDeliveryDate.Text).ToString("yyyy/MM/dd"); // DATE of PIC is Ofams Open Period which will be used by OFAMS Users."2015-07-08";
                        reqMsg.Branch = litBranchCode.Text;
                        reqMsg.CRCRegion = litCRCRegion.Text;
                        reqMsg.CRCBusiness = litCRCBusiness.Text;
                        reqMsg.CRCDepartment = litCRCDepartment.Text;
                        reqMsg.ManufacturerName = string.Empty;
                        reqMsg.Units = litQuantity.Text;
                        reqMsg.SerialNumber = litSerialNo.Text;
                        reqMsg.InvoiceNumber = string.Empty;
                        reqMsg.PONumber = litPOTransactionID.Text;
                        reqMsg.Comments = string.Empty;
                        reqMsg.SupplierName = litSupplierName.Text;
                        reqMsg.CAPEXRef_No = litIssueTransactionID.Text;//"123456455";
                        //reqMsg.PurchaseDate = "2015-03-02";
                        reqMsg.PurchaseDate = string.Empty;
                        reqMsg.EmployeeNumber = Employee_ID;
                        reqMsg.ReferenceNO = litIssueTransactionID.Text;
                        reqMsg.UserID = litUserID.Text;
                        reqMsg.UserName = litUserName.Text;

                        string[] splitChar = new string[3];
                        splitChar[0] = " --- ";
                        string[] Item = litItemDescription.Text.ToString().Split(splitChar, System.StringSplitOptions.None);
                        string ItemName = Item[0];
                        string issueTransactionId = litIssueTransactionID.Text;

                        OFAMSService.FAAdditionRspMsg rsp = clt.FAAddition(reqMsg);

                        string results = rsp.Status;
                        string resultsDesc = rsp.StatusDesc;
                        string tagno = rsp.TagNumber;
                        string Transaction_ID = rsp.ID;
                        string c = results.Replace('"', ' ').Trim();
                        if (c == "A")
                        {
                            AOBO.Tag_No = tagno;
                            AOBO.Issue_Transaction_ID = litIssueTransactionID.Text;
                            AOBO.Issue_Detail_ID = litIssueDetailID.Text;
                            AOBO.OFAMS_Status = results;
                            AOBO.OFAMS_StatusDesc = resultsDesc;
                            AOBO.OFAMS_ID = Transaction_ID;
                            AOBO.Date = DateTime.Now;
                            AOBO.InsertRecord();
                            litError.Text = "Successfull!";
                            count += 1;
                        }
                        else
                        {
                            litError.Text = resultsDesc;
                        }
                    }
                    else
                    {
                        //Display in seperate area
                    }
                }
                ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "click", "alert('" + count + " Item(s) have been added into OFAMS Successfully, for detail please review OFAMS Addition Report!')", true);
                btnAddInOFAMS.Text = "Refresh";

            }
        }
        else if (btnAddInOFAMS.Text == "Refresh")
        {
            fillGVList();
            btnAddInOFAMS.Text = "Add in OFAMS";
            txtInvoiceSearch.Text = string.Empty;
        }


    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Result rst = AOBO.GetOFAMData(User.Identity.Name, txtInvoiceSearch.Text.Trim());

        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count == 0)
            {
                btnAddInOFAMS.Visible = false;
                return;
            }
            this.gvList.Visible = true;
            this.gvList.DataSource = rst.ResultSet.Tables[0];
            this.gvList.DataBind();
        }
        else
        {
     
        }
    }
    #endregion

    //public void dummycode()
    //{
    //    //Result rst = AOBO.GetOFAMData(User.Identity.Name);
    //    //if ((bool)rst.IsSuccessful)
    //    //{
    //    //    if (rst.ResultSet.Tables.Count > 0)
    //    //    {
    //    if (gvList.Rows.Count > 0)
    //    {
    //        int count = 0;
    //        foreach (GridViewRow row in gvList.Rows)
    //        {

    //            Literal litPOTransactionID = (Literal)row.FindControl("litPOTransactionID");
    //            Literal litSupplierName = (Literal)row.FindControl("litSupplierName");
    //            Literal litIssueTransactionID = (Literal)row.FindControl("litIssueTransactionID");
    //            Literal litIssueDetailID = (Literal)row.FindControl("litIssueDetailID");
    //            Literal litItemID = (Literal)row.FindControl("litItemID");
    //            Literal litItemDescription = (Literal)row.FindControl("litItemDescription");
    //            Literal litMajor = (Literal)row.FindControl("litMajor");
    //            Literal litMinor = (Literal)row.FindControl("litMinor");
    //            Literal litSubMinor = (Literal)row.FindControl("litSubMinor");
    //            Literal litUnitPrice = (Literal)row.FindControl("litUnitPrice");
    //            Literal litDeliveryDate = (Literal)row.FindControl("litDeliveryDate");
    //            Literal litBranchCode = (Literal)row.FindControl("litBranchCode");
    //            Literal litEmployeeID = (Literal)row.FindControl("litEmployeeID");
    //            Literal litCRCRegion = (Literal)row.FindControl("litCRCRegion");
    //            Literal litCRCBusiness = (Literal)row.FindControl("litCRCBusiness");
    //            Literal litCRCDepartment = (Literal)row.FindControl("litCRCDepartment");
    //            Literal litQuantity = (Literal)row.FindControl("litQuantity");
    //            Literal litSerialNo = (Literal)row.FindControl("litSerialNo");
    //            Literal litUserID = (Literal)row.FindControl("litUserID");
    //            Literal litUserName = (Literal)row.FindControl("litUserName");
    //            Literal litError = (Literal)row.FindControl("litError");

    //            string Employee_ID;
    //            Result rest1 = new Result();
    //            rest1 = AOBO.CheckEmployeeItemTaging(litItemID.Text);
    //            if (rest1.ResultSet.Tables[0].Rows.Count > 0)
    //            {
    //                Employee_ID = litEmployeeID.Text;
    //            }
    //            else
    //            {
    //                Employee_ID = string.Empty;
    //            }

    //            OFAMSService.OFAMWebExClient clt = new OFAMWebExClient();
    //            OFAMSService.FAAdditionReqMsg reqMsg = new FAAdditionReqMsg();

    //            reqMsg.Header = new SOAHeader();
    //            reqMsg.Header.UserID = "SOATEJARIUSR";
    //            reqMsg.Header.Password = "soa@123";
    //            reqMsg.Header.ChannelCode = "OFAM";

    //            reqMsg.Description = litItemDescription.Text;
    //            reqMsg.Major = litMajor.Text;
    //            reqMsg.Minor = litMinor.Text;
    //            reqMsg.SubMinor = litSubMinor.Text;
    //            reqMsg.Cost = litUnitPrice.Text;
    //            reqMsg.DatePIC = Convert.ToDateTime(litDeliveryDate.Text).ToString("yyyy/MM/dd"); // DATE of PIC is Ofams Open Period which will be used by OFAMS Users."2015-07-08";
    //            reqMsg.Branch = litBranchCode.Text;
    //            reqMsg.CRCRegion = litCRCRegion.Text;
    //            reqMsg.CRCBusiness = litBranchCode.Text;
    //            reqMsg.CRCDepartment = litCRCDepartment.Text;
    //            reqMsg.ManufacturerName = string.Empty;
    //            reqMsg.Units = litUnitPrice.Text;
    //            reqMsg.SerialNumber = litSerialNo.Text;
    //            reqMsg.InvoiceNumber = string.Empty;
    //            reqMsg.PONumber = litPOTransactionID.Text;
    //            reqMsg.Comments = string.Empty;
    //            reqMsg.SupplierName = litSupplierName.Text;
    //            reqMsg.CAPEXRef_No = litIssueTransactionID.Text;//"123456455";
    //            //reqMsg.PurchaseDate = "2015-03-02";
    //            reqMsg.PurchaseDate = string.Empty;
    //            reqMsg.EmployeeNumber = Employee_ID;
    //            reqMsg.ReferenceNO = litIssueTransactionID.Text;
    //            reqMsg.UserID = litUserID.Text;
    //            reqMsg.UserName = litUserName.Text;

    //            string[] splitChar = new string[3];
    //            splitChar[0] = " --- ";
    //            string[] Item = litItemDescription.Text.ToString().Split(splitChar, System.StringSplitOptions.None);
    //            string ItemName = Item[0];
    //            string issueTransactionId = litIssueTransactionID.Text;

    //            OFAMSService.FAAdditionRspMsg rsp = clt.FAAddition(reqMsg);

    //            string results = rsp.Status;
    //            string resultsDesc = rsp.StatusDesc;
    //            string tagno = rsp.TagNumber;
    //            string Transaction_ID = rsp.ID;
    //            string c = results.Replace('"', ' ').Trim();
    //            if (c == "A")
    //            {
    //                AOBO.Tag_No = tagno;
    //                AOBO.Issue_Transaction_ID = litIssueTransactionID.Text;
    //                AOBO.Issue_Detail_ID = litIssueDetailID.Text;
    //                AOBO.OFAMS_Status = results;
    //                AOBO.OFAMS_StatusDesc = resultsDesc;
    //                AOBO.OFAMS_ID = Transaction_ID;
    //                AOBO.Date = DateTime.Now;
    //                AOBO.InsertRecord();
    //                litError.Text = "Successfull!";
    //                count += 1;

    //            }
    //            else
    //            {
    //                litError.Text = resultsDesc;
    //                //lblError.Text = lblError.Text + " Item= " + ItemName + ", Issue ID= " + issueTransactionId + ", Status= " + results + ", Status Description= " + resultsDesc + ". ";
    //            }
    //        }
    //        ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "click", "alert('" + count + " Item(s) have been added into OFAMS Successfully, for detail please review OFAMS Addition Report!')", true);
    //        //int count = 0;
    //        //for (int i = 1; i < rst.ResultSet.Tables[0].Rows.Count; i++)
    //        //{
    //        //    //string Description = rst.ResultSet.Tables[0].Rows[i][5].ToString();
    //        //    //string Major = rst.ResultSet.Tables[0].Rows[i][6].ToString();
    //        //    //string Minor = rst.ResultSet.Tables[0].Rows[i][7].ToString();
    //        //    //string Sub_Minor = rst.ResultSet.Tables[0].Rows[i][8].ToString();
    //        //    //string Cost = rst.ResultSet.Tables[0].Rows[i][9].ToString();
    //        //    //string Date_PIS = rst.ResultSet.Tables[0].Rows[i][10].ToString();
    //        //    //string Branch = rst.ResultSet.Tables[0].Rows[i][11].ToString();
    //        //    //string CRC_Region = rst.ResultSet.Tables[0].Rows[i][13].ToString();
    //        //    //string CRC_Busniess = rst.ResultSet.Tables[0].Rows[i][14].ToString();
    //        //    //string CRC_Department = rst.ResultSet.Tables[0].Rows[i][15].ToString();
    //        //    ////////////////string Manufacture_Name = rst.ResultSet.Tables[0].Rows[i][1].ToString();
    //        //    //string Unit = rst.ResultSet.Tables[0].Rows[i][16].ToString();
    //        //    //string Serial_Number = rst.ResultSet.Tables[0].Rows[i][17].ToString();
    //        //    ////////////////string Invoice_Number = rst.ResultSet.Tables[0].Rows[i][1].ToString();
    //        //    //string PO_Number = rst.ResultSet.Tables[0].Rows[i][0].ToString();
    //        //    ////////////////string Comments = rst.ResultSet.Tables[0].Rows[i][1].ToString();
    //        //    //string Supplier_Name = rst.ResultSet.Tables[0].Rows[i][1].ToString();
    //        //    //string CAPEX_Ref_No = rst.ResultSet.Tables[0].Rows[i][2].ToString();
    //        //    ////////////////string Purchase_Date = rst.ResultSet.Tables[0].Rows[i][1].ToString();



    //        //    //string Employee_ID;
    //        //    //Result rest1 = new Result();
    //        //    //rest1 = AOBO.CheckEmployeeItemTaging(rst.ResultSet.Tables[0].Rows[i][4].ToString());
    //        //    //if (rest1.ResultSet.Tables[0].Rows.Count > 0)
    //        //    //{
    //        //    //    Employee_ID = rst.ResultSet.Tables[0].Rows[i][12].ToString();
    //        //    //}
    //        //    //else
    //        //    //{
    //        //    //    Employee_ID = string.Empty;
    //        //    //}
    //        //    //string Reference_ID = rst.ResultSet.Tables[0].Rows[i][3].ToString();
    //        //    //string User_ID = rst.ResultSet.Tables[0].Rows[i][18].ToString();
    //        //    //string User_Name = rst.ResultSet.Tables[0].Rows[i][19].ToString();

    //        //    OFAMSService.OFAMWebExClient clt = new OFAMWebExClient();
    //        //    OFAMSService.FAAdditionReqMsg reqMsg = new FAAdditionReqMsg();

    //        //    reqMsg.Header = new SOAHeader();
    //        //    reqMsg.Header.UserID = "SOATEJARIUSR";
    //        //    reqMsg.Header.Password = "soa@123";
    //        //    reqMsg.Header.ChannelCode = "OFAM";


    //        //    //string major = "01";
    //        //    //string Minor = "005";
    //        //    //string SubMinor = "0099";

    //        //    //reqMsg.Major = major;
    //        //    //reqMsg.Minor = Minor;
    //        //    //reqMsg.SubMinor = SubMinor;

    //        //    //reqMsg.Description = "Test WS P2P - Table 4";
    //        //    //reqMsg.Major = major;
    //        //    //reqMsg.Minor = Minor;
    //        //    //reqMsg.SubMinor = SubMinor;
    //        //    //reqMsg.Cost = "10";
    //        //    //reqMsg.DatePIC = "2015-07-06"; // DATE of PIC is Ofams Open Period which will be used by OFAMS Users.
    //        //    //reqMsg.Branch = "0999";
    //        //    //reqMsg.CRCRegion = "HO";
    //        //    //reqMsg.CRCBusiness = "COM";
    //        //    //reqMsg.CRCDepartment = "004";
    //        //    //reqMsg.ManufacturerName = "ABC Manufacturer12";
    //        //    //reqMsg.Units = "1";
    //        //    //reqMsg.SerialNumber = "Serial 3";
    //        //    //reqMsg.InvoiceNumber = "Inv1 3";
    //        //    //reqMsg.PONumber = "PO 3";
    //        //    //reqMsg.Comments = "comments31";
    //        //    //reqMsg.SupplierName = "ABCD Supplier";
    //        //    //reqMsg.CAPEXRef_No = "Capex 1 5";
    //        //    //reqMsg.PurchaseDate = "2015-03-02";
    //        //    //reqMsg.EmployeeNumber = "1";
    //        //    //reqMsg.ReferenceNO = "ISS141500017";
    //        //    //reqMsg.UserID = "UBL ADMIN TEST";
    //        //    //reqMsg.UserName = "P2P User TEST";

    //        //    reqMsg.Description = rst.ResultSet.Tables[0].Rows[i][5].ToString();
    //        //    reqMsg.Major = rst.ResultSet.Tables[0].Rows[i][6].ToString();
    //        //    reqMsg.Minor = rst.ResultSet.Tables[0].Rows[i][7].ToString();
    //        //    reqMsg.SubMinor = rst.ResultSet.Tables[0].Rows[i][8].ToString();
    //        //    reqMsg.Cost = rst.ResultSet.Tables[0].Rows[i][9].ToString();
    //        //    reqMsg.DatePIC = Convert.ToDateTime(rst.ResultSet.Tables[0].Rows[i][10].ToString()).ToString("yyyy/MM/dd"); // DATE of PIC is Ofams Open Period which will be used by OFAMS Users."2015-07-08";
    //        //    reqMsg.Branch = rst.ResultSet.Tables[0].Rows[i][11].ToString();
    //        //    reqMsg.CRCRegion = rst.ResultSet.Tables[0].Rows[i][13].ToString();
    //        //    reqMsg.CRCBusiness = rst.ResultSet.Tables[0].Rows[i][14].ToString();
    //        //    reqMsg.CRCDepartment = rst.ResultSet.Tables[0].Rows[i][15].ToString();
    //        //    reqMsg.ManufacturerName = string.Empty;
    //        //    reqMsg.Units = rst.ResultSet.Tables[0].Rows[i][16].ToString();
    //        //    reqMsg.SerialNumber = rst.ResultSet.Tables[0].Rows[i][17].ToString();
    //        //    reqMsg.InvoiceNumber = string.Empty;
    //        //    reqMsg.PONumber = rst.ResultSet.Tables[0].Rows[i][0].ToString();
    //        //    reqMsg.Comments = string.Empty;
    //        //    reqMsg.SupplierName = rst.ResultSet.Tables[0].Rows[i][1].ToString();
    //        //    reqMsg.CAPEXRef_No = rst.ResultSet.Tables[0].Rows[i][2].ToString();//"123456455";
    //        //    //reqMsg.PurchaseDate = "2015-03-02";
    //        //    reqMsg.PurchaseDate = string.Empty;
    //        //    reqMsg.EmployeeNumber = Employee_ID;
    //        //    reqMsg.ReferenceNO = rst.ResultSet.Tables[0].Rows[i][2].ToString();
    //        //    reqMsg.UserID = rst.ResultSet.Tables[0].Rows[i][18].ToString();
    //        //    reqMsg.UserName = rst.ResultSet.Tables[0].Rows[i][19].ToString();

    //        //    string[] splitChar = new string[3];
    //        //    splitChar[0] = " --- ";
    //        //    string[] Item = rst.ResultSet.Tables[0].Rows[i][5].ToString().Split(splitChar, System.StringSplitOptions.None);
    //        //    string ItemName = Item[0];
    //        //    string issueTransactionId = rst.ResultSet.Tables[0].Rows[i][2].ToString();

    //        //    OFAMSService.FAAdditionRspMsg rsp = clt.FAAddition(reqMsg);

    //        //    string results = rsp.Status;
    //        //    string resultsDesc = rsp.StatusDesc;
    //        //    string tagno = rsp.TagNumber;
    //        //    string Transaction_ID = rsp.ID;
    //        //    string c = results.Replace('"', ' ').Trim();
    //        //    if (c == "A")
    //        //    {
    //        //        AOBO.Tag_No = tagno;
    //        //        AOBO.Issue_Transaction_ID = rst.ResultSet.Tables[0].Rows[i][2].ToString();
    //        //        AOBO.Issue_Detail_ID = rst.ResultSet.Tables[0].Rows[i][3].ToString();
    //        //        AOBO.OFAMS_Status = results;
    //        //        AOBO.OFAMS_StatusDesc = resultsDesc;
    //        //        AOBO.OFAMS_ID = Transaction_ID;
    //        //        AOBO.Date = DateTime.Now;
    //        //        AOBO.InsertRecord();
    //        //        count += 1 ;
    //        //    }
    //        //    else
    //        //    {
    //        //        // ClientScript.RegisterStartupScript(this.GetType(), "Error:", "alert('" + "testc" + "');", true);
    //        //  //      ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "click", "alert('Error: Item= " + ItemName + ", Issue ID= " + issueTransactionId + ", Status= " + results + ", Status Description= " + resultsDesc + "')", true);
    //        //         //lblError.Text = resultsDesc;
    //        //        lblError.Text = lblError.Text  + " Item= " + ItemName + ", Issue ID= " + issueTransactionId + ", Status= " + results + ", Status Description= " + resultsDesc  +". ";
    //        //    }
    //        //}
    //        //ScriptManager.RegisterStartupScript(this.UpdatePanel1, this.GetType(), "click", "alert('" + count + " Item(s) have been added into OFAMS Successfully, for detail please review OFAMS Addition Report!')", true);    
    //        ////fillGVList();
    //        //    }
    //        //}
    //    }
    //}



//using System;
//using System.Collections.Generic;
//using System.Linq; 
//using System.Text; 
//using System.Security.Cryptography; 
//using System.IO;  
//namespace lockTest 
//{     
//    class Program     
//    {         
//        static void Main(string[] args) 
//        {
//                 string hash = GetHash("lockTest.pdb"); 
//                 Console.WriteLine("Hash: {0}", hash);              
//                 Console.ReadKey();         
//        }          
//        public static string GetHash(string pathSrc)
//        {             
//            string pathDest = "copy_" + pathSrc;              
//            File.Copy(pathSrc, pathDest, true);
//            String md5Result;             
//            StringBuilder sb = new StringBuilder();
//            MD5 md5Hasher = MD5.Create();
//            using (FileStream fs = File.OpenRead(pathDest))             
//            {                 
//                foreach (Byte b in md5Hasher.ComputeHash(fs))                     
//                        sb.Append(b.ToString("x2").ToLower()); 
//            }              
//            md5Result = sb.ToString();
//            File.Delete(pathDest);
//            return md5Result;         
//        }     
//    } 
//}




}