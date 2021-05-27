using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
   public class MasterSupplierSetupReportBO
    {
        MasterSupplierSetupReportDO MSSRDO = new MasterSupplierSetupReportDO(Connections.SECURITY);
        public Result GETMSSR_Report(int RowIndex, int Pagesize, string supplierName)
        {
            return MSSRDO.GETMSSR_Report(RowIndex, Pagesize, supplierName);
        }

        public Result GetMSSRReportExcel(string supplierName)
        {
            return MSSRDO.GETMSSRReportExcel(supplierName);
        }
    }
}
