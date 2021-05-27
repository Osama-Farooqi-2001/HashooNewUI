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
    class SetupTechnicalAssessmentRequiredDO
    {
        #region declaration
            private SqlDataAccessLayer objDataBase;
            public SetupTechnicalAssessmentRequiredDO(string connectionString)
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
                    rst = objDataBase.FillDataSet("SP_SETUP_TECHNICAL_ASSESSEMENT_REQUIRED_STARTUP_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }


            public Result GetALLData(string Item_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Item_ID ", SqlDbType.VarChar).Value = Item_ID;
                    rst = objDataBase.FillDataSet("SP_SETUP_TECHNICAL_ASSESSEMENT_REQUIRED_MASTER_DATA_BY_ITEM_ID", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.Message;
                    return rst;
                }
            }


            public Result GetALLDataByItemID(string Item_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.Add("@Item_ID ", SqlDbType.VarChar).Value = Item_ID;
                    rst = objDataBase.FillDataSet("SP_SETUP_TECHNICAL_ASSESSEMENT_REQUIRED_MASTER_DATA", objCommand);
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
                    rst = objDataBase.ExecuteScalar("SP_SETUP_TECHNICAL_ASSESSMENT_INSERT", objCommand, false);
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

            public Result DeleteRecord(string Item_ID, SqlTransaction trans)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Transaction = trans;
                    objCommand.Parameters.Add("@Item_ID ", SqlDbType.VarChar).Value = Item_ID;
                    rst = objDataBase.ExecuteNonQuery("SP_SETUP_TECHNICAL_ASSESSMENT_DELETE", objCommand, false);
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
            public Result GetMasterData(string Item_ID)
            {
                Result rst = new Result();
                SqlCommand sqlCom = new SqlCommand();

                try
                {
                    sqlCom.Parameters.Add(new SqlParameter("@item_ID",Item_ID ));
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
