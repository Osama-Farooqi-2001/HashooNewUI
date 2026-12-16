using Modules.Common;
using RFQ.BAL.Transaction;
using Security.SecurityBOL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RFQ_Transaction_RFQSupplierResponse : System.Web.UI.Page
{

    #region "Declaration"
    int FormID = 367;
    private RFQBO RFQBO;
    private SystemActivityBusinessObject saBO;
    int qtyTotal = 0;
    int grQtyTotal = 0;
    decimal sum = 0;
    public DataTable dtQuestionItemDetail()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("RFQ_ID");
        dt.Columns.Add("RFQ_ITEM_DETAIL_ID");
        dt.Columns.Add("Supplier_ID");
        dt.Columns.Add("Unit_Price");
        dt.Columns.Add("Remarks");
        dt.Columns.Add("Alternate_price");
        dt.Columns.Add("Additional_Cost");
        return dt;
    }

    public DataTable dtQuestionDetail()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("RFQ_ID");
        dt.Columns.Add("RFQ_Question_Detail_ID");
        dt.Columns.Add("Supplier_ID");
        dt.Columns.Add("Response");
        dt.Columns.Add("Remarks");
        return dt;
    }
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
    #region "Procedures"
    private void fillAttachmentDetail(DataSet ds)
    {
        if (ds.Tables[0].Rows.Count == 0)
        {
            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
            //; // add empty row
            this.gvSupplierAttachment.DataSource = ds.Tables[0];
            this.gvSupplierAttachment.DataBind();
            this.gvSupplierAttachment.Rows[0].Visible = false;
            this.gvSupplierAttachment.Rows[0].Controls.Clear();
            this.gvSupplierAttachment.Rows[0].Cells.Clear();
        }
        else
        {
            gvSupplierAttachment.DataSource = ds.Tables[0];
            gvSupplierAttachment.DataBind();
        }
        this.lblError.Text = "";
    }
    private void fillGVAttachmentDetail()
    {
        Result rst = RFQBO.RFQSupplierResponseAttachmentDetailGetData(long.Parse(hdnRFQID.Value), long.Parse(AppUtility.GetSupplierID), int.Parse(hdnEnvelopID.Value));
        if ((bool)rst.IsSuccessful)
        {
            fillAttachmentDetail(rst.ResultSet);
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private void fillSupplierResponseSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        repSupplierResponse.DataSource = rst.ResultSet.Tables[0];
        repSupplierResponse.DataBind();
        fillgvSupplierResponseQuestionDetail(EnvelopID);
    }
    private void fillgvSupplierResponseQuestionDetail(int EnvelopID)
    {
        Repeater r = null;
        string gv = "";
        string gv1 = "";
        r = repSupplierResponse;
        gv = "gvSupplierResponse";
        gv1 = "gvSupplierItemResponse";

        foreach (RepeaterItem item in r.Items)
        {
            GridView gvSupplierQualificationResponse = item.FindControl(gv) as GridView;
            HiddenField hdnIsPriceSection = item.FindControl("hdnIsPriceSection") as HiddenField;
            HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
            if (EnvelopID == 3 && hdnIsPriceSection.Value == "True")
            {
                gvSupplierQualificationResponse.Visible = false;
                GridView gvSupplierQualificationItemResponse = item.FindControl(gv1) as GridView;
                gvSupplierQualificationItemResponse.Visible = true;
                Result rst = RFQBO.RFQSupplierResponseQuestionItemDetailGetData(long.Parse(hdnRFQID.Value), 3, long.Parse(hdnSectionDetailID.Value), long.Parse(AppUtility.GetSupplierID));
                gvSupplierQualificationItemResponse.DataSource = rst.ResultSet.Tables[0];
                gvSupplierQualificationItemResponse.DataBind();
            }
            else
            {
                Result rst = RFQBO.RFQSupplierResponseQuestionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID, long.Parse(hdnSectionDetailID.Value), long.Parse(AppUtility.GetSupplierID));
                if ((bool)rst.IsSuccessful)
                {
                    gvSupplierQualificationResponse.Visible = true;
                    gvSupplierQualificationResponse.DataSource = rst.ResultSet.Tables[0];
                    gvSupplierQualificationResponse.DataBind();
                    this.lblError.Text = "";
                }
                else
                {
                    this.lblError.Visible = true;
                    this.lblError.Text = rst.Message.ToString();
                }
            }

        }
    }
    private void PopulateBusniessObjectQuestionDetail(DataTable dt)
    {
        RFQBO.RFQ_Supplier_Question_Response_Detail = dt;
        RFQBO.Created_By_ID = Int64.Parse(AppUtility.GetSupplierID);
        RFQBO.Created_By_Date = DateTime.Now;
    }
    private void PopulateBusniessObjectQuestionItemDetail(DataTable dt)
    {
        RFQBO.RFQ_Supplier_Item_Response_Detail = dt;
        RFQBO.Created_By_ID = Int64.Parse(AppUtility.GetSupplierID);
        RFQBO.Created_By_Date = DateTime.Now;
    }
    #endregion
    #region "Events"
    protected void Page_Load(object sender, EventArgs e)
    {
        RFQBO = new RFQBO();
        saBO = new SystemActivityBusinessObject();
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
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                        //Alert.Show("You aren't allowed to access the page!");
                        //Response.Redirect("~/Dashboard.aspx", true);
                    }
                }

                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                    {
                        if (Session["RFQID"] != null && Session["RFQID"] != null)
                        {
                            //RFQID = long.Parse(Session["RFQID"].ToString());
                            this.likBackButton.PostBackUrl = "RFQ.aspx";
                            this.hdnRFQID.Value = Session["RFQID"].ToString();
                            int EnvelopID = int.Parse(Session["EnvelopID"].ToString());
                            hdnEnvelopID.Value = Session["EnvelopID"].ToString();
                            fillSupplierResponseSectionDetail(EnvelopID);
                            fillGVAttachmentDetail();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Some error has been occured please try again!');window.location='../../Dashboard.aspx';", true);
                            //Alert.Show("Some error has been occured please try again!");
                            //Response.Redirect("~/Dashboard.aspx", true);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    //Alert.Show("You aren't allowed to access the page!");
                    //Response.Redirect("~/Dashboard.aspx", true);
                }


            }
        }

    }
    protected void BtnSupplierSubmitResponse_Click(object sender, EventArgs e)
    {
        foreach (RepeaterItem repSupplierResponseItem in repSupplierResponse.Items)
        {
            HiddenField hdnIsPriceSection = (HiddenField)repSupplierResponseItem.FindControl("hdnIsPriceSection");
            if (hdnIsPriceSection.Value == "True")
            {
                DataTable QuestionItemDetaildt = dtQuestionItemDetail();
                GridView gvSupplierItemResponse = (GridView)repSupplierResponseItem.FindControl("gvSupplierItemResponse");
                foreach (GridViewRow row in gvSupplierItemResponse.Rows)
                {
                    TextBox txtUnitPrice = (TextBox)row.FindControl("txtUnitPrice");
                    TextBox txtRemarks = (TextBox)row.FindControl("txtRemarks");
                    TextBox txtadditionalcost = (TextBox)row.FindControl("txtadditionalcost");
                    TextBox txtalternateprice = (TextBox)row.FindControl("txtalternateprice");
                    if (gvSupplierItemResponse.DataKeys[row.RowIndex].Values[0].ToString() == "0")
                    {
                        //Insert record 
                        if (txtUnitPrice.Text != "")
                        {
                            long RFQ_Item_Detail_ID = Convert.ToInt64(gvSupplierItemResponse.DataKeys[row.RowIndex].Values[1].ToString());
                            DataRow dr = QuestionItemDetaildt.NewRow();
                            dr["RFQ_ID"] = hdnRFQID.Value;
                            dr["RFQ_ITEM_DETAIL_ID"] = RFQ_Item_Detail_ID;
                            dr["Supplier_ID"] = AppUtility.GetSupplierID;
                            dr["Unit_Price"] = txtUnitPrice.Text.ToString().Trim();
                            dr["Remarks"] = txtRemarks.Text.ToString().Trim();
                            dr["Alternate_price"] = txtalternateprice.Text.ToString().Trim();
                            dr["Additional_Cost"] = txtadditionalcost.Text.ToString().Trim();
                            QuestionItemDetaildt.Rows.Add(dr);
                            QuestionItemDetaildt.AcceptChanges();
                        }
                        else { lblError.Text = "Please provide responses against all the questions & items."; return; }
                    }
                    else
                    {
                        long RFQ_Item_Detail_ID = Convert.ToInt64(gvSupplierItemResponse.DataKeys[row.RowIndex].Values[1].ToString());
                        RFQBO.RFQSupplierResponseQuestionItemDetailUpdate(Convert.ToInt32(RFQ_Item_Detail_ID), Convert.ToInt32(AppUtility.GetSupplierID), txtUnitPrice.Text.ToString().Trim(), txtRemarks.Text.ToString().Trim(), 1, txtalternateprice.Text.ToString().Trim(), txtadditionalcost.Text.ToString().Trim());
                    }

                }
                PopulateBusniessObjectQuestionItemDetail(QuestionItemDetaildt);
                RFQBO.RFQSupplierResponseQuestionItemDetailInsert();
            }
            else if (hdnIsPriceSection.Value == "False")
            {
                DataTable QuestionDetaildt = dtQuestionDetail();
                GridView gvSupplierResponse = (GridView)repSupplierResponseItem.FindControl("gvSupplierResponse");
                foreach (GridViewRow row in gvSupplierResponse.Rows)
                {
                    TextBox txtSupplierResponse = (TextBox)row.FindControl("txtSupplierResponse");
                    if (gvSupplierResponse.DataKeys[row.RowIndex].Values[0].ToString() == "0")
                    {
                        if (txtSupplierResponse.Text != "")
                        {
                            long RFQ_Question_Detail_ID = Convert.ToInt64(gvSupplierResponse.DataKeys[row.RowIndex].Values[1].ToString());
                            DataRow dr = QuestionDetaildt.NewRow();
                            dr["RFQ_ID"] = hdnRFQID.Value;
                            dr["RFQ_Question_Detail_ID"] = RFQ_Question_Detail_ID;
                            dr["Supplier_ID"] = AppUtility.GetSupplierID;
                            dr["Response"] = txtSupplierResponse.Text.ToString().Trim();
                            dr["Remarks"] = "";
                            QuestionDetaildt.Rows.Add(dr);
                            QuestionDetaildt.AcceptChanges();
                        }
                        else { lblError.Text = "Please provide responses against all the questions and items."; return; }
                    }
                    else
                    {
                        long RFQ_Question_Detail_ID = Convert.ToInt64(gvSupplierResponse.DataKeys[row.RowIndex].Values[1].ToString());
                        RFQBO.RFQSupplierResponseQuestionItemDetailUpdate(Convert.ToInt32(RFQ_Question_Detail_ID), Convert.ToInt32(AppUtility.GetSupplierID), "", txtSupplierResponse.Text.ToString().Trim(), 2, "", "");
                    }
                }
                PopulateBusniessObjectQuestionDetail(QuestionDetaildt);
                Result rst = RFQBO.RFQSupplierResponseQuestionDetailInsert();
                if ((bool)rst.IsSuccessful)
                {
                   // Result rstActivity = saBO.InsertRecord(User.Identity.Name, hdnRFQID.Value, FormID, ActivityTypes.Edit_Supplier_Response, AppUtility.GetSupplierID, "");
                }
            }
        }
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.RFQUpdateEnvelopResponse(long.Parse(AppUtility.GetSupplierID), int.Parse(hdnEnvelopID.Value));
        Session["RFQ_ID"] = hdnRFQID.Value.ToString();
        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx?RFQID=" + hdnRFQID.Value.ToString() + "'", true);
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
        //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx?RFQID=" + hdnRFQID.Value.ToString() + "'", true);
    }

    protected void gvAttachmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = default(Result);
        string fileName = null;
        if (e.CommandName == "Add")
        {
            FileUpload fuAttachment = (FileUpload)this.gvSupplierAttachment.FooterRow.FindControl("fuAttachmentAdd");
            RequiredFieldValidator rfvAttachment = (RequiredFieldValidator)this.gvSupplierAttachment.FooterRow.FindControl("rfvAttachmentAdd");
            rfvAttachment.Enabled = true;

            TextBox txtAttachmentCommentsAdd = (TextBox)this.gvSupplierAttachment.FooterRow.FindControl("txtAttachmentCommentsAdd");

            int companyid = UserProfileInfo.GetProfile.CompanyID;

            if (Page.IsValid == true)
            {
                if (fuAttachment.HasFile)
                {
                    //set filename= "-SVF.doc" AttachmentDetailID will be set in SP after insert
                    //Extension = System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName);
                    fileName = fuAttachment.PostedFile.FileName;
                    fileName = string.Concat(companyid.ToString() + "-", this.hdnRFQID.Value, "-", AppUtility.GetSupplierID, "-" + fileName);
                    this.RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
                    this.RFQBO.Envelop_ID = int.Parse(hdnEnvelopID.Value);
                    this.RFQBO.SupplierID = long.Parse(AppUtility.GetSupplierID);
                    this.RFQBO.Attachment = fileName;
                    this.RFQBO.SupplierAttachmentComments = txtAttachmentCommentsAdd.Text;
                    this.RFQBO.Created_By_ID = long.Parse(AppUtility.GetSupplierID);
                    this.RFQBO.Created_By_Date = DateTime.Now;
                    rst = this.RFQBO.RFQSupplierResponseAttachmentInsertRecord();

                    if ((bool)rst.IsSuccessful)
                    {
                        //rst gets fname as "IND080900001-ADID-SVF.doc"
                        string SaveLocation = Server.MapPath("~/RFQAttachment/SupplierAttachment") + "\\" + fileName;
                        fuAttachment.PostedFile.SaveAs(SaveLocation);

                        //Result rstActivity = saBO.InsertRecord(User.Identity.Name, rst.Identity.ToString(), FormID, ActivityTypes.Create_Supplier_Response_Attachment, AppUtility.GetSupplierID, "");
                        //if ((bool)rstActivity.IsSuccessful)
                        //{
                            this.lblError.Visible = false;
                            this.lblError.Text = "";
                            this.gvSupplierAttachment.EditIndex = -1;
                            this.fillGVAttachmentDetail();
                        //}
                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = rst.Message.ToString();
                    }
                }
                else
                {
                    Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>");
                    return;
                }
            }
        }
    }
    protected void gvAttachmentDetail_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        Result rst = default(Result);
        string fileName = this.gvSupplierAttachment.Rows[e.RowIndex].Cells[3].Text;
        long RFQSupplierItemResponseDetailID = Convert.ToInt32(gvSupplierAttachment.DataKeys[e.RowIndex].Values[0].ToString());
        //AttachmentDeleteRecord(fileName, RFQAttachDetailID, 'S');
        rst = this.RFQBO.RFQSupplierResponseAttachmentDeleteRecord(RFQSupplierItemResponseDetailID);

        if ((bool)rst.IsSuccessful)
        {
            System.IO.File.Delete(Server.MapPath("~/RFQAttachment/SupplierAttachment") + "\\" + fileName);
            //deleting file
          //  Result rstActivity = saBO.InsertRecord(User.Identity.Name, rst.Identity.ToString(), FormID, ActivityTypes.Delete_Supplier_Response_Attachment, AppUtility.GetSupplierID, "");
            //if ((bool)rstActivity.IsSuccessful)
            //{
                this.lblError.Visible = false;
                this.lblError.Text = "";
                this.gvSupplierAttachment.ShowFooter = true;
                this.gvSupplierAttachment.EditIndex = -1;
                this.fillGVAttachmentDetail();
            //}
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }

    }

    //TextBox txtItemID = (TextBox)repSupplierResponse.FindControl("txtItemID");
    //TextBox txtItemDescription = (TextBox)rptItem.FindControl("txtItemDescription");
    //DropDownList ddlUnitsOfMeasurement = (DropDownList)rptItem.FindControl("ddlUnitsOfMeasurement");
    //TextBox txtQuantity = (TextBox)rptItem.FindControl("txtQuantity");
    //QuestionItemDetailPopulateBusniessObjects(
    //                                        null,
    //                                        "Insert",
    //                                        long.Parse(hdnRFQID.Value),
    //                                        Int32.Parse(hdnCommercialEnvelopID.Value),
    //                                        Int32.Parse(hdnSectionDetailID.Value),
    //                                        txtItemID.Text,
    //                                        txtItemDescription.Text,
    //                                        Int32.Parse(ddlUnitsOfMeasurement.SelectedValue),
    //                                        decimal.Parse(txtQuantity.Text),
    //                                        null);
    //Result rst = RFQBO.RFQQuestionItemDetailInsert();
    protected void gvSupplierItemResponse_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Unitprice")
        {
            int row = int.Parse(e.CommandArgument.ToString());
            GridView gvSupplierItemResponse = sender as GridView;
            RepeaterItem item = gvSupplierItemResponse.NamingContainer as RepeaterItem;
            TextBox txttotal = (TextBox)item.FindControl("txtTotal");



            Label lblTotalqty = (Label)item.FindControl("lblTotalqty");
            lblTotalqty.Text += string.Format("{0:###,##0.##}", txttotal.Text);


            //TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
            //DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
            //TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
            //HiddenField hdnRFQItemDetailID = (HiddenField)item.FindControl("hdnRFQItemDetailID");
            //Button btnPriceSave = (Button)item.FindControl("btnPriceSave");
            //Label lblSequenceNo = (Label)item.FindControl("lblSequenceNo");
            //TextBox txtSequenceNo = (TextBox)item.FindControl("txtSequenceNo");

            //int totalprice = Convert.ToInt32(gvSupplierItemResponse.Rows[row].Cells[4].Text.Trim().ToString()) * Convert.ToInt32(gvSupplierItemResponse.Rows[row].Cells[2].Text.Trim().ToString());
            //gvSupplierItemResponse.Rows[row].Cells[5].Text = totalprice.ToString();




        }

    }



    //protected void txtUnitPrice_TextChanged(object sender, EventArgs e)
    //{
    //    GridView gvSupplierItemResponse = sender as GridView;
    //    RepeaterItem item = gvSupplierItemResponse.NamingContainer as RepeaterItem;
    //     int totalprice = Convert.ToInt32(gvSupplierItemResponse.Rows[row].Cells[4].Text.Trim().ToString()) * Convert.ToInt32(gvSupplierItemResponse.Rows[row].Cells[2].Text.Trim().ToString());
    //        gvSupplierItemResponse.Rows[row].Cells[5].Text = totalprice.ToString();
    //}
    protected void txtadditionalcost_TextChanged(object sender, EventArgs e)
    {
        try
        {
            GridViewRow currentRow = (GridViewRow)((TextBox)sender).Parent.Parent.Parent.Parent;

            TextBox tb2 = (TextBox)currentRow.FindControl("txtadditionalcost");
            if (tb2.Text != "")
            {
                String tb1 = currentRow.Cells[2].Text.ToString();
                TextBox tb4 = (TextBox)currentRow.FindControl("txtadditionalcost");
                TextBox tb3 = (TextBox)currentRow.FindControl("txtTotal");
                TextBox tb5 = (TextBox)currentRow.FindControl("txtUnitPrice");


                //////////TextBox txtunit = (TextBox)sender;
                if (tb3.Text != "")
                {
                    tb3.Text = string.Format("{0:###,##0.00}", Convert.ToDecimal(Convert.ToDouble(tb1) * Convert.ToDouble(tb5.Text) + Convert.ToDouble(tb4.Text)));
                }


            }
            else
            {
                TextBox tb3 = (TextBox)currentRow.FindControl("txtTotal");
                String tb1 = currentRow.Cells[2].Text.ToString();
                TextBox tb5 = (TextBox)currentRow.FindControl("txtUnitPrice");
                tb3.Text = string.Format("{0:###,##0.00}", Convert.ToDecimal(Convert.ToDouble(tb1) * Convert.ToDouble(tb5.Text)));

            }
            foreach (RepeaterItem item in repSupplierResponse.Items)
            {
                GridView gvSupplierItemResponse = item.FindControl("gvSupplierItemResponse") as GridView;
                if (gvSupplierItemResponse.Rows.Count > 0)
                {


                    foreach (GridViewRow row in gvSupplierItemResponse.Rows)
                    {
                        TextBox txtTotal = row.FindControl("txtTotal") as TextBox;
                        Label tb6 = (Label)gvSupplierItemResponse.FooterRow.FindControl("lblTotalqty");
                        if (txtTotal.Text != "")
                        {

                            sum += Convert.ToDecimal(txtTotal.Text);
                            tb6.Text = string.Format("{0:###,##0.00}", sum.ToString());
                        }

                    }

                }

            }



        }
        catch (Exception ex)
        {

            lblError.Text = ex.ToString();
        }

        // RepeaterItem rp1 = ((RepeaterItem)(tb0.NamingContainer));

    }
    protected void txtUnitPrice_TextChanged(object sender, EventArgs e)
    {
        try
        {

            //DataGridItem item = (DataGridItem)((TextBox)sender).NamingContainer;
            //TextBox TextBox2 = (TextBox)item.FindControl("TextBox2");

            GridViewRow currentRow = (GridViewRow)((TextBox)sender).Parent.Parent.Parent.Parent;


            TextBox tb2 = (TextBox)currentRow.FindControl("txtUnitPrice");
            if (tb2.Text != "")
            {
                String tb1 = currentRow.Cells[2].Text.ToString();
                TextBox tb4 = (TextBox)currentRow.FindControl("txtUnitPrice");
                TextBox tb3 = (TextBox)currentRow.FindControl("txtTotal");
                TextBox tb5 = (TextBox)currentRow.FindControl("txtadditionalcost");

                if (tb5.Text == "")
                {
                    tb3.Text = string.Format("{0:###,##0.00}", Convert.ToDecimal(Convert.ToDecimal(tb1) * Convert.ToDecimal(tb4.Text)));
                    //  tb6.Text = string.Format("{0:###,##0.##}", tb3.Text);
                }
                else
                {
                    tb3.Text = string.Format("{0:###,##0.00}", Convert.ToDecimal(Convert.ToDouble(tb1) * Convert.ToDouble(tb4.Text) + Convert.ToDouble(tb5.Text)));
                }


            }

            else
            {
                TextBox tb3 = (TextBox)currentRow.FindControl("txtTotal");
                tb3.Text = "";

                //Label tb6 = (Label)gvSupplierItemResponse.FooterRow.FindControl("lblTotalqty");
                //tb6.Text = "";
            }
            foreach (RepeaterItem item in repSupplierResponse.Items)
            {
                GridView gvSupplierItemResponse = item.FindControl("gvSupplierItemResponse") as GridView;
                if (gvSupplierItemResponse.Rows.Count > 0)
                {

                    Label tb6 = (Label)gvSupplierItemResponse.FooterRow.FindControl("lblTotalqty");
                    tb6.Text = "0.00";
                    foreach (GridViewRow row in gvSupplierItemResponse.Rows)
                    {
                        TextBox txtTotal = row.FindControl("txtTotal") as TextBox;



                        if (txtTotal.Text != "")
                        {

                            sum += Convert.ToDecimal(Convert.ToDecimal(txtTotal.Text));
                            tb6.Text = string.Format("{0:###,##0.00}", sum.ToString());
                        }

                    }

                }

            }
        }
        catch (Exception ex)
        {

            lblError.Text = ex.ToString();
        }

        // RepeaterItem rp1 = ((RepeaterItem)(tb0.NamingContainer));

    }


    protected void gvSupplierItemResponse_RowDataBound(object sender, GridViewRowEventArgs e)
    {



        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TextBox txtTotal = (TextBox)e.Row.FindControl("txtTotal");
            //TextBox tb3 = (TextBox)currentRow.FindControl("txtTotal");
            if (txtTotal.Text != "")
            {
                int tmpTotal = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "totalPrice"));
                qtyTotal += tmpTotal;
                grQtyTotal += Convert.ToInt32(tmpTotal);

            }

        }
        if (e.Row.RowType == DataControlRowType.Footer)
        {
            Label lblTotalqty = (Label)e.Row.FindControl("lblTotalqty");
            lblTotalqty.Text = string.Format("{0:###,##0.00}", grQtyTotal);
        }
    }
    #endregion







   
}   