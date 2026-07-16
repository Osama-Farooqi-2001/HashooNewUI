using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Modules.Common;

namespace Procurement_Lib.DAL
{
    class MCKIPIDAL
    {
          #region Declaration
        private SqlDataAccessLayer objDataBase;
        public MCKIPIDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result GetStartupData(string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = UserID;
                rst = objDataBase.FillDataSet("SP_PR_KPI_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetKPIMctData(long Property, string StartDate, string EndDate, int StartRecord)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                rst = objDataBase.FillDataSet("SP_GET_MC_KPI_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetKPIMctExcelData(long Property, string StartDate, string EndDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                rst = objDataBase.FillDataSet("SP_GET_MC_KPI_REPORT_EXCEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


    }
}
