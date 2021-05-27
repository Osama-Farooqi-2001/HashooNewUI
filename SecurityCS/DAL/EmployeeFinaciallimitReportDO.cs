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
    class EmployeeFinaciallimitReportDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public EmployeeFinaciallimitReportDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result GetEmployeeFinaciallimitReportDO()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_FINANCIAL_POWER", objCommand);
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
