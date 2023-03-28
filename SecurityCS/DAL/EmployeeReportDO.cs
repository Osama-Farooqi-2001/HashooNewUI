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
    class EmployeeReportDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public EmployeeReportDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result EmployeeReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmployeeReport(int RowIndex, int Pagesize, string UserId, int? Employee_ID, int Property_ID, int Department_Id, int Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_ID);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                objCommand.Parameters.AddWithValue("@Department_Id", Department_Id);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@UserId", UserId);
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmployeeReportExcel(int? Employee_ID, string UserId, int Property_ID, int Department_Id, int Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_ID);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                objCommand.Parameters.AddWithValue("@Department_Id", Department_Id);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@UserId", UserId);
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_REPORT_EXCEL", objCommand);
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
