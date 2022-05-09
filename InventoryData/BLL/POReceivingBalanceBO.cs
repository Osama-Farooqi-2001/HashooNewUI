using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Data;

namespace InventoryData.BLL
{
    public class POReceivingBalanceBO
    {

        #region Declaration

        POReceivingBalanceDO PORBO = new POReceivingBalanceDO(Connections.INVENTORY);

        #endregion

        #region Procedures

        public Result GetPOReceivingStartupData(string UserID)
        {
            return PORBO.GetPOReceivingStartupData(UserID);
        }

        public Result GetPOBlncRptData(string POID, string FromDate, string ToDate, int StartRecord, int Property_ID, string Item, string PendingAction, string Supplier, int Root_Category_ID)
        {
            return PORBO.GetPOBlncRptData(POID, FromDate, ToDate, StartRecord, Property_ID, Item, PendingAction, Supplier, Root_Category_ID);
        }

        public Result GetPOBlncRptExcelData(string POID, string FromDate, string ToDate, int Property_ID, string Item, string PendingAction, string Supplier, int Root_Category_ID)
        {
            return PORBO.GetPOBlncRptExcelData(POID, FromDate, ToDate, Property_ID, Item, PendingAction, Supplier, Root_Category_ID);
        }

        public Result GetCategoryData(int RootCategoryID)
        {
            return PORBO.GetCategoryData(RootCategoryID);
        }


        #endregion
    }
}
