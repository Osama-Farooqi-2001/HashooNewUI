using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Data;

namespace InventoryData.BLL
{
    public class SetupInventoryItemReorderLevelBO
    {

        #region Declaration

        SetupInventoryItemReorderLevelDO SILDO = new SetupInventoryItemReorderLevelDO(Connections.INVENTORY);

        #endregion

        #region Procedures

        public Result GetStartupData()
        {
            return SILDO.GetStartupData();
        }

        public Result GetInventoryItemReorderData(int Property, int ItemGroup)
        {
            return SILDO.GetInventoryItemReorderData(Property, ItemGroup);
        }

        public Result InsertData(int Property, int ItemGroup, int PreparedBy, bool Active, DataTable dtdetails)
        {
            return SILDO.InsertData(Property, ItemGroup, PreparedBy, Active, dtdetails);
        }

        #endregion

        #region ReOrderStockReport

        #region Procedures
        public Result GetCategoryData(Int64 Root_Category_ID)
        {
            return SILDO.GetCategoryData(Root_Category_ID);
        }
        public Result GetReorderRptStartupData(string UserID)
        {
            return SILDO.GetReorderRptStartupData(UserID);
        }
        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            return SILDO.GetWarehouseByPropertyID(Property_ID);
        }
        public Result GetReorderRptData(int CategoryID, int PropertyID, int WarehouseID, int MinStock, int MaxStock, string SelectdDate, int StartRecord)
        {
            return SILDO.GetReorderRptData(CategoryID, PropertyID, WarehouseID, MinStock, MaxStock, SelectdDate, StartRecord);
        }

        public Result GetReorderRptExcelData(int CategoryID, int PropertyID, int WarehouseID, int MinStock, int MaxStock, string SelectdDate)
        {
            return SILDO.GetReorderRptExcelData(CategoryID, PropertyID, WarehouseID, MinStock, MaxStock, SelectdDate);
        }
        #endregion

        #endregion

    }
}
