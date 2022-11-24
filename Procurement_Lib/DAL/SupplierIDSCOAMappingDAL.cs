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
    class SupplierIDSCOAMappingDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SupplierIDSCOAMappingDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartupData(int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);
                rst = objDataBase.FillDataSet("SP_SUPPLIER_IDS_COA_MAPPING_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetExistingCOACode(int Supplier_ID, string supplier_coa_code)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_ID);
                objCommand.Parameters.AddWithValue("@supplier_coa_code", supplier_coa_code);

                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_IDS_COA_MAPPING_EXISTING_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetGridSupplierRootData(int Supplier_ID, int Property_Id, int Company_Id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_ID);
                objCommand.Parameters.AddWithValue("@Property_Id", Property_Id);
                objCommand.Parameters.AddWithValue("@Company_Id", Company_Id);

                rst = objDataBase.FillDataSet("SETUP_SUPPLIER_MAPPING_WITH_COA_IDS_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertSupplierTableData(int supplier_id, string supplier_coa_code, string Prepared_By_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Supplier_ID", supplier_id);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", supplier_coa_code);
                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);

                rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_IDS_COA_MAPPING_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        #endregion

    }
}
