using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace SecurityCS.BAL
{
    public class RecieptStatusNewReportBO
    {
        RecieptStatusNewReportDO STDO = new RecieptStatusNewReportDO(Connections.SECURITY);

        #region "Procedures"
        public Result GetRecieptStatusNewReportData(int RowIndex, int Pagesize, Boolean IsReceiptCreated, Boolean IsInvoiceAccepted)
        {
            return STDO.GetRecieptStatusNewReportData(RowIndex, Pagesize, IsReceiptCreated, IsInvoiceAccepted);
        }
        public Result GetRecieptStatusNewReportExcel(Boolean IsReceiptCreated, Boolean IsInvoiceAccepted)
        {
            return STDO.GetRecieptStatusNewReportExcel(IsReceiptCreated, IsInvoiceAccepted);
        }
        #endregion
    }
}
