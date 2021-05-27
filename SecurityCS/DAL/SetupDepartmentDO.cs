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
    class SetupDepartmentDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupDepartmentDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public string InsertRecords(string Department_Name, int Business_Unit_ID, string PreparedBy, DateTime PreparedDate, string Address, bool IsActive, string COA_ID, int Company_ID, string DeptCode, bool Is_Project)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Department_Name", SqlDbType.VarChar).Value = Department_Name;
                objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.BigInt).Value = Business_Unit_ID;
                objCommand.Parameters.Add("@PreparedBy", SqlDbType.VarChar).Value = PreparedBy;
                objCommand.Parameters.Add("@PreparedDate", SqlDbType.DateTime).Value = PreparedDate;
                objCommand.Parameters.Add("@Address", SqlDbType.VarChar).Value = string.IsNullOrEmpty(Address) ? null : Address;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = string.IsNullOrEmpty(COA_ID) ? null : COA_ID;
                objCommand.Parameters.Add("@Company_ID", SqlDbType.VarChar).Value = Company_ID;
                objCommand.Parameters.Add("@DeptCode", SqlDbType.VarChar).Value = DeptCode;
                objCommand.Parameters.Add("@Is_Project", SqlDbType.VarChar).Value = DeptCode;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_DEPARTMENT_MASTER_INSERT", objCommand);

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

        public string UpdateRecords(int Department_ID, string Department_Name, int Business_Unit_ID, string ModifiedBy, DateTime ModifiedDate, string Address, bool IsActive, string COA_ID, int Company_ID, string DeptCode, bool Is_Project)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Department_ID;
                objCommand.Parameters.Add("@Department_Name", SqlDbType.VarChar).Value = Department_Name;
                objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.BigInt).Value = Business_Unit_ID;
                objCommand.Parameters.Add("@ModifiedByID", SqlDbType.VarChar).Value = ModifiedBy;
                objCommand.Parameters.Add("@ModifiedDate", SqlDbType.DateTime).Value = ModifiedDate;
                objCommand.Parameters.Add("@Address", SqlDbType.NVarChar).Value = string.IsNullOrEmpty(Address) ? null : Address;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = string.IsNullOrEmpty(COA_ID) ? null : COA_ID;  
                objCommand.Parameters.Add("@Company_ID", SqlDbType.VarChar).Value = Company_ID;
                objCommand.Parameters.Add("@DeptCode", SqlDbType.VarChar).Value = DeptCode;
                objCommand.Parameters.Add("@Is_Project", SqlDbType.VarChar).Value = Is_Project;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_DEPARTMENT_MASTER_UPDATE", objCommand);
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

        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Department_Name)
        {
            Result Rst;
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _startRowIndex;
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _pageSize;
            objCommand.Parameters.Add("@Department_Name", SqlDbType.VarChar).Value = string.IsNullOrEmpty(_Department_Name) ? null : _Department_Name;
            Rst = objDataBase.FillDataSet("SP_SETUP_DEPARTMENT_MASTER_GET_DATA", objCommand);
            return Rst;
        }
    }
}
