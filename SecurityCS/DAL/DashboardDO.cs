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
    class DashboardDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public DashboardDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public Result DashboardStartupData(string EmployeeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@UserID", EmployeeID);
                rst = objDataBase.FillDataSet("SP_DASHBOARD_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result Get_AMR_GENERATED_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord;
                objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_AMR_LIST_MY_LAST_GENERATED_PR", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_AMR_PENDING_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord;
                objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_AMR_LIST_MY_PENDING_PR", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_AMR_List_MY_PO_APPROVAL_DISAPPROVAL(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_AMR_LIST_MY_PO_APPROVAL_AND_DISAPPROVAL", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_AMR_List_MY_APPROVAL_DISAPPROVAL(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_AMR_LIST_MY_APPROVAL_AND_DISAPPROVAL", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result Get_PO_List_MY_PENDING_PO(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_PO_LIST_MY_PENDING_PO", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result Get_PO_List_MY_RECEIPT(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_PO_LIST_MY_RECEIPT", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_List_MY_ISSUE(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_LIST_MY_ISSUE", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_AMR_List_PENDING_COUNT(string _UserID, int _companyId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("User_ID", SqlDbType.VarChar).Value = _UserID;
                objCommand.Parameters.Add("ComapnyId", SqlDbType.Int).Value = _companyId;
                rst = objDataBase.FillDataSet("SP_DASHBOARD_PENDING_COUNT_GET_DATA", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
           public Result SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("User_ID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_PENDING_COUNT_GET_DATA_VENDOR", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        
        public Result GetAvailableBudget(Int64 _expenseBudgetID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@BUDGET_BUDGET_ID", SqlDbType.BigInt).Value = _expenseBudgetID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_CHECK_AVAILABLE_BUDGET_AGAINST_BUDGET_HEAD_ID", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result Get_Searched_Transaction(string _TransactionID, string _Prefix, string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = _TransactionID;
                objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = _Prefix;
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_GET_TRANSACTION", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result Get_PO_List_MY_PENDING_PO_FOR_SUPPLIER( string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_PO_LIST_MY_PENDING_PO_FOR_SUPPLIER", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result Get_BPO_List_MY_PENDING_BPO_FOR_SUPPLIER(string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_DASHBOARD_BPO_LIST_MY_PENDING_BPO_FOR_SUPPLIER", objCommand);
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
