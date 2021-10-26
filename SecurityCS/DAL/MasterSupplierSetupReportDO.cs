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

        public Result GETMSSR_Report(int RowIndex, int Pagesize, string supplierName, string Supplier_COA_Code, string NTNo, string User_ID)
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

        public Result GETMSSRReportExcel(string supplierName, string Supplier_COA_Code, string NTNo, string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@supplierName", supplierName == string.Empty ? null : supplierName);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", Supplier_COA_Code);
                objCommand.Parameters.AddWithValue("@NTNo", NTNo);
                objCommand.Parameters.AddWithValue("@User_ID", User_ID);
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
        #endregion
    }
}
