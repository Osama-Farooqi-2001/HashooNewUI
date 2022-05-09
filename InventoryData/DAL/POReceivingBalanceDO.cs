using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    public class POReceivingBalanceDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;

        public POReceivingBalanceDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedures

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetPOReceivingStartupData(string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserID;
                rst = objDataBase.FillDataSet("SP_GET_PO_RECEIVING_REPORT_SARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPOBlncRptData(string POID, string FromDate, string ToDate, int StartRecord, int Property_ID, string Item, string PendingAction, string Supplier, int Root_Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@POID", SqlDbType.NVarChar).Value = POID;
                objCommand.Parameters.Add("@Property", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = ToDate;
                objCommand.Parameters.Add("@Item", SqlDbType.NVarChar).Value = Item;
                objCommand.Parameters.Add("@PendingAction", SqlDbType.NVarChar).Value = PendingAction;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@Supplier", SqlDbType.NVarChar).Value = Supplier;
                objCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = Root_Category_ID;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_PO_RECEIVING_BALANCE_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPOBlncRptExcelData(string POID, string FromDate, string ToDate, int Property_ID, string Item, string PendingAction, string Supplier, int Root_Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@POID", SqlDbType.NVarChar).Value = POID;
                objCommand.Parameters.Add("@Property", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = ToDate;
                objCommand.Parameters.Add("@Item", SqlDbType.NVarChar).Value = Item;
                objCommand.Parameters.Add("@PendingAction", SqlDbType.NVarChar).Value = PendingAction;
                objCommand.Parameters.Add("@Supplier", SqlDbType.NVarChar).Value = Supplier;
                objCommand.Parameters.Add("@CategoryID", SqlDbType.Int).Value = Root_Category_ID;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_EXCEL_PO_RECEIVING_BALANCE_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCategoryData(int RootCategoryID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.BigInt).Value = RootCategoryID;
                rst = objDataBase.FillDataSet("SP_SETUP_CATEGORY_MASTER_GET", objCommand);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }

        }

        #endregion
    }
}
