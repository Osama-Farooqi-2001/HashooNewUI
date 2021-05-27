using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Data;

namespace InventoryData.BLL
{
    public class InventoryAgingReportBO
    {

        #region Declaration

        InventoryAgingReportDO IADO = new InventoryAgingReportDO(Connections.INVENTORY);

        #endregion

        #region Procedures
        public Result GetStartupData(string User_ID)
        {
            return IADO.GetStartupData(User_ID);
        }

        public Result GetInventoryAgingRptData(int CategoryID, string FromDate, string ToDate, int StartRecord, int Property_ID)
        {
            string frDate = FromDate == string.Empty ? null : FromDate;
            return IADO.GetInventoryAgingRptData(CategoryID, frDate, ToDate, StartRecord, Property_ID);
        }

        public Result GetInventoryAgingRptExcelData(int CategoryID, string FromDate, string ToDate, int Property_ID)
        {
            string frDate = FromDate == string.Empty ? null : FromDate;
            return IADO.GetInventoryAgingRptExcelData(CategoryID, FromDate, ToDate, Property_ID);
        }
        #endregion
    }
}
