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
    class SetupSrManagementApprovalTreatmentDO
    {
        #region declaration
            private SqlDataAccessLayer objDataBase;
            public SetupSrManagementApprovalTreatmentDO(string connectionString)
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
                    rst = objDataBase.FillDataSet("SP_SETUP_SRMANAGEMENT_APPROVAL_TREATMENT_STARTUP_DATA", objCommand);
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
                    rst = objDataBase.ExecuteScalar("SP_SETUP_SRMANAGEMENT_APPROVAL_TREATMENT_INSERT", objCommand, false);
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
                    rst = objDataBase.ExecuteScalar("SP_SETUP_SRMANAGEMENT_APPROVAL_TREATMENT_UPDATE", objCommand, false);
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
                    rst = objDataBase.FillDataSet("SP_SETUP_SRMANAGEMENT_APPROVAL_TREATMENT_GET_DATA", sqlCom);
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
