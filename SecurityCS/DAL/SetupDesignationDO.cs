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
    class SetupDesignationDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupDesignationDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public string InsertRecords(string Designation, string PreparedBy)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Designation", SqlDbType.NVarChar).Value = Designation;
                objCommand.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = PreparedBy;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_DESIGNATION_MASTER_INSERT", objCommand);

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

        public string UpdateRecords(int F_Code,string Designation, string UpdatedBy)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@F_Code", SqlDbType.Int).Value = F_Code;
                objCommand.Parameters.Add("@Designation", SqlDbType.NVarChar).Value = Designation;
                objCommand.Parameters.Add("@ModifiedBy", SqlDbType.NVarChar).Value = UpdatedBy;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_DESIGNATION_MASTER_UPDATE", objCommand);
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

        public Result GetAllRecords(string Designation="")
        {
            Result Rst;
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Designation", SqlDbType.NVarChar).Value =Designation;
            Rst = objDataBase.FillDataSet("SP_SETUP_DESIGNATION_MASTER_GET_DATA", objCommand);
            return Rst;
        }
    }
}
