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
    class ContractFormDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public ContractFormDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        //Master Code
            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public Result GetStartUpData()//long EmployeeID
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
               // objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = EmployeeID;
                try
                {
                    rst = objDataBase.FillDataSet("SP_CONTRACT_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result GetItemMasterData(string Status)
            {
                Result rst = null;
                ArrayList param = new ArrayList();
                ArrayList paramValues = new ArrayList();
                try
                {
                    param.Add("Status");
                    paramValues.Add(Status);
                    rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues);
                    return rst;

                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result GetItemData(string ItemID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID;
                    rst = objDataBase.FillDataSet("SP_GET_ITEM_DATA", objCommand);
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
                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_MASTER_INSERT", objCommand, false);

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
            public Result GetData(string Transaction_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID;
                    rst = objDataBase.FillDataSet("SP_CONTRACT_MASTER_GET_DATA_BY_TRANSACTION", objCommand);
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
            public Result GetData(long SOID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Contract_ID", SqlDbType.BigInt).Value = SOID;
                    rst = objDataBase.FillDataSet("SP_CONTRACT_MASTER_GET_DATA", objCommand);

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
            public Result UpdateMasterRecord(ArrayList @params, SqlTransaction trans)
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
                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_MASTER_UPDATE", objCommand, false);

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
         
       
            public Result InsertItemDetailRecord(ArrayList @params, SqlTransaction trans)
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
                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_ITEM_DETAIL_INSERT", objCommand, false);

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
            public Result DeleteSOItemDetail(long Contract_ID, SqlTransaction trans)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Transaction = trans;
                    objCommand.Parameters.Add("@Contract_ID", SqlDbType.BigInt).Value = Contract_ID;
                    rst = objDataBase.ExecuteNonQuery("SP_CONTRACT_ITEM_DETAIL_DELETE", objCommand, false);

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
        //Attacment Code
            public Result GetAttachmentDetailData(int SOID)
            {
                Result rst = new Result();
                ArrayList param = new ArrayList();
                ArrayList paramValues = new ArrayList();
                try
                {
                    param.Add("Contract_ID");
                    paramValues.Add(SOID);
                    rst = objDataBase.FillDataSet("SP_CONTRACT_ATTACHMENT_DETAIL_DATA", param, paramValues);
                    return rst;

                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }

            }
            public Result InsertAttachmentRecord(ArrayList @params)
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

                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_ATTACHMENT_DETAIL_INSERT", objCommand, false);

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
            public Result UpdateAttachmentRecord(ArrayList @params)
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

                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_ATTACHMENT_DETAIL_UPDATE", objCommand, true);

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
            public Result DeleteAttachmentRecord(ArrayList @params)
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

                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_ATTACHMENT_DETAIL_DELETE", objCommand, true);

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
                  
                    rst = objDataBase.FillDataSet("SP_CONTRACT_LIST_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
            public Result GetSOList(int _strRecord, int _maxRecord, string _Status, string _SOTransactionID, string _FromDate, string _ToDate, long _TransactionStatus, string _UserID, long Supplier_ID, long Service_ID, string Sorting, string SortingExpression, string Item_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = _strRecord;
                    objCommand.Parameters.Add("@pageSize", SqlDbType.Int).Value = _maxRecord;
                    objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                    objCommand.Parameters.Add("@CF_Transaction_ID", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_SOTransactionID) ? string.Empty : _SOTransactionID);
                    objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate;
                    objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate;
                    objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = _TransactionStatus;
                    objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;
                    objCommand.Parameters.Add("@SupplierID", SqlDbType.BigInt).Value = Supplier_ID;
                    objCommand.Parameters.Add("@ServiceID", SqlDbType.BigInt).Value = Service_ID;
                   
                    objCommand.Parameters.Add("@Sortby", SqlDbType.VarChar).Value = Sorting;
                    objCommand.Parameters.Add("@SortingExp", SqlDbType.VarChar).Value = SortingExpression;
                    objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID;
                    rst = objDataBase.FillDataSet("SP_CONTRACT_LIST_DATA", objCommand);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }
     
            public Result InsertSOServiceDetailRecord(ArrayList @params, SqlTransaction trans)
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
                    rst = objDataBase.ExecuteScalar("SP_CONTRACT_SERVICE_DETAIL_INSERT", objCommand, false);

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
            public Result DeleteSOServiceDetail(long Contract_ID, SqlTransaction trans)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Transaction = trans;
                    objCommand.Parameters.Add("@Contract_ID", SqlDbType.BigInt).Value = Contract_ID;
                    rst = objDataBase.ExecuteNonQuery("SP_CONTRACT_SERVICE_DETAIL_DELETE", objCommand, false);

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
            public Result GetContractID(string CF_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = CF_ID;
                    rst = objDataBase.FillDataSet("SP_CONTRACT_GET_ID", objCommand);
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

            public Result GetItemDetailData(string sourceTransactionID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = sourceTransactionID;
                    rst = objDataBase.FillDataSet("SP_CONTRACT_ITEM_DETAIL_SOURCE_DATA", objCommand);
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
