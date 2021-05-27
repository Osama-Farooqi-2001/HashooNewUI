using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;


namespace SecurityCS.DAL
{
    class UserActivityLogReportDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public UserActivityLogReportDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetUserActivityLogReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_USER_ACTIVITY_LOG_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserActivityLogReport(int RowIndex, int Pagesize, string User_ID, int Form_ID, string Transaction_ID, DateTime? _FromDate, DateTime? _TODate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                objCommand.Parameters.AddWithValue("@Form_ID", Form_ID);
                objCommand.Parameters.AddWithValue("@TransactionID", Transaction_ID);
                objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate;
                objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _TODate;
                rst = objDataBase.FillDataSet("SP_USER_ACTIVITY_LOG_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserActivityLogReportByFormID(int RowIndex, int Pagesize, int Form_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@Form_ID", Form_ID);
                rst = objDataBase.FillDataSet("SP_USER_ACTIVITY_LOG_REPORT_BY_FORM", objCommand);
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
