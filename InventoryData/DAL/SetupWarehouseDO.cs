using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace InventoryData.DAL
{
    public class SetupWarehouseDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupWarehouseDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetCategory1Data()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_CATEGORY1_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetALLListData(string _strFilter)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Filter", SqlDbType.VarChar).Value = _strFilter;
                rst = objDataBase.FillDataSet("SP_GET_LIST_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetWarehouseGetData(long NonBudgetedID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Non_budgeted_ID", SqlDbType.VarChar).Value = NonBudgetedID;
                rst = objDataBase.FillDataSet("SP_NON_BUDGETED_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertRecord(ArrayList @params, SqlTransaction trans)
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
                rst = objDataBase.ExecuteScalar("SP_NON_BUDGETED_MASTER_INSERT", objCommand, false);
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

        public Result DeleteRecord(long Expense_Budget_ID, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Transaction = trans;
                objCommand.Parameters.Add("@Non_budgeted_ID ", SqlDbType.BigInt).Value = Expense_Budget_ID;
                rst = objDataBase.ExecuteNonQuery("SP_NON_BUDGEDET_DETAIL_DELETE", objCommand, false);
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

        public Result Update(ArrayList @params, SqlTransaction trans)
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
                rst = objDataBase.ExecuteScalar("SP_SETUP_DEVIATION_APPROVAL_TREATMENT_UPDATE", objCommand, false);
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

        public Result GetMasterData()
        {
            Result rst = new Result();
            SqlCommand sqlCom = new SqlCommand();

            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_DEVIATION_APPROVAL_TREATMENT_GET_DATA", sqlCom);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
            
        #endregion

    }
}
