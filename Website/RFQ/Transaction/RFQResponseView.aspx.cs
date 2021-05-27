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
    int FormID = 368;
    private RFQBO RFQBO;
    private SystemActivityBusinessObject saBO;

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
    private void fillSupplierResponseSectionDetail(int EnvelopID)
    {
        Result rst = RFQBO.RFQSectionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID);
        switch (EnvelopID)
        {
            //case 1:
            //    repSupplierQualificationResponse.DataSource = rst.ResultSet.Tables[0];
            //    repSupplierQualificationResponse.DataBind();
            //    //fillgvSupplierResponseQuestionDetail(EnvelopID);
            //    break;

            case 2:
                repSupplierTechanicalResponse.DataSource = rst.ResultSet.Tables[0];
                repSupplierTechanicalResponse.DataBind();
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
        //if (EnvelopID == 1)
        //{
        //    r = repSupplierQualificationResponse;
        //    gv = "gvSupplierQualificationResponse";

        //}
        if (EnvelopID == 2)
        {
            r = repSupplierTechanicalResponse;
            gv = "gvSupplierTechanicalResponse";
        }
        //else 
        if (EnvelopID == 3)
        {
            r = repSupplierCommercialResponse;
            gv = "gvSupplierCommercialResponse";
            gv1 = "gvSupplierCommercialItemResponse";
        }



        foreach (RepeaterItem item in r.Items)
        {
            GridView gvSupplierTechanicalResponse = item.FindControl(gv) as GridView;
            HiddenField hdnIsPriceSection = item.FindControl("hdnIsPriceSection") as HiddenField;
            HiddenField hdnSectionDetailID = item.FindControl("hdnSectionDetailID") as HiddenField;
            if (EnvelopID == 3 && hdnIsPriceSection.Value == "True")
            {
               
                gvSupplierTechanicalResponse.Visible = false;
                divTechanicalResponse.Visible = false;
                GridView gvSupplierQualificationItemResponse = item.FindControl(gv1) as GridView;
                gvSupplierQualificationItemResponse.Visible = true;
                Result rst = RFQBO.RFQSupplierResponseQuestionItemDetailGetData(long.Parse(hdnRFQID.Value), 3, long.Parse(hdnSectionDetailID.Value), long.Parse(hdnSupplierID.Value));
                gvSupplierQualificationItemResponse.DataSource = rst.ResultSet.Tables[0];
                gvSupplierQualificationItemResponse.DataBind();
            }
            else
            {
                if (EnvelopID == 2)
                {
                    divCommercialResponse.Visible = false;
                    Result rst = RFQBO.RFQSupplierResponseQuestionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID, long.Parse(hdnSectionDetailID.Value), long.Parse(hdnSupplierID.Value));
                    if ((bool)rst.IsSuccessful)
                    {
                        gvSupplierTechanicalResponse.Visible = true;
                        gvSupplierTechanicalResponse.DataSource = rst.ResultSet.Tables[0];
                        gvSupplierTechanicalResponse.DataBind();
                        this.lblError.Text = "";
                    }
                    else
                    {
                        this.lblError.Visible = true;
                        this.lblError.Text = rst.Message.ToString();
                    }
                
                }
                else
                {
                  
                    Result rst = RFQBO.RFQSupplierResponseQuestionDetailGetData(long.Parse(hdnRFQID.Value), EnvelopID, long.Parse(hdnSectionDetailID.Value), long.Parse(hdnSupplierID.Value));
                    if ((bool)rst.IsSuccessful)
                    {
                        gvSupplierTechanicalResponse.Visible = true;
                        gvSupplierTechanicalResponse.DataSource = rst.ResultSet.Tables[0];
                        gvSupplierTechanicalResponse.DataBind();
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
                    }
                }

                if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanView") == true)
                {
                    if (UtilityMethods.IsRightAllowed(UserRights, FormID, "CanEdit") == true)
                    {
                        if (Session["RFQID"] != null && Session["RFQID"] != null)
                        {
                            this.likBackButton.PostBackUrl = "RFQ.aspx";
                            Session["ViewResponseBack"] = "1";
                            this.hdnRFQID.Value = Session["RFQID"].ToString();
                            this.hdnSupplierID.Value = Session["Supplier_ID"].ToString();
                            this.hdnEnvelopID.Value = Session["EnvelopID"].ToString();
                            lbproject.Text = Session["project1"].ToString();
                            lbrfqtitle.Text = Session["rfqtitle1"].ToString();
                            lbrfqid.Text = Session["rfqid1"].ToString();
                            lbproperty.Text = Session["property1"].ToString();
                            lblStatus.Text = Session["Status1"].ToString();
                             lblsuppliername.Text=    Session["Suppliername"].ToString();

                            fillSupplierResponseSectionDetail(int.Parse(hdnEnvelopID.Value.ToString()));
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "alert", "alert('You are not allowed to access the page!');window.location='../../Dashboard.aspx';", true);
                }
            }
        }
    }
    #endregion

   
 
}