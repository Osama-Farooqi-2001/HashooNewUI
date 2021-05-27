using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Procurement_Lib.DAL
{
    class POKIPIDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public POKIPIDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        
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
                rst = objDataBase.FillDataSet("SP_PO_KPI_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetKPIRptData(long Property, string StartDate, string EndDate, int StartRecord, int CatNonCat)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@CatNonCat", SqlDbType.Int).Value = CatNonCat;
                rst = objDataBase.FillDataSet("SP_GET_PO_KPI_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetKPIRptExcelData(long Property, string StartDate, string EndDate, int CatNonCat)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@CatNonCat", SqlDbType.Int).Value = CatNonCat;
                rst = objDataBase.FillDataSet("SP_GET_PO_KPI_REPORT_EXCEL_DATA", objCommand);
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
