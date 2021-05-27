using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    public class SetupInventoryItemReorderLevelDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;

        public SetupInventoryItemReorderLevelDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedures

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartupData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_INVENTORY_ITEM_REORDER_LEVEL_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetInventoryItemReorderData(int Property, int itemGroup)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.Int).Value = Property;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.Int).Value = itemGroup;
                rst = objDataBase.FillDataSet("SP_GET_INVENTORY_ITEM_REORDER_LEVEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertData(int Property, int ItemGroup, int PerparedBy, bool Active, DataTable dtdetails)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType. BigInt).Value = Property;
                objCommand.Parameters.Add("@ItemGroup", SqlDbType.BigInt).Value = ItemGroup;
                objCommand.Parameters.Add("@Make_ID", SqlDbType.BigInt).Value = PerparedBy;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                objCommand.Parameters.Add("@Item_Stock_Level", SqlDbType.Structured).Value = dtdetails;
                rst = objDataBase.ExecuteScalar("SP_INSERT_INVENTORY_ITEM_REORDER_LEVEL", objCommand, true);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion

        #region ReOrderStockReport

        #region Procedures
        public Result GetCategoryData(Int64 Root_Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.BigInt).Value = Root_Category_ID;
                rst = objDataBase.FillDataSet("SP_SETUP_CATEGORY_MASTER_GET", objCommand);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
                return rst;
            }
            finally
            {
                objCommand = null/* TODO Change to default(_) if this is not a reference type */;
            }
        }
        public Result GetReorderRptStartupData(string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserID;
                rst = objDataBase.FillDataSet("SP_GET_REORDER_STOCK_REPORT_SARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_WAREHOUSE_DATA_BY_PROPERTY_ID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetReorderRptData(int CategoryID, int PropertyID, int WarehouseID, int MinStock, int MaxStock, string SelectdDate, int StartRecord)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CategoryId", SqlDbType.Int).Value = CategoryID;
                objCommand.Parameters.Add("@PropertyID", SqlDbType.Int).Value = PropertyID;
                objCommand.Parameters.Add("@Warehouse", SqlDbType.Int).Value = WarehouseID;
                objCommand.Parameters.Add("@Date", SqlDbType.NVarChar).Value = SelectdDate;
                objCommand.Parameters.Add("@ShowMinStock", SqlDbType.Bit).Value = MinStock;
                objCommand.Parameters.Add("@ShowMaxStock", SqlDbType.Bit).Value = MaxStock;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_INVENTORY_ITEM_REORDER_LEVEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetReorderRptExcelData(int CategoryID, int PropertyID, int WarehouseID, int MinStock, int MaxStock, string SelectdDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CategoryId", SqlDbType.Int).Value = CategoryID;
                objCommand.Parameters.Add("@PropertyID", SqlDbType.Int).Value = PropertyID;
                objCommand.Parameters.Add("@Warehouse", SqlDbType.Int).Value = WarehouseID;
                objCommand.Parameters.Add("@Date", SqlDbType.NVarChar).Value = SelectdDate;
                objCommand.Parameters.Add("@ShowMinStock", SqlDbType.Bit).Value = MinStock;
                objCommand.Parameters.Add("@ShowMaxStock", SqlDbType.Bit).Value = MaxStock;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_EXCEL_INVENTORY_ITEM_REORDER_LEVEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion

        #endregion
    }
}
