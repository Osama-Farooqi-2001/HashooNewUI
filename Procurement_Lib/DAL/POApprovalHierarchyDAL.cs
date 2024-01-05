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
    class POApprovalHierarchyDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public POApprovalHierarchyDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result fillddlExpenditureType()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_EXPENDITURE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlFunctionalCode(Int32 Branch_Id, bool IsHOAuthority)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branch_Id", Branch_Id);
                objCommand.Parameters.AddWithValue("@IsHOAuthority", IsHOAuthority);
                rst = objDataBase.FillDataSet("SP_GET_PRAPPROVALHIERARCHYFCODE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlPRType()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_PRTYPE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetData(string ExpenditureType, string POType, string SearchProperty, bool Catalogue, bool Budgeted,bool Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@ExpenditureType", SqlDbType.Int).Value = ExpenditureType;
                objCommand.Parameters.Add("@POType", SqlDbType.Int).Value = POType;
                objCommand.Parameters.Add("@SearchProperty", SqlDbType.Int).Value = SearchProperty;
                objCommand.Parameters.Add("@Catalogue", SqlDbType.Bit).Value = Catalogue;
                objCommand.Parameters.Add("@Budgeted", SqlDbType.Bit).Value = Budgeted;
                objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active;
                rst = objDataBase.FillDataSet("SP_GET_POAPPROVALHIERARCHY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPropertyData(int CompanyId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId;
                rst = objDataBase.FillDataSet("SP_GET_PROPERTY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {                
                rst = objDataBase.FillDataSet("SP_GET_POAPPROVALHIERARCHY_DATA", objCommand);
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
                rst = objDataBase.ExecuteScalar("SP_INS_POAPPROVALHIERARCHY_DATA", objCommand, false);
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
                rst = objDataBase.ExecuteScalar("SP_UPD_POAPPROVALHIERARCHY_DATA", objCommand, false);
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
