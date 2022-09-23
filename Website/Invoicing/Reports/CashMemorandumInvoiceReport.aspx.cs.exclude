using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Modules.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using SecurityCS.BAL;
using System.Data;
using Inventory.InventoryBOL;
using SecurityCS.ApplicationDAL;
public partial class CashMemorandumInvoiceReport : System.Web.UI.Page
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
        try
        {
            Result rst;
            string Logo1 = string.Empty;
            string reportPath = Server.MapPath("CashMemorandumInvoiceReport.rpt");
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);

            string strSalesTaxInvoiceId;

            strSalesTaxInvoiceId = Request.QueryString["CashMemoInvoiceID"];


            CashMemorandumInvoiceBO CMIBO = new CashMemorandumInvoiceBO();
            Invoicing.InvoicingBOL.SalesTaxInvoiceBusinessObject objCompany = new Invoicing.InvoicingBOL.SalesTaxInvoiceBusinessObject();
            rst = objCompany.SupplierProfile(GetSupplierID(Request.QueryString["CashMemoInvoiceID"]));

            System.Data.DataTable dtFooter;
            if ((bool)rst.IsSuccessful)
            {
                dtFooter = rst.ResultSet.Tables[0];
                if (dtFooter.Rows.Count > 0)
                {
                    Logo1 = dtFooter.Rows[0].IsNull("Logo1") ? string.Empty : dtFooter.Rows[0]["Logo1"].ToString();
                    this.lblerror.Text = "";
                }
                else
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "Company Name in profile is mismatched!";
                    return;
                }
            }
            rst = CMIBO.GetCMIReport(Convert.ToInt64(Request.QueryString["CashMemoInvoiceID"]));

            if ((bool)rst.IsSuccessful)
            {
                if (rst.ResultSet.Tables[0].Rows.Count == 0)
                {
                    this.lblerror.Visible = true;
                    this.lblerror.Text = "No data found!";
                    return;
                }
                else
                    this.lblerror.Text = "";

                rst.ResultSet.Tables[0].TableName = "SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA";
                rst.ResultSet.Tables[1].TableName = "SP_CASH_MEMORANDUM_INVOICE_REPORT_ITEM_DETAIL_DATA";
                dsCashMemoInvReport.SUPPLIER_LOGODataTable dt = new dsCashMemoInvReport.SUPPLIER_LOGODataTable();
                dsCashMemoInvReport.SUPPLIER_LOGORow row = (dsCashMemoInvReport.SUPPLIER_LOGORow)dt.NewRow();
                byte[] logoimage = null;
                if (LogoExists(Logo1, ref logoimage))
                    row["LOGO1"] = logoimage;
                else
                    row.SetLOGO1Null();
                // logoimage = Nothing

                dt.Rows.Add(row);
                dt.AcceptChanges();
                rst.ResultSet.Tables.Add(dt);
                rst.ResultSet.Tables[2].TableName = "SUPPLIER_LOGO";
                rst.ResultSet.AcceptChanges();

                ParameterFields myParams = new ParameterFields();
                // Start of Set Parameter
                ParameterField myParam = new ParameterField();
                ParameterDiscreteValue myDiscreteValue = new ParameterDiscreteValue();
                myParam.ParameterFieldName = "Supplier_ID";
                myDiscreteValue.Value = GetSupplierID(Request.QueryString["CashMemoInvoiceID"]);
                myParam.CurrentValues.Add(myDiscreteValue);
                myParams.Add(myParam);


                CRVReport.ParameterFieldInfo = myParams;
                rptDocument.SetDataSource(rst.ResultSet);
                this.CRVReport.ReportSource = rptDocument;
                CRVReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

                this.lblerror.Text = "";
            }
            else
            {
                this.lblerror.Visible = true;
                this.lblerror.Text = rst.Message.ToString();
            }
        }
        catch (Exception ex)
        {
            this.lblerror.Text = ex.ToString();
        }
    }
    protected void Page_Unload(object sender, System.EventArgs e)
    {
        this.rptDocument.Close();
        this.rptDocument.Dispose();
    }

    public bool LogoExists(string Logofile, ref byte[] LogoImage)
    {
        if (Logofile == string.Empty)
            return false;
        else if (File.Exists(Server.MapPath(string.Concat("~/", Logofile))))
        {
            FileStream fs = new FileStream(Server.MapPath(string.Concat("~/", Logofile)), FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            LogoImage = br.ReadBytes(Convert.ToInt32(br.BaseStream.Length));

            br = null;
            fs.Close();
            fs = null;
        }
        else
            return false;
        return true;
    }

    private string GetSupplierID(string Transaction_ID)
    {
        string Supplier_ID;
        DataSet ds;
        clsSetup cls;
        cls = new clsSetup();
        ds = cls.Query("select Supplier_ID from Cash_Memorandum_Invoice_Master where Cash_Memo_ID = '" + Transaction_ID + "'");
        Supplier_ID = ds.Tables[0].Rows[0][0].ToString();
        return Supplier_ID;
    }
}

