using CrystalDecisions.CrystalReports.Engine;
using Modules.Common;
using Procurement.ProcurementBOL;
using Procurement_Lib.BAL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Procurement_Reports_MasterCataloguePrint : System.Web.UI.Page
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
        string Logo2 = "";
        object FooterText = "";
        object Logo1 = "";
        try
        {
            string reportPath;
            reportPath = Server.MapPath("MCPrint.rpt");
            //reportPath = "D:\\Zuhair\\Hashoo_ERP_Uat2021-08-25\\Hashoo_ERP_Uat\\Website\\Procurement\\Reports\\MasterCataloguePrint.rpt";
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);
            string BPOID;
            BPOID = Request.QueryString["BPOID"];
            BPO_BAL POBO = new BPO_BAL();
            Procurement_Lib.BAL.BPO_BAL objCompany = new Procurement_Lib.BAL.BPO_BAL();
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName);
            System.Data.DataTable dtFooter;
            if ((bool)rst.IsSuccessful)
            {
                dtFooter = rst.ResultSet.Tables[0];
                if ((dtFooter.Rows.Count > 0))
                {
                    Logo1 = Convert.ToString(dtFooter.Rows[0].IsNull("Logo1")) == "" ? dtFooter.Rows[0]["Logo1"].ToString() : Convert.ToString(dtFooter.Rows[0].IsNull("Logo1"));
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Company Name in profile is mismatched.";
                    return;
                }
            }

            rst = POBO.GetBPOPrintReport(BPOID);
            if ((bool)rst.IsSuccessful)
            {
                if ((rst.ResultSet.Tables[0].Rows.Count == 0))
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Error: The selected Master Catalogue is invalid or cancelled.";
                    return;
                }
                else
                {
                    this.lblerror.Text = "";
                }

                rst.ResultSet.Tables[0].TableName = "SP_BPO_PRINTABLE_MASTER_GET_REPORT";
                rst.ResultSet.Tables[1].TableName = "SP_BPO_PRINTABLE_ITEM_DETAIL_GET_REPORT";
                rst.ResultSet.Tables[2].TableName = "SP_BPO_PRINTABLE_SPECIAL_TERMS_GET_REPORT";
       
                //Procurement.ProcurementBOL.MasterCatalogueDataSet.BuyeLogoDataTable dt = new Procurement.ProcurementBOL.MasterCatalogueDataSet.BuyeLogoDataTable();
                //MasterCatalogueDataSet.BuyeLogoRow row;
                //row = dt.NewBuyeLogoRow();

                //byte[] logoimage = null;
                //if (LogoExists(Logo1.ToString(), ref logoimage))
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
                //rst.ResultSet.Tables[6].TableName = "BuyeLogo";
                //rst.ResultSet.AcceptChanges();
                rptDocument.SetDataSource(rst.ResultSet);
                this.MasterCatalogueReport.ReportSource = rptDocument;
                MasterCatalogueReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;
                this.lblerror.Text = "";
            }
            else
            {
                this.lblerror.Text = rst.Message.ToString();
                this.lblerror.Visible = true;
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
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

    protected void Page_Unload(object sender, System.EventArgs e)
    {
        this.rptDocument.Close();
        this.rptDocument.Dispose();
    }
}