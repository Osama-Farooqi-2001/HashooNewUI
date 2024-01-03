using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SetupWorkFlowsBO
    {
        SetupWorkFlowsDO STDO = new SetupWorkFlowsDO(Connections.SECURITY);

        #region "SetupChangeRoutingMethodsAR"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordAR(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordAR(parms, trans);
                if ((bool)rst.IsSuccessful)
                {                    
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataAR(string User_ID)
        {
            return STDO.StartUpDataAR(User_ID);
        }
        public Result RoutingDataAR(string LastSentTo, string ARID)
        {
            return STDO.RoutingDataAR(LastSentTo, ARID);
        }

        public Result GetEmailtableAR(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtableAR(Send_to, Prepared_By);
        }
        
        #endregion

        #region "SetupChangeRoutingMethodsIR"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordIR(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordIR(parms, trans);
                if ((bool)rst.IsSuccessful)
                {
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataIR(string User_ID)
        {
            return STDO.StartUpDataIR(User_ID);
        }
        public Result RoutingDataIR(string LastSentTo, string IRID)
        {
            return STDO.RoutingDataIR(LastSentTo, IRID);
        }

        public Result GetEmailtableIR(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtableIR(Send_to, Prepared_By);
        }

        #endregion

        #region "SetupChangeRoutingMethodsPA"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordPA(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordPA(parms, trans);
                if ((bool)rst.IsSuccessful)
                {
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataPA(string User_ID)
        {
            return STDO.StartUpDataPA(User_ID);
        }
        public Result RoutingDataPA(string LastSentTo, string PAID)
        {
            return STDO.RoutingDataPA(LastSentTo, PAID);
        }

        public Result GetEmailtablePA(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtablePA(Send_to, Prepared_By);
        }

        #endregion

        #region "SetupChangeRoutingMethodsGP"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordGP(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordGP(parms, trans);
                if ((bool)rst.IsSuccessful)
                {
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataGP(string User_ID)
        {
            return STDO.StartUpDataGP(User_ID);
        }
        public Result RoutingDataGP(string LastSentTo, string GPID)
        {
            return STDO.RoutingDataGP(LastSentTo, GPID);
        }

        public Result GetEmailtableGP(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtableGP(Send_to, Prepared_By);
        }

        #endregion

        #region "SetupChangeRoutingMethodsSUP"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordSUP(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordSUP(parms, trans);
                if ((bool)rst.IsSuccessful)
                {
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataSUP(string User_ID)
        {
            return STDO.StartUpDataSUP(User_ID);
        }
        public Result RoutingDataSUP(string LastSentTo, string SUPID)
        {
            return STDO.RoutingDataSUP(LastSentTo, SUPID);
        }

        public Result GetEmailtableSUP(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtableSUP(Send_to, Prepared_By);
        }

        #endregion

        #region "SetupChangeRoutingMethodsMC"
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecordMC(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertRecordMC(parms, trans);
                if ((bool)rst.IsSuccessful)
                {
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result StartUpDataMC(string User_ID)
        {
            return STDO.StartUpDataMC(User_ID);
        }
        public Result RoutingDataMC(string LastSentTo, string MCID)
        {
            return STDO.RoutingDataMC(LastSentTo, MCID);
        }

        public Result GetEmailtableMC(string Send_to, string Prepared_By)
        {
            return STDO.GetEmailtableMC(Send_to, Prepared_By);
        }

        #endregion
    }
}
