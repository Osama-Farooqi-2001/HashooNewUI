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
    class SetupRegionDO
    {
        #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupRegionDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public string InsertRecords(string RegionName, string RegionCode, string PreparedBy, DateTime PreparedDate,bool IsActive,int Country)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RegionName", SqlDbType.VarChar).Value = RegionName;
                objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = RegionCode;
                objCommand.Parameters.Add("@PreparedBy", SqlDbType.VarChar).Value = PreparedBy;
                objCommand.Parameters.Add("@PreparedDate", SqlDbType.DateTime).Value = PreparedDate;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Country", SqlDbType.VarChar).Value = Country;

                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_REGION_MASTER_INSERT", objCommand);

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

        public string UpdateRecords(int RegionID, string RegionName, string RegionCode, string ModifiedBy, DateTime ModifiedDate, bool IsActive, int Country)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RegionName", SqlDbType.VarChar).Value = RegionName;
                objCommand.Parameters.Add("@RegionCode", SqlDbType.VarChar).Value = RegionCode;
                objCommand.Parameters.Add("@ModifiedByID", SqlDbType.VarChar).Value = ModifiedBy;
                objCommand.Parameters.Add("@ModifiedDate", SqlDbType.DateTime).Value = ModifiedDate;
                objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                objCommand.Parameters.Add("@Country", SqlDbType.VarChar).Value = Country;
                objCommand.Parameters.Add("@RegionID", SqlDbType.VarChar).Value = RegionID;
                _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_REGION_MASTER_UPDATE", objCommand);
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

        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Region_Name)
        {
            Result Rst;
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _startRowIndex;
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _pageSize;
            objCommand.Parameters.Add("@Region_Name", SqlDbType.VarChar).Value = string.IsNullOrEmpty(_Region_Name) ? null : _Region_Name;
            Rst = objDataBase.FillDataSet("SP_SETUP_REGION_MASTER_GET_DATA", objCommand);
            return Rst;
        }
    }
}
