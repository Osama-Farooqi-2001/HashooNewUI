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
using InventoryData.BLL;
public partial class GatePass_GatePassReport : System.Web.UI.Page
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

            reportPath = Server.MapPath("rptGatePass.rpt");
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);

            string Gatepass_ID;
            Gatepass_ID = Convert.ToString(Request.QueryString["Gatepass_ID"]);


            GatePassBO GatePassID = new GatePassBO();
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

            rst = GatePassID.GetGatePassReport(Convert.ToInt16(Gatepass_ID));
           
            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Error: The selected Gate Pass is invalid or cancelled.";
                    return;
                }
                else
                    this.lblerror.Text = "";

                rst.ResultSet.Tables[0].TableName = "SP_GET_GATEPASS_MASTER_REPORT";
                rst.ResultSet.Tables[1].TableName = "SP_GET_GATEPASS_LIST_DETAIL";
                rst.ResultSet.Tables[2].TableName = "SP_GET_GATEPASS_SOURCE_DETAIL";

                if (rst.ResultSet.Tables[2].Rows.Count == 0 || string.IsNullOrEmpty(rst.ResultSet.Tables[2].Rows[0][0].ToString()))
                {
                    rptDocument.ReportDefinition.Sections["Section3"].SectionFormat.EnableSuppress = true;
                }
                if (rst.ResultSet.Tables[1].Rows.Count==0 || string.IsNullOrEmpty(rst.ResultSet.Tables[1].Rows[0][0].ToString()))
                {
                    rptDocument.ReportDefinition.Sections["DetailSection1"].SectionFormat.EnableSuppress = true;
                }

                //rst = RecipeID.GetDetail(RecID);
                //rst1.ResultSet.Tables[0].TableName = "";
                Procurement.ProcurementBOL.dsPOReport.BuyeLogoDataTable dt = new Procurement.ProcurementBOL.dsPOReport.BuyeLogoDataTable();
               // dsPOReport.BuyeLogoRow row = dt.NewRow;
                //RecipeReport.BuyeLogoRow row = dt.NewRow;
                //byte[] logoimage = null;                             
                //if (LogoExists[Logo1, logoimage])
                //    row("LOGO1") = logoimage;
                //else
                //    row.SetLOGO1Null();

                //dt.Rows.Add(row);
                //dt.AcceptChanges();
                //rst.ResultSet.Tables.Add(dt);
                //rst.ResultSet.Tables[6].TableName = "BuyeLogo";
                //rst.ResultSet.AcceptChanges();

                rptDocument.SetDataSource(rst.ResultSet);
                this.CRVReportGatePass.ReportSource = rptDocument;

                CRVReportGatePass.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;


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