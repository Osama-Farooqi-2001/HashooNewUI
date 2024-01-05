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
    class ApproverSubstitutionDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public ApproverSubstitutionDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartUpData(string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = UserId;
                rst = objDataBase.FillDataSet("SP_SETUP_APPROVER_SUBSTITUTION_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetData(int BranchId=-1,string date="", int userId=-1)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.BigInt).Value = BranchId;
                objCommand.Parameters.Add("@Date", SqlDbType.NVarChar).Value = date;
                objCommand.Parameters.Add("@User_Id", SqlDbType.BigInt).Value = userId;
                rst = objDataBase.FillDataSet("SP_APPROVER_SUBSTITUTION_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_APPROVER_SUBSTITUTION_INSERT_DATA", objCommand, false);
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

        public Result UpdateRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_APPROVER_SUBSTITUTION_UPDATE_DATA", objCommand, false);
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
