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
    class SetupFinacialMatrixDO
    {
        #region declaration
            private SqlDataAccessLayer objDataBase;
            public SetupFinacialMatrixDO(string connectionString)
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
                    rst = objDataBase.FillDataSet("SP_SETUP_FINANCIAL_HEAD_MASTER_STARTUP_DATA", objCommand);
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
                    rst = objDataBase.ExecuteScalar("SP_SETUP_FINANCIAL_HEAD_MASTER_INSERT", objCommand, false);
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
                    rst = objDataBase.ExecuteScalar("SP_SETUP_FINANCIAL_HEAD_MASTER_UPDATE", objCommand, false);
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

            

            public string UpdateRecord(ArrayList data)
            {
                string _RetVal = null;
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Catalog_id", SqlDbType.VarChar).Value = data[0];
                    objCommand.Parameters.Add("@Catalog_Title", SqlDbType.VarChar).Value = data[1];
                    objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = data[2];
                    objCommand.Parameters.Add("@Quotation_ID", SqlDbType.VarChar).Value = data[3];

                    objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.BigInt).Value = data[4];
                    objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data[5];
                    objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = data[6];
                    
                    _RetVal = objDataBase.UpdateBySpParameters("SP_CATALOG_MASTER_UPDATE", objCommand);

                    return _RetVal;
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    return ex.ToString();
                }

                finally
                {
                    objCommand = null;
                }

            }

            public Result InsertItemCatalogDetailRecord(ArrayList @params)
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
                    rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_INSERT", objCommand, true);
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

            public Result DeleteCatalogItemDetailRecord(ArrayList @params)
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
                    rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_DELETE", objCommand, true);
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
                    rst = objDataBase.FillDataSet("SP_SETUP_FINANCIAL_HEAD_MASTER_GET_DATA", sqlCom);
                    return rst;
                }
                catch (Exception ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }

            public Result GetCatalogItemDetailData(long Catalog_ID)
            {
                Result rst = new Result();
                ArrayList param = new ArrayList();
                ArrayList paramValues = new ArrayList();
                try
                {
                    param.Add("Catalog_ID");
                    paramValues.Add(Catalog_ID);
                    rst = objDataBase.FillDataSet("SP_CATALOG_ITEM_DETAIL_DATA", param, paramValues);
                    return rst;
                }
                catch (Exception ex)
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

            public Result GetStartUpReportData()
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    //objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = EmployeeID;
                    rst = objDataBase.FillDataSet("SP_CATALOG_MASTER_STARTUP_DATA_REPORT", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }

            public Result GetCBReport(string _Catalog, long _SupplierID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = (_SupplierID == 0 ? 0 : _SupplierID);
                    objCommand.Parameters.Add("@Catalog", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_Catalog) ? null : _Catalog);
                    rst = objDataBase.FillDataSet("SP_CATALOG_REPORT", objCommand);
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
