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
    class TrackingScreenDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public TrackingScreenDAL(string connectionString)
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

        public string InsertTrackingRecord(ArrayList data)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PRID", SqlDbType.VarChar).Value = data[0];
                objCommand.Parameters.Add("@SRNo", SqlDbType.VarChar).Value = data[1];
                objCommand.Parameters.Add("@Comments", SqlDbType.Text).Value = data[2];
                objCommand.Parameters.Add("@CreatedBy", SqlDbType.BigInt).Value = data[3];
                objCommand.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = data[4];

                _RetVal = objDataBase.UpdateBySpParameters("AMR_TRACKING_INSERT_DATA", objCommand);
                //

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

        public Result SelectAllRecord(string PRID, string SRNo, string FromDate, string ToDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@PRID", PRID);
                objCommand.Parameters.AddWithValue("@SRNo", SRNo);
                objCommand.Parameters.AddWithValue("@fromDate", FromDate);
                objCommand.Parameters.AddWithValue("@toDate", ToDate);
                rst = objDataBase.FillDataSet("AMR_Tracking_List_Get_Data", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public string UpdateTrackingRecord(ArrayList data)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@TrackingID", SqlDbType.Int).Value = data[0];
                objCommand.Parameters.Add("@PRID", SqlDbType.VarChar).Value = data[1];
                objCommand.Parameters.Add("@SRNo", SqlDbType.VarChar).Value = data[2];
                objCommand.Parameters.Add("@Comments", SqlDbType.VarChar).Value = data[3];

                _RetVal = objDataBase.UpdateBySpParameters("AMR_TRACKING_UPDATE_DATA", objCommand);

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

        #endregion
    }
}
