using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Inventory.InventoryBOL;
using Modules.Common;
using Procurement.ProcurementBOL;
using Procurement_Lib.BAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Inventory_Reports_StockinHandPrintReport : System.Web.UI.Page
{
    ReportDocument rptDocument = new ReportDocument();
    clsSetup _cls;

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
        object FooterText = "";
        object Logo1 = "";
        try
        {
            string reportPath;
            reportPath = Server.MapPath("StockinHand.rpt");
            rptDocument = new ReportDocument();
            rptDocument.Load(reportPath);

            HumanResource.HumanResourceBOL.CompanyBusinessObject objCompany = new HumanResource.HumanResourceBOL.CompanyBusinessObject();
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

            string status, statustext, nature, naturetext, warehouse, warehousetext, balancedate, item, itemtext, category, categorytext, showserialno, nonzero, unitpriceexp, unitprice, stock, stocktext, exptype, exptypetext, PropertyID, Property_Name;

            string[] _BalanceDate;


            status = Request["status"];
            statustext = Request["statustext"];
            nature = Request["nature"];
            naturetext = Request["naturetext"];
            warehouse = Request["warehouse"];
            warehousetext = Request["warehousetext"];
            balancedate = Request["balancedate"];
            item = Request["item"];
            itemtext = Request["itemtext"];
            category = Request["category"];
            categorytext = Request["categorytext"];
            nonzero = Request["nonzero"];
            showserialno = Request["showserialno"];
            unitpriceexp = Request["unitpriceexp"];
            unitprice = Request["unitprice"];
            stock = Request["stock"];
            exptype = Request["exptype"];
            stocktext = Request["stocktext"];
            exptypetext = Request["exptypetext"];
            PropertyID = Request["PropertyID"];
            Property_Name = Request["Property"];

            //status = Request.QueryString["status"];
            //statustext = Request.QueryString["statustext"];
            //nature = Request.QueryString["nature"];
            //naturetext = Request.QueryString["naturetext"];
            //warehouse = Request.QueryString["warehouse"];
            //warehousetext = Request.QueryString["warehousetext"];
            //balancedate = Request.QueryString["balancedate"];
            //item = Request.QueryString["item"];
            //itemtext = Request.QueryString["itemtext"];
            //category = Request.QueryString["category"];
            //categorytext = Request.QueryString["categorytext"];
            //nonzero = Request.QueryString["nonzero"];
            //showserialno = Request.QueryString["showserialno"];
            //unitpriceexp = Request.QueryString["unitpriceexp"];
            //unitprice = Request.QueryString["unitprice"];
            //stock = Request.QueryString["stock"];
            //exptype = Request.QueryString["exptype"];
            //stocktext = Request.QueryString["stocktext"];
            //exptypetext = Request.QueryString["exptypetext"];
            //PropertyID = Request.QueryString["PropertyID"];
            //Property_Name = Request.QueryString["Property"];

            if (!string.IsNullOrWhiteSpace(balancedate))
            {
                _BalanceDate = balancedate.Split('/');
                _BalanceDate[0] = (_BalanceDate[2] + ("-" + (_BalanceDate[1] + ("-" + (_BalanceDate[0] + " 23:59:59")))));
            }
            else
            {
                string[] GetNowDate = DateTime.Now.ToString().Split('/');               
                _BalanceDate = DateTime.Now.ToString().Split('/');
                //GetNowDate[2] = string.Empty;
                balancedate = GetNowDate[1] + "/" + GetNowDate[0] + "/" + DateTime.Now.Year;
                GetNowDate[0] = (DateTime.Now.Year + ("-" + (GetNowDate[0] + ("-" + (GetNowDate[1] + " 23:59:59")))));
                _BalanceDate[0] = GetNowDate[0];
                
                //string Date = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Date + " 23:59:59";
                //_BalanceDate[0] = _BalanceDate[0];
            }

            //Result result;
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            param.Add("CategoryId");
            paramValues.Add(category);
            param.Add("ItemId");
            paramValues.Add(item);
            param.Add("NatureId");
            paramValues.Add(nature);
            param.Add("StatusId");
            paramValues.Add(status);
            param.Add("WarehouseId");
            paramValues.Add(warehouse);
            param.Add("BalanceDate");
            paramValues.Add(_BalanceDate[0]);
            param.Add("Stock_Item");
            paramValues.Add(stock);
            param.Add("Exp_Type");
            paramValues.Add(exptype);
            param.Add("Property_ID");
            paramValues.Add(PropertyID);
            param.Add("Show_Non_Zero");
            paramValues.Add(nonzero);

            _cls = new clsSetup();

            if ((showserialno.ToLower() == "true"))
            {
                rst = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_SERIALNO_REPORT", param, paramValues);
            }
            else
            {
                rst = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_REPORT", param, paramValues);
            }

            //rst = POBO.GetBPOPrintReport(querystring);
            if ((bool)rst.IsSuccessful)
            {
                rst.ResultSet.Tables[0].TableName = "SP_ITEM_CURRENT_BALANCE_REPORT";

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

                ParameterFields paramFields = new ParameterFields();
                ParameterField myParam1 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue1 = new ParameterDiscreteValue();
                myParam1.ParameterFieldName = "BalanceDate";
                myDiscreteValue1.Value = balancedate;
                myParam1.CurrentValues.Add(myDiscreteValue1);
                paramFields.Add(myParam1);

                ParameterField myParam2 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue2 = new ParameterDiscreteValue();
                myParam2.ParameterFieldName = "WareHouseName";
                myDiscreteValue2.Value = warehousetext;
                myParam2.CurrentValues.Add(myDiscreteValue2);
                paramFields.Add(myParam2);

                ParameterField myParam3 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue3 = new ParameterDiscreteValue();
                myParam3.ParameterFieldName = "ItemName";
                myDiscreteValue3.Value = itemtext;
                myParam3.CurrentValues.Add(myDiscreteValue3);
                paramFields.Add(myParam3);

                ParameterField myParam4 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue4 = new ParameterDiscreteValue();
                myParam4.ParameterFieldName = "Property";
                myDiscreteValue4.Value = Property_Name;
                myParam4.CurrentValues.Add(myDiscreteValue4);
                paramFields.Add(myParam4);

                ParameterField myParam5 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue5 = new ParameterDiscreteValue();
                myParam5.ParameterFieldName = "ItemID";
                myDiscreteValue5.Value = item;
                myParam5.CurrentValues.Add(myDiscreteValue5);
                paramFields.Add(myParam5);

                ParameterField myParam6 = new ParameterField();
                ParameterDiscreteValue myDiscreteValue6 = new ParameterDiscreteValue();
                myParam6.ParameterFieldName = "Category";
                myDiscreteValue6.Value = categorytext;
                myParam6.CurrentValues.Add(myDiscreteValue6);
                paramFields.Add(myParam6);

                StockinHandReport.SeparatePages = false;
                StockinHandReport.ParameterFieldInfo = paramFields;
                
                rptDocument.SetDataSource(rst.ResultSet);
                this.StockinHandReport.ReportSource = rptDocument;
                StockinHandReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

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

    protected void Page_Load(object sender, EventArgs e)
    {
        _cls = new clsSetup();
    }

    protected void Page_Unload(object sender, System.EventArgs e)
    {
        this.rptDocument.Close();
        this.rptDocument.Dispose();
    }
}