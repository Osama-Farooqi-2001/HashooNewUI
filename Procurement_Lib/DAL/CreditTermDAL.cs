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
    class CreditTermDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public CreditTermDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetALLCreditTermData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                rst = objDataBase.FillDataSet("SP_GET_SETUP_CREDIT_TERM", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


        public Result SetupGeneralTermSaveRecord(string Term, string Description,  string UserName)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@p_Days", Term);
                objCommand.Parameters.AddWithValue("@p_Description", Description);
                objCommand.Parameters.AddWithValue("@p_Created_By_ID", UserName);


                rst = objDataBase.FillDataSet("SP_INSERT_SETUP_CREDIT_TERM", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result SetupGeneralTermUpdateRecord(int ID, string Term, string Description, string UserName)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@p_CreditTermID", ID);
                objCommand.Parameters.AddWithValue("@p_Days", Term);
                objCommand.Parameters.AddWithValue("@p_Description", Description);
                objCommand.Parameters.AddWithValue("@p_Modified_By_ID", UserName);


                rst = objDataBase.FillDataSet("SP_UPDATE_SETUP_CREDIT_TERM", objCommand);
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
