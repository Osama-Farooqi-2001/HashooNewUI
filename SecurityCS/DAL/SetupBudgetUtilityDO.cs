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
    class SetupBudgetUtilityDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupBudgetUtilityDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedures
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result InsertMasterRecord(ArrayList @params, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_MASTER_INSERT", objCommand, false);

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
        public Result InsertExpenseBudgetDetailRecord(ArrayList @params, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_DETAIL_INSERT", objCommand, false);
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
        public DataSet getalldata(string CRC, DateTime Startdate, DateTime Enddate, string Project_ID)//long EmployeeID
        {
            DataSet rst = new DataSet();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.Query("select * from EXPENSE_BUDGET_MASTER EBM where CRC_Code = '" + CRC + "' and Start_Date ='" + Startdate + "' and Project_ID ='" + Project_ID + "' ");
                //rst = objDataBase.Query("select * from EXPENSE_BUDGET_MASTER EBM where CRC_Code = '" + CRC + "' and Project_ID ='" + Project_ID + "' ");
                //rst = objDataBase.Query("select top 1 * from EXPENSE_BUDGET_MASTER where CRC_Code = '" + CRC + "' and Project_ID ='" + Project_ID + "' and DATEDIFF(YEAR,'" + Startdate + "','" + Enddate + "') = 0 order by 1 desc ");
                return rst;
            }
            catch (SqlException ex)
            {
                return rst;
            }
        }
        #endregion
    }
}
