using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;


namespace InventoryData.DAL
{
    class SetupNonBudgetedApprovalDO
    {
        #region declaration
            private SqlDataAccessLayer objDataBase;
            public SetupNonBudgetedApprovalDO(string connectionString)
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
                    rst = objDataBase.FillDataSet("SP_SETUP_NON_BUDGETED_APPROVEL_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result GetALLListData(string Approving_Authorities)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Approving_Authorities", SqlDbType.VarChar).Value = Approving_Authorities;
                    rst = objDataBase.FillDataSet("SP_NON_BUDGETED_MASTER_GET_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result GetNonBudgetedGetData(long NonBudgetedID)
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
            public Result InsertDetailRecord(ArrayList @params, SqlTransaction trans)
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
                    rst = objDataBase.ExecuteScalar("SP_NON_BUDGETED_DETAIL_INSERT", objCommand, false);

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

            public Result updateMasterRecord(ArrayList @params, SqlTransaction trans)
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
                    rst = objDataBase.ExecuteScalar("SP_NON_BUDGEDET_MASTER_UPDATE", objCommand, false);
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
            public Result deleteDetailRecord(long Expense_Budget_ID, SqlTransaction trans)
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

                //ArrayList param = new ArrayList();
                //ArrayList paramValues = new ArrayList();
                try
                {
                    //param.Add("Catalog_Title");
                    //paramValues.Add(_CatalogTitle);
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
