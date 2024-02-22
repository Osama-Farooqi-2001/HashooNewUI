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
    class SetupWorkFlowsDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupWorkFlowsDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        #region "SetupChangeRoutingMethodsAR"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordAR(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach(var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_AR_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataAR(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_AR", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtableAR(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataAR(string LastSentTo, string ARID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@AR_ID", SqlDbType.VarChar).Value = ARID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_AR_ROUTING_GET_DATA", objCommand);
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

        #region "SetupChangeRoutingMethodsIR"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordIR(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_IR_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataIR(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_AR", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtableIR(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataIR(string LastSentTo, string IRID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@IR_ID", SqlDbType.VarChar).Value = IRID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_IR_ROUTING_GET_DATA", objCommand);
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

        #region "SetupChangeRoutingMethodsPA"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordPA(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_PA_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataPA(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_PA", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtablePA(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataPA(string LastSentTo, string PAID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@PA_ID", SqlDbType.VarChar).Value = PAID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_PA_ROUTING_GET_DATA", objCommand);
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

        #region "SetupChangeRoutingMethodsGP"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordGP(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_GP_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataGP(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_GP", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtableGP(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataGP(string LastSentTo, string GPID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@GP_ID", SqlDbType.VarChar).Value = GPID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_GP_ROUTING_GET_DATA", objCommand);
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

        #region "SetupChangeRoutingMethodsSUP"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordSUP(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_SUP_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataSUP(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_SUP", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtableSUP(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataSUP(string LastSentTo, string SUPID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@SUP_ID", SqlDbType.VarChar).Value = SUPID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_SUP_ROUTING_GET_DATA", objCommand);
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

        #region "SetupChangeRoutingMethodsMC"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertRecordMC(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_MC_ROUTING_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result StartUpDataMC(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);

                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA_MC", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtableMC(string Send_to, string Prepared_By)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                rst = objDataBase.FillDataSet("SP_PA_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingDataMC(string LastSentTo, string MCID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@MC_ID", SqlDbType.VarChar).Value = MCID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_MC_ROUTING_GET_DATA", objCommand);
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
