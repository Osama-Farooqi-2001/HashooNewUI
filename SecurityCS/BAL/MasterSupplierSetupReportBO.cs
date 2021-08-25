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
        public Result GETMSSR_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID)
        {
            return MSSRDO.GETMSSR_Report(RowIndex, Pagesize, supplierName, Supplier_COA_Code, NTNo, User_ID);
        }

        public Result GetMSSRReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID)
        {
            return MSSRDO.GETMSSRReportExcel(supplierName, Supplier_COA_Code, NTNo, User_ID);
        }
    }
}
