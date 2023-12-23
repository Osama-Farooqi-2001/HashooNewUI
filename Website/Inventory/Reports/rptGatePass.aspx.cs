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
using System.IO;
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

            Procurement_Lib.BAL.BPO_BAL objCompany = new Procurement_Lib.BAL.BPO_BAL();
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName);
            System.Data.DataTable dtFooter;
            if ((bool)rst.IsSuccessful)
            {
                dtFooter = rst.ResultSet.Tables[0];
                if ((dtFooter.Rows.Count > 0))
                {
                    Logo1 = Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "" || Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "False" ? dtFooter.Rows[0]["Logo1"].ToString() : Convert.ToString(dtFooter.Rows[0].IsNull("Logo1"));
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Company Name in profile is mismatched.";
                    return;
                }
            }

            GatePassBO GatePassID = new GatePassBO();
            //Procurement.ProcurementBOL.PurchaseOrderReportBusinessObject objCompany = new Procurement.ProcurementBOL.PurchaseOrderReportBusinessObject();
            //rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName);

            //System.Data.DataTable dtFooter;
            //if ((bool)rst.IsSuccessful)
            //{
            //    dtFooter = rst.ResultSet.Tables[0];
            //    if (dtFooter.Rows.Count > 0)
            //    {
            //        Logo1 = Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "" ? dtFooter.Rows[0]["Logo1"].ToString() : Convert.ToString(dtFooter.Rows[0].IsNull("Logo1"));
            //        this.lblerror.Text = "";
            //    }
            //    else
            //    {
            //        this.lblerror.Visible = true;
            //        this.lblerror.Text = "Company Name in profile is mismatched!";
            //        return;
            //    }
            //}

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

                Inventory.InventoryBOL.GatePass.BuyeLogoDataTable dt = new Inventory.InventoryBOL.GatePass.BuyeLogoDataTable();
                GatePass.BuyeLogoRow row;
                row = dt.NewBuyeLogoRow();

                byte[] logoimage = null;
                if (LogoExists(Logo1.ToString(), ref logoimage))
                {
                    row["LOGO1"] = logoimage;
                }
                else
                {
                    row.SetLogo1Null();
                }

                dt.Rows.Add(row);
                dt.AcceptChanges();
                rst.ResultSet.Tables.Add(dt);
                rst.ResultSet.Tables[3].TableName = "BuyeLogo";
                rst.ResultSet.AcceptChanges();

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

    protected void Page_Unload(object sender, EventArgs e)
    {
        if (rptDocument != null)
        {
            rptDocument.Close();
            rptDocument.Dispose();
        }
    }

    bool LogoExists(string Logofile, ref byte[] LogoImage)
    {
        if ((Logofile == String.Empty))
        {
            return false;
        }
        else if (File.Exists(Server.MapPath(string.Concat("~/", Logofile))))
        {
            FileStream fs = new FileStream(Server.MapPath(string.Concat("~/", Logofile)), FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            LogoImage = br.ReadBytes((int)br.BaseStream.Length);
            br = null;
            fs.Close();
            fs = null;
        }
        else
        {
            return false;
        }

        return true;
    }
}