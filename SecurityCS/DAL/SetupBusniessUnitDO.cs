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
    class SetupBusniessUnitDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupBusniessUnitDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public string InsertRecords(string Business_Unit_Name, string BusinessUnitCode, string PreparedBy, DateTime PreparedDate, bool IsActive, int Company_ID)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Business_Unit_Name", SqlDbType.VarChar).Value = Business_Unit_Name;
                objCommand.Parameters.Add("@BusinessUnitCode", SqlDbType.VarChar).Value = BusinessUnitCode;
                objCommand.Parameters.Add("@PreparedBy", SqlDbType.VarChar).Value = PreparedBy;
                objCommand.Parameters.Add("@PreparedDate", SqlDbType.DateTime).Value = PreparedDate;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Company_ID", SqlDbType.VarChar).Value = Company_ID;

                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BUSNIESS_UNIT_MASTER_INSERT", objCommand);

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

        public string UpdateRecords(int Business_Unit_ID, string Business_Unit_Name, string BusinessUnitCode, string ModifiedBy, DateTime ModifiedDate, bool IsActive, int Company_ID)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Business_Unit_Name", SqlDbType.VarChar).Value = Business_Unit_Name;
                objCommand.Parameters.Add("@BusinessUnitCode", SqlDbType.VarChar).Value = BusinessUnitCode;
                objCommand.Parameters.Add("@ModifiedByID", SqlDbType.VarChar).Value = ModifiedBy;
                objCommand.Parameters.Add("@ModifiedDate", SqlDbType.DateTime).Value = ModifiedDate;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Company_ID", SqlDbType.VarChar).Value = Company_ID;
                objCommand.Parameters.Add("@Business_Unit_ID", SqlDbType.VarChar).Value = Business_Unit_ID;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_BUSINESS_UNIT_MASTER_UPDATE", objCommand);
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

        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Business_Unit_Name)
        {
            Result Rst;
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _startRowIndex;
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _pageSize;
            objCommand.Parameters.Add("@Business_Unit_Name", SqlDbType.VarChar).Value = string.IsNullOrEmpty(_Business_Unit_Name) ? null : _Business_Unit_Name;
            Rst = objDataBase.FillDataSet("SP_SETUP_BUSINESS_UNIT_MASTER_GET_DATA", objCommand);
            return Rst;
        }
    }
}
