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
    class SupplierTaxDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SupplierTaxDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result GetStartUpData()//long EmployeeID
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            //objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = EmployeeID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_TAX_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertMasterRecord(int RegistrationStatus, int Vendortype, int VendorCategory, decimal SalesTaxPerc, decimal SalesTaxWHPerc, decimal IncomeTaxWHPerc, int PreparedByID, DateTime PreparedByDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Registration_Status_ID", RegistrationStatus);
                objCommand.Parameters.AddWithValue("@Vendor_Type_ID", Vendortype);
                objCommand.Parameters.AddWithValue("@Vendor_Category_ID", VendorCategory);
                objCommand.Parameters.AddWithValue("@Sales_Tax_Percentage", SalesTaxPerc);
                objCommand.Parameters.AddWithValue("@Sales_Tax_WH_Percentage", SalesTaxWHPerc);
                objCommand.Parameters.AddWithValue("@Income_Tax_WH_Percentage", IncomeTaxWHPerc);
                objCommand.Parameters.AddWithValue("@Prepared_By_ID", PreparedByID);
                objCommand.Parameters.AddWithValue("@Prepared_By_Date", PreparedByDate);
                rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_TAX_INSERT", objCommand, false);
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
        public Result GetALLData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_TAX_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result UpdateMasterRecord(int Tax_ID, int RegistrationStatus, int Vendortype, int VendorCategory, decimal SalesTaxPerc, decimal SalesTaxWHPerc, decimal IncomeTaxWHPerc, int PreparedByID, DateTime PreparedByDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Tax_ID", Tax_ID);
                objCommand.Parameters.AddWithValue("@Registration_Status_ID", RegistrationStatus);
                objCommand.Parameters.AddWithValue("@Vendor_Type_ID", Vendortype);
                objCommand.Parameters.AddWithValue("@Vendor_Category_ID", VendorCategory);
                objCommand.Parameters.AddWithValue("@Sales_Tax_Percentage", SalesTaxPerc);
                objCommand.Parameters.AddWithValue("@Sales_Tax_WH_Percentage", SalesTaxWHPerc);
                objCommand.Parameters.AddWithValue("@Income_Tax_WH_Percentage", IncomeTaxWHPerc);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", PreparedByID);
                objCommand.Parameters.AddWithValue("@Modified_By_Date", PreparedByDate);
                rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_TAX_UPDATE", objCommand, false);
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
