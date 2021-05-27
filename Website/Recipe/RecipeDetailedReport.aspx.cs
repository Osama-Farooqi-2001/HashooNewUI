using CrystalDecisions.CrystalReports.Engine;
using Modules.Common;
using SecurityCS.BAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Inventory.InventoryBOL;
public partial class Recipe_RecipeDetailedReport : System.Web.UI.Page
{
    ReportDocument rptDocument = new ReportDocument();
    protected void Page_Init(object sender, System.EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            FormsAuthentication.RedirectToLoginPage();
            Response.End();
        }
        ConfigureCrystalReports();
    }

    private void ConfigureCrystalReports()
    {
        Result rst;
      
        var Logo1 = "";
       
        try
        {
            string reportPath;

            reportPath = Server.MapPath("rptRecipeDetailReport.rpt");
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);

            string RecID;
            RecID = Convert.ToString(Request.QueryString["RECTransID"]);

            RecipeCostingBO RecipeID = new RecipeCostingBO();
            Procurement.ProcurementBOL.PurchaseOrderReportBusinessObject objCompany = new Procurement.ProcurementBOL.PurchaseOrderReportBusinessObject();
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName);

            System.Data.DataTable dtFooter;
            if ((bool)rst.IsSuccessful)
            {
                dtFooter = rst.ResultSet.Tables[0];
                if (dtFooter.Rows.Count > 0)
                {
                    Logo1 = Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "" ? dtFooter.Rows[0]["Logo1"].ToString() : Convert.ToString(dtFooter.Rows[0].IsNull("Logo1"));
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Company Name in profile is mismatched!";
                    return;
                }
            }

            rst = RecipeID.GetRecipeReportDetail(RecID);
           
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Error: The selected Recipe is invalid or cancelled!";
                    return;
                }
                else
                { 
                    this.lblerror.Text = "";
                }
                rst.ResultSet.Tables[0].TableName = "SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_DETAIL_REPORT";
                rst.ResultSet.Tables[1].TableName = "SP_GET_RECIPE_LIST_DETAIL_REPORT";
                //rst = RecipeID.GetDetail(RecID);
                //rst1.ResultSet.Tables[0].TableName = "";
                //Inventory.InventoryBOL.RecipeReport.BuyeLogoDataTable dt = new Inventory.InventoryBOL.RecipeReport.BuyeLogoDataTable();

                //RecipeReport.BuyeLogoRow row = (RecipeReport.BuyeLogoRow)dt.NewRow();

                //byte[] logoimage = null;
                
                //if (LogoExists(Logo1, logoimage))
                //{
                //    row["LOGO1"] = logoimage;
                //}
                //else
                //{ 
                //    row.SetLogo1Null();
                //}

                //dt.Rows.Add(row);
                //dt.AcceptChanges();
                //rst.ResultSet.Tables.Add(dt);
                //rst.ResultSet.Tables[3].TableName = "BuyeLogo";
                //rst.ResultSet.AcceptChanges();

                rptDocument.SetDataSource(rst.ResultSet);
                this.CRVRecipeDetailReport.ReportSource = rptDocument;

                CRVRecipeDetailReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

                this.lblerror.Text = "";
            }
            else
            {
               // this.lblerror.Text = rst.Message;
                this.lblerror.Visible = true;
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
        }
    }
}