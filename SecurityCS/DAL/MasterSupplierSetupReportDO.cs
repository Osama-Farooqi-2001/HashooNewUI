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
    class MasterSupplierSetupReportDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public MasterSupplierSetupReportDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GETMSSR_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@supplierName", supplierName);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", Supplier_COA_Code);
                objCommand.Parameters.AddWithValue("@NTNo", NTNo);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                objCommand.Parameters.AddWithValue("@PrimaryEmail", PrimaryEmail);
                objCommand.Parameters.AddWithValue("@TransactionId", TransactionId);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@LastApproved", LastApproved);
                objCommand.Parameters.AddWithValue("@PreparedBy", PreparedBy);
                objCommand.Parameters.AddWithValue("@LastSentTo", LastSentTo);
                objCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objCommand.Parameters.AddWithValue("@ToDate", ToDate);
                objCommand.Parameters.AddWithValue("@PendingAction", PendingAction);
                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_MASTER_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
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
                rst = objDataBase.FillDataSet("SP_SUPPLIER_REQUEST_MASTER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GETMSSRReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@supplierName", supplierName == string.Empty ? null : supplierName);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", Supplier_COA_Code);
                objCommand.Parameters.AddWithValue("@NTNo", NTNo);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                objCommand.Parameters.AddWithValue("@PrimaryEmail", PrimaryEmail);
                objCommand.Parameters.AddWithValue("@TransactionId", TransactionId);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@LastApproved", LastApproved);
                objCommand.Parameters.AddWithValue("@PreparedBy", PreparedBy);
                objCommand.Parameters.AddWithValue("@LastSentTo", LastSentTo);
                objCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objCommand.Parameters.AddWithValue("@ToDate", ToDate);
                objCommand.Parameters.AddWithValue("@PendingAction", PendingAction);
                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_MASTER_REPORT_EXCEL", objCommand);

                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetChildSupplierReport(string SPTransaction_ID, string Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@SPTransaction_ID", SqlDbType.NVarChar).Value = (SPTransaction_ID == "" ? "-1" : SPTransaction_ID);
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = (Status == "" ? "-1" : Status);
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_MASTER_HISTORY_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetChildSupplierReportExcel(string SPTransaction_ID, string Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@SPTransaction_ID", SqlDbType.NVarChar).Value = (SPTransaction_ID == "" ? "-1" : SPTransaction_ID);
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = (Status == "" ? "-1" : Status);
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_MASTER_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GETMSSR_Request_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@supplierName", supplierName);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", Supplier_COA_Code);
                objCommand.Parameters.AddWithValue("@NTNo", NTNo);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                objCommand.Parameters.AddWithValue("@PrimaryEmail", PrimaryEmail);
                objCommand.Parameters.AddWithValue("@TransactionId", TransactionId);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@LastApproved", LastApproved);
                objCommand.Parameters.AddWithValue("@PreparedBy", PreparedBy);
                objCommand.Parameters.AddWithValue("@LastSentTo", LastSentTo);
                objCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objCommand.Parameters.AddWithValue("@ToDate", ToDate);
                objCommand.Parameters.AddWithValue("@PendingAction", PendingAction);
                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);
                rst = objDataBase.FillDataSet("SP_REQUEST_SUPPLIER_MASTER_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GETMSSRRequestReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID, string PrimaryEmail, string TransactionId, string Status, string LastApproved, string PreparedBy, string LastSentTo, string FromDate, string ToDate, string PendingAction, int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@supplierName", supplierName == string.Empty ? null : supplierName);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", Supplier_COA_Code);
                objCommand.Parameters.AddWithValue("@NTNo", NTNo);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                objCommand.Parameters.AddWithValue("@PrimaryEmail", PrimaryEmail);
                objCommand.Parameters.AddWithValue("@TransactionId", TransactionId);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@LastApproved", LastApproved);
                objCommand.Parameters.AddWithValue("@PreparedBy", PreparedBy);
                objCommand.Parameters.AddWithValue("@LastSentTo", LastSentTo);
                objCommand.Parameters.AddWithValue("@FromDate", FromDate);
                objCommand.Parameters.AddWithValue("@ToDate", ToDate);
                objCommand.Parameters.AddWithValue("@PendingAction", PendingAction);
                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);
                rst = objDataBase.FillDataSet("SP_REQUEST_SUPPLIER_MASTER_REPORT_EXCEL", objCommand);

                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion
    }
}
