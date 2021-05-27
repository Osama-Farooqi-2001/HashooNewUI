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
    public class UnpaidInvoiceReportDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public UnpaidInvoiceReportDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetUnpaidInvoiceReport(int RowIndex, int Pagesize, string PRID, string Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@PRID", PRID);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_INVOICE_UPAID_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result ddlProperty(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
                rst = objDataBase.FillDataSet("SP_GET_PROPERTY", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUnpaidInvoiceReportExcel(string PRID, string Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@PRID", PRID);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_UPAID_REPORT_EXCEL", objCommand);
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
