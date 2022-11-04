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
    class PRApproval2ndLevelCategoryDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public PRApproval2ndLevelCategoryDAL(string connectionString)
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

        public Result fillddlCategoryCode()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_FILL2NDUSERCATEGORY", objCommand);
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

        public Result Get2ndLevelMappingData(int PRCatgeoryApproval_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PRCatgeoryApproval_Id", SqlDbType.Int).Value = PRCatgeoryApproval_Id;
                rst = objDataBase.FillDataSet("SP_PR_GET_2NDLEVELMAPPING", objCommand);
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

        public Result GetSearchData(string PropertyID, string EmployeeID, string PRType, string ExpenseType, bool IsCatalogue, string Category_IDS, bool ActiveStatus)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = PropertyID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.VarChar).Value = EmployeeID;
                objCommand.Parameters.Add("@PR_Type", SqlDbType.VarChar).Value = PRType;
                objCommand.Parameters.Add("@Expenditure_Type", SqlDbType.VarChar).Value = ExpenseType;
                objCommand.Parameters.Add("@Category_ID", SqlDbType.VarChar).Value = Category_IDS;
                objCommand.Parameters.Add("@Is_Catlogue", SqlDbType.Bit).Value = IsCatalogue;
                objCommand.Parameters.Add("@ActiveStatus", SqlDbType.Bit).Value = ActiveStatus;
                rst = objDataBase.FillDataSet("SP_GET_PRAPPROVAL2NDLEVELCATEGORY_SEARCH_DATA", objCommand);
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
                rst = objDataBase.FillDataSet("SP_GET_PRAPPROVAL2NDLEVELCATEGORY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillEmployees(int Branch_Id, bool IsHOAuthority)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.BigInt).Value = Branch_Id;
                objCommand.Parameters.Add("@IsHOAuthority", SqlDbType.Bit).Value = IsHOAuthority;
                rst = objDataBase.FillDataSet("SP_GET_PR_2NDLEVEL_EMPLOYEES_DATA", objCommand);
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
                rst = objDataBase.ExecuteScalar("SP_INS_PRAPPROVAL2NDLEVELCATEGORY_DATA", objCommand, false);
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
                rst = objDataBase.ExecuteScalar("SP_UPD_PRAPPROVAL2NDLEVELCATEGORY_DATA", objCommand, false);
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
