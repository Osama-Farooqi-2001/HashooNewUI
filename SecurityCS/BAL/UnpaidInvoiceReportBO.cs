using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;

namespace SecurityCS.BAL
{
    public class UnpaidInvoiceReportBO
    {
        UnpaidInvoiceReportDO UIPDO = new UnpaidInvoiceReportDO(Connections.SECURITY);
        public Result GetUnpaidInvoiceReport(int RowIndex, int Pagesize, string PRID, string Property_ID)
        {
            return UIPDO.GetUnpaidInvoiceReport(RowIndex, Pagesize,PRID, Property_ID);
        }

        public Result ddlProperty(string User_ID)
        {
            return UIPDO.ddlProperty(User_ID);
        }

        public Result GetUnpaidInvoiceReportExcel(string PRID, string Property_ID)
        {
            return UIPDO.GetUnpaidInvoiceReportExcel(PRID, Property_ID);
        }
    }
}
