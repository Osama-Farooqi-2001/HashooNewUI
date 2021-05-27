using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    public class InventoryAgingReportDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;

        public InventoryAgingReportDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedures
        public Result GetStartupData(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_GET_INVENTORY_AGING_REPORT_SARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetInventoryAgingRptData(int CategoryID, string FromDate, string ToDate, int StartRecord, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CategoryId", SqlDbType.Int).Value = CategoryID;
                objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = ToDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_REPORT_INVENTORY_AGING_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetInventoryAgingRptExcelData(int CategoryID, string FromDate, string ToDate, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CategoryId", SqlDbType.Int).Value = CategoryID;
                objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = FromDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = ToDate;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_EXCEL_REPORT_INVENTORY_AGING_DATA", objCommand);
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
    }
}
