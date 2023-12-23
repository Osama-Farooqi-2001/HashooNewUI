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
    public class SetupEmployeeProfileDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupEmployeeProfileDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        //ABBREVIATION OF SEP
        //SETUP EMPLOYEE PROFILE

        public Result SEPStartUpData(int CompanyId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId;                
                rst = objDataBase.FillDataSet("SP_SETUP_EMPLOYEE_PROFILE_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result FillddlProperty()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_BRANCHES", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetDesignation(Int64 Fcode)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@f_code", Fcode);
                rst = objDataBase.FillDataSet("SP_Get_Designation", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        
        public string InsertEmployeeProfileRecord(ArrayList data)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data[0];
                objCommand.Parameters.Add("@First_Name", SqlDbType.VarChar).Value = data[1];
                objCommand.Parameters.Add("@Middle_Name", SqlDbType.VarChar).Value = data[2];
                objCommand.Parameters.Add("@Last_Name", SqlDbType.VarChar).Value = data[3];
                objCommand.Parameters.Add("@Father_Name", SqlDbType.VarChar).Value = data[4];
                objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data[5];
                objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data[6];
                objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data[7];
                objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data[8];
                objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data[9];
                objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data[10];
                objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data[11];
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = data[12];
                objCommand.Parameters.Add("@City", SqlDbType.VarChar).Value = data[13];
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.Int).Value = data[15];
                objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.BigInt).Value = data[16];
                objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data[17];
                objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = data[18];
                objCommand.Parameters.Add("@Secondary_Root_Employee_ID", SqlDbType.BigInt).Value = data[19];
                objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data[20];
                objCommand.Parameters.Add("@Grade", SqlDbType.VarChar).Value = data[21];
                objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.VarChar).Value = data[22];
                objCommand.Parameters.Add("@Company_ID", SqlDbType.VarChar).Value = data[23];
                objCommand.Parameters.Add("@FCode", SqlDbType.VarChar).Value = data[24];
                objCommand.Parameters.Add("@Department_Id", SqlDbType.Int).Value = data[25];
                objCommand.Parameters.Add("@CatalogProperty_ID", SqlDbType.NVarChar).Value = data[26];
                objCommand.Parameters.Add("@HOD", SqlDbType.Bit).Value = data[27];
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_PROFILE_INSERT", objCommand);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result SelectAllRecord(Int32 StartRowIndex, Int32 Form_Id, Int64 EmployeeID, String EmployeeEmail, String EmployeeName, String Username, Int32 SupervisorID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", StartRowIndex);
                objCommand.Parameters.AddWithValue("@Form_Id", Form_Id);
                objCommand.Parameters.AddWithValue("@EmployeeId", EmployeeID);
                objCommand.Parameters.AddWithValue("@EmployeeEmail", EmployeeEmail);
                objCommand.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                objCommand.Parameters.AddWithValue("@Userid", Username);
                objCommand.Parameters.AddWithValue("@SupervisorID", SupervisorID);
                rst = objDataBase.FillDataSet("SP_SETUP_EMPLOYEE_PROFILE_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result SelectViewOnlyRecord(Int64 EmployeeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@EmployeeId", EmployeeID);
                rst = objDataBase.FillDataSet("SP_SETUP_EMPLOYEE_PROFILE_VIEWONLY_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result Employe_Catalog_Get_Mapping_Data(string EmployeeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@p_Employee_ID", EmployeeID);
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_CATALOG_GET_DATA_MAPPING", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        
        public string UpdateEmployeeProfileRecord(ArrayList data)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data[0];
                objCommand.Parameters.Add("@First_Name", SqlDbType.VarChar).Value = data[1];
                objCommand.Parameters.Add("@Middle_Name", SqlDbType.VarChar).Value = data[2];
                objCommand.Parameters.Add("@Last_Name", SqlDbType.VarChar).Value = data[3];
                objCommand.Parameters.Add("@Father_Name", SqlDbType.VarChar).Value = data[4];
                objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data[5];
                objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data[6];
                objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data[7];
                objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data[8];
                objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data[9];
                objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data[10];
                objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data[11];
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = data[12];
                objCommand.Parameters.Add("@IsLocked", SqlDbType.Bit).Value = data[13];
                objCommand.Parameters.Add("@City", SqlDbType.VarChar).Value = data[14];
                objCommand.Parameters.Add("@CRC_Code", SqlDbType.VarChar).Value = data[15];
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.VarChar).Value = data[16];
                objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data[17];
                objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = data[18];
                objCommand.Parameters.Add("@Secondary_Root_Employee_ID", SqlDbType.BigInt).Value = data[19];
                objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data[20];
                objCommand.Parameters.Add("@Grade", SqlDbType.VarChar).Value = data[21];
                objCommand.Parameters.Add("@FCode", SqlDbType.VarChar).Value = data[22];
                objCommand.Parameters.Add("@Department_Id", SqlDbType.Int).Value = data[23];
                objCommand.Parameters.Add("@CatalogProperty_ID", SqlDbType.NVarChar).Value = data[24];
                objCommand.Parameters.Add("@HOD", SqlDbType.Bit).Value = data[25];
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_PROFILE_DATA_UPDATE", objCommand);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result ddlProperty()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_USER_CREATION_LOG_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        //UserCreationLogReport
        public Result GetUserCreationLogReportStartupData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_USER_CREATION_LOG_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetUserCreationLogReport(int RowIndex, int Pagesize, string Created_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@CREATED_BY_ID", Created_By == null || Created_By == "" ? null : Created_By);

                rst = objDataBase.FillDataSet("SP_USER_CREATION_LOG_REPORT_GET_DATA_BY_USER_ID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserCreationLogReportExcel(string Created_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@CREATED_BY_ID", Created_By == string.Empty ? null : Created_By);
                rst = objDataBase.FillDataSet("SP_USER_CREATION_LOG_REPORT_GET_DATA_BY_USER_ID_EXCEL", objCommand);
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
