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
    class RequestItemQtyLimitDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public RequestItemQtyLimitDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result RIQL_StartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_REQUEST_ITEM_QTY_LIMIT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertData(long CategoryID,long Quantity,string CreatedByID, Boolean IsActive)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = CategoryID;
                objCommand.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = Quantity;
                objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                rst = objDataBase.FillDataSet("SP_SETUP_REQUEST_ITEM_QTY_LIMIT_INSERT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateData(long CategoryID, long NewCategoryID, long Quantity, string ModifiedByID, Boolean IsActive)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = CategoryID;
                objCommand.Parameters.Add("@New_Category_ID", SqlDbType.BigInt).Value = NewCategoryID;
                objCommand.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = Quantity;
                objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = ModifiedByID;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                rst = objDataBase.FillDataSet("SP_SETUP_REQUEST_ITEM_QTY_LIMIT_UPDATE_DATA", objCommand);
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
