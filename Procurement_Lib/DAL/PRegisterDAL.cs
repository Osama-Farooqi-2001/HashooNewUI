using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using Modules.Common;

namespace Procurement_Lib.DAL
{
     class PRegisterDAL
    {
          #region Declaration
        private SqlDataAccessLayer objDataBase;
        public PRegisterDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result GetStartupData(string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = UserID;
                rst = objDataBase.FillDataSet("SP_PURCHASE_REGISTER_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPRegisterData(string StartDate, string EndDate, int StartRecord, string Supplier, string Store, string Property)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
               
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.VarChar).Value = (Supplier == "" ? "" : Supplier);
                objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = (Store == "" ? "" : Store);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = (Property == "" ? "" : Property);
                rst = objDataBase.FillDataSet("SP_GET_PURCHASE_REGISTER_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPRegisterExcelData(string StartDate, string EndDate, string Supplier, string Store, string Property)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.VarChar).Value = (Supplier == "" ? "" : Supplier);
                objCommand.Parameters.Add("@Store_ID", SqlDbType.VarChar).Value = (Store == "" ? "" : Store);
                objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = (Property == "" ? "" : Property);
                rst = objDataBase.FillDataSet("SP_GET_PURCHASE_REGISTER_REPORT_EXCEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_GET_WAREHOUSE_DATA_BY_PROPERTY_ID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
    }
}
