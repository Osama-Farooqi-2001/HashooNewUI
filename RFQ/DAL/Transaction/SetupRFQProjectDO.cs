using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Common;
using System.Data.SqlClient;

namespace RFQ.DAL.Transaction
{
    class SetupRFQProjectDO
    {
         #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupRFQProjectDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public string InsertRecord(string _ProjectTitle, string _ProjectDescription, string _Created_By_ID, DateTime _Created_By_Date)
            {
                string _RetVal = null;
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@ProjectTitle", _ProjectTitle);
                    objCommand.Parameters.AddWithValue("@ProjectDescription", _ProjectDescription);
                    objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                    objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                    _RetVal = objDataBase.UpdateBySpParameters("PROC_SETUP_RFQ_PROJECT_MASTER_INSERT", objCommand);
                    return _RetVal;
                }
                catch (SqlException ex)
                {
                    return ex.ToString();
                }
            }
            public string UpdateRecord(int _Project_ID, string _ProjectTitle, string _ProjectDescription, string _Modified_By_ID, DateTime _Modified_By_Date, bool isactive)
            {
                string _RetVal = null;
                SqlCommand objCommand = new SqlCommand();
                try
                {

                    objCommand.Parameters.AddWithValue("@Project_ID", _Project_ID);
                    objCommand.Parameters.AddWithValue("@Project_Title", _ProjectTitle);
                    objCommand.Parameters.AddWithValue("@ProjectDescription", _ProjectDescription);
                    objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                    objCommand.Parameters.AddWithValue("@Modified_By_Date", _Modified_By_Date);
                    objCommand.Parameters.AddWithValue("@Isactive", isactive);
                    _RetVal = objDataBase.UpdateBySpParameters("PROC_SETUP_RFQ_PROJECT_MASTER_UPDATE", objCommand);
                    return _RetVal;
                }
                catch (SqlException ex)
                {
                    return ex.ToString();
                }
            }
            public Result GetAllListRecords(int _strRecord, int _maxRecord, string ProjectTitle)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                    objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                    objCommand.Parameters.AddWithValue("@ProjectTitle", ProjectTitle);
                    rst = objDataBase.FillDataSet("PROC_SETUP_RFQ_PROJECT_MASTER_LIST_GET_ALL_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.ToString();
                    return rst;
                }
            }

            public Result GetRFQProjectData(int _Project_ID)
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@Project_ID", _Project_ID);
                    rst = objDataBase.FillDataSet("PROC_SETUP_RFQ_PROJECT_MASTER_GET_DATA", objCommand);
                    return rst;
                }
                catch (SqlException ex)
                {
                    rst.IsSuccessful = false;
                    rst.Message = ex.ToString();
                    return rst;
                }
            }
    }
}
