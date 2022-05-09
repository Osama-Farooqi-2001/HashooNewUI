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
    class SetupsDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupsDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public string InsertRecords(string Designation_Name)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Designation_Name", SqlDbType.VarChar).Value = Designation_Name;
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

        public string UpdateRecords(int Designation_ID, string Designation_Name)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Designation_ID", SqlDbType.BigInt).Value = Designation_Name;
                objCommand.Parameters.Add("@Designation_Name", SqlDbType.VarChar).Value = Designation_Name;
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

        public Result GetAllRecords(int _startRowIndex, string Designation_Name)
        {
            Result Rst;
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _startRowIndex;
            objCommand.Parameters.Add("@Designation_Name", SqlDbType.VarChar).Value = string.IsNullOrEmpty(Designation_Name) ? null : Designation_Name;
            Rst = objDataBase.FillDataSet("SP_SETUP_DEPARTMENT_MASTER_GET_DATA", objCommand);
            return Rst;
        }
    }
}
