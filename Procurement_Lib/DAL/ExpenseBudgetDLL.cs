using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;
using System.Data;

namespace Procurement_Lib.BLL
{
    class ExpenseBudgetDLL
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public ExpenseBudgetDLL(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        #region Procedure
            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public Result GetStartUpData(int Company_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@p_CompanyID", SqlDbType.Int).Value = Company_ID;
                    rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result InsertMasterRecord(ArrayList @params)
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
            public Result GetExpenseBudgetData(string Transaction_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID;
                    rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_MASTER_GET_DATA_BY_TRANSACTION", objCommand);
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
            public Result GetExpenseBudgetData(long SOID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Expense_Budget_ID", SqlDbType.BigInt).Value = SOID;
                    rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_MASTER_GET_DATA", objCommand);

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
            public Result UpdateMasterRecord(ArrayList @params)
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
                       rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_MASTER_UPDATE", objCommand, false);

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
/*------------------------------------------------------------Expense Detail Grid-----------------------------------------------------*/
            public Result InsertExpenseBudgetDetailRecord(ArrayList @params)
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
            public Result DeleteExpenseBudgetDetail(long Expense_Budget_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {                    
                    objCommand.Parameters.Add("@Expense_Budget_ID ", SqlDbType.BigInt).Value = Expense_Budget_ID;
                    rst = objDataBase.ExecuteNonQuery("[SP_EXPENSE_BUDGET_DETAIL_DELETE]", objCommand, false);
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

            public Result GetListStartUpData()
           {
               Result rst = new Result();
               SqlCommand objCommand = new SqlCommand();
               try
               {
                   rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_LIST_STARTUP_DATA", objCommand);
                   return rst;
               }
               catch (SqlException ex)
               {
                   rst.IsSuccessful = false;
                   rst.Message = ex.Message;
                   return rst;
               }
           }
           //public Result GetEBList(int _strRecord, int _maxRecord, string _Status, string _EBTransactionID, string _FromDate, string _ToDate, string _UserID, long _Department_ID, long _Branch_ID, string Sorting, string SortingExpression, string _ProjectName)
           public Result GetEBList(int _strRecord, int _maxRecord, string _Status, string _EBTransactionID, string _FromDate, string _ToDate, string _UserID, string _CRC_Code, string Sorting, string SortingExpression, string _ProjectName)
           {
               Result rst = new Result();
               SqlCommand objCommand = new SqlCommand();
               try
               {
                   objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                   objCommand.Parameters.Add("@pageSize", SqlDbType.Int).Value = _maxRecord;
                   objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                   //objCommand.Parameters.Add("@TransStatus", SqlDbType.VarChar).Value = _TransStatus;
                   objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_EBTransactionID) ? string.Empty : _EBTransactionID);
                   objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate;
                   objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate;
                   objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;
                   objCommand.Parameters.Add("@Sortby", SqlDbType.VarChar).Value = Sorting;
                   objCommand.Parameters.Add("@SortingExp", SqlDbType.VarChar).Value = SortingExpression; 
                    //objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = _Department_ID; 
                   //objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = _Branch_ID;
                   objCommand.Parameters.Add("@ProjectName", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_ProjectName) ? string.Empty : _ProjectName);

                   objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_CRC_Code) ? string.Empty : _CRC_Code);


                   rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_MASTER_LIST_DATA", objCommand);
                   return rst;
               }
               catch (Exception ex)
               {
                   rst.IsSuccessful = false;
                   rst.Message = ex.Message;
                   return rst;
               }
           }
           public Result GetEBReport(string _FromDate, string _ToDate, string _CRC_Code, string _Designation)
           {
               Result rst = new Result();
               SqlCommand objCommand = new SqlCommand();
               try
               {
                   objCommand.Parameters.Add("@StartDate", SqlDbType.VarChar).Value = _FromDate;
                   objCommand.Parameters.Add("@EndDate", SqlDbType.VarChar).Value = _ToDate;
                   objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_CRC_Code) ? null : _CRC_Code);
                   objCommand.Parameters.Add("@Budget_Description", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_Designation) ? null : _Designation);
                   rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_REPORT", objCommand);
                   return rst;
               }
               catch (Exception ex)
               {
                   rst.IsSuccessful = false;
                   rst.Message = ex.Message;
                   return rst;
               }
           }

           //public Result InsertExpenseBudgetMappingDetailRecord(ArrayList @params)
           //{
           //    Result rst = new Result();
           //    SqlCommand objCommand = new SqlCommand();
           //    try
           //    {
           //        object param = null;
           //        foreach (object param_loopVariable in @params)
           //        {
           //            param = param_loopVariable;
           //            objCommand.Parameters.Add(param);
           //        }
           //        rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_MAPPING_DETAIL_INSERT", objCommand, true);
           //        return rst;
           //    }
           //    catch (Exception ex)
           //    {
           //        rst.IsSuccessful = false;
           //        rst.Message = ex.Message;
           //        return rst;
           //    }
           //    finally
           //    {
           //        objCommand = null;
           //    }
           //}


           public Result InsertExpenseBudgetMappingDetailRecord(ArrayList @params)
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
                   rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_MAPPING_DETAIL_INSERT", objCommand, false);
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

           //Inline queries
           public Result REGIONGET(string RegionCode)
           {
               Result rst = new Result();
               SqlCommand objCommand = new SqlCommand();
               try
               {
                   objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = RegionCode;
                   rst = objDataBase.FillDataSet("SP_REGION_GET", objCommand);
                   return rst;
               }
               catch (Exception ex)
               {
                   rst.IsSuccessful = false;
                   rst.Message = ex.Message;
                   return rst;
               }
           }
           //Inline queries
           public Result DEPARTMENTGET(string BusinessUnitCode)
           {
               Result rst = new Result();
               SqlCommand objCommand = new SqlCommand();
               try
               {
                   objCommand.Parameters.Add("@BusinessUnitCode", SqlDbType.VarChar).Value = BusinessUnitCode;
                   rst = objDataBase.FillDataSet("SP_DEPARTMENT_GET", objCommand);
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
