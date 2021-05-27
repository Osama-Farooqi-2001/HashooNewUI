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
    class CRC_ReportDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public CRC_ReportDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        //CRC Setup Mapping
        public Result SetupCRCMappingStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_MAPPING_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCMappingGetData(int RowIndex, int Pagesize, string FindByText)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@CRC", FindByText);
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_MAPPING_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCMappingSaveRecord(string EmployeeCRC, string BudgetCRC, Int64 PreparedByID, Boolean IsActive)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@EmployeeCRC", EmployeeCRC);
                objCommand.Parameters.AddWithValue("@BudgetCRC", BudgetCRC);
                objCommand.Parameters.AddWithValue("@PreparedByID", PreparedByID);
                objCommand.Parameters.AddWithValue("@IsActive", IsActive);
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_MAPPING_INSERT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCMappingUpdateRecord(Boolean IsActive, Int64 ModifiedByID, Int64 ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@IsActive", IsActive);
                objCommand.Parameters.AddWithValue("@ModifiedByID", ModifiedByID);
                objCommand.Parameters.AddWithValue("@ID", ID);
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_MAPPING_UPDATE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        //CRC Setup
        public Result SetupCRCStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCSaveRecord(string Region, string Business, string Department, Int64 CreatedByID, Boolean IsActive)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RegionCode", Region);
                objCommand.Parameters.AddWithValue("@BusinessUnitCode", Business);
                objCommand.Parameters.AddWithValue("@DepartmentCode", Department);
                objCommand.Parameters.AddWithValue("@CreatedByID", CreatedByID);
                objCommand.Parameters.AddWithValue("@IsActive", IsActive);
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_SAVE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCUpdateRecord(string Region, string Business, string Department, Int64 CreatedByID, Boolean IsActive)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RegionCode", Region);
                objCommand.Parameters.AddWithValue("@BusinessUnitCode", Business);
                objCommand.Parameters.AddWithValue("@DepartmentCode", Department);
                objCommand.Parameters.AddWithValue("@CreatedByID", CreatedByID);
                objCommand.Parameters.AddWithValue("@IsActive", IsActive);
                rst = objDataBase.FillDataSet("SP_SETUP_CRC_UPDATE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result SetupCRCGetData(int RowIndex, int Pagesize, string FindByText)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@CRC", FindByText);
                rst = objDataBase.FillDataSet("SP_GET_ALL_CRC", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        //CRC Report
        public Result CRCReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_CRC_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetCRCReport(int RowIndex, int Pagesize, string CRC_Code)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@CRC_Code", CRC_Code);
                rst = objDataBase.FillDataSet("SP_CRC_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetCRCReportExcel(string CRC_Code)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@CRC_Code", CRC_Code == string.Empty ? null : CRC_Code);
                rst = objDataBase.FillDataSet("SP_CRC_REPORT_EXCEL", objCommand);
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
