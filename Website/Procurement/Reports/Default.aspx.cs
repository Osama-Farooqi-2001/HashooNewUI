using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Procurement_Reports_Default : System.Web.UI.Page
{
    ReportDocument rptDocument = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        string reportPath = null;
        reportPath = Server.MapPath("PurchaseOrderReport3.rpt");
        rptDocument = new ReportDocument();

        rptDocument.Load(reportPath);
        this.CRVPOReport.ReportSource = rptDocument;


        CRVPOReport.DataBind();
        CRVPOReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None;

    }
}