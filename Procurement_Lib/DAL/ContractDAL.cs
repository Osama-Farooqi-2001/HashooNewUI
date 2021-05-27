using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

namespace Procurement_Lib.DAL
{
    class ContractDAL
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public ContractDAL(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        #region Procedure
            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public Result GetStartUpData()
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    rst = objDataBase.FillDataSet("SP_Contract_Management_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }

            }    
           public Result GetPurchaseOrderData(string PO_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = PO_ID;
                    rst = objDataBase.FillDataSet("SP_PURCHASE_ORDER_GET_ID", objCommand);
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
                   rst = objDataBase.ExecuteScalar("SP_CONTRACT_FORM_MASTER_INSERT", objCommand, false);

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
