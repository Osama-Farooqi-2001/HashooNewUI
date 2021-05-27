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
    class SetupMarkInvoicesDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupMarkInvoicesDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetInvoices(int _strRecord, int _maxRecord, string userid, string fromDate, string toDate, string fromInvoice, string toInvoice)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                objCommand.Parameters.AddWithValue("@UserID", userid);
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                objCommand.Parameters.AddWithValue("@fromInvoice", fromInvoice);
                objCommand.Parameters.AddWithValue("@toInvoice", toInvoice);
                rst = objDataBase.FillDataSet("SP_GET_SALES_TAX_INVOICE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetInvoicesDetail(string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Transaction_ID", Transaction_ID);
                rst = objDataBase.FillDataSet("SP_GET_SALES_TAX_INVOICE_DETAIL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result MarkPaidToMultipleInvoices(string Transaction, string VendorInvoiceNo, string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@TransactionID", Transaction);
                objCommand.Parameters.AddWithValue("@Supplier_Invoice_No", VendorInvoiceNo);
                objCommand.Parameters.AddWithValue("@UserID", UserID);
                rst = objDataBase.FillDataSet("SP_MARK_PAID_TO_MULTIPLE_INVOICES", objCommand);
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

                rst = objDataBase.ExecuteScalar("SP_INVOICING_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, true);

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
    }
}
