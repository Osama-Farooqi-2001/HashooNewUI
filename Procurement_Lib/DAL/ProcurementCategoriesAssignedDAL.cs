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
    class ProcurementCategoriesAssignedDAL
    {
        #region Declaration

        private SqlDataAccessLayer objDataBase;
        public ProcurementCategoriesAssignedDAL(string connectionString)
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
                rst = objDataBase.FillDataSet("SP_PR_CATEGORIES_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetProcurementAssignedCategoriesRptData(int Property, int MajorGroup, int Employee_ID, int PRType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.Int).Value = Property;
                objCommand.Parameters.Add("@MajorGroup", SqlDbType.Int).Value = MajorGroup;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@PRType", SqlDbType.Int).Value = PRType;                
                rst = objDataBase.FillDataSet("SP_GET_PR_PROCUREMENT_CATEGORIES_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetProcurementAssignedCategoriesRptDataExcel(int Property, int MajorGroup, int Employee_ID, int PRType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.Int).Value = Property;
                objCommand.Parameters.Add("@MajorGroup", SqlDbType.Int).Value = MajorGroup;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@PRType", SqlDbType.Int).Value = PRType;
                rst = objDataBase.FillDataSet("SP_GET_PR_PROCUREMENT_CATEGORIES_REPORT_DATA", objCommand);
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
