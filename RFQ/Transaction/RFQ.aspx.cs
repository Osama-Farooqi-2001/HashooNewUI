 using Modules.Common;
using RFQ.BAL.Transaction;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

public partial class RFQ_Transaction_RFQ : System.Web.UI.Page
{

    #region "Declaration"
    int FormID = 353;
    string clonecheck;
    int Cancelawardbtncount = 0;
    private RFQBO RFQBO;
    private string CoName;
    RepeaterItem rit;
    int counts;
    private SystemActivityBusinessObject saBO;
    #endregion

    #region "Events" 
    protected void btnCommercialCancel_Click(object sender, EventArgs e)
    {
        ddlCommercialSectionType.SelectedIndex = -1;
        txtCommercialSectionDesription.Text = string.Empty;
        hdnIsPriceSection.Value = "";
        btnCommercialOkay.Text = "Save";
    }
    protected void btnTechnicalCancel_Click (object sender, EventArgs e)
    {
        ddlTechnicalSectionType.SelectedIndex = -1;
        txtTechnicalSectionDesription.Text = string.Empty;
        btnTechnicalOkay.Text = "Save";
    }
    protected void btnFreezeEnvelop_Click(object sender, EventArgs e)
    {
        Result rst = RFQBO.UpdateFreezeRFQ(long.Parse(hdnRFQID.Value));
        if ((bool)rst.IsSuccessful)
        {
            Result  rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 28, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 24);
            btnFreezeEnvelop.Visible = false;
            btnQuestionComparative.Visible = true;
            if (ddlIsCommercialEnvelope.SelectedValue == "True")
            {
                btnSenarioAnalysis.Visible = true;
            }
            else
            {
                btnSenarioAnalysis.Visible = false;
            } 
        }
    }
    protected void btnSenarioAnalysis_Click(object sender, EventArgs e)
    {
        Session["RFQ_ID"] = hdnRFQID.Value;
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Reports/ComparativeStatement.aspx?OperationMode=Add'", true);
    }
    protected void btnEditTechanicalSection_Click(object sender, EventArgs e)
    {
        if (btnEditTechanicalSection.Text == "Edit")
        {
            TechnicalEnvelopVisable(true);
            btnEditTechanicalSection.Text = "Close";
        }
        else if (btnEditTechanicalSection.Text == "Close")
        {
            TechnicalEnvelopVisable(false);
            btnEditTechanicalSection.Text = "Edit";
        }
    }
    protected void btnEditCommercialSection_Click(object sender, EventArgs e)
    {
        if (btnEditCommercialSection.Text == "Edit")
        {
            CommercailEnvelopVisable(true);
            btnEditCommercialSection.Text = "Close";
        }
        else if (btnEditCommercialSection.Text == "Close")
        {
            CommercailEnvelopVisable(false);
            btnEditCommercialSection.Text = "Edit";
        }
    }
    protected void btnPriceCancel_Click(object sender, EventArgs e)
    {
        Button btnPriceCancel = (Button)sender;
        Button btnPriceSave = (Button)btnPriceCancel.FindControl("btnPriceSave");
        var item = (RepeaterItem)btnPriceCancel.NamingContainer;
        TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
        TextBox txtItemID = (TextBox)item.FindControl("txtItemID");
        DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
        TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
        Label lblSequenceNo = (Label)item.FindControl("lblSequenceNo");
        TextBox txtSequenceNo = (TextBox)item.FindControl("txtSequenceNo");
        txtItemDescription.Text = string.Empty;
        txtItemID.Text = string.Empty;
        ddlUnitsOfMeasurement.SelectedIndex = -1;
        txtQuantity.Text = string.Empty;
        txtSequenceNo.Text = string.Empty;
        lblSequenceNo.Visible = false;
        txtSequenceNo.Visible = false;
        btnPriceSave.Text = "Save";
        
    }
    public void gvSupplierResponse_RowDataBound(object sender, GridViewRowEventArgs e)
     {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string ResponseStatus = e.Row.Cells[1].Text;
            Button btnCommercialResponse = (Button)e.Row.FindControl("btnCommercialResponse");
            Button btnTechnicalResponse = (Button)e.Row.FindControl("btnTechnicalResponse");
            Button btnReminder = (Button)e.Row.FindControl("btnReminder");
                  if (ddlViewResponsOption.SelectedValue.ToString() == "1")
                  {
                      if (ResponseStatus == "Bid Submitted" && ddlIsTechnicalEnvelope.SelectedValue == "True")
                      {
                          btnTechnicalResponse.Visible = true;
                      }
                      else
                      {
                          btnTechnicalResponse.Visible = false;
                      }

                      if (ResponseStatus == "Bid Submitted" && ddlIsCommercialEnvelope.SelectedValue == "True")
                      {
                          btnCommercialResponse.Visible = true;
                      }
                      else
                      {
                          btnCommercialResponse.Visible = false;
                      }
                  }
                  else
                  {
                      if (ResponseStatus == "Bid Submitted" && hdnStatus.Value == "6")
                      {
                          if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                          {
                              btnTechnicalResponse.Visible = true;
                          }
                          else
                          {
                              btnTechnicalResponse.Visible = false;
                          }
                          btnCommercialResponse.Visible = true;
                      }
                      else
                      {
                          if (btnCStartEvalution.Visible == false)
                          {
                              if (ddlIsCommercialEnvelope.SelectedValue == "True")
                              {
                                  btnCommercialResponse.Visible = true;
                              }   
                          }
                          else
                          {
                              btnCommercialResponse.Visible = false;
                          }
                      }
                  }
            
                  if (ResponseStatus == "No Response" && hdnStatus.Value == "2")
                    {
                      btnReminder.Visible = true;
                    }
                 else
                    {
                      btnReminder.Visible = false;
                    }
        }
    }
    protected void gvSupplierResponse_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Reminder"))
        {
            int row = int.Parse(e.CommandArgument.ToString());        
            GridViewRow rowss = gvSupplierResponse.Rows[row];
            string suppliername = rowss.Cells[0].Text;
            ReminderSendMailToSupplier(lbrfqid.Text, long.Parse(hdnRFQID.Value), 332, 0, Convert.ToInt32(gvSupplierResponse.DataKeys[row].Values[0].ToString()));
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Reminder email has been sent to the supplier.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
        }

        if (e.CommandName.Equals("CommericalOpenResponse"))
        {
            int row = int.Parse(e.CommandArgument.ToString());
            GridViewRow rowss = gvSupplierResponse.Rows[row];
            string suppliername = rowss.Cells[0].Text;
            long SupplierID = Convert.ToInt32(gvSupplierResponse.DataKeys[row].Values[0].ToString());
            int EnvelopID = 3;
            long RFQ_ID = Convert.ToInt32(hdnRFQID.Value);
            Session["RFQID"] = RFQ_ID;
            Session["Supplier_ID"] = SupplierID;
            Session["EnvelopID"] = EnvelopID;
            Session["Suppliername"] = suppliername;
            Session["project1"] = lbproject.Text;
            Session["rfqtitle1"] = lbrfqtitle.Text;
            Session["rfqid1"] = lbrfqid.Text;
            Session["property1"] = lbproperty.Text;
            Session["Status1"] = lblStatus.Text;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQResponseView.aspx'", true);
        }



        if (e.CommandName.Equals("TechnicalOpenResponse"))
        {
            int row = int.Parse(e.CommandArgument.ToString());
            GridViewRow rowss = gvSupplierResponse.Rows[row];
            string suppliername = rowss.Cells[0].Text;
            long SupplierID = Convert.ToInt32(gvSupplierResponse.DataKeys[row].Values[0].ToString());
            int EnvelopID = 2;
            long RFQ_ID = Convert.ToInt32(hdnRFQID.Value);
            Session["RFQID"] = RFQ_ID;
            Session["Supplier_ID"] = SupplierID;
            Session["EnvelopID"] = EnvelopID;
            Session["Suppliername"] = suppliername;
            Session["project1"] = lbproject.Text;
            Session["rfqtitle1"] = lbrfqtitle.Text;
            Session["rfqid1"] = lbrfqid.Text;
            Session["property1"] = lbproperty.Text;
            Session["Status1"] = lblStatus.Text;
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQResponseView.aspx'", true);
        }
        if (e.CommandName.Equals("Awardsubmit"))
        {
            int row = int.Parse(e.CommandArgument.ToString());
            long SupplierID = Convert.ToInt32(gvSupplierResponse.DataKeys[row].Values[0].ToString());
            GridViewRow rowss = gvSupplierResponse.Rows[row];
            long RFQ_ID = Convert.ToInt32(hdnRFQID.Value);
            Result rst1 = RFQBO.GetAwarded(Convert.ToInt32(hdnRFQID.Value));
            if (rst1.ResultSet.Tables[0].Rows.Count > 0 && rst1.ResultSet.Tables[0].Rows[0][5].ToString() == "True")
            {            
                int EnvelopID = 3;
                long RFQID = Convert.ToInt32(hdnRFQID.Value);
                Session["RFQID"] = RFQID;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The RFQ is already awarded.');window.location.href='../../Dashboard.aspx'", true);
            }
        }
    }
   
    protected void Page_Load(object sender, EventArgs e)
     {
        RFQBO = new RFQBO();
        saBO = new SystemActivityBusinessObject();
        if (!Page.IsPostBack)
        {
            if (UserRights == null)
            {
                Security.SecurityBOL.LoginBusinessObject userBO = new Security.SecurityBOL.LoginBusinessObject();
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
                
                if (!string.IsNullOrEmpty(Session["RFQ_ID"].ToString()))
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                    {
                        if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                        {
                            loadstartupdate();
                            setEnableControls(false);
                            setEnableControlsForEmail(false);
                            setEnableControlsForSupplier(false);
                            if (Session["RFQ_ID"] != null)
                            {
                                hdnRFQID.Value = Session["RFQ_ID"].ToString().Trim();
                            }
                            long RFQID = long.Parse(hdnRFQID.Value);
                            ceDeliveryDate.StartDate = DateTime.Today;
                            ceClosingDate.StartDate = DateTime.Today;
                            ceAutoPublishDate.StartDate = DateTime.Today;
                            //long RFQID = long.Parse(Request.QueryString["RFQID"].ToString().Trim());
                            if (Session["UserType"].ToString() == "S")
                            {
                                Label3.Visible = false;
                                txtComments.Visible = false;
                                txtClosingDate.Enabled = false;
                                Result rstvalidate = RFQBO.IsSupplierValidateByRFQ(RFQID, long.Parse(AppUtility.GetSupplierID.ToString().Trim()));
                                if ((bool)rstvalidate.IsSuccessful)
                                {
                                    if (rstvalidate.ResultSet.Tables.Count > 0)
                                    {
                                        if (rstvalidate.ResultSet.Tables[0].Rows.Count > 0)
                                        {
                                            ViewState["Is_Supplier_Accepted"] = rstvalidate.ResultSet.Tables[0].Rows[0]["Is_Supplier_Accepted"].ToString();
                                            ViewState["Is_Supplier_Replied"] = rstvalidate.ResultSet.Tables[0].Rows[0]["Is_Supplier_Replied"].ToString();
                                            rst = RFQBO.RFQGetMasterData(RFQID);
                                            pnlCollapsible_Approvals.Visible = false;
                                            pnlApprovals.Visible = false;
                                            Panel1.Visible = false;
                                            Panel2.Visible = false;
                                            GetRFQData(rst.ResultSet);
                                            CommercailEnvelopVisable(false);
                                            TechnicalEnvelopVisable(false);
                                            loadSignatories();
                                        }
                                        else
                                        {
                                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not View this page because you are not invited to you!');window.location='../../RFQ/Transaction/RFQList.aspx';", true);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                txtComments.Visible = true;
                                rst = RFQBO.RFQGetMasterData(RFQID);
                                GetRFQData(rst.ResultSet);
                                CommercailEnvelopVisable(false);
                                TechnicalEnvelopVisable(false);
                                loadSignatories();
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to edit this page!');window.location='RFQList.aspx';", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                    }
                }
                else
                {
                    Response.Redirect("~/Dashboard.aspx", true);
                }
            }
        }
        if (Session["ViewResponseBack"] == "1")
        {
            TabContainerMyRFQ.ActiveTabIndex = 6;
            Session["ViewResponseBack"] = "";
        }
        if (Session["btnCStartEvalution"] != null)
        {
            TabContainerMyRFQ.ActiveTabIndex = 6;
            Session["btnCStartEvalution"] = "";
        }
        if (Session["btnTStartEvalution"] != null)
        {
            TabContainerMyRFQ.ActiveTabIndex = 6;
            Session["btnTStartEvalution"] = "";
        }
       
    }
    protected void btnPublish_Click(object sender, EventArgs e)
    {
        try
        {
            Page.Validate("Save");
            if (Page.IsValid == true)
            {
                if (ddlSupplierAccessType.SelectedValue == "1" && gvSupplier.Rows.Count == 0)
                {
                    lblError.Text = "Supplier must be added before publish.";
                    return;
                }

                if (gvEmployeeEmail.Rows.Count == 0)
                {
                    lblError.Text = "Email Recipient must be added before publish.";
                    return;
                }
                Result rst3 = RFQBO.RFQPublishEnvelopDataCheck(long.Parse(hdnRFQID.Value));
                if (ddlIsCommercialEnvelope.SelectedValue == "True")
                {
                    if (rst3.ResultSet.Tables[0].Rows.Count > 0 || rst3.ResultSet.Tables[1].Rows.Count > 0)
                    {
                        if (rst3.ResultSet.Tables[2].Rows.Count == 0 )
                        {
                            lblError.Text = "Please add Items before publish.";
                            return;
                        }
                   }
                    else
                    { 
                            lblError.Text = "Please add Commercial section before publish.";
                            return;
                    }
                }
                if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                {
                    if (rst3.ResultSet.Tables[4].Rows.Count > 0)
                    {
                        if (rst3.ResultSet.Tables[5].Rows.Count == 0)
                        {
                            lblError.Text = "Please add Question before publish.";
                            return;
                        }
                    }
                    else
                    {
                        lblError.Text = "Please add Technical section before publish.";
                        return;
                    }                               
                }
                if (ddlAutoPublication.SelectedValue == "False")
                {
                    Result rst = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 2);
                    if ((bool)rst.IsSuccessful == true)
                    {                       
                        Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 31, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 19);
                        if ((bool)rst1.IsSuccessful)
                        {
                            btnPublish.Visible = false;
                            Session["RFQ_ID"] = hdnRFQID.Value;                         
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The RFQ "+ lbrfqid.Text +" has been published successfully for supplier bid submission.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                            btnSupplierEdit_Click(btnSupplierEdit, e);
                            btnEmployeeEmailEdit_Click(btnEmployeeEmailEdit, e);
                            if (ddlSupplierAccessType.SelectedValue.ToString() == "1")
                            {
                                PublishSendMailToSupplier(lbrfqid.Text, long.Parse(hdnRFQID.Value), 332, 31);
                            }
                        }
                    }
                }
                else
                {
                    lblError.Text = "The RFQ will be published automatically as per the given auto publication date.";
                    return;
                }

            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void btnSubmitBid_Click(object sender, EventArgs e)
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        Result rst = RFQBO.ValidateSupplierResponse(long.Parse(AppUtility.GetSupplierID));
        if (!(bool)rst.IsSuccessful)
        {
            lblError.Text = "Please provide responses against all the questions and items.";
            return;
        }
        else
        {
            RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
            Result rst1 = RFQBO.SuplierAccepted_RejectedBidUpdate(long.Parse(AppUtility.GetSupplierID));
            if ((bool)rst1.IsSuccessful)
            {
                Result rst2 = RFQBO.CheckSupplierBidForActivityy(long.Parse(AppUtility.GetSupplierID));
                if (rst2.ResultSet.Tables[0].Rows.Count == 0)
                {
                    Result rstActivity = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 27, Convert.ToInt32(AppUtility.GetSupplierID), this.txtComments.Text.Trim(), 20);
                }
                lblError.ForeColor = System.Drawing.Color.Green;   
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Your bid has been submitted successfully.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                BidSubmitSendMailToInitiator(lbrfqid.Text, long.Parse(hdnRFQID.Value), 332, 27);
            }
        }
    }
    protected void ddlAutoPublication_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlAutoPublication.SelectedValue == "True")
        {
            txtAutoPublishDate.Visible = true;
            imgAutoPublishDate.Visible = true;
            revAutoPublishDate.Visible = true;
            litAutoPubDate.Visible = true;
        }
        else
        {
            txtAutoPublishDate.Visible = false;
            imgAutoPublishDate.Visible = false;
            revAutoPublishDate.Visible = false;
            litAutoPubDate.Visible = false;
            txtAutoPublishDate.Text = "";
        }
    }
    protected void btnCreateResponse_Click(object sender, EventArgs e)
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        Result rst = RFQBO.SuplierAcceptedResponseUpdate(long.Parse(AppUtility.GetSupplierID), true);
        if ((bool)rst.IsSuccessful)
        {
            btnCreateResponse.Visible = false;
            btnSubmitBid.Visible = true;
            btnQualificationEditResponse.Visible = true;
            btnTechnicalEditResponse.Visible = true;
            btnCommercialEditResponse.Visible = true;
        }
        else
        {
            btnCreateResponse.Visible = true;
            btnSubmitBid.Visible = false;
            btnQualificationEditResponse.Visible = false;
            btnTechnicalEditResponse.Visible = false;
            btnCommercialEditResponse.Visible = false;
        }
    }
    private void RFQAwardtabEnableDisable(long RFQ_ID)
    {
        Result rst1 = RFQBO.GetLastApproval(RFQ_ID);
        if ((bool)rst1.IsSuccessful)
        {
            if ((Convert.ToBoolean(rst1.ResultSet.Tables[0].Rows[0][0]) == true))
            {
                liAward.Visible = true;
                dvAward.Visible = true;
                dvAward.Focus();
                Result rst = RFQBO.GetAwarded(Convert.ToInt32(hdnRFQID.Value));
                ddlAwardSuppliername.DataSource = rst.ResultSet.Tables[2];
                ddlAwardSuppliername.DataTextField = "Supplier_Name";
                ddlAwardSuppliername.DataValueField = "Supplier_ID";
                ddlAwardSuppliername.DataBind();
                ddlAwardSuppliername.Items.Insert(0, new System.Web.UI.WebControls.ListItem("---Select---", "0"));
                DataTable dtProducts = rst.ResultSet.Tables[0];
                BoundField boundField = null;
                //iterate through the columns of the datatable and add them to the gridview
                foreach (DataColumn col in dtProducts.Columns)
                {
                    //initialize the bound field
                    boundField = new BoundField();
                    // TableFooterRow = new 
                    //set the DataField.
                    boundField.DataField = col.ColumnName;
                    boundField.HeaderText = col.ColumnName;
                    if (col.ColumnName == "Item_ID")
                    {
                        boundField.ItemStyle.Width = 100;
                    }
                    gvAward.Columns.Add(boundField);
                }
                
                gvAward.DataSource = dtProducts;
                gvAward.DataBind();
                gvAward.Columns[5].Visible = false;
               gvAward.Columns[6].Visible = false;
                if (rst.ResultSet.Tables[1].Rows.Count > 0)
                {
                    gvAward.Columns[1].Visible = true;
                }
                else
                {
                    gvAward.Columns[1].Visible = false;
                }
              
                foreach (GridViewRow row in gvAward.Rows)
                  {
                      for (int i = 0; i < gvAward.Columns.Count; i++)
                      {        
                          string header = gvAward.Columns[i].HeaderText;
                          string cellText = row.Cells[i].Text;
                      }
                  }
                gvAward.FooterRow.Cells[4].Width = 100;
                gvAward.FooterRow.Cells[4].Text = "Grand Total";
                gvAward.FooterRow.Cells[4].HorizontalAlign = HorizontalAlign.Right;
                int a = 7; 
                for (int i = 6; i < rst.ResultSet.Tables[0].Columns.Count + 1; i++)
                {                      
                    decimal total = rst.ResultSet.Tables[0].AsEnumerable().Sum(r => r.Field<decimal?>(i - 1) ?? 0);
                    gvAward.FooterRow.Cells[a].Text = string.Format("{0:#,###0}",Convert.ToDecimal(total));        
                    a = a + 1;
                }          
            }
            else          
            {
                liAward.Visible = false; ;
                dvAward.Visible = true;
                dvAward.Focus();           
            }
        }
    }
    private void RFQEvalutionFillInviteSuppliersData(long RFQ_ID)
    {
        Result rst;
        rst = RFQBO.RFQPublishGetData(RFQ_ID);
        if ((bool)rst.IsSuccessful)
        {
            litSupplierInvite.Text = rst.ResultSet.Tables[0].AsEnumerable().Select(x => x.Field<string>("Supplier_Name")).Distinct().Count().ToString();
            litResponseReceived.Text = rst.ResultSet.Tables[0].AsEnumerable().Where(x => x["ResponseStatus"].ToString() == "Bid Submitted").ToList().Count.ToString();
            gvSupplierResponse.DataSource = rst.ResultSet.Tables[0];
            gvSupplierResponse.DataBind();
            if (rst.ResultSet.Tables[1].Rows[0][0].ToString() == "True")
            {
                if (hdnStatus.Value == "6" || hdnStatus.Value == "9" || hdnStatus.Value == "5")
                {   
                        gvSupplierResponse.Columns[3].Visible = true;
                }
                else
                {
                    gvSupplierResponse.Columns[3].Visible = false;
                }
            }
            else
            {
                gvSupplierResponse.Columns[3].Visible = false;            
            }
            if (rst.ResultSet.Tables[1].Rows[0][1].ToString() == "True")
            {
                if (hdnStatus.Value == "6" || hdnStatus.Value == "9" || hdnStatus.Value == "5")
                {
                    gvSupplierResponse.Columns[4].Visible = true;
                }
                else
                {
                    gvSupplierResponse.Columns[4].Visible = false;
                }
            }
            else
            {
                gvSupplierResponse.Columns[4].Visible = false;
            }
            if (ddlViewResponsOption.SelectedValue.ToString() == "1")
            {
                 if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                    {
                        gvSupplierResponse.Columns[3].Visible = true;
                     }
                 if (ddlIsCommercialEnvelope.SelectedValue == "True")
                 {
                     gvSupplierResponse.Columns[4].Visible = true;
                 }                                          
            }
            rst = RFQBO.GetLastApproval(RFQ_ID);
            if (rst.ResultSet.Tables[2].Rows.Count > 0)
            {
                gvSupplierResponse.Columns[5].Visible = true;
            }
            else
            {
                gvSupplierResponse.Columns[5].Visible = false;
            }
        }
    }
    protected void btnTStartEvalution_Click(object sender, EventArgs e)
    {
        Result rst = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 5);
        if ((bool)rst.IsSuccessful)
        {
            Result rst1 = RFQBO.RFQStartEvaluationUpdateInviteTable(long.Parse(hdnRFQID.Value), Convert.ToInt32(AppUtility.GetEmployeeID),1);
            liEvalution.Visible = true;
            dvEvalution.Visible = true;
            dvEvalution.Focus();
            RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
            Session["RFQ_ID"] = hdnRFQID.Value;
            rst = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 1025, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 26);      
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
            Session["btnTStartEvalution"] = 5;
        }
    }
    protected void btnCStartEvalution_Click(object sender, EventArgs e)
    {
        if (ddlViewResponsOption.SelectedValue.ToString() == "2" && ddlIsTechnicalEnvelope.SelectedValue == "True")
        {
            if (hdnStatus.Value != "5")
            {
                lblError.Text = "Please start Technical Evaluation before starting Commercial Evaluation in case of sealed sequential.";
                return;
            }
            else
            {
                Result rst = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 6);
                if ((bool)rst.IsSuccessful)
                {
                    Result rst1 = RFQBO.RFQStartEvaluationUpdateInviteTable(long.Parse(hdnRFQID.Value), Convert.ToInt32(AppUtility.GetEmployeeID),2);
                    liEvalution.Visible = true;
                    dvEvalution.Visible = true;
                    dvEvalution.Focus();
                    RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                    Session["RFQ_ID"] = hdnRFQID.Value;
                    rst = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 1025, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 26);
                    Session["btnCStartEvalution"] = 6;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                }
            }
        }
        else  
        {
            Result rst = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 6);
            if ((bool)rst.IsSuccessful)
            {
                Result rst1 = RFQBO.RFQStartEvaluationUpdateInviteTable(long.Parse(hdnRFQID.Value), Convert.ToInt32(AppUtility.GetEmployeeID),2);
                liEvalution.Visible = true; 
                dvEvalution.Visible = true;
                dvEvalution.Focus();
                RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                Session["RFQ_ID"] = hdnRFQID.Value;
                rst = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 1025, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 26);
                Session["btnCStartEvalution"] = 6;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
            }    
        }    
    }
    protected void btnExtendRFQClosingDate_Click(object sender, EventArgs e)
    {
        btnExtendRFQClosingDate.Visible = false;
        btnUpdateClosingDate.Visible = true;
        txtClosingDate.Enabled = true;
        txtClosingTime.Enabled = true;
        imgClosingDate.Visible = true;
       TabContainerMyRFQ.ActiveTabIndex = 0;
    }
    protected void btnUpdateClosingDate_Click(object sender, EventArgs e)
    { 
        Result rst;
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.ClosingDate = ConcatenateDateAndTime(txtClosingDate.Text, txtClosingTime.Text);  
        rst = RFQBO.RFQUpdateClosingDate();
        if ((bool)rst.IsSuccessful)
        {
            Result rst1 = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 2);
            if ((bool)rst1.IsSuccessful)
            {             
                Result rst2 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 26, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 19);
                Session["RFQ_ID"] = hdnRFQID.Value.ToString().Trim();
                PublishSendMailToSupplier(lbrfqid.Text, long.Parse(hdnRFQID.Value), 332, 26);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Closing Date of the RFQ has been extended successfully.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
   
            }
        }
    }
    protected void btnQuestionComparative_Click(object sender, EventArgs e)
    {
        Session["RFQ_ID"] = hdnRFQID.Value;     
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Reports/QuestionComparative.aspx?OperationMode=Add'", true);
    }
 
    #endregion

    #region "Procedure"
    private void CommercailEnvelopStartEvaluationVisable(Boolean status)
    {
        foreach (RepeaterItem ri in repCommercialSection.Items)
        {
                var gvQuestionItemDetail = (GridView)ri.FindControl("gvQuestionItemDetail");
                var txtItemID = (TextBox)ri.FindControl("txtItemID");
                var txtItemDescription = (TextBox)ri.FindControl("txtItemDescription");
                var ddlUnitsOfMeasurement = (DropDownList)ri.FindControl("ddlUnitsOfMeasurement");
                var txtQuantity = (TextBox)ri.FindControl("txtQuantity");
                var lbItemID = (Label)ri.FindControl("lbItemID");
                var lbUnitsOfMeasurement = (Label)ri.FindControl("lbUnitsOfMeasurement");
                var lbItemDescription = (Label)ri.FindControl("lbItemDescription");
                var lbQuantity = (Label)ri.FindControl("lbQuantity");
                var lblSequenceNo = (Label)ri.FindControl("lblSequenceNo");
                lbItemID.Visible= status;
                lbUnitsOfMeasurement.Visible= status;
                lbItemDescription.Visible= status;
                lbQuantity.Visible= status;
                lblSequenceNo.Visible = status;
                txtItemID.Visible = status;
                txtItemDescription.Visible = status;
                ddlUnitsOfMeasurement.Visible = status;
                txtQuantity.Visible = status;
            } 
    }
    private void TechnicalEnvelopVisable(Boolean status)
    {
        btnTechnicalAddSection.Visible = status;
        pTechnicalEnvelop.Visible = status;
        foreach (RepeaterItem ri in repTechnicalSection.Items)
        {
            var btnTechnicalEdit = (LinkButton)ri.FindControl("btnTechnicalEdit");
            var btnTechnicalDelete = (LinkButton)ri.FindControl("btnTechnicalDelete");
            btnTechnicalEdit.Visible = status;
            btnTechnicalDelete.Visible = status;
            var gvTechnicalQuestion = (GridView)ri.FindControl("gvTechnicalQuestion");
            gvTechnicalQuestion.Columns[0].Visible = status;
            gvTechnicalQuestion.Columns[1].Visible = status; 
        }
    }
    private void CommercailEnvelopVisable(Boolean status)
    {
        btnCommercialAddSection.Visible = status;
        pCommercialEnvelop.Visible = status;
        foreach (RepeaterItem ri in repCommercialSection.Items)
        {
            var btnCommercialEdit = (LinkButton)ri.FindControl("btnCommercialEdit");
            var btnCommercialDelete = (LinkButton)ri.FindControl("btnCommercialDelete");
            btnCommercialEdit.Visible = status;
            btnCommercialDelete.Visible = status;

            var IsPriceSec = (HiddenField)ri.FindControl("hdnIsPriceSection");
            if (IsPriceSec.Value == "True")
            {
                ri.FindControl("btnPriceSave").Visible = status;
                ri.FindControl("btnPriceCancel").Visible = status;
                var gvQuestionItemDetail = (GridView)ri.FindControl("gvQuestionItemDetail");
                var txtItemID = (TextBox)ri.FindControl("txtItemID");
                var txtItemDescription = (TextBox)ri.FindControl("txtItemDescription");
                var ddlUnitsOfMeasurement = (DropDownList)ri.FindControl("ddlUnitsOfMeasurement");
                var txtQuantity = (TextBox)ri.FindControl("txtQuantity");
                txtItemID.ReadOnly = !status;
                txtItemDescription.ReadOnly = !status;
                ddlUnitsOfMeasurement.Enabled = status;
                txtQuantity.ReadOnly = !status;
                gvQuestionItemDetail.Columns[0].Visible = status;
                gvQuestionItemDetail.Columns[1].Visible = status;             
            }
            else if (IsPriceSec.Value == "False")
            {
                var gvCommercialQuestion = (GridView)ri.FindControl("gvCommercialQuestion");
                gvCommercialQuestion.Columns[0].Visible = status;
                gvCommercialQuestion.Columns[1].Visible = status;
            }
        }
    }

    private void BidSubmitSendMailToInitiator(string TransactionID, long RFQID, int Formid, int Activityid)
    {
        try
        {
            string Suppliers = "";
            string Subject = "";

            string body = "";
            string Prefix = TransactionID.Substring(0, 3);
            if (Prefix == "PSL")
                CoName = "Pakistan Service Limited";
            else if (Prefix == "HHL")
                CoName = "Hashoo Hotels Limited";

            Result rst = RFQBO.GetPublishSupplierEmailAddress(RFQID, Formid, Activityid);
            if (rst.ResultSet.Tables[1].Rows.Count > 0)
            {
                Subject = "P2P - '" + TransactionID + "'" + " " + rst.ResultSet.Tables[1].Rows[0][0].ToString() + "";
                body = rst.ResultSet.Tables[1].Rows[0][1].ToString();

                foreach (DataRow dt in rst.ResultSet.Tables[3].Rows)
                {
                    PublishSendMailAndSetBodyText(TransactionID, Subject, body, dt["Email"].ToString());
                } 
            }
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }
    private void  SendMailToAwardSupplier(string TransactionID,long RFQID,int supplierid ,int Formid,int Activityid)
    {
        try
        {
            string Suppliers = "";
            string Subject = "";

            string body = "";
            string Prefix = TransactionID.Substring(0, 3);
            if (Prefix == "PSL")
                CoName = "Pakistan Service Limited";
            else if (Prefix == "HHL")
                CoName = "Hashoo Hotels Limited";

            Result rst = RFQBO.GetSupplierAwardEmailAddress(RFQID,supplierid, Formid, Activityid);
            if (rst.ResultSet.Tables[2].Rows.Count > 0)
            {
                Subject = "P2P - '" + TransactionID + "'" + " " + rst.ResultSet.Tables[2].Rows[0][0].ToString() + "";
                body = rst.ResultSet.Tables[2].Rows[0][1].ToString();
                foreach (DataRow dt in rst.ResultSet.Tables[0].Rows)
                {
                    AwardSendMailAndSetBodyText(TransactionID, Subject, body, rst.ResultSet.Tables[0].Rows[0][0].ToString(),Activityid, rst.ResultSet.Tables[1].Rows[0][0].ToString());
                }  
            }
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }
    private void ReminderSendMailToSupplier(string TransactionID, long RFQID, int Formid, int Activityid, int supplierid)
    {
        try
        {
            string Suppliers = "";
            string Subject = "";

            string body = "";
            string Prefix = TransactionID.Substring(0, 3);
            if (Prefix == "PSL")
                CoName = "Pakistan Service Limited";
            else if (Prefix == "HHL")
                CoName = "Hashoo Hotels Limited";
            Result rst = RFQBO.GetReminderSupplierEmailAddress(RFQID, Formid, Activityid,supplierid);
            if (rst.ResultSet.Tables[1].Rows.Count > 0)
            {
                Subject = "P2P - '" + TransactionID + "'" + " " + rst.ResultSet.Tables[0].Rows[0][0].ToString() + "";
                body = rst.ResultSet.Tables[0].Rows[0][1].ToString();
                foreach (DataRow dt in rst.ResultSet.Tables[0].Rows)
                {
                    PublishSendMailAndSetBodyText(TransactionID, Subject, body, dt["Email"].ToString());
                }
            }
        }
        catch (Exception ex)
        {
            this.lblError.Text = "SMTP problem , email is not sent!";
        }
    }
    private void  PublishSendMailToSupplier(string TransactionID,long RFQID,int Formid,int Activityid)
        {
            try
            {
                string Suppliers = "";
                string Subject = "";
                string body = "";
                string Prefix = TransactionID.Substring(0, 3);
                if (Prefix == "PSL")
                    CoName = "Pakistan Service Limited";
                else if (Prefix == "HHL")
                    CoName = "Hashoo Hotels Limited";
                Result rst = RFQBO.GetPublishSupplierEmailAddress(RFQID, Formid, Activityid);
                if (rst.ResultSet.Tables[1].Rows.Count > 0)
                {
                    Subject = "P2P - '" + TransactionID + "'"+ " " + rst.ResultSet.Tables[1].Rows[0][0].ToString() + "";
                    body =  rst.ResultSet.Tables[1].Rows[0][1].ToString();
                    foreach (DataRow dt in rst.ResultSet.Tables[0].Rows)
                    {
                        PublishSendMailAndSetBodyText(TransactionID, Subject, body, dt["Email"].ToString());
                    }
                    foreach (DataRow dt in rst.ResultSet.Tables[2].Rows)
                    {
                        PublishSendMailAndSetBodyText(TransactionID, Subject, body, dt["Email"].ToString());
                    }
                }    
            }
            catch (Exception ex)
            {
                this.lblError.Text = "SMTP problem , email is not sent!";
            }
        }
    private int PublishSendMailAndSetBodyText(string TransactionID, string subject, string Body, string ToEmail, string CcEmail = "")
        {
            try
            {
                string[] MailBody = new string[16];
                MailBody[0] = Body;
                MailBody[1] = "RFQ ID";
                MailBody[2] = lbrfqid.Text;
                MailBody[3] = "RFQ Title";
                MailBody[4] = lbrfqtitle.Text;
                MailBody[5] = "Project";
                MailBody[6] = lbproject.Text;
                MailBody[7] = "Prepared By";
                MailBody[8] = txtPreparedby.Text;
                MailBody[9] = "Prepared Date";
                MailBody[10] = txtPreparedDate.Text;
                MailBody[11] = "Publish Date";
                if (txtPublisheddate.Text == "")
                {
                    MailBody[12] = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    MailBody[12] = txtPublisheddate.Text;
                }
                MailBody[12] = DateTime.Now.ToString("dd/MM/yyyy");
                MailBody[13] = "Closing Date";
                MailBody[14] = ConcatenateDateAndTime(txtClosingDate.Text, txtClosingTime.Text).ToString("dd/MM/yyyy hh:mm");
                MailBody[15] = "Please click following link to view details of  RFQ:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";
                EmailFormating EmailFormating = new EmailFormating();
                EmailFormating.SendEmailRFQ(ToEmail, subject, MailBody, 12, CcEmail);
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
    private int AwardSendMailAndSetBodyText(string TransactionID, string subject, string Body, string ToEmail,int awardtype, string CcEmail = "")
        {
            try
            {
                string[] MailBody = new string[16];
                MailBody[0] = Body;
                MailBody[1] = "RFQ ID";
                MailBody[2] = lbrfqid.Text;
                MailBody[3] = "RFQ Title";
                MailBody[4] = lbrfqtitle.Text;
                MailBody[5] = "Project";
                MailBody[6] = lbproject.Text;
                MailBody[7] = "Prepared By";
                MailBody[8] = txtPreparedby.Text;
                MailBody[9] = "Prepared Date";
                MailBody[10] = txtPreparedDate.Text;
                MailBody[11] = "Publish Date";
                if (txtPublisheddate.Text == "")
                {
                    MailBody[12] = DateTime.Now.ToString("dd/MM/yyyy");
                }
                else
                {
                    MailBody[12] = txtPublisheddate.Text;
                }
                MailBody[12] = DateTime.Now.ToString("dd/MM/yyyy");
                MailBody[13] = "Closing Date";
                MailBody[14] = ConcatenateDateAndTime(txtClosingDate.Text, txtClosingTime.Text).ToString("dd/MM/yyyy hh:mm");
                MailBody[15] = "Please click following link to view details of  RFQ:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + " > " + System.Configuration.ConfigurationManager.AppSettings["DashboardLink"] + "</a>";
                EmailFormating EmailFormating = new EmailFormating();
                if (awardtype == 1024)
                {
                    byte[] Bytes2 = File.ReadAllBytes(Server.MapPath(("~/RFQ/Reports/PDFAWARD/" +  ("RFQ Award" + lbrfqid.Text + ".pdf"))));
                    EmailFormating.SendEmailAward(Bytes2, ToEmail, subject, MailBody, 13, CcEmail, ("RFQ Award" + (lbrfqid.Text)));
                
                }
                else
                {
                    byte[] Bytes2 = File.ReadAllBytes(Server.MapPath(("~/RFQ/Reports/PDFAWARD/"
                  + "RFQ Cancel Award" + (lbrfqid.Text + ".pdf"))));
                    EmailFormating.SendEmailAward(Bytes2, ToEmail, subject, MailBody, 13, CcEmail, ("RFQ Cancel Award" + (lbrfqid.Text)));
                }
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
  
    protected DateTime ConcatenateDateAndTime(string dt, string Time)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse(sp[1] + "/" + sp[0] + "/" + sp[2] + " " + Time);
    }
    private void loadstartupdate()
    {
        Result rst = new Result();
        rst = RFQBO.GetRFQStartupData();
        if ((bool)rst.IsSuccessful)
        {
            ddlSupplierAccessType.DataSource = rst.ResultSet.Tables[0];
            ddlSupplierAccessType.DataTextField = "Type_Of_Supplier_Access";
            ddlSupplierAccessType.DataValueField = "Type_Of_Supplier_Access_ID";
            ddlSupplierAccessType.DataBind();
            ddlViewResponsOption.DataSource = rst.ResultSet.Tables[1];
            ddlViewResponsOption.DataTextField = "View_Response_Option";
            ddlViewResponsOption.DataValueField = "View_Response_Option_ID";
            ddlViewResponsOption.DataBind();
            ddlVisibleEvaluationComment.DataSource = rst.ResultSet.Tables[2];
            ddlVisibleEvaluationComment.DataTextField = "Visible_Evaluation_Comment";
            ddlVisibleEvaluationComment.DataValueField = "Visible_Evaluation_Comment_ID";
            ddlVisibleEvaluationComment.DataBind();
            ddlVisibleEvaluationComment.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
            ddlResponseRanking.DataSource = rst.ResultSet.Tables[3];
            ddlResponseRanking.DataTextField = "Response_Ranking";
            ddlResponseRanking.DataValueField = "Response_Ranking_ID";
            ddlResponseRanking.DataBind();
            Session["EmployeesEmailList"] = rst.ResultSet.Tables[4];
            Session["SupplierList"] = rst.ResultSet.Tables[5]; 
            Session["ItemList"] = rst.ResultSet.Tables[6];
        }
    }
    private void loadSignatories()
    {
        if (Session["UserType"].ToString() == "E")
        {
            Result rst = new Result();
            rst = RFQBO.RFQTechnicalCommercialDetailGetData(long.Parse(hdnRFQID.Value));
            int conditioncount = 0;
            DataTable dtemployeeid = (DataTable)Session["nadman"];
            foreach (DataRow dt in dtemployeeid.Rows)
            {            
                if (dt["Employee_ID"].ToString() == AppUtility.GetEmployeeID.ToString())
                {
                    conditioncount = 2;
                    break;
                }
                else
                {
                    conditioncount = 1;
                }
            }
             if (hdnPreparedByID.Value != AppUtility.GetEmployeeID.ToString())
                {
                conditioncount = 1;
                }
            if (conditioncount == 1)
            {
                btnPublish.Visible = false;
                btnEdit.Visible = false;
                btnEmployeeEmailEdit.Visible = false;
                btnEditAttachment.Visible = false;
                btnSupplierEdit.Visible = false;
                btnEditCommercialSection.Visible = false;
                btnUpdateClosingDate.Visible = false;              
                 return;              
            }
            else 
            {
                  if (hdnStatus.Value == "1")
                {                
                    liAward.Visible = false;
                    dvAward.Visible = false;
                    txtPublisheddate.Visible = false;
                    lblpublishdate.Visible = false;
                    btnUpdateClosingDate.Visible = false;     
                    btnSenarioAnalysis.Visible = false;
                    btnFreezeEnvelop.Visible = false;
                    if (btnSupplierEdit.Text == "Add / Delete")
                    {
                        btnSupplierEdit.Text = "Add / Delete";
                        setEnableControlsForSupplier(false);
                    }
                     if (btnEmployeeEmailEdit.Text == "Add / Delete")
                    {
                        btnEmployeeEmailEdit.Text = "Add / Delete";
                        setEnableControlsForEmail(false);
                       
                    }   
                     RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                }
                if (hdnStatus.Value == "2")
                {
                    EnableControlsForPublish(false);
                    ddlSupplierAccessType.Enabled = false;
                    btnEmployeeEmailEdit.Visible = false;
                    btnEditAttachment.Visible = false;
                    btnSupplierEdit.Visible = false;
                    btnEditCommercialSection.Visible = false;
                    btnEditTechanicalSection.Visible = false;
                    btnCStartEvalution.Visible = false;
                    btnTStartEvalution.Visible = false;
                    btnUpdateClosingDate.Visible = false;
                    RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                    lbReverseRFQ.Visible = true;
                    ddReverseRFQ.Visible = true;
                    PanelRFQClone.Visible = false;
                    liAward.Visible = false;
                    dvAward.Visible = false;
                    if (ddlViewResponsOption.SelectedValue.ToString() == "1")
                    {
                        liEvalution.Visible = true;
                        dvEvalution.Visible = true;
                        dvEvalution.Focus();
                    }    
                }
                if (hdnStatus.Value == "3")
                {
                    if (ddlViewResponsOption.SelectedValue.ToString() == "1")
                    {
                        liEvalution.Visible = true;
                        dvEvalution.Visible = true;
                        dvEvalution.Focus();
                    }
                    liAward.Visible = false;
                    dvAward.Visible = false;
                    ddlSupplierAccessType.Enabled = false;
                    btnPublish.Visible = false;
                    btnEdit.Visible = false;
                    btnEmployeeEmailEdit.Visible = false;
                    btnEditAttachment.Visible = false;
                    btnSupplierEdit.Visible = false;
                    btnEditCommercialSection.Visible = false;
                    btnEditTechanicalSection.Visible = false;
                    if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                    {
                        btnTStartEvalution.Visible = true;
                    }
                    else
                    {
                        btnTStartEvalution.Visible = false;
                    }
                    if (ddlIsCommercialEnvelope.SelectedValue == "True")
                    {
                        btnCStartEvalution.Visible = true;
                    }
                    else
                    {
                        btnCStartEvalution.Visible = false;
                    }
                    btnUpdateClosingDate.Visible = false;
                    RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                    CommercailEnvelopStartEvaluationVisable(false);
                    lbReverseRFQ.Visible = false;
                    ddReverseRFQ.Visible = false;
                    PanelRFQClone.Visible = false;
                }
                if (hdnStatus.Value == "5" )
                {
                    lbReverseRFQ.Visible = false;
                    ddReverseRFQ.Visible = false;
                    ddlSupplierAccessType.Enabled = false;
                    btnPublish.Visible = false;
                    btnEdit.Visible = false;
                    btnEmployeeEmailEdit.Visible = false;
                    btnEditAttachment.Visible = false;
                    btnSupplierEdit.Visible = false;
                    btnEditCommercialSection.Visible = false;
                    btnEditTechanicalSection.Visible = false;
                    if (rst.ResultSet.Tables[0].Rows[0][1].ToString() == "False")
                    {
                        if (ddlIsCommercialEnvelope.SelectedValue == "True")
                        {
                            btnCStartEvalution.Visible = true;
                        }
                        else
                        {
                            btnCStartEvalution.Visible = false;
                        }
                    }
                    btnTStartEvalution.Visible = false;
                    btnUpdateClosingDate.Visible = false;
                    liEvalution.Visible = true;
                    dvEvalution.Visible = true;
                    dvEvalution.Focus();
                    btnFreezeEnvelop.Visible = true;
                    PanelRFQClone.Visible = false;
                    RFQAwardtabEnableDisable(long.Parse(hdnRFQID.Value));
                    RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                    CommercailEnvelopStartEvaluationVisable(false);
                    btnFreezeEnvelop.Visible = false;
                }
                if (hdnStatus.Value == "6" || hdnStatus.Value == "9")
                {
                    lbReverseRFQ.Visible = false;
                    ddReverseRFQ.Visible = false;
                    ddlSupplierAccessType.Enabled = false;
                    btnPublish.Visible = false;
                    btnEdit.Visible = false;
                    btnEmployeeEmailEdit.Visible = false;
                    btnEditAttachment.Visible = false;
                    btnSupplierEdit.Visible = false;
                    btnEditCommercialSection.Visible = false;
                    btnEditTechanicalSection.Visible = false;
                    btnCStartEvalution.Visible = false;
                    if (rst.ResultSet.Tables[0].Rows[0][0] != "True")
                    {
                        if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                        {
                            btnTStartEvalution.Visible = true;
                        }
                        else
                        {
                            btnTStartEvalution.Visible = false;
                        }
                    }
                    btnUpdateClosingDate.Visible = false;
                    liEvalution.Visible = true;
                    dvEvalution.Visible = true;
                    dvEvalution.Focus();
                    btnFreezeEnvelop.Visible = true;
                    PanelRFQClone.Visible = false;
                    RFQAwardtabEnableDisable(long.Parse(hdnRFQID.Value));
                    RFQEvalutionFillInviteSuppliersData(long.Parse(hdnRFQID.Value));
                    CommercailEnvelopStartEvaluationVisable(false);
                    if ((bool.Parse(hdnIs_Freeze.Value) == true))
                    {
                        btnQuestionComparative.Visible = true;
                        if (ddlIsCommercialEnvelope.SelectedValue == "True")
                        {
                            btnSenarioAnalysis.Visible = true;
                        }
                        else
                        {
                            btnSenarioAnalysis.Visible = false;
                        }
                        btnFreezeEnvelop.Visible = false;
                    }
                    else
                    {
                        btnSenarioAnalysis.Visible = false;
                        btnFreezeEnvelop.Visible = true;
                    }
                }
                if (rst.ResultSet.Tables[0].Rows[0][1].ToString() == "True")
                {
                    if ((bool.Parse(hdnIs_Freeze.Value) == true))
                    {
                        if (ddlIsCommercialEnvelope.SelectedValue == "True")
                        {
                            btnSenarioAnalysis.Visible = true;
                        }
                        else
                        {
                            btnSenarioAnalysis.Visible = false;
                        }
                        btnFreezeEnvelop.Visible = false;
                    }
                    else
                    {
                        btnSenarioAnalysis.Visible = false;
                        btnFreezeEnvelop.Visible = true;
                    }
                }
            }
        }
        else if (Session["UserType"].ToString() == "S")
        {
            liAward.Visible = false;
            dvAward.Visible = false;
            liEnvelop.Visible = false;
            showme.Visible = false;
            showme1.Visible = false;
            showme2.Visible = false;
            gvAttachmentDetail.Visible = false;
            Label1.Visible = false;
            liTooltipQualificationEnvelop.Visible = false;
            PanelRFQClone.Visible = false;
            liSupplier.Visible = false;
            liEvalution.Visible = false;
            dvSupplier.Visible = false;
            btnPublish.Visible = false;
            lbReverseRFQ.Visible = false;
            ddReverseRFQ.Visible = false;
            btnEdit.Visible = false;
            btnEmployeeEmailEdit.Visible = false;
            btnEditAttachment.Visible = false;
            btnSupplierEdit.Visible = false;
            btnEditCommercialSection.Visible = false;
            btnEditTechanicalSection.Visible = false;
            btnExtendRFQClosingDate.Visible = false;
            btnUpdateClosingDate.Visible = false;
            if (ddlIsTechnicalEnvelope.SelectedValue == "True")
            {
                divTechnicalResponse.Visible = true;
            }
            else
            {
                divTechnicalResponse.Visible = false;
            }
        
            divQualificationResponse.Visible = false;          
            DataTable dtSupplier = (DataTable)Session["SupplierDetail"];
            var dt = dtSupplier.AsEnumerable().Where(s => (long)s["Supplier_ID"] == Convert.ToInt64(AppUtility.GetSupplierID.ToString())).Select(p => p).CopyToDataTable();
            if (dt.Rows.Count > 0)
            {
                if (ViewState["Is_Supplier_Accepted"].ToString() == "True")
                {
                    btnSubmitBid.Visible = true;
                    btnCreateResponse.Visible = false;
                    btnQualificationEditResponse.Visible = true;
                    btnTechnicalEditResponse.Visible = true;
                    btnCommercialEditResponse.Visible = true;
                }
                else
                {
                    btnQualificationEditResponse.Visible = false;
                    btnTechnicalEditResponse.Visible = false;
                    btnCommercialEditResponse.Visible = false;
                    btnSubmitBid.Visible = false;
                    btnCreateResponse.Visible = true;
                }
            }
            else
            {
                btnSubmitBid.Visible = false;
                btnCommercialEditResponse.Visible = false;              
            }
            if (hdnStatus.Value == "3" )
            {
                btnSubmitBid.Visible = false;
                btnCommercialEditResponse.Visible = false;
            }
        }
    }
    private void EnableControlsForPublish(bool Status)
    {
        ddlSupplierAccessType.Enabled = Status;
        ddlViewResponsOption.Enabled = Status;
        ddlVisibleEvaluationComment.Enabled = Status;
        ddlEnableOpeningCommittee.Enabled = Status;
        ddlSupplierAccessType.Enabled = Status;
        ddlViewResponsOption.Enabled = Status;
        ddlIsQualificationEnvelope.Enabled = Status;
        ddlResponseRanking.Enabled = Status;
    }
    private void GetRFQData(DataSet ds)
    {
        hdnRFQID.Value = ds.Tables[0].Rows[0]["RFQ_ID"].ToString().Trim();    
        txtRFQTitle.Text = ds.Tables[0].Rows[0]["RFQ_Title"].ToString().Trim();
        txtRFQDescription.Text = ds.Tables[0].Rows[0]["RFQ_Description"].ToString().Trim();
        txtPreparedby.Text = ds.Tables[0].Rows[0]["Createdname"].ToString().Trim();
        txtPreparedDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Created_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
        if (ds.Tables[16].Rows.Count > 0)
        {
            if (ds.Tables[16].Rows[0]["RFQ_Status_Changed_Date"].ToString() != "")
            {
                txtPublisheddate.Text = Convert.ToDateTime(ds.Tables[16].Rows[0]["RFQ_Status_Changed_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
            }
        }
        txtModifiedBy.Text = ds.Tables[0].Rows[0]["Modifiedname"].ToString().Trim();
        if (ds.Tables[0].Rows[0]["Modified_Date"].ToString() != "")
        {
            txtmodifieddate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Modified_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
        }
        lbproject.Text = ds.Tables[12].Rows[0]["Project_Title"].ToString().Trim();
        lbrfqtitle.Text = ds.Tables[0].Rows[0]["RFQ_Title"].ToString().Trim();
        lbrfqid.Text = ds.Tables[0].Rows[0]["RFQ_Code"].ToString().Trim();
        lbproperty.Text = ds.Tables[11].Rows[0]["Branch_Name"].ToString().Trim();
        lblStatus.Text = ds.Tables[0].Rows[0]["RFQ_Status"].ToString().Trim();
        hdnStatus.Value = ds.Tables[0].Rows[0]["RFQ_Status_ID"].ToString().Trim();
        hdnIs_Freeze.Value = ds.Tables[0].Rows[0]["Is_Freeze"].ToString().Trim();
        if (hdnStatus.Value == "1")
        {
            txtPublisheddate.Text = "";
            if (ds.Tables[0].Rows[0]["Clone_RFQ_ID"] == DBNull.Value)
            {
                btnRFQTemplateClone.Visible = true;
            }
            else
            {
                PanelRFQClone.Visible = false;
            }
        }
        if (hdnStatus.Value == "2")
        {
            btnPublish.Visible = false;
            btnUpdateClosingDate.Visible = false;
            btnEmployeeEmailEdit.Visible = false;
            btnSupplierEdit.Visible = false;
            btnCommercialEditResponse.Visible = false;
            btnTechnicalEditResponse.Visible = false;
            btnQualificationEditResponse.Visible = false;
            lbReverseRFQ.Visible = true;
            ddReverseRFQ.Visible = true;
            PanelRFQClone.Visible = false;
        }
        if (hdnStatus.Value == "7")
        {
            btnEdit.Visible = false;
            btnEmployeeEmailEdit.Visible = false;
            btnSupplierEdit.Visible = false;
            btnCommercialEditResponse.Visible = false;
            btnTechnicalEditResponse.Visible = false;
            btnQualificationEditResponse.Visible = false;
            btnSubmitBid.Visible = false;
            PanelRFQClone.Visible = false;
        }
        if (hdnStatus.Value == "3")
        {
            btnEdit.Visible = false;
            btnEmployeeEmailEdit.Visible = false;
            btnSupplierEdit.Visible = false;
            btnCommercialEditResponse.Visible = false;
            btnTechnicalEditResponse.Visible = false;
            btnQualificationEditResponse.Visible = false;
            btnSubmitBid.Visible = false;
            btnExtendRFQClosingDate.Visible = true;
            lbReverseRFQ.Visible = false;
            ddReverseRFQ.Visible = false;
            PanelRFQClone.Visible = false;
        }
       
        if (ds.Tables[0].Rows[0]["Type_Of_Supplier_Access_ID"] != DBNull.Value)
        {
            ddlSupplierAccessType.SelectedValue = ds.Tables[0].Rows[0]["Type_Of_Supplier_Access_ID"].ToString().Trim();
        }
        if (ds.Tables[0].Rows[0]["View_Response_Option_ID"] != DBNull.Value)
        {
            ddlViewResponsOption.SelectedValue = ds.Tables[0].Rows[0]["View_Response_Option_ID"].ToString().Trim();
        }
        if (ds.Tables[0].Rows[0]["Visible_Evaluation_Comment_ID"] != DBNull.Value)
        {
            ddlVisibleEvaluationComment.SelectedValue = ds.Tables[0].Rows[0]["Visible_Evaluation_Comment_ID"].ToString().Trim();
        }
       
        if (ds.Tables[0].Rows[0]["Auto_Publication"] != DBNull.Value)
        {
            ddlAutoPublication.SelectedValue = ds.Tables[0].Rows[0]["Auto_Publication"].ToString().Trim();
            if (ddlAutoPublication.SelectedValue == "True")
            {
                litAutoPubDate.Visible = true;
                txtAutoPublishDate.Visible = true;
            }
            else
            {
                litAutoPubDate.Visible = false;
                imgAutoPublishDate.Visible = false;
                txtAutoPublishDate.Visible = false;
            }
        }
        if (ds.Tables[0].Rows[0]["Auto_Publication_Date"] != DBNull.Value)
        {
            txtAutoPublishDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Auto_Publication_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
        }
        if (ds.Tables[0].Rows[0]["Delivery_Date"] != DBNull.Value)
        {
            txtDeliveryDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Delivery_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
        }
        if (ds.Tables[0].Rows[0]["Closing_Date"] != DBNull.Value)
        {
            txtClosingDate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Closing_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
            hdntxtClosingDate.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Closing_Date"].ToString().Trim()).ToString("dd/MM/yyyy");
            txtClosingTime.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Closing_Date"].ToString().Trim()).ToString("hh:mm");
        }
        if (ds.Tables[0].Rows[0]["End_Date_For_Buyer_Reply"] != DBNull.Value)
        {
            txtEnd_Date_For_Buyer_Reply.Text = ds.Tables[0].Rows[0]["End_Date_For_Buyer_Reply"].ToString().Trim();
        }
        if (ds.Tables[0].Rows[0]["Response_Ranking_ID"] != DBNull.Value)
        {
            ddlResponseRanking.SelectedValue = ds.Tables[0].Rows[0]["Response_Ranking_ID"].ToString().Trim();
        }
        if (ds.Tables[0].Rows[0]["Response_Ranking_ID"] != DBNull.Value)
        {
            ddlResponseRanking.SelectedValue = ds.Tables[0].Rows[0]["Response_Ranking_ID"].ToString().Trim();
        }
        hdnPreparedByID.Value = ds.Tables[0].Rows[0]["Created_By_ID"].ToString().Trim();
        ddlQualificaionSectionType.DataSource = ds.Tables[1];
        ddlQualificaionSectionType.DataValueField = "Section_Type_ID";
        ddlQualificaionSectionType.DataTextField = "Section_Type";
        ddlQualificaionSectionType.DataBind();
        ddReverseRFQ.DataSource = ds.Tables[13];
        ddReverseRFQ.DataValueField = "RFQ_Status_ID";
        ddReverseRFQ.DataTextField = "RFQ_Status";
        ddReverseRFQ.DataBind();
        ddReverseRFQ.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
        ddlTechnicalSectionType.DataSource = ds.Tables[1];
        ddlTechnicalSectionType.DataValueField = "Section_Type_ID";
        ddlTechnicalSectionType.DataTextField = "Section_Type";
        ddlTechnicalSectionType.DataBind();
        gvRoutingSummary.Visible=true;
        gvRoutingSummary.DataSource=ds.Tables[14];
        gvRoutingSummary.DataBind();
        gvStatusDetails.Visible = true;
        gvStatusDetails.DataSource = ds.Tables[15];
        gvStatusDetails.DataBind();
        ddlCommercialSectionType.DataSource = ds.Tables[1];
        ddlCommercialSectionType.DataValueField = "Section_Type_ID";
        ddlCommercialSectionType.DataTextField = "Section_Type";
        ddlCommercialSectionType.DataBind();
        ddlTechnicalSectionType.DataSource = ds.Tables[18];
        ddlTechnicalSectionType.DataValueField = "Section_Type_ID";
        ddlTechnicalSectionType.DataTextField = "Section_Type";
        ddlTechnicalSectionType.DataBind();
        Session["UnitsOfMeasurement"] = ds.Tables[2];
        ddlIsQualificationEnvelope.SelectedValue = ds.Tables[0].Rows[0]["Qualification_Envelope_Required"].ToString().Trim();
        ddlIsTechnicalEnvelope.SelectedValue = ds.Tables[0].Rows[0]["Technical_Envelope_Required"].ToString().Trim();
        ddlIsCommercialEnvelope.SelectedValue = ds.Tables[0].Rows[0]["Commercial_Envelope_Required"].ToString().Trim();
        gvEmployeeEmail.DataSource = ds.Tables[6];
        gvEmployeeEmail.DataBind();
        Session["nadman"] = ds.Tables[6];
        Session["SupplierDetail"] = ds.Tables[7];
        gvSupplier.DataSource = ds.Tables[7];
        gvSupplier.DataBind();
        DataSet dsAttachment = new DataSet();
        dsAttachment.Tables.Add(ds.Tables[8].Copy());
        dsAttachment.Tables.Add(ds.Tables[9].Copy());
        fillAttachmentDetail(dsAttachment);
        if (Session["UserType"].ToString() == "S")
        { 
            if (ViewState["Is_Supplier_Accepted"].ToString() == "True")
            {
                btnSubmitBid.Visible = true;
                btnCreateResponse.Visible = false;
                btnQualificationEditResponse.Visible = true;
                btnTechnicalEditResponse.Visible = true;
                btnCommercialEditResponse.Visible = true;
            }
            else
            {
                btnQualificationEditResponse.Visible = false;
                btnTechnicalEditResponse.Visible = false;
                btnCommercialEditResponse.Visible = false;
                btnSubmitBid.Visible = false;
                btnCreateResponse.Visible = true;
            }
            liEnvelop.Visible = false;
            showme.Visible = false;
            showme1.Visible = false;
            showme2.Visible = false;
            liTooltipQualificationEnvelop.Visible = false;
            liSupplier.Visible = false;
            dvSupplier.Visible = false;
            liResponse.Visible = true;
            dvResponse.Visible = true;
            divCommercialResponse.Visible = true;
            divQualificationResponse.Visible = true;
            divTechnicalResponse.Visible = true;
            if (ddlIsQualificationEnvelope.SelectedValue == "True")
            {
                divQualificationResponse.Visible = true;
                fillSupplierResponseSectionDetail(int.Parse(hdnQualificaionEnvelopID.Value));
                fillSupplierResponseGVAttachmentDetail();
            }
            else
                divQualificationResponse.Visible = false;

            if (ddlIsTechnicalEnvelope.SelectedValue == "True")
            {
                divTechnicalResponse.Visible = true;
                fillSupplierResponseSectionDetail(int.Parse(hdnTechnicalEnvelopID.Value));             
                fillSupplierResponseGVAttachmentDetail();
            }
            else
                divTechnicalResponse.Visible = false;

            if (ddlIsCommercialEnvelope.SelectedValue == "True")
            {
                divCommercialResponse.Visible = true;
                fillSupplierResponseSectionDetail(int.Parse(hdnCommercialEnvelopID.Value));
                fillSupplierResponseGVAttachmentDetail();
            }
            else
                divCommercialResponse.Visible = false;

        }
        else if (Session["UserType"].ToString() != "S")
        {
            if (ds.Tables[0].Rows[0]["Qualification_Envelope_Required"] != DBNull.Value)
            {             
                if (ddlIsQualificationEnvelope.SelectedValue == "True")
                {
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        showme.Visible = true;
                        liTooltipQualificationEnvelop.Visible = true;
                        DataTable dt = ds.Tables[3].AsEnumerable()
                                     .Where(r => r.Field<int>("Envelop_ID") == int.Parse(hdnQualificaionEnvelopID.Value))
                                     .CopyToDataTable();
                        repSection.DataSource = dt;
                        repSection.DataBind();
                    }
                }
                else if (ddlIsQualificationEnvelope.SelectedValue == "False")
                {
                    showme.Visible = false;
                    liTooltipQualificationEnvelop.Visible = false;
                }
            }

            if (ds.Tables[0].Rows[0]["Technical_Envelope_Required"] != DBNull.Value)
            {             
                if (ddlIsTechnicalEnvelope.SelectedValue == "True")
                {
                    if (ds.Tables[17].Rows.Count > 0)
                    {

                        showme1.Visible = true;                 
                        DataTable dt = ds.Tables[17].AsEnumerable()
                                     .Where(r => r.Field<int>("Envelop_ID") == int.Parse(hdnTechnicalEnvelopID.Value))
                                     .CopyToDataTable();

                        repTechnicalSection.DataSource = dt;
                        repTechnicalSection.DataBind();
                        foreach (DataRow dr in ds.Tables[17].Rows)
                        {
                            fillTechanicalQuestionGridPageload(int.Parse(hdnTechnicalEnvelopID.Value), ds.Tables[19], null, dr["RFQ_Section_Detail_ID"].ToString());
                        } 
                    }
                }
                else if (ddlIsTechnicalEnvelope.SelectedValue == "False")
                {
                    showme1.Visible = false;
                }
            }
            if (ds.Tables[0].Rows[0]["Commercial_Envelope_Required"] != DBNull.Value)
            { 
                if (ddlIsCommercialEnvelope.SelectedValue == "True")
                {
                    if (ds.Tables[3].Rows.Count > 0)
                    {
                        showme2.Visible = true;
                        DataTable dt = ds.Tables[3].AsEnumerable()
                                     .Where(r => r.Field<int>("Envelop_ID") == int.Parse(hdnCommercialEnvelopID.Value))
                                     .CopyToDataTable();
                        repCommercialSection.DataSource = dt;
                       repCommercialSection.DataBind();
                        fillQuestionGrid(int.Parse(hdnCommercialEnvelopID.Value), ds.Tables[4], ds.Tables[5],"");
                    } 
                }
                else if (ddlIsCommercialEnvelope.SelectedValue == "False")
                {
                    showme2.Visible = false;
                }
            }
        }
    }
    #endregion

    #region RFQ Setting
    protected void likBackButton_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQList.aspx'", true);
    }
    public DataTable fillddlUnitsOfMeasurement()
    {
        return (DataTable)Session["UnitsOfMeasurement"];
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
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblError.Text = ""; 
        Result rst = new Result();
        try
        {
            if (Page.IsValid == true)
            {
                if (txtRFQTitle.Text != "")
                {
                    if (ddlIsQualificationEnvelope.SelectedValue == "0" && ddlIsTechnicalEnvelope.SelectedValue == "0" && ddlIsCommercialEnvelope.SelectedValue == "0")
                    {
                        lblError.Text = "Please select an envelope.";
                    }
                    PopulateBusniessObjects();
                    rst = RFQBO.UpdateRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        if (ddlSupplierAccessType.SelectedValue.ToString() == "2")
                        {
                            Result rst3 = RFQBO.RFQInviteSupplierDelete(long.Parse(hdnRFQID.Value));
                        }
                        if (ddReverseRFQ.SelectedValue.ToString() == "1")
                        {
                            Result rst1 = RFQBO.RFQStatusDetailInsertRecordPublish(long.Parse(hdnRFQID.Value), 1);
                            if ((bool)rst1.IsSuccessful)
                            {
                                rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 25, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                                Session["RFQ_ID"] = hdnRFQID.Value.ToString().Trim();
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                            }
                        }
                        else
                        {
                            if (hdntxtClosingDate.Value != "")
                            {
                                if (hdntxtClosingDate.Value != txtClosingDate.Text)
                                {
                                    Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 26, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 19);
                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Closing Date of the RFQ has been extended successfully.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                                    PublishSendMailToSupplier(lbrfqid.Text, long.Parse(hdnRFQID.Value), 332, 26);
                                }
                            }
                            else
                            {
                                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 24, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                            }
                            Session["RFQ_ID"] = hdnRFQID.Value.ToString().Trim();                       
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                        } 
                    }
                }
                else
                {
                    lblError.Text = "Please enter RFQ Title.";
                }
                if (hdnStatus.Value == "1")
                {
                    btnPublish.Visible = true;
                }                
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    private void PopulateBusniessObjects()
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value.Trim());
        RFQBO.RFQ_Title = txtRFQTitle.Text.Trim();
        RFQBO.RFQ_Description = txtRFQDescription.Text.Trim();
        RFQBO.SupplierAccessType = int.Parse(ddlSupplierAccessType.SelectedValue);
        RFQBO.ViewResponsOption = int.Parse(ddlViewResponsOption.SelectedValue);
        RFQBO.VisibleEvaluationComment = int.Parse(ddlVisibleEvaluationComment.SelectedValue);
        RFQBO.EnableOpeningCommittee = bool.Parse(ddlEnableOpeningCommittee.SelectedValue);
        RFQBO.AutoPublication = bool.Parse(ddlAutoPublication.SelectedValue);
        if (bool.Parse(ddlAutoPublication.SelectedValue) == true)
        RFQBO.AutoPublishDate = txtAutoPublishDate.Text != "" ? GetMDYDate(txtAutoPublishDate.Text.Trim()) : (DateTime?)null;
        RFQBO.ClosingDate = txtClosingDate.Text != "" && txtClosingTime.Text != "" ? ConcatenateDateAndTime(txtClosingDate.Text.Trim(), txtClosingTime.Text.Trim()) : (DateTime?)null;
        RFQBO.EndDateBuyerReply = txtEnd_Date_For_Buyer_Reply.Text != "" ? DateTime.Parse(txtEnd_Date_For_Buyer_Reply.Text) : (DateTime?)null;
        RFQBO.IsQualificationEnvelope = bool.Parse(ddlIsQualificationEnvelope.SelectedValue);
        RFQBO.IsTechnicalEnvelope = bool.Parse(ddlIsTechnicalEnvelope.SelectedValue);
        RFQBO.IsCommercialEnvelope = bool.Parse(ddlIsCommercialEnvelope.SelectedValue);
        RFQBO.ResponseRanking = int.Parse(ddlResponseRanking.SelectedValue);
        RFQBO.Modified_By_ID = long.Parse(AppUtility.GetEmployeeID);
        RFQBO.Modified_By_Date = DateTime.Now;
        RFQBO.DeliveryDate = txtDeliveryDate.Text != "" ? GetMDYDate(txtDeliveryDate.Text.Trim()) : (DateTime?)null; ;
        RFQBO.PaymentTerms = txtPaymentTerms.Text.Trim();
    }
    protected DateTime GetMDYDate(string dt)
    {
        string[] sp = dt.Split('/');
        return DateTime.Parse((sp[1] + ("/"
                        + (sp[0] + ("/" + sp[2])))));
    }
    protected void btnEdit_Click(object sender, EventArgs e)
    {
        if (btnEdit.Text == "Cancel")
        {   
            if (hdnStatus.Value == "1")
            {
                btnPublish.Visible = true;
            }
            else
            {
                btnPublish.Visible = false;
            }
            btnEdit.Text = "Edit";
            setEnableControls(false);
        }
        else if (btnEdit.Text == "Edit")
        {        
            btnEdit.Text = "Cancel";
            setEnableControls(true);         
            btnPublish.Visible = false;           
        }
    }
    private void setEnableControls(Boolean status )
    {
        txtRFQTitle.Enabled = status;
        txtRFQDescription.Enabled = status;
        ddlSupplierAccessType.Enabled = status;
        ddlViewResponsOption.Enabled = status;
        ddlVisibleEvaluationComment.Enabled = status;
        ddReverseRFQ.Enabled = status;
        ddlEnableOpeningCommittee.Enabled = status;
        ddlAutoPublication.Enabled = status;
        imgAutoPublishDate.Visible = status;
        imgAutoPublishDate.Visible = status;     
        if (ddlAutoPublication.SelectedValue == "True")
        {
            litAutoPubDate.Visible = true;
            imgAutoPublishDate.Visible = true;
            txtAutoPublishDate.Visible = true;         
        }
        else
        {
            litAutoPubDate.Visible = false;
            imgAutoPublishDate.Visible = false;           
        }
        txtClosingTime.Enabled = status;
        txtEnd_Date_For_Buyer_Reply.Enabled = status;
        ddlIsQualificationEnvelope.Enabled = status;
        ddlIsTechnicalEnvelope.Enabled = status;
        ddlIsCommercialEnvelope.Enabled = status;
        ddlResponseRanking.Enabled = status;
        txtPaymentTerms.Enabled = status;
        imgDeliveryDate.Visible = status;
        imgEnd_Date_For_Buyer_Reply.Visible = false;
        imgClosingDate.Visible = status;
        this.btnSave.Visible = status;
    }

    #endregion

    #region RFQEmail
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetEmployeesEmailList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["EmployeesEmailList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "EmployeeName like  '%" + prefixText + "%' ";
            dv.Sort = "EmployeeName Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["EmployeeName"].ToString() + " -- " + dvr["Designation"].ToString() + " -- " + dvr["Department"].ToString(), dvr["Employee_ID"].ToString() + "|" + dvr["Department_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    private void EmployeeEmailPopulateBusniessObjects()
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.EmployeeEmailID = long.Parse(hdnEmployeeEmailID.Value);
    }
    private void fillgvEmployeeEmail()
    {
        Result rst = new Result();
        rst = RFQBO.RFQEmailDetailGetData(long.Parse(hdnRFQID.Value));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                gvEmployeeEmail.DataSource = rst.ResultSet.Tables[0];
                gvEmployeeEmail.DataBind();
            }
        }
    }
    protected void btnEmployeeEmailSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        Result rst = new Result();
        try
        {            
                if (txtEmail.Text != "")
                {
                EmployeeEmailPopulateBusniessObjects();
                rst = RFQBO.EmployeeCheck(Convert.ToInt32(hdnRFQID.Value), Convert.ToInt32(hdnEmployeeEmailID.Value));
                if (rst.ResultSet.Tables[0].Rows.Count > 0)
                {
                    lblError.Text = "The Employee already exists.";
                    txtEmail.Text = "";
                    hdnEmployeeEmailID.Value = "";
                }
                else
                {
                    rst = RFQBO.EmailInsertRecord();
                    if ((bool)rst.IsSuccessful)
                    {
                        hdnEmployeeEmailID.Value = "";
                        Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 35, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                        if ((bool)rst1.IsSuccessful)
                        {
                            fillgvEmployeeEmail();
                            txtEmail.Text = "";
                        }
                    }
                }
                }
                else
                {
                    lblError.Text = "Please select an Employee.";
                }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    protected void gvEmployeeEmail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = new Result();
        if (e.CommandName == "DeleteRow")
        {
            if (gvEmployeeEmail.Rows.Count != 1)
            {
                var id = Int32.Parse(e.CommandArgument.ToString());
                rst = RFQBO.EmailDeleteRecord(id);
                    fillgvEmployeeEmail();
            }
            else
            {
                lblemailerror.Text = "The recipient cannot be deleted.";
            }
        }
    }

    protected void btnEmployeeEmailEdit_Click(object sender, EventArgs e)
    {
        if (btnEmployeeEmailEdit.Text == "Cancel")
        {
            btnEmployeeEmailEdit.Text = "Add / Delete";
            setEnableControlsForEmail(false);
        }
        else if (btnEmployeeEmailEdit.Text == "Add / Delete")
        {
            btnEmployeeEmailEdit.Text = "Cancel";
            setEnableControlsForEmail(true);
        }
    }
    private void setEnableControlsForEmail(Boolean status)
    {
        lblemailerror.Text = "";
        txtEmail.Text = string.Empty;
        txtEmail.Visible = status;
        litEmployeeEmail.Visible = status;
        this.btnEmployeeEmailSave.Visible = status;
        this.gvEmployeeEmail.Columns[0].Visible = status;
    }

    #endregion

    #region RFQSupplier
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetSupplierList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["SupplierList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Supplier_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Supplier_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Supplier_Name"].ToString(), dvr["Supplier_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }

    private void SupplierPopulateBusniessObjects()
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.SupplierID = long.Parse(hdnSupplierID.Value);
        RFQBO.Modified_By_ID = long.Parse(AppUtility.GetEmployeeID);
        RFQBO.Modified_By_Date = DateTime.Now;
        RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
        RFQBO.Created_By_Date = DateTime.Now;
    }
    protected void btnSupplierSave_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        Result rst = new Result();
        try
        {
                if (txtSupplier.Text != "" && hdnSupplierID.Value != "")
                {
                    SupplierPopulateBusniessObjects();
                    rst = RFQBO.SupplierCheck(Convert.ToInt32(hdnRFQID.Value) , Convert.ToInt32(hdnSupplierID.Value));
                    if (rst.ResultSet.Tables[0].Rows.Count > 0)
                   {
                        lblError.Text = "The Supplier already exists.";
                        txtSupplier.Text = "";
                        hdnSupplierID.Value = "";
                    }
                    else
                    {               
                        rst = RFQBO.SupplierInsertRecord();
                        if ((bool)rst.IsSuccessful)
                        {
                            hdnSupplierID.Value = "";
                            Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 33, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                            if ((bool)rst1.IsSuccessful)
                            {
                                fillgvSupplierDetail();
                                txtSupplier.Text = "";
                                hdnSupplierID.Value = "";                              
                            }
                        }
                    }
                }
                else
                {
                    lblError.Text = "Please select a Supplier.";
                }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    private void fillgvSupplierDetail()
    {
        Result rst = new Result();
        rst = RFQBO.RFQSupplierDetailGetData(long.Parse(hdnRFQID.Value));
        if ((bool)rst.IsSuccessful)
        {
            if (rst.ResultSet.Tables.Count > 0)
            {
                gvSupplier.DataSource = rst.ResultSet.Tables[0];
                gvSupplier.DataBind();
            }
        }
    }
    protected void gvSupplier_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = new Result();
        if (e.CommandName == "DeleteRow")
        {
            var id = Int32.Parse(e.CommandArgument.ToString());
            rst = RFQBO.SupplierDeleteRecord(id);
                 fillgvSupplierDetail();
        }
    }
    protected void btnSupplierEdit_Click(object sender, EventArgs e)
    {
        if (btnSupplierEdit.Text == "Cancel")
        {
            btnSupplierEdit.Text = "Add / Delete";
            setEnableControlsForSupplier(false);
        } 
        else if (btnSupplierEdit.Text == "Add / Delete")
        {
            btnSupplierEdit.Text = "Cancel";
            setEnableControlsForSupplier(true);
        }
    }
    private void setEnableControlsForSupplier(Boolean status)
    {
        txtSupplier.Text = string.Empty;
        txtSupplier.Visible = status;
        litSupplier.Visible = status;
        this.btnSupplierSave.Visible = status;
        this.gvSupplier.Columns[0].Visible = status;
    }

    #endregion

    #region RFQ Attachment

    private void fillAttachmentDetail(DataSet ds)
    {
        this.gvSupplierAttachmentDetail.Visible = true;

        if (ds.Tables[0].Rows.Count == 0)
        {
            ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());          
            this.gvAttachmentDetail.DataSource = ds.Tables[0];
            this.gvAttachmentDetail.DataBind();
            this.gvAttachmentDetail.Rows[0].Visible = false;
            this.gvAttachmentDetail.Rows[0].Controls.Clear();
            this.gvAttachmentDetail.Rows[0].Cells.Clear();
        }
        else
        {
            gvAttachmentDetail.DataSource = ds.Tables[0];
            gvAttachmentDetail.DataBind();
        }

        if (ds.Tables[1].Rows.Count == 0)
        {
            ds.Tables[1].Rows.Add(ds.Tables[1].NewRow());
            this.gvSupplierAttachmentDetail.DataSource = ds.Tables[1];
            this.gvSupplierAttachmentDetail.DataBind();
            this.gvSupplierAttachmentDetail.Rows[0].Visible = false;
            this.gvSupplierAttachmentDetail.Rows[0].Controls.Clear();
            this.gvSupplierAttachmentDetail.Rows[0].Cells.Clear();
        }
        else
        {
            gvSupplierAttachmentDetail.DataSource = ds.Tables[1];
            gvSupplierAttachmentDetail.DataBind();
        }

        this.lblError.Text = "";
    }
    private void fillGVAttachmentDetail()
    {
        Result rst = RFQBO.RFQAttachmentDetailGetData(long.Parse(hdnRFQID.Value));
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
    protected void gvAttachmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = default(Result);
        string fileName = null;
        if (e.CommandName == "Add")
        {
            FileUpload fuAttachment = (FileUpload)this.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd");
            RequiredFieldValidator rfvAttachment = (RequiredFieldValidator)this.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd");
            rfvAttachment.Enabled = true;

        
            int companyid = UserProfileInfo.GetProfile.CompanyID;
          
           
                if (fuAttachment.HasFile)
                {                    
                    fileName = fuAttachment.PostedFile.FileName;
                    fileName = string.Concat(companyid, "-", this.lbrfqid.Text + "-" + fileName);
                    this.RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
                    this.RFQBO.Attachment = fileName;
                    this.RFQBO.AttachmentVisable = 'E';
                    rst = this.RFQBO.AttachmentInsertRecord();

                    if ((bool)rst.IsSuccessful)
                    {                  
                        string SaveLocation = Server.MapPath("~/RFQAttachment/Buyer") + "\\" + fileName;
                        fuAttachment.PostedFile.SaveAs(SaveLocation);
                        Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 34, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                         if ((bool)rst1.IsSuccessful)
                         {
                             this.lblError.Visible = false;
                             this.lblError.Text = "";
                             this.gvAttachmentDetail.EditIndex = -1;
                             this.fillGVAttachmentDetail();
                         }
                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = rst.Message.ToString();
                    }
                }
                else
                {                
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please select a file to upload.');", true);
                    return;
                }
            
        }
    }
    protected void gvAttachmentDetail_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        Result rst = default(Result);
        string fileName = this.gvAttachmentDetail.Rows[e.RowIndex].Cells[3].Text;
        long RFQAttachDetailID = Convert.ToInt32(gvAttachmentDetail.DataKeys[e.RowIndex].Values[0].ToString());       
        rst = this.RFQBO.AttachmentDeleteRecord(RFQAttachDetailID);

        if ((bool)rst.IsSuccessful)
        {
            System.IO.File.Delete(Server.MapPath("~/RFQAttachment/Buyer") + "\\" + fileName);
                this.lblError.Visible = false;
                this.lblError.Text = "";
                this.gvAttachmentDetail.ShowFooter = true;
                this.gvAttachmentDetail.EditIndex = -1;
                this.fillGVAttachmentDetail();
         
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }

    }
    #endregion

    #region RFQEnvelops
    private void fillSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        repSection.DataSource = rst.ResultSet.Tables[0];
        repSection.DataBind();
        fillgvQuestionDetail();
    }
    protected void repCommercialSection_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        ddlUnitsOfMeasurement.DataSource = Session["UnitsOfMeasurement"];
        ddlUnitsOfMeasurement.DataValueField = "Measurment_Type_ID";
        ddlUnitsOfMeasurement.DataTextField = "Measurment_Type_Name";
        ddlUnitsOfMeasurement.DataBind();
    }

    private void fillTechanicalQuestionGridPageload(int EnvelopID, DataTable dt, DataTable dtItem, string secid)
    {
         if (EnvelopID == 2)
        {
            foreach (RepeaterItem item in repTechnicalSection.Items)
            {
                GridView gvTechnicalQuestion = item.FindControl("gvTechnicalQuestion") as GridView;
                HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
                gvTechnicalQuestion.Visible = true;
                    var rows = dt.AsEnumerable()
                                        .Where(r => r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(secid));
                DataTable dt1 = rows.Any() ? rows.CopyToDataTable() : dt.Clone();
                if (secid == hdnSectionDetailID.Value)
                {
                    if (dt1 != null)
                    {
                        if (dt1.Rows.Count == 0)
                        {
                            dt1.Rows.Add(dt1.NewRow());
                            gvTechnicalQuestion.DataSource = dt1;
                            gvTechnicalQuestion.DataBind();
                            gvTechnicalQuestion.Rows[0].Visible = false;
                            gvTechnicalQuestion.Rows[0].Controls.Clear();
                            gvTechnicalQuestion.Rows[0].Cells.Clear();
                        }
                        else
                        {
                            var dr = dt.AsEnumerable()
                                            .Where(r => r.Field<int>("Envelop_ID") == EnvelopID &&
                                                   r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(hdnSectionDetailID.Value)
                                                   );
                            DataTable dtQuestion = dr.Any() ? dr.CopyToDataTable() : dt.Clone();
                            gvTechnicalQuestion.DataSource = dtQuestion;
                            gvTechnicalQuestion.DataBind();
                        }
                    }
                }
              
                this.lblError.Text = "";
            }
        } 
    }
    private void fillQuestionGrid(int EnvelopID,DataTable dt,DataTable dtItem,string secid)
    {
        if (EnvelopID == 1)
        {
            foreach (RepeaterItem item in repSection.Items)
            {
                GridView gvQualificationQuestion = item.FindControl("gvQualificationQuestion") as GridView;
                HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
                gvQualificationQuestion.Visible = true;
                if (dt.Rows.Count == 0)
                {
                    dt.Rows.Add(dt.NewRow());
                    gvQualificationQuestion.DataSource = dt;
                    gvQualificationQuestion.DataBind();
                    gvQualificationQuestion.Rows[0].Visible = false;
                    gvQualificationQuestion.Rows[0].Controls.Clear();
                    gvQualificationQuestion.Rows[0].Cells.Clear();
                }
                else
                {
                    var dr = dt.AsEnumerable()
                                           .Where(r => r.Field<int>("Envelop_ID") == EnvelopID &&
                                                  r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(hdnSectionDetailID.Value)
                                                  );
                    DataTable dtQuestion = dr.Any() ? dr.CopyToDataTable() : dt.Clone();
                    gvQualificationQuestion.DataSource = dtQuestion;
                    gvQualificationQuestion.DataBind();
                }
                this.lblError.Text = "";
            }
        }
        else if (EnvelopID == 2)
        {
            foreach (RepeaterItem item in repTechnicalSection.Items)
            {
                GridView gvTechnicalQuestion = item.FindControl("gvTechnicalQuestion") as GridView;
                HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
                gvTechnicalQuestion.Visible = true;
                if (secid == hdnSectionDetailID.Value)
                {
                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                        {
                            dt.Rows.Add(dt.NewRow());
                            gvTechnicalQuestion.DataSource = dt;
                            gvTechnicalQuestion.DataBind();
                            gvTechnicalQuestion.Rows[0].Visible = false;
                            gvTechnicalQuestion.Rows[0].Controls.Clear();
                            gvTechnicalQuestion.Rows[0].Cells.Clear();
                        }
                        else
                        {
                            var dr = dt.AsEnumerable()
                                            .Where(r => r.Field<int>("Envelop_ID") == EnvelopID &&
                                                   r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(hdnSectionDetailID.Value)
                                                   );
                            DataTable dtQuestion = dr.Any() ? dr.CopyToDataTable() : dt.Clone();
                            gvTechnicalQuestion.DataSource = dtQuestion;
                            gvTechnicalQuestion.DataBind();
                        }
                    }

                }
                this.lblError.Text = "";
            }
        }
        else if (EnvelopID == 3)
        {
            foreach (RepeaterItem item in repCommercialSection.Items)
            {
                HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
                HiddenField hdnIsPriceSection = item.FindControl("hdnIsPriceSection") as HiddenField;
                HtmlGenericControl dvPrice = (HtmlGenericControl)item.FindControl("dvPrice");
                HtmlGenericControl dvGen = (HtmlGenericControl)item.FindControl("dvGen");

                 if (hdnIsPriceSection.Value == "True")
                {
                    if (dtItem != null)
                    {
                        if (dtItem.Rows.Count > 0)
                        {
                            GridView gvQuestionItemDetail = item.FindControl("gvQuestionItemDetail") as GridView;
                            dvPrice.Visible = true;
                            dvGen.Visible = false;
                            var dr = dtItem.AsEnumerable()
                                                .Where(r => r.Field<int>("Envelop_ID") == EnvelopID &&
                                                       r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(hdnSectionDetailID.Value)
                                                       );
                            DataTable dtQuestion = dr.Any() ? dr.CopyToDataTable() : dtItem.Clone();
                            gvQuestionItemDetail.DataSource = dtQuestion;
                            gvQuestionItemDetail.DataBind();
                        }
                        else
                        {
                            dvPrice.Visible = true;
                            dvGen.Visible = false;
                        }
                    }
                }
                else if (hdnIsPriceSection.Value == "False")
                {
                    GridView gvCommercialQuestion = item.FindControl("gvCommercialQuestion") as GridView;
                    dvPrice.Visible = false;
                    dvGen.Visible = true;
                    gvCommercialQuestion.Visible = true;
                    if (dt != null)
                    {
                        if (dt.Rows.Count == 0)
                        {
                            dt.Rows.Add(dt.NewRow());
                            gvCommercialQuestion.DataSource = dt;
                            gvCommercialQuestion.DataBind();
                            gvCommercialQuestion.Rows[0].Visible = false;
                            gvCommercialQuestion.Rows[0].Controls.Clear();
                            gvCommercialQuestion.Rows[0].Cells.Clear();
                        }
                        else
                        {
                            var dr = dt.AsEnumerable()
                                            .Where(r => r.Field<int>("Envelop_ID") == EnvelopID &&
                                                   r.Field<long>("RFQ_Section_Detail_ID") == long.Parse(hdnSectionDetailID.Value)
                                                   );
                            DataTable dtQuestion = dr.Any() ? dr.CopyToDataTable() : dt.Clone();
                            gvCommercialQuestion.DataSource = dtQuestion;
                            gvCommercialQuestion.DataBind();
                        }
                    }
                    
                    this.lblError.Text = "";
                }
            }
        }
    }
    private void fillgvQuestionDetail()
    {

        foreach (RepeaterItem item in repSection.Items)
        {
            GridView gvQualificationQuestion = item.FindControl("gvQualificationQuestion") as GridView;
            HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;

            Result rst = RFQBO.RFQQuestionDetailGetData(long.Parse(hdnRFQID.Value), 1, long.Parse(hdnSectionDetailID.Value));

            if ((bool)rst.IsSuccessful)
            {
                fillQuestionGrid(int.Parse(hdnQualificaionEnvelopID.Value), rst.ResultSet.Tables[0], null, hdnSectionDetailID.Value);
               
                this.lblError.Text = "";
            }
            else
            {
                this.lblError.Visible = true;
                this.lblError.Text = rst.Message.ToString();
            }
        }

    }
    private void SectionPopulateBusniessObjects(string Mode, int Envelop_ID, int Section_Type_ID, string Section_Title, long? RFQSectionDetailID, bool IsPriceSection)
    {
        if (Mode == "Insert")
        {
            RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
            RFQBO.Envelop_ID = Envelop_ID; 
            RFQBO.Section_Type_ID = Section_Type_ID; 
            RFQBO.Section_Title = Section_Title;
            RFQBO.IsPriceSection = IsPriceSection;
            RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Created_By_Date = DateTime.Now;
        }
        else if (Mode == "Update")
        {
            RFQBO.Section_Title = Section_Title;
            RFQBO.RFQSectionDetailID = Convert.ToInt64(RFQSectionDetailID); 
            RFQBO.Modified_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Modified_By_Date = DateTime.Now;
        }

        
    }
    protected void btnOkay_Click(object sender, EventArgs e)
    {
        if (btnOkay.Text == "Save")
        {
            SectionPopulateBusniessObjects("Insert", Int32.Parse(hdnQualificaionEnvelopID.Value), Int32.Parse(ddlQualificaionSectionType.SelectedValue), txtQualificaionSectionDesription.Text, null, false);
            Result rst = RFQBO.SectionDetailInsert();
                fillSectionDetail(int.Parse(hdnQualificaionEnvelopID.Value));
                ddlQualificaionSectionType.SelectedIndex = -1;
                txtQualificaionSectionDesription.Text = string.Empty;
       
        }
        else if (btnOkay.Text == "Update")
        {
            SectionPopulateBusniessObjects("Update", Int32.Parse(hdnQualificaionEnvelopID.Value), Int32.Parse(ddlQualificaionSectionType.SelectedValue), txtQualificaionSectionDesription.Text, Convert.ToInt64(ViewState["hdnSectionDetailID"].ToString()), false);
            Result rst = RFQBO.SectionDetailUpdate();
                fillSectionDetail(int.Parse(hdnQualificaionEnvelopID.Value));
                ddlQualificaionSectionType.SelectedIndex = -1;
                txtQualificaionSectionDesription.Text = string.Empty;
                btnOkay.Text = "Save";
            
        }
    }
    private void QuestionItemDetailPopulateBusniessObjects(long? RFQQuestionDetailID, string Mode, long RFQ_ID, int Envelop_ID, long RFQSectionDetailID, string Item_ID, string Item_Description, int Units_Of_Measurement, decimal Quantity, long? SequenceNo)
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.Envelop_ID = Envelop_ID; 
        RFQBO.RFQSectionDetailID = RFQSectionDetailID;
        RFQBO.Item_ID = Item_ID;
        RFQBO.Item_Description = Item_Description;
        RFQBO.Units_Of_Measurement = Units_Of_Measurement;
        RFQBO.Quantity = Quantity;
        if (Mode == "Insert")
        {
            RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Created_By_Date = DateTime.Now;
        }
        else if (Mode == "Update")
        {
            RFQBO.SequenceNo = Convert.ToInt64(SequenceNo);
            RFQBO.RFQQuestionDetailID = Convert.ToInt64(RFQQuestionDetailID);
            RFQBO.RFQQuestionItemDetailID = Convert.ToInt64(RFQQuestionDetailID);
            RFQBO.Modified_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Modified_By_Date = DateTime.Now;
        }
    }
    private void QuestionDetailPopulateBusniessObjects(long? RFQQuestionDetailID, string Mode, long RFQ_ID, int Envelop_ID, long RFQSectionDetailID, string Question, string QuestionDescription, long? SequenceNo)
    {
        RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
        RFQBO.Envelop_ID = Envelop_ID; 
        RFQBO.RFQSectionDetailID = RFQSectionDetailID;
        RFQBO.Question = Question;
        RFQBO.QuestionDescription = QuestionDescription;
        if (Mode == "Insert")
        {
            RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Created_By_Date = DateTime.Now;
        }
        else if (Mode == "Update")
        {
            RFQBO.SequenceNo = Convert.ToInt64(SequenceNo);
            RFQBO.RFQQuestionDetailID = Convert.ToInt64(RFQQuestionDetailID);
            RFQBO.Modified_By_ID = long.Parse(AppUtility.GetEmployeeID);
            RFQBO.Modified_By_Date = DateTime.Now;
        }
    }
    protected void gvQualificationQuestion_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            GridView gvQualificationQuestion = sender as GridView;
            RepeaterItem item = gvQualificationQuestion.NamingContainer as RepeaterItem;
            TextBox txtQualificationQuestion = (TextBox)gvQualificationQuestion.FooterRow.FindControl("txtQualificationQuestionAdd");
            RequiredFieldValidator rfvQualificationQuestion = (RequiredFieldValidator)gvQualificationQuestion.FooterRow.FindControl("rfvQualificationQuestionAdd");
            rfvQualificationQuestion.Enabled = true;
            TextBox txtQualificationQuestion_Description = (TextBox)gvQualificationQuestion.FooterRow.FindControl("txtQualificationQuestion_DescriptionAdd");
            RequiredFieldValidator rfvQualificationQuestion_Description = (RequiredFieldValidator)gvQualificationQuestion.FooterRow.FindControl("rfvQualificationQuestion_DescriptionAdd");
            rfvQualificationQuestion_Description.Enabled = true;
            HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
            Page.Validate("Question");
            if (Page.IsValid == true)
            {
                QuestionDetailPopulateBusniessObjects(
                                                        null,
                                                        "Insert",
                                                        long.Parse(hdnRFQID.Value),
                                                        Int32.Parse(hdnQualificaionEnvelopID.Value),
                                                        Int32.Parse(hdnSectionDetailID.Value),
                                                        txtQualificationQuestion.Text,
                                                        txtQualificationQuestion_Description.Text,
                                                        null);
                Result rst = RFQBO.RFQQuestionDetailInsert();
                fillgvQuestionDetail();
             
            }
        }
    }
    protected void gvQualificationQuestion_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
    {
        GridView gvQualificationQuestion = sender as GridView;

        Result rst = default(Result);
        long RFQQuestionDetailID = Convert.ToInt32(gvQualificationQuestion.DataKeys[e.RowIndex].Values[0].ToString());
        rst = this.RFQBO.QuestionDetailDeleteRecord(RFQQuestionDetailID);
        if ((bool)rst.IsSuccessful)
        {
                this.lblError.Visible = false;
                this.lblError.Text = "";
                gvQualificationQuestion.ShowFooter = true;
                gvQualificationQuestion.EditIndex = -1;
                this.fillgvQuestionDetail();
            
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }

    }
    protected void gvQualificationQuestion_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView gvQualificationQuestion = sender as GridView;
        gvQualificationQuestion.EditIndex = e.NewEditIndex;
        fillgvQuestionDetail();
    }
    protected void gvQualificationQuestion_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridView gvQualificationQuestion = sender as GridView;
        RepeaterItem item = gvQualificationQuestion.NamingContainer as RepeaterItem;
        long RFQ_Question_Detail_ID = Convert.ToInt32(gvQualificationQuestion.DataKeys[e.RowIndex].Value.ToString());
        GridViewRow gvRow = (GridViewRow)gvQualificationQuestion.Rows[e.RowIndex];

        TextBox txtQualificationQuestion = (TextBox)gvRow.FindControl("txtQualificationQuestionEdit");
        RequiredFieldValidator rfvQualificationQuestion = (RequiredFieldValidator)gvRow.FindControl("rfvQualificationQuestionEdit");
        rfvQualificationQuestion.Enabled = true;

        TextBox txtQualificationQuestion_Description = (TextBox)gvRow.FindControl("txtQualificationQuestion_DescriptionEdit");
        RequiredFieldValidator rfvQualificationQuestion_Description = (RequiredFieldValidator)gvRow.FindControl("rfvQualificationQuestion_DescriptionEdit");
        rfvQualificationQuestion_Description.Enabled = true;

        TextBox txtQualificationQuestion_SequenceNo = (TextBox)gvRow.FindControl("txtQualificationQuestion_SequenceNoEdit");
        RequiredFieldValidator rfvQualificationQuestion_SequenceNo = (RequiredFieldValidator)gvRow.FindControl("rfvQualificationQuestion_SequenceNoEdit");
        rfvQualificationQuestion_SequenceNo.Enabled = true;

        CompareValidator cvQualificationQuestion_SequenceNo = (CompareValidator)gvRow.FindControl("cvQualificationQuestion_SequenceNoEdit");
        cvQualificationQuestion_SequenceNo.Enabled = true;

        HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
        Page.Validate("Question");

        if (Page.IsValid == true)
        {
            QuestionDetailPopulateBusniessObjects(
                                                    RFQ_Question_Detail_ID,
                                                    "Update",
                                                    long.Parse(hdnRFQID.Value),
                                                    Int32.Parse(hdnQualificaionEnvelopID.Value),
                                                    Int32.Parse(hdnSectionDetailID.Value),
                                                    txtQualificationQuestion.Text,
                                                    txtQualificationQuestion_Description.Text,
                                                    long.Parse(txtQualificationQuestion_SequenceNo.Text));

            Result rst = RFQBO.RFQQuestionDetailUpdate();
        //    Result rst1 = saBO.InsertRecord(User.Identity.Name, hdnRFQID.Value, FormID, ActivityTypes.Update_Question_Qualification, AppUtility.GetEmployeeID, "");
          
                gvQualificationQuestion.EditIndex = -1;
                fillgvQuestionDetail();
        }
    }
    protected void gvQualificationQuestion_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView gvQualificationQuestion = sender as GridView;
        gvQualificationQuestion.EditIndex = -1;
        fillgvQuestionDetail();
    }
    protected void repSection_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string SectionTitle = ((Literal)e.Item.FindControl("LitSection_Title")).Text;
        string SectionType = ((Literal)e.Item.FindControl("LitCommercialSection_Type")).Text;
        switch (e.CommandName)
        {
            case "Edit":
                ViewState["hdnSectionDetailID"] = ((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value;
                mpeQualificaionEnvelop.Show();
                btnOkay.Text = "Update";
                txtQualificaionSectionDesription.Text = SectionTitle;
                ddlCommercialSectionType.SelectedItem.Text = SectionType;
                break;

            case "Delete":

                long hdnSectionDetailID = Convert.ToInt64(((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value);
                Result rst = RFQBO.SectionDetailDeleteRecord(hdnSectionDetailID);
                    fillSectionDetail(int.Parse(hdnQualificaionEnvelopID.Value));
                break;
            default:
                break;
        }
    }
    protected void gvSupplierAttachmentDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        Result rst = default(Result);
        string fileName = null;
        if (e.CommandName == "Add")
        {
            FileUpload fuAttachment = (FileUpload)this.gvSupplierAttachmentDetail.FooterRow.FindControl("fuSupplierAttachmentAdd");
            RequiredFieldValidator rfvAttachment = (RequiredFieldValidator)this.gvSupplierAttachmentDetail.FooterRow.FindControl("rfvSupplierAttachmentAdd");
            rfvAttachment.Enabled = true;
            int companyid = UserProfileInfo.GetProfile.CompanyID;
            Page.Validate("Attachment");
            if (Page.IsValid == true)
            {
                if (fuAttachment.HasFile)
                {
                    fileName = fuAttachment.PostedFile.FileName;
                    fileName = string.Concat(companyid, "-", this.lbrfqid.Text + "-" + fileName);
                    this.RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
                    this.RFQBO.Attachment = fileName;
                    this.RFQBO.AttachmentVisable = 'S';
                    rst = this.RFQBO.AttachmentInsertRecord();

                    if ((bool)rst.IsSuccessful)
                    {
                        string SaveLocation = Server.MapPath("~/RFQAttachment/Supplier") + "\\" + fileName;
                        fuAttachment.PostedFile.SaveAs(SaveLocation);
                            this.lblError.Visible = false;
                            this.lblError.Text = "";
                            this.gvAttachmentDetail.EditIndex = -1;
                            this.fillGVAttachmentDetail(); 
                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = rst.Message.ToString();
                    }
                }
                else
                {
                    //Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>");
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('Please select a file to upload.');", true);
                    return;
                }
            }
        }
    }
    protected void gvSupplierAttachmentDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        Result rst = default(Result);
        string fileName = this.gvSupplierAttachmentDetail.Rows[e.RowIndex].Cells[3].Text;
        long RFQAttachDetailID = Convert.ToInt32(gvSupplierAttachmentDetail.DataKeys[e.RowIndex].Values[0].ToString());
        rst = this.RFQBO.AttachmentDeleteRecord(RFQAttachDetailID);
        if ((bool)rst.IsSuccessful)
        {
            System.IO.File.Delete(Server.MapPath("~/RFQAttachment/Supplier") + "\\" + fileName);
                this.lblError.Visible = false;
                this.lblError.Text = "";
                this.gvSupplierAttachmentDetail.ShowFooter = true;
                this.gvSupplierAttachmentDetail.EditIndex = -1;
                this.fillGVAttachmentDetail();
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    private void TechnicalfillSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        repTechnicalSection.DataSource = rst.ResultSet.Tables[0];
        repTechnicalSection.DataBind();
        fillgvTechnicalQuestionDetail();
    }
    private void fillgvTechnicalQuestionDetail()
    {
        foreach (RepeaterItem item in repTechnicalSection.Items)
        {
            GridView gvTechnicalQuestion = item.FindControl("gvTechnicalQuestion") as GridView;
            HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
            Result rst = RFQBO.RFQQuestionDetailGetData(long.Parse(hdnRFQID.Value), 2, long.Parse(hdnSectionDetailID.Value));
            if ((bool)rst.IsSuccessful)
            {
                fillQuestionGrid(int.Parse(hdnTechnicalEnvelopID.Value), rst.ResultSet.Tables[0], null, hdnSectionDetailID.Value);
                this.lblError.Text = "";
            }
            else
            {
                this.lblError.Visible = true;
                this.lblError.Text = rst.Message.ToString();
            }
        }
    }
    protected void btnTechnicalOkay_Click(object sender, EventArgs e)
    {
        if (txtTechnicalSectionDesription.Text != "")
        {
            if (btnTechnicalOkay.Text == "Save")
            {
                SectionPopulateBusniessObjects("Insert", Int32.Parse(hdnTechnicalEnvelopID.Value), Int32.Parse(ddlTechnicalSectionType.SelectedValue), txtTechnicalSectionDesription.Text, null, false);
                Result rst = RFQBO.SectionDetailInsert();
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 36, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    TechnicalfillSectionDetail(int.Parse(hdnTechnicalEnvelopID.Value));
                    ddlTechnicalSectionType.SelectedIndex = -1;
                    txtTechnicalSectionDesription.Text = string.Empty;
                }
            }
            else if (btnTechnicalOkay.Text == "Update")
            {
                SectionPopulateBusniessObjects("Update", Int32.Parse(hdnTechnicalEnvelopID.Value), Int32.Parse(ddlTechnicalSectionType.SelectedValue), txtTechnicalSectionDesription.Text, Convert.ToInt64(ViewState["hdnSectionDetailID"].ToString()), false);
                Result rst = RFQBO.SectionDetailUpdate();
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 37, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    TechnicalfillSectionDetail(int.Parse(hdnTechnicalEnvelopID.Value));
                    ddlTechnicalSectionType.SelectedIndex = -1;
                    txtTechnicalSectionDesription.Text = string.Empty;
                    btnTechnicalOkay.Text = "Save";
                }
            }
            else
            {
                lblError.Text = "Please fill the Section Description.";
            }
        }  
    }
    protected void gvTechnicalQuestion_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView gvTechnicalQuestion = sender as GridView;
        gvTechnicalQuestion.EditIndex = e.NewEditIndex;
        fillgvTechnicalQuestionDetail();
    }
    protected void gvTechnicalQuestion_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridView gvTechnicalQuestion = sender as GridView;
        RepeaterItem item = gvTechnicalQuestion.NamingContainer as RepeaterItem;
        long RFQ_Question_Detail_ID = Convert.ToInt32(gvTechnicalQuestion.DataKeys[e.RowIndex].Value.ToString());
        GridViewRow gvRow = (GridViewRow)gvTechnicalQuestion.Rows[e.RowIndex];
        TextBox txtTechnicalQuestion = (TextBox)gvRow.FindControl("txtTechnicalQuestionEdit");
        RequiredFieldValidator rfvTechnicalQuestion = (RequiredFieldValidator)gvRow.FindControl("rfvTechnicalQuestionEdit");
        rfvTechnicalQuestion.Enabled = true;
        TextBox txtTechnicalQuestion_Description = (TextBox)gvRow.FindControl("txtTechnicalQuestion_DescriptionEdit");
        RequiredFieldValidator rfvTechnicalQuestion_Description = (RequiredFieldValidator)gvRow.FindControl("rfvTechnicalQuestion_DescriptionEdit");
        rfvTechnicalQuestion_Description.Enabled = true;
        TextBox txtTechnicalQuestion_SequenceNo = (TextBox)gvRow.FindControl("txtTechnicalQuestion_SequenceNoEdit");
        RequiredFieldValidator rfvTechnicalQuestion_SequenceNo = (RequiredFieldValidator)gvRow.FindControl("rfvTechnicalQuestion_SequenceNoEdit");
        rfvTechnicalQuestion_SequenceNo.Enabled = true;
        CompareValidator cvTechnicalQuestion_SequenceNo = (CompareValidator)gvRow.FindControl("cvTechnicalQuestion_SequenceNoEdit");
        cvTechnicalQuestion_SequenceNo.Enabled = true;
        HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
        Page.Validate("Question");
        if (Page.IsValid == true)
        {
            QuestionDetailPopulateBusniessObjects(
                                                    RFQ_Question_Detail_ID,
                                                    "Update",
                                                    long.Parse(hdnRFQID.Value),
                                                    Int32.Parse(hdnTechnicalEnvelopID.Value),
                                                    Int32.Parse(hdnSectionDetailID.Value),
                                                    txtTechnicalQuestion.Text,
                                                    txtTechnicalQuestion_Description.Text,
                                                    long.Parse(txtTechnicalQuestion_SequenceNo.Text));
            Result rst = RFQBO.RFQQuestionDetailUpdate();
                gvTechnicalQuestion.EditIndex = -1;
                fillgvTechnicalQuestionDetail();
        }
    }
    protected void gvTechnicalQuestion_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView gvQualificationQuestion = sender as GridView;
        gvQualificationQuestion.EditIndex = -1;
        fillgvTechnicalQuestionDetail();
    }
    private void CommercailfillSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        repCommercialSection.DataSource = rst.ResultSet.Tables[0];
        repCommercialSection.DataBind();
        fillgvCommercialQuestionDetail();
    }
    private void fillgvCommercialQuestionDetail()
    {
        foreach (RepeaterItem item in repCommercialSection.Items)
        {
            HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
            HiddenField hdnIsPriceSection = item.FindControl("hdnIsPriceSection") as HiddenField;
            HtmlGenericControl dvPrice = (HtmlGenericControl)item.FindControl("dvPrice");
            HtmlGenericControl dvGen = (HtmlGenericControl)item.FindControl("dvGen");
            if (hdnIsPriceSection.Value == "True")
            {
                GridView gvQuestionItemDetail = item.FindControl("gvQuestionItemDetail") as GridView;
                dvPrice.Visible = true;
                dvGen.Visible = false;
                Result rst = RFQBO.RFQQuestionItemDetailGetData(long.Parse(hdnRFQID.Value), 3, long.Parse(hdnSectionDetailID.Value));
                fillQuestionGrid(int.Parse(hdnCommercialEnvelopID.Value), null, rst.ResultSet.Tables[0], hdnSectionDetailID.Value);
            }
            else if (hdnIsPriceSection.Value == "False")
            {
                GridView gvCommercialQuestion = item.FindControl("gvCommercialQuestion") as GridView;
                dvPrice.Visible = false;
                dvGen.Visible = true;
                Result rst = RFQBO.RFQQuestionDetailGetData(long.Parse(hdnRFQID.Value), 3, long.Parse(hdnSectionDetailID.Value));
                if ((bool)rst.IsSuccessful)
                {
                    fillQuestionGrid(int.Parse(hdnCommercialEnvelopID.Value), rst.ResultSet.Tables[0], null, hdnSectionDetailID.Value);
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
    protected void btnCommercialOkay_Click(object sender, EventArgs e)
    {
        if (txtCommercialSectionDesription.Text != "")
        {
            if (btnCommercialOkay.Text == "Save")
            {
                SectionPopulateBusniessObjects("Insert", Int32.Parse(hdnCommercialEnvelopID.Value), Int32.Parse(ddlCommercialSectionType.SelectedValue), txtCommercialSectionDesription.Text, null, bool.Parse(hdnIsPriceSection.Value));
                Result rst = RFQBO.SectionDetailInsert();
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 36, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    CommercailfillSectionDetail(int.Parse(hdnCommercialEnvelopID.Value));
                    ddlCommercialSectionType.SelectedIndex = -1;
                    txtCommercialSectionDesription.Text = string.Empty;
                    hdnIsPriceSection.Value = "";
                }
            }
            else if (btnCommercialOkay.Text == "Update")
            {
                SectionPopulateBusniessObjects("Update", Int32.Parse(hdnCommercialEnvelopID.Value), Int32.Parse(ddlCommercialSectionType.SelectedValue), txtCommercialSectionDesription.Text, Convert.ToInt64(ViewState["hdnSectionDetailID"].ToString()), bool.Parse(ViewState["IsPriceSection"].ToString()));
                Result rst = RFQBO.SectionDetailUpdate();
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 37, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    CommercailfillSectionDetail(int.Parse(hdnCommercialEnvelopID.Value));
                    ddlCommercialSectionType.SelectedIndex = -1;
                    txtCommercialSectionDesription.Text = string.Empty;
                    btnOkay.Text = "Save";
                    btnCommercialOkay.Text = "Save";
                    hdnIsPriceSection.Value = "";
                }
            }
        }
        else
        {
            lblError.Text = "Please fill the Section Description.";
        }
        
    }
    protected void repTechnicalSection_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string SectionTitle = ((Literal)e.Item.FindControl("LitTechnicalSection_Title")).Text;
        string SectionType = ((Literal)e.Item.FindControl("LitCommercialSection_Type")).Text;
        switch (e.CommandName)
        {
            case "Edit":
                ViewState["hdnSectionDetailID"] = ((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value;
                mpeTechnicalEnvelop.Show();
                btnTechnicalOkay.Text = "Update";
                txtTechnicalSectionDesription.Text = SectionTitle;
                ddlTechnicalSectionType.SelectedItem.Text = SectionType;
                break;

            case "Delete":

                long hdnSectionDetailID = Convert.ToInt64(((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value);
                Result rst = RFQBO.SectionDetailDeleteRecord(hdnSectionDetailID);
                if ((bool)rst.IsSuccessful)
                {
                    Result rst2 = RFQBO.updateSectionSequencenumber(long.Parse(hdnRFQID.Value),2);
                    TechnicalfillSectionDetail(int.Parse(hdnTechnicalEnvelopID.Value));
                }
                break;
            default:
                break;
        }  
        
    }
    protected void repCommercialSection_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string SectionTitle = ((Literal)e.Item.FindControl("LitCommercialSection_Title")).Text;
        string SectionType = ((Literal)e.Item.FindControl("LitCommercialSection_Type")).Text;
        switch (e.CommandName)
        {
            case "Edit":
                ViewState["hdnSectionDetailID"] = ((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value;
                ViewState["IsPriceSection"] = ((HiddenField)e.Item.FindControl("hdnIsPriceSection")).Value;
                mpeCommercialEnvelop.Show();
                btnCommercialOkay.Text = "Update";
               txtCommercialSectionDesription.Text = SectionTitle;
               ddlCommercialSectionType.SelectedItem.Text = SectionType;
                break;

            case "Delete":
                    long hdnSectionDetailID = Convert.ToInt64(((HiddenField)e.Item.FindControl("hdnSectionDetailID")).Value);
                    Result rst = RFQBO.SectionDetailDeleteRecord(hdnSectionDetailID);
                    Result rst2 = RFQBO.updateSectionSequencenumber(long.Parse(hdnRFQID.Value),2);
                    CommercailfillSectionDetail(int.Parse(hdnCommercialEnvelopID.Value));
                break;
            default:
                break;
 }
    }
    protected void gvTechnicalQuestion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            GridView gvTechnicalQuestion = sender as GridView;
            RepeaterItem item = gvTechnicalQuestion.NamingContainer as RepeaterItem;
            TextBox txtTechnicalQuestion = (TextBox)gvTechnicalQuestion.FooterRow.FindControl("txtTechnicalQuestionAdd");
            RequiredFieldValidator rfvTechnicalQuestion = (RequiredFieldValidator)gvTechnicalQuestion.FooterRow.FindControl("rfvTechnicalQuestionAdd");
            rfvTechnicalQuestion.Enabled = true;
            TextBox txtTechnicalQuestion_Description = (TextBox)gvTechnicalQuestion.FooterRow.FindControl("txtTechnicalQuestion_DescriptionAdd");
            RequiredFieldValidator rfvTechnicalQuestion_Description = (RequiredFieldValidator)gvTechnicalQuestion.FooterRow.FindControl("rfvTechnicalQuestion_DescriptionAdd");
            rfvTechnicalQuestion_Description.Enabled = true;
            HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
            Page.Validate("Question");
            if (Page.IsValid == true)
            {
                QuestionDetailPopulateBusniessObjects(
                                                        null,
                                                        "Insert",
                                                        long.Parse(hdnRFQID.Value),
                                                        Int32.Parse(hdnTechnicalEnvelopID.Value),
                                                        Int32.Parse(hdnSectionDetailID.Value),
                                                        txtTechnicalQuestion.Text,
                                                        txtTechnicalQuestion_Description.Text,
                                                        null);
                Result rst = RFQBO.RFQQuestionDetailInsert();            
                if ((bool)rst.IsSuccessful)
                {
                    fillgvTechnicalQuestionDetail();
                }
            }
        }
    }
    protected void gvCommercialQuestion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Add"))
        {
            GridView gvCommercialQuestion = sender as GridView;
            RepeaterItem item = gvCommercialQuestion.NamingContainer as RepeaterItem;
            TextBox txtCommercialQuestion = (TextBox)gvCommercialQuestion.FooterRow.FindControl("txtCommercialQuestionAdd");
            RequiredFieldValidator rfvCommercialQuestion = (RequiredFieldValidator)gvCommercialQuestion.FooterRow.FindControl("rfvCommercialQuestionAdd");
            rfvCommercialQuestion.Enabled = true;
            TextBox txtCommercialQuestion_Description = (TextBox)gvCommercialQuestion.FooterRow.FindControl("txtCommercialQuestion_DescriptionAdd");
            RequiredFieldValidator rfvCommercialQuestion_Description = (RequiredFieldValidator)gvCommercialQuestion.FooterRow.FindControl("rfvCommercialQuestion_DescriptionAdd");
            rfvCommercialQuestion_Description.Enabled = true;
            HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
            Page.Validate("Question");
            if (Page.IsValid == true)
            {
                QuestionDetailPopulateBusniessObjects(
                                                        null,
                                                        "Insert",
                                                        long.Parse(hdnRFQID.Value),
                                                        Int32.Parse(hdnCommercialEnvelopID.Value),
                                                        Int32.Parse(hdnSectionDetailID.Value),
                                                        txtCommercialQuestion.Text,
                                                        txtCommercialQuestion_Description.Text,
                                                        null);
                Result rst = RFQBO.RFQQuestionDetailInsert();
                if ((bool)rst.IsSuccessful)
                {
                    Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 38, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                    if ((bool)rst1.IsSuccessful)
                    {
                        fillgvCommercialQuestionDetail();
                    }
                }
            }
        }
    }
    protected void gvTechnicalQuestion_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        GridView gvTechnicalQuestion = sender as GridView;
        RepeaterItem item = gvTechnicalQuestion.NamingContainer as RepeaterItem;
        Result rst = default(Result);
        long RFQQuestionDetailID = Convert.ToInt32(gvTechnicalQuestion.DataKeys[e.RowIndex].Values[0].ToString());
        rst = this.RFQBO.QuestionDetailDeleteRecord(RFQQuestionDetailID);
        if ((bool)rst.IsSuccessful)
        {
            HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
            Result rst1 = RFQBO.updateSequencenumber(long.Parse(hdnRFQID.Value), 2, long.Parse(hdnSectionDetailID.Value));
            if ((bool)rst1.IsSuccessful)
            {
                this.lblError.Visible = false;
                this.lblError.Text = "";
                gvTechnicalQuestion.ShowFooter = true;
                gvTechnicalQuestion.EditIndex = -1;
                this.fillgvTechnicalQuestionDetail();
            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    protected void gvCommercialQuestion_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        GridView gvCommercialQuestion = sender as GridView;
        RepeaterItem item = gvCommercialQuestion.NamingContainer as RepeaterItem;
        Result rst = default(Result);
        long RFQQuestionDetailID = Convert.ToInt32(gvCommercialQuestion.DataKeys[e.RowIndex].Values[0].ToString());
        rst = this.RFQBO.QuestionDetailDeleteRecord(RFQQuestionDetailID);
        if ((bool)rst.IsSuccessful)
        {
            if ((bool)rst.IsSuccessful)
            {
                HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
                Result rst2 = RFQBO.updateSequencenumber(long.Parse(hdnRFQID.Value), 3, long.Parse(hdnSectionDetailID.Value));
                if ((bool)rst2.IsSuccessful)
                {
                    this.lblError.Visible = false;
                    this.lblError.Text = "";
                    gvCommercialQuestion.ShowFooter = true;
                    gvCommercialQuestion.EditIndex = -1;
                    this.fillgvCommercialQuestionDetail();
                } 
            }
        }
        else
        {
            this.lblError.Visible = true;
            this.lblError.Text = rst.Message.ToString();
        }
    }
    protected void gvCommercialQuestion_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView gvCommercialQuestion = sender as GridView;
        gvCommercialQuestion.EditIndex = e.NewEditIndex;
        fillgvCommercialQuestionDetail();
    }
    protected void gvCommercialQuestion_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridView gvCommercialQuestion = sender as GridView;
        RepeaterItem item = gvCommercialQuestion.NamingContainer as RepeaterItem;
        long RFQ_Question_Detail_ID = Convert.ToInt32(gvCommercialQuestion.DataKeys[e.RowIndex].Value.ToString());
        GridViewRow gvRow = (GridViewRow)gvCommercialQuestion.Rows[e.RowIndex];
        TextBox txtCommercialQuestion = (TextBox)gvRow.FindControl("txtCommercialQuestionEdit");
        RequiredFieldValidator rfvCommercialQuestion = (RequiredFieldValidator)gvRow.FindControl("rfvCommercialQuestionEdit");
        rfvCommercialQuestion.Enabled = true;
        TextBox txtCommercialQuestion_Description = (TextBox)gvRow.FindControl("txtCommercialQuestion_DescriptionEdit");
        RequiredFieldValidator rfvCommercialQuestion_Description = (RequiredFieldValidator)gvRow.FindControl("rfvCommercialQuestion_DescriptionEdit");
        rfvCommercialQuestion_Description.Enabled = true;
        TextBox txtCommercialQuestion_SequenceNo = (TextBox)gvRow.FindControl("txtCommercialQuestion_SequenceNoEdit");
        RequiredFieldValidator rfvCommercialQuestion_SequenceNo = (RequiredFieldValidator)gvRow.FindControl("rfvCommercialQuestion_SequenceNoEdit");
        rfvCommercialQuestion_SequenceNo.Enabled = true;
        CompareValidator cvCommercialQuestion_SequenceNo = (CompareValidator)gvRow.FindControl("cvCommercialQuestion_SequenceNoEdit");
        cvCommercialQuestion_SequenceNo.Enabled = true;
        HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
        Page.Validate("Question");
        if (Page.IsValid == true)
        {
            QuestionDetailPopulateBusniessObjects(
                                                    RFQ_Question_Detail_ID,
                                                    "Update",
                                                    long.Parse(hdnRFQID.Value),
                                                    Int32.Parse(hdnCommercialEnvelopID.Value),
                                                    Int32.Parse(hdnSectionDetailID.Value),
                                                    txtCommercialQuestion.Text,
                                                    txtCommercialQuestion_Description.Text,
                                                    long.Parse(txtCommercialQuestion_SequenceNo.Text));
            Result rst = RFQBO.RFQQuestionDetailUpdate();
            if ((bool)rst.IsSuccessful)
            {
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 39, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    gvCommercialQuestion.EditIndex = -1;
                    fillgvCommercialQuestionDetail();
                }
            }
          
        }
    }
    protected void gvCommercialQuestion_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView gvCommercialQuestion = sender as GridView;
        gvCommercialQuestion.EditIndex = -1;
        fillgvCommercialQuestionDetail();
    }
    protected void btnPriceSave_Click(object sender, EventArgs e)
    {
        Button btnPriceSave = (Button)sender;
        var item = (RepeaterItem)btnPriceSave.NamingContainer;
        RequiredFieldValidator rfvtxtItemDescription = (RequiredFieldValidator)item.FindControl("rfvtxtItemDescription");
        rfvtxtItemDescription.Enabled = true;
        RequiredFieldValidator rfvQuantity = (RequiredFieldValidator)item.FindControl("rfvQuantity");
        rfvQuantity.Enabled = true;
        HiddenField hdnSectionDetailID = (HiddenField)item.FindControl("hdnSectionDetailID");
        TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
        TextBox txtItemID = (TextBox)item.FindControl("txtItemID");
        DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
        TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
        HiddenField hdnRFQItemDetailID = (HiddenField)item.FindControl("hdnRFQItemDetailID");
        Label lblSequenceNo = (Label)item.FindControl("lblSequenceNo");
        TextBox txtSequenceNo = (TextBox)item.FindControl("txtSequenceNo");
        if (Page.IsValid == true)
        {
        if (btnPriceSave.Text == "Save")
        {
            QuestionItemDetailPopulateBusniessObjects(
                                                            null,
                                                            "Insert",
                                                            long.Parse(hdnRFQID.Value),
                                                            Int32.Parse(hdnCommercialEnvelopID.Value),
                                                            Int32.Parse(hdnSectionDetailID.Value),
                                                            txtItemID.Text,
                                                            txtItemDescription.Text,
                                                            Int32.Parse(ddlUnitsOfMeasurement.SelectedValue),
                                                            decimal.Parse(txtQuantity.Text),
                                                            null);
            Result rst = RFQBO.RFQQuestionItemDetailInsert();
            if ((bool)rst.IsSuccessful)
            {
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 40, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                { 
                    fillgvCommercialQuestionDetail();
                    txtItemID.Text = "";
                    txtItemDescription.Text = "";
                    ddlUnitsOfMeasurement.SelectedIndex = -1;
                    txtQuantity.Text = "";
                }   
            }  
        }
        else if (btnPriceSave.Text == "Update")
        {
            QuestionItemDetailPopulateBusniessObjects(
                                                                Int64.Parse(hdnRFQItemDetailID.Value),
                                                                "Update",
                                                                long.Parse(hdnRFQID.Value),
                                                                Int32.Parse(hdnCommercialEnvelopID.Value),
                                                                Int32.Parse(hdnSectionDetailID.Value),
                                                                txtItemID.Text,
                                                                txtItemDescription.Text,
                                                                Int32.Parse(ddlUnitsOfMeasurement.SelectedValue),
                                                                decimal.Parse(txtQuantity.Text),
                                                                Int64.Parse(txtSequenceNo.Text.Trim())
                                                                );
            Result rst = RFQBO.RFQQuestionItemDetailUpdate();
             if ((bool)rst.IsSuccessful)
            {
                Result rst1 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 41, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 10);
                if ((bool)rst1.IsSuccessful)
                {
                    fillgvCommercialQuestionDetail();
                    lblSequenceNo.Visible = false;
                    txtSequenceNo.Visible = false;
                    btnPriceSave.Text = "Save";
                    txtItemID.Text = "";
                    txtItemDescription.Text = "";
                    ddlUnitsOfMeasurement.SelectedIndex = -1;
                    txtQuantity.Text = "";
                }  
            }   
        }

        }
    }
    protected void gvQuestionItemDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
           GridView gvQuestionItemDetail = sender as GridView;
           var item = (RepeaterItem)gvQuestionItemDetail.NamingContainer;
           TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
           TextBox txtItemID = (TextBox)item.FindControl("txtItemID");
           DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
           TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
           Label lblSequenceNo = (Label)item.FindControl("lblSequenceNo");
           TextBox txtSequenceNo = (TextBox)item.FindControl("txtSequenceNo");
           Button btnPriceSave = (Button)item.FindControl("btnPriceSave");
            Result rst = default(Result);
            long RFQItemDetailID = Convert.ToInt32(gvQuestionItemDetail.DataKeys[e.RowIndex].Values[0].ToString());
            rst = this.RFQBO.QuestionItemDetailDeleteRecord(RFQItemDetailID);
            if ((bool)rst.IsSuccessful)
            {   
                    Result rst2 = RFQBO.UpdateSequenceNumberItem(long.Parse(hdnRFQID.Value));
                      if ((bool)rst2.IsSuccessful)
                      {
                          this.lblError.Visible = false;
                          this.lblError.Text = "";
                          gvQuestionItemDetail.ShowFooter = true;
                          gvQuestionItemDetail.EditIndex = -1;
                          this.fillgvCommercialQuestionDetail();
                          txtItemDescription.Text = string.Empty;
                          txtItemID.Text = string.Empty;
                          ddlUnitsOfMeasurement.SelectedIndex = -1;
                          txtQuantity.Text = string.Empty;
                          txtSequenceNo.Text = string.Empty;
                          lblSequenceNo.Visible = false;
                          txtSequenceNo.Visible = false;
                          btnPriceSave.Text = "Save";
                      }
            }
            else
            {
                this.lblError.Visible = true;
                this.lblError.Text = rst.Message.ToString();
            }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static string[] GetItemList(string prefixText, int count)
    {

        DataTable dt = null;
        DataView dv = null;
        List<string> suggestions = new List<string>();
        dt = (DataTable)HttpContext.Current.Session["ItemList"];

        if ((dt != null))
        {
            dv = dt.Copy().DefaultView;
            dv.RowFilter = "Item_Name like  '%" + prefixText + "%' ";
            dv.Sort = "Item_Name Asc";

            string c = prefixText;
            double Num = 0;
            bool isNum = double.TryParse(c, out Num);
            int indx = 0;

            foreach (DataRowView dvr in dv)
            {
                if (indx <= count)
                {
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr["Item_ID"].ToString() + " --- " + dvr["Item_Name"].ToString() + " --- " + dvr["Measurement_Type"].ToString() + " --- " + dvr["Measurment_Type_ID"].ToString(), dvr["Item_ID"].ToString()));
                    indx += 1;
                }
            }
        }
        return suggestions.ToArray();
    }
    protected void txtItemID_TextChanged(object sender, EventArgs e)
    {
        TextBox txtItemID = (TextBox)sender;
        var item = (RepeaterItem)txtItemID.NamingContainer;
        TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
        DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
        
        string[] splitChar = new string[1];
        splitChar[0] = " --- ";
        string[] words = txtItemID.Text.Split(splitChar, StringSplitOptions.None);
        
            txtItemID.Text = words[0].ToString().Trim();
            txtItemDescription.Text = words[1].ToString().Trim();
            ddlUnitsOfMeasurement.SelectedValue = words[3].ToString().Trim(); ;
            
    }
    protected void gvQuestionItemDetail_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Select")
        {
            int row = int.Parse(e.CommandArgument.ToString());
            GridView gvQuestionItemDetail = sender as GridView;
            RepeaterItem item = gvQuestionItemDetail.NamingContainer as RepeaterItem;
            TextBox txtItemID = (TextBox)item.FindControl("txtItemID");
            TextBox txtItemDescription = (TextBox)item.FindControl("txtItemDescription");
            DropDownList ddlUnitsOfMeasurement = (DropDownList)item.FindControl("ddlUnitsOfMeasurement");
            TextBox txtQuantity = (TextBox)item.FindControl("txtQuantity");
            HiddenField hdnRFQItemDetailID = (HiddenField)item.FindControl("hdnRFQItemDetailID");
            Button btnPriceSave = (Button)item.FindControl("btnPriceSave");
            Label lblSequenceNo = (Label)item.FindControl("lblSequenceNo");
            TextBox txtSequenceNo = (TextBox)item.FindControl("txtSequenceNo");


            
            hdnRFQItemDetailID.Value = gvQuestionItemDetail.DataKeys[row].Values[0].ToString();
            txtItemID.Text = gvQuestionItemDetail.Rows[row].Cells[3].Text.Trim();
            txtItemDescription.Text = gvQuestionItemDetail.Rows[row].Cells[4].Text.Trim();
            Label lblUnitMeasurment = (Label)gvQuestionItemDetail.Rows[row].FindControl("lblUnitMeasurment");
            HiddenField hdnQuantity = (HiddenField)gvQuestionItemDetail.Rows[row].FindControl("hdnQuantity");

            
            ddlUnitsOfMeasurement.SelectedValue = lblUnitMeasurment.Text.ToString().Trim();  // gvQuestionItemDetail.Rows[row].Cells[5].Text.Trim();
            txtQuantity.Text = hdnQuantity.Value; //gvQuestionItemDetail.Rows[row].Cells[6].Text.Trim();
            lblSequenceNo.Visible = true;
            txtSequenceNo.Visible = true;
            txtSequenceNo.Text = gvQuestionItemDetail.Rows[row].Cells[2].Text.Trim();
            btnPriceSave.Text = "Update";
        }
    }
    #endregion

    #region RFQResponse
    private void fillSupplierResponseSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        switch (EnvelopID)
        {
            case 1:
                repSupplierQualificationResponse.DataSource = rst.ResultSet.Tables[0];
                repSupplierQualificationResponse.DataBind();
                //fillgvSupplierResponseQuestionDetail(EnvelopID);
                break;

            case 2:
                repSupplierTechnicalResponse.DataSource = rst.ResultSet.Tables[0];
                repSupplierTechnicalResponse.DataBind();
                //fillgvSupplierResponseQuestionDetail(EnvelopID);
                break;

            case 3:
                repSupplierCommercialResponse.DataSource = rst.ResultSet.Tables[0];
                repSupplierCommercialResponse.DataBind();

                break;
        }
        fillgvSupplierResponseQuestionDetail(EnvelopID);
    }
    private void fillgvSupplierResponseQuestionDetail(int EnvelopID) 
    {
        Repeater r = null;
        string gv = "";
        string gv1 = "";
        if (EnvelopID == 1)
        {
            r = repSupplierQualificationResponse;
            gv = "gvSupplierQualificationResponse";

        }
        else if (EnvelopID == 2)
        {
            r = repSupplierTechnicalResponse;
            gv = "gvSupplierTechnicalResponse";
        }
        else if (EnvelopID == 3)
        {
            r = repSupplierCommercialResponse;
            gv = "gvSupplierCommercialResponse";
            gv1 = "gvSupplierCommercialItemResponse";
        }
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
               if (rst.ResultSet.Tables[0].Rows[0][9].ToString() !="")
               {
                   decimal total = rst.ResultSet.Tables[0].AsEnumerable().Sum(row => row.Field<decimal>("totalPrice"));
                   gvSupplierQualificationItemResponse.FooterRow.Cells[7].Text = "Grand Total";
                   gvSupplierQualificationItemResponse.FooterRow.Cells[7].HorizontalAlign = HorizontalAlign.Right;
                   gvSupplierQualificationItemResponse.FooterRow.Cells[8].Text = total.ToString("N2");
               }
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
    protected void btnQualificationEditResponse_Click(object sender, EventArgs e)
    {
        Session["RFQID"] = hdnRFQID.Value;
        Session["EnvelopID"] = hdnQualificaionEnvelopID.Value;
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQSupplierResponse.aspx'", true);
    }
    protected void btnTechnicalEditResponse_Click(object sender, EventArgs e)
    {
        Session["RFQID"] = hdnRFQID.Value;
        Session["EnvelopID"] = hdnTechnicalEnvelopID.Value;
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQSupplierResponse.aspx'", true);
    }
    protected void btnCommercialEditResponse_Click(object sender, EventArgs e)
    {
        Session["RFQID"] = hdnRFQID.Value;
        Session["EnvelopID"] = hdnCommercialEnvelopID.Value;
        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "window.location.href='../../RFQ/Transaction/RFQSupplierResponse.aspx'", true);
    }
    private void fillSupplierAttachmentDetail(DataSet ds,int envelopeid)
    {
        if (envelopeid == 2)
        {
            if (ds.Tables[0].Rows.Count == 0)
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                //; // add empty row
                this.gvSupplierAttachmentTechnicalResponse.DataSource = ds.Tables[0];
                this.gvSupplierAttachmentTechnicalResponse.DataBind();
                this.gvSupplierAttachmentTechnicalResponse.Rows[0].Visible = false;
                this.gvSupplierAttachmentTechnicalResponse.Rows[0].Controls.Clear();
                this.gvSupplierAttachmentTechnicalResponse.Rows[0].Cells.Clear();
            }
            else
            {
                gvSupplierAttachmentTechnicalResponse.DataSource = ds.Tables[0];
                gvSupplierAttachmentTechnicalResponse.DataBind();
            }
        }
        else
        {
            if (ds.Tables[0].Rows.Count == 0)
            {
                ds.Tables[0].Rows.Add(ds.Tables[0].NewRow());
                //; // add empty row
                this.gvSupplierAttachmentCommercialResponse.DataSource = ds.Tables[0];
                this.gvSupplierAttachmentCommercialResponse.DataBind();
                this.gvSupplierAttachmentCommercialResponse.Rows[0].Visible = false;
                this.gvSupplierAttachmentCommercialResponse.Rows[0].Controls.Clear();
                this.gvSupplierAttachmentCommercialResponse.Rows[0].Cells.Clear();
            }
            else
            {
                gvSupplierAttachmentCommercialResponse.DataSource = ds.Tables[0];
                gvSupplierAttachmentCommercialResponse.DataBind();
            }
        }
       
        this.lblError.Text = "";
    }
    private void fillSupplierResponseGVAttachmentDetail()
    {
        Result rst;
        if (ddlIsTechnicalEnvelope.SelectedValue == "True")
        {
           rst = RFQBO.RFQSupplierResponseAttachmentDetailGetData(long.Parse(hdnRFQID.Value), long.Parse(AppUtility.GetSupplierID), int.Parse(hdnTechnicalEnvelopID.Value));
           if ((bool)rst.IsSuccessful)
           {
               fillSupplierAttachmentDetail(rst.ResultSet, 2);
           }
           else
           {
               this.lblError.Visible = true;
               this.lblError.Text = rst.Message.ToString();
           }
        }
        if(ddlIsCommercialEnvelope.SelectedValue == "True")
        {
             rst = RFQBO.RFQSupplierResponseAttachmentDetailGetData(long.Parse(hdnRFQID.Value), long.Parse(AppUtility.GetSupplierID), int.Parse(hdnCommercialEnvelopID.Value));
             if ((bool)rst.IsSuccessful)
             {  
                     fillSupplierAttachmentDetail(rst.ResultSet,3);
             }
             else
             {
                 this.lblError.Visible = true;
                 this.lblError.Text = rst.Message.ToString();
             }
        } 
    }
    #endregion
     
    #region RFQAward
    protected void gvAward_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        Result rst = RFQBO.GetAwarded(Convert.ToInt32(hdnRFQID.Value));

        DataTable dtProducts = rst.ResultSet.Tables[0];
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            for (int i = 4; i < e.Row.Cells.Count; i++)
            {
                if (e.Row.Cells[i].Text != "&nbsp;")
                {
                    e.Row.Cells[i].Text = string.Format("{0:#,###0}", Convert.ToDecimal(e.Row.Cells[i].Text));
                }
                if (e.Row.Cells[5].Text == e.Row.Cells[i].Text)
                {
                     string color1 = Server.HtmlEncode(System.Configuration.ConfigurationManager.AppSettings["bgcolor"].ToString()).ToString();
                     e.Row.Cells[i].BackColor = System.Drawing.Color.FromName(color1);  
                }

            }
            if (rst.ResultSet.Tables[1].Rows.Count > 0)
            {
                for (int i = 4; i < gvAward.HeaderRow.Cells.Count; i++)
                {
                    string header = gvAward.HeaderRow.Cells[i].Text;
                    foreach (DataRow drow in rst.ResultSet.Tables[1].Rows)
                    {
                        string Supplier_Name = drow["Supplier_Name"].ToString();
                        if (Supplier_Name == header)
                        {
                            string itemid = drow["RFQ_Item_Detail_Id"].ToString();
                            string active = drow["Is_Active"].ToString();
                            if (active == "True")
                            {
                                string lsDataKeyValue = gvAward.DataKeys[e.Row.RowIndex].Values[0].ToString();
                                if (lsDataKeyValue == itemid)
                                {
                                    string color1 = Server.HtmlEncode(System.Configuration.ConfigurationManager.AppSettings["AwardColor"].ToString()).ToString();
                                    e.Row.Cells[i].BackColor = System.Drawing.Color.FromName(color1);

                                }
                            }
                        }
                    }
                }
            }
            if (rst.ResultSet.Tables[1].Rows.Count > 0)
            {
                foreach (DataRow drow in rst.ResultSet.Tables[1].Rows)
                {
                    string itemid = drow["RFQ_Item_Detail_Id"].ToString();
                    string active = drow["Is_Active"].ToString();

                    if (active == "True")
                    {
                        string lsDataKeyValue = gvAward.DataKeys[e.Row.RowIndex].Values[0].ToString();
                        if (lsDataKeyValue == itemid)
                        {
                            CheckBox Cancelcheckbox = (CheckBox)e.Row.FindControl("chkCancel");
                            CheckBox checkbox = (CheckBox)e.Row.FindControl("chk");
                            Cancelcheckbox.Style.Add("display", "block");
                            Cancelcheckbox.Checked = false;
                            checkbox.Checked = true;
                            checkbox.Enabled = false;
                            Cancelawardbtncount = 1;
                        }
                    } 
                }
            }
            if (Cancelawardbtncount == 1)
            {
                btnCancelAward.Visible = true;
            }
            else
            {
                btnCancelAward.Visible = false;
            }
        }
    }
    private void GeneratePDF(DataTable dt, int btnid)
    {
        try
        {
            Byte[] binaryData;
         
            using (var ms = new MemoryStream())
            {
                Document doc = new Document();

                PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                doc.Open();
                string example_html = string.Empty;
                if (btnid == 1)
                {
                    example_html += "<div style='width:auto;height:auto;'>" +
                                           "<table style='width:100%;'>" +
                                            "<tr>" +
                                             "<td style='width:40%;'></td><td style='padding-left:0px;'><u><b>RFQ Award Report</b></u></td>" +
                                              "</tr>" +
                                              "</table>";
                }
                else
                {
                    example_html += "<div style='width:auto;height:auto;'>" +
                                           "<table style='width:100%;'>" +
                                            "<tr>" +
                                             "<td style='width:40%;'></td><td style='padding-left:0px;'><u><b>RFQ Cancel Award Report</b></u></td>" +
                                              "</tr>" +
                                              "</table>";
                }
                example_html += "<div style='padding-top:20px;'>" +

                                               "<table cellspacing='0' style='border:1px solid black; border-collapse: collapse;width:60%;font-size:14px;'>" +
                                                "<tr>" +
                                                
                                                 "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;width:20%;font-size:14px;'>Property :</td>" +
                                                   "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;font-size:14px;'>" + lbproperty.Text + "</td>" +

                                                "</tr>" +
                                                 "<tr>" +

                                                "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;width:20%;font-size:14px;'>RFQ ID :</td>" +

                                                 "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;font-size:14px;'>" + lbrfqid.Text +  "</td>" +
                                                "</tr>" +
                                            "<tr>" +

                                                "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;width:20%;font-size:14px;'>RFQ Title :</td>" +
                                                 "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;font-size:14px;'> " + lbrfqtitle.Text +"</td>" +

                                                "</tr>" +
                                                "<tr>" +

                                                "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;width:20%;font-size:14px;'>Project :</td>" +
                                                 "<td style='text-align:Left;border-bottom:1px solid black;border-right:1px solid black;font-size:14px;'>" + lbproject.Text + "</td>" +

                                                "</tr>" +
                                                "</table>";
                example_html += "</div>";

                                    example_html += "<div style='padding-top:30px;'>" +

                                               "<table cellspacing='0' style='border:1px solid black; border-collapse: collapse;width:100%;font-size:14px;'>" +
                                                "<tr>" +

                                                "<td style='text-align:center;padding: 5px 4px;border-bottom:1px solid black;border-right:1px solid black;width:50%;font-size:14px;'><b>Item Name</b></td>" +

                                                "<td style='text-align:center;padding: 5px 4px;border-bottom:1px solid black;border-right:1px solid black;font-size:14px;'><b>Quantity</b></td>" +
                                                "</tr>";
                                                  for (int i = 0; i < dt.Rows.Count; i++)
                                                      {
                                                          example_html += "<tr>" +

                                      "<td style='white-space:nowrap;padding: 5px 4px;text-align:left;border-bottom:1px;border-right:1px solid black;height:20px;'>" + dt.Rows[i][0].ToString() + "</td> " +

                                      "<td style='white-space:nowrap;padding: 5px 4px;text-align:Right;border-bottom:1px;border-right:1px solid black;height:20px;'>" + dt.Rows[i][1].ToString() + "</td> " +
                                  "</tr> ";

                                             }


                                                  example_html += "</table>";
                                             example_html += "</div>" + 
                                             "</div>";
                StringReader srHtml = new StringReader(example_html);
                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, srHtml);
                doc.Close();
              //  binaryData = ms.ToArray();
                byte[] bytes = ms.ToArray();
                string SaveLocation = Server.MapPath("~/RFQ/Reports/PDFAWARD");

                if (btnid == 1)
                {
                    string fileName = "RFQ Award" + lbrfqid.Text + ".pdf";
                    string testFile = Path.Combine(SaveLocation, fileName);
                    File.WriteAllBytes(testFile, bytes);
                }
                else
                {
                    string fileName = "RFQ Cancel Award" + lbrfqid.Text + ".pdf";
                    string testFile = Path.Combine(SaveLocation, fileName);
                    File.WriteAllBytes(testFile, bytes);
                }
            }  
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }

    }
    protected void btnAward_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlAwardSuppliername.SelectedIndex == 0)
            {
                lblError.Text = "Please select a Supplier to award.";
            }
            else
            {
                int count = 0;
                DataTable dt = new DataTable();
                dt.Columns.Add("Item_Name");
                dt.Columns.Add("Quantity");
                foreach (GridViewRow row in gvAward.Rows)
                {
                    DataRow dr = dt.NewRow();
                    CheckBox ch = (CheckBox)row.FindControl("chk");
                    if (ch.Checked && ch.Enabled == true)
                    {
                        count = 1;
                        dr["Item_Name"] = row.Cells[3].Text.ToString();
                        dr["Quantity"] = row.Cells[4].Text.ToString();
                        dt.Rows.Add(dr);
                    }
                }
                if (count == 0)
                {
                    lblError.Text = "Please select item to award.";
                    return;
                }
                foreach (GridViewRow row in gvAward.Rows)
                {
                    if ((row.FindControl("chk") as CheckBox).Checked && (row.FindControl("chk") as CheckBox).Enabled)
                    {
                        string itemid = gvAward.DataKeys[row.RowIndex].Values[0].ToString();
                        Result rst = this.RFQBO.InsertRecordAwardMaster(Convert.ToInt32(hdnRFQID.Value), Convert.ToInt32(ddlAwardSuppliername.SelectedValue), Convert.ToInt32(AppUtility.GetEmployeeID), itemid, Convert.ToBoolean("true"));
                    }
                }
                Result rst3 = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 9);
                if ((bool)rst3.IsSuccessful == true)
                {
                    int EnvelopID = 3;
                    long RFQID = Convert.ToInt32(hdnRFQID.Value);

                    Session["RFQID"] = RFQID;
                    Session["Supplier_ID"] = ddlAwardSuppliername.SelectedValue.ToString();
                    Session["EnvelopID"] = EnvelopID;
                    string suppliername = ddlAwardSuppliername.SelectedItem.Text;
                    rst3 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 1024, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 12);               
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('The selected items of RFQ have been successfully awarded to " + suppliername + ".');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                    TabContainerMyRFQ.ActiveTabIndex = 6;
                    GeneratePDF(dt, 1);
                    SendMailToAwardSupplier(lbrfqid.Text, Convert.ToInt32(hdnRFQID.Value), Convert.ToInt32(Session["Supplier_ID"]), FormID, 1024);
                }
            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        /* Verifies that the control is rendered */
    }

    protected void btnCancelAward_Click(object sender, EventArgs e)
    {
        try
        {
             int count = 0;
            foreach (GridViewRow row in gvAward.Rows)
            {
                CheckBox ch = (CheckBox)row.FindControl("chkCancel");
                if (ch.Checked && ch.Enabled == true)
                {
                    count = 1; 
                }
            }
            if (count == 0)
            {
                lblError.Text = "Please select awarded item to cancel award.";
                return;
            }
            Result rst5 = RFQBO.GetAwarded(Convert.ToInt32(hdnRFQID.Value));
            foreach (GridViewRow row in gvAward.Rows)
            {
                if ((row.FindControl("chkCancel") as CheckBox).Checked)
                {
                    string itemid = gvAward.DataKeys[row.RowIndex].Values[0].ToString();
                    Result rst = this.RFQBO.UpdateAwardentry(Convert.ToInt32(hdnRFQID.Value),false, itemid, Convert.ToInt32(AppUtility.GetEmployeeID));
                    if ((bool)rst.IsSuccessful == true)
                    {
                        DataTable dt = rst5.ResultSet.Tables[1].AsEnumerable()
                                        .Where(r => r.Field<string>("RFQ_Item_Detail_Id") == itemid)
                                        .CopyToDataTable();
                        CheckBox checkboxAward = (CheckBox)row.FindControl("chk");
                        CheckBox checkboxAwardCancel = (CheckBox)row.FindControl("chkCancel");
                        checkboxAward.Checked = false;
                        checkboxAward.Enabled = true;
                        checkboxAwardCancel.Checked = false;
                        DataTable dt1 = new DataTable();
                        dt1.Columns.Add("Item_Name");
                        dt1.Columns.Add("Quantity");
                        DataRow dr = dt1.NewRow();
                        dr["Item_Name"] = row.Cells[3].Text.ToString();
                        dr["Quantity"] = row.Cells[4].Text.ToString();
                        dt1.Rows.Add(dr);
                        GeneratePDF(dt1,2);
                        SendMailToAwardSupplier(lbrfqid.Text, Convert.ToInt32(hdnRFQID.Value), Convert.ToInt32(dt.Rows[0][2].ToString()), FormID, 2025);
                    }
                }
            }
            int StatusEntryCount = 0;
            foreach (GridViewRow row2 in gvAward.Rows)
            {
                CheckBox checkboxAwardCancel = (CheckBox)row2.FindControl("chkCancel");
                if (checkboxAwardCancel.Checked)
                {
                    StatusEntryCount = 1;
                }
            }
            if (StatusEntryCount == 0)
            {
                Result rst4 = RFQBO.RFQStatusDetailInsertRecord(long.Parse(hdnRFQID.Value), 6);
            }
            rst5 = this.RFQBO.InsertRecordActivityMaster(User.Identity.Name.Trim(), Convert.ToInt32(hdnRFQID.Value), FormID, 2025, Convert.ToInt32(AppUtility.GetEmployeeID), this.txtComments.Text.Trim(), 28);
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Award of the selected items have been cancelled.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
            TabContainerMyRFQ.ActiveTabIndex = 7;
        }
       catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }

    #endregion


    #region RFQClone
    protected void btnRFQTemplateClone_Click(object sender, EventArgs e)
    {
        Result rst1 = RFQBO.GetSearchRFQClone(txtPRItemSearch.Text);
        gvRFQClone.DataSource = rst1.ResultSet.Tables[0];
        gvRFQClone.DataBind();
        mpClone.Show();
    }
    protected void btnPrCloneSearch_Click(object sender, EventArgs e)
    {
        if (txtPRItemSearch.Text != "")
        {
            Result rst1 = RFQBO.GetSearchRFQClone(txtPRItemSearch.Text);
            gvRFQClone.DataSource = rst1.ResultSet.Tables[1];
            gvRFQClone.DataBind();
            mpClone.Show();
        }
        else
        {
            Result rst1 = RFQBO.GetSearchRFQClone(txtPRItemSearch.Text);
            gvRFQClone.DataSource = rst1.ResultSet.Tables[0];
            gvRFQClone.DataBind();
            mpClone.Show();
        }
    }

    protected void rbdRFQIds_CheckedChanged1(object sender, EventArgs e)
    {
        RadioButton selectButton = ((RadioButton)(sender));
        GridViewRow row = ((GridViewRow)(selectButton.Parent.Parent));
        int a = row.RowIndex;
        foreach (GridViewRow rw in gvRFQClone.Rows)
        {
            if (selectButton.Checked)
            {
                if ((rw.RowIndex != a))
                {
                    RadioButton rd = ((RadioButton)(rw.FindControl("rbdRFQIds")));
                    rd.Checked = false;
                }
            }
        }
        mpClone.Show();
    }
    protected void btnClone_Click(object sender, EventArgs e)
    {
        try
        {
            if (((txthdnRFQID.Text == "") || (txthdnRFQID.Text == null)))
            {
                lblErrorClone.Text = "Select any RFQ to Clone.";
                mpClone.Show();
            }
            else
            {
                Result rst = RFQBO.RFQCloneInsert(long.Parse(txthdnRFQID.Text), long.Parse(hdnRFQID.Value));
                if ((bool)rst.IsSuccessful)
                {
                    mpClone.Hide();
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "click1", "alert('Clone Successfully Done.');window.location.href='../../RFQ/Transaction/RFQ.aspx'", true);
                }
                else
                {
                    mpClone.Hide();
                    this.lblError.Visible = true;
                    this.lblError.Text = rst.Message.ToString();
                    return;
                }

            }
        }
        catch (Exception ex)
        {
            lblError.Text = ex.ToString();
        }
    }
    #endregion
    //#region #openingCommittee
    //private void OpeningCommitteePopulateBusniessObjects(long EmployeeID, long DepartmentID, int EnvelopID)
    //{
    //    RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
    //    RFQBO.OpeningCommitteeEmployee_ID = EmployeeID; // long.Parse(hdnCommiteeQualificationEmployeeID.Value);
    //    RFQBO.DepartmentID = DepartmentID; // long.Parse(hdnCommiteeQualificationDepID.Value);
    //    RFQBO.Envelop_ID = EnvelopID;
    //    RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
    //    RFQBO.Created_By_Date = DateTime.Now;
    //}
    //private Result fillOpeningCommitteeDetail(long RFQID, int EnvelopID)
    //{
    //    return RFQBO.RFQOpeningCommitteeDetailGetData(RFQID, EnvelopID);
    //}

    //#region OpeningCommitteeQualification
    //protected void btnCommiteeQualificationEmployeeSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            OpeningCommitteePopulateBusniessObjects(long.Parse(hdnCommiteeQualificationEmployeeID.Value), long.Parse(hdnCommiteeQualificationDepID.Value), 1);
    //            rst = RFQBO.OpeningCommitteeInsertRecord();
    //            fillgvEvaluationSetupOpeningCommiteeQualification();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //private void fillgvEvaluationSetupOpeningCommiteeQualification()
    //{
    //    Result rst = new Result();
    //    rst = fillOpeningCommitteeDetail(long.Parse(hdnRFQID.Value), 1);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationSetupOpeningCommiteeQualification.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationSetupOpeningCommiteeQualification.DataBind();
    //        }
    //    }

    //}
    //protected void btnCommiteeQualificationEmployeeEdit_Click(object sender, EventArgs e)
    //{

    //}
    //protected void gvEvaluationSetupOpeningCommiteeQualification_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.OpeningCommitteeDeleteRecord(id);
    //        fillgvEvaluationSetupOpeningCommiteeQualification();
    //    }
    //}
    //#endregion

    //#region OpeningCommitteeTechnical
    //protected void btnCommiteeTechnicalEmployeeSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            OpeningCommitteePopulateBusniessObjects(long.Parse(hdnCommiteeTechnicalEmployeeID.Value), long.Parse(hdnCommiteeTechnicalDepID.Value), 2);
    //            rst = RFQBO.OpeningCommitteeInsertRecord();
    //            fillgvEvaluationSetupOpeningCommiteeTechnical();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //private void fillgvEvaluationSetupOpeningCommiteeTechnical()
    //{
    //    Result rst = new Result();
    //    rst = fillOpeningCommitteeDetail(long.Parse(hdnRFQID.Value), 2);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationSetupOpeningCommiteeTechnical.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationSetupOpeningCommiteeTechnical.DataBind();
    //        }
    //    }

    //}
    //protected void btnCommiteeTechnicalEmployeeEdit_Click(object sender, EventArgs e)
    //{

    //}
    //protected void gvEvaluationSetupOpeningCommiteeTechnical_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.OpeningCommitteeDeleteRecord(id);
    //        fillgvEvaluationSetupOpeningCommiteeTechnical();
    //    }
    //}
    //#endregion

    //#region OpeningCommitteeQualification
    //protected void btnCommiteeCommercialEmployeeEdit_Click(object sender, EventArgs e)
    //{

    //}
    //private void fillgvEvaluationSetupOpeningCommiteeCommercial()
    //{
    //    Result rst = new Result();
    //    rst = fillOpeningCommitteeDetail(long.Parse(hdnRFQID.Value), 3);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationSetupOpeningCommiteeCommercial.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationSetupOpeningCommiteeCommercial.DataBind();
    //        }
    //    }

    //}
    //protected void btnCommiteeCommercialEmployeeSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            OpeningCommitteePopulateBusniessObjects(long.Parse(hdnCommiteeCommercialEmployeeID.Value), long.Parse(hdnCommiteeCommercialDepID.Value), 3);
    //            rst = RFQBO.OpeningCommitteeInsertRecord();
    //            fillgvEvaluationSetupOpeningCommiteeCommercial();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //protected void gvEvaluationSetupOpeningCommiteeCommercial_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.OpeningCommitteeDeleteRecord(id);
    //        fillgvEvaluationSetupOpeningCommiteeCommercial();
    //    }
    //}
    //#endregion
    //#endregion

    //#region EvalutionGroup
    //private void EvaluationGroupPopulateBusniessObjects(long EmployeeID, long DepartmentID, int EnvelopID, bool Edit_Comment, bool Edit_Score, bool Freeze_Evalution, bool Status)
    //{
    //    RFQBO.RFQ_ID = long.Parse(hdnRFQID.Value);
    //    RFQBO.EvaluationGroupEmployee_ID = EmployeeID; // long.Parse(hdnCommiteeQualificationEmployeeID.Value);
    //    RFQBO.DepartmentID = DepartmentID; // long.Parse(hdnCommiteeQualificationDepID.Value);
    //    RFQBO.Envelop_ID = EnvelopID;
    //    RFQBO.Edit_Comment = Edit_Comment;
    //    RFQBO.Edit_Score = Edit_Score;
    //    RFQBO.Freeze_Evalution = Freeze_Evalution;
    //    RFQBO.Status = Status;
    //    RFQBO.Created_By_ID = long.Parse(AppUtility.GetEmployeeID);
    //    RFQBO.Created_By_Date = DateTime.Now;
    //}
    //private Result fillEvaluationGroupDetail(long RFQID, int EnvelopID)
    //{
    //    return RFQBO.RFQEvaluationGroupDetailGetData(RFQID, EnvelopID);
    //}

    //#region SetupEvaluationGroupQualification
    //protected void btnEvaluationGroupQualificationSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            EvaluationGroupPopulateBusniessObjects(long.Parse(hdnEvaluationGroupQualificationEmployeeID.Value), long.Parse(hdnEvaluationGroupQualificationEmployeeDep.Value), 1, Convert.ToBoolean(ddlEvaluationGroupTechnicalEditcomments.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupTechnicalEditScore.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupQualificationFreezeEvaluation.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupQualificationStatus.SelectedValue));
    //            rst = RFQBO.EvaluationGroupInsertRecord();
    //            fillgvEvaluationSetupEvaluationGroupQualification();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //private void fillgvEvaluationSetupEvaluationGroupQualification()
    //{
    //    Result rst = new Result();
    //    rst = fillEvaluationGroupDetail(long.Parse(hdnRFQID.Value), 1);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationGroupQualification.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationGroupQualification.DataBind();
    //        }
    //    }

    //}
    //protected void btnEvaluationGroupQualificationEdit_Click(object sender, EventArgs e)
    //{

    //}
    //#endregion

    //#region SetupEvaluationGroupTechnical
    //protected void btnEvaluationGroupTechnicalSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            EvaluationGroupPopulateBusniessObjects(long.Parse(hdnEvaluationGroupTechnicalEmployeeID.Value), long.Parse(hdnEvaluationGroupTechnicalEmployeeDep.Value), 2, Convert.ToBoolean(ddlEvaluationGroupTechnicalEditcomments.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupTechnicalEditScore.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupTechnicalFreezeEvaluation.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupTechnicalStatus.SelectedValue));
    //            rst = RFQBO.EvaluationGroupInsertRecord();
    //            fillgvEvaluationSetupEvaluationGroupTechnical();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //private void fillgvEvaluationSetupEvaluationGroupTechnical()
    //{
    //    Result rst = new Result();
    //    rst = fillEvaluationGroupDetail(long.Parse(hdnRFQID.Value), 2);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationGroupTechnical.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationGroupTechnical.DataBind();
    //        }
    //    }

    //}

    //protected void btnEvaluationGroupTechnicalEdit_Click(object sender, EventArgs e)
    //{

    //}
    //#endregion

    //#region SetupEvaluationGroupCommerical
    //protected void btnEvaluationGroupComercialSave_Click(object sender, EventArgs e)
    //{
    //    lblError.Text = "";
    //    Result rst = new Result();
    //    try
    //    {
    //        if (Page.IsValid == true)
    //        {
    //            EvaluationGroupPopulateBusniessObjects(long.Parse(hdnEvaluationGroupCommercialEmployeeID.Value), long.Parse(hdnEvaluationGroupCommercialEmployeeDep.Value), 3, Convert.ToBoolean(ddlEvaluationGroupCommercialEditcomments.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupCommercialEditScore.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupCommercialFreezeEvaluation.SelectedValue), Convert.ToBoolean(ddlEvaluationGroupCommercialStatus.SelectedValue));
    //            rst = RFQBO.EvaluationGroupInsertRecord();
    //            fillgvEvaluationSetupEvaluationGroupCommerical();
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        lblError.Text = ex.ToString();
    //    }
    //}
    //private void fillgvEvaluationSetupEvaluationGroupCommerical()
    //{
    //    Result rst = new Result();
    //    rst = fillEvaluationGroupDetail(long.Parse(hdnRFQID.Value), 3);
    //    if ((bool)rst.IsSuccessful)
    //    {
    //        if (rst.ResultSet.Tables.Count > 0)
    //        {
    //            gvEvaluationGroupCommercial.DataSource = rst.ResultSet.Tables[0];
    //            gvEvaluationGroupCommercial.DataBind();
    //        }
    //    }

    //}
    //protected void btnEvaluationGroupComercialEdit_Click(object sender, EventArgs e)
    //{

    //}
    //#endregion

    //protected void gvEvaluationGroupCommercial_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.EvaluationGroupDeleteRecord(id);
    //        fillgvEvaluationSetupEvaluationGroupQualification();
    //    }
    //}
    //protected void gvEvaluationGroupTechnical_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.EvaluationGroupDeleteRecord(id);
    //        fillgvEvaluationSetupEvaluationGroupTechnical();
    //    }
    //}
    //protected void gvEvaluationGroupQualification_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    Result rst = new Result();
    //    if (e.CommandName == "DeleteRow")
    //    {
    //        var id = Int32.Parse(e.CommandArgument.ToString());
    //        rst = RFQBO.EvaluationGroupDeleteRecord(id);
    //        fillgvEvaluationSetupOpeningCommiteeCommercial();
    //    }
    //}
    //#endregion




    //protected void repSection_DataBinding(object sender, EventArgs e)
    //{
    //    ddlUnitsOfMeasurement.DataSource = Session["UnitsOfMeasurement"];
    //    ddlUnitsOfMeasurement.DataValueField = "Measurment_Type_ID";
    //    ddlUnitsOfMeasurement.DataTextField = "Measurment_Type_Name";
         
    //    ddlUnitsOfMeasurement.DataBind();
    //}  
}