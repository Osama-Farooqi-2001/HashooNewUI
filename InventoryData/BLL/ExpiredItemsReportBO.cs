using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Data;

namespace InventoryData.BLL
{
    public class ExpiredItemsReportBO
    {

        #region Declaration

        ExpiredItemsReportDO EIDO = new ExpiredItemsReportDO(Connections.INVENTORY);

        #endregion

        #region Procedures
        public Result GetStartupData(string User_ID)
        {
            return EIDO.GetStartupData(User_ID);
        }

        public Result GetExpiredItemsRptData(int CategoryID, string Date, int StartRecord, int Property_ID)
        {
            return EIDO.GetExpiredItemsRptData(CategoryID, Date, StartRecord, Property_ID);
        }

        public Result GetExcelExpiredItemsRptData(int CategoryID, string Date, int Property_ID)
        {
            return EIDO.GetExcelExpiredItemsRptData(CategoryID, Date, Property_ID);
        }
        #endregion
    }
}
