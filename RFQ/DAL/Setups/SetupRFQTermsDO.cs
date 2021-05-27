using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Common;
using System.Data.SqlClient;

namespace RFQ.DAL.Setups
{
    class SetupRFQTermsDO
    {
         #region Declaration
            private SqlDataAccessLayer objDataBase;
            public SetupRFQTermsDO(string connectionString)
            {
                objDataBase = new SqlDataAccessLayer(connectionString);
            }
        #endregion

            public SqlConnection GetConnection()
            {
                return objDataBase.Connection;
            }
            public string InsertRecord(string _Terms_Conditions, Boolean _Is_Active, string _Created_By_ID, DateTime _Created_By_Date)
            {
                string _RetVal = null;
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    objCommand.Parameters.AddWithValue("@TermsCondition", _Terms_Conditions);
                    objCommand.Parameters.AddWithValue("@IsActive", _Is_Active);
                    objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                    objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                    _RetVal = objDataBase.UpdateBySpParameters("PROC_SETUP_RFQ_TERMS_MASTER_INSERT", objCommand);
                    return _RetVal;
                }
                catch (SqlException ex)
                {
                    return ex.ToString();
                }
            }
            public string UpdateRecord(int RFQ_Term_ID ,string _Terms_Conditions, Boolean _Is_Active, string _Modified_By_ID, DateTime _Modified_By_Date)
            {
                string _RetVal = null;
                SqlCommand objCommand = new SqlCommand();
                try
                {

                    objCommand.Parameters.AddWithValue("@RFQ_Term_ID", RFQ_Term_ID);
                    objCommand.Parameters.AddWithValue("@TermsCondition", _Terms_Conditions);
                    objCommand.Parameters.AddWithValue("@IsActive", _Is_Active);
                    objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                    objCommand.Parameters.AddWithValue("@Modified_By_Date", _Modified_By_Date);
                    _RetVal = objDataBase.UpdateBySpParameters("PROC_SETUP_RFQ_TERMS_MASTER_UPDATE", objCommand);
                    return _RetVal;
                }
                catch (SqlException ex)
                {
                    return ex.ToString();
                }
            }
            public Result GetAllRecords()
            {
                Result rst = new Result();
                SqlCommand objCommand = new SqlCommand();
                try
                {
                    rst = objDataBase.FillDataSet("PROC_SETUP_RFQ_TERMS_GET_ALL_DATA", objCommand);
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
